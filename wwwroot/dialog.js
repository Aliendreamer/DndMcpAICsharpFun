// Every dialog marked aria-modal keeps the focus: Tab stays inside, Escape reaches it from wherever the focus went,
// and the focus goes back to what opened it. Nothing is made inert, so a dialog that a live reload or a navigation
// removes leaves the page as it was.
// A question that is not modal (role="alertdialog" alone) takes the focus on its "Cancel" and gives it back too.
(() => {
    const any = '[aria-modal="true"], [role="alertdialog"]';
    const reachable = 'a[href], button, input, select, textarea, summary, [tabindex], [contenteditable="true"]';
    const openers = new Map(); // dialog or question -> what had the focus when it appeared, and what was around that
    let last = null; // what had the focus last

    document.addEventListener("focusin", (e) => { last = e.target; }, true);

    const nowhere = () => !document.activeElement || document.activeElement === document.body;
    const isModal = (el) => el.getAttribute("aria-modal") === "true";
    const dialogs = () => [...document.querySelectorAll(any)].filter(isModal);
    // a tick box that was drawn again is the one beside where it was
    const again = ({ el, parent }) => {
        if (el.isConnected) return el;
        return el.tagName === "INPUT" && parent?.isConnected ? parent.querySelector("input") : null;
    };
    const backOut = (question) => [...question.querySelectorAll("button")]
        .find((b) => !b.disabled && ["Cancel", "Keep"].includes(b.textContent.trim()));
    const tabbable = (dialog) => [...dialog.querySelectorAll(reachable)]
        .filter((el) => !el.disabled && el.tabIndex >= 0 && el.getClientRects().length > 0);

    const sync = () => {
        const all = [...document.querySelectorAll(any)];
        for (const [dialog, opener] of openers) {
            if (all.includes(dialog)) continue;
            openers.delete(dialog);
            if (nowhere() && opener) again(opener)?.focus();
        }

        const modals = all.filter(isModal);
        const front = modals[modals.length - 1];
        const isNew = front && !openers.has(front);
        for (const dialog of all) {
            if (openers.has(dialog)) continue;
            const opener = !last || dialog.contains(last) ? null : { el: last, parent: last.parentElement };
            openers.set(dialog, opener);
            // one that took its opener's place gets the focus from focus.js, which remembers what was pressed
            if (!isModal(dialog) && opener?.el.isConnected) backOut(dialog)?.focus();
        }

        if (front && !front.contains(document.activeElement) && (isNew || nowhere())) front.focus();
    };

    new MutationObserver(sync).observe(document.documentElement, { childList: true, subtree: true });

    document.addEventListener("keydown", (e) => {
        if (e.key !== "Tab" && e.key !== "Escape") return;
        const front = dialogs().pop();
        if (!front) return;
        const at = document.activeElement;
        const inside = front.contains(at);
        if (e.key === "Escape") {
            if (inside) return; // the dialog's own handler gets it
            e.preventDefault();
            e.stopPropagation();
            front.focus();
            front.dispatchEvent(new KeyboardEvent("keydown", { key: "Escape", bubbles: true }));
            return;
        }

        const all = tabbable(front);
        const first = all[0];
        const end = all[all.length - 1];
        let to = null;
        if (!first) to = front;
        else if (e.shiftKey && (!inside || at === first || at === front)) to = end;
        else if (!e.shiftKey && (!inside || at === end)) to = first;
        if (!to) return;
        e.preventDefault();
        to.focus();
    }, true);
})();
