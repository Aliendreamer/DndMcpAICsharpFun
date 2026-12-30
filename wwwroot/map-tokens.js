// Lays the tokens' layer over the map as it is drawn, and moves tokens that may be moved: by dragging or with the arrow keys.
export function start(layer, page) {
  const view = layer.parentElement;
  const picture = () => view.querySelector(':scope > img');

  // The picture is fitted into its box, so the layer takes the drawn part only.
  const fit = () => {
    const img = picture();
    if (!img || !img.naturalWidth) return;
    const scale = Math.min(img.clientWidth / img.naturalWidth, img.clientHeight / img.naturalHeight);
    const width = img.naturalWidth * scale, height = img.naturalHeight * scale;
    layer.style.width = `${width}px`;
    layer.style.height = `${height}px`;
    layer.style.left = `${img.offsetLeft + (img.clientWidth - width) / 2}px`;
    layer.style.top = `${img.offsetTop + (img.clientHeight - height) / 2}px`;
  };
  const sizes = new ResizeObserver(fit);
  sizes.observe(view);
  let watched;
  const watch = () => {
    const img = picture();
    if (img && img !== watched) { watched = img; sizes.observe(img); img.addEventListener('load', fit); }
    fit();
  };
  const changes = new MutationObserver(watch);
  changes.observe(view, { childList: true, attributes: true, attributeFilter: ['class'] });
  watch();

  // The top edge stops where the token and its 18px name still fit on the map.
  const lowest = (token, height) => Math.max(0, 1 - (token.offsetHeight + 18) / height);
  let drag;
  const down = e => {
    const token = e.target.closest('.map-token[data-move]');
    if (!token || e.button) return;
    e.preventDefault();
    token.setPointerCapture(e.pointerId);
    const box = layer.getBoundingClientRect(), at = token.getBoundingClientRect();
    drag = {
      token, box, left: token.style.left, top: token.style.top, moved: false,
      // A token is placed by its middle and its top.
      dx: e.clientX - (at.left + at.width / 2), dy: e.clientY - at.top,
    };
    token.classList.add('dragging');
  };
  const move = e => {
    if (!drag) return;
    drag.moved = true;
    drag.x = Math.min(1, Math.max(0, (e.clientX - drag.dx - drag.box.left) / drag.box.width));
    drag.y = Math.min(lowest(drag.token, drag.box.height), Math.max(0, (e.clientY - drag.dy - drag.box.top) / drag.box.height));
    drag.token.style.left = `${drag.x * 100}%`;
    drag.token.style.top = `${drag.y * 100}%`;
  };
  const back = d => { d.token.style.left = d.left; d.token.style.top = d.top; };
  const up = async () => {
    const done = drag;
    drag = undefined;
    if (!done) return;
    done.token.classList.remove('dragging');
    if (!done.moved) return;
    try {
      if (!await page.invokeMethodAsync('Moved', Number(done.token.dataset.fighter), done.x, done.y)) back(done);
    } catch { back(done); }
  };
  const cancel = () => { if (drag) { drag.token.classList.remove('dragging'); back(drag); drag = undefined; } };
  // Held keys move at once and save once they rest.
  const pending = new Map();
  const steps = { ArrowLeft: [-1, 0], ArrowRight: [1, 0], ArrowUp: [0, -1], ArrowDown: [0, 1] };
  const key = e => {
    const token = e.target.closest('.map-token[data-move]'), step = steps[e.key];
    if (!token || !step) return;
    e.preventDefault();
    const by = e.shiftKey ? 5 : 1;
    const at = pending.get(token) ?? { left: token.style.left, top: token.style.top };
    clearTimeout(at.timer);
    at.x = Math.min(1, Math.max(0, token.offsetLeft / layer.clientWidth + step[0] * by * 0.01));
    at.y = Math.min(lowest(token, layer.clientHeight), Math.max(0, token.offsetTop / layer.clientHeight + step[1] * by * 0.01));
    token.style.left = `${at.x * 100}%`;
    token.style.top = `${at.y * 100}%`;
    at.timer = setTimeout(async () => {
      pending.delete(token);
      try {
        if (!await page.invokeMethodAsync('Moved', Number(token.dataset.fighter), at.x, at.y)) back({ token, ...at });
      } catch { back({ token, ...at }); }
    }, 300);
    pending.set(token, at);
  };
  layer.addEventListener('keydown', key);
  layer.addEventListener('pointerdown', down);
  layer.addEventListener('pointermove', move);
  layer.addEventListener('pointerup', up);
  layer.addEventListener('pointercancel', cancel);
  return { stop() { sizes.disconnect(); changes.disconnect(); } };
}
