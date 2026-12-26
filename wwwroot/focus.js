// A keyboard user's focus must not fall to the top of the page when what they pressed goes away: a button that is
// disabled while it saves gets it back, and one that a question or a form replaced hands it to what took its place.
// Dialogs and the menu look after their own (dialog.js, menu.js).
(() => {
    const reachable = "a[href], button, input, select, textarea, summary, [tabindex]";
    const tooWide = ".main-content, .app-layout, body, html"; // a whole page that went: the app focuses its heading
    const openers = new WeakMap(); // container -> what was pressed there before it was replaced
    let keyboard = false;
    let last = null; // what had the focus last, with what was around it then

    const keyOf = (el) => `${el.tagName}|${el.getAttribute("aria-label") ?? el.textContent.trim()}`;
    const usable = (el) => !el.disabled && el.tabIndex >= 0 && el.getClientRects().length > 0;

    document.addEventListener("keydown", () => { keyboard = true; }, true);
    document.addEventListener("pointerdown", () => { keyboard = false; last = null; }, true);
    document.addEventListener("focusin", (e) => {
        const around = [];
        for (let node = e.target.parentElement; node; node = node.parentElement) around.push(node);
        last = { el: e.target, key: keyOf(e.target), around };
    }, true);

    const restore = () => {
        if (!keyboard || !last || (document.activeElement && document.activeElement !== document.body)) return;
        if (last.el.isConnected) {
            if (usable(last.el)) last.el.focus(); // a disabled one waits until it is enabled again
            return;
        }

        const box = last.around.find((node) => node.isConnected);
        if (!box || box.matches(tooWide)) return;
        const all = [...box.querySelectorAll(reachable)].filter(usable);
        const opener = openers.get(box);
        // Where it came from; else a field to fill in; else "Cancel" or "Keep", never the button that confirms.
        const to = all.find((el) => keyOf(el) === opener)
            ?? all.find((el) => el.matches("input, select, textarea"))
            ?? all.find((el) => ["Cancel", "Keep"].includes(el.textContent.trim()))
            ?? all[0];
        if (!to) return;
        openers.set(box, last.key);
        to.focus();
    };

    new MutationObserver(restore).observe(document.documentElement,
        { childList: true, subtree: true, attributes: true, attributeFilter: ["disabled"] });
})();
