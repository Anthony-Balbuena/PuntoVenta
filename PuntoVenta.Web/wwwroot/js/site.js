(() => {
    const root = document.documentElement;
    const sidebar = document.getElementById("pv-sidebar");
    const backdrop = document.getElementById("pv-drawer-backdrop");
    const openBtn = document.getElementById("pv-drawer-open");
    const closeBtn = document.getElementById("pv-drawer-close");
    const themeToggle = document.getElementById("pv-theme-toggle");

    // 1. Menú lateral accesible en móvil
    function setDrawer(open) {
        if (!sidebar || !backdrop || !openBtn) {
            return;
        }
        sidebar.classList.toggle("is-open", open);
        backdrop.hidden = !open;
        openBtn.setAttribute("aria-expanded", String(open));
        document.body.style.overflow = open ? "hidden" : "";
        if (open) {
            closeBtn?.focus();
        } else {
            openBtn.focus();
        }
    }

    openBtn?.addEventListener("click", () => setDrawer(true));
    closeBtn?.addEventListener("click", () => setDrawer(false));
    backdrop?.addEventListener("click", () => setDrawer(false));
    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && sidebar?.classList.contains("is-open")) {
            setDrawer(false);
        }
    });

    // 2. Alternar modo claro / oscuro persistente
    function syncThemeLabel() {
        const label = themeToggle?.querySelector("[data-theme-label]");
        if (!label) {
            return;
        }
        const isDark = root.getAttribute("data-theme") === "dark";
        label.textContent = isDark ? "Modo claro" : "Modo oscuro";
        themeToggle.setAttribute("aria-pressed", String(isDark));
    }

    themeToggle?.addEventListener("click", () => {
        const nextTheme = root.getAttribute("data-theme") === "dark" ? "light" : "dark";
        root.setAttribute("data-theme", nextTheme);
        try {
            localStorage.setItem("pv-theme", nextTheme);
        } catch {
            // Ignorar si localStorage no está disponible.
        }
        syncThemeLabel();
    });
    syncThemeLabel();

    // 3. Cierre animado y auto-ocultado de notificaciones
    function dismissAlert(alertEl) {
        if (!alertEl || alertEl.classList.contains("is-hiding")) {
            return;
        }
        alertEl.classList.add("is-hiding");
        window.setTimeout(() => alertEl.remove(), 220);
    }

    document.querySelectorAll("[data-alert-close]").forEach((button) => {
        button.addEventListener("click", () => dismissAlert(button.closest(".pv-alert")));
    });

    document.querySelectorAll(".pv-alert[data-auto-dismiss]").forEach((alertEl) => {
        const delay = Number.parseInt(alertEl.getAttribute("data-auto-dismiss") ?? "0", 10);
        if (!Number.isFinite(delay) || delay <= 0) {
            return;
        }
        let timer = window.setTimeout(() => dismissAlert(alertEl), delay);
        alertEl.addEventListener("mouseenter", () => window.clearTimeout(timer));
        alertEl.addEventListener("focusin", () => window.clearTimeout(timer));
        alertEl.addEventListener("mouseleave", () => {
            timer = window.setTimeout(() => dismissAlert(alertEl), 2500);
        });
    });

    // 4. Estado de carga al enviar formularios válidos
    document.querySelectorAll("form[method='post']").forEach((form) => {
        form.addEventListener("submit", () => {
            if (window.jQuery && typeof window.jQuery(form).valid === "function" && !window.jQuery(form).valid()) {
                return;
            }
            const submitButton = form.querySelector("button[type='submit']:not(:disabled)");
            if (submitButton && !submitButton.classList.contains("is-loading")) {
                submitButton.classList.add("is-loading");
                submitButton.setAttribute("aria-busy", "true");
            }
        });
    });
})();
