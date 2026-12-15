// Tests for wwwroot/live.js with a fake connection and fake timers. No browser, no npm package.
// Run from the repo root:  node --test DndMcpAICsharpFun.Tests/Live/Js/
const test = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');
const { createLive } = require(path.join(__dirname, '..', '..', '..', 'wwwroot', 'live.js'));

const flush = async () => { for (let i = 0; i < 20; i++) await new Promise(r => setImmediate(r)); };

function harness({ joinResult = () => true, startFails = 0, buildThrows = false } = {}) {
  const h = { conns: [], warns: [], now: 0, timers: [], nextTimer: 1, calls: [], joinResult, startFails };
  h.setTimeout = (fn, ms) => { const id = h.nextTimer++; h.timers.push({ id, at: h.now + ms, fn }); return id; };
  h.clearTimeout = id => { h.timers = h.timers.filter(t => t.id !== id); };
  h.advance = async ms => {
    const end = h.now + ms;
    for (;;) {
      await flush();
      const due = h.timers.filter(t => t.at <= end).sort((a, b) => a.at - b.at || a.id - b.id)[0];
      if (!due) break;
      h.timers = h.timers.filter(t => t !== due);
      h.now = Math.max(h.now, due.at);
      due.fn();
    }
    h.now = end;
    await flush();
  };
  h.buildConnection = () => {
    if (buildThrows) throw new Error('signalR missing');
    const handlers = {};
    const conn = {
      starts: 0, stops: 0, invokes: [],
      on: (n, f) => { handlers[n] = f; },
      onreconnecting: f => { handlers.reconnecting = f; },
      onreconnected: f => { handlers.reconnected = f; },
      onclose: f => { handlers.close = f; },
      start: async () => { conn.starts++; if (h.startFails > 0) { h.startFails--; throw new Error('down'); } },
      stop: async () => { conn.stops++; },
      invoke: async (name, ...args) => { conn.invokes.push([name, ...args]); return name === 'JoinCampaign' ? h.joinResult(args[0], conn) : undefined; },
      fire: (n, ...a) => handlers[n](...a),
    };
    h.conns.push(conn);
    return conn;
  };
  h.warn = (...a) => h.warns.push(a);
  h.live = createLive({ buildConnection: h.buildConnection, setTimeout: h.setTimeout, clearTimeout: h.clearTimeout, warn: h.warn, now: () => h.now });
  h.ref = (opts = {}) => {
    const r = { calls: [], gone: false, invokeMethodAsync: async (name, ...a) => { if (r.gone) throw new Error('disposed'); r.calls.push([name, ...a]); } };
    return r;
  };
  h.joins = conn => conn.invokes.filter(i => i[0] === 'JoinCampaign');
  return h;
}

test('a campaign page joins, then gets one catch-up', async () => {
  const h = harness(); const ref = h.ref();
  h.live.register(ref, 5); await flush();
  assert.deepEqual(h.joins(h.conns[0]), [['JoinCampaign', 5]]);
  assert.deepEqual(ref.calls, [['OnCatchUp']]);
});

test('a page without a campaign only listens for invites and gets an invites catch-up', async () => {
  const h = harness(); const ref = h.ref();
  h.live.register(ref, null); await flush();
  assert.equal(h.joins(h.conns[0]).length, 0);
  assert.deepEqual(ref.calls, [['OnInvitesChanged']]);
  h.conns[0].fire('invitesChanged'); await flush();
  assert.deepEqual(ref.calls.at(-1), ['OnInvitesChanged']);
});

test('registrations are counted: one join, leave with the last', async () => {
  const h = harness(); const a = h.ref(), b = h.ref();
  const ta = h.live.register(a, 5); await flush();
  const tb = h.live.register(b, 5); await flush();
  assert.equal(h.joins(h.conns[0]).length, 1);
  assert.deepEqual(b.calls, [['OnCatchUp']]);
  h.live.unregister(ta); await flush();
  assert.equal(h.conns[0].invokes.filter(i => i[0] === 'LeaveCampaign').length, 0);
  h.live.unregister(tb); await flush();
  assert.deepEqual(h.conns[0].invokes.filter(i => i[0] === 'LeaveCampaign'), [['LeaveCampaign', 5]]);
  assert.equal(h.conns[0].stops, 1);
});

