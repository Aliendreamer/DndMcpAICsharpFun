// A box that sends on Enter must not also get the browser's newline: that input event arrives after the page cleared
// the box and puts the sent text back into the field's value. Shift+Enter and an IME composition keep their Enter.
document.addEventListener("keydown", (e) => {
    if (e.key !== "Enter" || e.shiftKey || e.isComposing) return;
    if (e.target.matches?.("textarea[data-enter-sends]")) e.preventDefault();
});

// News: a headline that wrapped into a hidden column is not reached by Tab or a screen reader.
window.newsRows = (() => {
    const mark = (box) => {
        box.scrollLeft = 0;
        const edge = box.getBoundingClientRect().right;
        for (const row of box.children) row.inert = row.getBoundingClientRect().left >= edge - 1;
    };

    return {
        watch: (root) => {
            for (const box of root.querySelectorAll(".news-rows")) new ResizeObserver(() => mark(box)).observe(box);
        },
    };
})();

window.scrollToBottom = (elementId) => {
    const el = document.getElementById(elementId);
    if (el) el.scrollTop = el.scrollHeight;
};

// The browser's own date as yyyy-MM-dd (History's "today" for a new entry).
window.localDate = () => {
    const d = new Date();
    const two = (n) => String(n).padStart(2, "0");
    return `${d.getFullYear()}-${two(d.getMonth() + 1)}-${two(d.getDate())}`;
};

// ISO times as yyyy-MM-dd HH:mm in the browser's own zone (the session journal).
window.localTimes = (isos) => isos.map((iso) => {
    const d = new Date(iso);
    const two = (n) => String(n).padStart(2, "0");
    return `${d.getFullYear()}-${two(d.getMonth() + 1)}-${two(d.getDate())} ${two(d.getHours())}:${two(d.getMinutes())}`;
});

// Brings the first line of the newest answer to the top of the message list.
window.scrollToLastAnswer = (elementId) => {
    const list = document.getElementById(elementId);
    const answers = list ? list.querySelectorAll(".message.assistant") : [];
    if (answers.length === 0) return;
    const answer = answers[answers.length - 1];
    list.scrollTop += answer.getBoundingClientRect().top - list.getBoundingClientRect().top;
};

// Game table: after "Next turn", bring the acting fighter into view inside the scrolling list.
window.scrollCurrentFighter = () => {
    const row = document.querySelector(".combatant-list .combatant.current, .pf-list .pf-row.current");
    if (row) row.scrollIntoView({ block: "nearest" });
};

// Game table: a typed initiative moves its fighter, and Blazor then focuses the moved row again, which makes the browser
// scroll the list there, away from the next hero to type. The list stays where the DM had it.
document.addEventListener("change", (e) => {
    const list = e.target.matches?.(".combatant-list .c-init") ? e.target.closest(".combatant-list") : null;
    if (!list) return;
    // on a low screen the list does not scroll, the page around it does
    const box = list.scrollHeight > list.clientHeight ? list : list.closest(".main-content") ?? list;
    let top = box.scrollTop;
    const follow = () => { top = box.scrollTop; };
    const stop = () => {
        moved.disconnect();
        box.removeEventListener("scroll", follow);
        clearTimeout(giveUp);
    };
    // Runs right after the rows moved, before the browser draws or tells of its own scroll.
    const moved = new MutationObserver(() => {
        box.scrollTop = top;
        stop();
    });
    const giveUp = setTimeout(stop, 3000); // the number did not move the row, or was refused
    box.addEventListener("scroll", follow);
    moved.observe(list, { childList: true });
});

// A virtualized list (the encounter builder's monsters): keep row `index` in view. The row may not be drawn yet, so
// scroll by position; rows sit under a sticky header of the list's first child.
window.scrollListRowIntoView = (listId, index, rowHeight) => {
    const list = document.getElementById(listId);
    if (!list) return;
    const head = list.firstElementChild ? list.firstElementChild.offsetHeight : 0;
    const top = head + index * rowHeight;
    if (top - head < list.scrollTop) list.scrollTop = top - head;
    else if (top + rowHeight > list.scrollTop + list.clientHeight) list.scrollTop = top + rowHeight - list.clientHeight;
};

// The book reader: one arrow-key listener and the narrow-screen flag, shared by the keys and the toolbar buttons.
window.bookReader = (() => {
    const query = window.matchMedia("(max-width: 820px), (max-height: 500px)"); // the compact screen of app.css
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
        // a held key repeats: one turn per press, or the image allowance is gone in seconds
        if (e.repeat) return;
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
        // the ?page= that opened the book is spent: a reload must not reopen there
        clearQuery: () => {
            if (location.search) history.replaceState(history.state, "", location.pathname);
        },
        // a zoomed spread keeps its scroll across a turn: bring the top-left of the current page into view
        showCurrent: () => {
            const stage = document.querySelector(".bookreader-stage");
            const current = stage ? stage.querySelector(".bookreader-current") : null;
            if (!stage || !current) return;
            const padding = parseFloat(getComputedStyle(stage).paddingLeft) || 0;
            const place = () => {
                stage.scrollTop = 0;
                stage.scrollLeft = Math.max(0, current.offsetLeft - padding);
            };
            place();
            // pages before this one have no width until their image arrives
            stage.querySelectorAll(".bookreader-image").forEach((img) => {
                if (!img.complete) img.addEventListener("load", place, { once: true });
            });
        },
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

// Heroes page: offers a text file (an exported hero) as a download.
window.downloadTextFile = (fileName, text) => {
    const url = URL.createObjectURL(new Blob([text], { type: "application/json" }));
    const a = document.createElement("a");
    a.href = url;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(url), 1000);
};
