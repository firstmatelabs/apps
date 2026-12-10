// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.


"use strict";

const $ = (id) => document.getElementById(id);
const h = (tag, cls, text) => { const e = document.createElement(tag); if (cls) e.className = cls; if (text !== undefined) e.textContent = text; return e; };
const post = (m) => window.chrome && window.chrome.webview && window.chrome.webview.postMessage(m);

const ht = (tag, cls, key, vars) => { const e = h(tag, cls, t(key, vars)); if (!vars) e.dataset.i18n = key; return e; };

const GROUPS = [
  { label: "nav.group.lab", pages: [["map", "nav.map"]] },
  { label: "nav.group.fates", pages: [["loot", "nav.loot"], ["fates", "nav.fates"]] },
  { label: "nav.group.help", pages: [["support", "nav.support"], ["ideas", "nav.ideas"]] },
  { label: "nav.group.system", pages: [["settings", "nav.settings"], ["check", "nav.check"], ["does", "nav.does"], ["about", "nav.about"]] },
];
const ICONS = {
  loot: '<ellipse cx="8" cy="4" rx="5" ry="2"/><path d="M3 4v4c0 1.1 2.2 2 5 2s5-.9 5-2V4M3 8v4c0 1.1 2.2 2 5 2s5-.9 5-2V8"/>',
  map: '<circle cx="3.5" cy="8" r="1.8"/><circle cx="12.5" cy="4" r="1.8"/><circle cx="12.5" cy="12" r="1.8"/><path d="M5.2 7.300l5.600-2.600M5.200 8.700l5.600 2.600"/>',
  settings: '<path d="M2 4.500h7M12 4.500h2M2 11.500h2M7 11.500h7"/><circle cx="10.500" cy="4.500" r="1.500"/><circle cx="5.500" cy="11.500" r="1.500"/>',
  does: '<path d="M8 1.800l5 2v4c0 3-2.200 5.300-5 6.400-2.800-1.100-5-3.400-5-6.400v-4z"/><path d="M5.800 8l1.600 1.600 2.900-3.100"/>',
  check: '<path d="M3 4.500h6M3 8h6M3 11.500h6"/><path d="M11 4l1 1 2-2M11 7.500l1 1 2-2M11 11l1 1 2-2"/>',
  about: '<circle cx="8" cy="8" r="6"/><path d="M8 7.500v3.500M8 5v.200"/>',
  support: '<path d="M2.5 3.5h11v7h-6l-3 2.500v-2.500h-2z"/><path d="M8 5.200v2.300M8 9.200v.100"/>',
  ideas: '<path d="M6 12.500h4M6.700 14.300h2.600M8 1.800a4 4 0 0 0-2.600 7c.500.500.600 1 .600 1.700h4c0-.700.100-1.200.600-1.700A4 4 0 0 0 8 1.800z"/>',
  feedback: '<path d="M8 1.800l1.800 3.700 4 .600-2.900 2.800.700 4L8 11l-3.600 1.900.700-4L2.200 6.100l4-.600z"/>',
  discord: '<path d="M4 4.500c1.300-.700 2.500-1 3.200-1l.300.700a9 9 0 0 1 1 0l.300-.700c.700 0 1.900.300 3.200 1 1.200 2 1.700 4 1.500 6.300-1 .800-2 1.200-3 1.400l-.600-1M4 4.500c-1.200 2-1.700 4-1.500 6.300 1 .800 2 1.200 3 1.400l.600-1M6 8.500h.01M10 8.500h.01"/>',
  fates: '<rect x="3.5" y="2" width="9" height="12" rx="1.5"/><path d="M8 5.200l.900 1.900 2 .200-1.500 1.400.400 2L8 9.700l-1.800 1 .400-2-1.500-1.400 2-.200z"/>',
};
const TIER_NAMES = ["", "Normal", "Cruel", "Merciless", "Eternal"];
const tierName = (n) => t("lab.tier." + n);
const COMPASS = ["E", "NE", "N", "NW", "W", "SW", "S", "SE"];
const compText = (c) => (COMPASS.includes(c) ? t("compass." + c) : c);

const HOLDS = { Hidden: "dark shrine", SilverKey: "silver key", SilverDoorReward: "silver cache", GoldKey: "golden key", GoldDoor: "golden door",
  GoldDoorModal: "golden door", Argus: "Argus", Gauntlet: "trap gauntlet", Payload: "escort", Puzzle: "puzzle", Trinket: "reliquary", SecretPassage: "hidden door" };

const FIGHT = [["Gargoyles", "Gargoyles"], ["ChronoStatues", "Idols"], ["ToggleStatues", "Conduits"], ["Portals", "Portals"], ["PowerPylons", "Fonts"], ["ChargeDisruptors", "Charge Disruptors"],
  ["Elemental", "Elementals"], ["Lieutenants", "Lieutenants"], ["Fonts", "Fonts"], ["Idols", "Idols"]];
const fightName = (s) => (FIGHT.find(([k]) => s.startsWith(k)) || [0, s.replace(/(Normal|Cruel|Merciless|Endgame)?\d*$/, "")])[1];
const holds = (nd) => (nd.end ? nd.s.map(fightName) : nd.s.map((s) => HOLDS[s] || s)).filter((v, i, a) => a.indexOf(v) === i);

const WORDS = { "dark shrine": "thing.darkShrine", "silver key": "thing.silverKey", "silver cache": "thing.silverCache", "golden key": "thing.goldenKey",
  "golden door": "thing.goldenDoor", Argus: "thing.argus", "trap gauntlet": "thing.trapGauntlet", escort: "thing.escort", puzzle: "thing.puzzle",
  reliquary: "thing.reliquary", "hidden door": "thing.hiddenDoor", "Trap gauntlet": "thing.trapGauntlet.title", Escort: "thing.escort.title",
  Puzzle: "thing.puzzle.title", Reliquary: "thing.reliquary.title", "Golden key": "thing.goldenKey.title", "Golden door": "thing.goldenDoor.title",
  "Silver key": "thing.silverKey.title", "Silver cache": "thing.silverCache.title", Trap: "thing.trap.title", Plain: "thing.plain",
  Gargoyles: "fight.gargoyles", Statues: "fight.statues", Portals: "fight.portals", Fonts: "fight.fonts", Elementals: "fight.elementals",
  Lieutenants: "fight.lieutenants", Idols: "fight.idols", Conduits: "fight.conduits" };
const word = (w) => (WORDS[w] ? t(WORDS[w]) : w);

const state = { skipped: {}, day: null, doors: {}, guides: {}, numbers: true, hiddenDoors: false, extras: false, extrasOff: new Set(), via: {}, planner: true, overlay: true, overlayGuide: true, voice: false, steps: [], notes: "", shrinesUsed: new Set(), exact: {}, exactRooms: false, exactThere: false, run: null, room: null, shrines: false, labTimer: false, fontSkip: false, fontDone: false, runClock: {}, viewTier: 4, idle: t("room.idle") };

const art = {};
["panel", "bar", "lit/plain", "lit/skull", "lit/skull_end", "lit/ring", "lit/silver_key", "lit/golden_key", "lit/golden_door", "lit/silver_door"].forEach((n) => {
  const im = new Image();
  im.onload = () => { art[n] = im; drawMap(); };
  im.src = "art/map/" + n + ".png";
});

function buildNav() {
  const nav = $("nav");
  GROUPS.forEach((group) => {
    const box = h("div", "group");
    box.append(ht("div", "group-label", group.label));
    group.pages.forEach(([id, name]) => {
      const button = h("button", "nav");
      button.dataset.page = id;
      button.title = t(name); button.dataset.i18nTitle = name;
      button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true">' + ICONS[id] + "</svg>";
      button.append(ht("span", "", name));
      button.addEventListener("click", () => showPage(id, group.label, name));
      box.append(button);
    });
    nav.append(box);
  });
}

let currentPage = "map";
function showPage(id, section, name) {
  if (id === "discord") { post({ type: "discord" }); return; }
  currentPage = id;
  if (id === "map" || id === "loot") { try { localStorage.setItem("labmate-page", id); } catch (e) {  } }
  if (id === "support" && window.supportOpened) window.supportOpened();
  if ((id === "ideas" || id === "feedback") && window.casesOpened) window.casesOpened(id);
  if (id === "fates" && window.offerFateTune) window.offerFateTune();
  document.querySelectorAll(".nav").forEach((b) => b.classList.toggle("on", b.dataset.page === id));
  document.querySelectorAll(".page").forEach((p) => p.classList.toggle("on", p.id === "page-" + id));
  showCrumbs(id, section, name);
}
let crumbsShown = null;

function showCrumbs(id, section, name) {
  crumbsShown = [id, section, name];
  const g = GROUPS.find((gr) => gr.pages.some((p) => p[0] === id));
  $("crumb-section").textContent = g ? t(g.label) : section;
  $("crumb-page").textContent = g ? t(g.pages.find((p) => p[0] === id)[1]) : name;
}

function buildTabs() {
  const tabs = $("lab-tabs");
  tabs.textContent = "";
  for (let t = 1; t <= 4; t++) {
    const b = h("button", "lab-tab" + (t === state.viewTier ? " on" : "") + (state.run && state.run.tier === t ? " live" : ""));
    b.append(h("span", "lab-tab-name", tierName(t)));
    const nodes = tierNodes(t);
    const live = state.run && state.run.tier === t;
    b.append(h("span", "lab-tab-sub", live ? window.t("lab.tab.yourRun", { n: nodes.length }) : nodes.length ? window.t("lab.tab.rooms", { n: nodes.length }) : ""));
    b.addEventListener("click", () => { state.viewTier = t; buildTabs(); drawMap(); });
    tabs.append(b);
  }
}

function tierNodes(t) {
  if (!state.day) return [];
  const tier = state.day.tiers.find((x) => x.tier === t);
  return tier ? tier.nodes : [];
}

function normalLinks(nd) {
  const pass = nd.s.filter((s) => s === "SecretPassage").length;
  const out = [];
  nd.links.forEach((to, k) => { if (to >= 0 && k < nd.links.length - pass) out.push([k + 1, to]); });
  return out;
}

const ROOM_CHANGE = 200;
const BACKTRACK = 600;
const SHRINE_DETOUR = 700;
function walkThrough(tier, nodes, n, from, to, forShrine) {
  const doors = (state.doors[tier] || {})[n];
  const doorTo = (other) => {
    const k = nodes[n].links.indexOf(other);
    return k >= 0 && doors ? doors[k + 1] : null;
  };
  const a = doorTo(from), b = doorTo(to);
  const known = a && b && a.x !== undefined;
  const straight = known ? Math.hypot(a.x - b.x, a.y - b.y) : 900;
  if (!forShrine) return straight + ROOM_CHANGE;
  const guide = (state.guides[tier] || {})[n];
  const spots = guide ? guide.spots.filter((p) => p.name.toLowerCase().includes("hidden")) : [];
  if (!known || !spots.length) return Math.max(straight, 2 * SHRINE_DETOUR) + ROOM_CHANGE;

  const at = {};
  spots.forEach((p) => { const k = p.x + "," + p.y; at[k] = at[k] || { x: p.x, y: p.y, times: 0 }; at[k].times += p.times; });
  const all = Object.values(at), total = all.reduce((t, p) => t + p.times, 0) || 1;
  return all.reduce((t, p) => t + (Math.hypot(a.x - p.x, a.y - p.y) + Math.hypot(p.x - b.x, p.y - b.y)) * p.times / total, 0) + ROOM_CHANGE;
}

let lastHeading = "";
function tellHeading(tier, from, to) {
  const k = tier + "|" + from + "|" + to;
  if (k === lastHeading) return;
  lastHeading = k;
  post({ type: "heading", tier, from, to });
}

function allLinks(nd) {
  const pass = nd.s.filter((s) => s === "SecretPassage").length;
  return nd.links.map((to, k) => ({ door: k + 1, to, hidden: k >= nd.links.length - pass })).filter((l) => l.to >= 0);
}

const hasGoldDoor = (nd) => nd.s.includes("GoldDoor") || nd.s.includes("GoldDoorModal");

const routeShrines = () => state.shrines && !(state.fontSkip && state.fontDone);

function labRoute(nodes, cur, seen, shrines, tier, from) {
  const none = { way: [], moves: [], cost: 0 };
  const goal = nodes.findIndex((n) => n.end === 3);
  if (goal < 0 || cur < 0) return none;

  const shut = new Set(nodes.filter((n) => n.end && n.end !== 3 && seen.has(n.i)).map((n) => n.i));
  const reach = new Set([cur]);
  for (const q = [cur]; q.length;) {
    for (const l of allLinks(nodes[q.shift()])) {
      if (!shut.has(l.to) && !reach.has(l.to) && (!l.hidden || state.hiddenDoors)) { reach.add(l.to); q.push(l.to); }
    }
  }
  const shrineRooms = shrines ? nodes.filter((n) => n.s.includes("Hidden") && !seen.has(n.i) && n.i !== cur && reach.has(n.i)).map((n) => n.i) : [];

  const skip = state.via[tier] || new Set();
  const extraRooms = state.extras ? nodes.filter((n) => !n.end && wantedExtras(n).length && !skip.has(n.i) && !seen.has(n.i) && n.i !== cur && reach.has(n.i)).map((n) => n.i) : [];
  const viaRooms = [...extraRooms].filter((i) => !seen.has(i) && i !== cur && reach.has(i));
  const need = [...new Set([...shrineRooms, ...viaRooms])];
  const key0 = nodes.some((n) => n.s.includes("GoldKey") && (seen.has(n.i) || n.i === cur));
  const id = (n, f, left, k, sh) => n + "|" + f + "|" + left.join(",") + "|" + k + "|" + (sh ? 1 : 0);
  const open = [{ n: cur, f: from === undefined ? -1 : from, left: need, key: key0, sh: false, cost: 0, back: null, move: null }];
  const best = new Map([[id(cur, open[0].f, need, key0, false), 0]]);
  while (open.length) {
    let at = 0;
    for (let i = 1; i < open.length; i++) if (open[i].cost < open[at].cost) at = i;
    const st = open.splice(at, 1)[0];
    if (st.n === goal && st.left.length === 0) {
      const way = [], moves = [];
      for (let s = st; s; s = s.back) { way.unshift(s.n); if (s.move) moves.unshift(s.move); }
      return { way, moves, cost: st.cost };
    }
    const here = nodes[st.n];
    for (const l of allLinks(here)) {
      if (l.hidden && !state.hiddenDoors) continue;
      if (shut.has(l.to)) continue;
      const there = nodes[l.to];
      const locked = hasGoldDoor(here) && !l.hidden && !there.s.includes("GoldKey") && there.mx > here.mx;
      if (locked && !st.key) continue;
      const left = st.left.filter((x) => x !== l.to);
      const key = st.key || there.s.includes("GoldKey");

      const cost = st.cost + walkThrough(tier, nodes, st.n, st.f, l.to, st.sh) + (l.to === st.f ? BACKTRACK : 0);
      const sh = st.left.includes(l.to);
      const k = id(l.to, st.n, left, key, sh);
      if (!best.has(k) || best.get(k) > cost) {
        best.set(k, cost);
        open.push({ n: l.to, f: st.n, left, key, sh, cost, back: st, move: { from: st.n, to: l.to, door: l.door, hidden: l.hidden, forKey: there.s.includes("GoldKey") && !st.key } });
      }
    }
  }
  return none;
}

const EXTRAS = [["Argus", "A", "#B48CFF", "Argus"], ["Gauntlet", "T", "#FF9F5A", "Trap"], ["Puzzle", "P", "#5BB4FF", "Puzzle"],
  ["Trinket", "R", "#F2C14E", "Reliquary"], ["Payload", "E", "#5FD08A", "Escort"]];
let extraHits = [];

const EXTRA_PIECE = { Argus: "Argus", Gauntlet: "Trap gauntlet", Puzzle: "Puzzle", Trinket: "Reliquary", Payload: "Escort" };
function wantedExtras(n) { return state.extras ? EXTRAS.filter(([k]) => n.s.includes(k) && !state.extrasOff.has(k)).map(([k, , , name]) => ({ kind: k, name })) : []; }
function extraMarks(n) {
  if (!state.extras || n.end) return [];
  return EXTRAS.filter(([k]) => n.s.includes(k) && !state.extrasOff.has(k)).map(([k, letter, colour, name]) => ({ kind: k, letter, colour, name }));
}

function drawTakeRow() {
  const box = $("take-row");
  if (!box) return;
  box.textContent = "";

  box.append(ht("span", "row-title", "lab.take.title"));
  const shrine = h("button", "go-chip take-chip" + (state.shrines ? " on" : ""));
  shrine.type = "button";
  shrine.append(h("span", "extra-dot shrine-dot"), ht("span", "", "lab.take.shrine"));
  shrine.addEventListener("click", () => {
    state.shrines = !state.shrines;
    post({ type: "setting", name: "shrineRoute", value: state.shrines });
    drawTakeRow(); drawMap(); drawRoom(); if (typeof sendOverlay === "function") sendOverlay();
  });
  box.append(shrine);
  EXTRAS.forEach(([k, letter, colour, name]) => {
    const on = state.extras && !state.extrasOff.has(k);
    const chip = h("button", "go-chip take-chip" + (on ? " on" : ""));
    chip.type = "button";
    const dot = h("span", "extra-dot", letter); dot.style.background = colour;
    chip.append(dot, ht("span", "", WORDS[name]));
    chip.addEventListener("click", () => {
      if (!state.extras) {
        state.extras = true; post({ type: "setting", name: "labExtras", value: true });
        EXTRAS.forEach(([o]) => { const want = o === k; if (want === state.extrasOff.has(o)) { if (want) state.extrasOff.delete(o); else state.extrasOff.add(o); post({ type: "setting", name: "extra:" + o, value: want }); } });
      } else {
        const wasOff = state.extrasOff.has(k);
        if (wasOff) state.extrasOff.delete(k); else state.extrasOff.add(k);
        post({ type: "setting", name: "extra:" + k, value: wasOff });
        if (EXTRAS.every(([o]) => state.extrasOff.has(o))) { state.extras = false; post({ type: "setting", name: "labExtras", value: false }); }
      }
      drawTakeRow(); drawMap(); drawRoom(); if (typeof sendOverlay === "function") sendOverlay();
    });
    box.append(chip);
  });
}
function drawExtrasKinds() {
  const box = $("extras-kinds");
  if (!box) return;
  box.classList.toggle("hidden", !state.extras);
  if (box.childElementCount) { box.querySelectorAll("input").forEach((i) => { i.checked = !state.extrasOff.has(i.dataset.kind); }); return; }
  EXTRAS.forEach(([k, letter, colour, name]) => {
    const tick = h("label", "extra-kind");
    const input = document.createElement("input"); input.type = "checkbox"; input.dataset.kind = k; input.checked = !state.extrasOff.has(k);
    input.addEventListener("change", () => {
      if (input.checked) state.extrasOff.delete(k); else state.extrasOff.add(k);
      post({ type: "setting", name: "extra:" + k, value: input.checked }); drawMap();
    });
    const dot = h("span", "extra-dot", letter); dot.style.background = colour;
    tick.append(input, dot, ht("span", "", WORDS[name]));
    box.append(tick);
  });
}