test('unregistering something already gone is harmless', async () => {
  const h = harness(); const t = h.live.register(h.ref(), 5); await flush();
  h.live.unregister(t); h.live.unregister(t); h.live.unregister(999);
});

test('campaignChanged goes to that campaign only; the part name passes through unchanged', async () => {
  const h = harness(); const a = h.ref(), b = h.ref();
  h.live.register(a, 5); h.live.register(b, 6); await flush();
  a.calls.length = 0; b.calls.length = 0;
  h.conns[0].fire('campaignChanged', 5, 'Notes', 12); await flush();
  assert.deepEqual(a.calls, [['OnCampaignChanged', 'Notes', 12]]);
  assert.deepEqual(b.calls, []);
  h.conns[0].fire('campaignChanged', 5, 'Wibble', null); await flush();
  assert.deepEqual(a.calls.at(-1), ['OnCampaignChanged', 'Wibble', null]);
});

test('a Members message joins again; success adds no catch-up', async () => {
  const h = harness(); const a = h.ref();
  h.live.register(a, 5); await flush(); a.calls.length = 0;
  h.conns[0].fire('campaignChanged', 5, 'Members', null); await flush();
  assert.equal(h.joins(h.conns[0]).length, 2);
  assert.deepEqual(a.calls, [['OnCampaignChanged', 'Members', null]]);
});

test('a refused join: one catch-up, retried every 30 s without more, a later success catches up', async () => {
  let ok = false;
  const h = harness({ joinResult: () => ok }); const a = h.ref();
  h.live.register(a, 5); await flush();
  assert.deepEqual(a.calls, [['OnCatchUp']]);
  await h.advance(30000); await h.advance(30000); await h.advance(30000);
  assert.equal(h.joins(h.conns[0]).length, 4);
  assert.deepEqual(a.calls, [['OnCatchUp']]);
  ok = true;
  await h.advance(30000);
  assert.deepEqual(a.calls, [['OnCatchUp'], ['OnCatchUp']]);
  await h.advance(120000);
  assert.equal(h.joins(h.conns[0]).length, 5);
});

test('no retry once the page is gone', async () => {
  const h = harness({ joinResult: () => false });
  const t = h.live.register(h.ref(), 5); await flush();
  h.live.register(h.ref(), null); await flush();
  h.live.unregister(t);
  await h.advance(90000);
  assert.equal(h.joins(h.conns[0]).length, 1);
});

test('a Members re-join that is refused sends one catch-up and then retries quietly', async () => {
  let ok = true;
  const h = harness({ joinResult: () => ok }); const a = h.ref();
  h.live.register(a, 5); await flush(); a.calls.length = 0;
  ok = false;
  h.conns[0].fire('campaignChanged', 5, 'Members', null); await flush();
  assert.deepEqual(a.calls, [['OnCampaignChanged', 'Members', null], ['OnCatchUp']]);
  h.conns[0].fire('campaignChanged', 5, 'Members', null); await flush();
  assert.equal(a.calls.filter(c => c[0] === 'OnCatchUp').length, 1);
});

test('after a reconnect it joins again and sends a catch-up', async () => {
  const h = harness(); const a = h.ref(), m = h.ref();
  h.live.register(a, 5); h.live.register(m, null); await flush();
  a.calls.length = 0; m.calls.length = 0;
  h.conns[0].fire('reconnecting', new Error('x'));
  h.conns[0].fire('reconnected'); await flush();
  assert.equal(h.joins(h.conns[0]).length, 2);
  assert.deepEqual(a.calls, [['OnCatchUp']]);
  assert.deepEqual(m.calls, [['OnInvitesChanged']]);
});

test('a failed start retries after 0, 2, 5, 10, 30, 30 seconds with one warning', async () => {
  const h = harness({ startFails: 6 });
  h.live.register(h.ref(), 5); await flush();
  const c = h.conns[0];
  assert.equal(c.starts, 1);
  await h.advance(0); assert.equal(c.starts, 2);
  await h.advance(1999); assert.equal(c.starts, 2);
  await h.advance(1); assert.equal(c.starts, 3);
  await h.advance(5000); assert.equal(c.starts, 4);
  await h.advance(10000); assert.equal(c.starts, 5);
  await h.advance(30000); assert.equal(c.starts, 6);
  await h.advance(30000); assert.equal(c.starts, 7);
  assert.equal(h.warns.length, 1);
  assert.equal(h.joins(c).length, 1);
});

