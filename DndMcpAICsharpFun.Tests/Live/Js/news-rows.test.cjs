// Tests for the News helper in wwwroot/app.js: a headline in a hidden column can't be reached.
// Run from the repo root:  node --test DndMcpAICsharpFun.Tests/Live/Js/
const test = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');

const observers = [];
global.window = { matchMedia: () => ({}) };
global.document = { addEventListener: () => {} };
global.ResizeObserver = class {
  constructor(callback) { this.callback = callback; observers.push(this); }
  observe() { this.callback(); }
};
require(path.join(__dirname, '..', '..', '..', 'wwwroot', 'app.js'));

const row = left => ({ inert: false, getBoundingClientRect: () => ({ left }) });

test('only_the_shown_column_is_reachable_also_after_a_resize', () => {
  let right = 300;
  const box = {
    scrollLeft: 0,
    children: [row(0), row(0), row(300), row(600)],
    getBoundingClientRect: () => ({ right }),
  };
  window.newsRows.watch({ querySelectorAll: () => [box] });
  assert.deepEqual(box.children.map(r => r.inert), [false, false, true, true]);

  right = 600;
  observers.at(-1).callback();
  assert.deepEqual(box.children.map(r => r.inert), [false, false, false, true]);
});