function drawMap() {
  extraHits = [];
  const c = $("lab-map");
  const g = c.getContext("2d");
  g.clearRect(0, 0, c.width, c.height);
  if (art.panel) g.drawImage(art.panel, 0, 0);
  const nodes = tierNodes(state.viewTier);
  $("map-sub").textContent = state.day ? t("map.sub", { tier: tierName(state.viewTier) }) : "";
  if (!nodes.length) return;

  const P = (n) => [83 + n.mx * 92.6, 87 + n.my * 115];
  const live = state.run && state.run.tier === state.viewTier;
  const seen = new Set(live ? state.run.visited : []);

  const route = live ? labRoute(nodes, state.run.node, new Set([...seen].filter((i) => i !== state.run.node)), routeShrines(), state.viewTier, state.run.previous)
    : labRoute(nodes, 0, new Set(), routeShrines(), state.viewTier, -1);

  if (live) {
    const here = nodes[state.run.node];
    const go = here && state.room && state.roomGo && state.roomGo.seed === state.room.seed && state.roomGo.name === "Hidden door" ? allLinks(here).find((l) => l.hidden) : null;
    tellHeading(state.viewTier, state.run.node, go ? go.to : route.moves.length ? route.moves[0].to : -1);
  }
  drawStrip(nodes, route, live);
  drawPlanner(nodes);
  drawSummary(nodes);
  const onWay = new Set(), onWayHidden = new Set();
  route.moves.forEach((mv) => (mv.hidden ? onWayHidden : onWay).add(Math.min(mv.from, mv.to) + "-" + Math.max(mv.from, mv.to)));
  g.lineCap = "round";

  const bar = (x1, y1, x2, y2) => {
    const im = art.bar;
    if (!im) return;
    const far = Math.hypot(x2 - x1, y2 - y1);
    g.save(); g.translate(x1, y1); g.rotate(Math.atan2(y2 - y1, x2 - x1));
    for (let x = 0; x < far; x += im.width) g.drawImage(im, 0, 0, Math.min(im.width, far - x), im.height, x, -im.height / 2, Math.min(im.width, far - x), im.height);
    g.restore();
  };
  const first = nodes.find((n) => n.i === 0), lastRoom = nodes.find((n) => n.end === 3);
  if (first) bar(36, P(first)[1], P(first)[0], P(first)[1]);
  if (lastRoom) bar(P(lastRoom)[0], P(lastRoom)[1], c.width - 38, P(lastRoom)[1]);
  const drawn = new Set();
  nodes.forEach((n) => n.links.forEach((l) => {
    const key = Math.min(n.i, l) + "-" + Math.max(n.i, l);
    if (l < 0 || drawn.has(key)) return;
    drawn.add(key);
    const [x1, y1] = P(n), [x2, y2] = P(nodes[l]);
    bar(x1, y1, x2, y2);
  }));

  const dirs = state.doors[state.viewTier] || {};
  const R = 32;

  const facing = (n, k) => {

    if (n.end && n.links[k] >= 0 && nodes[n.links[k]]) return nodes[n.links[k]].mx > n.mx ? [1, 0] : [-1, 0];
    const ang = dirs[n.i] && dirs[n.i][k + 1] ? dirs[n.i][k + 1].ang : undefined;
    return ang === undefined ? null : [Math.cos(ang * Math.PI / 180), -Math.sin(ang * Math.PI / 180)];
  };
  const CLEAR = 8;
  const add = (p, q) => [p[0] + q[0], p[1] + q[1]], sub = (p, q) => [p[0] - q[0], p[1] - q[1]], mul = (p, s) => [p[0] * s, p[1] * s];
  const dot2 = (p, q) => p[0] * q[0] + p[1] * q[1], len = (p) => Math.hypot(p[0], p[1]);
  const unit = (p) => { const l = len(p) || 1; return [p[0] / l, p[1] / l]; };

  const blocked = (from, to, target) => {
    const seg = sub(to, from), len2 = dot2(seg, seg);
    return nodes.some((o) => {
      if (o.i === target) return false;
      const centre = P(o);
      const s = len2 === 0 ? 0 : Math.min(1, Math.max(0, dot2(sub(centre, from), seg) / len2));
      return len(sub(add(from, mul(seg, s)), centre)) < R - 2;
    });
  };
  const hiddenAt = (n, k) => k >= n.links.length - n.s.filter((s) => s === "SecretPassage").length;
  const dots = [];
  const later = [];
  nodes.forEach((n) => n.links.forEach((l, k) => {
    if (l < 0 || l < n.i) return;
    const m = nodes[l];
    const hid = hiddenAt(n, k);
    const hot = (hid ? onWayHidden : onWay).has(n.i + "-" + l);
    const A = P(n), B = P(m), dir = facing(n, k);

    const fight = n.end ? n : m.end ? m : null, other = fight === n ? m : n;
    const waysIn = fight ? nodes.filter((o) => !o.end && o.mx < fight.mx && o.links.includes(fight.i)).length : 0;
    const izaro = !hid && !!fight && (other.mx > fight.mx || waysIn <= 1);
    const colour = hot || izaro ? "#F2B83A" : hid ? "#C9D1DC" : "#28A0E1";

    const stroke = (draw) => later.push(() => {

      g.strokeStyle = "#0F0F0F"; g.lineWidth = 5; g.beginPath(); draw(); g.stroke();
      g.setLineDash(hid ? [9, 7] : []);
      g.strokeStyle = colour; g.lineWidth = 2.6; g.beginPath(); draw(); g.stroke();
      g.setLineDash([]);
    });
    if (n.end && !hid) {

      const u = unit(sub(B, A)), d0 = add(A, mul(u, R + 3)), e0 = sub(B, mul(u, R - 4));
      stroke(() => { g.moveTo(d0[0], d0[1]); g.lineTo(e0[0], e0[1]); });
      dots.push([d0, colour]);
      return;
    }
    if (!dir) { stroke(() => { g.moveTo(A[0], A[1]); g.lineTo(B[0], B[1]); }); return; }
    let d = add(A, mul(dir, R + 3));

    const across = unit([A[1] - B[1], B[0] - A[0]]);
    const side = dot2(sub(d, A), across);
    if (Math.abs(side) < CLEAR) d = add(d, mul(across, (side < 0 ? -1 : 1) * (CLEAR - Math.abs(side))));
    const straightEnd = add(B, mul(unit(sub(d, B)), R - 4));
    if (!blocked(d, straightEnd, l)) {
      stroke(() => { g.moveTo(d[0], d[1]); g.lineTo(straightEnd[0], straightEnd[1]); });
    } else {

      const reach = 0.2 * len(sub(B, A)) + 10;
      const c1 = add(d, mul(dir, reach));
      const v = unit(sub(c1, B));
      const end = add(B, mul(v, R - 4));
      const c2 = add(end, mul(v, reach * 0.3));
      stroke(() => { g.moveTo(d[0], d[1]); g.bezierCurveTo(c1[0], c1[1], c2[0], c2[1], end[0], end[1]); });
    }
    dots.push([d, colour]);
  }));
  nodes.forEach((n) => {
    const [x, y] = P(n);
    const icon = n.end === 3 ? "lit/skull_end" : n.end ? "lit/skull" : n.s.includes("GoldKey") ? "lit/golden_key"
      : n.s.includes("GoldDoor") || n.s.includes("GoldDoorModal") ? "lit/golden_door" : n.s.includes("SilverKey") ? "lit/silver_key"
      : n.s.includes("SilverDoorReward") ? "lit/silver_door" : n.s.includes("Trinket") ? "lit/ring" : "lit/plain";
    const r = 32;

    if (art[icon]) g.drawImage(art[icon], Math.round(x - art[icon].width / 2), Math.round(y - art[icon].height / 2));
    if (live && n.i === state.run.node) {

      g.strokeStyle = "#1FD08A"; g.lineWidth = 4; g.beginPath(); g.arc(x, y, r + 3, 0, 7); g.stroke();
    }
    if (state.look && state.look.tier === state.viewTier && state.look.node === n.i) {
      g.strokeStyle = "#FFFFFF"; g.lineWidth = 3; g.setLineDash([6, 5]); g.beginPath(); g.arc(x, y, r + 3, 0, 7); g.stroke(); g.setLineDash([]);
    }

    if (!n.end && n.s.includes("Hidden")) {

      g.save(); g.translate(x, y + r + 16); g.rotate(Math.PI / 4);
      g.fillStyle = "#0F0F0F"; g.fillRect(-10, -10, 20, 20);
      g.fillStyle = "#B3261E"; g.fillRect(-8, -8, 16, 16);
      g.strokeStyle = "#FFFFFF"; g.lineWidth = 1.5; g.strokeRect(-8, -8, 16, 16);
      g.restore();
    }

    extraMarks(n).forEach((m, k, all) => {
      const mx = x + (k - (all.length - 1) / 2) * 22 + (!n.end && n.s.includes("Hidden") ? 26 : 0), my = y + r + 16;
      g.fillStyle = "#0F0F0F"; g.beginPath(); g.arc(mx, my, 11, 0, 7); g.fill();
      g.fillStyle = m.colour; g.beginPath(); g.arc(mx, my, 10, 0, 7); g.fill();
      g.fillStyle = "#0E1116"; g.font = "700 12px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "center"; g.fillText(m.letter, mx, my + 4);
      extraHits.push({ x: mx, y: my, tier: state.viewTier, node: n.i });
    });
    if (extraMarks(n).length) {

      const off = (state.via[state.viewTier] || new Set()).has(n.i);
      g.strokeStyle = off ? "rgba(160,166,178,0.6)" : "#F2C14E"; g.lineWidth = 3; g.setLineDash([4, 4]); g.beginPath(); g.arc(x, y, r + 8, 0, 7); g.stroke(); g.setLineDash([]);
    }
    if (false && state.numbers) {
      g.font = "600 11px 'Geist Mono', monospace"; g.textAlign = "center";
      g.fillStyle = "rgba(242,244,247,0.7)";
      g.fillText(String(n.num), x - r - 4, y - r + 6);
    }
  });
  later.forEach((draw) => draw());
  dots.forEach(([p, colour]) => {
    g.fillStyle = "#0F0F0F"; g.beginPath(); g.arc(p[0], p[1], 7, 0, 7); g.fill();
    g.fillStyle = colour; g.beginPath(); g.arc(p[0], p[1], 5, 0, 7); g.fill();
  });
}

function drawStrip(nodes, route, live) {
  const strip = $("route-strip");
  strip.textContent = "";
  strip.classList.toggle("hidden", route.moves.length === 0);
  if (!route.moves.length) return;
  const dirs = state.doors[state.viewTier] || {};
  strip.append(h("span", "strip-label", live ? t("lab.strip.fromHere") : t("lab.strip.route")));
  const items = [];
  route.moves.forEach((mv) => {
    const from = nodes[mv.from], to = nodes[mv.to];
    if (!from.end) {
      const door = dirs[mv.from] && dirs[mv.from][mv.door];
      const comp = door ? COMPASS[Math.floor((door.ang + 22.5) / 45) % 8] : "?";
      const chip = h("span", "strip-step" + (from.s.includes("Hidden") ? " shrine" : "") + (mv.hidden ? " hidden" : ""), compText(comp));
      chip.title = t("lab.strip.room", { n: from.num }) + (mv.hidden ? t("lab.strip.hiddenDoor") : "") + (mv.forKey ? t("lab.strip.forKey") : "");
      items.push(mv.forKey ? [h("span", "strip-key", t("lab.strip.gk")), chip] : [chip]);
    }
    if (to.end) items.push([h("span", "strip-izaro", t("common.izaro"))]);
  });
  items.forEach((parts, i) => {
    if (i) strip.append(h("span", "strip-sep", "\u203A"));
    parts.forEach((el) => strip.append(el));
  });
}

function drawPlanner(nodes) {

  $("planner").classList.add("hidden");
  const fastB = document.querySelector(".under-map .route-fast"), shrineB = document.querySelector(".under-map .route-shrine");
  if (!fastB || !shrineB) return;
  const fast = nodes.length ? labRoute(nodes, 0, new Set(), false, state.viewTier, -1) : { way: [] };
  const all = nodes.length ? labRoute(nodes, 0, new Set(), true, state.viewTier, -1) : { way: [] };
  const shrines = nodes.filter((n) => n.s.includes("Hidden")).length;
  const extra = all.way.length - fast.way.length;
  fastB.textContent = fast.way.length ? t("lab.planner.fastestRooms", { n: fast.way.length }) : t("lab.planner.fastest");
  shrineB.textContent = shrines && all.way.length ? (extra > 0 ? t("lab.planner.shrinesMore", { n: extra }) : t("lab.planner.shrinesNoMore")) : t("lab.planner.shrines");
}

function mapClick(e) {
  const c = $("lab-map"), box = c.getBoundingClientRect();
  const x = (e.clientX - box.left) * c.width / box.width, y = (e.clientY - box.top) * c.height / box.height;

  const mark = extraHits.find((m) => Math.hypot(m.x - x, m.y - y) < 13);
  if (mark) {
    const set = state.via[mark.tier] || (state.via[mark.tier] = new Set());
    if (set.has(mark.node)) set.delete(mark.node); else set.add(mark.node);
    drawMap(); drawRoom(); if (typeof sendOverlay === "function") sendOverlay();
    return;
  }
  const nodes = tierNodes(state.viewTier);
  const hit = nodes.find((n) => Math.hypot(83 + n.mx * 92.6 - x, 87 + n.my * 115 - y) < 36);
  const mine = hit && state.run && state.run.tier === state.viewTier && state.run.node === hit.i;
  state.look = hit && !mine && !(state.look && state.look.tier === state.viewTier && state.look.node === hit.i) ? { tier: state.viewTier, node: hit.i } : null;
  drawMap(); drawRoom();
}

function drawSummary(nodes) {
  const box = $("lab-summary");
  box.textContent = "";
  box.classList.toggle("hidden", nodes.length === 0);
  if (!nodes.length) return;
  const fights = nodes.filter((n) => n.end).map((n, i) => (i + 1) + ". " + (holds(n).join(" and ") || "Plain"));
  const count = (name) => nodes.filter((n) => !n.end && n.s.includes(name)).length;
  const things = [["Hidden", "dark shrine"], ["SilverKey", "silver key"], ["SilverDoorReward", "silver cache"], ["Argus", "Argus"], ["Trinket", "reliquary"],
    ["Gauntlet", "trap gauntlet"], ["Puzzle", "puzzle"], ["Payload", "escort"], ["SecretPassage", "hidden door"]]
    .map(([k, w]) => [count(k), w]).filter(([n]) => n > 0).map(([n, w]) => n + " " + (n > 1 && w !== "Argus" ? (w === "reliquary" ? "reliquaries" : w + "s") : w));
  if (nodes.some((n) => n.s.includes("GoldKey"))) things.push("golden key and door");
  const line = (label, text) => { const row = h("div", "sum-row"); row.append(h("span", "sum-label", label), h("span", "sum-text", text)); box.append(row); };
  const izaro = h("div", "sum-row");
  izaro.append(h("span", "sum-label go-label", t("common.izaro")));
  nodes.filter((n) => n.end).forEach((n, i) => izaro.append(h("span", "izaro-pill", (i + 1) + ". " + (holds(n).map(word).join(" + ") || word("Plain")))));
  box.append(izaro);

}

let view = "guide";
try { view = localStorage.getItem("labmate-view") || "guide"; } catch (e) { view = "guide"; }
if (view !== "guide" && view !== "exact") view = "blur";
function showView() {
  document.querySelectorAll("#view-switch .mode").forEach((b) => b.classList.toggle("on", b.dataset.view === view));
}
document.querySelectorAll("#view-switch .mode").forEach((b) => b.addEventListener("click", () => {
  view = b.dataset.view;
  try { localStorage.setItem("labmate-view", view); } catch (e) {  }
  showView();

  state.exactRooms = view !== "guide" && state.exactThere;
  post({ type: "setting", name: "exactRooms", value: view !== "guide" });
  drawRoom();
}));

function blobsOf(made) {
  if (made.blobs) return made.blobs;
  const fl = made.fl, k = 14, out = [];
  for (let by = 0; by * k < fl.h; by++) for (let bx = 0; bx * k < fl.w; bx++) {
    let n = 0;
    for (let y = by * k; y < by * k + k; y++) for (let x = bx * k; x < bx * k + k; x++) if (fl.at(x, y)) n++;
    if (n >= k * k * 0.3) out.push([(bx + 0.5) * k * fl.step, (by + 0.5) * k * fl.step]);
  }
  made.blobs = { at: out, size: k * fl.step };
  return made.blobs;
}

