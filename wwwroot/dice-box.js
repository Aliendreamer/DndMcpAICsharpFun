// Dice art and landing animation for the Game table's dice box (ES module, no libraries).
// Pure functions (layout, dieSize, dieSvg) need no DOM; only play() touches the element it is given.
// Colours live in CSS variables (see the dice section of app.css); motion is CSS transforms only.

export const MAX_SHOWN = 40;          // dice drawn at once; the caller shows "+N more" for the rest
export const LAND_MS = 1200;          // landing animation length
const SIDES = [4, 6, 8, 10, 12, 20, 100];

// Die size is a function of the box: about 1/60 of its area as a square side (so 40 dice fit with room
// to spare), clamped to 16..56 px, then shrunk one pixel at a time until `count` dice fit the grid.
// 390 x 220 gives 36 px (10 x 6 cells); a roomy 900 x 400 box is capped at 56 px.
export function dieSize(width, height, count = MAX_SHOWN) {
  check(width, 1, 100000, 'width'); check(height, 1, 100000, 'height');
  let s = Math.max(16, Math.min(56, Math.floor(Math.sqrt((width * height) / 60))));
  while (s > 4 && Math.floor(width / s) * Math.floor(height / s) < Math.min(count, MAX_SHOWN)) s--;
  return s;
}

// Deterministic for a seed. Returns min(count, 40) top-left positions on a grid of dieSize cells, each die
// inside the area, no two closer than one die size; leftover space is shared out by the seed.
export function layout(count, width, height, seed) {
  check(count, 0, 1e9, 'count'); check(width, 1, 100000, 'width'); check(height, 1, 100000, 'height');
  const n = Math.min(Math.floor(count), MAX_SHOWN);
  if (n === 0) return [];
  const s = dieSize(width, height, n);
  const cols = Math.floor(width / s), rows = Math.floor(height / s);
  const rnd = rng(seed);
  const cells = [];
  for (let i = 0; i < cols * rows; i++) cells.push(i);
  for (let i = cells.length - 1; i > 0; i--) { const j = Math.floor(rnd() * (i + 1)); [cells[i], cells[j]] = [cells[j], cells[i]]; }
  const ox = (width - cols * s) * rnd(), oy = (height - rows * s) * rnd();
  return cells.slice(0, n).map(c => ({
    x: ox + (c % cols) * s,
    y: oy + Math.floor(c / cols) * s,
    rotation: Math.round(rnd() * 360),
  }));
}

// SVG string for one die. material = { sides: 4|6|8|10|12|20|100, tone?: 'bone'|'sapphire' } (d20 defaults to bone).
export function dieSvg(size, face, material) {
  check(size, 1, 1000, 'size');
  const sides = material && material.sides;
  if (!SIDES.includes(sides)) throw new RangeError('unknown die');
  check(face, 1, sides, 'face');
  const tone = material.tone === 'bone' || (material.tone !== 'sapphire' && sides === 20) ? 'bone' : 'sapphire';
  const label = `d${sides} showing ${face}`;
  if (sides === 100) {
    const tens = face === 100 ? '00' : String(Math.floor(face / 10) * 10).padStart(2, '0');
    const units = String(face % 10);
    return `<svg class="die die-d100" role="img" aria-label="${label}" width="${Math.round(size * 1.3)}" height="${size}" viewBox="0 0 130 100">` +
      defs(tone) + `<g transform="translate(0 18) scale(.62)">${shape(10, tone)}${text(tens, 50, 56)}</g>` +
      `<g transform="translate(62 18) scale(.62)">${shape(10, tone)}${text(units, 50, 56)}</g></svg>`;
  }
  return `<svg class="die die-d${sides}" role="img" aria-label="${label}" width="${size}" height="${size}" viewBox="0 0 100 100">` +
    defs(tone) + shape(sides, tone) + text(String(face), 50, 56) + '</svg>';
}

// Draws `dice` ([{ sides, face, tone? }], at most 40 drawn) into `element`, lets them land, and resolves when they
// have. With reducedMotion the dice are shown landed and the promise is already resolved.
export function play(element, dice, { reducedMotion = false } = {}) {
  const shown = (Array.isArray(dice) ? dice : []).slice(0, MAX_SHOWN);
  const width = element.clientWidth || 390, height = element.clientHeight || 220;
  const size = dieSize(width, height, shown.length || 1);
  const spots = layout(shown.length, width, height, shown.reduce((a, d) => a * 31 + d.face + d.sides, 17));
  element.innerHTML = shown.map((d, i) => {
    const p = spots[i];
    const wide = d.sides === 100 ? ' die-wide' : '';
    return `<span class="die-slot${wide}" style="left:${p.x.toFixed(1)}px;top:${p.y.toFixed(1)}px;--rot:${p.rotation}deg;--delay:${(i * 25) % 300}ms">` +
      dieSvg(size, d.face, { sides: d.sides, tone: d.tone }) + '</span>';
  }).join('');
  if (reducedMotion) { element.classList.remove('dice-landing'); element.classList.add('dice-landed'); return Promise.resolve(); }
  element.classList.remove('dice-landed');
  element.classList.add('dice-landing');
  return new Promise(resolve => setTimeout(() => {
    element.classList.remove('dice-landing');
    element.classList.add('dice-landed');
    resolve();
  }, LAND_MS));
}

// ---- helpers ----
function check(v, min, max, name) {
  if (typeof v !== 'number' || !Number.isFinite(v) || v < min || v > max) throw new RangeError(`bad ${name}`);
}
function rng(seed) { // mulberry32
  let a = (Number(seed) || 0) >>> 0;
  return () => { a = (a + 0x6D2B79F5) >>> 0; let t = a; t = Math.imul(t ^ (t >>> 15), t | 1); t ^= t + Math.imul(t ^ (t >>> 7), t | 61); return ((t ^ (t >>> 14)) >>> 0) / 4294967296; };
}
function defs(tone) {
  return `<defs><radialGradient id="dg-${tone}" cx="35%" cy="30%" r="80%">` +
    `<stop offset="0" style="stop-color:var(--die-${tone}-hi)"/><stop offset="1" style="stop-color:var(--die-${tone}-lo)"/></radialGradient></defs>`;
}
function shape(sides, tone) {
  const paint = `fill="url(#dg-${tone})" style="stroke:var(--die-${tone}-edge)" stroke-width="3" stroke-linejoin="round"`;
  switch (sides) {
    case 4: return `<polygon points="50,8 94,88 6,88" ${paint}/>`;
    case 6: return `<rect x="10" y="10" width="80" height="80" rx="14" ${paint}/>`;
    case 8: return `<polygon points="50,4 92,50 50,96 8,50" ${paint}/>`;
    case 10: return `<polygon points="50,4 90,40 50,96 10,40" ${paint}/>`;
    case 12: return `<polygon points="50,5 94,37 77,90 23,90 6,37" ${paint}/>`;
    default: return `<polygon points="50,4 91,27 91,73 50,96 9,73 9,27" ${paint}/>` +
      `<polygon points="50,22 76,62 24,62" fill="none" style="stroke:var(--die-${tone}-edge)" stroke-width="1.5" stroke-linejoin="round" opacity=".55"/>`;
  }
}
function text(t, x, y) {
  return `<text x="${x}" y="${y}" text-anchor="middle" dominant-baseline="middle" class="die-face">${t}</text>`;
}

// True when the visitor asked the system for less motion; the component passes it to play().
export function prefersReducedMotion() {
  return typeof matchMedia === 'function' && matchMedia('(prefers-reduced-motion: reduce)').matches;
}
