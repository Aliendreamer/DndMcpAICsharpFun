// Tests for wwwroot/dice-box.js: pure functions run under node, no DOM.
// Run from the repo root:  node --test DndMcpAICsharpFun.Tests/Live/Js/
import test from 'node:test';
import assert from 'node:assert/strict';
import { layout, dieSize, dieSvg, play } from '../../../wwwroot/dice-box.js';

function noOverlap(ps, size) {
  for (let i = 0; i < ps.length; i++)
    for (let j = i + 1; j < ps.length; j++)
      assert.ok(Math.hypot(ps[i].x - ps[j].x, ps[i].y - ps[j].y) >= size - 1e-9, `dice ${i} and ${j} overlap`);
}
function inside(ps, size, w, h) {
  for (const p of ps) {
    assert.ok(p.x >= 0 && p.y >= 0 && p.x + size <= w + 1e-9 && p.y + size <= h + 1e-9, 'die outside the area');
  }
}

test('layout_8_dice', () => {
  const ps = layout(8, 600, 300, 7);
  assert.equal(ps.length, 8);
  noOverlap(ps, dieSize(600, 300, 8));
  inside(ps, dieSize(600, 300, 8), 600, 300);
  assert.deepEqual(layout(8, 600, 300, 7), ps);
  assert.notDeepEqual(layout(8, 600, 300, 8), ps);
});

test('layout_100_dice', () => {
  const ps = layout(100, 390, 220, 3);
  assert.equal(ps.length, 40);
  const s = dieSize(390, 220, 40);
  noOverlap(ps, s);
  inside(ps, s, 390, 220);
});

test('layout_rejects_bad_input', () => {
  assert.deepEqual(layout(0, 300, 200, 1), []);
  assert.throws(() => layout(3, -1, 200, 1));
  assert.throws(() => layout(Number.NaN, 300, 200, 1));
});

test('dieSvg_contains_the_face_for_every_size', () => {
  for (const [sides, face] of [[4, 3], [6, 5], [8, 7], [10, 9], [12, 11], [20, 17]]) {
    const svg = dieSvg(48, face, { sides, tone: sides === 20 ? 'bone' : 'sapphire' });
    assert.ok(svg.startsWith('<svg'));
    assert.ok(svg.includes(`>${face}<`), `d${sides} shows ${face}`);
    assert.ok(svg.includes('role="img"'));
    assert.ok(svg.includes(`aria-label="d${sides} showing ${face}"`));
  }
});

test('dieSvg_rejects_bad_input', () => {
  assert.throws(() => dieSvg(48, '<script>', { sides: 20 }));
  assert.throws(() => dieSvg(48, 3, { sides: 7 }));
  assert.throws(() => dieSvg(0, 3, { sides: 6 }));
});

test('a_plot_die_shows_its_sign_and_what_it_adds', () => {
  const plain = dieSvg(48, 0, { sides: 6, sign: 'opportunity' });
  assert.ok(plain.includes('die-sign--opportunity') && !plain.includes('<text'));
  const adds = dieSvg(48, 4, { sides: 6, sign: 'complication' });
  assert.ok(adds.includes('die-sign--complication') && adds.includes('>4<'));
  assert.ok(!dieSvg(48, 0, { sides: 6, sign: 'blank' }).includes('die-sign--'));
  assert.ok(dieSvg(48, 5, { sides: 6, sign: null }).includes('>5<'), 'the page sends null for an ordinary die');
  assert.throws(() => dieSvg(48, 0, { sides: 6, sign: '<script>' }));
  assert.throws(() => dieSvg(48, '<script>', { sides: 6, sign: 'blank' }));
});

test('a_row_draws_every_die_in_line_and_dims_the_one_that_does_not_count', async () => {
  const el = { innerHTML: '', classList: { add() {}, remove() {} } };
  await play(el, [{ sides: 20, face: 17 }, { sides: 20, face: 4, out: true }, { sides: 6, face: 0, sign: 'blank' }], { row: true });
  assert.equal(el.innerHTML.match(/<svg/g).length, 3);
  assert.equal(el.innerHTML.match(/die-out/g).length, 1);
  assert.ok(!el.innerHTML.includes('left:'));
  // Each die paints with its own gradient: one in a closed tab would leave the others unpainted.
  const ids = [...el.innerHTML.matchAll(/id="([^"]+)"/g)].map(m => m[1]);
  assert.equal(new Set(ids).size, 3);
});

test('damage_without_a_real_die_does_not_take_the_other_dice_away', async () => {
  const el = { innerHTML: '', classList: { add() {}, remove() {} } };
  await play(el, [{ sides: 20, face: 8 }, { sides: 1, face: 1 }], { row: true });
  assert.equal(el.innerHTML.match(/<svg/g).length, 1);
});

test('no_die_lies_upside_down_where_16_reads_as_91', () => {
  for (let seed = 0; seed < 50; seed++)
    for (const p of layout(10, 390, 220, seed)) assert.ok(Math.abs(p.rotation) <= 30, `${p.rotation} degrees`);
});

test('a_few_dice_are_big_enough_to_read_and_still_fit', () => {
  for (const [w, h] of [[290, 140], [340, 140], [900, 400]])
    for (const n of [1, 2, 3, 4]) {
      const s = dieSize(w, h, n);
      assert.ok(s >= 40, `${n} dice in ${w}x${h} are ${s}px`);
      noOverlap(layout(n, w, h, 5), s);
      inside(layout(n, w, h, 5), s, w, h);
    }
});

test('d100_shows_tens_and_units', () => {
  const a = dieSvg(48, 47, { sides: 100 });
  assert.ok(a.includes('>40<') && a.includes('>7<'));
  assert.ok(a.includes('aria-label="d100 showing 47"'));
  const b = dieSvg(48, 100, { sides: 100 });
  assert.ok(b.includes('>00<') && b.includes('>0<'));
  const c = dieSvg(48, 5, { sides: 100 });
  assert.ok(c.includes('>00<') && c.includes('>5<'));
});

test('d100_fits_its_square_cell', () => {
  const svg = dieSvg(48, 47, { sides: 100 });
  assert.ok(svg.includes('width="48" height="48"'));
});

test('reduced_motion_resolves_at_once', async () => {
  const el = { children: [], innerHTML: '', classList: { add() {}, remove() {} }, appendChild(c) { this.children.push(c); } };
  const t0 = Date.now();
  await play(el, [{ sides: 20, face: 17 }], { reducedMotion: true });
  assert.ok(Date.now() - t0 < 100);
});

test('prefersReducedMotion is false without a browser and follows matchMedia', async () => {
  const { prefersReducedMotion } = await import('../../../wwwroot/dice-box.js');
  assert.equal(prefersReducedMotion(), false);
  globalThis.matchMedia = q => ({ matches: q.includes('reduce') });
  try { assert.equal(prefersReducedMotion(), true); } finally { delete globalThis.matchMedia; }
});
