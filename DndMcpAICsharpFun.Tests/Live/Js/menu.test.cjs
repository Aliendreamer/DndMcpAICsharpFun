// Tests for wwwroot/menu.js (the sidebar as a menu on a compact screen) against a tiny fake document.
// Run from the repo root:  node --test DndMcpAICsharpFun.Tests/Live/Js/
const test = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');

const handlers = {};
const on = (type, fn) => { (handlers[type] ||= []).push(fn); };
const fire = (type, event) => { for (const fn of handlers[type] || []) fn(event); };
let focused = null;

function element() {
  const attributes = new Map();
  const classes = new Set();
  return {
    classList: { add: c => classes.add(c), remove: c => classes.delete(c), contains: c => classes.has(c) },
    setAttribute: (name, value) => attributes.set(name, value),
    removeAttribute: name => attributes.delete(name),
    getAttribute: name => attributes.get(name) ?? null,
    focus() { focused = this; },
  };
}

const parts = {
  '.app-layout': element(),
  '.main-content': element(),
  '.menu-bar': element(),
  '.menu-button': element(),
  '.menu-close': element(),
  '#app-menu': element(),
};
global.document = { addEventListener: on, querySelector: s => parts[s] ?? null };
global.window = {
  addEventListener: on,
  matchMedia: () => ({ addEventListener: (type, fn) => on('media', fn) }),
  Blazor: { addEventListener: on },
};
require(path.join(__dirname, '..', '..', '..', 'wwwroot', 'menu.js'));

// A click on something that matches the given selectors.
const click = (matches, menu) => fire('click', {
  target: { closest: s => (matches.includes(s) ? { getAttribute: () => menu } : null) },
});
const openMenu = () => click(['[data-menu]'], 'open');

const inert = () => ['.main-content', '.menu-bar'].filter(s => parts[s].getAttribute('inert') !== null).length;
const isOpen = () => parts['.app-layout'].classList.contains('menu-open');

function assertClosed() {
  assert.equal(isOpen(), false);
  assert.equal(inert(), 0);
  assert.equal(parts['#app-menu'].getAttribute('aria-modal'), null);
  assert.equal(parts['.menu-button'].getAttribute('aria-expanded'), 'false');
}

test('an_open_menu_takes_the_page_out_of_reach', () => {
  openMenu();
  assert.equal(isOpen(), true);
  assert.equal(inert(), 2);
  assert.equal(parts['#app-menu'].getAttribute('aria-modal'), 'true');
  assert.equal(parts['.menu-button'].getAttribute('aria-expanded'), 'true');
  assert.equal(focused, parts['.menu-close']);
});

test('the_close_button_the_backdrop_and_escape_close_it_and_focus_the_menu_button', () => {
  const ways = {
    'close button or backdrop': () => click(['[data-menu]'], 'close'),
    escape: () => fire('keydown', { key: 'Escape', preventDefault() {} }),
  };
  for (const [name, close] of Object.entries(ways)) {
    openMenu();
    focused = null;
    close();
    assertClosed();
    assert.equal(focused, parts['.menu-button'], name);
  }
});

test('going_to_a_page_closes_it_and_leaves_the_focus_to_the_page', () => {
  const ways = {
    'a link of the menu': () => click(['#app-menu a'], null),
    enhancedload: () => fire('enhancedload', {}),
    back: () => fire('popstate', {}),
  };
  for (const [name, go] of Object.entries(ways)) {
    openMenu();
    focused = null;
    go();
    assertClosed();
    assert.equal(focused, null, name);
  }
});

test('a_screen_that_grows_to_desktop_is_not_left_inert', () => {
  openMenu();
  fire('media', { matches: true });
  assertClosed();
});

test('escape_is_left_alone_while_the_menu_is_closed', () => {
  let prevented = false;
  focused = null;
  fire('keydown', { key: 'Escape', preventDefault: () => { prevented = true; } });
  assert.equal(prevented, false);
  assert.equal(focused, null);
});
