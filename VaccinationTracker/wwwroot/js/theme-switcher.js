/**
 * TEFLY — Theme & Language Switcher
 * Handles: Dark/Light Mode | EN/AR with RTL/LTR
 */

(function () {
    "use strict";

    /* ── Bilingual Text Map ─────────────────────────── */
    const i18n = {
        en: {
            dashboard: "Dashboard",
            myChildren: "My Children",
            appointments: "Appointments",
            vaccinationRecords: "Vaccination Records",
            healthCenters: "Health Centers",
            sideEffects: "Side Effects",
            awareness: "Awareness",
            complaints: "Complaints",
            notifications: "Notifications",
            vaccines: "Vaccines (Admin)",
            manageProviders: "Manage Providers",
            logout: "Logout",
            login: "Login",
            register: "Register",
            hello: "Hello",
            totalChildren: "Total Children",
            upcoming: "Upcoming",
            overdue: "Overdue",
            appointments2: "Appointments",
            switchLang: "ع",
            switchLangTitle: "Switch to Arabic",
        },
        ar: {
            dashboard: "الرئيسية",
            myChildren: "أطفالي",
            appointments: "المواعيد",
            vaccinationRecords: "سجلات التطعيم",
            healthCenters: "المراكز الصحية",
            sideEffects: "الآثار الجانبية",
            awareness: "التوعية",
            complaints: "الشكاوى",
            notifications: "الإشعارات",
            vaccines: "اللقاحات (أدمن)",
            manageProviders: "إدارة المزودين",
            logout: "تسجيل الخروج",
            login: "تسجيل الدخول",
            register: "إنشاء حساب",
            hello: "مرحباً",
            totalChildren: "إجمالي الأطفال",
            upcoming: "القادمة",
            overdue: "المتأخرة",
            appointments2: "المواعيد",
            switchLang: "EN",
            switchLangTitle: "Switch to English",
        }
    };

    /* ── State ──────────────────────────────────────── */
    const getTheme = () => localStorage.getItem("tefly-theme") || "light";
    const getLang = () => localStorage.getItem("tefly-lang") || "en";

    /* ── Apply Theme ────────────────────────────────── */
    function applyTheme(theme) {
        if (theme === "dark") {
            document.documentElement.classList.add("dark");
        } else {
            document.documentElement.classList.remove("dark");
        }
        localStorage.setItem("tefly-theme", theme);
        updateThemeButton(theme);
    }

    function updateThemeButton(theme) {
        const btn = document.getElementById("themeSwitcher");
        if (!btn) return;
        btn.title = theme === "dark" ? "Switch to Light Mode" : "Switch to Dark Mode";
        btn.innerHTML = theme === "dark"
            ? '<i class="fas fa-sun"></i>'
            : '<i class="fas fa-moon"></i>';
    }

    /* ── Apply Language ─────────────────────────────── */
    function applyLang(lang) {
        document.documentElement.setAttribute("lang", lang);
        document.documentElement.setAttribute("dir", lang === "ar" ? "rtl" : "ltr");
        localStorage.setItem("tefly-lang", lang);
        updateLangTexts(lang);
        updateLangButton(lang);
    }

    function updateLangTexts(lang) {
        const t = i18n[lang];
        if (!t) return;
        document.querySelectorAll("[data-i18n]").forEach(el => {
            const key = el.getAttribute("data-i18n");
            if (t[key] !== undefined) el.textContent = t[key];
        });
        document.querySelectorAll("[data-i18n-placeholder]").forEach(el => {
            const key = el.getAttribute("data-i18n-placeholder");
            if (t[key] !== undefined) el.setAttribute("placeholder", t[key]);
        });
    }

    function updateLangButton(lang) {
        const btn = document.getElementById("langSwitcher");
        if (!btn) return;
        const next = lang === "en" ? "ar" : "en";
        btn.textContent = i18n[next]?.switchLang || (lang === "en" ? "ع" : "EN");
        btn.title = i18n[lang]?.switchLangTitle || "";
    }

    /* ── Toggle Functions ───────────────────────────── */
    function toggleTheme() {
        const current = getTheme();
        applyTheme(current === "dark" ? "light" : "dark");
    }

    function toggleLang() {
        const current = getLang();
        applyLang(current === "en" ? "ar" : "en");
    }

    /* ── Auto-dismiss Alerts ────────────────────────── */
    function autoDismissAlerts() {
        document.querySelectorAll(".alert-auto-dismiss").forEach(el => {
            setTimeout(() => {
                el.style.transition = "opacity 0.5s, transform 0.5s";
                el.style.opacity = "0";
                el.style.transform = "translateY(-8px)";
                setTimeout(() => el.remove(), 500);
            }, 3500);
        });
    }

    /* ── Bootstrap Tooltips ─────────────────────────── */
    function initTooltips() {
        if (typeof bootstrap !== "undefined" && bootstrap.Tooltip) {
            document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
                new bootstrap.Tooltip(el, { trigger: "hover" });
            });
        }
    }

    /* ── Init ───────────────────────────────────────── */
    document.addEventListener("DOMContentLoaded", function () {
        // Apply saved preferences
        applyTheme(getTheme());
        applyLang(getLang());

        // Wire buttons
        const themeBtn = document.getElementById("themeSwitcher");
        const langBtn = document.getElementById("langSwitcher");

        if (themeBtn) themeBtn.addEventListener("click", toggleTheme);
        if (langBtn) langBtn.addEventListener("click", toggleLang);

        autoDismissAlerts();
        initTooltips();
    });

    // Apply theme immediately (before DOMContentLoaded to avoid flash)
    applyTheme(getTheme());

    // Expose globals
    window.TeflyUI = { toggleTheme, toggleLang, applyTheme, applyLang };
})();