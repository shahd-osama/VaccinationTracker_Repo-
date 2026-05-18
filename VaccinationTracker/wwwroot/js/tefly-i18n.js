/**
 * Tefly — JSON-based localization with RTL/LTR
 */
(function () {
  'use strict';

  const STORAGE_KEY = 'tefly-lang';
  const DEFAULT_LANG = 'en';

  let dictionary = {};
  let currentLang = DEFAULT_LANG;

  function getNested(obj, path) {
    return path.split('.').reduce((acc, key) => (acc && acc[key] !== undefined ? acc[key] : null), obj);
  }

  async function loadLocale(lang) {
    const response = await fetch(`/locales/${lang}.json`, { cache: 'no-cache' });
    if (!response.ok) throw new Error(`Locale not found: ${lang}`);
    return response.json();
  }

  function applyToDom() {
    document.querySelectorAll('[data-i18n]').forEach((el) => {
      const key = el.getAttribute('data-i18n');
      const value = getNested(dictionary, key);
      if (value != null) el.textContent = value;
    });

    document.querySelectorAll('[data-i18n-placeholder]').forEach((el) => {
      const key = el.getAttribute('data-i18n-placeholder');
      const value = getNested(dictionary, key);
      if (value != null) el.setAttribute('placeholder', value);
    });

    document.querySelectorAll('[data-i18n-title]').forEach((el) => {
      const key = el.getAttribute('data-i18n-title');
      const value = getNested(dictionary, key);
      if (value != null) el.setAttribute('title', value);
    });

    document.querySelectorAll('[data-i18n-aria]').forEach((el) => {
      const key = el.getAttribute('data-i18n-aria');
      const value = getNested(dictionary, key);
      if (value != null) el.setAttribute('aria-label', value);
    });
  }

  function applyDirection(lang) {
    const dir = lang === 'ar' ? 'rtl' : 'ltr';
    document.documentElement.setAttribute('lang', lang);
    document.documentElement.setAttribute('dir', dir);
    document.body.classList.toggle('font-arabic', lang === 'ar');
    document.body.classList.toggle('font-sans', lang !== 'ar');
  }

  async function setLanguage(lang) {
    currentLang = lang;
    localStorage.setItem(STORAGE_KEY, lang);
    dictionary = await loadLocale(lang);
    applyDirection(lang);
    applyToDom();
    window.dispatchEvent(new CustomEvent('tefly:lang-changed', { detail: { lang } }));
    return dictionary;
  }

  async function toggleLanguage() {
    const next = currentLang === 'en' ? 'ar' : 'en';
    await setLanguage(next);
    return next;
  }

  function t(key, fallback) {
    const value = getNested(dictionary, key);
    return value != null ? value : fallback ?? key;
  }

  function getLang() {
    return currentLang;
  }

  async function init() {
    const saved = localStorage.getItem(STORAGE_KEY) || DEFAULT_LANG;
    await setLanguage(saved);
  }

  window.TeflyI18n = { init, setLanguage, toggleLanguage, t, getLang, applyToDom };
})();
