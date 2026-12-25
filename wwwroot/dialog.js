// Every dialog marked aria-modal keeps the focus: Tab stays inside, Escape reaches it from wherever the focus went,
// and the focus goes back to what opened it. Nothing is made inert, so a dialog that a live reload or a navigation
// removes leaves the page as it was.
(() => {
    const modal = '[aria-modal="true"]';
    const reachable = 'a[href], button, input, select, textarea, summary, [tabindex], [contenteditable="true"]';
    const openers = new Map(); // dialog -> what had the focus when it appeared
    let last = null; // what had the focus last

    document.addEventListener("focusin", (e) => { last = e.target; }, true);

    const nowhere = () => !document.activeElement || document.activeElement === document.body;
    const dialogs = () => [...document.querySelectorAll(modal)];
    const tabbable = (dialog) => [...dialog.querySelectorAll(reachable)]
        .filter((el) => !el.disabled && el.tabIndex >= 0 && el.getClientRects().length > 0);

    const sync = () => {
        const now = dialogs();
        for (const [dialog, opener] of openers) {
            if (now.includes(dialog)) continue;
            openers.delete(dialog);
            if (nowhere() && opener?.isConnected) opener.focus();
        }

        const front = now[now.length - 1];
        const isNew = front && !openers.has(front);
        for (const dialog of now) {
            if (!openers.has(dialog)) openers.set(dialog, dialog.contains(last) ? null : last);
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
