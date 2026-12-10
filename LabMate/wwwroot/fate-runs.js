// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
(function () {
  const page = $("page-loot");
  if (!page) return;
  const panel = h("div", "panel fr");
  const head = h("div", "panel-title");

  let range = "all"; try { range = localStorage.getItem("labmate-loot-range") || "all"; } catch (e) {  }
  const switcher = h("div", "mode-switch fr-range");
  const RANGES = [["day", "loot.range.day"], ["week", "loot.range.week"], ["all", "loot.range.all"]];
  RANGES.forEach(([k, key]) => {
    const b = h("button", "mode" + (range === k ? " on" : ""), t(key)); b.type = "button";
    b.onclick = () => { range = k; try { localStorage.setItem("labmate-loot-range", k); } catch (e) {  } [...switcher.children].forEach((x) => x.classList.toggle("on", x === b)); draw(lastRuns, lastPrices); };
    switcher.append(b);
  });

  const remind = h("label", "fr-remind"); const rbox = h("input", "toggle"); rbox.type = "checkbox"; rbox.checked = true;
  rbox.onchange = () => { post({ type: "setting", name: "lootReminders", value: rbox.checked }); };
  const remindWord = h("span", "", t("loot.reminder"));
  remind.append(remindWord, rbox);
  const right = h("div", "fr-head-right"); right.append(remind, switcher);
  const headWord = h("span", "", t("loot.your_maps"));
  head.append(headWord, right);

  const howto = h("div", "fr-howto hidden");
  let missed = 0, reminders = true, howtoClosedAt = -1;
  function drawHowto() {
    howto.textContent = "";
    howto.classList.toggle("hidden", !reminders || missed < 2 || missed === howtoClosedAt);
    const steps = h("div", "fr-howto-steps");
    [["1", "loot.howto.step1"], ["2", "loot.howto.step2"], ["3", "loot.howto.step3"]].forEach(([n, key]) => {
      const s = h("div", "fr-howto-step"); s.append(h("span", "num", n), h("span", "", (window.fateKeyWord || ((x) => x))(t(key)))); steps.append(s);
    });
    const text = h("div", "fr-howto-text");
    text.append(h("b", "", t("loot.howto.missed", { n: missed })), h("span", "", (window.fateKeyWord || ((x) => x))(t("loot.howto.text"))));
    const acts = h("div", "fr-howto-acts");
    const ok = h("button", "link-button", t("loot.howto.ok")); ok.type = "button"; ok.onclick = () => { howtoClosedAt = missed; drawHowto(); };
    acts.append(ok);
    if (missed >= 3) {
      const off = h("button", "link-button", t("loot.howto.off")); off.type = "button";
      off.onclick = () => { rbox.checked = false; post({ type: "setting", name: "lootReminders", value: false }); reminders = false; drawHowto(); };
      acts.append(off);
    }
    howto.append(text, steps, acts);
  }
  window.lootState = (m) => {
    const was = reminders + "/" + missed;
    if (typeof m.lootReminders === "boolean") { reminders = m.lootReminders; rbox.checked = reminders; }
    if (typeof m.missedLootMaps === "number") missed = m.missedLootMaps;
    if (was !== reminders + "/" + missed || !howto.dataset.drawn) { howto.dataset.drawn = "1"; drawHowto(); }
  };
  let lastRuns = [], lastPrices = "";
  const removing = new Set();
  const tiles = h("div", "fr-tiles");
  const list = h("div", "fr-list");
  const note = h("div", "fr-note", "");
  panel.append(head, howto, tiles, list, note);
  const after = page.querySelector(".page-head");
  if (after) after.after(panel); else page.prepend(panel);

  const c = (v) => (v >= 1000 ? (v / 1000).toFixed(1) + "k" : Math.round(v)) + "c";
  function tile(label, value, sub, tone) {
    const el = h("div", "fr-tile" + (tone ? " " + tone : ""));
    el.append(h("div", "fr-tile-label", label), h("div", "fr-tile-value", value));
    if (sub) el.append(h("div", "fr-tile-sub", sub));
    return el;
  }
  function inRange(r) {
    if (range === "all" || !r.start) return true;
    const now = new Date(), from = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    if (range === "week") from.setDate(from.getDate() - ((from.getDay() + 6) % 7));
    return r.start >= from.getTime();
  }
  function draw(all, prices) {
    lastRuns = all; lastPrices = prices;
    const runs = all.filter((r) => !removing.has(r.id) && inRange(r));
    tiles.textContent = ""; list.textContent = "";
    if (!runs.length && all.length) {
      list.append(h("div", "fr-empty", t(range === "day" ? "loot.empty.day" : "loot.empty.week")));
      note.textContent = "";
      return;
    }
    if (!runs.length) {
      list.append(h("div", "fr-empty", t("loot.empty.none")));
      note.textContent = "";
      return;
    }
    const counted = runs.filter((r) => r.real >= 0);
    const exp = counted.reduce((s, r) => s + r.expected, 0), real = counted.reduce((s, r) => s + r.real, 0);
    const mins = counted.reduce((s, r) => s + r.minutes, 0);
    const ratio = exp > 0 ? Math.round((real / exp) * 100) : null;
    tiles.append(
      tile(t("loot.tile.maps"), String(runs.length), counted.length < runs.length ? t("loot.tile.maps.some", { n: counted.length }) : t("loot.tile.maps.all")),
      tile(t("loot.tile.expected"), c(exp), t("loot.tile.expected.sub")),
      tile(t("loot.tile.dropped"), c(real), t("loot.tile.dropped.sub"), ratio === null ? "" : ratio >= 90 ? "good" : ratio >= 60 ? "" : "low"),
      tile(t("loot.tile.ratio"), ratio === null ? "–" : ratio + "%", ratio === null ? "" : t(ratio >= 100 ? "loot.tile.ratio.more" : "loot.tile.ratio.of")),
      tile(t("loot.tile.hour"), mins > 0 ? c((real / mins) * 60) : "–", t("loot.tile.hour.sub")));
    runs.forEach((r) => {
      const row = h("div", "fr-row");
      const left = h("div", "fr-map");
      left.append(h("div", "fr-map-name", r.map), h("div", "fr-map-sub", r.at + " · " + (r.minutes >= 1 ? t("loot.row.minutes", { n: Math.round(r.minutes) }) : t("loot.row.under_minute"))));
      const cards = h("div", "fr-cards");
      r.fates.forEach((f) => { const im = document.createElement("img"); im.src = "fates/cards/" + encodeURIComponent(f) + ".png"; im.alt = f; im.title = f; im.onerror = () => im.replaceWith(h("span", "fr-card-name", f)); cards.append(im); });
      const nums = h("div", "fr-nums");
      const max = Math.max(r.expected, r.real, 1);
      const bars = h("div", "fr-bars");
      const be = h("div", "fr-bar exp"); be.style.width = (r.expected / max) * 100 + "%";
      const br = h("div", "fr-bar real" + (r.real < 0 ? " none" : r.real >= r.expected ? " up" : "")); br.style.width = (Math.max(0, r.real) / max) * 100 + "%";
      bars.append(be, br);
      const words = h("div", "fr-words");
      words.append(h("span", "fr-exp", t("loot.row.expected", { v: c(r.expected) })), h("span", "fr-real" + (r.real < 0 ? " none" : r.real >= r.expected ? " up" : ""), r.real < 0 ? t("loot.row.no_loot") : t("loot.row.real", { v: c(r.real) })));
      nums.append(words, bars);
      const shot = h("div", "fr-shot" + (r.picture ? "" : " none"));
      if (r.picture) { shot.style.backgroundImage = "url(" + r.picture + ")"; shot.title = t("loot.row.see_loot"); shot.onclick = () => openShot(r); }
      const del = h("button", "fr-del", "×"); del.type = "button"; del.title = t("loot.row.remove");
      del.onclick = (e) => { e.stopPropagation(); remove(r); };
      row.append(left, shot, cards, nums, del);
      if (r.loot && r.loot.length) row.title = r.loot.join(", ");
      list.append(row);
    });
    note.textContent = t("loot.note");
  }

  let undoBar = null;
  function remove(r) {
    removing.add(r.id);
    draw(lastRuns, lastPrices);
    const bar = undoBar = h("div", "fr-undo");
    const done = () => { bar.remove(); if (undoBar === bar) undoBar = null; };
    const u = h("button", "link-button", t("loot.undo")); u.type = "button";
    const timer = setTimeout(() => { removing.delete(r.id); post({ type: "fateruns-delete", id: r.id }); done(); }, 7000);
    u.onclick = () => { clearTimeout(timer); removing.delete(r.id); done(); draw(lastRuns, lastPrices); };
    bar.append(h("span", "", t("loot.removed", { map: r.map })), u);
    panel.append(bar);
  }

  const big = h("div", "welcome hidden fr-big");
  const bigBox = h("div", "welcome-box fr-big-box");
  big.append(bigBox); document.body.append(big);
  big.onclick = () => big.classList.add("hidden");
  function openShot(r) {
    bigBox.textContent = "";
    const im = document.createElement("img"); im.src = r.picture; im.alt = "";
    bigBox.append(h("div", "welcome-sub", r.map + " · " + r.at), im, h("p", "fr-big-loot", (r.loot || []).join(", ") || ""));
    big.classList.remove("hidden");
  }
  window.fateRunsMessage = (m) => draw(m.runs || [], m.prices);

  if (window.I18N) I18N.onChange(() => {
    [...switcher.children].forEach((b, i) => { b.textContent = t(RANGES[i][1]); });
    remindWord.textContent = t("loot.reminder"); headWord.textContent = t("loot.your_maps");
    drawHowto(); draw(lastRuns, lastPrices);
  });
  draw([], "");
  post({ type: "fateruns" });
})();