const GOLD_KEY_SPOTS = { OH_branch_door: [288, 564], C_branch_door: [264, 540], RT_branch_door: [264, 540], P_branch_door: [264, 540] };
function goldKeySpot(area) {
  const m = /Labyrinth_(.+)$/.exec(area || "");
  return m ? GOLD_KEY_SPOTS[m[1].replace(/_#$/, "")] || null : null;
}

function landmark(name) {
  const n = name.toLowerCase();
  return n.includes("gauntlet") ? "Trap gauntlet" : n.includes("payload") ? "Escort" : n.includes("puzzle") ? "Puzzle" : n.includes("reliquary") ? "Reliquary"
    : n.includes("argus") || n.includes("minotaur") ? "Argus" : n.includes("gold") && n.includes("key") ? "Golden key" : n.includes("gold") ? "Golden door"
    : n.includes("silver") && n.includes("key") ? "Silver key" : n.includes("silver") ? "Silver cache" : "";
}

function fewBends(pts, slack) {
  if (pts.length < 3) return pts;
  const a = pts[0], b = pts[pts.length - 1], len = Math.hypot(b[0] - a[0], b[1] - a[1]) || 1;
  let worst = 0, at = -1;
  for (let i = 1; i < pts.length - 1; i++) {
    const d = Math.abs((b[0] - a[0]) * (a[1] - pts[i][1]) - (a[0] - pts[i][0]) * (b[1] - a[1])) / len;
    if (d > worst) { worst = d; at = i; }
  }
  if (worst <= slack) return [a, b];
  return fewBends(pts.slice(0, at + 1), slack).slice(0, -1).concat(fewBends(pts.slice(at), slack));
}

function exactGuide(d) {
  if (d.made) return d.made;
  const raw = atob(d.floor);
  const bits = new Uint8Array(raw.length);
  for (let i = 0; i < raw.length; i++) bits[i] = raw.charCodeAt(i);
  const at = (x, y) => x >= 0 && y >= 0 && x < d.bw && y < d.bh && ((bits[(y * d.bw + x) >> 3] >> ((y * d.bw + x) & 7)) & 1) === 1;

  const k = 2, bw = Math.ceil(d.bw / k), bh = Math.ceil(d.bh / k), heat = new Uint8Array(bw * bh);
  for (let y = 0; y < d.bh; y++) for (let x = 0; x < d.bw; x++) if (at(x, y)) heat[Math.floor(y / k) * bw + Math.floor(x / k)] = 1;
  d.made = { exact: true, step: d.step * k, bw, bh, built: 1, heat, spots: (d.pieces || []).map((p) => ({ name: p.name, x: p.x, y: p.y, times: 1 })),
    doors: (d.doors || []).map((o) => ({ n: o.n, x: o.x, y: o.y })), fl: { at, w: d.bw, h: d.bh, step: d.step } };
  return d.made;
}

function floorPath(fl, pts) {
  const snap = (p) => {
    const x = Math.round(p[0] / fl.step), y = Math.round(p[1] / fl.step);
    for (let r = 0; r < 40; r++) for (let yy = y - r; yy <= y + r; yy++) for (let xx = x - r; xx <= x + r; xx++) if (fl.at(xx, yy)) return [xx, yy];
    return [x, y];
  };
  const P = pts.map(snap);
  const out = [];
  for (let k = 0; k + 1 < P.length; k++) {
    const s = P[k], e = P[k + 1];
    const prev = new Int32Array(fl.w * fl.h).fill(-2);
    const id = (x, y) => y * fl.w + x;
    const queue = [id(s[0], s[1])];
    prev[queue[0]] = -1;
    const goal = id(e[0], e[1]);
    for (let q = 0; q < queue.length; q++) {
      const c = queue[q];
      if (c === goal) break;
      const x = c % fl.w, y = (c - x) / fl.w;
      for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1], [1, 1], [1, -1], [-1, 1], [-1, -1]]) {
        const nx = x + dx, ny = y + dy;
        if (fl.at(nx, ny) && prev[id(nx, ny)] === -2) { prev[id(nx, ny)] = c; queue.push(id(nx, ny)); }
      }
    }
    if (prev[goal] === -2) { out.push(s, e); continue; }
    const seg = [];
    for (let c = goal; c !== -1; c = prev[c]) seg.push([c % fl.w, Math.floor(c / fl.w)]);
    seg.reverse().forEach((p) => out.push(p));
    if (k + 2 < P.length) out.push(null);
  }
  return out.map((p) => (p ? [p[0] * fl.step, p[1] * fl.step] : null));
}

