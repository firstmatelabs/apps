// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
"use strict";

(function () {
  const load = (code) => {
    try {
      const x = new XMLHttpRequest();
      x.open("GET", "i18n/" + code + ".json", false);
      x.send();
      const o = x.status === 200 || x.status === 0 ? JSON.parse(x.responseText) : null;
      return o && typeof o === "object" && !Array.isArray(o) ? o : {};
    } catch (e) {
      return {};
    }
  };
  const I = { lang: "en", en: load("en"), cur: null, hooks: [] };
  I.cur = I.en;

  const fateKey = () => window.lmFateKey || (I.cur && I.cur["fates.key.ctrl"]) || (I.en && I.en["fates.key.ctrl"]) || "Ctrl";
  const fill = (s, vars) => {
    if (s.indexOf("{k}") >= 0 && !(vars && vars.k !== undefined)) s = s.split("{k}").join(fateKey());
    return vars ? s.replace(/\{(\w+)\}/g, (m, k) => (vars[k] !== undefined && vars[k] !== null ? String(vars[k]) : m)) : s;
  };
  const t = (key, vars) => {
    let s = I.cur ? I.cur[key] : undefined;
    if (typeof s !== "string" && I.en) s = I.en[key];
    if (typeof s !== "string") return key;
    return fill(s, vars);
  };

  I.apply = (root) => {
    (root || document).querySelectorAll("[data-i18n],[data-i18n-title],[data-i18n-placeholder],[data-i18n-aria],[data-i18n-html]").forEach((e) => {
      const d = e.dataset;
      if (d.i18n) e.textContent = t(d.i18n);
      if (d.i18nHtml) e.innerHTML = t(d.i18nHtml);
      if (d.i18nTitle) e.title = t(d.i18nTitle);
      if (d.i18nPlaceholder) e.placeholder = t(d.i18nPlaceholder);
      if (d.i18nAria) e.setAttribute("aria-label", t(d.i18nAria));
    });
  };

  I.set = (code) => {
    code = code || "en";
    if (code === I.lang) return;
    I.lang = code;
    I.cur = code === "en" ? I.en : load(code);
    document.documentElement.lang = code;
    I.apply(document);
    I.hooks.forEach((f) => { try { f(code); } catch (e) {  } });
  };
  I.onChange = (f) => I.hooks.push(f);

  window.I18N = I;
  window.t = t;

  const first = window.LM_LANG || "en";
  if (first !== "en") {
    I.lang = first;
    I.cur = load(first);
    document.documentElement.lang = first;
    I.apply(document);
  }
})();
