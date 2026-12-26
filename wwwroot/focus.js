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

    // Escape with the focus inside a small question is its "Cancel" or "Keep". Never a form: nothing is closed where
    // something can be typed or picked. Dialogs and the menu answer Escape themselves (dialog.js, menu.js).
    const backsOut = (button) => ["Cancel", "Keep"].includes(button.textContent.trim());
    const fields = 'input, select, textarea, [contenteditable="true"]';
    const asks = (group, buttons) =>
        buttons.reduce((text, button) => text.replace(button.textContent, ""), group.textContent).includes("?");

    const answerTo = (from) => {
        if (from.closest('[aria-modal="true"]')) return null;
        for (let group = from.parentElement; group; group = group.parentElement) {
            const cancel = [...group.querySelectorAll("button")].find(backsOut);
            if (!cancel) continue;
            // the nearest group: the row with "Cancel" in it, or the marked question around that row
            const marked = cancel.closest('[role="alertdialog"], [role="alert"]');
            const inMarked = marked?.contains(group) === true;
            if (group !== cancel.parentElement && !inMarked) return null;
            const question = inMarked ? marked : group;
            const buttons = [...question.querySelectorAll("button")];
            if (buttons.length < 2 || question.querySelector(fields)) return null;
            // A bare row of buttons belongs to what is around it: a form's "Save" and "Cancel" drop what was typed.
            if (!inMarked && !asks(group, buttons) && group.parentElement?.querySelector(fields)) return null;
            return cancel;
        }
        return null;
    };

    document.addEventListener("keydown", (e) => {
        if (e.key !== "Escape" || e.defaultPrevented || e.repeat) return;
        const cancel = answerTo(e.target);
        if (!cancel || cancel.disabled) return;
        e.preventDefault();
        cancel.click();
    });

    // The router focuses the heading of a loaded page (and drawing the page again drops it), so the first Tab would
    // start in the content and never reach "Skip to content".
    let untouched = true;
    document.addEventListener("pointerdown", () => { untouched = false; }, true);
    document.addEventListener("keydown", (e) => {
        if (e.key !== "Tab") return;
        const first = untouched;
        untouched = false;
        const at = document.activeElement;
        if (!first || e.shiftKey || (at && at !== document.body && at.tagName !== "H1")) return;
        const skip = document.querySelector("[data-skip]");
        if (!skip) return;
        e.preventDefault();
        skip.focus();
    });

    // The layout's "Skip to content". A script, because <base href="/"> makes a bare "#main" the address of the chat;
    // first in line, so that enhanced navigation finds the click already answered.
    document.addEventListener("click", (e) => {
        if (!e.target.closest?.("[data-skip]")) return;
        e.preventDefault();
        document.querySelector("#main")?.focus();
    }, true);
})();
