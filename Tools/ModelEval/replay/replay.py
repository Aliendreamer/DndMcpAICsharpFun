"""Replay the answer step of saved eval turns against Ollama to compare prompt variants in minutes.
Usage (repo root; docker needs the sandbox off):  Tools/ModelEval/replay/replay.sh <report> <persona.md> [--suffix F] [--closing F] [--label L] [--think true|false] [--model M] [--native true] [--repeat-penalty X] [--sampling T,P,K] [ids]
Note: one case can flip between identical runs, so treat a difference of 1-2 cases as noise.

 of saved eval turns against Ollama with a persona/prompt variant.
needs   <report> [ids]            -> print uncached tool calls (one JSON per line) for fetch.sh
ingest  <needs-file> <fetch-out>  -> store fetched results in cache.json
run     <report> <persona> [--suffix F] [--closing F] [--label L] [ids]
Tool calls from the saved trace are replayed with full (uncut) results; if the model asks for
more tools, cached ones are answered, uncached ones are listed in pending.jsonl for the next fetch."""
import json, os, re, sys, time, urllib.request
D = os.environ.get("REPLAY_DIR", os.path.dirname(os.path.abspath(__file__))); CACHE = D + "/cache.json"
CASES = {}
for f in ("reference.json", "crosscheck.json"):
    p = os.environ.get("CASES_DIR", "Tools/ModelEval/cases") + "/" + f
    if os.path.exists(p):
        for c in json.load(open(p)): CASES[c["id"]] = c
def load(p, d): return json.load(open(p)) if os.path.exists(p) else d
def key(name, args): return name + " " + json.dumps(args if isinstance(args, dict) else json.loads(args or "{}"), sort_keys=True)
def traces(report, ids):
    r = json.load(open(report))
    for c in r["cases"]:
        if ids and c["id"] not in ids: continue
        if c["id"].startswith("cross."): continue          # never tune on cross-check
        d = c["runDetails"][0]
        yield c, [(t["name"], json.loads(t["arguments"] or "{}")) for t in d["tools"] if t.get("error") is None]
# --- FactMatcher port ---
def norm(s):
    s = re.sub(r"\\u([0-9a-fA-F]{4})", lambda m: chr(int(m.group(1), 16)), s); o = []
    for ch in s:
        if ch.isspace() or ch in ",*_`:": continue
        o.append("-" if "‐" <= ch <= "―" or ch == "−" else "'" if ch in "‘’" else ch.lower())
    return "".join(o)
def clean(h, v):
    i = h.find(v)
    while i >= 0:
        e = i + len(v)
        lok = not (v[0].isdigit() and i > 0 and (h[i-1].isdigit() or (h[i-1] == "/" and i > 1 and h[i-2].isdigit())))
        rok = not (v[-1].isdigit() and e < len(h) and (h[e].isdigit() or (h[e] == "/" and e+1 < len(h) and h[e+1].isdigit())))
        if lok and rok: return True
        i = h.find(v, i + 1)
    return False
def allmatch(facts, text):
    h = norm(text)
    return all(any(re.search(v[3:], h) if v.startswith("re:") else clean(h, norm(v)) for v in f["variants"]) for f in facts)
# --- Ollama ---
def tools_schema(cache):
    out = []
    for t in cache["__tools__"]:
        if t["name"] == "search_lore": continue
        out.append({"type": "function", "function": {"name": t["name"], "description": t.get("description", ""), "parameters": t["inputSchema"]}})
    s = {"type": "string"}
    out.append({"type": "function", "function": {"name": "ask_rules", "description": ASK_RULES, "parameters": {"type": "object", "properties": {"question": s, "ruleTopics": {"type": "array", "items": s}}, "required": ["question"]}}})
    out.append({"type": "function", "function": {"name": "ask_setting_lore", "description": ASK_LORE, "parameters": {"type": "object", "properties": {"question": s, "setting": s, "campaignId": {"type": "integer"}}, "required": ["question"]}}})
    return out