let roomHits = [], roomHitSeed = null;
function drawRoom() {
  roomHits = [];

  const look = state.look && state.day && tierNodes(state.look.tier)[state.look.node] ? state.look : null;
  const room = look ? { node: look.node, seed: "look" } : state.room;
  const mine = state.run && look && state.run.tier === look.tier ? state.run.visited : [];
  const run = look ? { tier: look.tier, visited: mine, previous: -1 } : state.run;
  $("plan-back").classList.toggle("hidden", !look);
  const nodes = room && run && state.day ? tierNodes(run.tier) : [];
  const nd = nodes[room ? room.node : -1];
  const live = !!nd;
  $("room-plan").classList.toggle("hidden", !live);
  $("plan-legend").classList.toggle("hidden", !live);
  $("plan-idle").classList.toggle("hidden", live);
  $("plan-idle").textContent = state.idle;
  $("view-switch").classList.toggle("hidden", !state.exactThere || !live);
  if (!live) { $("plan-sub").textContent = ""; $("step-card").classList.add("hidden"); $("plan-holds").classList.add("hidden"); return; }
  const has = holds(nd);
  $("plan-holds").classList.add("hidden");
  $("plan-holds").textContent = has.length ? t(nd.end ? "room.holds.izaro" : "room.holds.in", { list: has.map(word).join(t("common.listJoin")) }) : "";
  $("plan-sub").textContent = look ? t("room.lookingAhead") : "";
  const c = $("room-plan");
  const g = c.getContext("2d");
  g.fillStyle = "#0A0C10";
  g.fillRect(0, 0, c.width, c.height);
  labelsDrawn.length = 0;

  const planDots = [];
  let planRoute = null;
  const got = !look && state.exactRooms && view !== "guide" ? state.exact[room.seed] : null;
  const exact = got && got.floor ? exactGuide(got) : null;
  const roomDoors = exact && exact.doors.length ? exact.doors : Object.values(((state.doors[run.tier] || {})[room.node]) || {}).map((d) => ({ n: d.n, x: d.x, y: d.y }));
  const usual = (state.guides[run.tier] || {})[room.node] || null;
  const guide = exact || usual;
  const sketchy = exact && view !== "exact" && view !== "sketch";

  const U = (x, y) => [x - y, -(x + y) * 0.75];
  let x0 = 1e9, x1 = -1e9, y0 = 1e9, y1 = -1e9;
  const grow = (ux, uy) => { if (ux < x0) x0 = ux; if (ux > x1) x1 = ux; if (uy < y0) y0 = uy; if (uy > y1) y1 = uy; };
  if (guide && guide.heat) {

    for (let y = 0; y < guide.bh; y++) for (let x = 0; x < guide.bw; x++) if (guide.heat[y * guide.bw + x]) grow(...U(x * guide.step, y * guide.step));
  }
  if (x0 > x1) {

    roomDoors.forEach((d) => { const [ux, uy] = U(d.x, d.y); grow(ux - 260, uy - 200); grow(ux + 260, uy + 200); });
    if (x0 > x1) { x0 = -500; x1 = 500; y0 = -400; y1 = 400; }
  }
  const S = Math.min((c.width - 360) / (x1 - x0), (c.height - 90) / (y1 - y0));
  const ox = (c.width - (x1 - x0) * S) / 2 - x0 * S, oy = 45 - y0 * S;
  const T = (x, y) => { const [ux, uy] = U(x, y); return [ux * S + ox, uy * S + oy]; };
  if (exact && view === "blur") {

    const blobs = blobsOf(exact);
    const sheet = document.createElement("canvas");
    sheet.width = c.width; sheet.height = c.height;
    const sg = sheet.getContext("2d");
    sg.fillStyle = "#6E7AB4";
    blobs.at.forEach(([bx, by]) => { const [px, py] = T(bx, by); sg.beginPath(); sg.ellipse(px, py, blobs.size * S * 1.25, blobs.size * S * 0.95, 0, 0, 7); sg.fill(); });
    g.save(); g.globalAlpha = 0.4; g.filter = "blur(10px)"; g.drawImage(sheet, 0, 0); g.restore();
  }

  const floor = !exact ? guide : view === "exact" ? exact : view === "over" ? usual : null;
  if (floor && floor.heat) {

    const guide = floor;
    const size = guide.step * S * 1.45;
    for (let y = 0; y < guide.bh; y++) for (let x = 0; x < guide.bw; x++) {
      const n = guide.heat[y * guide.bw + x];
      if (!n) continue;
      const [px, py] = T((x + 0.5) * guide.step, (y + 0.5) * guide.step);
      g.fillStyle = exact && view === "exact" ? "rgba(120,132,190,0.62)" : "rgba(90,100,150," + (0.16 + 0.5 * n / guide.built).toFixed(2) + ")";
      g.fillRect(px - size / 2, py - size / 2, size, size);
    }
  }

  const doors = {};
  roomDoors.forEach((d) => { doors[d.n] = d; });
  const seen = new Set(run.visited.filter((i) => i !== room.node));
  const route = labRoute(nodes, room.node, seen, routeShrines(), run.tier, run.previous);

  const hiddenPick = state.roomGo && state.roomGo.seed === room.seed && state.roomGo.name === "Hidden door" ? allLinks(nd).find((l) => l.hidden) : null;
  const move = hiddenPick ? { from: room.node, to: hiddenPick.to, door: hiddenPick.door, hidden: true, forKey: false } : route.moves.length ? route.moves[0] : null;
  const next = move ? move.to : -1;
  if (!look && state.run) tellHeading(run.tier, room.node, next);
  const cameBy = run.previous >= 0 ? allLinks(nd).find((l) => l.to === run.previous) : null;
  const inn = cameBy ? cameBy.door : 1;
  const outn = move ? move.door : 0;

  const spotMap = {};
  if (guide && nd.s.includes("Hidden")) {
    guide.spots.filter((p) => p.name.toLowerCase().includes("hidden")).forEach((p) => { const k = p.x + "," + p.y; spotMap[k] = spotMap[k] || { x: p.x, y: p.y, times: 0 }; spotMap[k].times += p.times; });
  }
  const spots = Object.values(spotMap).sort((a, b) => b.times - a.times);

  const PLACE = { Argus: "minotaur", Puzzle: "puzzle", Payload: "payload", Trinket: "trinket", Gauntlet: "gauntlet" };
  const extraSpots = {};
  if (guide && !exact) {
    extraMarks(nd).forEach(({ kind: k }) => {
      const m = {};
      guide.spots.filter((p) => p.name.toLowerCase().includes(PLACE[k])).forEach((p) => { const key = p.x + "," + p.y; m[key] = m[key] || { x: p.x, y: p.y, times: 0 }; m[key].times += p.times; });
      const list = Object.values(m).sort((a, b) => b.times - a.times);
      if (list.length) extraSpots[k] = list;
    });
  }
  const total = spots.reduce((sum, p) => sum + p.times, 0) || 1;

  const shrineUsed = !look && state.shrinesUsed.has(room.seed);

  const skipped = (k) => !!(state.skipped[room.seed] && state.skipped[room.seed].has(k));
  const wantShrine = routeShrines() && nd.s.includes("Hidden") && !nd.end && !shrineUsed && !skipped("shrine");

  const start = doors[inn] ? [doors[inn].x, doors[inn].y] : null;
  const goal = doors[outn] && !nd.end ? doors[outn] : null;
  let keyFirst = null, extraFirst = null;

  const keySpot = !exact && goal && hasGoldDoor(nd) && nd.s.includes("GoldKey") && !skipped("key") ? goldKeySpot(nd.area) : null;
  if (exact && start && (goal || (wantShrine && spots.length))) {

    const here = typeof roomHere === "function" ? roomHere(room) : null;
    const pts = [here || start];
    if (wantShrine && spots.length) pts.push([spots[0].x, spots[0].y]);

    const keyPiece = goal ? (got.pieces || []).find((p) => landmark(p.name) === "Golden key") : null;
    if (keyPiece && !skipped("key") && !(typeof roomKeyDone === "function" && roomKeyDone(room, keyPiece, here))) { keyFirst = keyPiece; pts.push([keyPiece.x, keyPiece.y]); }

    state.roomPieces = { seed: room.seed, names: [...new Set((got.pieces || []).map((p) => landmark(p.name)).filter((x) => x && x !== "Golden door"))] };
    if (goal && !nd.end) {
      const picked = state.roomGo && state.roomGo.seed === room.seed ? state.roomGo.name : null;
      const names = picked === "Door" || picked === "Hidden door" ? [] : picked ? [picked] : wantedExtras(nd).map((x) => EXTRA_PIECE[x.kind]);
      extraFirst = (got.pieces || []).find((p) => names.includes(landmark(p.name))) || null;

      if (extraFirst && typeof roomKeyDone === "function" && roomKeyDone({ seed: room.seed + ":" + landmark(extraFirst.name) }, extraFirst, here)) extraFirst = null;
      if (skipped("extra") && !picked) extraFirst = null;
      if (extraFirst) pts.push([extraFirst.x, extraFirst.y]);
    }
    if (goal) pts.push([goal.x, goal.y]);
    let path = floorPath(exact.fl, pts);
    if (sketchy) {

      const legs = [[]];
      path.forEach((p) => { if (p) legs[legs.length - 1].push(p); else legs.push([]); });
      path = [];
      legs.forEach((l, i) => { if (i) path.push(null); fewBends(l, 90).forEach((p) => path.push(p)); });
    }
    let leg = 0;
    g.lineWidth = view === "exact" ? 5 : 6; g.lineCap = "round"; g.lineJoin = "round";

    {
      (got.pieces || []).forEach((p) => {
        const name = p.name.toLowerCase().includes("hidden") ? "" : landmark(p.name);
        if (!name) return;
        if (name === "Golden door") return;
        const [x, y] = T(p.x, p.y);
        const kind = Object.keys(EXTRA_PIECE).find((k) => EXTRA_PIECE[k] === name);
        const col = kind ? EXTRAS.find(([k]) => k === kind)[2] : /^Golden/.test(name) ? "#F2C14E" : "#AEB6C4";
        g.fillStyle = "#0F0F0F"; g.beginPath(); g.arc(x, y, 11, 0, 7); g.fill();
        g.fillStyle = col; g.beginPath(); g.arc(x, y, 10, 0, 7); g.fill();
        planDots.push({ x, y, colour: col, letter: kind ? EXTRAS.find(([k]) => k === kind)[1] : "" });

        const letter = kind ? EXTRAS.find(([k]) => k === kind)[1] : "";
        if (letter) { g.fillStyle = "#0E1116"; g.font = "700 12px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "center"; g.fillText(letter, x, y + 4); }
        label(g, word(name === "Trap gauntlet" ? "Trap" : name), x, y + 28, "#D5DAE3", "center", c.width);
        roomHits.push({ x, y, name });
      });
    }
    g.strokeStyle = wantShrine && spots.length ? "#E0342B" : "#FFEB5A";
    g.beginPath();
    let pen = false;
    path.forEach((p) => {
      if (!p) { g.stroke(); leg++; g.strokeStyle = "#FFEB5A"; g.beginPath(); pen = false; return; }
      const [x, y] = T(p[0], p[1]);
      if (pen) g.lineTo(x, y); else { g.moveTo(x, y); pen = true; }
    });
    g.stroke();
    planRoute = { pts: path.map((p) => (p ? T(p[0], p[1]) : null)), shrine: !!(wantShrine && spots.length) };
    state.pathNow = path.filter(Boolean); state.cameIn = start; state.pathShrine = !!(wantShrine && spots.length); state.pathKey = !!keyFirst;
    state.pathExtra = extraFirst ? landmark(extraFirst.name) : "";
    if (here) {
      const [hx, hy] = T(here[0], here[1]);
      g.fillStyle = "rgba(255,255,255,0.25)"; g.beginPath(); g.arc(hx, hy, 15, 0, 7); g.fill();
      g.fillStyle = "#FFFFFF"; g.strokeStyle = "#0A0C10"; g.lineWidth = 2.5; g.beginPath(); g.arc(hx, hy, 8, 0, 7); g.fill(); g.stroke();
    }
  } else if (start && goal) {
    const a = T(start[0], start[1]), b = T(goal.x, goal.y);
    g.lineWidth = 5; g.lineCap = "round"; g.setLineDash([14, 12]); g.strokeStyle = "#FFEB5A";
    g.beginPath(); g.moveTo(a[0], a[1]);
    if (keySpot) { const k = T(keySpot[0], keySpot[1]); g.lineTo(k[0], k[1]); }
    g.lineTo(b[0], b[1]); g.stroke();
    planRoute = { pts: [a].concat(keySpot ? [T(keySpot[0], keySpot[1])] : [], [b]), straight: true };
    g.setLineDash([]);
    if (keySpot) {
      const [kx, ky] = T(keySpot[0], keySpot[1]);
      g.fillStyle = "#0F0F0F"; g.beginPath(); g.arc(kx, ky, 11, 0, 7); g.fill();
      g.fillStyle = "#F2C14E"; g.beginPath(); g.arc(kx, ky, 10, 0, 7); g.fill();
      planDots.push({ x: kx, y: ky, colour: "#F2C14E", letter: "K" });
      g.fillStyle = "#0E1116"; g.font = "700 12px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "center"; g.fillText("K", kx, ky + 4);
      label(g, word("Golden key"), kx, ky + 28, "#F2C14E", "center", c.width);
    }
  }

  const far = (q) => (start ? Math.hypot(q.x - start[0], q.y - start[1]) : 0);
  const close = start && spots.length > 1 ? spots.slice(1).find((q) => q.times / total >= 0.08 && far(q) < 0.4 * far(spots[0])) : null;
  g.fillStyle = "#7D8592"; g.font = "500 15px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "left";
  g.fillText(exact && view === "blur" ? ""
    : exact && view === "over" ? ""
    : exact && view === "rough" ? ""
    : exact && view === "sketch" ? ""
    : exact ? ""
    : state.exactRooms && !look && state.exactThere ? (got ? t("room.caption.noExact") : t("room.caption.exactLoading"))
    : t("room.caption.usual"), 16, c.height - 16);

  if ($("key-shrine")) $("key-shrine").textContent = !shrineUsed && spots.length > 1 ? t("room.key.shrineSpots", { n: spots.length }) : t("room.key.shrine");
  spots.forEach((p) => {
    const [x, y] = T(p.x, p.y);
    planDots.push({ x, y, colour: "#E0342B", letter: "", shrine: true, used: shrineUsed });
    g.save(); g.translate(x, y); g.rotate(Math.PI / 4);
    g.globalAlpha = shrineUsed ? 0.35 : 1;
    g.strokeStyle = "#E0342B"; g.lineWidth = 3; g.strokeRect(-10, -10, 20, 20);
    g.fillStyle = "rgba(179,38,30," + (0.25 + 0.6 * p.times / total).toFixed(2) + ")"; g.fillRect(-10, -10, 20, 20);
    g.restore();
    label(g, shrineUsed ? t("room.label.shrineUsed") : spots.length === 1 ? t("room.label.shrine") : t("room.label.shrineMaybe"), x, y + 32, "#FF8A80", "center", c.width, true);
  });

  const taken = {};
  spots.forEach((q) => { taken[q.x + "," + q.y] = 1; });
  Object.entries(extraSpots).forEach(([k, list]) => {
    const [, letter, colour] = EXTRAS.find(([o]) => o === k);
    const name = word(EXTRA_PIECE[k] === "Trap gauntlet" ? "Trap" : EXTRA_PIECE[k]);
    list.forEach((p) => {
      let [x, y] = T(p.x, p.y);
      const at = p.x + "," + p.y;
      x += 26 * (taken[at] || 0);
      taken[at] = (taken[at] || 0) + 1;
      g.fillStyle = "#0F0F0F"; g.beginPath(); g.arc(x, y, 11, 0, 7); g.fill();
      g.fillStyle = colour; g.beginPath(); g.arc(x, y, 10, 0, 7); g.fill();
      planDots.push({ x, y, colour, letter });
      g.fillStyle = "#0E1116"; g.font = "700 12px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "center"; g.fillText(letter, x, y + 4);
      label(g, list.length === 1 ? name : t("room.label.maybe", { what: name }), x, y + 28, "#D5DAE3", "center", c.width);
    });
  });
  const cx = (x0 + x1) / 2 * S + ox, cy = (y0 + y1) / 2 * S + oy;

  const bearing = (x, y, o) => (((Math.atan2(-(y - (o || [cx, cy])[1]), x - (o || [cx, cy])[0]) * 180 / Math.PI) + 360) % 360);
  const compass = (deg) => COMPASS[Math.floor((deg + 22.5) / 45) % 8];
  const fromDoor = start ? T(start[0], start[1]) : [cx, cy];

  const steps = [];
  if (wantShrine) {

    const other = has.filter((x) => x !== "dark shrine" && x !== "hidden door")[0];
    if (!spots.length) steps.push({ text: t("room.step.shrineHere"), nowhere: true, say: "dark shrine in this room", sk: "shrine" });
    else if (spots.length === 1) {
      const [x, y] = T(spots[0].x, spots[0].y);
      steps.push({ text: t("room.step.shrine"), deg: bearing(x, y, fromDoor), shrine: true, sk: "shrine" });
    } else {
      const dir = (q) => { const [x, y] = T(q.x, q.y); return compass(bearing(x, y, fromDoor)); };
      const tail = "";
      if (close) {
        const rest = spots.filter((q) => q !== close);
        const or = t("common.orJoin");
        steps.push({ text: t("room.step.shrineCloseFirst", { first: compText(dir(close)), rest: rest.map(dir).map(compText).join(or) }) + tail, nowhere: true, shrine: true, sk: "shrine",
          short: t("room.step.shrineCloseFirstShort", { first: compText(dir(close)), rest: rest.map(dir).map(compText).join(or) }),
          say: "dark shrine, check " + SPOKEN[dir(close)] + " first, then " + rest.map((q) => SPOKEN[dir(q)]).join(" or ") });
      } else {
        steps.push({ text: t("room.step.shrineWays", { ways: spots.map(dir).map(compText).join(t("common.orJoin")) }) + tail, nowhere: true, shrine: true, sk: "shrine",
          short: t("room.step.shrineWays", { ways: spots.map(dir).map(compText).join(t("common.orJoin")) }),
          say: "dark shrine, " + spots.map((q) => SPOKEN[dir(q)]).join(" or ") });
      }
    }
  }
  if (extraFirst) {
    const [x, y] = T(extraFirst.x, extraFirst.y);
    steps.push({ text: t("room.step.first", { what: word(landmark(extraFirst.name)) }), deg: bearing(x, y, fromDoor), thing: true, say: landmark(extraFirst.name).toLowerCase(),
      sk: /golden key/i.test(landmark(extraFirst.name)) ? "key" : undefined });
  } else if (wantedExtras(nd).length && !nd.end && !exact && !skipped("extra")) {
    const dir = (q) => { const [x, y] = T(q.x, q.y); return compass(bearing(x, y, fromDoor)); };
    wantedExtras(nd).forEach((w) => {
      const what = EXTRA_PIECE[w.kind], list = extraSpots[w.kind] || [];
      if (list.length === 1) { const [x, y] = T(list[0].x, list[0].y); steps.push({ text: word(what), deg: bearing(x, y, fromDoor), thing: true, say: what.toLowerCase() }); }
      else if (list.length > 1) {
        const ways = [...new Set(list.map(dir))];
        const wayText = t("room.step.thingWays", { what: word(what), ways: ways.map(compText).join(t("common.orJoin")) });
        steps.push({ text: wayText, short: wayText, nowhere: true, thing: true, say: what.toLowerCase() + " in this room" });
      } else steps.push({ text: t("room.step.thingHere", { what: word(what) }), short: t("room.step.thingHereShort", { what: word(what) }), nowhere: true, thing: true, say: what.toLowerCase() + " in this room" });
    });
  }
  if (keyFirst) {
    const [x, y] = T(keyFirst.x, keyFirst.y);
    steps.push({ text: t("room.step.keyFirst"), deg: bearing(x, y, fromDoor), thing: true, say: "golden key", sk: "key" });
  } else if (nd.s.includes("GoldKey") && !nd.end && !exact && !skipped("key")) {

    if (keySpot) { const [x, y] = T(keySpot[0], keySpot[1]); steps.push({ text: t("room.step.key"), deg: bearing(x, y, fromDoor), thing: true, gold: true, say: "golden key", sk: "key" }); }
    else if (hasGoldDoor(nd)) steps.push({ text: t("room.step.key"), deg: 225, thing: true, gold: true, say: "golden key", sk: "key" });
    else steps.push({ text: t("room.step.keyHere"), short: t("room.step.keyHere"), nowhere: true, thing: true, gold: true, say: "golden key in this room", sk: "key" });
  }
  if (doors[outn]) {
    const [x, y] = T(doors[outn].x, doors[outn].y);
    const target = nodes[next];
    const where = target.name && !target.end ? target.name : t("room.step.nextRoom");
    steps.push({ text: t(move.forKey ? "room.step.destForKey" : "room.step.dest", { to: target.end === 3 ? t("room.step.lastIzaro") : target.end ? t("common.izaro") : where }),
      deg: bearing(x, y), door: true, hidden: move.hidden, forKey: move.forKey, izaro: target.end === 3 ? "the last Izaro fight" : target.end ? "Izaro" : "" });
  }

  state.exactPending = !!(state.exactRooms && !look && state.exactThere && view !== "guide" && !state.exact[room.seed]);
  state.extraNow = extraFirst ? landmark(extraFirst.name) : null;
  steps.forEach((x) => { x.skip = x.door ? null : x.sk || (/^dark shrine/i.test(x.text) ? "shrine" : /golden key/i.test(x.text) ? "key" : x.thing ? "extra" : null); });
  showSteps(nd.end ? [] : steps, nd, room);

  const marks = [];
  const pass = nd.s.filter((s) => s === "SecretPassage").length;
  roomDoors.slice().sort((a, b) => a.n - b.n).forEach((d) => {
    const [x, y] = T(d.x, d.y);
    const k = d.n - 1;
    const to = k < nd.links.length ? nd.links[k] : null;
    const hidden = pass > 0 && k >= nd.links.length - pass;
    const comp = compass(bearing(x, y));
    const dest = to === null ? "?" : to === -1 ? (nd.i === 0 ? t("room.door.plaza") : t("room.door.wayOut")) : (nodes[to].end ? t("common.izaro") : nodes[to].name ? nodes[to].name : t("room.door.room", { n: nodes[to].num }));
    const came = run.previous >= 0 && to === run.previous;
    const fill = came ? "#46D26E" : d.n === outn && !nd.end ? "#FFEB5A" : hidden ? "#C9D1DC" : "#FF9628";
    g.fillStyle = fill; g.strokeStyle = "#fff"; g.lineWidth = 2;
    g.beginPath(); g.arc(x, y, 19, 0, 7); g.fill(); g.stroke();
    g.fillStyle = "#000"; g.font = "700 15px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "center"; g.fillText(compText(comp), x, y + 5);
    label(g, came ? t(hidden ? "room.door.inFromHidden" : "room.door.inFrom", { dest }) : hidden ? t("room.door.hidden", { dest }) : dest, x + 27, y + 6, "#F2F4F7", "left", c.width);
    if (!came) roomHits.push({ x, y, name: hidden ? "Hidden door" : d.n === outn ? "Door" : "" });
    marks.push({ x, y, text: compText(comp), fill });
  });
  if (look) return;
  state.marks = marks;
  state.planDots = planDots; state.planRoute = planRoute;
  state.labels = labelsDrawn.slice();
  state.steps = nd.end ? [] : steps;
  state.notes = has.length ? t(nd.end ? "room.holds.izaro" : "room.holds.in", { list: has.map(word).join(t("common.listJoin")) }) : "";
  sendOverlay();
}

const SPOKEN = { N: "north", NE: "north-east", E: "east", SE: "south-east", S: "south", SW: "south-west", W: "west", NW: "north-west" };
let spokenFor = "";
function showSteps(steps, nd, room) {
  const card = $("step-card");
  card.textContent = "";
  const off = room && !nd.end && state.skipped[room.seed] ? [...state.skipped[room.seed]] : [];
  card.classList.toggle("hidden", steps.length === 0 && off.length === 0);
  const toggleSkip = (k) => {
    const set = state.skipped[room.seed] || (state.skipped[room.seed] = new Set());
    if (set.has(k)) set.delete(k); else set.add(k);
    if (k === "extra" && set.has(k) && state.roomGo && state.roomGo.seed === room.seed) state.roomGo = null;
    drawMap(); drawRoom(); if (typeof sendOverlay === "function") sendOverlay();
  };
  const skippable = (el, s) => {
    if (!s.skip || !room) return el;
    el.classList.add("can-skip"); el.title = t("room.step.skipTitle");
    el.append(h("span", "step-x", "×"));
    el.addEventListener("click", () => toggleSkip(s.skip));
    return el;
  };

  const pieces = state.roomPieces && room && state.roomPieces.seed === room.seed ? state.roomPieces.names : [];
  const hasHidden = !nd.end && allLinks(nd).some((l) => l.hidden);
  if (false && (pieces.length || hasHidden) && !nd.end) {
    const first = steps.find((x) => x.thing);
    const now = state.roomGo && state.roomGo.seed === room.seed ? state.roomGo.name
      : first ? (pieces.find((p) => first.text.startsWith(p)) || "Door") : "Door";
    const row = h("div", "go-row");
    row.append(h("span", "go-label", "Go to"));
    ["Door", ...pieces, ...(hasHidden ? ["Hidden door"] : [])].forEach((name) => {
      const chip = h("button", "go-chip" + (name === now ? " on" : ""), name === "Door" ? "Next door" : name === "Trap gauntlet" ? "Trap" : name);
      chip.type = "button";
      chip.addEventListener("click", () => { state.roomGo = { seed: room.seed, name }; drawRoom(); if (typeof sendOverlay === "function") sendOverlay(); });
      row.append(chip);
    });
    card.append(row);
    card.classList.remove("hidden");
  }
  const words = [];

  steps.forEach((s, i) => {
    if (s.nowhere) {
      const info = h("div", "step first");
      info.append(h("span", "step-n", String(i + 1)), h("span", "step-text", s.text));
      if (i === 0) card.append(skippable(info, s));
      words.push(s.say || s.text.toLowerCase());
      return;
    }
    const comp = COMPASS[Math.floor((s.deg + 22.5) / 45) % 8];
    const row = h("div", "step" + (i === 0 ? " first" : ""));
    const arrow = h("span", "step-arrow", "\u2192");
    if (s.shrine) arrow.style.color = "#E0342B";
    arrow.style.transform = "rotate(" + (-s.deg) + "deg)";
    row.append(h("span", "step-n", String(i + 1)), arrow, h("span", "step-dir", compText(comp)), h("span", "step-text", s.shrine || s.thing ? s.text : t(s.hidden ? "room.step.hiddenDoorTo" : "room.step.doorTo", { to: s.text })));
    if (i === 0) card.append(skippable(row, s));
    words.push(s.shrine ? "dark shrine " + SPOKEN[comp] : s.thing ? s.say + " " + SPOKEN[comp] : SPOKEN[comp] + (s.hidden ? " hidden door" : " door") + (s.forKey ? " for the golden key" : "") + (s.izaro ? " to " + s.izaro : ""));
  });

  const firstText = steps.length ? steps[0].text : "";
  const roomThings = room && !nd.end && state.roomPieces && state.roomPieces.seed === room.seed ? state.roomPieces.names : [];

  if (false) roomThings.filter((n) => Object.values(EXTRA_PIECE).includes(n) && !firstText.startsWith(n)).forEach((n) => {
    const on = state.extraNow === n;
    const kind = Object.keys(EXTRA_PIECE).find((k) => EXTRA_PIECE[k] === n);
    const chip = h("button", "step thing-chip" + (on ? " on" : ""));
    chip.type = "button"; chip.title = on ? "On the route. Click to skip it" : "Click to go there";
    const dot = h("span", "thing-dot"); dot.style.background = kind ? EXTRAS.find(([k]) => k === kind)[2] : "#AEB6C4";
    chip.append(dot, h("span", "step-text", n === "Trap gauntlet" ? "Trap" : n));
    chip.addEventListener("click", () => {
      const set = state.skipped[room.seed] || (state.skipped[room.seed] = new Set());
      if (on) { set.add("extra"); state.roomGo = null; } else { set.delete("extra"); state.roomGo = { seed: room.seed, name: n }; }
      drawMap(); drawRoom(); if (typeof sendOverlay === "function") sendOverlay();
    });
    card.append(chip);
  });

  const SKIP_NAME = { shrine: "room.skip.shrine", key: "room.skip.key", extra: "room.skip.extra" };
  off.forEach((k) => {
    const chip = h("button", "step skipped", t(SKIP_NAME[k]));
    chip.type = "button"; chip.title = t("room.skip.title");
    chip.addEventListener("click", () => toggleSkip(k));
    card.append(chip);
  });
  if (state.look || !room) return;
  if (state.exactPending) return;

  const id = room.seed + "|" + routeShrines() + "|" + state.hiddenDoors + "|" + off.join(",");
  if (state.voice && words.length && id !== spokenFor && nd && !nd.end && !(state.run && state.run.quiet)) post({ type: "say", text: words.join(", then ") });
  spokenFor = id;
}

function sendOverlay() {
  const live = state.room && state.run && state.day && state.overlay;
  if (!live) { post({ type: "overlay", png: null }); return; }
  const steps = state.steps || [];
  const src = $("room-plan");

  const size = state.sideScale || 1;
  const t = size >= 1 ? Math.min(1.1, Math.pow(size, 0.12)) : Math.max(0.75, size);
  const w = Math.round(470 * size), pad = Math.round(14 * t);
  const lines = steps.length + (state.notes ? 1 : 0);
  const clock = runClockText();
  if (!lines && !state.overlayGuide && !clock) { post({ type: "overlay", png: null }); return; }
  const rowH = 40 * t, noteH = 26 * t, clockH = clock ? 22 * t : 0;
  const bar = lines || clock ? Math.round((lines ? 16 * t : 8 * t) + steps.length * rowH + (state.notes ? noteH : 0) + clockH) : 0;
  const crop = 40;
  const guideH = state.overlayGuide ? Math.round(w * (src.height - crop) / src.width) : 0;
  const c = document.createElement("canvas");
  c.width = w; c.height = bar + (guideH ? guideH + 8 : 0);
  const g = c.getContext("2d");
  const cardW = Math.min(w, Math.round(470 * Math.max(1, t) * 1.05));
  const cardX = state.overlayLeft ? 0 : w - cardW;
  if (bar) {
    g.fillStyle = "rgba(10,12,16,0.82)";
    g.beginPath(); g.roundRect(cardX, 0, cardW, bar, 12 * t); g.fill();
    let y = 8 * t;
    steps.forEach((s) => {
      let x = cardX + pad;
      if (s.nowhere) {
        g.fillStyle = s.gold ? "#FFD666" : "#FF8A80"; g.font = "600 " + 16 * t + "px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "left";
        const full = s.short || s.text;
        let text = full;
        while (g.measureText(text).width > cardW - 2 * pad && text.length > 8) text = text.slice(0, -2);
        g.fillText(text === full ? text : text + "\u2026", x, y + 26 * t);
      } else {
        const comp = COMPASS[Math.floor((s.deg + 22.5) / 45) % 8];
        g.save(); g.translate(x + 14 * t, y + 20 * t); g.rotate(-s.deg * Math.PI / 180); g.scale(t, t);
        g.strokeStyle = s.shrine ? "#E0342B" : "#FFEB5A"; g.lineWidth = 4; g.lineCap = "round"; g.lineJoin = "round";
        g.beginPath(); g.moveTo(-12, 0); g.lineTo(12, 0); g.moveTo(4, -8); g.lineTo(12, 0); g.lineTo(4, 8); g.stroke();
        g.restore();
        x += 38 * t;
        g.fillStyle = "#FFFFFF"; g.font = "700 " + 26 * t + "px 'Inter Tight', 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "left";
        g.fillText(compText(comp), x, y + 29 * t); x += g.measureText(compText(comp)).width + 10 * t;
        g.fillStyle = "#D5DAE1"; g.font = "500 " + 16 * t + "px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif";
        g.fillText(s.shrine || s.thing ? s.text : window.t(s.hidden ? "room.step.hiddenDoorTo" : "room.step.doorTo", { to: s.text }), x, y + 27 * t);
      }
      y += rowH;
    });
    if (state.notes) {
      g.fillStyle = "#F2C662"; g.font = "500 " + 14 * t + "px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "left";
      let text = state.notes;
      while (g.measureText(text).width > cardW - 2 * pad && text.length > 8) text = text.slice(0, -2);
      g.fillText(text === state.notes ? text : text + "\u2026", cardX + pad, y + 16 * t);
      y += noteH;
    }
    if (clock) {
      g.fillStyle = "#9AA3AE"; g.font = "600 " + 14 * t + "px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "right";
      g.fillText(clock, cardX + cardW - pad, y + 15 * t);
      g.textAlign = "left";
    }
  }
  if (guideH) {
    const top = bar ? bar + 8 : 0;
    g.drawImage(src, 0, 0, src.width, src.height - crop, 0, top, w, guideH);

    const k = w / src.width;
    (state.labels || []).forEach((l) => g.clearRect(l.left * k - 3, top + (l.y - 17) * k - 2, (l.w + 8) * k + 6, 23 * k + 4));
    (state.marks || []).forEach((m) => { g.save(); g.beginPath(); g.arc(m.x * k, top + m.y * k, 21 * k + 2, 0, 7); g.clip(); g.clearRect(0, top, w, guideH); g.restore(); });
    const img = g.getImageData(0, top, w, guideH), d = img.data;
    for (let i = 0; i < d.length; i += 4) {
      const r = d[i], gg = d[i + 1], b = d[i + 2];
      if (r < 24 && gg < 26 && b < 34) d[i + 3] = 0;
      else if (b > r + 14 && b > gg && b < 175 && r < 115) d[i + 3] = 120;
    }
    g.putImageData(img, 0, top);
    (state.marks || []).forEach((m) => {
      g.fillStyle = m.fill; g.strokeStyle = "#fff"; g.lineWidth = 1.5;
      g.beginPath(); g.arc(m.x * k, top + m.y * k, 12 * t, 0, 7); g.fill(); g.stroke();
      g.fillStyle = "#000"; g.font = "700 " + 11 * t + "px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "center"; g.fillText(m.text, m.x * k, top + m.y * k + 4 * t);
    });
    g.font = "600 " + 12 * t + "px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif"; g.textAlign = "left";
    (state.labels || []).forEach((l) => {
      const tw = g.measureText(l.text).width;
      let x = l.mid || l.text.startsWith("Dark shrine") || l.text === "Looked here" ? (l.left + l.w / 2) * k - tw / 2 : l.left * k + 6 * t, y = top + l.y * k + 2;
      x = Math.max(2, Math.min(w - tw - 6, x));
      if (y > top + guideH - 4) return;
      g.fillStyle = "rgba(10,12,16,0.78)"; g.fillRect(x - 3, y - 12 * t, tw + 6, 16 * t);
      g.fillStyle = l.colour; g.fillText(l.text, x, y);
    });
  }
  post({ type: "overlay", png: c.toDataURL("image/png"), scale: size });
}

const labelsDrawn = [];

function label(g, text, x, y, colour, align, width, mid) {
  g.font = "500 17px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif";
  const w = g.measureText(text).width;
  let left = align === "center" ? x - w / 2 : x;
  if (align === "left" && left + w > width - 8) left = x - 54 - w;
  labelsDrawn.push({ text, left, y, w, colour, mid: !!mid });
  g.fillStyle = "rgba(10,12,16,0.82)";
  g.fillRect(left - 4, y - 17, w + 8, 23);
  g.fillStyle = colour;
  g.textAlign = "left";
  g.fillText(text, left, y);
}

function clockText(seconds) {
  const s = Math.max(0, Math.floor(seconds));
  const two = (n) => String(n).padStart(2, "0");
  return s >= 3600 ? Math.floor(s / 3600) + ":" + two(Math.floor(s / 60) % 60) + ":" + two(s % 60) : Math.floor(s / 60) + ":" + two(s % 60);
}
function runClockText() {
  const c = state.runClock || {};
  if (!state.labTimer || !c.start) return "";
  return clockText(((c.end || Date.now()) - c.start) / 1000);
}
function drawLastRun() {
  const box = $("last-run");
  if (!box) return;
  const last = state.runClock && state.runClock.last;
  box.textContent = state.labTimer && last ? t("lab.lastRun", { time: clockText(last) }) : "";
  box.classList.toggle("hidden", !(state.labTimer && last));
}

function resetClock() {
  const now = new Date();
  const next = Date.UTC(now.getUTCFullYear(), now.getUTCMonth(), now.getUTCDate() + 1);
  const left = Math.max(0, Math.floor((next - now.getTime()) / 1000));
  const two = (n) => String(n).padStart(2, "0");
  $("reset-in").textContent = two(Math.floor(left / 3600)) + ":" + two(Math.floor(left / 60) % 60) + ":" + two(left % 60);
  if ($("top-reset-in")) $("top-reset-in").textContent = $("reset-in").textContent;
  $("reset-at").textContent = t("lab.resetAt", { time: new Date(next).toLocaleTimeString([], { hour: "numeric", minute: "2-digit" }) });
}

function onMessage(m) {
  if (m.type === "fbsent" && window.feedbackMessage) { window.feedbackMessage(m); return; }
  if (m.type === "askrun" && window.askRun) { window.askRun(); return; }
  if (/^help(status|answer|mic|heard)$/.test(m.type) && window.helpMessage) { window.helpMessage(m); return; }
  if (m.type === "updatelater") { updateLater(m); return; }
  if ((m.type === "requests" || m.type === "requestfixed" || m.type === "casemessagefailed")) { if (window.requestsMessage) window.requestsMessage(m); else (window.requestsHeld = window.requestsHeld || []).push(m); return; }
  if (m.type === "fateruns" && window.fateRunsMessage) { window.fateRunsMessage(m); return; }
  if (m.type === "state") {
    inState = true; languageState(m); inState = false; lastState = m;
    if (window.lootState) window.lootState(m);
    window.appVersion = m.version;
    if (typeof m.mapBeta === "boolean") state.mapBeta = m.mapBeta;
    $("app-version").textContent = t("about.versionBeta", { v: m.version });
    $("about-version").textContent = m.version;
    $("about-folder").textContent = m.files.settings.replace(/[\\/][^\\/]*$/, "");
    const chip = (id, on) => { $(id).classList.toggle("on", on); $(id).querySelector(".dot").classList.toggle("on", on); };
    chip("chip-game", m.game);
    chip("chip-log", m.log);
    chip("chip-live", m.online);
    $("chip-live").title = m.feed;
    $("about-feed").textContent = m.feed;
    $("about-update").textContent = m.waiting ? t("about.update.ready", { v: m.waiting }) : t("about.update.newest");
    updateBanner(m.waiting);
    state.shrines = m.shrineRoute;
    state.labTimer = !!m.labTimer; state.fontSkip = !!m.fontSkip; state.runClock = m.runClock || {};
    if ($("set-lab-timer")) $("set-lab-timer").checked = state.labTimer;
    if ($("set-font-skip")) $("set-font-skip").checked = state.fontSkip;
    drawLastRun();
    drawTakeRow();
    document.querySelectorAll(".route-fast").forEach((b) => b.classList.toggle("on", !m.shrineRoute));
    document.querySelectorAll(".route-shrine").forEach((b) => b.classList.toggle("on", !!m.shrineRoute));
    state.numbers = m.roomNumbers;
    state.hiddenDoors = m.hiddenDoors;
    state.extras = !!m.labExtras; state.extrasOff = new Set(m.labExtrasOff || []);
    drawTakeRow();
    state.exactRooms = !!m.exactRooms && !!m.exactThere; state.exactThere = !!m.exactThere;
    $("row-exact-rooms").classList.add("hidden");
    $("view-switch").classList.toggle("hidden", !m.exactThere || $("room-plan").classList.contains("hidden"));
    if (!m.exactThere) view = "guide";
    else if ((view !== "guide") !== !!m.exactRooms) post({ type: "setting", name: "exactRooms", value: view !== "guide" });
    showView();
    state.planner = m.planner;
    state.overlay = m.overlay; state.overlayGuide = m.overlayGuide; state.voice = m.voice;
    $("set-overlay").checked = m.overlay;
    $("set-overlay-guide").checked = m.overlayGuide;
    $("set-voice").checked = m.voice;
    $("set-start-windows").checked = !!m.startWithWindows;
    $("row-start-windows").classList.toggle("hidden", !m.tray);
    if (fatePanel) fatePanel.show(m);
    if (voicePanel && !voicePanel.pick.options.length) post({ type: "voiceask" });
    voicePackNote(m.voiceNote || (m.voice && !m.voiceReady ? t("voice.downloadsOnce") : ""), m.voiceReady);
    state.overlayLeft = !!m.overlayLeft;
    document.querySelectorAll(".side-left").forEach((b) => b.classList.toggle("on", !!m.overlayLeft));
    document.querySelectorAll(".side-right").forEach((b) => b.classList.toggle("on", !m.overlayLeft));
    $("set-hidden-doors").checked = m.hiddenDoors;
    if ($("set-room-numbers")) $("set-room-numbers").checked = m.roomNumbers;
    $("rec-hide").classList.toggle("on", !!m.hideFromRecordings); $("rec-show").classList.toggle("on", !m.hideFromRecordings);
    if ($("set-planner")) $("set-planner").checked = m.planner;
    $("set-game-state").textContent = m.gameFound ? t("settings.game.found") : t("settings.game.notFound");
    $("set-game-folder").textContent = m.gameFound ? m.gameFolder || "" : t("settings.game.choose");
    $("set-game-folder").classList.toggle("mono", !!m.gameFound);
    $("set-choose-folder").classList.remove("hidden");

    $("set-game-state").closest(".row").classList.remove("hidden");

    const top = m.notice || m.setupNotice || "";
    $("notice").textContent = top;
    $("notice").classList.toggle("hidden", !top);
    drawChecks($("check-list"), m.checks || []);
    drawChecks($("welcome-checks"), (m.checks || []).filter((c) => c.state !== "ok" || ["game", "log", "lab", "window"].includes(c.id)));
    $("welcome").classList.toggle("hidden", !!m.welcomed);
    $("ask-discord").classList.add("hidden");
    $("help-ask").classList.toggle("hidden", !m.askHelp || !!m.whatsNew);
    if (m.whatsNew) showWhatsNew(m.version, m.seenWhatsNew);
    else if (m.firstMateCard) showFirstMate(m.firstMateCard);
    state.fmBanner = m.firstMateBanner === true;
    firstMateBanner(state.fmBanner);

    $("fate-teach").classList.toggle("hidden", !m.fateTeach || !!m.whatsNew || !m.welcomed);
    $("alt-note").textContent = t(m.altHighlight ? "settings.altNote.highlight" : "settings.altNote");

    state.idle = m.idle;
    $("map-lead").textContent = t("map.lead" + (m.labDate ? ".day" : "") + (m.confirmed ? ".confirmed" : ""), { date: m.labDate });
    drawMap(); drawRoom();
  } else if (m.type === "voicepack") {
    voicePackNote(m.text, m.ready);
  } else if (m.type === "voices" && voicePanel) {
    voicePanel.pick.textContent = "";
    (m.list || []).forEach((name) => {
      const o = document.createElement("option");
      o.value = name; o.textContent = voiceName(name);
      voicePanel.pick.append(o);
    });
    voicePanel.pick.value = m.pick;
    voicePanel.pick.classList.toggle("hidden", (m.list || []).length < 2);
    voicePanel.vol.value = String(m.volume);
    voicePanel.show();
  } else if (m.type === "fateworth") {
    drawFateWorth(m.list || []);
  } else if (m.type === "overlaysize") {
    if (m.side) state.sideScale = m.side;
    sendOverlay();
  } else if (m.type === "runclock") {
    state.runClock = m.clock || {};
    drawLastRun();
    if (state.labTimer) sendOverlay();
  } else if (m.type === "fontshrine") {
    state.fontDone = !!m.done;
    if (state.fontSkip) { drawMap(); drawRoom(); }
  } else if (m.type === "shrineused") {
    state.shrinesUsed.add(m.seed);
    drawRoom();
  } else if (m.type === "redraw") {
    drawRoom();
  } else if (m.type === "exact") {
    let d = null;
    try { d = m.json ? JSON.parse(m.json) : null; } catch (e) { d = null; }
    state.exact[m.seed] = d && d.ok && d.matched && d.floor ? d : { failed: true };
    drawRoom();
  } else if (m.type === "guide") {
    const map = {};
    m.data.nodes.forEach((n) => {
      const raw = atob(n.heat || "");
      const heat = new Uint8Array(raw.length);
      for (let i = 0; i < raw.length; i++) heat[i] = raw.charCodeAt(i);
      map[n.i] = { step: n.step, bw: n.bw, bh: n.bh, built: Math.max(1, n.built), heat: raw.length ? heat : null, spots: n.spots || [] };
    });
    state.guides[m.data.tier] = map;
    drawRoom();
  } else if (m.type === "doors") {
    const map = {};
    m.data.nodes.forEach((n) => { map[n.i] = {}; n.doors.forEach((d) => { map[n.i][d.n] = d; }); });
    state.doors[m.data.tier] = map;
    drawMap();
  } else if (m.type === "day") {
    if (!state.day || state.day.date !== m.data.date) { state.doors = {}; state.guides = {}; state.look = null; }
    state.day = m.data;
    buildTabs(); drawMap(); drawRoom();
  } else if (m.type === "noday") {
    state.day = null; state.doors = {}; state.guides = {}; state.look = null;
    buildTabs(); drawMap(); drawRoom();
  } else if (m.type === "inmap") {

    if (!$("page-zone") && currentPage !== "loot") showPage("loot", "Fate Cards", "Loot tracker");
  } else if (m.type === "plaza") {

    if (currentPage !== "map") showPage("map", "Lab", "Today's lab");
  } else if (m.type === "run") {
    state.run = m;
    firstMateBanner(state.fmBanner);
    state.viewTier = m.tier;
    buildTabs();

    if (!m.quiet && currentPage !== "map" && currentPage !== "zone") showPage("map", "Lab", "Today's lab");
  } else if (m.type === "saved") {
    $("map-saved").textContent = m.file ? t("map.saved", { file: m.file }) : t("map.saveFailed");
  } else if (m.type === "checked") {
    (answering.checked || []).forEach((f) => f()); answering.checked = [];
    const b = $("check-now");
    b.textContent = t("check.checked");
    setTimeout(() => { b.textContent = t("check.now"); b.disabled = false; }, 2500);
  } else if (m.type === "reported") {
    if ($("report-done")) $("report-done").textContent = m.ok ? t("about.report.copied") : t("about.report.failed");
  } else if (m.type === "room") {
    if (!state.room || state.room.seed !== m.data.seed) state.look = null;
    state.room = m.data;
    drawMap(); drawRoom();
  } else if (m.type === "idle") {
    state.run = null; state.room = null; state.idle = m.text; state.steps = []; state.inLab = m.inLab === true;
    firstMateBanner(state.fmBanner);
    state.shrinesUsed = new Set();
    sendOverlay();
    buildTabs(); drawMap(); drawRoom();
  }
}

function drawChecks(box, checks) {
  box.textContent = "";
  checks.forEach((c) => {
    const row = h("div", "check " + c.state);
    const text = h("span", "row-text");
    text.append(h("span", "row-label", c.pageName || c.name), h("span", "row-note", c.pageText || c.text));
    row.append(h("span", "check-mark", c.state === "ok" ? "\u2713" : c.state === "warn" ? "!" : "\u2715"), text);
    if (c.id === "game" && c.state === "fail") {
      const find = h("button", "btn small primary check-act", t("check.findGame"));
      find.addEventListener("click", () => post({ type: "choosefolder" }));
      row.append(find);
    }
    box.append(row);
  });
}

const VOICE_NAMES = {
  "en_US-hfc_male-medium": "voice.name.hfc",
  "Windows voice": "voice.name.windows",
};
const voiceName = (name) => (VOICE_NAMES[name] ? t(VOICE_NAMES[name]) : name);
const VOICE_NOTE = "voice.note";
let voicePanel = null;
(function addVoicePanel() {
  const page = $("page-settings");
  if (!page) return;

  const own = $("voice-panel");
  const panel = own || h("div", "panel");
  if (!own) panel.append(ht("div", "panel-title", "voice.title"));
  const pickRow = h("div", "row");
  const pickText = h("span", "row-text");
  const voiceNote = h("span", "row-note", t(VOICE_NOTE)); voiceNote.id = "voice-row-note";
  pickText.append(ht("span", "row-label", "voice.label"), voiceNote);
  const pick = document.createElement("select");
  pick.className = "voice-pick";
  const play = ht("button", "btn", "voice.play");
  play.type = "button";
  const side = h("span", "voice-side");
  side.append(pick, play);
  pickRow.append(pickText, side);
  const volRow = h("div", "row");
  const volText = h("span", "row-text");
  const volNote = h("span", "row-note", "");
  volText.append(ht("span", "row-label", "voice.volume"), volNote);
  const vol = document.createElement("input");
  vol.type = "range"; vol.min = "0"; vol.max = "100"; vol.step = "5"; vol.className = "voice-vol";
  volRow.append(volText, vol);
  panel.append(pickRow, volRow);
  if (!own) { const panels = page.querySelectorAll(".panel"); (panels[panels.length - 1] || page).after(panel); }
  const show = () => { volNote.textContent = vol.value === "0" ? t("voice.silent") : t("voice.volumeOf", { v: vol.value }); };
  pick.addEventListener("change", () => { post({ type: "voicepick", name: pick.value }); post({ type: "voicetest" }); });
  play.addEventListener("click", () => post({ type: "voicetest" }));
  vol.addEventListener("input", show);
  vol.addEventListener("change", () => { post({ type: "voicevol", v: parseInt(vol.value, 10) }); post({ type: "voicetest" }); });
  voicePanel = { pick, vol, show };
  post({ type: "voiceask" });
})();

function voicePackNote(text, ready) {
  const note = document.getElementById("voice-row-note");
  if (!note) return;
  note.textContent = !text || (ready && (text === t("app.voice.ready") || /is ready/i.test(text))) ? t(VOICE_NOTE) : text;
}

const FATE_KEYS = [["ControlKey", "fates.key.ctrl"], ["Oem3", "fates.key.tilde"], ["F2", "F2"], ["F3", "F3"], ["F4", "F4"], ["F6", "F6"], ["F7", "F7"], ["F8", "F8"], ["F9", "F9"], ["F10", "F10"], ["F11", "F11"], ["F12", "F12"],
  ["Insert", "fates.key.insert"], ["Home", "fates.key.home"], ["End", "fates.key.end"], ["PageUp", "fates.key.pageUp"], ["PageDown", "fates.key.pageDown"], ["Pause", "fates.key.pause"], ["Scroll", "fates.key.scroll"], ["OemBackslash", "fates.key.backslash"]];
const keyName = (n) => (n.startsWith("fates.key.") ? t(n) : n);
let fatePanel = null;
(function addFatePanel() {
  const page = $("page-fates");
  if (!page) return;
  const row = (label, note, control) => {
    const r = h(control.tagName === "INPUT" && control.type === "checkbox" ? "label" : "div", "row");
    const text = h("span", "row-text");
    const noteEl = note ? ht("span", "row-note", note) : h("span", "row-note", "");
    text.append(ht("span", "row-label", label), noteEl);
    r.append(text, control);
    return [r, noteEl];
  };
  const panel = h("div", "panel");
  panel.append(ht("div", "panel-title", "fates.panel.title"));
  const on = h("input", "toggle"); on.type = "checkbox";
  const [onRow] = row("fates.on.label", "fates.on.note", on);
  const key = document.createElement("select"); key.className = "fate-key";
  FATE_KEYS.forEach(([id, name]) => { const o = document.createElement("option"); o.value = id; o.textContent = keyName(name); key.append(o); });
  const [keyRow, keyNote] = row("fates.key.label", "", key);

  const trade = h("div", "mode-switch row-switch");
  trade.setAttribute("role", "group"); trade.setAttribute("aria-label", t("fates.trade.label")); trade.dataset.i18nAria = "fates.trade.label";
  const ssfBtn = ht("button", "mode", "fates.trade.ssf"), tradeBtn = ht("button", "mode", "fates.trade.trade");
  ssfBtn.type = tradeBtn.type = "button";
  trade.append(ssfBtn, tradeBtn);
  const setTrade = (on) => { ssfBtn.classList.toggle("on", !on); tradeBtn.classList.toggle("on", on); goalRow.classList.toggle("hidden", on); };
  ssfBtn.addEventListener("click", () => { setTrade(false); post({ type: "setting", name: "fateTrade", value: false }); });
  tradeBtn.addEventListener("click", () => { setTrade(true); post({ type: "setting", name: "fateTrade", value: true }); });
  const [tradeRow] = row("fates.trade.label", "fates.trade.note", trade);

  const goal = h("div", "mode-switch row-switch");
  goal.setAttribute("role", "group"); goal.setAttribute("aria-label", t("fates.goal.label")); goal.dataset.i18nAria = "fates.goal.label";
  const gearBtn = ht("button", "mode", "fates.goal.gear"), curBtn = ht("button", "mode", "fates.goal.currency");
  gearBtn.type = curBtn.type = "button";
  goal.append(gearBtn, curBtn);
  const setGoal = (cur) => { gearBtn.classList.toggle("on", !cur); curBtn.classList.toggle("on", cur); };
  gearBtn.addEventListener("click", () => { setGoal(false); post({ type: "setting", name: "fateSsfCurrency", value: false }); });
  curBtn.addEventListener("click", () => { setGoal(true); post({ type: "setting", name: "fateSsfCurrency", value: true }); });
  const [goalRow] = row("fates.goal.label", "fates.goal.note", goal);
  const gold = h("input", "toggle"); gold.type = "checkbox";
  gold.addEventListener("change", () => post({ type: "setting", name: "fateGold", value: gold.checked }));
  const [goldRow] = row("fates.gold.label", "fates.gold.note", gold);
  const flash = h("input", "toggle"); flash.type = "checkbox";
  flash.addEventListener("change", () => post({ type: "setting", name: "fateFlash", value: flash.checked }));
  const [flashRow] = row("fates.flash.label", "fates.flash.note", flash);
  const shutter = h("input", "toggle"); shutter.type = "checkbox";
  shutter.addEventListener("change", () => post({ type: "setting", name: "fateShutter", value: shutter.checked }));
  const [shutterRow] = row("fates.shutter.label", "fates.shutter.note", shutter);
  panel.append(onRow, keyRow, tradeRow, goalRow, goldRow, flashRow, shutterRow);
  const how = h("div", "panel");
  how.append(ht("div", "panel-title", "fates.how.title"));
  [["fates.how.1.title", "fates.how.1.note"], ["fates.how.2.title", "fates.how.2.note"], ["fates.how.3.title", "fates.how.3.note"], ["fates.how.4.title", "fates.how.4.note"]].forEach(([a, n], i) => {
    const p = h("div", "point");
    const text = h("span", "row-text");
    text.append(ht("span", "row-label", a), ht("span", "row-note", n));
    p.append(h("span", "point-mark", String(i + 1)), text);
    how.append(p);
  });
  const worth = h("div", "panel");
  worth.append(ht("div", "panel-title", "fates.worth.title"));
  const note = ht("div", "row-note fate-note", "fates.worth.note");
  const list = h("div", "fate-list");
  worth.append(note, list);

  const STEPS = [
    { id: "weapons", q: "fates.tune.weapons.q", note: "fates.tune.weapons.note", multi: true,
      opts: [["Wand", "fates.tune.weapons.wand"], ["Staff", "fates.tune.weapons.staff"], ["Bow", "fates.tune.weapons.bow"], ["Sword", "fates.tune.weapons.sword"], ["Axe", "fates.tune.weapons.axe"], ["Mace", "fates.tune.weapons.mace"], ["Sceptre", "fates.tune.weapons.sceptre"], ["Dagger", "fates.tune.weapons.dagger"], ["Claw", "fates.tune.weapons.claw"]] },
    { id: "offhand", q: "fates.tune.offhand.q", note: "", multi: false,
      opts: [["Shield", "fates.tune.offhand.shield"], ["Quiver", "fates.tune.offhand.quiver"], ["none", "fates.tune.offhand.none"], ["any", "fates.tune.offhand.any"]] },
    { id: "slots", q: "fates.tune.slots.q", note: "fates.tune.slots.note", multi: true,
      opts: [["Helmet", "fates.tune.slots.helmet"], ["BodyArmour", "fates.tune.slots.bodyArmour"], ["Gloves", "fates.tune.slots.gloves"], ["Boots", "fates.tune.slots.boots"], ["Belt", "fates.tune.slots.belt"], ["Ring", "fates.tune.slots.ring"], ["Amulet", "fates.tune.slots.amulet"]] },
    { id: "damage", q: "fates.tune.damage.q", note: "fates.tune.damage.note", multi: true,
      opts: [["fire", "fates.tune.damage.fire", "FireGear"], ["cold", "fates.tune.damage.cold", "ColdGear"], ["lightning", "fates.tune.damage.lightning", "LightningGear"], ["chaos", "fates.tune.damage.chaos", "ChaosGear"], ["physical", "fates.tune.damage.physical", "ItemsPhysMod"], ["crit", "fates.tune.damage.crit", "CriticalGear"], ["speed", "fates.tune.damage.speed", "ItemsSpeedMod"]] },

    { id: "defence", q: "fates.tune.defence.q", note: "fates.tune.defence.note", multi: false,
      opts: [["life", "fates.tune.defence.life", "LifeGear"], ["es", "fates.tune.defence.es", "DefensiveGear"], ["both", "fates.tune.defence.both", "LifeGear"]] },
  ];
  const ICON = (id) => "fates/icons/" + id + ".png";
  const answers = { weapons: [], offhand: ["any"], slots: [], damage: [], defence: [] };
  const optOf = (id, v) => STEPS.find((st) => st.id === id).opts.find((o) => o[0] === v);
  const iconOf = (id, v) => { const o = optOf(id, v); return o ? (o[2] || (/^[A-Z]/.test(o[0]) ? o[0] : "")) : ""; };

  const tune = h("div", "panel tune-card");
  const tuneText = h("div", "tune-card-text");
  const tuneTitle = h("div", "tune-card-title", t("fates.tune.card.tuned"));
  const tuneSummary = h("div", "tune-card-summary");
  tuneText.append(tuneTitle, tuneSummary);
  const tuneOpen = h("button", "tune-open", t("fates.tune.card.open"));
  tuneOpen.type = "button";
  tune.append(tuneText, tuneOpen);

  const pop = h("div", "welcome hidden tune-pop");
  const box = h("div", "welcome-box tune-box");
  pop.append(box);
  document.body.append(pop);
  const icons = (list) => { const row = h("div", "tune-icons"); list.forEach((src) => { if (!src) return; const im = document.createElement("img"); im.src = ICON(src); im.alt = ""; row.append(im); }); return row; };

  const draw = () => {
    const keep = box.querySelector(".tune-scroll")?.scrollTop || 0;
    box.textContent = "";
    const close = h("button", "tune-x", "✕"); close.type = "button"; close.title = t("common.close");
    close.addEventListener("click", () => pop.classList.add("hidden"));
    const head = h("div", "tune-head");
    head.append(close, h("div", "welcome-sub", t("fates.tune.sub")), h("div", "welcome-title", t("fates.tune.title")),
      h("p", "welcome-lead", t("fates.tune.lead")));
    const scroll = h("div", "tune-scroll");
    STEPS.forEach((st) => {
      const sec = h("div", "tune-sec");
      const label = h("div", "tune-sec-head");
      label.append(h("span", "tune-sec-q", t(st.q)), h("span", "tune-sec-how", st.multi ? t("fates.tune.pickAny") : t("fates.tune.pickOne")));
      sec.append(label);
      if (st.note) sec.append(h("div", "tune-sec-note", t(st.note)));
      const grid = h("div", "tune-grid");
      st.opts.forEach((o) => {
        const tile = h("button", "tune-tile"); tile.type = "button";
        const src = o[2] || (/^[A-Z]/.test(o[0]) ? o[0] : "");
        if (src) { const im = document.createElement("img"); im.src = ICON(src); im.alt = ""; tile.append(im); }
        else tile.classList.add("text");
        tile.append(h("span", "", t(o[1])));
        tile.classList.toggle("on", answers[st.id].includes(o[0]));
        tile.addEventListener("click", () => {
          if (st.multi) answers[st.id] = answers[st.id].includes(o[0]) ? answers[st.id].filter((v) => v !== o[0]) : [...answers[st.id], o[0]];
          else answers[st.id] = [o[0]];
          draw();
        });
        grid.append(tile);
      });
      sec.append(grid);
      scroll.append(sec);
    });
    const want = [...answers.weapons, ...answers.offhand.filter((v) => v === "Shield" || v === "Quiver"), ...answers.slots];
    const lifts = [...answers.damage.map((v) => iconOf("damage", v)), ...answers.defence.map((v) => iconOf("defence", v))];
    const foot = h("div", "tune-foot");
    const preview = h("div", "tune-preview");
    preview.append(h("span", "tune-sum-label", t("fates.tune.lookFor")));
    if (want.length || lifts.length) preview.append(icons([...want, ...lifts]));
    else preview.append(h("span", "tune-preview-none", t("fates.tune.pickFew")));
    const save = h("button", "tune-open tune-save", t("fates.tune.save")); save.type = "button";
    save.addEventListener("click", () => {
      lastRaw = null;
      post({ type: "fateprofile", weapons: answers.weapons, offhand: answers.offhand[0] || "any", slots: answers.slots, damage: answers.damage, defence: answers.defence });
      pop.classList.add("hidden");
    });
    const later = h("button", "link-button", t("common.notNow")); later.type = "button";
    later.addEventListener("click", () => { pop.classList.add("hidden"); if (!lastRaw) post({ type: "fateprofile", skip: "yes" }); });
    const btns = h("div", "tune-btns");
    btns.append(later, save);
    foot.append(preview, btns);
    box.append(head, scroll, foot);
    scroll.scrollTop = keep;
  };
  const openTune = () => { draw(); pop.classList.remove("hidden"); };
  tuneOpen.addEventListener("click", openTune);
  window.openFateTune = openTune;

  let lastRaw = null;
  let offered = false;
  const showTune = (raw) => {
    window.fateTuneNeeded = !raw;
    if (raw === lastRaw) return;
    lastRaw = raw;
    let p = null;
    try { p = raw && raw !== "skip" ? JSON.parse(raw) : null; } catch { p = null; }
    if (p) {
      answers.weapons = p.weapons || (p.weapon && p.weapon !== "any" ? [p.weapon] : []);
      answers.offhand = [p.offhand || "any"]; answers.slots = p.slots || []; answers.damage = p.damage || []; answers.defence = p.defence || [];
    }
    tuneSummary.textContent = "";
    if (p) {
      tuneTitle.textContent = t("fates.tune.card.tuned");
      const list = [...answers.weapons, ...answers.offhand.filter((v) => v === "Shield" || v === "Quiver"), ...answers.slots, ...answers.damage.map((v) => iconOf("damage", v)), ...answers.defence.map((v) => iconOf("defence", v))];
      tuneSummary.append(list.length ? icons(list) : h("span", "", t("fates.tune.card.anyBuild")));
      tuneOpen.textContent = t("fates.tune.card.change");
    } else {
      tuneTitle.textContent = t("fates.tune.title");
      tuneSummary.append(h("span", "", raw === "skip" ? t("fates.tune.card.skipped") : t("fates.tune.card.offer")));
      tuneOpen.textContent = t("fates.tune.card.open");
    }
  };
  window.offerFateTune = () => { if (window.fateTuneNeeded && !offered) { offered = true; openTune(); } };
  page.append(tune, panel, how, worth);
  on.addEventListener("change", () => post({ type: "setting", name: "fates", value: on.checked }));

  const leadKey = () => {
    const ctrl = /^[LR]?ControlKey$/.test(key.value);
    const opt = key.options[key.selectedIndex];
    const name = (opt ? opt.textContent : key.value).replace(/[<>&"]/g, "");
    const swap = (s) => (ctrl ? s : s.replace(/\b(Ctrl|Strg)\b/g, () => name));
    window.fateKeyWord = swap;

    window.lmFateKey = ctrl ? "" : name.replace(/\s*\(.*\)\s*$/, "");
    const raw = (k) => (I18N.cur && I18N.cur[k]) || (I18N.en && I18N.en[k]) || "";
    document.querySelectorAll("[data-i18n],[data-i18n-html]").forEach((el) => {
      const k = el.dataset.i18nHtml || el.dataset.i18n;
      const keyLine = /^(page\.fates\.lead|page\.fate-teach\.|page\.check\.fate_cards\.note$)/.test(k);
      if (!keyLine && raw(k).indexOf("{k}") < 0) return;
      const s = keyLine ? swap(t(k)) : t(k);
      if (el.dataset.i18nHtml) el.innerHTML = s; else el.textContent = s;
    });
  };
  key.addEventListener("change", () => { post({ type: "fatekey", key: key.value }); leadKey(); });

  const relang = () => {
    [...key.options].forEach((o) => { const f = FATE_KEYS.find(([id]) => id === o.value); if (f) o.textContent = keyName(f[1]); });
    if (lastRaw !== null) { const raw = lastRaw; lastRaw = {}; showTune(raw); }
    if (!pop.classList.contains("hidden")) draw();
    leadKey();
  };
  fatePanel = { list, relang, show: (m) => {
    on.checked = !!m.fates;
    if (m.fateKey && ![...key.options].some((o) => o.value === m.fateKey)) { const o = document.createElement("option"); o.value = m.fateKey; o.textContent = m.fateKey; key.append(o); }
    key.value = m.fateKey || "Oem3";
    leadKey();
    setTrade(!!m.fateTrade);
    setGoal(!!m.fateSsfCurrency);
    gold.checked = !!m.fateGold;
    flash.checked = m.fateFlash !== false;
    shutter.checked = !!m.fateShutter;
    showTune(m.fateProfile || "");
    if (!list.childElementCount) post({ type: "fateworthask" });
    key.disabled = false;
    keyRow.classList.remove("muted-row");
    keyNote.textContent = t("fates.key.note");
  } };
  post({ type: "fateworthask" });
})();
function drawFateWorth(items) {
  if (!fatePanel) return;
  fatePanel.list.textContent = "";
  items.forEach((it) => {
    const r = h("div", "fate-row");
    const num = h("span", "fate-num", String(it.worth));
    const range = document.createElement("input");
    range.type = "range"; range.min = "0"; range.max = "10"; range.step = "1"; range.value = String(it.worth); range.className = "fate-range";
    range.addEventListener("input", () => { num.textContent = range.value; });
    range.addEventListener("change", () => post({ type: "fateworthset", id: it.id, worth: parseInt(range.value, 10) }));
    r.append(h("span", "fate-name", it.name), range, num);
    fatePanel.list.append(r);
  });
}

function setting(name, input) {
  input.addEventListener("change", () => post({ type: "setting", name, value: input.checked }));
}

buildNav();

function foldSide(min) {
  document.body.classList.toggle("side-min", min);
  $("side-fold").textContent = min ? "\u203A" : "\u2039";
  $("side-fold").title = min ? t("nav.unfold") : t("nav.fold");
  try { localStorage.setItem("sideMin", min ? "1" : "0"); } catch (e) {  }
  drawMap(); drawRoom();
}
$("side-fold").addEventListener("click", () => foldSide(!document.body.classList.contains("side-min")));
try { if (localStorage.getItem("sideMin") === "1") foldSide(true); } catch (e) {  }

{
  let start = "map";
  try { start = localStorage.getItem("labmate-page") === "loot" ? "loot" : "map"; } catch (e) {  }
  if (start === "loot") showPage("loot", "Fate Cards", "Loot tracker"); else showPage("map", "Lab", "Today's lab");
}
buildTabs();
resetClock();
setInterval(resetClock, 1000);

setInterval(() => {
  const c = state.runClock || {};
  if (state.labTimer && c.start && !c.end && state.room && state.run && state.overlay) sendOverlay();
}, 1000);

document.querySelectorAll(".route-fast").forEach((b) => b.addEventListener("click", () => post({ type: "setting", name: "shrineRoute", value: false })));
document.querySelectorAll(".route-shrine").forEach((b) => b.addEventListener("click", () => post({ type: "setting", name: "shrineRoute", value: true })));
if ($("set-room-numbers")) setting("roomNumbers", $("set-room-numbers"));

[["rec-hide", true], ["rec-show", false]].forEach(([id, hide]) => $(id).addEventListener("click", () => {
  $("rec-hide").classList.toggle("on", hide); $("rec-show").classList.toggle("on", !hide);
  post({ type: "setting", name: "hideFromRecordings", value: hide });
}));
setting("hiddenDoors", $("set-hidden-doors"));
if ($("set-lab-timer")) setting("labTimer", $("set-lab-timer"));
if ($("set-font-skip")) setting("fontSkip", $("set-font-skip"));

setting("exactRooms", $("set-exact-rooms"));
if ($("set-planner")) setting("planner", $("set-planner"));
setting("overlay", $("set-overlay"));
setting("overlayGuide", $("set-overlay-guide"));
setting("voice", $("set-voice"));
setting("startWithWindows", $("set-start-windows"));

function busyButton(id, working, done, message, doneOn) {
  const b = $(id);
  b.addEventListener("click", () => {
    if (b.disabled) return;
    const name = b.textContent;
    b.disabled = true; b.textContent = t(working);
    post(message);
    const finish = () => { b.textContent = t(done); setTimeout(() => { b.textContent = name; b.disabled = false; }, 2000); };
    if (doneOn) answering[doneOn] = (answering[doneOn] || []).concat(finish); else setTimeout(finish, 500);
  });
}
const answering = {};
busyButton("reset-overlays", "settings.overlays.resetting", "settings.overlays.resetDone", { type: "resetoverlays" });
busyButton("move-overlays", "settings.overlays.moveStarting", "settings.overlays.moveDone", { type: "moveoverlays" });
$("welcome-again").addEventListener("click", () => post({ type: "rewelcome" }));
busyButton("check-again", "check.checking", "check.checked", { type: "checknow" }, "checked");
$("fate-teach-go").addEventListener("click", () => { $("fate-teach").classList.add("hidden"); post({ type: "fateteachseen" }); });
$("help-go").addEventListener("click", () => { $("help-ask").classList.add("hidden"); post({ type: "helpasked", open: true }); });
$("help-later").addEventListener("click", () => { $("help-ask").classList.add("hidden"); post({ type: "helpasked", open: false }); });
$("ask-join").addEventListener("click", () => { $("ask-discord").classList.add("hidden"); post({ type: "discord" }); post({ type: "discordasked" }); });
$("ask-later").addEventListener("click", () => { $("ask-discord").classList.add("hidden"); post({ type: "discordlater" }); });
$("welcome-go").addEventListener("click", () => { $("welcome").classList.add("hidden"); post({ type: "welcomed" }); });

window.addEventListener("DOMContentLoaded", () => {
  if (document.querySelector('link[href="extra/extra.css"]')) return;
  const box = document.querySelector("#welcome .welcome-box");
  if (!box || box.querySelector(".wl-body")) return;
  const body = h("div", "wl-body"), foot = h("div", "wl-foot");
  [...box.childNodes].forEach((n) => body.append(n));
  box.append(body, foot);
  $("welcome").classList.add("lm-r9");
  const scene = body.querySelector(".md-scene");
  if (scene) { const cap = h("div", "md-cap"); cap.dataset.i18nHtml = "page.welcome.demo_caption"; cap.innerHTML = t("page.welcome.demo_caption"); scene.after(cap); }
  const note = body.querySelector(".welcome-foot");
  foot.append($("welcome-go"));
  if (note) foot.append(note);
});
document.querySelectorAll(".side-left").forEach((b) => b.addEventListener("click", () => post({ type: "setting", name: "overlayLeft", value: true })));
document.querySelectorAll(".side-right").forEach((b) => b.addEventListener("click", () => post({ type: "setting", name: "overlayLeft", value: false })));
$("lab-map").addEventListener("click", mapClick);
$("set-choose-folder").addEventListener("click", () => post({ type: "choosefolder" }));
$("plan-back").addEventListener("click", () => { state.look = null; drawMap(); drawRoom(); });
$("map-save").addEventListener("click", () => post({ type: "savemap", png: $("lab-map").toDataURL("image/png"), name: (state.day ? state.day.date : "lab") + "_" + TIER_NAMES[state.viewTier] }));
if ($("report-copy")) $("report-copy").addEventListener("click", () => { $("report-done").textContent = ""; post({ type: "report" }); });

$("check-now").addEventListener("click", () => {
  const b = $("check-now");
  if (b.disabled) return;
  b.disabled = true; b.textContent = t("check.checking");
  post({ type: "checknow" });
});

const LANGUAGES = [["en", "English"], ["ko", "한국어"], ["th", "ไทย"], ["ru", "Русский"], ["pt", "Português"],
  ["es", "Español"], ["de", "Deutsch"], ["fr", "Français"], ["ja", "日本語"], ["zh", "繁體中文"]];
function drawLanguagePick(chosen) {
  const pick = $("set-language");
  if (!pick) return;
  pick.textContent = "";
  const auto = document.createElement("option"); auto.value = "auto"; auto.textContent = t("settings.language.auto"); pick.append(auto);
  LANGUAGES.forEach(([code, name]) => { const o = document.createElement("option"); o.value = code; o.textContent = name; pick.append(o); });
  pick.value = chosen || "auto";
}
drawLanguagePick("auto");
$("set-language").addEventListener("change", (e) => post({ type: "language", value: e.target.value }));
function languageState(m) {
  if (m.lang && m.lang !== I18N.lang) I18N.set(m.lang);
  const pick = $("set-language");
  if (pick && document.activeElement !== pick && (pick.value !== (m.language || "auto") || pick.options[0].textContent !== t("settings.language.auto"))) drawLanguagePick(m.language);
}

let lastState = null, inState = false;
I18N.onChange(() => {
  if (crumbsShown) showCrumbs(...crumbsShown);
  $("side-fold").title = document.body.classList.contains("side-min") ? t("nav.unfold") : t("nav.fold");
  if (fatePanel && fatePanel.relang) fatePanel.relang();
  if (voicePanel) { [...voicePanel.pick.options].forEach((o) => { o.textContent = voiceName(o.value); }); voicePanel.show(); }
  if ($("whats-new") && !$("whats-new").classList.contains("hidden")) newsShownFor = null;
  bannerFor = null;
  buildTabs();
  if (lastState && !inState) onMessage(Object.assign({}, lastState, { lang: I18N.lang }));
  else if (!inState) { drawMap(); drawRoom(); }
});

if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => onMessage(e.data));
  post({ type: "ready" });
}

const NEWS_SVG = {
  tray: '<rect x="3" y="15" width="18" height="6" rx="2"/><path d="M12 3v9M8 8l4 4 4-4"/><circle cx="17" cy="18" r="1"/>',
  route: '<circle cx="5" cy="18" r="2"/><circle cx="19" cy="6" r="2"/><path d="M7 17c6-1 4-9 10-10"/><path d="M12 4l2 2-2 2" />',
  voice: '<path d="M4 10v4h4l5 4V6L8 10zM16 9a4 4 0 0 1 0 6M18.5 6.5a8 8 0 0 1 0 11"/>',
  chat: '<path d="M4 5h16v11H9l-5 4z"/><path d="M8 9h8M8 12h5"/>',
  shield: '<path d="M12 3l8 3v6c0 5-3.5 8-8 9-4.5-1-8-4-8-9V6z"/><path d="M8.5 12l2.5 2.5 4.5-5"/>',
  guide: '<rect x="3" y="4" width="18" height="16" rx="2"/><path d="M12 15V9M9 12l3-3 3 3"/>',
};

const WHATS_NEW = {
  "1.0.3": {
    lead: "news.1_0_3.lead",
    items: [
      { icon: "art/news/fate-cards.png", title: "news.1_0_3.0.title", text: "news.1_0_3.0.text" },
    ],
  },
  "1.0.1": {
    heading: "news.1_0_1.heading",
    lead: "news.1_0_1.lead",
    items: [
      { hero: "maps", title: "news.1_0_1.maps.title", text: "news.1_0_1.maps.text", button: "news.1_0_1.maps.button" },
      { svg: "guide", title: "news.1_0_1.out.title", text: "news.1_0_1.out.text" },
    ],
  },
  "1.0.0": {
    lead: "news.1_0_0.lead",
    items: [
      { icon: "art/news/room-guide.png", title: "news.1_0_0.0.title",
        text: "news.1_0_0.0.text" },
      { icon: "art/news/fate-cards.png", title: "news.1_0_0.1.title",
        text: "news.1_0_0.1.text" },
      { icon: "art/news/fate-cards.png", title: "news.1_0_0.2.title",
        text: "news.1_0_0.2.text" },
    ],
  },
  "0.9.23": {
    lead: "news.0_9_23.lead",
    items: [
      { icon: "art/news/fate-cards.png", title: "news.0_9_23.0.title",
        text: "news.0_9_23.0.text" },
      { icon: "art/news/fate-cards.png", title: "news.0_9_23.1.title",
        text: "news.0_9_23.1.text" },
      { icon: "art/news/fate-cards.png", title: "news.0_9_23.2.title",
        text: "news.0_9_23.2.text" },
    ],
  },
  "0.9.22": {
    lead: "news.0_9_22.lead",
    items: [
      { icon: "art/news/room-guide.png", title: "news.0_9_22.0.title",
        text: "news.0_9_22.0.text" },
      { icon: "art/news/room-guide.png", title: "news.0_9_22.1.title",
        text: "news.0_9_22.1.text" },
      { icon: "art/news/fate-cards.png", title: "news.0_9_22.2.title",
        text: "news.0_9_22.2.text" },
    ],
  },
  "0.9.17": {
    lead: "news.0_9_17.lead",
    items: [
      { icon: "art/news/fate-cards.png", title: "news.0_9_17.0.title",
        text: "news.0_9_17.0.text" },
      { icon: "art/news/chaos-orb.png", title: "news.0_9_17.1.title",
        text: "news.0_9_17.1.text" },
    ],
  },
  "0.9.14": {
    lead: "news.0_9_14.lead",
    items: [
      { icon: "art/news/fate-cards.png", title: "news.0_9_14.0.title",
        text: "news.0_9_14.0.text" },
    ],
  },
  "0.9.12": {
    lead: "news.0_9_12.lead",
    items: [
      { icon: "art/news/fate-cards.png", title: "news.0_9_12.0.title",
        text: "news.0_9_12.0.text" },
      { icon: "art/news/room-guide.png", title: "news.0_9_12.1.title",
        text: "news.0_9_12.1.text" },
    ],
  },
  "0.9.10": {
    lead: "news.0_9_10.lead",
    items: [
      { icon: "art/news/room-guide.png", title: "news.0_9_10.0.title",
        text: "news.0_9_10.0.text" },
      { icon: "art/news/reply.png", title: "news.0_9_10.1.title",
        text: "news.0_9_10.1.text" },
    ],
  },
  "0.9.9": {
    lead: "Smarter Fate Cards, from a week of player reports",
    items: [
      { icon: "art/news/fate-cards.png", title: "Better Fate values",
        text: "Fate Cards now values rewards from what players actually got this week. Rarity-only rewards count for almost nothing, and plural Divine sets count for about 2 Divines" },
      { icon: "art/news/chaos-orb.png", title: "Boss warnings",
        text: "A short warning on maps and bosses where Fates are known to go wrong, like Pen, Desert Spring and the Brine King" },
    ],
  },
  "0.9.8": {
    lead: "Talk to us right inside Lab Mate, and updates that take seconds",
    items: [
      { icon: "art/news/reply.png", title: "Reply to the team",
        text: "Answer us under our reply, by typing or with the microphone. Suggestions get a clear answer within a day, and you can close the ones you're done with",
        action: ["Open Help", () => showPage("support", "Help", "Support")] },
      { svg: "tray", title: "Updates in seconds",
        text: "When a new version is ready, a thin strip at the top says so. Press Restart now and Lab Mate is back in a few seconds, with no installer window" },
    ],
  },
  "0.9.7": {
    heading: "1.0 is almost here",
    lead: "This is our last big update before 1.0. Give the new Fate Cards a go at your next boss cauldron. Found a problem or got an idea? Tell us under Help, and we'll reply right here in Lab Mate",
    items: [
      { icon: "art/news/room-guide.png", title: "Updated room guide options",
        text: "By popular request, the lab map and room guide now show Argus, puzzles, traps, escorts and the reliquary. Turn on the ones you want in the Route row" },
      { icon: "art/news/fate-cards.png", title: "Fate Cards at the boss",
        text: "Tap Ctrl once and your cards are numbered 1, 2, 3 in the order to place them. Cards to skip get an X, and Confirm lights up when it's time. It reads the cauldron in 0.4 seconds, down from 1.3" },
      { icon: "art/news/chaos-orb.png", title: "Fate Cards loot tracker",
        text: "Just for Fate Cards: Lab Mate keeps a list of what each Fate boss dropped, so you can see what your Fates are really earning you. After the boss dies, a reminder tells you to press Ctrl to record the loot" },
      { icon: "art/news/reply.png", side: true, title: "We reply to you",
        text: "Send us a problem, an idea or feedback from Help, and our reply comes back right in Lab Mate",
        action: ["Open Help", () => showPage("support", "Help", "Support")] },
    ],
  },
  "0.9.0": {
    major: true,
    lead: "Our biggest update yet. Lab Mate now looks after itself, Fate Cards thinks in chaos, and the lab shows everything in it",
    items: [
      { svg: "tray", title: "Lab Mate waits in your tray",
        text: "It now starts with Windows and waits by the clock (under the ^ if Windows hides it). It sleeps while Path of Exile is closed and wakes when you start the game. Closing the window keeps it in the tray: to quit, right-click the icon. Don't want it at startup? Untick Start with Windows in that menu" },
      { icon: "fates/icons/DivineOrb.png", title: "Fate Cards, rebuilt",
        text: "Every reward is now valued in chaos from live market prices, and Fate Cards plans for the whole map, not just the card in front of you. Each card shows what it adds, like +25c, with the map total above the pick. It also tells the two Divine rewards apart",
        action: ["Open Fate Cards", () => showPage("fates", "Fate Cards", "Settings")] },
      { icon: "fates/icons/Currency.png", title: "A loot tracker for your Fates",
        text: "After a Fate boss, press Ctrl once while the loot is on the ground. The new Loot tracker shows every map: its time, the Fates you invoked, what Fate Cards expected and what really dropped, with your totals and chaos per hour",
        action: ["Open the Loot tracker", () => showPage("loot", "Fate Cards", "Loot tracker")] },
      { svg: "route", title: "Argus, traps, puzzles and more",
        text: "Under the map you'll find one row: Dark shrine, Argus, Trap, Puzzle, Reliquary and Escort. Turn any of them on and the route takes them in. Changed your mind in a room? Click the × on the step to skip it there",
        action: ["Show me", () => showPage("map", "Lab", "Today's lab")] },
      { svg: "guide", title: "A clearer room guide",
        text: "When a dark shrine can be in two places, both spots are marked and the step says \"north or south\". In a room with the golden door, it points you to the key. Room numbers are gone, and switching to the exact plan moves the arrows at once" },
      { svg: "voice", title: "A new voice",
        text: "Spoken directions now use a natural voice, the same one as our videos. It downloads once when the voice is on" },
      { svg: "chat", title: "Ask the helper",
        text: "Something not working? Open Support, press the big microphone and say it. The helper sees your setup and Lab Mate's log, answers in seconds, and sends real bugs to us with everything we need",
        action: ["Open Support", () => showPage("support", "Help", "Support")] },
      { svg: "shield", title: "Fixes before you notice",
        text: "When something goes wrong, Lab Mate now tells us by itself, so we can fix it before you have to report it. About shows exactly what it sends" },
    ],
  },
  "0.8.34": {
    lead: "Fate Cards now rates rewards for trade league",
    items: [
      { icon: "fates/icons/DivineOrb.png", title: "Trade values by default",
        text: "Most of you play trade, so Fate Cards now rates rewards by what they're worth on the market. Playing SSF? Switch back in Settings, and Lab Mate remembers your choice" },
      { icon: "fates/icons/IncreasedRarityAffectedMonster.png", title: "Rarity counts again",
        text: "3.30.0d fixed rarity, so more rarity now means better currency. Rarity rewards are rated higher, most of all as sets on map bosses" },
    ],
  },
  "0.8.33": {
    lead: "Fate Cards finds the cards on more screens",
    items: [
      { icon: "fates/other/confirm_big.png", title: "No more \"No Fate cards seen\" on some screens",
        text: "Some of you saw this message with the cards right there. Lab Mate now also looks for cards drawn a little smaller or bigger than on our screens, as on 16:10 laptops. The size that works is remembered, so the next look is quick" },
      { icon: "fates/icons/Gold.png", title: "Still not finding them?",
        text: "Press Report in Lab Mate right after it happens. The report now says your game window's size, which helps us fix it fast" },
    ],
  },
  "0.8.32": {
    lead: "Fate Cards' values, redone for 3.30.0c",
    items: [
      { icon: "fates/icons/Gold.png", title: "Gold, threads and rarity count for less",
        text: "We redid the default values from today's prices and what players report dropping. Gold and threads are now worth very little in maps, and rarity on its own counts for nothing until GGG's loot fix. Any values you set yourself stay as they are" },
      { icon: "fates/icons/DivineOrb.png", title: "The new chase rewards, priced",
        text: "Divine Orbs, Hinekora's Locks and Fracturing Orbs rate at the top, then Reflecting Mist. Mirror Shards rate high for trade but lower in SSF, where you need 20 of them" },
      { icon: "fates/icons/Viscera.png", title: "No more points off for dangerous Fates",
        text: "Crowkeeper and Sanguine no longer lose points. 3.30.0c cut Fate damage, and you told us the warning got in the way" },
    ],
  },
  "0.8.31": {
    lead: "A small update to Fate Cards",
    items: [
      { icon: "fates/icons/Divination.png", title: "One look each time you press Ctrl",
        text: "Fate Cards now looks at your screen once per press of Ctrl, exactly as GGG's overlay rules ask. Press Ctrl (or the Fate key you picked), click the card in the gold frame, then press it again for the next one" },
      { icon: "fates/icons/Currency.png", title: "Confirm lights up at the boss again",
        text: "Since 3.30.0c your hand is empty once every card is placed, and the gold frame on Confirm went missing. It's back" },
    ],
  },
  "0.8.30": {
    lead: "Updated for patch 3.30.0c. Here's what we changed",
    items: [
      { icon: "fates/icons/Divination.png", title: "Fate Cards reads the new card screen",
        text: "3.30.0c made the Fate cards much bigger and moved them across the screen, so Fate Cards stopped framing them. It now finds the cards wherever they sit, at the new size" },
      { icon: "fates/icons/DivineOrb.png", title: "The new high tier rewards",
        text: "Divine Orbs, Mirror Shards, Hinekora's Locks, Fracturing Orbs, Reflecting Mist, Sacred Orbs and Orbs of Annulment now show on Fates in red maps. Fate Cards knows all seven and rates them near the top" },
      { icon: "fates/icons/Viscera.png", title: "Boss Fates fixed by GGG",
        text: "Savage, Pestilent and Sadist now always drop their Viscera, and bosses with a second form (Sepulchre and Shrine included) now drop their Fate rewards. Fate Cards no longer marks any of them down" },
      { icon: "fates/icons/Currency.png", title: "Updates arrive on their own",
        text: "When we fix something, Lab Mate now updates itself within minutes, with no need to close it. It never does it during a lab run: it waits until you're out" },
      { icon: "fates/icons/Shield.png", title: "Fixed: the frame staying on Confirm",
        text: "Letting go of Ctrl right as you confirmed at the boss could leave the gold frame on screen. It now always goes" },
    ],
  },
  "0.8.26": {
    lead: "Here's what's new since your last update",
    items: [
      { icon: "fates/icons/Wand.png", title: "Fate Cards now learns your build",
        text: "Answer five quick questions about your weapons, the gear you still need, your damage and your defence. Lab Mate then frames the Fate cards that are worth it for you",
        action: ["Tune to my build", () => { showPage("fates", "Fate Cards", "Settings"); if (window.openFateTune) window.openFateTune(); }] },
      { icon: "fates/icons/Divination.png", title: "Quicker at the boss",
        text: "Cards are read about twice as fast and the frame no longer flickers between clicks. When everything is placed, Confirm lights up gold" },
      { icon: "fates/icons/Currency.png", title: "Smarter values, simpler settings",
        text: "Reward values updated from the latest prices and player reports: rarity lines count for less in maps. SSF or trade is now a simple switch on the Fate Cards page" },
      { icon: "fates/icons/Shield.png", title: "Hidden from recordings",
        text: "Lab Mate's overlays no longer show in OBS, Discord screen share or screenshots. You still see them yourself. Want them in your videos? Switch it under Settings, Privacy" },
    ],
  },
};
let newsShownFor = null;

const NH_COAST = {
  floor: "M113.9 184 111 183.3 111 181 123.8 171.4 124.3 168.1 119.8 165.5 117.9 165.5 110.5 159.2 110.5 157.7 114.4 154 114.9 150.7 110 145.5 111.9 142.5 118.9 138.8 123.8 138.1 128.7 141.8 130.7 141.8 131.7 139.6 106 120.3 106.5 117.7 110 115.1 116.4 114 120.8 110.7 131.7 111.4 137.6 110 144.5 111.4 149.5 110 155.9 109.6 157.4 108.5 155.4 104 150.5 100.3 144 99.2 138.6 93.7 139.1 90.3 137.1 89.6 134.7 90.7 131.7 90.7 129.2 89.6 126.8 86.3 119.4 82.2 117.9 79.6 114.4 77.7 114.4 76.3 127.7 66.3 129.7 66.3 136.6 69.2 141.1 68.9 151.9 60 163.3 52.2 167.7 50.4 167.2 45.5 168.2 42.6 167.7 40.7 157.9 33.3 157.4 30 159.3 24.8 155.9 20.7 152.9 20.7 147.5 22.6 138.1 28.1 137.6 32.2 139.1 33.3 139.6 36.7 124.8 48.5 119.8 50.7 113.4 47.4 108 47.8 104.5 50.4 101.1 50.7 78.9 34.1 75.4 29.3 76.9 27.4 82.3 24.8 83.3 21.8 85.8 20.7 92.7 23 100.1 21.1 103.6 22.2 107.5 22.2 110.5 23.7 118.4 22.2 124.3 25.2 132.7 25.5 137.6 21.8 138.1 18.5 141.1 14.1 155.4 10 161.8 14.1 164.3 17.4 175.1 25.5 174.6 31.8 179.1 37.4 186.5 42.9 188 47.8 189.9 50 187 52.9 182 52.2 177.1 52.9 169.7 57.8 165.8 62.2 167.2 71.5 172.7 71.1 186.5 79.2 191.4 79.2 197.3 77.7 202.3 80 206.2 80 212.2 78.5 215.6 81.8 214.1 84.4 214.1 88.9 218.6 92.2 221 97.7 224 100.7 221.5 103.3 219.6 108.5 197.8 124.8 193.4 125.1 190.4 124.4 189.4 125.1 191.4 129.6 189.4 132.5 183.5 135.5 182.5 137.7 183.5 145.1 178.6 148.8 176.6 154.8 163.8 162.2 158.8 161.4 155.4 158.8 151.4 158.8 146.5 164 146.5 167 150 170.3 149.5 172.2 144 174 140.1 177 136.1 174 132.7 174.4 128.7 175.9 125.3 178.4 123.8 181Z",
  route: "M103.1 21.8 105.2 24 110.5 25.1 125.7 25.5 132.5 24.7 143.3 20.9 152.9 20.8 160.8 23.7 165.6 27.5 168 31.6 168.6 44.3 166.3 50.8 139.6 71.5 136.4 76.9 137.1 80 139.6 83.3 174.6 109.6 177.9 116.7 177.8 123.1 176.1 127.7 166.8 135.6 163.7 139.9 160.3 154.3 148.2 162.3 147.8 167.2 149.5 172.2",
  start: [103.1, 21.8], exit: [149.5, 172.2],
};
function newsMapsHero(it) {
  const card = h("div", "news-hero");
  const still = window.matchMedia && matchMedia("(prefers-reduced-motion: reduce)").matches;
  const art = document.createElement("div"); art.className = "news-hero-art";
  art.innerHTML = '<svg viewBox="0 0 600 240" preserveAspectRatio="xMidYMid slice" aria-hidden="true">' +
    '<defs><linearGradient id="nh-bg" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#101B28"/><stop offset=".55" stop-color="#0C1520"/><stop offset="1" stop-color="#131617"/></linearGradient>' +
    '<radialGradient id="nh-glow" cx=".18" cy=".95" r=".7"><stop offset="0" stop-color="#1F4B63" stop-opacity=".55"/><stop offset="1" stop-color="#1F4B63" stop-opacity="0"/></radialGradient>' +
    '<radialGradient id="nh-stone" cx=".92" cy=".1" r=".6"><stop offset="0" stop-color="#3A3B36" stop-opacity=".35"/><stop offset="1" stop-color="#3A3B36" stop-opacity="0"/></radialGradient>' +
    '<filter id="nh-grain"><feTurbulence type="fractalNoise" baseFrequency=".9" numOctaves="2" stitchTiles="stitch"/><feColorMatrix values="0 0 0 0 .55  0 0 0 0 .62  0 0 0 0 .7  0 0 0 .06 0"/></filter></defs>' +
    '<rect width="600" height="240" fill="url(#nh-bg)"/><rect width="600" height="240" fill="url(#nh-glow)"/><rect width="600" height="240" fill="url(#nh-stone)"/>' +
    '<g class="nh-waves" stroke="#3E6E92" stroke-width="1.2" fill="none" opacity=".22">' +
    '<path d="M-40 168 q25 -7 50 0 t50 0 t50 0 t50 0 t50 0 t50 0"/><path d="M-10 196 q25 -7 50 0 t50 0 t50 0 t50 0 t50 0"/><path d="M-60 222 q25 -7 50 0 t50 0 t50 0 t50 0 t50 0 t50 0 t50 0"/></g>' +
    '<rect width="600" height="240" filter="url(#nh-grain)"/></svg>';
  const c = NH_COAST, ring = (r) => '<circle cx="' + c.exit[0] + '" cy="' + c.exit[1] + '" r="' + r + '" fill="none" stroke="#FFD666" stroke-width="1.5"';
  const mini = document.createElement("div"); mini.className = "nh-mini" + (still ? " still" : "");
  mini.innerHTML = '<svg viewBox="0 0 232 192" aria-hidden="true">' +
    '<rect x=".75" y=".75" width="230.5" height="190.5" rx="10" fill="#0A0C10" fill-opacity=".9" stroke="#3A6EA8" stroke-width="1.5"/>' +
    '<path class="nh-floor" d="' + c.floor + '" fill="#9FB3C8" fill-opacity=".34" stroke="#B8C8DA" stroke-opacity=".8" stroke-width="1" stroke-linejoin="round" pathLength="1"/>' +
    '<path id="nh-route" class="nh-route" d="' + c.route + '" fill="none" stroke="#4FD1C5" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" stroke-dasharray="4 4"/>' +
    '<circle class="nh-start" cx="' + c.start[0] + '" cy="' + c.start[1] + '" r="2.6" fill="#4FD1C5"/>' +
    (still ? ring(6) + ' opacity=".7"/>' : ring(4) + ' class="nh-exit"><animate attributeName="r" values="3;9;3" dur="1.6s" begin="2s" repeatCount="indefinite"/>' +
      '<animate attributeName="opacity" values="1;.25;1" dur="1.6s" begin="2s" repeatCount="indefinite"/></circle>') +
    '<circle cx="' + c.exit[0] + '" cy="' + c.exit[1] + '" r="2.6" fill="#FFD666" class="nh-exit"/>' +
    (still ? '<circle cx="' + c.exit[0] + '" cy="' + c.exit[1] + '" r="4" fill="#FFD666"/>'
      : '<circle r="4" fill="#FFD666" class="nh-dot" cx="0" cy="0"><animateMotion dur="6s" begin="2.2s" repeatCount="indefinite"><mpath href="#nh-route"/></animateMotion></circle>') +
    '<text x="12" y="22" class="nh-label">The Coast</text></svg>';
  const text = h("div", "news-hero-text");
  text.append(h("div", "news-hero-title", t(it.title)), h("div", "news-body", t(it.text)));
  const b = h("button", "news-action", t(it.button)); b.type = "button";
  b.addEventListener("click", it.go || (() => post({ type: "mapbeta" })));
  text.append(b);
  card.append(art, text, mini);
  return card;
}

let firstMateShown = false;

function firstMateBanner(on) {
  const box = $("fm-banner");
  if (!box) return;
  if (on && !box.firstChild) {
    window.fmBanner();
    box.addEventListener("fmb-close", () => post({ type: "firstmatebanner" }));
    box.querySelector(".fmb").addEventListener("click", (e) => { e.preventDefault(); post({ type: "firstmatebanner", open: true }); });
  }
  box.classList.toggle("hidden", !on || !!state.run || state.inLab === true);
}
function showFirstMate(c) {
  if (firstMateShown || state.run || !$("whats-new").classList.contains("hidden") || !$("welcome").classList.contains("hidden")) return;
  firstMateShown = true;
  const box = $("whats-new-box"), close = (open) => { $("whats-new").classList.add("hidden"); post({ type: "firstmatecard", open: open === true }); };
  box.textContent = "";
  const x = h("button", "tune-x", "✕"); x.type = "button"; x.title = t("common.close"); x.addEventListener("click", () => close());
  const done = h("button", "welcome-go", t("common.gotIt")); done.type = "button"; done.addEventListener("click", () => close());
  box.append(x, newsMapsHero(Object.assign({}, c, { go: () => close(true) })), done);
  $("whats-new").classList.remove("hidden");
}
function showWhatsNew(version, seenBefore) {
  if (newsShownFor === version) return;
  newsShownFor = version;

  const num = (v) => (v || "0").split(".").map((x) => parseInt(x, 10) || 0);
  const newer = (a, b) => { const x = num(a), y = num(b); for (let i = 0; i < 3; i++) { if ((x[i] || 0) !== (y[i] || 0)) return (x[i] || 0) > (y[i] || 0); } return false; };
  const seen = seenBefore || "";
  const keys = Object.keys(WHATS_NEW).filter((k) => !newer(k, version) && (!seen || newer(k, seen))).sort((a, b) => (newer(a, b) ? -1 : 1));
  const key = keys[0];
  let news = key ? WHATS_NEW[key] : null;

  if (news && keys[1] && !news.major && !WHATS_NEW[keys[1]].major && seen) {
    const older = WHATS_NEW[keys[1]];
    const icons = new Set(news.items.map((i) => i.icon || i.svg));
    news = { heading: older.heading || news.heading, lead: older.heading ? older.lead : news.lead, items: [...news.items, ...older.items.filter((i) => !icons.has(i.icon || i.svg))] };
  }
  if (!news) { post({ type: "whatsnewseen" }); return; }

  if (state.mapBeta !== false && !news.items.some((i) => i.hero)) {
    news = Object.assign({}, news, { items: [{ hero: "maps", title: "news.1_0_1.maps.title", text: "news.1_0_1.maps.text", button: "news.1_0_1.maps.button" }, ...news.items] });
  }
  const box = $("whats-new-box");
  box.textContent = "";
  const close = () => { $("whats-new").classList.add("hidden"); post({ type: "whatsnewseen" }); };
  const x = h("button", "tune-x", "✕"); x.type = "button"; x.title = t("common.close"); x.addEventListener("click", close);
  const sub = h("div", "welcome-sub", t("news.sub", { v: version }));
  if (news.major) sub.append(h("span", "news-major", t("news.major")));
  box.append(x, sub, h("div", "welcome-title", news.heading ? t(news.heading) : news.major ? t("news.bigOne") : t("news.title")), h("p", "welcome-lead", t(news.lead)));
  news.items.forEach((it) => {
    if (it.hero === "maps") { box.append(newsMapsHero(it)); return; }
    const card = h("div", "news-item");
    if (it.icon) { const im = document.createElement("img"); im.src = it.icon; im.alt = ""; card.append(im); }
    else if (it.svg) { const ic = document.createElementNS("http://www.w3.org/2000/svg", "svg"); ic.setAttribute("viewBox", "0 0 24 24"); ic.setAttribute("class", "news-svg"); ic.innerHTML = NEWS_SVG[it.svg] || ""; card.append(ic); }
    const text = h("div", "news-text");
    text.append(h("div", "news-title", t(it.title)), h("div", "news-body", t(it.text)));
    if (it.action) {
      const b = h("button", "news-action", t(it.action[0])); b.type = "button";
      b.addEventListener("click", () => { close(); it.action[1](); });
      if (it.side) { card.append(text); card.append(b); b.classList.add("side"); box.append(card); return; }
      text.append(b);
    }
    card.append(text);
    box.append(card);
  });

  const help = h("div", "news-help center");
  const helpText = h("div", "news-text");

  helpText.append(h("div", "news-title big", t("news.help.title")),
    h("div", "news-body", t("news.help.body")));
  const helpBtns = h("div", "news-btns");
  const go = (label, page, name, ghost) => {
    const b = h("button", "news-action" + (ghost ? " ghost" : ""), label); b.type = "button";
    b.addEventListener("click", () => { close(); showPage(page, "Help", name); });
    return b;
  };
  const discord = h("button", "news-action", t("news.help.discord")); discord.type = "button";
  discord.addEventListener("click", () => post({ type: "discord" }));
  helpBtns.append(go(t("news.help.suggest"), "ideas", "Suggestions"), discord);
  helpText.append(helpBtns);
  help.append(helpText);
  box.append(help);
  const done = h("button", "welcome-go", t("common.gotIt")); done.type = "button"; done.addEventListener("click", close);
  box.append(done);
  $("whats-new").classList.remove("hidden");
}

if ($("about-feedback")) $("about-feedback").addEventListener("click", () => showPage("support", "Help", "Support"));

$("side-discord").addEventListener("click", () => { post({ type: "discord" }); post({ type: "discordasked" }); });

$("room-plan").addEventListener("click", (e) => {
  const c = $("room-plan"), box = c.getBoundingClientRect();
  const x = (e.clientX - box.left) * c.width / box.width, y = (e.clientY - box.top) * c.height / box.height;
  const hit = roomHits.filter((h) => h.name).map((h) => ({ h, d: Math.hypot(h.x - x, h.y - y) })).sort((a, b) => a.d - b.d)[0];
  if (!hit || hit.d > 40 || !state.room) return;
  state.roomGo = { seed: state.room.seed, name: hit.h.name };
  drawRoom(); if (typeof sendOverlay === "function") sendOverlay();
});
$("room-plan").style.cursor = "pointer";

let bannerFor = null;
function updateBanner(version) {
  const main = document.querySelector(".main");
  let strip = $("top-update");
  if (!version) {
    if (strip) strip.remove();
    if (main) main.classList.remove("has-update");
    bannerFor = null;
    return;
  }
  if (bannerFor === version && strip) return;
  bannerFor = version;
  if (!main) return;
  if (!strip) { strip = h("div", "top-update"); strip.id = "top-update"; main.prepend(strip); }
  strip.textContent = "";
  const go = h("button", "tu-go", t("update.restartNow")); go.type = "button";
  go.onclick = () => { go.disabled = true; go.textContent = t("update.restarting"); post({ type: "updatenow" }); };
  strip.append(h("span", "tu-words", t("update.ready", { v: version })), go);
  main.classList.add("has-update");
}
function updateLater(m) {
  bannerFor = null;
  const go = document.querySelector("#top-update .tu-go");
  if (go) { go.disabled = false; go.textContent = t("update.restartNow"); }
  const words = document.querySelector("#top-update .tu-words");
  if (words) words.textContent = m.failed ? t("update.failed") : t("update.afterRun");
}
