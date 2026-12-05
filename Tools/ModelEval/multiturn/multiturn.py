"""Multi-turn context test: does the model still use facts the player gave early in a long chat?
Variants on the same scripted conversations (filler answers are pre-written; only notes and the final
answer use the model):
  window   today's chat: the last 12 messages, older ones dropped
  summary  every 5 prompts the turns before the last 2 are folded into short notes; the model sees
           the persona, the notes and the turns after them
  meai     Microsoft.Extensions.AI SummarizingChatReducer (copy below), run on every request of the chat
Commands (REPLAY_DIR holds the shared replay cache):
  needs                      -> uncached tool calls (one JSON per line) for replay/fetch.sh
  run <persona.md> [--closing F] [--label L] [ids]
"""
import json, os, re, sys, time, urllib.request
H = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(H, "..", "replay"))
import replay as R  # noqa: E402

WINDOW, EVERY, KEEP = 12, 5, 2
SEED = 42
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

# MEAI_PROMPT and meai_reduce copy Microsoft.Extensions.AI 11 SummarizingChatReducer (src/Libraries/Microsoft.Extensions.AI/
# ChatReduction/SummarizingChatReducer.cs): default prompt verbatim; once the unsummarized messages exceed target+threshold,
# keep the last `target` (cut moved back to a user message within the threshold); the summarizer sees [previous summary as
# assistant] + the cut messages + the prompt as a system message; the chat sees [first system] + summary as an ASSISTANT
# message + the kept messages. Settings (owner 2026-12-05) match our notes rhythm: target 4, threshold 6.
MEAI_TARGET, MEAI_THRESHOLD = 4, 6
MEAI_PROMPT = """**Generate a clear and complete summary of the entire conversation in no more than five sentences.**

The summary must always:
- Reflect contributions from both the user and the assistant
- Preserve context to support ongoing dialogue
- Incorporate any previously provided summary
- Emphasize the most relevant and meaningful points

The summary must never:
- Offer critique, correction, interpretation, or speculation
- Highlight errors, misunderstandings, or judgments of accuracy
- Comment on events or ideas not present in the conversation
- Omit any details included in an earlier summary"""

def meai_cut(unsummarized):
    earliest = len(unsummarized) - MEAI_THRESHOLD - MEAI_TARGET
    if earliest <= 0: return 0
    keep = len(unsummarized) - MEAI_TARGET  # no tool messages in these histories, so no tool-boundary step
    for i in range(keep, earliest - 1, -1):
        if unsummarized[i]["role"] == "user": return i
    return keep

def meai_reduce(cid, exs, final, cache):
    """Runs the reducer on every request of the conversation (each player message, then the final question):
    (summary, index of the first unsummarized message in flat(exs)+[final], seconds spent)."""
    summary, start, spent = None, 0, 0.0
    full = flat(exs) + [final]
    for n in range(1, len(exs) + 2):           # request n carries the first n player messages
        upto = 2 * n - 1
        idx = meai_cut(full[start:upto])
        if not idx: continue
        k = f"meai|{cid}|{start + idx}"
        if k not in cache:
            msgs = ([{"role": "assistant", "content": summary}] if summary else []) + full[start:start + idx] \
                   + [{"role": "system", "content": MEAI_PROMPT}]
            t = time.time()
            m = chat(msgs, think=False, num_predict=400)
            cache[k] = {"notes": m.get("content", "").strip(), "secs": round(time.time() - t, 1)}
        summary, start = cache[k]["notes"], start + idx
        spent += cache[k]["secs"]
    return summary or "", start, spent

def chat(msgs, tools=None, think=None, num_predict=4096):
    e = os.environ.get  # MT_MODEL/MT_TEMPERATURE/MT_TOP_P/MT_TOP_K: another chat model; defaults are qwen3's
    b = {"model": e("MT_MODEL", "qwen3:8b"), "messages": msgs, "stream": False,
         "options": {"num_ctx": 12288, "temperature": float(e("MT_TEMPERATURE", 0.6)), "top_p": float(e("MT_TOP_P", 0.95)),
                     "top_k": int(e("MT_TOP_K", 20)), "repeat_penalty": 1.1, "seed": SEED, "num_predict": num_predict}}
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

