// One number field everywhere: the ▲▼ buttons (NumberArrows.razor) next to an <input type="number"> step it like the
// native spinner would, then raise input + change so every Blazor binding style sees the new value.
// The step math is pure (nextValue / arrowState) so it can be tested under node without a DOM.
(function (root) {
    'use strict';

    function bound(raw) {
        if (raw === '' || raw === null || raw === undefined) return null;
        const n = Number(raw);
        return Number.isFinite(n) ? n : null;
    }

    // value/min/max/step are the input's strings; dir is +1 or -1. Returns the new value (a string) or null for "no change".
    function nextValue(value, min, max, step, dir) {
        const lo = bound(min), hi = bound(max);
        let st = bound(step);
        if (st === null || st <= 0) st = 1;
        const cur = bound(value);
        // empty counts as 0, like the native spinner, then the range clamps it (so min 1 starts at 1)
        let next = (cur ?? 0) + dir * st;
        if (lo !== null && next < lo) next = lo;
        if (hi !== null && next > hi) next = hi;
        if (cur !== null && next === cur) return null;
        // keep the step's decimals out of float noise
        const dec = String(st).split('.')[1]?.length ?? 0;
        return String(Number(next.toFixed(dec)));
    }

    // Which arrows should be disabled for the current value.
    function arrowState(value, min, max, disabled) {
        const cur = bound(value), lo = bound(min), hi = bound(max);
        return {
            up: !!disabled || (cur !== null && hi !== null && cur >= hi),
            down: !!disabled || (cur !== null && lo !== null && cur <= lo),
        };
    }

    function fieldOf(el) {
        const wrap = el.closest ? el.closest('.num-field') : null;
        const input = wrap ? wrap.querySelector('input') : null;
        return wrap && input ? { wrap, input } : null;
    }

    function sync(wrap, input) {
        const st = arrowState(input.value, input.min, input.max, input.disabled || input.readOnly);
        const up = wrap.querySelector('.num-arrows button[data-step="1"]');
        const down = wrap.querySelector('.num-arrows button[data-step="-1"]');
        if (up) up.disabled = st.up;
        if (down) down.disabled = st.down;
    }

    function install(doc) {
        doc.addEventListener('click', function (e) {
            const btn = e.target.closest ? e.target.closest('.num-arrows button[data-step]') : null;
            if (!btn) return;
            const f = fieldOf(btn);
            if (!f || f.input.disabled || f.input.readOnly) return;
            const dir = Number(btn.dataset.step) < 0 ? -1 : 1;
            const v = nextValue(f.input.value, f.input.min, f.input.max, f.input.step, dir);
            if (v !== null) {
                f.input.value = v;
                f.input.dispatchEvent(new Event('input', { bubbles: true }));
                f.input.dispatchEvent(new Event('change', { bubbles: true }));
            }
            sync(f.wrap, f.input);
        });
        // Keep ▲▼ right when the value was typed or changed by the page: refresh as the pointer or focus arrives.
        const refresh = function (e) {
            const f = e.target.closest ? fieldOf(e.target) : null;
            if (f) sync(f.wrap, f.input);
        };
        ['mouseover', 'focusin', 'input', 'change'].forEach(t => doc.addEventListener(t, refresh));
    }

    if (typeof document !== 'undefined') install(document);

    const api = { nextValue, arrowState, install };
    if (typeof module !== 'undefined' && module.exports) module.exports = api;
    else root.numField = api;
})(typeof window !== 'undefined' ? window : globalThis);
