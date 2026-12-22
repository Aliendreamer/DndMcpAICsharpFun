// Tests for the Enter-to-send helper in wwwroot/app.js, against a tiny fake window and document.
// Run from the repo root:  node --test DndMcpAICsharpFun.Tests/Live/Js/
const test = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');

const listeners = [];
global.window = { matchMedia: () => ({}) };
global.document = { addEventListener: (type, fn) => { if (type === 'keydown') listeners.push(fn); } };
require(path.join(__dirname, '..', '..', '..', 'wwwroot', 'app.js'));

function press(over, marked = true) {
  let prevented = false;
  const event = {
    key: 'Enter', shiftKey: false, isComposing: false,
    target: { matches: s => marked && s === 'textarea[data-enter-sends]' },
    preventDefault: () => { prevented = true; },
    ...over,
  };
  for (const fn of listeners) fn(event);
  return prevented;
}

test('enter_in_a_box_that_sends_adds_no_newline', () => {
  assert.equal(press({}), true);
});

test('shift_enter_still_adds_a_newline', () => {
  assert.equal(press({ shiftKey: true }), false);
});

test('enter_that_ends_an_ime_composition_is_left_alone', () => {
  assert.equal(press({ isComposing: true }), false);
});

test('other_keys_and_other_fields_are_left_alone', () => {
  assert.equal(press({ key: 'a' }), false);
  assert.equal(press({}, false), false);
});
