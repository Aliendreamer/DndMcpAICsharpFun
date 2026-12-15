// Live updates: one SignalR connection per tab, shared by the menu's invite count and the open page.
// Registrations are counted per campaign. The page's C# component gets calls back through its DotNetObjectReference:
//   OnCatchUp()                       reload everything
//   OnCampaignChanged(part, itemId)   one part of the campaign changed (the part name is parsed in C#)
//   OnInvitesChanged()                the pending invites changed (also the catch-up of a page with no campaign)
// A failure here never reaches a page: errors are swallowed, with at most one console warning per outage.
(function (root) {
    'use strict';

    const HUB_PATH = '/hubs/live';
    const RETRY_PAUSES_MS = [0, 2000, 5000, 10000, 30000]; // then 30 s for ever
    const REFUSED_RETRY_MS = 30000;
    const STABLE_AFTER_MS = 60000;
    const CALL_TIMEOUT_MS = 15000;
    const MAX_CALL_FAILURES = 10;                          // about four minutes, longer than Blazor keeps a lost page
    const MEMBERS = 'Members';

    const pauseFor = n => RETRY_PAUSES_MS[Math.min(n, RETRY_PAUSES_MS.length - 1)];

    function createLive(env) {
        const regs = new Map();          // token -> { ref, campaignId (number | null), failures, again, calls }
        const joined = new Set();        // campaign ids joined on the current connection
        const refused = new Set();       // campaign ids whose join was refused and is retried
        const joining = new Map();       // campaign id -> pending join promise
        let nextToken = 1;
        let sess = null;                 // { conn, up, closes, upAt }
        let retryTimer = null;
        let outageWarned = false;

        function warnOnce(message, err) {
            if (outageWarned) return;
            outageWarned = true;
            try { env.warn(message, err); } catch (e) { /* nothing to do */ }
        }

        const hasCampaign = cid => { for (const r of regs.values()) if (r.campaignId === cid) return true; return false; };
        const tokensOf = cid => [...regs.entries()].filter(([, r]) => r.campaignId === cid).map(([t]) => t);

        // After a network drop this connection can be back before Blazor's own. A call then fails, or never answers, and its
        // change is lost: the page gets a catch-up later. Only a page that stays away is dropped.
        function send(token, method, ...args) {
            const reg = regs.get(token);
            if (!reg) return;
            let timer = null;
            const answered = () => { if (timer === null) return false; env.clearTimeout(timer); timer = null; reg.calls.delete(answered); return true; };
            timer = env.setTimeout(() => { if (answered()) callFailed(token); }, CALL_TIMEOUT_MS);
            reg.calls.add(answered);
            let p;
            try { p = reg.ref.invokeMethodAsync(method, ...args); } catch (e) { p = Promise.reject(e); }
            Promise.resolve(p).then(
                () => { if (answered()) reg.failures = 0; },
                () => { if (answered()) callFailed(token); });
        }

        function callFailed(token) {
            const reg = regs.get(token);
            if (!reg || reg.again !== null) return; // gone, or a catch-up is already on its way
            if (reg.failures >= MAX_CALL_FAILURES) { unregister(token); return; }
            reg.again = env.setTimeout(() => { reg.again = null; catchUp(token); }, pauseFor(++reg.failures));
        }

        function catchUp(token) {
            const reg = regs.get(token);
            if (reg) send(token, reg.campaignId === null ? 'OnInvitesChanged' : 'OnCatchUp');
        }

        const catchUpCampaign = cid => tokensOf(cid).forEach(catchUp);

        function sleep(ms) {
            return new Promise(resolve => { env.setTimeout(resolve, ms); });
        }

        // null: the call failed (not a refusal). true / false: the hub's answer.
        function tryJoin(my, cid) {
            const pending = joining.get(cid);
            if (pending) return pending;
            const p = (async () => {
                let answer = null;
                try {
                    const ok = await my.conn.invoke('JoinCampaign', cid);
                    answer = ok === true;
                } catch (e) { answer = null; }
                if (sess !== my) return answer;
                if (answer === true) {
                    joined.add(cid);
                    if (!hasCampaign(cid)) leave(my, cid);
                } else {
                    joined.delete(cid);
                }
                return answer;
            })().finally(() => { if (joining.get(cid) === p) joining.delete(cid); });
            joining.set(cid, p);
            return p;
        }

        function leave(my, cid) {
            if (!my || !my.up) return;
            try { Promise.resolve(my.conn.invoke('LeaveCampaign', cid)).catch(() => {}); } catch (e) { /* ignore */ }
        }

        function addRefused(cid) {
            const added = !refused.has(cid);
            refused.add(cid);
            scheduleRetry();
            return added;
        }

        function scheduleRetry() {
            if (retryTimer !== null || refused.size === 0 || !sess) return;
            retryTimer = env.setTimeout(retryTick, REFUSED_RETRY_MS);
        }

        async function retryTick() {
            retryTimer = null;
            const my = sess;
            if (!my || !my.up) return; // onUp starts the retries again
            for (const cid of [...refused]) {
                if (!hasCampaign(cid)) { refused.delete(cid); continue; }
                const ok = await tryJoin(my, cid);
                if (sess !== my) return;
                if (ok === true && refused.delete(cid)) catchUpCampaign(cid);
            }
            scheduleRetry();
        }

        async function onUp(my) {
            // a fresh connection has no groups
            joined.clear(); refused.clear(); joining.clear();
            const ids = new Set([...regs.values()].map(r => r.campaignId).filter(id => id !== null));
            await Promise.all([...ids].map(async cid => {
                const ok = await tryJoin(my, cid);
                if (ok !== true) refused.add(cid);
            }));
            if (sess !== my || !my.up) return;
            for (const token of [...regs.keys()]) catchUp(token);
            scheduleRetry();
        }

        async function rejoin(my, cid) {
            const ok = await tryJoin(my, cid);
            if (sess !== my || !hasCampaign(cid)) return;
            if (ok === true) {
                // only a join that was refused before is news to the page
                if (refused.delete(cid)) catchUpCampaign(cid);
            } else if (addRefused(cid) && ok === false) {
                catchUpCampaign(cid);
            }
        }

        function onCampaignChanged(my, cid, part, itemId) {
            for (const token of tokensOf(cid)) send(token, 'OnCampaignChanged', part, itemId === undefined ? null : itemId);
            if (part === MEMBERS && hasCampaign(cid)) rejoin(my, cid);
        }

        function wire(my) {
            const c = my.conn;
            c.on('campaignChanged', (cid, part, itemId) => { if (sess === my) onCampaignChanged(my, Number(cid), part, itemId); });
            c.on('invitesChanged', () => {
                if (sess !== my) return;
                for (const [token, r] of regs) if (r.campaignId === null) send(token, 'OnInvitesChanged');
            });
            c.onreconnecting(err => {
                if (sess !== my) return;
                my.up = false;
                warnOnce('Live updates are paused: the connection dropped.', err);
            });
            c.onreconnected(() => {
                if (sess !== my) return;
                my.up = true; my.upAt = env.now(); outageWarned = false;
                onUp(my);
            });
            c.onclose(err => {
                if (sess !== my) return;
                my.up = false;
                warnOnce('Live updates are paused: the connection closed.', err);
                if (my.upAt !== null && env.now() - my.upAt > STABLE_AFTER_MS) my.closes = 0;
                startLoop(my, my.closes++);
            });
        }

        // start (or start again) until it works or nobody is listening any more
        async function startLoop(my, failures) {
            let attempt = failures;
            let first = failures > 0;
            while (sess === my && regs.size > 0) {
                if (first) { await sleep(pauseFor(attempt - 1)); first = false; if (sess !== my) return; }
                try {
                    if (!my.conn) { my.conn = env.buildConnection({ nextRetryDelayInMilliseconds: ctx => pauseFor(ctx.previousRetryCount) }); wire(my); }
                    await my.conn.start();
                    if (sess !== my) { try { await my.conn.stop(); } catch (e) { /* ignore */ } return; }
                    my.up = true; my.upAt = env.now(); outageWarned = false;
                    onUp(my);
                    return;
                } catch (e) {
                    warnOnce('Live updates are unavailable: the connection could not be started.', e);
                    await sleep(pauseFor(attempt++));
                }
            }
        }

        function ensureStarted() {
            if (sess) return;
            const my = { conn: null, up: false, closes: 0, upAt: null };
            sess = my;
            startLoop(my, 0);
        }

        function stopSession() {
            const my = sess;
            sess = null;
            joined.clear(); refused.clear(); joining.clear();
            if (retryTimer !== null) { env.clearTimeout(retryTimer); retryTimer = null; }
            outageWarned = false;
            if (my && my.conn) { try { Promise.resolve(my.conn.stop()).catch(() => {}); } catch (e) { /* ignore */ } }
        }

        async function afterRegister(my, token) {
            const reg = regs.get(token);
            if (!reg) return;
            const cid = reg.campaignId;
            if (cid !== null && !joined.has(cid) && !refused.has(cid)) {
                const ok = await tryJoin(my, cid);
                if (!regs.has(token) || sess !== my) return;
                if (ok !== true) addRefused(cid);
            }
            catchUp(token);
        }

        function register(ref, campaignId) {
            const token = nextToken++;
            try {
                regs.set(token, { ref, campaignId: campaignId === null || campaignId === undefined ? null : Number(campaignId), failures: 0, again: null, calls: new Set() });
                ensureStarted();
                // not up yet: onUp joins and sends the catch-up
                if (sess && sess.up) afterRegister(sess, token);
            } catch (e) {
                warnOnce('Live updates are unavailable.', e);
            }
            return token;
        }

        function unregister(token) {
            try {
                const reg = regs.get(token);
                if (!reg) return;
                regs.delete(token);
                for (const answered of [...reg.calls]) answered();
                if (reg.again !== null) { env.clearTimeout(reg.again); reg.again = null; }
                const cid = reg.campaignId;
                if (cid !== null && !hasCampaign(cid)) {
                    // a join still running was sent before this leave: a page that registers next must send its own
                    joined.delete(cid); refused.delete(cid); joining.delete(cid);
                    leave(sess, cid);
                }
                if (regs.size === 0) stopSession();
            } catch (e) { /* never break a page */ }
        }

        return { register, unregister };
    }

    if (typeof module !== 'undefined' && module.exports) {
        module.exports = { createLive };
    }
    if (typeof window !== 'undefined' && root === window) {
        root.dndLive = createLive({
            buildConnection: policy => new root.signalR.HubConnectionBuilder()
                .withUrl(HUB_PATH)
                .withAutomaticReconnect(policy)
                .build(),
            setTimeout: (fn, ms) => root.setTimeout(fn, ms),
            clearTimeout: id => root.clearTimeout(id),
            warn: (message, err) => console.warn(message, err),
            now: () => Date.now(),
        });
    }
})(typeof window !== 'undefined' ? window : globalThis);
