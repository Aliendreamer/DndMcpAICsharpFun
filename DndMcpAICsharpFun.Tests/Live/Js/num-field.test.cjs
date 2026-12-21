// Tests for wwwroot/num-field.js: the step math is pure, the click handler runs against a tiny fake document.
// Run from the repo root:  node --test DndMcpAICsharpFun.Tests/Live/Js/
const test = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');
const { nextValue, arrowState, install } = require(path.join(__dirname, '..', '..', '..', 'wwwroot', 'num-field.js'));

test('steps_up_and_down_by_one', () => {
  assert.equal(nextValue('5', '1', '10', '', 1), '6');
  assert.equal(nextValue('5', '1', '10', '', -1), '4');
});

test('clamps_at_min_and_max_and_reports_no_change', () => {
  assert.equal(nextValue('10', '1', '10', '', 1), null);
  assert.equal(nextValue('1', '1', '10', '', -1), null);
  assert.equal(nextValue('0', '1', '10', '', 1), '1');
});

test('empty_starts_from_min_or_zero_clamped', () => {
  assert.equal(nextValue('', '1', '20', '', 1), '1');
  assert.equal(nextValue('', '', '', '', 1), '1');
  assert.equal(nextValue('', '', '', '', -1), '-1');
  assert.equal(nextValue('', '3', '9', '', -1), '3');
  assert.equal(nextValue('', '', '-2', '', 1), '-2');
});

test('honours_step_and_avoids_float_noise', () => {
  assert.equal(nextValue('0.1', '', '', '0.1', 1), '0.2');
  assert.equal(nextValue('5', '', '', '5', 1), '10');
});

test('arrow_state_follows_bounds_and_disabled', () => {
  assert.deepEqual(arrowState('10', '1', '10', false), { up: true, down: false });
  assert.deepEqual(arrowState('1', '1', '10', false), { up: false, down: true });
  assert.deepEqual(arrowState('', '1', '10', false), { up: false, down: false });
  assert.deepEqual(arrowState('5', '1', '10', true), { up: true, down: true });
});

function fakeDoc() {
  const listeners = {};
  const events = [];
  const input = { value: '3', min: '1', max: '5', step: '', disabled: false, readOnly: false, dispatchEvent: e => events.push(e.type) };
  const up = { disabled: false, dataset: { step: '1' } };
  const down = { disabled: false, dataset: { step: '-1' } };
  const wrap = { querySelector: s => s === 'input' ? input : s.includes('"1"') ? up : s.includes('"-1"') ? down : null };
  for (const b of [up, down]) b.closest = s => s === '.num-field' ? wrap : s === '.num-arrows button[data-step]' ? b : null;
  const doc = { addEventListener: (t, fn) => { (listeners[t] ||= []).push(fn); } };
  global.Event = global.Event || class { constructor(t) { this.type = t; } };
  return { doc, listeners, input, up, down, events };
}

test('click_steps_input_raises_input_and_change_and_updates_arrows', () => {
  const h = fakeDoc();
  install(h.doc);
  h.listeners.click[0]({ target: h.up });
  assert.equal(h.input.value, '4');
  assert.deepEqual(h.events, ['input', 'change']);
  h.listeners.click[0]({ target: h.up });
  assert.equal(h.input.value, '5');
  assert.equal(h.up.disabled, true);
  assert.equal(h.down.disabled, false);
});

test('click_does_nothing_on_a_disabled_input', () => {
  const h = fakeDoc();
  h.input.disabled = true;
  install(h.doc);
  h.listeners.click[0]({ target: h.down });
  assert.equal(h.input.value, '3');
  assert.deepEqual(h.events, []);
});