test('one warning per outage, and a new outage warns again', async () => {
  const h = harness({ startFails: 1 });
  h.live.register(h.ref(), 5); await flush(); await h.advance(0);
  assert.equal(h.warns.length, 1);
  h.conns[0].fire('reconnecting', new Error('x')); await flush();
  h.conns[0].fire('reconnecting', new Error('x')); await flush();
  assert.equal(h.warns.length, 2);
  h.conns[0].fire('reconnected'); await flush();
  h.conns[0].fire('reconnecting', new Error('x')); await flush();
  assert.equal(h.warns.length, 3);
});

test('a closed connection starts again', async () => {
  const h = harness(); h.live.register(h.ref(), 5); await flush();
  h.conns[0].fire('close', new Error('aborted')); await h.advance(0);
  assert.equal(h.conns[0].starts, 2);
  assert.equal(h.joins(h.conns[0]).length, 2);
});

test('a hub that cannot be reached never throws into the page', async () => {
  const h = harness({ buildThrows: true });
  const t = h.live.register(h.ref(), 5); await flush();
  assert.equal(typeof t, 'number');
  await h.advance(60000);
  assert.equal(h.warns.length, 1);
  h.live.unregister(t);
});

test("a page that cannot be reached for a moment gets a catch-up when it is back", async () => {
  const h = harness(); const a = h.ref();
  h.live.register(a, 5); await flush(); a.calls.length = 0;
  a.gone = true;
  h.conns[0].fire('campaignChanged', 5, 'Notes', null); await flush();
  await h.advance(2000);
  a.gone = false;
  await h.advance(5000);
  assert.deepEqual(a.calls, [['OnCatchUp']]);
  h.conns[0].fire('campaignChanged', 5, 'Log', null); await flush();
  assert.deepEqual(a.calls.at(-1), ['OnCampaignChanged', 'Log', null]);
});

test('a call that never answers counts as failed after 15 s', async () => {
  const h = harness(); const a = h.ref();
  h.live.register(a, 5); await flush(); a.calls.length = 0;
  const real = a.invokeMethodAsync;
  a.invokeMethodAsync = () => new Promise(() => {});
  h.conns[0].fire('campaignChanged', 5, 'Notes', null); await flush();
  a.invokeMethodAsync = real;
  await h.advance(16999);
  assert.deepEqual(a.calls, []);
  await h.advance(1);
  assert.deepEqual(a.calls, [['OnCatchUp']]);
});

test('an answered call leaves no timer behind', async () => {
  const h = harness(); const a = h.ref();
  h.live.register(a, 5); await flush();
  h.conns[0].fire('campaignChanged', 5, 'Notes', null); await flush();
  assert.equal(h.timers.length, 0);
});

test('a page that stays away is given up after ten tries', async () => {
  const h = harness(); const a = h.ref(); const keep = h.ref();
  h.live.register(keep, null); h.live.register(a, 5); await flush();
  a.gone = true;
  h.conns[0].fire('campaignChanged', 5, 'Notes', null); await flush();
  await h.advance(10 * 60000);
  assert.deepEqual(h.conns[0].invokes.at(-1), ['LeaveCampaign', 5]);
  assert.equal(h.timers.length, 0);
});

test('M12: a page that registers after another left mid-join joins again instead of reusing the join sent before the leave', async () => {
  let release;
  let first = true;
  const h = harness({ joinResult: () => { if (first) { first = false; return new Promise(r => { release = () => r(true); }); } return true; } });
  const a = h.ref(), b = h.ref();
  h.live.register(h.ref(), null);                    // the menu's invite listener keeps the connection
  const ta = h.live.register(a, 5); await flush();   // join 1 is still running
  h.live.unregister(ta); await flush();              // leave is sent after join 1
  h.live.register(b, 5); await flush();              // must send join 2, not wait on join 1
  release(); await flush();
  assert.equal(h.joins(h.conns[0]).length, 2);
  assert.ok(b.calls.length >= 1 && b.calls.every(c => c[0] === 'OnCatchUp'));
});