def notes_for(cid, exs, notes_cache, variant="statements"):
    """Notes as the chat would hold them after the last exchange: (notes, exchanges covered, seconds spent).
    variant "statements" (production, ConversationNotesWriter): leave out player messages that only ask (a question
    with no I/my/we/our) with their reply, and tell the writer to keep the current notes' lines. "current" is the
    earlier writer (every player message, no keep-lines sentence), kept for comparison:
    `multiturn.py notes current,statements 1,2,3` (2026-11-29: facts kept 27/30 vs 30/30, question lines 157 vs 21)."""
    notes, covered, spent = "", 0, 0.0
    for n in range(1, len(exs) + 1):
        if n % EVERY or n - KEEP <= covered: continue
        upto = n - KEEP
        k = f"{cid}|{upto}"
        if k not in notes_cache:
            turns = exs[covered:upto]
            if variant == "statements":
                turns = [(u, a) for u, a in turns if not (u.strip().endswith("?") and not FIRST_PERSON.search(u))]
            dialog = "\n".join(dialog_lines(u, a) for u, a in turns) or "(no new facts)"
            ask = NOTES_ASK if variant != "statements" else NOTES_ASK.replace("Update the notes. ", "Update the notes. " + KEEP_LINES)
            t = time.time()
            m = chat([{"role": "system", "content": NOTES_SYSTEM},
                      {"role": "user", "content": ask.format(notes=notes or "(none yet)", dialog=dialog)}], think=False, num_predict=400)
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

FIRST_PERSON = re.compile(r"\b(i|i'm|im|my|me|we|we're|our|us)\b", re.I)
KEEP_LINES = ("Keep every line of the current notes that is still true, word for word, unless the player changed it; "
              "never drop a fact because the new messages do not repeat it. ")

def notes_check(variants, seeds):
    """Notes only (no answers): for each variant and seed, write the notes of every conversation and check that the
    planted facts survive (notesMustContain), nothing invented leaks (notesMustNotContain), and count question lines."""
    data = json.load(open(os.path.join(H, "conversations.json")))
    global SEED
    for v in variants:
        kept = leaks = noise = total = 0; t0 = time.time(); lost = []
        for s in seeds:
            SEED = s
            for i, conv in enumerate(data["conversations"]):
                exs = exchanges(conv, data["fillers"], i * 3)
                notes = (meai_reduce(conv["id"], exs, {"role": "user", "content": conv["final"]}, {})[0] if v == "meai"
                         else notes_for(conv["id"], exs, {}, v)[0])
                if not notes: continue
                low = notes.lower(); total += 1
                must = conv.get("notesMustContain", [])
                if all(m.lower() in low for m in must): kept += 1
                else: lost.append(f"{conv['id']}@{s}")
                leaks += any(m.lower() in low for m in conv.get("notesMustNotContain", []))
                noise += sum(1 for line in notes.splitlines() if re.search(r"\basked\b|\basks\b|\?\s*$", line, re.I))
        print(f"{v:10} facts kept {kept}/{total}, leaks {leaks}, question lines {noise}, {round(time.time() - t0)}s, lost {lost}", flush=True)

def main():
    a = sys.argv[1:]; cmd = a.pop(0); cache = R.load(R.CACHE, {})
    if cmd == "notes":
        notes_check(a[0].split(","), [int(x) for x in a[1].split(",")])
        return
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
        msum, mstart, msecs = meai_reduce(conv["id"], exs, final, notes_cache)
        variants = {
            "window": [system] + (flat(exs) + [final])[-WINDOW:],
            "summary": [system] + ([{"role": "system", "content": NOTES_IN_CHAT.format(notes=notes)}] if notes else [])
                       + flat(exs[covered:]) + [final],
            "meai": [system] + ([{"role": "assistant", "content": msum}] if msum else []) + (flat(exs) + [final])[mstart:],
        }
        for name, msgs in variants.items():
            t = time.time()
            text, status, called = answer(msgs, conv["final"], tools, cache, closing, pend)
            ok = status is None and R.allmatch(conv["facts"], text)
            held = {"summary": notes, "meai": msum}.get(name)
            leak = held is not None and any(s.lower() in held.lower() for s in conv.get("notesMustNotContain", []))
            if leak: ok, status = False, "leak"
            rows.append({"id": conv["id"], "variant": name, "pass": ok, "status": status or ("pass" if ok else "fail"),
                         "secs": round(time.time() - t, 1), "promptChars": sum(len(m["content"]) for m in msgs),
                         "tools": called, "notes": held,
                         "notesSecs": {"summary": notes_secs, "meai": msecs}.get(name), "text": text})
            print(f"{(status or ('pass' if ok else 'fail')).upper():8} {name:8} {conv['id']:24} prompt {rows[-1]['promptChars']:5} chars"
                  f"  {rows[-1]['secs']:5}s  tools {called}", flush=True)
    json.dump(notes_cache, open(D + "/notes-multiturn.json", "w"), indent=1)
    json.dump(pend, open(PEND, "w"))
    lab = opts.get("label", "multiturn"); json.dump(rows, open(f"{D}/out-{lab}.json", "w"), indent=1)
    for v in ("window", "summary", "meai"):
        r = [x for x in rows if x["variant"] == v]
        print(f"{lab} {v}: {sum(x['pass'] for x in r)}/{len(r)} pass, {sum(x['status'] == 'pending' for x in r)} pending")

if __name__ == "__main__": main()
