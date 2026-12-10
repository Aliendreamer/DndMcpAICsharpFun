window.scrollToBottom = (elementId) => {
    const el = document.getElementById(elementId);
    if (el) el.scrollTop = el.scrollHeight;
};

// The book reader: one arrow-key listener and the narrow-screen flag, shared by the keys and the toolbar buttons.
window.bookReader = (() => {
    const query = window.matchMedia("(max-width: 820px)");
    let ref = null;

    const ignored = (target) => {
        if (!(target instanceof Element)) return false;
        return target.closest("input, textarea, select, [contenteditable]:not([contenteditable='false'])") !== null;
    };

    const turn = (direction) => {
        if (ref) ref.invokeMethodAsync("TurnAsync", direction, query.matches).catch(() => { });
    };

    const onKey = (e) => {
        if (e.ctrlKey || e.altKey || e.shiftKey || e.metaKey) return;
        if (e.key !== "ArrowLeft" && e.key !== "ArrowRight") return;
        if (ignored(e.target)) return;
        e.preventDefault();
        turn(e.key === "ArrowRight" ? 1 : -1);
    };

    const onWidth = (e) => {
        if (ref) ref.invokeMethodAsync("SingleChanged", e.matches).catch(() => { });
    };

    return {
        start: (dotnetRef) => {
            window.bookReader.stop();
            ref = dotnetRef;
            document.addEventListener("keydown", onKey);
            query.addEventListener("change", onWidth);
            return query.matches;
        },
        turn,
        stop: () => {
            document.removeEventListener("keydown", onKey);
            query.removeEventListener("change", onWidth);
            ref = null;
        },
    };
})();

window.copyToClipboard = async (text) => {
    try {
        await navigator.clipboard.writeText(text);
        return true;
    } catch {
        return false;
    }
};
