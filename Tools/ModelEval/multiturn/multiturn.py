"""Multi-turn context test: does the model still use facts the player gave early in a long chat?
Variants on the same scripted conversations (filler answers are pre-written; only notes and the final
answer use the model):
  window   today's chat: the last 12 messages, older ones dropped
  summary  every 5 prompts the turns before the last 2 are folded into short notes; the model sees
           the persona, the notes and the turns after them
Commands (REPLAY_DIR holds the shared replay cache):
  needs                      -> uncached tool calls (one JSON per line) for replay/fetch.sh
  run <persona.md> [--closing F] [--label L] [ids]
"""
import json, os, sys, time, urllib.request
H = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(H, "..", "replay"))
import replay as R  # noqa: E402

WINDOW, EVERY, KEEP = 12, 5, 2
D = R.D
PEND = D + "/pending-multiturn.json"
NOTES_SYSTEM = "You keep short notes for a D&D assistant about one player's conversation. Return the updated notes only."
NOTES_ASK = ("Current notes:\n{notes}\n\nNew player messages:\n{dialog}\n\nUpdate the notes. Write down only what the player stated or "
             "chose; never copy suggestions, examples or details the assistant offered unless the player said they take "
             "them. Keep every fact the player gave about themselves and their game: each character's name, class, level, race and ability scores, the "
             "campaign, the setting and where the party is, house rules, decisions made, and anything they asked you to "
             "remember. When a fact changed, keep only the newest value. Leave out the questions the player asked and the "
             "rules answers; they can be looked up again. At most 150 words, one fact per line.")
# NOTES_SYSTEM and NOTES_ASK are copies of Features/Chat/ConversationNotesWriter.cs (NotesSystem, NotesAsk).
NOTES_IN_CHAT = "Notes on this conversation so far (from earlier messages the player sent):\n{notes}"

def chat(msgs, tools=None, think=None, num_predict=4096):
    b = {"model": "qwen3:8b", "messages": msgs, "stream": False,
         "options": {"num_ctx": 12288, "temperature": 0.6, "top_p": 0.95, "top_k": 20, "seed": 42, "num_predict": num_predict}}
    if tools: b["tools"] = tools
    if think is not None: b["think"] = think
    req = urllib.request.Request("http://ollama:11434/api/chat", json.dumps(b).encode(), {"content-type": "application/json"})
    return json.load(urllib.request.urlopen(req, timeout=600))["message"]

def flat(exs):
    return [m for u, a in exs for m in ({"role": "user", "content": u}, {"role": "assistant", "content": a})]

def exchanges(conv, fillers, offset):
    out, k = [], offset
    for t in conv["turns"]:
        if t == "f": out.append(fillers[k % len(fillers)]); k += 1
        else: out.append(t)
    return out

def dialog_lines(user, assistant):
    """Writer input as ConversationNotesWriter builds it: the player's message, plus only the assistant's closing question."""
    out = f"Player: {user}"
    a = assistant.strip()
    if a.endswith("?"):
        body = a[:-1]
        cut = max(body.rfind(c) for c in ".!?\n")
        out += "\nAssistant asked: " + a[cut + 1:].strip()
    return out

def notes_for(cid, exs, notes_cache):
    """Notes as the chat would hold them after the last exchange: (notes, exchanges covered, seconds spent)."""
    notes, covered, spent = "", 0, 0.0
    for n in range(1, len(exs) + 1):
        if n % EVERY or n - KEEP <= covered: continue
        upto = n - KEEP
        k = f"{cid}|{upto}"
        if k not in notes_cache:
            dialog = "\n".join(dialog_lines(u, a) for u, a in exs[covered:upto])
            t = time.time()
            m = chat([{"role": "system", "content": NOTES_SYSTEM},
                      {"role": "user", "content": NOTES_ASK.format(notes=notes or "(none yet)", dialog=dialog)}], think=False, num_predict=400)
            notes_cache[k] = {"notes": m.get("content", "").strip(), "secs": round(time.time() - t, 1)}
        notes, covered = notes_cache[k]["notes"], upto
        spent += notes_cache[k]["secs"]
    return notes, covered, spent

