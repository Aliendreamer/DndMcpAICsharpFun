// Tests for the initiative helper in wwwroot/app.js, against a tiny fake window, document and list.
// Run from the repo root:  node --test DndMcpAICsharpFun.Tests/Live/Js/
const test = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');

const changes = [];
let observer = null;
global.window = { matchMedia: () => ({}) };
global.document = { addEventListener: (type, fn) => { if (type === 'change') changes.push(fn); } };
global.MutationObserver = class {
  constructor(callback) { this.callback = callback; this.on = false; observer = this; }
  observe() { this.on = true; }
  disconnect() { this.on = false; }
};
require(path.join(__dirname, '..', '..', '..', 'wwwroot', 'app.js'));

// A scrolling box: by default its content is taller than it, as the fight list is on a tall screen.
function fakeList(scrollTop, { scrollHeight = 2000, clientHeight = 400, page } = {}) {
  const scroll = new Set();
  return {
    scrollTop,
    scrollHeight,
    clientHeight,
    closest: s => (s === '.main-content' ? page : null),
    addEventListener: (type, fn) => scroll.add(fn),
    removeEventListener: (type, fn) => scroll.delete(fn),
    userScrollsTo(top) { this.scrollTop = top; for (const fn of scroll) fn(); },
  };
}

function typeInto(selector, list) {
  observer = null;
  const target = { matches: s => s === selector, closest: () => list };
  for (const fn of changes) fn({ target });
}

// What the browser does as Blazor moves the row and focuses it again.
function rowMovesTo(list, top) {
  list.scrollTop = top;
  if (observer?.on) observer.callback();
}

test('a_row_moved_by_its_initiative_leaves_the_list_where_it_was', () => {
  const list = fakeList(1443);
  typeInto('.combatant-list .c-init', list);
  rowMovesTo(list, 0);
  assert.equal(list.scrollTop, 1443);
});

test('it_holds_the_list_once_so_next_turn_can_scroll_afterwards', () => {
  const list = fakeList(1443);
  typeInto('.combatant-list .c-init', list);
  rowMovesTo(list, 0);
  rowMovesTo(list, 200);
  assert.equal(list.scrollTop, 200);
});

test('a_scroll_by_the_dm_before_the_row_moved_counts', () => {
  const list = fakeList(1443);
  typeInto('.combatant-list .c-init', list);
  list.userScrollsTo(900);
  rowMovesTo(list, 0);
  assert.equal(list.scrollTop, 900);
});

test('on_a_low_screen_the_page_scrolls_and_keeps_its_place', () => {
  const page = fakeList(700);
  const list = fakeList(0, { scrollHeight: 900, clientHeight: 900, page });
  typeInto('.combatant-list .c-init', list);
  rowMovesTo(page, 0);
  assert.equal(page.scrollTop, 700);
});

test('other_fields_are_left_alone', () => {
  typeInto('.c-amount', fakeList(10));
  assert.equal(observer, null);
});