ASK_RULES = ("Answer a D&D RULES question (including multi-rule interactions like 'can I grapple a creature that's already prone?'). Identify the DISTINCT rules the question involves and pass them as ruleTopics (e.g. [\"grappling\", \"prone condition\"]) so each rule is grounded on its own retrieval; omit ruleTopics for a simple single-rule question. Returns cited rule passages retrieved ONLY from the core rulebooks, the best-matching rule or class text first. Compose your ruling STRICTLY from the returned passages: NAME each rule you combine and CITE it (source book + section); where the rules don't explicitly resolve an interaction, say so and distinguish rules-as-written from a DM ruling; if no passages are returned, say the rules don't directly cover it — never invent a rule. Not tied to any campaign or character.")
ASK_LORE = ("Answer a lore/worldbuilding question about a SETTING (e.g. Eberron, Ravenloft) from its source books. Pass the question, and the setting name if the question names one. Pass campaignId ONLY when the user gave you one of their campaigns' ids — never make one up. Returns cited passages. Compose your answer STRICTLY from the returned passages and CITE each (source book + section); if no passages are returned, say the sources don't cover it — never invent world lore.")
THINK = None  # --think false: no thinking for the answer step
MODEL = "qwen3:8b"  # --model: another Ollama model for the answer step
NATIVE = False  # --native true: the model's own sampling defaults instead of qwen3's
SAMPLING = None  # --sampling T,P,K: explicit temperature,top_p,top_k (overrides --native)
REPEAT = None  # --repeat-penalty 1.1: Ollama 0.32.10+ no longer applies one by default
def chat(msgs, tools):
    extra = {} if THINK is None else {"think": THINK}
    b = json.dumps({"model": MODEL, "messages": msgs, "tools": tools, "stream": False, **extra,
        "options": {"num_ctx": 12288, "seed": 42, "num_predict": 4096,
                    **(SAMPLING or ({} if NATIVE else {"temperature": 0.6, "top_p": 0.95, "top_k": 20})),
                    **({} if REPEAT is None else {"repeat_penalty": REPEAT})}}).encode()
    return json.load(urllib.request.urlopen(urllib.request.Request("http://ollama:11434/api/chat", b, {"content-type": "application/json"}), timeout=600))["message"]
def main():
    a = sys.argv[1:]; cmd = a.pop(0); cache = load(CACHE, {})
    if cmd == "needs":
        rep = a.pop(0); seen = set()
        if "__tools__" not in cache: print("LIST")
        pend = load(D + "/pending.json", [])
        calls = [x for _, cs in traces(rep, set(a)) for x in cs] + [(n, g) for n, g in pend]
        for n, g in calls:
            k = key(n, g)
            if k in cache or k in seen: continue
            seen.add(k); print(json.dumps({"name": n, "arguments": g}))
        return
    if cmd == "ingest":
        ns = open(a[0]).read().splitlines(); rs = open(a[1]).read().splitlines()
        for n, r in zip(ns, rs):
            j = json.loads(r)
            if n == "LIST": cache["__tools__"] = j["result"]["tools"]; continue
            q = json.loads(n)
            if j.get("result") is None: print("FAILED", n[:100], str(j)[:200]); continue
            cache[key(q["name"], q["arguments"])] = j["result"]
        json.dump(cache, open(CACHE, "w")); print(f"cache: {len(cache)-1} results"); return
    rep = a.pop(0); persona = open(a.pop(0)).read(); opts = {}
    while a and a[0].startswith("--"): k = a.pop(0)[2:]; opts[k] = a.pop(0)
    suffix = open(opts["suffix"]).read() if "suffix" in opts else ""
    closing = open(opts["closing"]).read() if "closing" in opts else ""
    global THINK, MODEL, NATIVE, REPEAT, SAMPLING
    if "think" in opts: THINK = opts["think"] == "true"
    if "model" in opts: MODEL = opts["model"]
    if "native" in opts: NATIVE = opts["native"] == "true"
    if "sampling" in opts:
        t, p, k = opts["sampling"].split(","); SAMPLING = {"temperature": float(t), "top_p": float(p), "top_k": int(k)}
    if "repeat-penalty" in opts: REPEAT = float(opts["repeat-penalty"])
    tools = tools_schema(cache); pend = []; rows = []; t0 = time.time()
    for c, calls in traces(rep, set(a)):
        case = CASES[c["id"]]; msgs = [{"role": "system", "content": persona}, {"role": "user", "content": case["prompt"]}]
        def add(n, g):
            msgs.append({"role": "assistant", "content": "", "tool_calls": [{"function": {"name": n, "arguments": g}}]})
            msgs.append({"role": "tool", "content": cache[key(n, g)] + suffix})
        for n, g in calls: add(n, g)
        status = None
        if closing: msgs.append({"role": "user", "content": closing.replace("{question}", case["prompt"])})
        t1 = time.time()
        for _ in range(3):
            m = chat(msgs, tools); tc = m.get("tool_calls") or []
            if not tc: break
            new = [(x["function"]["name"], x["function"]["arguments"]) for x in tc]
            miss = [x for x in new if key(*x) not in cache]
            if miss: pend += miss; status = "pending"; break
            for n, g in new: add(n, g)
        text = m.get("content", "")
        ok = status is None and allmatch(case["answerFacts"], text)
        rows.append({"id": c["id"], "secs": round(time.time() - t1, 1), "was": c["passed"], "now": ok, "status": status or ("pass" if ok else "fail"), "text": text})
        print(f"{'PASS' if ok else (status or 'fail').upper():8} was {'pass' if c['passed'] else 'fail'}  {c['id']}", flush=True)
    json.dump(pend, open(D + "/pending.json", "w"))
    lab = opts.get("label", "run"); json.dump(rows, open(f"{D}/out-{lab}.json", "w"), indent=1)
    print(f"{lab}: {sum(r['now'] for r in rows)}/{len(rows)} pass, {len(pend)} pending tool calls, {round(time.time()-t0)}s")
if __name__ == "__main__": main()
