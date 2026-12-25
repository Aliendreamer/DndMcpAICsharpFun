// The compact screen's menu: the sidebar slides in over the page (app.css). A script and not a click handler in C#,
// because MainLayout is static; it also works before the circuit connects. Clicks are delegated, since enhanced
// navigation replaces and rewrites the elements.
(() => {
    const part = (selector) => document.querySelector(selector);
    const isOpen = () => part(".app-layout")?.classList.contains("menu-open") === true;
    const behind = [".main-content", ".menu-bar"]; // what takes no taps and no focus while the menu is open

    const open = () => {
        part(".app-layout").classList.add("menu-open");
        for (const selector of behind) part(selector).setAttribute("inert", "");
        const menu = part("#app-menu");
        // dialog.js keeps Tab inside an aria-modal dialog
        menu.setAttribute("role", "dialog");
        menu.setAttribute("aria-modal", "true");
        part(".menu-button").setAttribute("aria-expanded", "true");
        part(".menu-close").focus();
    };

    // Safe to call at any time: a navigation may have rewritten some of the attributes already.
    const close = (focusButton) => {
        part(".app-layout")?.classList.remove("menu-open");
        for (const selector of behind) part(selector)?.removeAttribute("inert");
        const menu = part("#app-menu");
        menu?.removeAttribute("role");
        menu?.removeAttribute("aria-modal");
        const button = part(".menu-button");
        button?.setAttribute("aria-expanded", "false");
        if (focusButton) button?.focus(); // a new page focuses its own heading instead
    };

    document.addEventListener("click", (e) => {
        const control = e.target.closest?.("[data-menu]");
        if (control) {
            if (control.getAttribute("data-menu") === "open") open();
            else close(true);
        } else if (e.target.closest?.("#app-menu a")) {
            close(false); // also the link of the page that is already open
        }
    });
    document.addEventListener("keydown", (e) => {
        if (e.key !== "Escape" || !isOpen()) return;
        e.preventDefault();
        close(true);
    });
    window.Blazor?.addEventListener("enhancedload", () => close(false));
    window.addEventListener("popstate", () => close(false));
    // the desktop has no menu button: it must never be left inert
    window.matchMedia("(min-width: 821px) and (min-height: 501px)")
        .addEventListener("change", (e) => { if (e.matches) close(false); });
})();
