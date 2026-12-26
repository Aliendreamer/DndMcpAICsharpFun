// Tests for wwwroot/dialog.js (focus of the aria-modal dialogs) against a tiny fake document.
// Run from the repo root:  node --test DndMcpAICsharpFun.Tests/Live/Js/
const test = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');

const handlers = {};
let dialogs = [];
let changed = () => {};

global.document = {
  body: { name: 'body' },
  documentElement: {},
  activeElement: null,
  addEventListener: (type, fn) => { (handlers[type] ||= []).push(fn); },
  querySelectorAll: () => [...dialogs],
};
global.MutationObserver = class {
  constructor(callback) { changed = callback; }
  observe() {}
};
global.KeyboardEvent = class {
  constructor(type, init) { this.type = type; Object.assign(this, init); }
};
require(path.join(__dirname, '..', '..', '..', 'wwwroot', 'dialog.js'));

function fire(type, event) {
  for (const fn of handlers[type] || []) fn(event);
}

function control(name, over = {}) {
  return {
    name,
    isConnected: true,
    tabIndex: 0,
    disabled: false,
    getClientRects: () => [1],
    focus() {
      document.activeElement = this;
      fire('focusin', { target: this });
    },
    ...over,
  };
}

function dialog(...controls) {
  const sent = [];
  const box = control('dialog', {
    tabIndex: -1,
    sent,
    getAttribute: name => (name === 'aria-modal' ? 'true' : null),
    contains: el => el === box || controls.includes(el),
    querySelectorAll: () => controls,
    dispatchEvent: e => { sent.push(e.key); },
  });
  return box;
}

function open(box) { dialogs.push(box); changed(); }

function close(box) {
  dialogs = dialogs.filter(d => d !== box);
  if (box.contains(document.activeElement)) document.activeElement = document.body;
  changed();
}

function press(key, shiftKey = false) {
  let prevented = false;
  fire('keydown', { key, shiftKey, preventDefault: () => { prevented = true; }, stopPropagation() {} });
  return prevented;
}

function scene() {
  dialogs = [];
  changed();
  const opener = control('opener');
  opener.focus();
  const first = control('first');
  const off = control('off', { disabled: true });
  const hidden = control('hidden', { getClientRects: () => [] });
  const middle = control('middle');
  const last = control('last');
  const box = dialog(first, off, middle, last, hidden);
  return { opener, first, middle, last, box };
}

test('a_dialog_that_takes_no_focus_itself_is_given_it', () => {
  const { box } = scene();
  open(box);
  assert.equal(document.activeElement, box);
});

test('tab_stays_inside_the_dialog', () => {
  const { box, first, middle, last } = scene();
  open(box);
  last.focus();
  assert.equal(press('Tab'), true);
  assert.equal(document.activeElement, first);
  assert.equal(press('Tab', true), true);
  assert.equal(document.activeElement, last);
  middle.focus();
  assert.equal(press('Tab'), false);
});

test('focus_that_fell_out_comes_back_with_tab_and_escape_still_reaches_the_dialog', () => {
  const { box, first } = scene();
  open(box);
  document.activeElement = document.body;
  press('Tab');
  assert.equal(document.activeElement, first);
  document.activeElement = document.body;
  press('Escape');
  assert.deepEqual(box.sent, ['Escape']);
});

test('escape_from_inside_is_left_to_the_dialog', () => {
  const { box, middle } = scene();
  open(box);
  middle.focus();
  assert.equal(press('Escape'), false);
  assert.deepEqual(box.sent, []);
});

test('closing_gives_the_focus_back_to_what_opened_it', () => {
  const { opener, box, middle } = scene();
  open(box);
  middle.focus();
  close(box);
  assert.equal(document.activeElement, opener);
});

test('a_dialog_removed_with_its_opener_leaves_the_page_free', () => {
  const { opener, box, middle } = scene();
  open(box);
  middle.focus();
  opener.isConnected = false;
  close(box);
  assert.equal(document.activeElement, document.body);
  assert.equal(press('Tab'), false);
  assert.equal(press('Escape'), false);
});

// A question that is not modal (role="alertdialog" alone): "Delete" and "Cancel".
function question() {
  const confirm = control('Delete', { textContent: 'Delete' });
  const cancel = control('Cancel', { textContent: 'Cancel' });
  const box = dialog(confirm, cancel);
  box.getAttribute = () => null;
  return { confirm, cancel, box };
}

test('a_question_takes_the_focus_on_cancel_leaves_tab_alone_and_gives_it_back', () => {
  dialogs = [];
  changed();
  const opener = control('Clear');
  opener.focus();
  const { box, cancel } = question();
  open(box);
  assert.equal(document.activeElement, cancel);
  assert.equal(press('Tab'), false);
  assert.equal(press('Escape'), false);
  close(box);
  assert.equal(document.activeElement, opener);
});

test('a_tick_box_drawn_again_after_cancel_still_gets_the_focus', () => {
  dialogs = [];
  changed();
  const drawnAgain = control('new box', { tagName: 'INPUT' });
  const label = { isConnected: true, querySelector: () => drawnAgain };
  const opener = control('old box', { tagName: 'INPUT', parentElement: label });
  opener.focus();
  const { box } = question();
  open(box);
  opener.isConnected = false;
  close(box);
  assert.equal(document.activeElement, drawnAgain);
});

test('without_a_dialog_the_keys_are_left_alone', () => {
  dialogs = [];
  changed();
  assert.equal(press('Tab'), false);
});