def answer(msgs, question, tools, cache, closing, pend):
    status, msgs, called = None, list(msgs), []
    for _ in range(3):
        send = msgs + ([{"role": "user", "content": closing.replace("{question}", question)}]
                       if closing and msgs[-1]["role"] == "tool" else [])
        m = chat(send, tools); tc = m.get("tool_calls") or []
        if not tc: break
        new = [(x["function"]["name"], x["function"]["arguments"]) for x in tc]; called += [n for n, _ in new]
        miss = [x for x in new if R.key(*x) not in cache]
        if miss: pend += miss; status = "pending"; break
        for n, g in new:
            msgs.append({"role": "assistant", "content": "", "tool_calls": [{"function": {"name": n, "arguments": g}}]})
            msgs.append({"role": "tool", "content": cache[R.key(n, g)]})
    return m.get("content", ""), status, called

def main():
    a = sys.argv[1:]; cmd = a.pop(0); cache = R.load(R.CACHE, {})
    if cmd == "needs":
        if "__tools__" not in cache: print("LIST")
        seen = set()
        for n, g in R.load(PEND, []):
            k = R.key(n, g)
            if k in cache or k in seen: continue
            seen.add(k); print(json.dumps({"name": n, "arguments": g}))
        return
    persona = open(a.pop(0)).read(); opts = {}
    while a and a[0].startswith("--"): k = a.pop(0)[2:]; opts[k] = a.pop(0)
    closing = open(opts["closing"]).read() if "closing" in opts else ""
    data = json.load(open(os.path.join(H, "conversations.json")))
    tools = R.tools_schema(cache) if "__tools__" in cache else []
    notes_cache = R.load(D + "/notes-multiturn.json", {})
    pend, rows = [], []
    for i, conv in enumerate(data["conversations"]):
        if a and conv["id"] not in a: continue
        exs = exchanges(conv, data["fillers"], i * 3)
        final = {"role": "user", "content": conv["final"]}
        system = {"role": "system", "content": persona}
        notes, covered, notes_secs = notes_for(conv["id"], exs, notes_cache)
        variants = {
            "window": [system] + (flat(exs) + [final])[-WINDOW:],
            "summary": [system] + ([{"role": "system", "content": NOTES_IN_CHAT.format(notes=notes)}] if notes else [])
                       + flat(exs[covered:]) + [final],
        }
        for name, msgs in variants.items():
            t = time.time()
            text, status, called = answer(msgs, conv["final"], tools, cache, closing, pend)
            ok = status is None and R.allmatch(conv["facts"], text)
            leak = name == "summary" and any(s.lower() in notes.lower() for s in conv.get("notesMustNotContain", []))
            if leak: ok, status = False, "leak"
            rows.append({"id": conv["id"], "variant": name, "pass": ok, "status": status or ("pass" if ok else "fail"),
                         "secs": round(time.time() - t, 1), "promptChars": sum(len(m["content"]) for m in msgs),
                         "tools": called, "notes": notes if name == "summary" else None,
                         "notesSecs": notes_secs if name == "summary" else None, "text": text})
            print(f"{(status or ('pass' if ok else 'fail')).upper():8} {name:8} {conv['id']:24} prompt {rows[-1]['promptChars']:5} chars"
                  f"  {rows[-1]['secs']:5}s  tools {called}", flush=True)
    json.dump(notes_cache, open(D + "/notes-multiturn.json", "w"), indent=1)
    json.dump(pend, open(PEND, "w"))
    lab = opts.get("label", "multiturn"); json.dump(rows, open(f"{D}/out-{lab}.json", "w"), indent=1)
    for v in ("window", "summary"):
        r = [x for x in rows if x["variant"] == v]
        print(f"{lab} {v}: {sum(x['pass'] for x in r)}/{len(r)} pass, {sum(x['status'] == 'pending' for x in r)} pending")

if __name__ == "__main__": main()
