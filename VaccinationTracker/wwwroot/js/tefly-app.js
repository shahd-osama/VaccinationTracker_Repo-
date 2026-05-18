/**
 * Tefly — Theme, UI chrome, progress rings, page transitions
 */
(function () {
  'use strict';

  const THEME_KEY = 'tefly-theme';

  function getStoredTheme() {
    return localStorage.getItem(THEME_KEY);
  }

  function getSystemTheme() {
    return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
  }

  function resolveTheme() {
    return getStoredTheme() || getSystemTheme();
  }

  function applyTheme(theme) {
    document.documentElement.classList.toggle('dark', theme === 'dark');
    localStorage.setItem(THEME_KEY, theme);
    updateThemeToggle(theme);
    window.dispatchEvent(new CustomEvent('tefly:theme-changed', { detail: { theme } }));
  }

  function updateThemeToggle(theme) {
    const btn = document.getElementById('themeToggle');
    if (!btn) return;
    btn.setAttribute('data-theme', theme);
    btn.setAttribute(
      'aria-label',
      theme === 'dark' ? 'Switch to light mode' : 'Switch to dark mode'
    );
    const sun = btn.querySelector('[data-icon="sun"]');
    const moon = btn.querySelector('[data-icon="moon"]');
    if (sun && moon) {
      sun.classList.toggle('hidden', theme === 'dark');
      moon.classList.toggle('hidden', theme !== 'dark');
    }
  }

  function toggleTheme() {
    const next = document.documentElement.classList.contains('dark') ? 'light' : 'dark';
    applyTheme(next);
    const icon = document.getElementById('themeToggle');
    if (icon) {
      icon.classList.remove('animate-theme-spin');
      void icon.offsetWidth;
      icon.classList.add('animate-theme-spin');
    }
  }

  /** SVG progress ring */
  function initProgressRings() {
    document.querySelectorAll('[data-progress]').forEach((wrap) => {
      const percent = Math.min(100, Math.max(0, Number(wrap.dataset.progress) || 0));
      const circle = wrap.querySelector('.progress-ring__progress');
      if (!circle) return;
      const radius = circle.r.baseVal.value;
      const circumference = 2 * Math.PI * radius;
      circle.style.strokeDasharray = `${circumference} ${circumference}`;
      circle.style.strokeDashoffset = String(circumference - (percent / 100) * circumference);
    });
  }

  function initPageTransition() {
    const main = document.getElementById('main-content');
    if (main) main.classList.add('page-enter');
  }

  function autoDismissAlerts() {
    document.querySelectorAll('[data-auto-dismiss]').forEach((el) => {
      setTimeout(() => {
        el.classList.add('opacity-0', '-translate-y-2');
        setTimeout(() => el.remove(), 400);
      }, 4000);
    });
  }

  function wireLangButtons() {
    document.querySelectorAll('[data-lang-switch]').forEach((btn) => {
      btn.addEventListener('click', async () => {
        if (window.TeflyI18n) await window.TeflyI18n.toggleLanguage();
      });
    });
  }

  function wireThemeButton() {
    const btn = document.getElementById('themeToggle');
    if (btn) btn.addEventListener('click', toggleTheme);
  }

  // Apply theme before paint to reduce flash
  applyTheme(resolveTheme());

  document.addEventListener('DOMContentLoaded', async () => {
    if (window.TeflyI18n) await window.TeflyI18n.init();
    wireThemeButton();
    wireLangButtons();
    initProgressRings();
    initPageTransition();
    autoDismissAlerts();
  });

  window.TeflyApp = { applyTheme, toggleTheme, initProgressRings };
})();
