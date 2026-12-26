// Tests for wwwroot/focus.js (Escape on a small question, where the focus goes, the skip link) against a tiny fake
// document.   Run from the repo root:  node --test DndMcpAICsharpFun.Tests/Live/Js/
const test = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');

const handlers = {};
let changed = () => {};
let main = null;
let skip = null;

global.document = {
  body: { name: 'body' },
  documentElement: {},
  activeElement: null,
  addEventListener: (type, fn) => { (handlers[type] ||= []).push(fn); },
  querySelector: selector => ({ '#main': main, '[data-skip]': skip })[selector] ?? null,
};
global.MutationObserver = class {
  constructor(callback) { changed = callback; }
  observe() {}
};
require(path.join(__dirname, '..', '..', '..', 'wwwroot', 'focus.js'));

function fire(type, event) {
  for (const fn of handlers[type] || []) fn(event);
}

// Elements: enough of the DOM for the selectors the script uses (tag, .class and [attr="value"] lists).
function matchesOne(el, selector) {
  const m = /^([a-z0-9-]*)(\.[\w-]+)?(?:\[([\w-]+)(?:="([^"]*)")?\])?$/.exec(selector.trim());
  if (!m) return false;
  const [, tag, cls, attr, value] = m;
  if (tag && el.tag !== tag) return false;
  if (cls && !(el.attrs.class ?? '').split(' ').includes(cls.slice(1))) return false;
  if (attr && (!(attr in el.attrs) || (value !== undefined && el.attrs[attr] !== value))) return false;
  return Boolean(tag || cls || attr);
}

function el(tag, attrs = {}, ...children) {
  const node = {
    tag,
    attrs,
    disabled: false,
    tabIndex: 0,
    isConnected: true,
    parentElement: null,
    clicks: 0,
    childNodes: children,
    get textContent() { return this.childNodes.map(c => (typeof c === 'string' ? c : c.textContent)).join(''); },
    get all() {
      return this.childNodes.filter(c => typeof c !== 'string').flatMap(c => [c, ...c.all]);
    },
    getAttribute(name) { return this.attrs[name] ?? null; },
    getClientRects: () => [1],
    matches(selector) { return selector.split(',').some(s => matchesOne(this, s)); },
    closest(selector) {
      for (let n = this; n; n = n.parentElement) if (n.matches(selector)) return n;
      return null;
    },
    contains(other) { return other === this || this.all.includes(other); },
    querySelectorAll(selector) {
      if (selector.includes(':')) throw new Error(`no pseudo classes here: ${selector}`);
      return this.all.filter(n => n.matches(selector));
    },
    querySelector(selector) { return this.querySelectorAll(selector)[0] ?? null; },
    click() { this.clicks++; },
    focus() {
      document.activeElement = this;
      fire('focusin', { target: this });
    },
  };
  for (const c of children) if (typeof c !== 'string') c.parentElement = node;
  return node;
}

const button = text => el('button', {}, text);

function escape(at, over = {}) {
  at.focus();
  const event = { key: 'Escape', target: at, defaultPrevented: false, repeat: false, ...over };
  event.preventDefault = () => { event.defaultPrevented = true; };
  fire('keydown', event);
  return event.defaultPrevented;
}

test('Escape presses Cancel or Keep of the question around the focus, never the confirming button', () => {
  for (const word of ['Cancel', 'Keep']) {
    const confirm = button('Delete');
    const back = button(word);
    el('div', {}, el('div', {}, el('p', {}, 'Delete the tower'), el('div', {}, confirm, back)));
    for (const from of [confirm, back]) assert.equal(escape(from), true);
    assert.equal(back.clicks, 2);
    assert.equal(confirm.clicks, 0);
  }
});

test('Escape never closes a form in which something can be typed or picked', () => {
  const forms = [
    // the buttons' row, with the field beside it
    (save, cancel) => el('div', {}, el('input'), el('div', {}, save, cancel)),
    // the field further up than the row's own parent holds the other part
    (save, cancel) => el('form', {}, el('div', {}, el('label', {}, el('select'))), el('p', {}, save, cancel)),
    // the field in the row itself
    (save, cancel) => el('div', {}, el('textarea'), save, cancel),
    // a question that asks for a name to be typed
    (save, cancel) => el('div', { role: 'alert' }, el('span', {}, 'Delete it?'), el('input'), el('div', {}, save, cancel)),
    // a row that says something, but asks nothing: still the form's row
    (save, cancel) => el('div', {}, el('input'), el('div', {}, el('span', {}, 'Saving'), save, cancel)),
  ];
  for (const form of forms) {
    const save = button('Save');
    const cancel = button('Cancel');
    form(save, cancel);
    for (const from of [save, cancel]) assert.equal(escape(from), false);
    assert.equal(cancel.clicks + save.clicks, 0);
  }
});

test('a question that asks itself is answered also beside a field of something else', () => {
  const shapes = [
    (ok, cancel) => el('div', {}, el('input'), el('span', {}, el('span', {}, 'Remove the map?'), ok, cancel)),
    (ok, cancel) => el('div', {}, el('input'), el('div', { role: 'alertdialog' }, el('p', {}, 'Sure'), ok, cancel)),
  ];
  for (const shape of shapes) {
    const ok = button('Remove');
    const cancel = button('Cancel');
    shape(ok, cancel);
    assert.equal(escape(ok), true);
    assert.equal(cancel.clicks, 1);
    assert.equal(ok.clicks, 0);
  }
});

test('Escape does nothing where someone else answers it, or nothing may be pressed', () => {
  const cases = [
    { wrap: q => el('div', { 'aria-modal': 'true' }, q) },
    { event: { defaultPrevented: true } },
    { disabled: true },
  ];
  for (const c of cases) {
    const ok = button('Delete');
    const cancel = button('Cancel');
    const question = el('div', {}, ok, cancel);
    (c.wrap ?? (q => el('div', {}, q)))(question);
    cancel.disabled = c.disabled ?? false;
    escape(ok, c.event);
    assert.equal(cancel.clicks, 0);
  }

  const waiting = button('Cancel'); // a lone "Cancel" answers no question
  el('div', {}, el('p', {}, 'Waiting for the DM', waiting));
  assert.equal(escape(waiting), false);
  assert.equal(waiting.clicks, 0);
});

test('a question that took a button\'s place gets the focus on Cancel or Keep, never on the confirming button', () => {
  for (const word of ['Cancel', 'Keep']) {
    const remove = button('Remove');
    const box = el('span', {}, remove);
    fire('keydown', { key: 'Enter' });
    remove.focus();

    const confirm = button('Confirm remove');
    const back = button(word);
    remove.isConnected = false;
    box.childNodes = [confirm, back];
    confirm.parentElement = back.parentElement = box;
    document.activeElement = document.body;
    changed();

    assert.equal(document.activeElement, back);
  }
});

// This one runs first of those that press Tab: the script counts from the page's load.
test('the first Tab of a loaded page reaches the skip link, also from the focused heading; a later one is left alone', () => {
  const link = el('a', { 'data-skip': '' }, 'Skip to content');
  skip = link;
  document.activeElement = document.body; // where the router's heading was before it was drawn again
  const tab = () => {
    let prevented = false;
    fire('keydown', { key: 'Tab', shiftKey: false, target: document.activeElement, preventDefault: () => { prevented = true; } });
    return prevented;
  };

  assert.equal(tab(), true);
  assert.equal(document.activeElement, link);
  document.activeElement = document.body;
  assert.equal(tab(), false);
});

test('the skip link moves the focus to the content and does not leave the page', () => {
  main = el('main', { id: 'main' });
  const link = el('a', { 'data-skip': '' }, 'Skip to content');
  let prevented = false;
  fire('click', { target: link, preventDefault: () => { prevented = true; } });

  assert.equal(prevented, true);
  assert.equal(document.activeElement, main);
});
