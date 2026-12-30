// TRY-OUT: lays the tokens' layer over the map as it is drawn, and drags tokens that may be moved.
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

  let drag;
  const down = e => {
    const token = e.target.closest('.map-token[data-move]');
    if (!token || e.button) return;
    e.preventDefault();
    token.setPointerCapture(e.pointerId);
    const box = layer.getBoundingClientRect(), at = token.getBoundingClientRect();
    drag = {
      token, box, left: token.style.left, top: token.style.top, moved: false,
      dx: e.clientX - (at.left + at.width / 2), dy: e.clientY - (at.top + token.offsetWidth / 2),
    };
    token.classList.add('dragging');
  };
  const move = e => {
    if (!drag) return;
    drag.moved = true;
    drag.x = Math.min(1, Math.max(0, (e.clientX - drag.dx - drag.box.left) / drag.box.width));
    drag.y = Math.min(1, Math.max(0, (e.clientY - drag.dy - drag.box.top) / drag.box.height));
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
  layer.addEventListener('pointerdown', down);
  layer.addEventListener('pointermove', move);
  layer.addEventListener('pointerup', up);
  layer.addEventListener('pointercancel', cancel);
  return { stop() { sizes.disconnect(); changes.disconnect(); } };
}
