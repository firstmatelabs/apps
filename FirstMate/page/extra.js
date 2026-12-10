// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
document.title = "First Mate";
document.querySelectorAll(".brand .word").forEach((e) => { e.textContent = "First Mate"; });
(function renameApp() {
  const kept = (t) => !!(t.parentElement && t.parentElement.closest("[data-keep-name]"));
  const fix = (node) => {
    const walk = document.createTreeWalker(node, NodeFilter.SHOW_TEXT);
    for (let t = walk.nextNode(); t; t = walk.nextNode()) if (t.nodeValue.includes("Lab Mate") && !kept(t)) t.nodeValue = t.nodeValue.replace(/Lab Mate/g, "First Mate");
  };
  fix(document.body);
  new MutationObserver((list) => list.forEach((m) => {
    if (m.type === "characterData") { if (m.target.nodeValue.includes("Lab Mate") && !kept(m.target)) m.target.nodeValue = m.target.nodeValue.replace(/Lab Mate/g, "First Mate"); }
    else m.addedNodes.forEach((n) => { if (n.nodeType === 3) { if (n.nodeValue.includes("Lab Mate") && !kept(n)) n.nodeValue = n.nodeValue.replace(/Lab Mate/g, "First Mate"); } else if (n.nodeType === 1) fix(n); });
  })).observe(document.body, { childList: true, subtree: true, characterData: true });
})();
let fmUpdGuard = 0, fmUpdLast = "";
document.addEventListener("click", (e) => {
  if (!fmUpdLast.startsWith("ready:") || !e.target.closest || !e.target.closest("#check-now")) return;
  e.stopImmediatePropagation(); e.preventDefault();
  const b = $("check-now"); b.disabled = true; b.textContent = "Restarting…"; post({ type: "updatenow" });
}, true);
function fmUpdateWord(s) {
  const b = $("check-now");
  if (!b) return;
  fmUpdLast = s;
  clearTimeout(fmUpdGuard);
  b.title = "";
  const back = (ms) => setTimeout(() => { fmUpdLast = ""; b.textContent = t("check.now"); b.disabled = false; }, ms);
  if (s === "check") { b.disabled = true; b.textContent = "Checking…"; }
  else if (s.startsWith("download:")) { b.disabled = true; b.textContent = "Downloading " + s.slice(9) + "%"; }
  else if (s.startsWith("ready:")) { b.disabled = false; b.textContent = "Restart To Update"; return; }
  else if (s === "current") { b.textContent = "Up To Date"; fmUpdGuard = back(2500); return; }
  else if (s === "notinstalled") { b.textContent = "Test Copy, No Updates"; fmUpdGuard = back(2500); return; }
  else if (s.startsWith("failed:")) { b.textContent = "Update Failed"; b.title = s.slice(7); fmUpdGuard = back(6000); return; }
  fmUpdGuard = setTimeout(() => fmUpdateWord("failed:No answer from the update server"), 90000);
}
(function fmWelcome() {
  const box = document.querySelector("#welcome .welcome-box");
  if (!box || box.querySelector(".wl-body")) return;
  const plain = (e, text) => { if (e) { e.removeAttribute("data-i18n"); e.removeAttribute("data-i18n-html"); e.textContent = text; } };
  const body = h("div", "wl-body"), foot = h("div", "wl-foot");
  [...box.childNodes].forEach((n) => body.append(n));
  box.append(body, foot);
  plain(body.querySelector(".welcome-lead"), "The layout of every campaign zone and map, the moment you enter it. Exits, waypoints, trials and bosses, right on your game screen. Today's Labyrinth too");
  const subs = body.querySelectorAll(".welcome-sub");
  plain(subs[0], "On your game screen");
  const card = body.querySelector(".md-overlay .md-card");
  if (card) {
    card.removeAttribute("data-i18n-html");
    card.innerHTML = '<svg viewBox="-14 -14 28 28" aria-hidden="true"><path transform="rotate(-53)" d="M-10 0 H10 M3 -7 L10 0 L3 7"/></svg><b>NE</b><span class="md-to">To The Mud Flats</span>';
    const plan = h("img", "md-plan");
    plan.src = "extra/welcome-plan.png"; plan.alt = "";
    card.after(plan);
  }
  const scene = body.querySelector(".md-scene");
  if (scene) {
    const cap = h("div", "md-cap");
    cap.append(h("b", "", "Hold Alt in the game"), document.createTextNode(" and it turns green. Drag to move it, scroll to resize it"));
    scene.after(cap);
  }
  const steps = h("div", "wl-steps");
  [["Start Path of Exile", "Keep this window open"], ["Enter any zone", "Its plan shows top right"]].forEach(([b, s], i) => {
    const step = h("div", "wl-step"), words = h("div");
    words.append(h("b", "", b), h("span", "", s));
    step.append(h("i", "", String(i + 1)), words);
    steps.append(step);
  });
  const promise = body.querySelector(".promise");
  if (promise) {
    promise.before(h("div", "welcome-sub", "Two steps to your first plan"), steps);
    const ticks = promise.querySelectorAll(".promise-more span");
    if (ticks[2]) { plain(ticks[2], "Pictures of your game stay on this PC unless you send a report"); ticks[2].id = "fm-fate-tick"; }
    const more = promise.querySelector(".promise-more");
    const link = h("button", "fm-does-link fm-promise-link", "What First Mate does");
    link.type = "button";
    link.addEventListener("click", () => { const g = $("welcome-go"); if (g) g.click(); showPage("does", "System", "What It Does"); });
    if (more) more.after(link); else promise.append(link);
  }
  const checks = $("welcome-checks");
  if (checks) {
    if (subs[1]) subs[1].id = "fm-setup-sub";
    const ok = h("div", "wl-setup-ok hidden");
    ok.id = "fm-setup-ok";
    checks.after(ok);
  }
  const go = $("welcome-go"), note = body.querySelector(".welcome-foot");
  plain(go, "Start using First Mate");
  plain(note, "You can see this again any time under Setup check");
  if (go) foot.append(go);
  if (note) foot.append(note);
})();
try {
  if (!localStorage.getItem("fm-view-set")) {
    localStorage.setItem("fm-view-set", "1");
    localStorage.setItem("labmate-view", "exact");
    view = "exact";
    showView();
    post({ type: "setting", name: "exactRooms", value: true });
  }
} catch (e) {  }
document.querySelectorAll(".brand svg.mark").forEach((e) => {
  e.setAttribute("viewBox", "2 2 252 252");
  e.innerHTML = '<rect x="13" y="13" width="230" height="230" rx="60"/><path class="mark-f" d="M74 183V74h108"/><path class="mark-mid" d="M104 103L188 139L104 175L121 139Z"/>';
});

const OV = {
  card: "rgba(8,10,14,0.84)", pill: "rgba(8,10,14,0.78)",
  white: "#FFFFFF", main: "#E2E6EC", label: "#969EAA", amber: "#FFC45C", warn: "#FF8A80", arrow: "#FFEB5A", route: "#FFE146",
  font: "'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif",
  head: "'Inter Tight', 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif",
};
const ovScale = (size) => (size >= 1 ? Math.min(1.1, Math.pow(size, 0.12)) : Math.max(0.75, size));

const fmOv = { dots: [], path: [], here: null, mid: null };
function fmOvReset() { fmOv.dots = []; fmOv.path = []; fmOv.here = null; fmOv.mid = null; }
function fmOvDot(kind, x, y, fill, text, colour) { fmOv.dots.push({ kind, x, y, fill, text, colour }); }
const FM_QUEST = "#FFB070", FM_CHECKPOINT = "#7FE3C9";
const fmIsCheckpoint = (name) => /^Checkpoint\b/i.test(name || "");
const fmQuestName = (name) => (/^Quest:\s*/i.test(name || "") ? String(name).replace(/^Quest:\s*/i, "") : "");
function fmCheckpointIcon(g, x, y, t) {
  const r = 7 * t;
  g.fillStyle = FM_CHECKPOINT; g.strokeStyle = "#0A0C10"; g.lineWidth = 2 * t;
  g.beginPath(); g.roundRect(x - r, y - r, 2 * r, 2 * r, 2 * t); g.fill(); g.stroke();
  g.fillStyle = "#0A0C10"; g.beginPath(); g.arc(x, y, 2.2 * t, 0, 7); g.fill();
  return { x: x - r, y: y - r, w: 2 * r, h: 2 * r };
}
function fmCheckpointLegend(on) {
  const legend = $("zone-legend");
  if (!legend) return;
  let item = $("fm-legend-cp");
  if (!item) {
    item = h("span", "hidden"); item.id = "fm-legend-cp";
    const sw = h("b", "sw sw-cp");
    item.append(sw, document.createTextNode(" Checkpoint"));
    legend.append(item);
  }
  item.classList.toggle("hidden", !on);
}
function fmOvPath(pts) {
  const out = [];
  pts.forEach((p) => { const l = out[out.length - 1]; if (!l || Math.hypot(p[0] - l[0], p[1] - l[1]) > 3) out.push(p); });
  if (pts.length && out[out.length - 1] !== pts[pts.length - 1]) out.push(pts[pts.length - 1]);
  return out;
}

function ovArrow(g, x, y, deg, t, colour) {
  g.save(); g.translate(x, y); g.rotate(-deg * Math.PI / 180); g.scale(t, t);
  g.strokeStyle = colour || OV.arrow; g.lineWidth = 5; g.lineCap = "round"; g.lineJoin = "round";
  g.beginPath(); g.moveTo(-12, 0); g.lineTo(12, 0); g.moveTo(3, -9); g.lineTo(12, 0); g.lineTo(3, 9); g.stroke();
  g.restore();
}
function ovFit(g, text, room) {
  if (g.measureText(text).width <= room) return text;
  let s = text;
  while (s.length > 4 && g.measureText(s + "…").width > room) s = s.slice(0, -1);
  return s + "…";
}
const COMPASS_DEG = (deg) => COMPASS[Math.floor((((deg % 360) + 360) % 360 + 22.5) / 45) % 8];

function ovFloor(pic, sx, sy, sw, sh, w, h, isFloor, isDim, close) {
  const c = document.createElement("canvas");
  c.width = w; c.height = h;
  const g = c.getContext("2d");
  g.imageSmoothingQuality = "high";
  g.drawImage(pic, sx, sy, sw, sh, 0, 0, w, h);
  const img = g.getImageData(0, 0, w, h), d = img.data;
  let m = new Uint8Array(w * h);
  for (let i = 0, p = 0; p < w * h; i += 4, p++) m[p] = isFloor(d[i], d[i + 1], d[i + 2], d[i + 3]) ? 1 : isDim && isDim(d[i], d[i + 1], d[i + 2], d[i + 3]) ? 2 : 0;
  if (close) {
    const grow = new Uint8Array(m);
    for (let y = 1; y < h - 1; y++) for (let x = 1; x < w - 1; x++) { const p = y * w + x; if (m[p] !== 1 && (m[p - 1] === 1 || m[p + 1] === 1 || m[p - w] === 1 || m[p + w] === 1)) grow[p] = 1; }
    const back = new Uint8Array(grow);
    for (let y = 1; y < h - 1; y++) for (let x = 1; x < w - 1; x++) { const p = y * w + x; if (grow[p] === 1 && m[p] !== 1 && (grow[p - 1] !== 1 || grow[p + 1] !== 1 || grow[p - w] !== 1 || grow[p + w] !== 1)) back[p] = m[p]; }
    m = back;
  }
  for (let y = 0, p = 0; y < h; y++) for (let x = 0; x < w; x++, p++) {
    const i = p * 4, v = m[p];
    const n = (dx, dy) => { const xx = x + dx, yy = y + dy; return xx >= 0 && yy >= 0 && xx < w && yy < h ? m[yy * w + xx] : 0; };
    const edge = v === 1 && (n(1, 0) !== 1 || n(-1, 0) !== 1 || n(0, 1) !== 1 || n(0, -1) !== 1);
    const out = v !== 1 && (n(1, 0) === 1 || n(-1, 0) === 1 || n(0, 1) === 1 || n(0, -1) === 1);
    if (edge) { d[i] = 214; d[i + 1] = 226; d[i + 2] = 255; d[i + 3] = 235; }
    else if (v === 1) { d[i] = 96; d[i + 1] = 116; d[i + 2] = 180; d[i + 3] = 107; }
    else if (out) { d[i] = 0; d[i + 1] = 0; d[i + 2] = 0; d[i + 3] = 170; }
    else if (v === 2) { d[i] = 150; d[i + 1] = 170; d[i + 2] = 230; d[i + 3] = 38; }
    else d[i + 3] = 0;
  }
  g.putImageData(img, 0, 0);
  return c;
}

function fmPlanFit(w, natH, rest, size) {
  let two = false;
  try { two = fmGame === "poe2"; } catch (e) { two = false; }
  const share = Math.max(0.2, 2 * ((two ? 0.74 : 0.8) - 0.5) - 2 * Math.max(0, state.fmPlaceDy || 0));
  const room = Math.floor(1440 * share * size / (state.fmPlaceScale || 1)) - rest;
  if (natH <= room) return { w, h: natH };
  const h = room >= 60 ? room : 0;
  return { w: h ? Math.round(w * h / natH) : 0, h };
}
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || m.type !== "fmovplace" || !(m.scale > 0) || (m.scale === state.fmPlaceScale && (m.dy || 0) === (state.fmPlaceDy || 0))) return;
    state.fmPlaceScale = m.scale; state.fmPlaceDy = typeof m.dy === "number" ? m.dy : 0;
    if (state.zone) fmZoneOverlay(); else if (state.room && state.run && !state.zoneMiss) fmLabOverlay();
  });
}

function ovRoute(g, pts, t, colour) {
  const lines = [[]];
  pts.forEach((p) => { if (p) lines[lines.length - 1].push(p); else lines.push([]); });
  g.lineCap = "round"; g.lineJoin = "round";
  for (const [width, style, dash] of [[7 * t, "rgba(0,0,0,0.86)", []], [4 * t, colour || OV.route, [11 * t, 8 * t]]]) {
    g.lineWidth = width; g.strokeStyle = style; g.setLineDash(dash);
    lines.forEach((l) => { if (l.length < 2) return; g.beginPath(); l.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y))); g.stroke(); });
  }
  g.setLineDash([]);
}

function ovDot(g, x, y, fill, letter, t, shape) {
  const r = 13 * t;
  g.fillStyle = fill; g.strokeStyle = "#000"; g.lineWidth = 2 * t;
  g.beginPath();
  if (shape === "diamond") { g.moveTo(x, y - r); g.lineTo(x + r, y); g.lineTo(x, y + r); g.lineTo(x - r, y); g.closePath(); }
  else if (shape === "small") g.arc(x, y, 9 * t, 0, 7);
  else g.arc(x, y, r, 0, 7);
  g.fill(); g.stroke();
  if (letter) {
    g.fillStyle = "#14100A"; g.font = "700 " + (letter.length > 1 ? 11 : 12) * t + "px " + OV.font; g.textAlign = "center"; g.textBaseline = "middle";
    g.fillText(letter, x, y + 0.5 * t);
    g.textBaseline = "alphabetic";
  }
  return { x: x - r, y: y - r, w: 2 * r, h: 2 * r };
}

function ovLabels(g, items, t, w, h, taken) {
  const font = "600 " + 16 * t + "px " + OV.font, padX = 7 * t, ph = 24 * t;
  g.font = font;
  const hits = (r) => r.x < 1 || r.y < 1 || r.x + r.w > w - 1 || r.y + r.h > h - 1 || taken.some((b) => r.x < b.x + b.w + 2 && b.x < r.x + r.w + 2 && r.y < b.y + b.h + 2 && b.y < r.y + r.h + 2);
  items.forEach((it) => {
    const text = ovFit(g, it.text, Math.max(60 * t, w * 0.6));
    const pw = g.measureText(text).width + padX * 2;
    const gap = (it.r || 13 * t) + 5 * t;
    const spots = [];
    for (const dy of [0, -16, 16, -30, 30, -46, 46]) spots.push([it.x + gap, it.y - ph / 2 + dy * t], [it.x - gap - pw, it.y - ph / 2 + dy * t]);
    spots.push([it.x - pw / 2, it.y + gap], [it.x - pw / 2, it.y - gap - ph]);
    let at = spots.map(([x, y]) => ({ x, y, w: pw, h: ph })).find((r) => !hits(r));
    if (!at) at = { x: Math.max(1, Math.min(w - pw - 1, it.x + gap)), y: Math.max(1, Math.min(h - ph - 1, it.y - ph / 2)), w: pw, h: ph };
    taken.push(at);
    g.fillStyle = OV.pill; g.beginPath(); g.roundRect(at.x, at.y, at.w, at.h, 6 * t); g.fill();
    g.fillStyle = it.colour || OV.white; g.textAlign = "left"; g.textBaseline = "middle";
    g.fillText(text, at.x + padX, at.y + ph / 2 + 0.5 * t);
    g.textBaseline = "alphabetic";
  });
}

function ovCard(g, rows, right, left, maxW, t) {
  const pad = 14 * t, m = document.createElement("canvas").getContext("2d");
  const lay = rows.map((r, i) => {
    if (r.divider) return { r, h: 13 * t, w: 0 };
    if (r.comp) {
      const big = i === 0 ? 30 : 26;
      m.font = "700 " + big * t + "px " + OV.head; const cw = m.measureText(r.comp).width;
      m.font = "600 " + (i === 0 ? 19 : 18) * t + "px " + OV.font; const tw = m.measureText(r.text).width;
      return { r, big, h: (i === 0 ? 42 : 36) * t, w: 36 * t + cw + 12 * t + tw };
    }
    m.font = "600 " + (r.size || 16) * t + "px " + OV.font;
    const lw = m.measureText(r.line).width + (r.second ? m.measureText(r.second).width + 8 * t : 0) + (r.end ? m.measureText(r.end).width + 16 * t : 0);
    return { r, h: 24 * t, w: lw };
  });
  const cardW = Math.min(maxW, Math.ceil(Math.max(120 * t, ...lay.map((l) => l.w)) + pad * 2));
  const cardH = Math.ceil(lay.reduce((s, l) => s + l.h, 0) + pad * 1.2);
  if (!g) return { w: cardW, h: cardH };
  const x0 = left ? 0 : right - cardW;
  g.fillStyle = OV.card; g.beginPath(); g.roundRect(x0, 0, cardW, cardH, 12 * t); g.fill();
  let y = pad * 0.55;
  const room = cardW - pad * 2;
  lay.forEach((l, i) => {
    const r = l.r;
    if (r.divider) { g.fillStyle = "rgba(255,255,255,0.13)"; g.fillRect(x0 + pad, y + 6 * t, cardW - pad * 2, 1); y += l.h; return; }
    g.textAlign = "left";
    if (r.comp) {
      const mid = y + l.h / 2;
      ovArrow(g, x0 + pad + 14 * t, mid, r.deg, t, r.arrow);
      let x = x0 + pad + 36 * t;
      g.fillStyle = OV.white; g.font = "700 " + l.big * t + "px " + OV.head; g.textBaseline = "middle";
      g.fillText(r.comp, x, mid + 1 * t); x += g.measureText(r.comp).width + 12 * t;
      g.fillStyle = OV.main; g.font = "600 " + (i === 0 ? 19 : 18) * t + "px " + OV.font;
      g.fillText(ovFit(g, r.text, x0 + cardW - pad - x), x, mid + 1 * t);
      g.textBaseline = "alphabetic";
    } else {
      const base = y + 17 * t;
      g.font = "600 " + (r.size || 16) * t + "px " + OV.font;
      let x = x0 + pad;
      const endW = r.end ? g.measureText(r.end).width + 16 * t : 0;
      g.fillStyle = r.colour || OV.label;
      const first = ovFit(g, r.line, room - endW);
      g.fillText(first, x, base); x += g.measureText(first).width + 8 * t;
      if (r.second) { g.fillStyle = r.secondColour || OV.amber; g.fillText(ovFit(g, r.second, x0 + cardW - pad - endW - x), x, base); }
      if (r.end) { g.fillStyle = OV.label; g.textAlign = "right"; g.fillText(r.end, x0 + cardW - pad, base); g.textAlign = "left"; }
    }
    y += l.h;
  });
  return { w: cardW, h: cardH };
}

function fmZoneOverlay() {
  if (!state.zone || !state.overlay) { post({ type: "overlay", png: null }); return; }
  const src = $("zone-plan"), steps = state.zsteps || [];
  const size = state.sideScale || 1, t = ovScale(size);
  const w = Math.round(470 * size);
  const cardW = Math.min(w, Math.round(470 * Math.max(1, t) * 1.05)), cardX = state.overlayLeft ? 0 : w - cardW;
  const d = state.zone.data || {};
  const unsure = d.matched === false && !d.partial;
  const rows = [];
  if (steps.length) {
    const s = steps[0];
    rows.push({ deg: s.deg, comp: compText(COMPASS_DEG(s.deg)), text: s.text });
  }
  if (unsure && !(typeof g2Poe2 === "function" && g2Poe2())) rows.push({ line: "Not confirmed: the plan may be wrong", colour: OV.amber, size: 15 });
  else if (d.partial) rows.push({ line: "Exact, " + (d.how || "all but Alva's rooms"), colour: OV.label, size: 15 });
  const card = rows.length ? ovCard(null, rows, 0, false, w, t) : { w: 0, h: 0 };
  const bar = card.h;
  const layer = state.zlayer && state.zlayer.pic;
  const guideH = guideOnOverlay(null, 0, 0, cardW, t, true);
  const sh = fmSplitH(t);
  const fitPlan = zonePlanOnScreen && layer ? fmPlanFit(w, Math.round(w * src.height / src.width), sh + bar + (bar ? 6 : 0) + guideH + 10, size) : { w: 0, h: 0 };
  const planH = fitPlan.h, planW = fitPlan.w, planX = state.overlayLeft ? 0 : w - planW;
  if (!bar && !planH && !guideH && !sh) { post({ type: "overlay", png: null }); return; }
  const c = document.createElement("canvas");
  c.width = w; c.height = sh + bar + (bar ? 6 : 0) + guideH + (planH ? planH + 8 : 0);
  const g = c.getContext("2d");
  fmSplitDraw(g, cardX, cardW, t);
  g.translate(0, sh);
  if (bar) ovCard(g, rows, w, !!state.overlayLeft, w, t);
  if (guideH) guideOnOverlay(g, cardX, bar ? bar + 6 : 0, cardW, t, false);
  if (planH) {
    const top = (bar ? bar + 6 : 0) + guideH + (bar || guideH ? 2 : 0);
    const k = planW / src.width;
    const floor = ovFloor(layer, 0, 0, layer.width, layer.height, planW, planH,
      (r, gg, b, a) => a > 70 && r > 44, (r, gg, b, a) => a > 70 && r <= 44, false);
    g.drawImage(floor, planX, top);
    g.save(); g.translate(planX, top);
    g.beginPath(); g.rect(0, 0, planW, planH); g.clip();
    if (fmOv.path.length > 1) ovRoute(g, fmOv.path.map(([x, y]) => [x * k, y * k]), t);
    const taken = [], labels = [], redraw = [];
    const mid = fmOv.mid || [src.width / 2, src.height / 2];
    fmOv.dots.forEach((o) => {
      const x = o.x * k, y = o.y * k;
      if (o.kind === "ring") { redraw.push(() => fmRing(g, x, y, t)); return; }
      if (o.kind === "cp") { taken.push(fmCheckpointIcon(g, x, y, t)); redraw.push(() => fmCheckpointIcon(g, x, y, t)); return; }
      let letter = "", shape = "dot";
      if (o.kind === "wp") letter = "WP";
      else if (o.kind === "mark") shape = "diamond";
      else if (o.kind === "start" || o.kind === "way") shape = "small";
      else letter = compText(COMPASS_DEG(Math.atan2(-(o.y - mid[1]), o.x - mid[0]) * 180 / Math.PI));
      taken.push(ovDot(g, x, y, o.fill, letter, t, shape));
      redraw.push(() => ovDot(g, x, y, o.fill, letter, t, shape));
      if (o.text) labels.push({ x, y, kind: o.kind, text: o.text, colour: o.colour === FM_QUEST ? FM_QUEST : OV.white, r: shape === "small" ? 9 * t : 13 * t });
    });
    if (fmOv.here) {
      const [x, y] = [fmOv.here[0] * k, fmOv.here[1] * k];
      g.fillStyle = "rgba(255,255,255,0.3)"; g.beginPath(); g.arc(x, y, 15 * t, 0, 7); g.fill();
      g.fillStyle = "#FFFFFF"; g.strokeStyle = "#000"; g.lineWidth = 2.5 * t; g.beginPath(); g.arc(x, y, 8 * t, 0, 7); g.fill(); g.stroke();
    }
    fmOvLabels(g, labels, t, planW, planH, taken);
    redraw.forEach((f) => f());
    g.restore();
  }
  post({ type: "overlay", png: c.toDataURL("image/png"), scale: size });
}

function fmMissOverlay() {
  if (!state.overlay) { post({ type: "overlay", png: null }); return; }
  const size = state.sideScale || 1, t = ovScale(size);
  const w = Math.round(470 * size);
  const cardW = Math.min(w, Math.round(470 * Math.max(1, t) * 1.05)), cardX = state.overlayLeft ? 0 : w - cardW;
  const pad = 14 * t;
  const m = document.createElement("canvas").getContext("2d");
  m.font = "700 " + 26 * t + "px " + OV.head;
  const a = m.measureText("No plan for this zone").width;
  m.font = "600 " + 16 * t + "px " + OV.font;
  const b = m.measureText("Its layout is not matched yet").width;
  const hugW = Math.min(w, Math.ceil(Math.max(a, b) + pad * 2)), bar = Math.round(78 * t);
  const guideH = guideOnOverlay(null, 0, 0, cardW, t, true);
  const sh = fmSplitH(t);
  const c = document.createElement("canvas");
  c.width = w; c.height = sh + bar + (guideH ? 6 + guideH : 0);
  const g = c.getContext("2d");
  fmSplitDraw(g, cardX, cardW, t);
  g.translate(0, sh);
  if (guideH) guideOnOverlay(g, cardX, bar + 6, cardW, t, false);
  const x0 = state.overlayLeft ? 0 : w - hugW;
  g.fillStyle = OV.card; g.beginPath(); g.roundRect(x0, 0, hugW, bar, 12 * t); g.fill();
  g.textAlign = "left";
  g.fillStyle = OV.white; g.font = "700 " + 26 * t + "px " + OV.head; g.fillText("No plan for this zone", x0 + pad, 36 * t);
  g.fillStyle = OV.label; g.font = "600 " + 16 * t + "px " + OV.font; g.fillText("Its layout is not matched yet", x0 + pad, 62 * t);
  post({ type: "overlay", png: c.toDataURL("image/png"), scale: size });
}

function fmLabFold(steps) {
  const join = window.t ? t("common.listJoin") : ", ";
  const notes = state.notes || "";
  const cut = notes.indexOf(": ");
  const label = cut > 0 ? notes.slice(0, cut) : (window.t ? t("room.holds.in", { list: "" }).replace(/[:\s]+$/, "") : "In this room");
  const items = cut > 0 ? notes.slice(cut + 2).split(join).map((s) => s.trim()).filter(Boolean) : [];
  steps.filter((s) => s.nowhere && s.thing).forEach((s) => {
    const words = s.short || s.text;
    const m = /^(.+?):\s*(.+)$/.exec(words);
    const name = m ? m[1] : words.replace(/\s+(is\s+)?in this room$/i, "");
    const shown = m ? name + " (" + m[2] + ")" : name;
    const at = items.findIndex((x) => x.toLowerCase() === name.toLowerCase());
    if (at >= 0) items[at] = shown; else if (!items.some((x) => x.toLowerCase().startsWith(name.toLowerCase()))) items.push(shown);
  });
  return { label, list: items.join(" · ") };
}
const fmLabFit = { tier: 0, fits: null, seen: 0, okRoom: null, okShown: false };
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "labchecked") {
      fmLabFit.tier = m.tier; fmLabFit.fits = !!m.fits;
      if (fmLabFit.fits && !fmLabFit.okShown && state.room) { fmLabFit.okShown = true; fmLabFit.okRoom = state.room.seed; }
      if (state.room && state.run && !state.zone && !state.zoneMiss) fmLabOverlay();
    } else if (m.type === "run") {
      const seen = (m.visited || []).length;
      if (!m.tier || m.tier !== fmLabFit.tier || (seen <= 1 && fmLabFit.seen > 1)) { fmLabFit.fits = null; fmLabFit.okShown = false; fmLabFit.okRoom = null; }
      fmLabFit.seen = seen;
    }
  });
}

function fmLabOverlay() {
  const live = state.room && state.run && state.day && state.overlay;
  if (!live) { post({ type: "overlay", png: null }); return; }
  const steps = state.steps || [];
  const src = $("room-plan");
  const size = state.sideScale || 1, t = ovScale(size);
  const w = Math.round(470 * size);
  const rows = [], keyRows = [];
  steps.forEach((s) => {
    if (!s.door && /\bkey\b/i.test(s.say || "")) {
      keyRows.push({ line: s.short || s.text, colour: "#FFD666", second: s.nowhere || s.deg == null ? "" : compText(COMPASS_DEG(s.deg)), secondColour: OV.white, size: 17 });
      return;
    }
    if (s.nowhere) { if (!s.thing) rows.push({ line: s.short || s.text, colour: s.shrine ? OV.warn : OV.main }); return; }
    const text = s.shrine || s.thing ? s.text : window.t(s.hidden ? "room.step.hiddenDoorTo" : "room.step.doorTo", { to: s.text });
    rows.push({ deg: s.deg, comp: compText(COMPASS_DEG(s.deg)), text, arrow: s.shrine ? "#E0342B" : OV.arrow });
  });
  const firstDir = rows.findIndex((r) => r.comp);
  if (firstDir > 0) rows.unshift(rows.splice(firstDir, 1)[0]);
  if (keyRows.length) rows.splice(rows.length && rows[0].comp ? 1 : 0, 0, ...keyRows);
  const fold = fmLabFold(steps);
  const clock = runClockText();
  if (fold.list || clock) {
    if (rows.length) rows.push({ divider: true });
    rows.push({ line: fold.list ? fold.label : "", second: fold.list, end: clock || "" });
  }
  if (fmLabFit.fits !== null && state.run && state.run.tier === fmLabFit.tier) {
    if (!fmLabFit.fits) rows.push({ line: "Doesn't fit today's lab: the plan may be wrong", colour: OV.warn });
    else if (fmLabFit.okRoom != null && state.room && state.room.seed === fmLabFit.okRoom) rows.push({ line: "Fits today's lab", colour: "#46D26E" });
  }
  if (!rows.length && !state.overlayGuide) { post({ type: "overlay", png: null }); return; }
  const card = rows.length ? ovCard(null, rows, 0, false, w, t) : { w: 0, h: 0 };
  const bar = card.h;
  const crop = 40;
  const fitPlan = state.overlayGuide ? fmPlanFit(w, Math.round(w * (src.height - crop) / src.width), bar + 8, size) : { w: 0, h: 0 };
  const guideH = fitPlan.h, guideW = fitPlan.w, guideX = state.overlayLeft ? 0 : w - guideW;
  if (!rows.length && !guideH) { post({ type: "overlay", png: null }); return; }
  const c = document.createElement("canvas");
  c.width = w; c.height = bar + (guideH ? guideH + 8 : 0);
  const g = c.getContext("2d");
  if (bar) ovCard(g, rows, w, !!state.overlayLeft, w, t);
  if (guideH) {
    const top = bar ? bar + 8 : 0;
    const k = guideW / src.width;
    const floor = ovFloor(src, 0, 0, src.width, src.height - crop, guideW, guideH,
      (r, gg, b) => b > r + 14 && b > gg && b < 175 && r < 115 && b > 40, null, true);
    g.drawImage(floor, guideX, top);
    g.save(); g.translate(guideX, top);
    g.beginPath(); g.rect(0, 0, guideW, guideH); g.clip();
    const route = state.planRoute;
    if (route && route.pts && route.pts.length > 1) ovRoute(g, route.pts.map((p) => (p ? [p[0] * k, p[1] * k] : null)), t, route.shrine ? "#FF6A5E" : OV.route);
    const youAt = typeof roomHere === "function" && state.room && roomHere(state.room) && route && route.pts && route.pts[0];
    const drawYou = () => {
      if (!youAt) return;
      const [x, y] = [youAt[0] * k, youAt[1] * k];
      g.fillStyle = "rgba(255,255,255,0.3)"; g.beginPath(); g.arc(x, y, 15 * t, 0, 7); g.fill();
      g.fillStyle = "#FFFFFF"; g.strokeStyle = "#000"; g.lineWidth = 2.5 * t; g.beginPath(); g.arc(x, y, 8 * t, 0, 7); g.fill(); g.stroke();
    };
    const taken = [], labels = [], redraw = [];
    const used = new Set();
    const near = (a, b) => Math.abs(a - b) < 0.6;
    const labelFor = (fits) => { const i = (state.labels || []).findIndex((l, j) => !used.has(j) && fits(l)); if (i < 0) return null; used.add(i); return state.labels[i]; };
    (state.marks || []).forEach((mk) => {
      const x = mk.x * k, y = mk.y * k;
      taken.push(ovDot(g, x, y, mk.fill, mk.text, t));
      redraw.push(() => ovDot(g, x, y, mk.fill, mk.text, t));
      const l = labelFor((l) => near(l.y, mk.y + 6) && (near(l.left, mk.x + 27) || near(l.left, mk.x - 27 - l.w)));
      if (l) labels.push({ x, y, text: l.text, colour: OV.white });
    });
    (state.planDots || []).forEach((o) => {
      const x = o.x * k, y = o.y * k;
      const draw = () => {
        g.save(); g.globalAlpha = o.shrine && o.used ? 0.45 : 1;
        const r = o.shrine ? ovDot(g, x, y, "#E0342B", "", t, "diamond") : ovDot(g, x, y, o.colour, o.letter, t, o.letter ? "dot" : "small");
        g.restore();
        return r;
      };
      taken.push(draw()); redraw.push(draw);
      const l = labelFor((l) => (near(l.y, o.y + 28) || near(l.y, o.y + 32)) && near(l.left + l.w / 2, o.x));
      if (l) labels.push({ x, y, text: l.text, colour: o.shrine ? OV.warn : OV.white, r: o.letter ? 13 * t : 10 * t });
    });
    (state.labels || []).forEach((l, j) => { if (!used.has(j)) labels.push({ x: (l.left + l.w / 2) * k, y: (l.y - 6) * k, text: l.text, colour: OV.white, r: 0 }); });
    ovLabels(g, labels, t, guideW, guideH, taken);
    redraw.forEach((f) => f());
    drawYou();
    g.restore();
  }
  post({ type: "overlay", png: c.toDataURL("image/png"), scale: size });
}

function fmChipShort(m) {
  const words = { "chip-live": [m.online ? "Connected" : "Offline", m.online ? "Connected" : "Offline"], "chip-game": ["Game", m.game ? "Game running" : "Game not running"], "chip-log": ["Log", m.log ? "Game log found" : "Game log not found"] };
  Object.keys(words).forEach((id) => {
    const chip = $(id);
    if (!chip) return;
    const full = chip.querySelector("span:last-child");
    if (!full) return;
    full.classList.add("fm-chip-full");
    let short = chip.querySelector(".fm-chip-short");
    if (!short) { short = h("span", "fm-chip-short"); chip.insertBefore(short, full); }
    short.textContent = words[id][0];
    chip.title = words[id][1];
  });
}
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => { if (e.data && e.data.type === "state") fmChipShort(e.data); });
}

const fmPortrait = () => window.matchMedia("(max-aspect-ratio: 9/10)").matches;
function fmPlanHeight(c, bw, bh) {
  if (!fmPortrait() || !(bw > 0) || !(bh > 0)) return 820;
  const m = Math.round(c.width * fmPlanMargin());
  const want = Math.round((c.width - 2 * m) * bh / bw + 2 * m);
  const box = c.getBoundingClientRect(), content = c.closest(".content");
  let most = 2200;
  if (box.width > 0 && content) {
    const guideOn = $("guide-card") && !$("guide-card").classList.contains("hidden");
    const room = content.getBoundingClientRect().bottom - box.top - 96 - (guideOn ? 250 : 0);
    most = Math.round(Math.max(240, room) * c.width / box.width);
  }
  return Math.max(420, Math.min(want, most));
}
let fmShapeWas = null, fmResizeTimer = 0;
window.addEventListener("resize", () => {
  clearTimeout(fmResizeTimer);
  fmResizeTimer = setTimeout(() => {
    const now = fmPortrait();
    if (!now && fmShapeWas === now) return;
    fmShapeWas = now;
    if (state.zone) { drawZone(); sendOverlay(); }
  }, 150);
});

function fmFoldArrow() {
  const b = $("side-fold");
  if (!b) return;
  const open = fmPortrait() ? document.body.classList.contains("fm-rail-open") : !document.body.classList.contains("side-min");
  b.textContent = open ? "‹" : "›";
  const tip = open ? "nav.fold" : "nav.unfold", tr = typeof t === "function" ? t(tip) : "";
  b.title = tr && tr !== tip ? tr : (open ? "Fold the menu" : "Open the menu");
  b.setAttribute("aria-label", b.title);
  b.setAttribute("aria-expanded", open ? "true" : "false");
}
function fmRailOpen(open) {
  document.body.classList.toggle("fm-rail-open", open);
  try { localStorage.setItem("fmRailOpen", open ? "1" : "0"); } catch (e) {  }
  fmFoldArrow();
}
document.addEventListener("click", (e) => {
  if (!fmPortrait() || !(e.target instanceof Element)) return;
  const open = document.body.classList.contains("fm-rail-open");
  if (e.target.closest("#side-fold")) {
    e.stopImmediatePropagation(); e.preventDefault();
    fmRailOpen(!open);
  } else if (open && (e.target.closest(".side .nav") || !e.target.closest(".side"))) {
    fmRailOpen(false);
  }
}, true);
try { if (localStorage.getItem("fmRailOpen") === "1") document.body.classList.add("fm-rail-open"); } catch (e) {  }
window.matchMedia("(max-aspect-ratio: 9/10)").addEventListener("change", fmFoldArrow);
window.addEventListener("resize", fmFoldArrow);
fmFoldArrow();

const FM_DOT_R = { exit: 13, way: 10, mark: 12, wp: 12, cp: 7, start: 9, ring: 16 };
const FM_LABEL_ORDER = { exit: 0, wp: 1, mark: 2 };
const FM_LABEL_FAR = { exit: 1, start: 1, way: 1 };
function fmPlaceLabels(items, boxes, W, H, ph, t, lines) {
  const placed = [];
  let shun = lines && lines.length ? lines : null;
  const away = (b, x, y) => Math.hypot(Math.max(b.x - x, 0, x - b.x - b.w), Math.max(b.y - y, 0, y - b.y - b.h));
  const clear = (b, it, lead) => {
    if (b.x < 1 || b.y < 1 || b.x + b.w > W - 1 || b.y + b.h > H - 1) return false;
    const mine = (m) => Math.hypot(m.x + m.w / 2 - it.x, m.y + m.h / 2 - it.y) < 3 * t;
    if (boxes.some((m) => !mine(m) && b.x < m.x + m.w + 4 * t && m.x - 4 * t < b.x + b.w && b.y < m.y + m.h + 4 * t && m.y - 4 * t < b.y + b.h)) return false;
    if (placed.some((p) => b.x < p.x + p.w + 3 * t && p.x - 3 * t < b.x + b.w && b.y < p.y + p.h + 3 * t && p.y - 3 * t < b.y + b.h)) return false;
    if (shun && shun.some((m) => b.x < m.x + m.w && m.x < b.x + b.w && b.y < m.y + m.h && m.y < b.y + b.h)) return false;
    const own = away(b, it.x, it.y);
    return !boxes.some((m) => {
      const mx = m.x + m.w / 2, my = m.y + m.h / 2;
      if (mine(m)) return false;
      const other = Math.max(0, away(b, mx, my) - m.w / 2);
      return lead ? other < 20 * t : other < 10 * t || other < own - it.r;
    });
  };
  const spotsFor = (it) => {
    const gap = it.r + 6 * t, d = gap * 0.72, pw = it.w;
    return [[it.x + gap, it.y - ph / 2, 1, 0], [it.x - gap - pw, it.y - ph / 2, -1, 0], [it.x + d, it.y - d - ph, 0.7, -0.7], [it.x + d, it.y + d, 0.7, 0.7],
      [it.x - pw / 2, it.y - gap - ph, 0, -1], [it.x - pw / 2, it.y + gap, 0, 1], [it.x - d - pw, it.y - d - ph, -0.7, -0.7], [it.x - d - pw, it.y + d, -0.7, 0.7]];
  };
  const put = (it, far) => {
    if (shun) { const keep = shun; const ok = put1(it, far); if (ok) return true; shun = null; const ok2 = put1(it, far); shun = keep; return ok2; }
    return put1(it, far);
  };
  const put1 = (it, far) => {
    const spots = spotsFor(it);
    for (let s = 0; s <= (far ? 60 : 0); s += 6) {
      const hit = spots.map(([x, y, dx, dy]) => ({ x: x + dx * s * t, y: y + dy * s * t, w: it.w, h: ph })).find((b) => clear(b, it, s > 0));
      if (hit) { hit.it = it; hit.lead = s > 0; placed.push(hit); return true; }
    }
    return false;
  };
  const rank = (k) => (k in FM_LABEL_ORDER ? FM_LABEL_ORDER[k] : 3);
  const order = items.map((it, i) => [it, i]).sort((a, b) => rank(a[0].kind) - rank(b[0].kind) || a[1] - b[1]).map(([it]) => it);
  const firm = order.filter((it) => FM_LABEL_FAR[it.kind]), finds = order.filter((it) => !FM_LABEL_FAR[it.kind]);
  firm.filter((it) => !put(it, false)).forEach((it) => put(it, true));
  finds.forEach((it) => put(it, false));
  return placed;
}
function fmLeader(g, p, t) {
  const cx = Math.max(p.x, Math.min(p.it.x, p.x + p.w)), cy = Math.max(p.y, Math.min(p.it.y, p.y + p.h));
  const dx = cx - p.it.x, dy = cy - p.it.y, len = Math.hypot(dx, dy) || 1;
  g.strokeStyle = "rgba(255,255,255,0.55)"; g.lineWidth = 1;
  g.beginPath(); g.moveTo(p.it.x + dx / len * p.it.r, p.it.y + dy / len * p.it.r); g.lineTo(cx, cy); g.stroke();
  g.fillStyle = "rgba(255,255,255,0.55)"; g.beginPath(); g.arc(cx, cy, 1.5 * t, 0, 7); g.fill();
}
function fmPlanMargin() { return 0.04; }
function fmDotBoxes(k) {
  return fmOv.dots.map((o) => { const r = (FM_DOT_R[o.kind] || 10) * k; return { x: o.x * k - r, y: o.y * k - r, w: 2 * r, h: 2 * r }; });
}
function fmZoneLabels(g, W, H) {
  g.font = "500 17px " + OV.font;
  const items = fmOv.dots.filter((o) => o.text && o.kind !== "start" && !/^(In from |Back where you left|In by waypoint|Start$)/.test(o.text)).map((o) => ({ o, x: o.x, y: o.y, r: FM_DOT_R[o.kind] || 10, kind: o.kind, text: o.text,
    colour: o.colour || (o.kind === "mark" || o.kind === "wp" ? "#D4F7FC" : "#F2F4F7"), w: g.measureText(o.text).width + 8 }));
  fmOv.boxes = [];
  fmPlaceLabels(items, fmDotBoxes(1), W, H, 23, 1).forEach((p) => {
    fmOv.boxes.push({ x: p.x, y: p.y, w: p.w, h: 23, o: p.it.o });
    if (p.lead) fmLeader(g, p, 1);
    label(g, p.it.text, p.x + 4, p.y + 17, p.it.colour, "left", W);
  });
}
function fmOvLabels(g, items, t, w, h, taken) {
  const font = "600 " + 16 * t + "px " + OV.font, padX = 7 * t, ph = 24 * t;
  g.font = font;
  items.forEach((it) => { it.shown = ovFit(g, it.text, Math.max(60 * t, w * 0.6)); it.w = g.measureText(it.shown).width + padX * 2; it.r = it.r || 13 * t; });
  fmPlaceLabels(items, taken, w, h, ph, t).forEach((p) => {
    if (p.lead) fmLeader(g, p, t);
    g.font = font;
    g.fillStyle = OV.pill; g.beginPath(); g.roundRect(p.x, p.y, p.w, p.h, 6 * t); g.fill();
    g.fillStyle = p.it.colour || OV.white; g.textAlign = "left"; g.textBaseline = "middle";
    g.fillText(p.it.shown, p.x + padX, p.y + ph / 2 + 0.5 * t);
    g.textBaseline = "alphabetic";
  });
}
function fmSpreadExits(list, T, gap) {
  const at = new Map(list.map((e) => [e, T(e.x, e.y)]));
  for (let i = 0; i < list.length; i++) for (let j = i + 1; j < list.length; j++) {
    const a = at.get(list[i]), b = at.get(list[j]);
    const dx = b[0] - a[0], dy = b[1] - a[1], d = Math.hypot(dx, dy);
    if (d >= gap) continue;
    const ux = d < 0.5 ? 1 : dx / d, uy = d < 0.5 ? 0 : dy / d, push = (gap - d) / 2;
    at.set(list[i], [a[0] - ux * push, a[1] - uy * push]);
    at.set(list[j], [b[0] + ux * push, b[1] + uy * push]);
  }
  return at;
}

function fmRing(g, x, y, t) {
  g.strokeStyle = "#FFEB5A"; g.lineWidth = 3 * t;
  g.beginPath(); g.arc(x, y, 14 * t, 0, 7); g.stroke();
}
function fmFindGroup(name, list) {
  if (typeof g3dGrey === "function") { const open = list.filter((m) => !g3dGrey(m)); if (open.length) list = open; }
  const go = typeof g2Poe2 === "function" && g2Poe2(), aim = go && state.zgo && state.zgo.key === zoneKey() ? list.findIndex((m) => m.n === state.zgo.n && m.x === state.zgo.x && m.y === state.zgo.y) : -1;
  const lit = go ? aim >= 0 : !!(state.fmLit && state.fmLit.key === zoneKey() && state.fmLit.name === name);
  const many = typeof g2Poe2 === "function" && g2Poe2() ? name : /s$/i.test(name) ? name : name + "s";
  const chip = h("button", "exit-chip find" + (lit ? " on" : ""), ((typeof g2Poe2 === "function" && g2Poe2()) ? many : many + " · " + list.length));
  chip.addEventListener("click", () => {
    if (go) {
      const s = state.zstart || [0, 0], by = list.slice().sort((a, b) => Math.hypot(a.x - s[0], a.y - s[1]) - Math.hypot(b.x - s[0], b.y - s[1]));
      const m = by[(aim >= 0 ? by.indexOf(list[aim]) + 1 : 0) % by.length];
      state.fmLit = { key: zoneKey(), name };
      g2Go({ kind: "mark", n: m.n, x: m.x, y: m.y, name: m.toName, group: true }, "Find button");
      return;
    }
    state.fmLit = lit ? null : { key: zoneKey(), name };
    drawZone(); sendOverlay();
  });
  return chip;
}

(function fmRoomView() {
  const sw = $("view-switch");
  if (!sw) return;
  const blur = sw.querySelector('.mode[data-view="blur"]');
  if (blur) blur.remove();
  if (view === "blur") { view = "exact"; try { localStorage.setItem("labmate-view", "exact"); } catch (e) {  } }
  showView();
  const rv = { seed: null, manual: null, askOn: true, sharing: true };
  const exactBtn = sw.querySelector('.mode[data-view="exact"]');
  const canExact = () => rv.sharing && !!state.exactThere;
  const okExact = (seed) => { const d = state.exact[seed]; return !!(d && !d.failed); };
  const setView = (v) => {
    if (view === v) return false;
    view = v; showView();
    state.exactRooms = v !== "guide" && canExact();
    return true;
  };
  const sharingIs = (on) => {
    rv.sharing = on;
    if (exactBtn) exactBtn.classList.toggle("hidden", !on);
    if (!on && setView("guide")) drawRoom();
  };
  sw.querySelectorAll(".mode").forEach((b) => b.addEventListener("click", () => { rv.manual = state.room ? state.room.seed : null; }));
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "fmstate") {
      sharingIs(!!m.joined);
    } else if (m.type === "room" && m.data && m.data.seed !== rv.seed) {
      rv.seed = m.data.seed; rv.manual = null;
      if (!canExact()) return;
      const v = okExact(rv.seed) ? "exact" : "guide";
      if (v === "guide" && !rv.askOn) { rv.askOn = true; post({ type: "setting", name: "exactRooms", value: true }); }
      if (setView(v)) drawRoom();
    } else if (m.type === "exact") {
      if (!state.room || m.seed !== state.room.seed || rv.manual === state.room.seed || !canExact()) return;
      if (okExact(m.seed) && setView("exact")) drawRoom();
    } else if (m.type === "state") {
      rv.askOn = !!m.exactRooms;
      if (!rv.sharing && view !== "guide") { view = "guide"; showView(); }
      const want = view !== "guide" && canExact();
      if (state.exactRooms !== want) { state.exactRooms = want; drawRoom(); }
    }
  });
})();

const fmFirst = { st: null, game: false, seen: (() => { try { return localStorage.getItem("fmFirstPlan") === "1"; } catch (e) { return false; } })() };
const fmGameOff = () => fmFirst.told && !fmFirst.game && /^At character select/.test(state.zoneIdle || "");
function fmIdleWords() {
  if (fmFirst.st && fmFirst.st.unofficial) return fmFirst.st.unofficial;
  return fmGameOff() ? "Start Path of Exile" + (typeof fmGame !== "undefined" && fmGame === "poe2" ? " 2" : "") + ". The zone plan appears when you enter a zone" : state.zoneIdle || "Waiting for a zone";
}
function fmFirstRun() {
  const idle = $("zone-idle");
  if (!idle) return;
  let box = $("fm-first");
  if (!box) { box = h("div", "fm-first hidden"); box.id = "fm-first"; idle.after(box); }
  if (state.zone && !fmFirst.seen) {
    fmFirst.seen = true;
    try { localStorage.setItem("fmFirstPlan", "1"); } catch (e) {  }
  }
  const st = fmFirst.st, signed = !!(st && st.joined);
  const plainIdle = !state.zoneIdle || fmGameOff() || /^(Sign in with Discord|Connecting to our server)/.test(state.zoneIdle);
  const show = !state.zone && !fmFirst.seen && !!st && !st.unofficial && (!signed || plainIdle);
  box.classList.toggle("hidden", !show);
  if (!state.zone) idle.classList.toggle("hidden", show);
  if (!show) return;
  const step = !signed ? 0 : fmFirst.game ? 2 : 1;
  const titles = ["Connecting to our server", "Start Path of Exile", "Enter any zone and its plan appears here"];
  const notes = ["", "Keep this window open while you play", "It also shows at the top right of your game screen. Hold Alt in the game to move it"];
  box.textContent = "";
  const steps = h("div", "fm-first-steps");
  ["Start Path of Exile", "Enter any zone"].forEach((label, i) => {
    if (i) steps.append(h("span", "fm-first-sep"));
    const pill = h("span", "fm-first-step" + (i + 1 < step ? " done" : i + 1 === step ? " now" : ""));
    pill.append(h("i", "", i + 1 < step ? "✓" : String(i + 1)), document.createTextNode(label));
    steps.append(pill);
  });
  box.append(h("div", "fm-first-title", titles[step]), steps);
  if (notes[step]) box.append(h("div", "fm-first-note", notes[step]));
}
function fmStateWords(m) {
  const names = { "chip-live": ["Connected", "Offline", m.online], "chip-game": ["Game running", "Game not running", m.game], "chip-log": ["Game log found", "Game log not found", m.log] };
  Object.keys(names).forEach((id) => {
    const words = $(id) && $(id).querySelector("span:last-child");
    if (words) words.textContent = names[id][names[id][2] ? 0 : 1];
  });
  fmKeyWords();
  const checks = $("welcome-checks"), ok = $("fm-setup-ok"), sub = $("fm-setup-sub");
  if (checks && ok) {
    const shown = (m.checks || []).filter((c) => c.state !== "ok" || ["game", "log", "lab", "window"].includes(c.id));
    const allOk = shown.length > 0 && shown.every((c) => c.state === "ok");
    checks.classList.toggle("hidden", allOk);
    if (sub) sub.classList.toggle("hidden", allOk);
    ok.classList.toggle("hidden", !allOk);
    if (allOk) {
      const bits = [];
      shown.forEach((c) => {
        if (c.id === "game") bits.push("game found");
        else if (c.id === "log") bits.push("log found");
        else if (c.id === "window") bits.push(String(c.pageText || c.text || "").split(",")[0].toLowerCase());
      });
      ok.textContent = "";
      ok.append(h("span", "check-mark", "✓"), h("span", "", "Setup looks good"), h("span", "m", bits.filter(Boolean).map((b) => "· " + b).join(" ")));
    }
  }
  fmFirst.game = !!m.game; fmFirst.told = true;
  if (!state.zone && $("zone-idle")) $("zone-idle").textContent = fmIdleWords();
  fmFirstRun();
}
function fmKeyWords() {
  const sel = document.querySelector("select.fate-key"), opt = sel && sel.options[sel.selectedIndex];
  const ctrl = !sel || /^[LR]?ControlKey$/.test(sel.value);
  const word = ctrl ? "Ctrl" : String(opt ? opt.textContent : sel.value);
  document.querySelectorAll(".fm-key").forEach((e) => { e.textContent = word; });
  const english = (key) => !window.I18N || !I18N.en || t(key) === I18N.en[key];
  const note = document.querySelector('[data-i18n="page.check.fate_cards.note"]');
  if (note && english(note.dataset.i18n)) note.textContent = "At a Fate cauldron, press the Fate Cards key (" + word + ") once over the cards. The best one gets a gold frame";
  else if (note && !ctrl) note.textContent = t(note.dataset.i18n).replace(/(Ctrl|Strg)/g, () => word);
  const lead = document.querySelector('#page-fates [data-i18n-html="page.fates.lead"]');
  if (lead && english(lead.dataset.i18nHtml)) {
    const first = lead.firstChild;
    const words = "Press the Fate Cards key (" + word + ") at a Fate cauldron and First Mate frames the card worth taking. It looks at the game once each time you press it";
    if (first && first.nodeType === 3) first.nodeValue = words; else lead.prepend(document.createTextNode(words));
  }
  const loot = document.querySelector('[data-i18n="page.about.loot_from_fate_bosses.note"]');
  if (loot && english(loot.dataset.i18n)) loot.textContent = t(loot.dataset.i18n).replace("press the Fate key", "press the Fate Cards key (" + word + ")");
}
(function () {
  const sel = document.querySelector("select.fate-key");
  if (sel) sel.addEventListener("change", fmKeyWords);
})();
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => { if (e.data && e.data.type === "state") fmStateWords(e.data); });
}

(function addZonePage() {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-zone";
  page.innerHTML =
    '<div class="page-head"><div><div class="eyebrow">Zones</div><h1 id="zone-name">Current zone</h1>' +
    '<p class="lead" id="zone-lead">Campaign zones and maps. The plan appears when you enter a zone</p></div><div class="zone-match hidden" id="zone-match"></div></div>' +
    '<div class="panel notes-panel hidden" id="map-notes"></div>' +
    '<div class="panel sm-panel"><div class="panel-title"><span id="zone-title">Zone plan</span><span class="sm-sub" id="zone-sub"></span></div>' +
    '<div class="exit-chips hidden" id="zone-exits"></div><div class="step-card hidden" id="zone-step"></div>' +
    '<div class="sm-idle" id="zone-idle">Waiting for a zone</div>' +
    '<canvas class="sm-plan hidden" id="zone-plan" width="1100" height="820"></canvas>' +
    '<div class="map-legend hidden" id="zone-legend"><span><b class="sw sw-in"></b> Where you came in</span><span><b class="sw sw-next"></b> Route and chosen exit</span>' +
    '<span><b class="sw sw-door"></b> Other exit</span><span><b class="sw sw-hidden"></b> Way to another part</span></div>' +
    '<div class="zone-flags hidden" id="zone-flags"></div></div>';
  $("page-map").after(page);
  const button = h("button", "nav");
  button.dataset.page = "zone"; button.title = "Zones";
  button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M2 3.500l4-1.500 4 1.500 4-1.500v10.500l-4 1.500-4-1.500-4 1.500z"/><path d="M6 2v10.500M10 3.500v10.500"/></svg>';
  button.append(h("span", "", "Zones"));
  button.addEventListener("click", () => showPage("zone", "Lab", "Zones"));
  const first = document.querySelector("#nav .group");
  if (first) {
    const label = first.querySelector(".group-label");
    if (label) label.remove();
    first.prepend(button);
  }
})();

(function addZoneFlags() {
  const row = $("zone-flags");
  const kinds = [["exit", "Wrong Exit"], ["layout", "Wrong Layout"], ["dot", "Wrong Marker"], ["other", "Other"]];
  const input = h("input", "zone-flag-words hidden");
  input.type = "text"; input.maxLength = 300; input.placeholder = "What's off";
  const send = (kind, button, words) => {
    const z = state.zone;
    if (!z || !z.data) return;
    let map = "";
    try { map = $("zone-plan").toDataURL("image/png"); } catch (e) { map = ""; }
    const d = z.data;
    post({
      type: "problemflag", kind, words: words || "", map,
      shown: { area: d.area, name: d.name || "", seed: z.seed, from: z.from || "", matched: !!d.matched, partial: !!d.partial, engine: d.engine || "", how: d.how || "",
        pos: state.pos && state.posSeed === state.trackSeed ? state.pos : null, cameIn: state.zcame || null },
    });
    const label = button.dataset.label;
    button.textContent = "✓ Sent"; button.classList.add("sent");
    clearTimeout(button.sentTimer);
    button.sentTimer = setTimeout(() => { button.textContent = label; button.classList.remove("sent"); }, 3000);
  };
  kinds.forEach(([kind, label]) => {
    const b = h("button", "exit-chip zone-flag", label);
    b.type = "button"; b.dataset.label = label;
    b.addEventListener("click", () => {
      if (kind !== "other") { send(kind, b, ""); return; }
      const open = input.classList.toggle("hidden") === false;
      if (open) { input.value = ""; input.focus(); }
    });
    if (kind === "other") input.addEventListener("keydown", (e) => {
      if (e.key === "Enter") { e.preventDefault(); const words = input.value.trim(); input.classList.add("hidden"); send("other", b, words); }
      else if (e.key === "Escape") input.classList.add("hidden");
    });
    if (kind === "dot") { const sync = () => b.classList.toggle("hidden", document.body.classList.contains("fm-poe2")); sync(); setInterval(sync, 1000); }
    row.append(b);
  });
  row.append(input);
})();

const labShowPage = showPage;
showPage = function (id, section, name) {
  if (section === "League") section = "Mechanics";
  labShowPage(id, id === "zone" || id === "map" ? "First Mate" : section, name);
  document.querySelectorAll('.mode-switch[aria-label="Route"]').forEach((e) => { if (!e.closest("#page-settings")) e.classList.toggle("hidden", id !== "map"); });
};

let zonePlanOnScreen = true;
try { zonePlanOnScreen = localStorage.getItem("fm-zoneplan") !== "off"; } catch (e) { zonePlanOnScreen = true; }
(function splitSettings() {
  const page = $("page-settings");
  if (!page) return;
  const firstPanel = page.querySelector(".panel");
  if (!firstPanel) return;
  const head = (text) => { const e = h("div", "eyebrow", text); e.style.margin = "18px 0 8px"; return e; };
  const zones = h("div", "panel");
  zones.append(h("div", "panel-title", "Zones"));
  const row = h("label", "row");
  const text = h("span", "row-text");
  text.append(h("span", "row-label", "Zone plan on the game screen"), h("span", "row-note", "Shows the plan of the zone under the next step. Off, only the next step shows"));
  const box = h("input", "toggle");
  box.type = "checkbox"; box.id = "set-zoneplan"; box.checked = zonePlanOnScreen;
  box.addEventListener("change", () => {
    zonePlanOnScreen = box.checked;
    try { localStorage.setItem("fm-zoneplan", zonePlanOnScreen ? "on" : "off"); } catch (e) {  }
    sendOverlay();
  });
  row.append(text, box);
  zones.append(row);
  firstPanel.before(head("Zones"), zones, head("Lab"));
})();

const lastPlaces = {};
function markName(name, area) {
  if (/^MapWorlds/.test(area || "") && /lab(yrinth)? trial|^special room/i.test(name || "")) return "Trial or Eagon room";
  if (/^incursion room/i.test(name || "")) return "Alva room";
  return String(name || "").replace(/^(Shrine)\s*\d+.*$/i, "$1");
}
let trialsDone = {};
try { trialsDone = JSON.parse(localStorage.getItem("trialsDone") || "{}"); } catch (e) { trialsDone = {}; }
const keepTrials = () => { try { localStorage.setItem("trialsDone", JSON.stringify(trialsDone)); } catch (err) {  } };
let routeMemo = {}, runSeen = {};
try { routeMemo = JSON.parse(localStorage.getItem("routeMemo") || "{}"); runSeen = JSON.parse(localStorage.getItem("runSeen") || "{}"); } catch (e) { routeMemo = {}; runSeen = {}; }
const keepRoute = () => { try { localStorage.setItem("routeMemo", JSON.stringify(routeMemo)); localStorage.setItem("runSeen", JSON.stringify(runSeen)); } catch (err) {  } };
const routeNote = (from, area) => {
  if (!area) return;
  if (area === "1_1_1") runSeen = {};
  if (!runSeen[area] && from && from !== area) {
    const list = routeMemo[from] || (routeMemo[from] = []);
    if (!list.includes(area)) list.push(area);
  }
  runSeen[area] = 1;
  keepRoute();
};
const routeStart = document.createElement("script");
routeStart.src = "extra/route-memo.js";
let routeReady = false;
const guideCatchUp = () => { if (typeof guide !== "undefined" && guide.pending && guide.steps.length && routeReady) { const a = guide.pending; guide.pending = null; guideArea(a); drawGuide(); if (state.zone) drawZone(); sendOverlay(); } };
routeStart.onerror = () => { routeReady = true; guideCatchUp(); };
routeStart.onload = () => {
  const j = window.routeMemoStart;
  routeReady = true;
  if (!j || localStorage.getItem("routeMemoFrom") === j.made) { guideCatchUp(); return; }
  for (const [from, list] of Object.entries(j.memo || {})) {
    const mine = routeMemo[from] || (routeMemo[from] = []);
    list.forEach((a) => { if (!mine.includes(a)) mine.push(a); });
  }
  (j.seen || []).forEach((a) => { runSeen[a] = 1; });
  keepRoute();
  try { localStorage.setItem("routeMemoFrom", j.made); } catch (err) {  }
  guideCatchUp();
  if (state.zone) { drawZone(); sendOverlay(); }
};
document.head.append(routeStart);
let zonePicks = {};
try { zonePicks = JSON.parse(localStorage.getItem("zonePicks") || "{}"); } catch (e) { zonePicks = {}; }
const zoneKey = () => (state.zone ? "z" + state.zone.seed : null);

const ZONE_FIXED = {};
function zoneCustom(d) {
  if (!d || d.fixedDone) return;
  d.fixedDone = true;
  if (typeof g2Riverbank === "function") { try { g2Riverbank(d); } catch (e) {  } }
  (d.marks || []).forEach((m) => {
    if (!/^Strongbox/.test(m.name || "")) return;
    const piece = (d.pieces || []).find((q) => Math.hypot(q.x - m.x, q.y - m.y) < 30 && /Chest/.test(q.name || ""));
    if (piece && /TrialHiddenChest/.test(piece.name)) m.name = "Hidden chest (find the switch)";
    else if (piece && /QuestChests/.test(piece.name)) m.name = "Quest chest";
  });
  const fixed = ZONE_FIXED[d.area];
  if (!fixed) return;
  if (!d.matched && !d.partial) d.fixedNote = fixed.note;
  const near = (e, k) => Math.hypot(e.x - k.at[0], e.y - k.at[1]) < 90;
  const kept = (d.exits || []).filter((e) => e.kind === "Entrance" || !fixed.doors.some((k) => near(e, k)));
  d.exits = kept.concat(fixed.doors.map((k, i) => ({ kind: "Teleport", n: 200 + i, on: true, to: "", toName: "", words: k.words, x: k.at[0], y: k.at[1], leads: k.to })));
  d.marks = d.marks || [];
  const first = (t) => String(t || "").toLowerCase().replace(/^the /, "").split(/[ ,]/)[0];
  fixed.marks.forEach(([name, x, y], i) => { if (!d.marks.some((m) => first(m.name) === first(name))) d.marks.push({ n: 900 + i, name, kind: "quest", x, y }); });
}
function zoneLinkWay(d, fl, parts, from, goal) {
  const doors = (d.exits || []).filter((e) => e.leads);
  if (!doors.length || !from || !goal) return null;
  const partOf = (p) => {
    const fx = Math.round(p[0] / fl.step), fy = Math.round(p[1] / fl.step);
    for (let r = 0; r < 25; r++) for (let y = fy - r; y <= fy + r; y++) for (let x = fx - r; x <= fx + r; x++) if (fl.at(x, y)) return parts.lab[y * fl.w + x];
    return 0;
  };
  const a = partOf(from), b = partOf(goal);
  if (!a || !b || a === b) return null;
  const edges = doors.map((e) => ({ e, f: partOf([e.x, e.y]), t: partOf(e.leads) })).filter((k) => k.f && k.t && k.f !== k.t);
  const first = {}, seen = new Set([a]), queue = [a];
  for (let q = 0; q < queue.length; q++) {
    const at = queue[q];
    for (const k of edges) if (k.f === at && !seen.has(k.t)) { seen.add(k.t); first[k.t] = first[at] || k.e; queue.push(k.t); }
  }
  return first[b] || null;
}

function zoneFloor(d) {
  if (d.fl) return d.fl;
  const raw = atob(d.floor);
  const bits = new Uint8Array(raw.length);
  for (let i = 0; i < raw.length; i++) bits[i] = raw.charCodeAt(i);
  const at = (x, y) => x >= 0 && y >= 0 && x < d.bw && y < d.bh && ((bits[(y * d.bw + x) >> 3] >> ((y * d.bw + x) & 7)) & 1) === 1;
  d.fl = { at, w: d.bw, h: d.bh, step: d.step, real: typeof g2Poe2 === "function" && g2Poe2() };
  if (d.road && d.fl.real) {
    const rr = atob(d.road);
    if (rr.length === raw.length) d.fl.road = (x, y) => x >= 0 && y >= 0 && x < d.bw && y < d.bh && ((rr.charCodeAt((y * d.bw + x) >> 3) >> ((y * d.bw + x) & 7)) & 1) === 1;
  }
  return d.fl;
}

function zoneField(fl, goal, key) {
  if (!state.zfield) state.zfield = {};
  if (state.zfield[key]) return state.zfield[key];
  if (fl.road) fl = { at: fl.road, w: fl.w, h: fl.h, step: fl.step, real: true };
  const next = new Int32Array(fl.w * fl.h).fill(-2);
  const snap = (p) => {
    const x = Math.round(p[0] / fl.step), y = Math.round(p[1] / fl.step);
    for (let r = 0; r < 60; r++) for (let yy = y - r; yy <= y + r; yy++) for (let xx = x - r; xx <= x + r; xx++) if (fl.at(xx, yy)) return [xx, yy];
    let best = null, bd = Infinity;
    for (let yy = 0; yy < fl.h; yy++) for (let xx = 0; xx < fl.w; xx++) if (fl.at(xx, yy)) { const dd = (xx - x) * (xx - x) + (yy - y) * (yy - y); if (dd < bd) { bd = dd; best = [xx, yy]; } }
    return best;
  };
  const g = snap(goal);
  if (g) {
    if (fl.real) {
      const far = new Int32Array(fl.w * fl.h).fill(1e9), ring = [[], [], [], [], [], [], [], []], s = g[1] * fl.w + g[0];
      far[s] = 0; next[s] = -1; ring[0].push(s);
      for (let dist = 0, left = 1; left > 0; dist++) {
        const now = ring[dist & 7];
        ring[dist & 7] = []; left -= now.length;
        for (const c of now) {
          if (far[c] !== dist) continue;
          const x = c % fl.w, y = (c - x) / fl.w;
          for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1], [1, 1], [1, -1], [-1, 1], [-1, -1]]) {
            const nx = x + dx, ny = y + dy, k = ny * fl.w + nx, v = dist + (dx && dy ? 7 : 5);
            if (fl.at(nx, ny) && v < far[k]) { far[k] = v; next[k] = c; ring[v & 7].push(k); left++; }
          }
        }
      }
    } else {
      const queue = [g[1] * fl.w + g[0]];
      next[queue[0]] = -1;
      for (let q = 0; q < queue.length; q++) {
        const c = queue[q], x = c % fl.w, y = (c - x) / fl.w;
        for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1], [1, 1], [1, -1], [-1, 1], [-1, -1]]) {
          const nx = x + dx, ny = y + dy;
          if (fl.at(nx, ny) && next[ny * fl.w + nx] === -2) { next[ny * fl.w + nx] = c; queue.push(ny * fl.w + nx); }
        }
      }
    }
  }
  state.zfield[key] = { key, next, snap };
  return state.zfield[key];
}

function farFrom(d, fl, goal) {
  if (d.far) return d.far;
  const x0 = Math.round(goal.x / fl.step), y0 = Math.round(goal.y / fl.step);
  let g = null;
  for (let r = 0; r < 60 && !g; r++) for (let yy = y0 - r; yy <= y0 + r && !g; yy++) for (let xx = x0 - r; xx <= x0 + r && !g; xx++) if (fl.at(xx, yy)) g = [xx, yy];
  if (!g) return null;
  const seen = new Uint8Array(fl.w * fl.h), queue = [g[1] * fl.w + g[0]];
  seen[queue[0]] = 1;
  for (let q = 0; q < queue.length; q++) {
    const c = queue[q], x = c % fl.w, y = (c - x) / fl.w;
    for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
      const nx = x + dx, ny = y + dy;
      if (fl.at(nx, ny) && !seen[ny * fl.w + nx]) { seen[ny * fl.w + nx] = 1; queue.push(ny * fl.w + nx); }
    }
  }
  const c = queue[Math.max(0, queue.length - 1 - Math.min(40, queue.length >> 4))];
  d.far = [(c % fl.w) * fl.step, Math.floor(c / fl.w) * fl.step];
  return d.far;
}

function zoneParts(d, fl) {
  if (d.parts) return d.parts;
  const lab = new Int32Array(fl.w * fl.h), sizes = [0];
  let total = 0;
  for (let sy = 0; sy < fl.h; sy++) for (let sx = 0; sx < fl.w; sx++) {
    if (!fl.at(sx, sy) || lab[sy * fl.w + sx]) continue;
    const id = sizes.length, queue = [sy * fl.w + sx];
    lab[queue[0]] = id;
    for (let q = 0; q < queue.length; q++) {
      const c = queue[q], x = c % fl.w, y = (c - x) / fl.w;
      for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1], [1, 1], [1, -1], [-1, 1], [-1, -1]]) {
        const nx = x + dx, ny = y + dy;
        if (fl.at(nx, ny) && !lab[ny * fl.w + nx]) { lab[ny * fl.w + nx] = id; queue.push(ny * fl.w + nx); }
      }
    }
    sizes.push(queue.length); total += queue.length;
  }
  d.parts = { lab, sizes, total, count: sizes.filter((n) => n >= total * 0.01).length };
  return d.parts;
}

function zonePath(fl, field, from) {
  let s = field.snap(from);
  if (s && field.next[s[1] * fl.w + s[0]] === -2) {
    const fx = Math.round(from[0] / fl.step), fy = Math.round(from[1] / fl.step);
    let bd = Infinity, best = null;
    for (let c = 0; c < field.next.length; c++) if (field.next[c] !== -2) { const xx = c % fl.w, yy = (c - xx) / fl.w, dd = (xx - fx) * (xx - fx) + (yy - fy) * (yy - fy); if (dd < bd) { bd = dd; best = [xx, yy]; } }
    s = best;
  }
  if (!s || field.next[s[1] * fl.w + s[0]] === -2) return [];
  const out = [];
  for (let c = s[1] * fl.w + s[0]; c !== -1 && out.length < 20000; c = field.next[c]) out.push([(c % fl.w) * fl.step, Math.floor(c / fl.w) * fl.step]);
  return out;
}

function fmWpOnly(d) { const w = (d.marks || []).find((m) => m.name === "Waypoint"); return w ? [w.x, w.y] : null; }
let zoneLabels = [];
function zoneLabel(g, text, x, y, colour, width) {
  return;
  g.font = "500 17px 'Inter', 'Segoe UI', 'Malgun Gothic', 'Leelawadee UI', 'Yu Gothic UI', 'Microsoft JhengHei UI', sans-serif";
  const w = g.measureText(text).width;
  const left = x + w > width - 8 ? x - 54 - w : x;
  const hits = (yy) => zoneLabels.some((b) => left - 4 < b.left + b.w + 4 && b.left - 4 < left + w + 4 && yy - 17 < b.y + 6 && b.y - 17 < yy + 6);
  let at = y;
  for (const step of [0, 24, -24, 48, -48, 72, -72]) {
    if (!hits(y + step)) { at = y + step; break; }
  }
  zoneLabels.push({ left, y: at, w });
  label(g, text, x, at, colour, "left", width);
}

function drawZone() {
  zoneLabels = []; fmOvReset();
  const z = state.zone;
  $("zone-plan").classList.toggle("hidden", !z);
  $("zone-legend").classList.toggle("hidden", !z);
  $("zone-flags").classList.toggle("hidden", !z);
  $("zone-idle").classList.toggle("hidden", !!z);
  $("zone-idle").textContent = fmIdleWords();
  fmFirstRun();
  state.zsteps = [];
  if (!z) {
    $("zone-name").textContent = "Current zone";
    $("zone-match").classList.add("hidden");
    $("zone-sub").textContent = ""; $("zone-exits").classList.add("hidden"); $("zone-step").classList.add("hidden");
    return;
  }
  const d = z.data;
  zoneCustom(d);
  $("zone-name").textContent = d.name || d.area;
  const exits = (d.exits || []).filter((e) => e.kind === "Entrance" && (e.on !== false || e.to === guideNextEnter()));
  const c = $("zone-plan");
  const g = c.getContext("2d");
  if (window.fmDev && typeof g2Poe2 === "function" && g2Poe2()) g.clearRect(0, 0, c.width, c.height);
  else { g.fillStyle = "#0A0C10"; g.fillRect(0, 0, c.width, c.height); }
  const U = (x, y) => [x - y, -(x + y) * 0.75];
  const fl = zoneFloor(d);
  const layerKey = [z.seed, d.area, c.width, c.height].join("|");
  let T = null, inPart = () => true;
  const chips = $("zone-exits");
  chips.textContent = "";
  const zm = $("zone-match"), isMap = /^MapWorlds/.test(d.area || "");
  zm.className = "zone-match " + (d.matched ? "ok" : "miss");
  zm.textContent = d.matched ? "✓ " + (isMap ? "Map" : "Zone") + " matched" : d.partial ? "● Almost matched" : "● Not matched";
  $("zone-sub").textContent = (d.matched ? ((typeof g2Poe2 === "function" && g2Poe2()) ? "" : "Exact") : d.partial ? "Exact, " + (d.how || "all but Alva's rooms") : d.fixedNote ? "Doors and bosses known, paths a best guess" : ((typeof g2Poe2 === "function" && g2Poe2()) ? "" : "Not confirmed: the plan may be wrong"))
    + (d.engine ? " · " + d.engine + (d.how ? " (" + d.how + ")" : "") + (d.doorsUnsure ? " · doorways not confirmed" : "") : d.how ? " · " + d.how : "");
  const g2Beach = d.area === "G1_1" && (() => { try { return !(G2.g && G2.g.state && (G2.g.state.done || {})["a1.riverbank.miller"]); } catch (e) { return true; } })();
  const entry = g2Beach ? null : fmEntryDoor(d, z, exits);
  const startPoint = (d.starts || []).find((s) => s.on !== false) || null;
  const wayIn = !entry && fmWayInOk(d, z) ? (d.marks || []).find((m) => m.name === "Waypoint") : null;
  const back = !entry && lastPlaces[zoneKey()] && !(typeof fmOffPlan === "function" && fmOffPlan(lastPlaces[zoneKey()][0], lastPlaces[zoneKey()][1])) ? lastPlaces[zoneKey()] : null;
  const beach = !entry && (d.area === "1_1_1" || d.area === "G1_1") && exits[0] ? farFrom(d, zoneFloor(d), exits[0]) : null;
  const again = typeof fmEntryAgain === "function" ? fmEntryAgain(d) : null;
  const start = again ? again : entry ? [entry.x, entry.y] : back ? back : beach ? beach : wayIn ? [wayIn.x, wayIn.y] : startPoint ? [startPoint.x, startPoint.y] : fmWpOnly(d); state.zstart = start;
  if (typeof fmStartSay === "function") fmStartSay(d, { again, entry, back, beach, wayIn, startPoint });
  const others = exits.filter((e) => e !== entry).sort((a, b) => a.n - b.n);
  const marks = (d.marks || []).filter((m, i, all) => typeof g2HideMark !== "function" || !g2HideMark(m.name, m, all)).map((m) => ({ unsure: m.sure === false, n: m.n, x: m.x, y: m.y, toName: m.name === "Incursion" ? "Alva" : markName(m.name, d.area), mark: true }));
  const trial = marks.find((m) => /lab(yrinth)? trial/i.test(m.toName));
  if (trial && !/^MapWorlds/.test(d.area || "") && !trialsDone[d.area] && state.ztrial !== zoneKey() && !state.zmark) { state.ztrial = zoneKey(); state.zmark = { key: zoneKey(), n: trial.n }; }
  const fmGo = typeof g2GoTarget === "function" ? g2GoTarget(marks, exits) : null, fmP2 = typeof g2Poe2 === "function" && g2Poe2();
  const picked = fmGo ? fmGo : state.zmark && state.zmark.key === zoneKey() ? marks.find((m) => m.n === state.zmark.n) : null;
  const order = (id) => {
    const parts = String(id || "").split("_").map((t) => parseInt(t, 10));
    if (!parts.every((v) => !isNaN(v)) || parts.length < 3) return null;
    while (parts.length < 4) parts.push(0);
    return parts.reduce((sum, v) => sum * 100 + v, 0);
  };
  const side = (id) => /[a-z]$/i.test(String(id || "")) || /town/i.test(String(id || ""));
  const hereOrder = order(d.area);
  const rank = (e) => {
    const o = order(e.to);
    if (side(e.to)) return 2e12;
    if (hereOrder === null || o === null) return 1e12 + e.n;
    return o > hereOrder ? o - hereOrder : 3e12 + (hereOrder - o);
  };
  const forward = others.slice().sort((x, y) => rank(x) - rank(y) || x.n - y.n)[0] || null;
  const wentTo = (routeMemo[d.area] || []).find((a) => !runSeen[a] && others.some((e) => e.to === a));
  const learned = wentTo ? others.find((e) => e.to === wentTo) : null;
  const gnext = guideNextEnter();
  const guided = gnext ? others.find((e) => e.to === gnext) : null;
  const pickedNow = state.zpickKey === zoneKey() ? others.find((e) => e.n === zonePicks[d.area]) : null;
  const target = typeof g2On === "function" && g2On() ? (picked || pickedNow || (g2NoExit() ? null : guided) || null) : picked || pickedNow || guided || others.find((e) => e.n === zonePicks[d.area]) || learned || forward || null;
  chips.classList.toggle("hidden", exits.length === 0);
  if (exits.length) {
    chips.append(h("span", "exit-label", "Exit"));
    const exName = (e) => e.toName || e.label || "Exit " + e.n;
    const exOne = exits.slice().sort((a, b) => a.n - b.n).filter((e, i, all) => {
      const same = all.filter((x) => exName(x) === exName(e));
      if (same.length < 2) return true;
      const keep = same.find((x) => x === target) || same.find((x) => x !== entry) || same[0];
      return keep === e;
    });
    if (exOne.length < exits.length && state.exDupSaid !== d.area + "|" + exOne.length) { state.exDupSaid = d.area + "|" + exOne.length; try { post({ type: "g2log", text: "Zone exits: " + exits.length + " doors, " + exOne.length + " names shown (doors to the same zone show once) in " + d.area }); } catch (err) {  } }
    exOne.forEach((e) => {
      const chip = h("button", "exit-chip" + (e === entry && e !== fmGo ? " in" : e === target ? " on" : ""), e.toName || e.label || "Exit " + e.n);
      if (fmP2) chip.addEventListener("click", () => g2Go({ kind: "exit", n: e.n, x: e.x, y: e.y, name: exName(e) }, "Exit button"));
      else if (e !== entry) chip.addEventListener("click", () => {
        zonePicks[d.area] = e.n; state.zmark = null; state.zpickKey = zoneKey();
        try { localStorage.setItem("zonePicks", JSON.stringify(zonePicks)); } catch (err) {  }
        state.zspoken = null;
        drawZone(); sendOverlay();
      });
      chips.append(chip);
    });
  }
  if (marks.length) {
    chips.classList.remove("hidden");
    chips.append(h("span", "exit-label", "Find"));
    const fmSeen = {};
    marks.forEach((m) => {
      const fmNm = (n) => (typeof g2ChipName === "function" ? g2ChipName(n) : fmQuestName(n) || n), fmName = fmNm(m.toName), fmSame = marks.filter((k) => fmNm(k.toName) === fmName);
      if (fmSame.length > 1) { if (!fmSeen[fmName]) chips.append(fmFindGroup(fmName, fmSame)); fmSeen[fmName] = 1; return; }
      const isStop = guideStops(marks, zoneKey()).includes(m);
      if (m !== target && typeof g2NpcAtLandmark === "function" && g2NpcAtLandmark(m, d)) return;
      const chip = h("button", "exit-chip find" + (m === target || (isStop && !fmGo) ? " on" : ""), fmName);
      if (fmP2) chip.addEventListener("click", () => g2Go({ kind: "mark", n: m.n, x: m.x, y: m.y, name: m.toName }, "Find button"));
      else chip.addEventListener("click", () => {
        if (isStop) { state.greached = state.greached || {}; state.greached[zoneKey() + "|" + m.n] = 1; state.zspoken = null; drawZone(); sendOverlay(); return; }
        state.zmark = m === target ? null : { key: zoneKey(), n: m.n };
        state.zspoken = null;
        drawZone(); sendOverlay();
      });
      chips.append(chip);
    });
  }
  const fmSpot = typeof fmMapSpot === "function" ? fmMapSpot() : null;
  const here = fmSpot || (state.pos && state.posSeed === zoneKey() ? [state.pos.x, state.pos.y] : null);
  const fmAtGo = (p) => !!fmGo && !!p && Math.hypot(p[0] - fmGo.x, p[1] - fmGo.y) < 40;
  let g2From = typeof g2StartAt === "function" ? g2StartAt(marks) : null;
  if (g2From && fmAtGo([g2From.x, g2From.y])) g2From = null;
  let from = here || (g2From ? [g2From.x, g2From.y] : start);
  if (fmGo && (!from || fmAtGo(from))) from = g2GoFrom(d, exits, marks, fmGo) || from;
  state.zcame = start;
  let x0 = 1e9, x1 = -1e9, y0 = 1e9, y1 = -1e9;
  const grow = (ux, uy) => { if (ux < x0) x0 = ux; if (ux > x1) x1 = ux; if (uy < y0) y0 = uy; if (uy > y1) y1 = uy; };
  const parts = zoneParts(d, fl);
  let pid = 0;
  if (parts.count > 1 && here && !fmSpot) {
    const fx = Math.round(from[0] / fl.step), fy = Math.round(from[1] / fl.step);
    for (let r = 0; r < 60 && !pid; r++) for (let yy = fy - r; yy <= fy + r && !pid; yy++) for (let xx = fx - r; xx <= fx + r && !pid; xx++) if (fl.at(xx, yy)) pid = parts.lab[yy * fl.w + xx];
    if (pid && parts.sizes[pid] < parts.total * 0.01) pid = 0;
  }
  const mine = (x, y) => fl.at(x, y) && (!pid || parts.lab[y * fl.w + x] === pid);
  for (let y = 0; y < fl.h; y += 2) for (let x = 0; x < fl.w; x += 2) if (mine(x, y)) grow(...U(x * fl.step, y * fl.step));
  if (pid && x0 <= x1) {
    const part = [x0, x1, y0, y1];
    x0 = 1e9; x1 = -1e9; y0 = 1e9; y1 = -1e9;
    for (let y = 0; y < fl.h; y += 2) for (let x = 0; x < fl.w; x += 2) if (fl.at(x, y)) grow(...U(x * fl.step, y * fl.step));
    const whole = [x0, x1, y0, y1];
    const wide = Math.max(part[1] - part[0], (whole[1] - whole[0]) * 0.5), tall = Math.max(part[3] - part[2], (whole[3] - whole[2]) * 0.5);
    let cx = (part[0] + part[1]) / 2, cy = (part[2] + part[3]) / 2;
    cx = Math.min(Math.max(cx, whole[0] + wide / 2), whole[1] - wide / 2); cy = Math.min(Math.max(cy, whole[2] + tall / 2), whole[3] - tall / 2);
    x0 = cx - wide / 2; x1 = cx + wide / 2; y0 = cy - tall / 2; y1 = cy + tall / 2;
  }
  if (x0 > x1) { x0 = -500; x1 = 500; y0 = -400; y1 = 400; }
  const fmH = fmPlanHeight(c, x1 - x0, y1 - y0);
  if (fmH !== c.height) { c.height = fmH; return drawZone(); }
  const fmM = Math.round(c.width * fmPlanMargin());
  const S = Math.min((c.width - 2 * fmM) / (x1 - x0), (c.height - 2 * fmM) / (y1 - y0));
  const ox = (c.width - (x1 - x0) * S) / 2 - x0 * S, oy = (c.height - (y1 - y0) * S) / 2 - y0 * S;
  T = (x, y) => { const [ux, uy] = U(x, y); return [ux * S + ox, uy * S + oy]; };
  fmOv.mid = [(x0 + x1) / 2 * S + ox, (y0 + y1) / 2 * S + oy];
  inPart = (px, py) => { if (!pid) return true; const [x, y] = T(px, py); return x > 10 && x < c.width - 10 && y > 10 && y < c.height - 10; };
  const picKey = layerKey + "|part" + pid;
  if (!state.zlayer || state.zlayer.key !== picKey) {
    const pic = document.createElement("canvas");
    pic.width = c.width; pic.height = c.height;
    const lg = pic.getContext("2d");
    const cell = Math.max(1.5, fl.step * S * 1.45);
    lg.fillStyle = "#22273A";
    if (pid) for (let y = 0; y < fl.h; y++) for (let x = 0; x < fl.w; x++) if (fl.at(x, y) && !mine(x, y)) { const [px, py] = T(x * fl.step, y * fl.step); lg.fillRect(px - cell / 2, py - cell / 2, cell, cell); }
    lg.fillStyle = "#39405E";
    for (let y = 0; y < fl.h; y++) for (let x = 0; x < fl.w; x++) if (mine(x, y)) { const [px, py] = T(x * fl.step, y * fl.step); lg.fillRect(px - cell / 2, py - cell / 2, cell, cell); }
    lg.fillStyle = "#96A5FF";
    for (let y = 0; y < fl.h; y++) for (let x = 0; x < fl.w; x++) if (mine(x, y) && !(fl.at(x + 1, y) && fl.at(x - 1, y) && fl.at(x, y + 1) && fl.at(x, y - 1))) {
      const [px, py] = T(x * fl.step, y * fl.step); lg.fillRect(px - 1, py - 1, 2, 2);
    }
    state.zlayer = { key: picKey, pic };
  }
  g.drawImage(state.zlayer.pic, 0, 0);
  if (d.partial) {
    g.fillStyle = "rgba(24,36,58,0.92)"; g.fillRect(0, 0, c.width, 34);
    g.fillStyle = "#A9C8FF"; g.font = "600 15px 'Inter', sans-serif"; g.textAlign = "left";
    g.fillText("Alva is in this zone. The plan is right except for her three temple rooms, which cannot be known", 14, 22);
  } else if (d.fixedNote) {
    g.fillStyle = "rgba(24,36,58,0.92)"; g.fillRect(0, 0, c.width, 34);
    g.fillStyle = "#A9C8FF"; g.font = "600 15px 'Inter', sans-serif"; g.textAlign = "left";
    g.fillText(d.fixedNote, 14, 22);
  } else if (!d.matched) {
    g.fillStyle = "rgba(58,42,18,0.92)"; g.fillRect(0, 0, c.width, 34);
    g.fillStyle = "#FFD98A"; g.font = "600 15px 'Inter', sans-serif"; g.textAlign = "left";
    if (!(typeof g2Poe2 === "function" && g2Poe2())) g.fillText("Not confirmed: this rebuild did not match the game's own check for this zone. Treat it as a rough idea only", 14, 22);
  }
  if (pid) $("zone-sub").textContent += " · centred on your part of the zone";
  let path = [], via = null;
  const fmPortal = !fmGo && typeof g3Portal === "function" ? g3Portal() : "";
  state.zplain = fmPortal;
  const stops = picked || pickedNow || fmPortal ? [] : guideStops(marks, zoneKey());
  state.zstops = stops.map((m) => ({ n: m.n, x: m.x, y: m.y }));
  state.zchain = null; state.zchainAt = null;
  let fmHeld = null, fmHeldAfter = false;
  const fmFight = typeof fmCkFighting === "function" ? fmCkFighting() : "";
  if (fmFight) fmHeld = { text: fmFight };
  if (from && stops.length && !fmFight) {
    let cur = from;
    const legs = [], chain = [];
    let beyond = null;
    const walk = (to, key) => zonePath(fl, zoneField(fl, [to.x, to.y], layerKey + key), cur);
    for (const m of stops) {
      let leg = walk(m, "|stop" + m.n);
      const fmHold = typeof guideHoldOf !== "undefined" ? guideHoldOf.get(m) : null;
      if (fmHold && leg.length < 2 && Math.hypot(cur[0] - m.x, cur[1] - m.y) < 260) { fmHeld = { text: fmHold.text, x: m.x, y: m.y }; fmHeldAfter = true; break; }
      if (leg.length < 2 && Math.hypot(cur[0] - m.x, cur[1] - m.y) > fl.step * 6) {
        const stood = (e) => ((state.wused || {})[zoneKey() + "|" + e.n] ? 1 : 0);
        const linked = zoneLinkWay(d, fl, parts, cur, [m.x, m.y]);
        if (fmP2) { fmHeldAfter = true; break; }
        const way = (linked ? [linked] : (d.exits || []).filter((e) => e.kind !== "Entrance").sort((a, b) => (a.on === false) - (b.on === false) || stood(a) - stood(b) || a.n - b.n)).map((e) => ({ e, p: walk(e, "|way" + e.n + "|" + e.x) })).find((w) => w.p.length > 1);
        if (!way) continue;
        legs.push(way.p); chain.push({ x: way.e.x, y: way.e.y, name: way.e.words ? (way.e.on === false ? "the way into " + way.e.words : way.e.words) : "the way through", n: "way" + way.e.n });
        beyond = typeof g2SpeakName === "function" && g2Poe2() ? g2SpeakName(m.toName) : m.toName;
        break;
      }
      legs.push(leg); chain.push({ x: m.x, y: m.y, name: fmHold ? fmHold.kill : (typeof g2SpeakName === "function" ? g2SpeakName(m.toName) : g2MarkWords(m.toName)), n: "stop" + m.n }); cur = [m.x, m.y];
      if (fmHold) { fmHeldAfter = true; break; }
    }
    if (chain.length) {
      const last = !fmHeldAfter && target && guided && chain.every((k) => String(k.n).startsWith("stop")) ? walk(target, "|" + target.n) : [];
      if (last.length > 1) chain.push({ x: target.x, y: target.y, name: target.toName || "the exit", n: "exit" });
      path = [].concat(...legs, last.length > 1 ? last : []);
      if (fmP2) path = fmFloorPiece(path);
      via = { n: chain[0].n, x: chain[0].x, y: chain[0].y, words: chain[0].name };
      state.zchainAt = chain; state.zchain = chain.map((k) => k.name).concat(beyond ? [beyond] : []);
      g.strokeStyle = "#FFEB5A"; g.lineWidth = 4; g.lineJoin = "round"; g.lineCap = "round";
      g.beginPath(); path.forEach((p, i) => { const [x, y] = T(p[0], p[1]); if (i && !p.gap) g.lineTo(x, y); else g.moveTo(x, y); }); g.stroke();
    }
  }
  if (target && from && !via && !fmPortal && (fmGo || !(fmHeld || fmHeldAfter)) && !(!fmGo && typeof fmCkHoldLine === "function" && fmCkHoldLine())) {
    path = zonePath(fl, zoneField(fl, [target.x, target.y], layerKey + "|" + target.n + "|" + target.x + "|" + target.y), from);
    if (fmP2) path = fmFloorPiece(path);
    if (!fmP2 && path.length < 2 && Math.hypot(from[0] - target.x, from[1] - target.y) > fl.step * 6) {
      const used = (e) => ((state.wused || {})[zoneKey() + "|" + e.n] ? 5 : 0);
      const rank = (e) => (e.words && e.words === d.name ? 2 : e.on === false ? 1 : 0) + used(e);
      const linked = zoneLinkWay(d, fl, parts, from, [target.x, target.y]);
      for (const e of (linked ? [linked] : []).concat((d.exits || []).filter((e) => e.kind !== "Entrance").sort((a, b) => rank(a) - rank(b) || a.n - b.n))) {
        const p2 = zonePath(fl, zoneField(fl, [e.x, e.y], layerKey + "|way" + e.n + "|" + e.x), from);
        if (p2.length > 1) { path = p2; via = e; break; }
      }
    }
    if (fmGo && path.length < 2 && Math.hypot(from[0] - fmGo.x, from[1] - fmGo.y) <= 200) path = [from, [(from[0] + fmGo.x) / 2, (from[1] + fmGo.y) / 2], [fmGo.x, fmGo.y]];
    if (path.length > 1) {
      g.strokeStyle = "#FFEB5A"; g.lineWidth = 4; g.lineJoin = "round"; g.lineCap = "round";
      g.beginPath(); path.forEach((p, i) => { const [x, y] = T(p[0], p[1]); if (i && !p.gap) g.lineTo(x, y); else g.moveTo(x, y); }); g.stroke();
    }
  }
  const fmAt = fmSpreadExits(exits.filter((e) => inPart(e.x, e.y)), T, 26);
  exits.filter((e) => inPart(e.x, e.y)).forEach((e) => {
    const [x, y] = fmAt.get(e);
    g.fillStyle = e === entry ? "#46D26E" : e === target ? "#FFEB5A" : "#FF9628";
    g.strokeStyle = "#fff"; g.lineWidth = 2;
    g.beginPath(); g.arc(x, y, 13, 0, 7); g.fill(); g.stroke();
    zoneLabel(g, (e === entry ? "In from " : "") + (e.toName || e.label || "Exit " + e.n), x + 20, y + 6, "#F2F4F7", c.width);
    fmOvDot("exit", x, y, e === entry ? "#46D26E" : e === target ? "#FFEB5A" : "#FF9628", (e === entry ? "In from " : "") + (e.toName || e.label || "Exit " + e.n), "#F2F4F7");
    fmOv.dots[fmOv.dots.length - 1].go = { kind: "exit", n: e.n, x: e.x, y: e.y, name: e.toName || e.label || "Exit " + e.n };
  });
  (d.exits || []).filter((e) => e.kind !== "Entrance" && inPart(e.x, e.y) && !fmHideWay(e)).forEach((e) => {
    const [x, y] = T(e.x, e.y);
    const shut = e.on === false;
    g.fillStyle = shut ? "#2A1840" : "#C77DFF"; g.strokeStyle = shut ? "#C77DFF" : "#fff"; g.lineWidth = shut ? 3 : 1.5; g.beginPath(); g.arc(x, y, shut ? 10 : 8, 0, 7); g.fill(); g.stroke();
    const words = e.words || (e.label || "Way through").replace(/^Map/, "").replace(/Name$/, "").replace(/([a-z])([A-Z])/g, "$1 $2");
    zoneLabel(g, shut ? "Way into " + words + " (may be hidden or shut)" : words, x + 14, y + 6, "#E4CCFF", c.width);
    const fmOwn = typeof g2Poe2 === "function" && g2Poe2() && fmSameName(words, d.name); fmOvDot("way", x, y, shut ? "#2A1840" : "#C77DFF", fmOwn ? "" : shut ? "Way into " + words : words, "#E4CCFF");
    fmOv.dots[fmOv.dots.length - 1].go = { kind: "way", n: e.n, x: e.x, y: e.y, name: words };
  });
  marks.filter((m) => inPart(m.x, m.y)).forEach((m) => {
    g.globalAlpha = m.unsure ? 0.45 : 1;
    const [x, y] = T(m.x, m.y);
    if (fmIsCheckpoint(m.toName)) { fmCheckpointIcon(g, x, y, 1); fmOvDot("cp", x, y, FM_CHECKPOINT, "", ""); fmOv.dots[fmOv.dots.length - 1].go = { kind: "mark", n: m.n, x: m.x, y: m.y, name: m.toName }; return; }
    const quest = fmQuestName(m.toName), words = quest || m.toName;
    const fill = typeof g3dGrey === "function" && g3dGrey(m) ? "#7C828B" : m === target ? "#FFEB5A" : quest ? FM_QUEST : "#4FD8E8";
    g.fillStyle = fill; g.strokeStyle = "#fff"; g.lineWidth = 2;
    g.beginPath(); g.moveTo(x, y - 12); g.lineTo(x + 12, y); g.lineTo(x, y + 12); g.lineTo(x - 12, y); g.closePath(); g.fill(); g.stroke();
    zoneLabel(g, words, x + 18, y + 6, fill === "#7C828B" ? fill : quest ? FM_QUEST : "#D4F7FC", c.width);
    fmOvDot(m.toName === "Waypoint" ? "wp" : "mark", x, y, fill, typeof g2Plain === "function" ? g2Plain(words) : words, quest ? FM_QUEST : "");
    fmOv.dots[fmOv.dots.length - 1].go = { kind: "mark", n: m.n, x: m.x, y: m.y, name: m.toName };
    fmOv.dots[fmOv.dots.length - 1].raw = words;
    if (m.unsure) fmOv.dots[fmOv.dots.length - 1].unsure = true;
    fmOv.dots[fmOv.dots.length - 1].at = [m.x, m.y];
  });
  g.globalAlpha = 1;
  if ((!entry || again) && start) {
    const [x, y] = T(start[0], start[1]);
    g.fillStyle = "#46D26E"; g.strokeStyle = "#fff"; g.lineWidth = 2; g.beginPath(); g.arc(x, y, 9, 0, 7); g.fill(); g.stroke();
    zoneLabel(g, back || again ? "Back where you left" : wayIn ? "In by waypoint" : "Start", x + 16, y + 6, "#F2F4F7", c.width);
    fmOvDot("start", x, y, "#46D26E", back || again ? "Back where you left" : wayIn ? "In by waypoint" : "Start", "#F2F4F7");
    fmOv.dots[fmOv.dots.length - 1].go = { kind: "start", n: 0, x: start[0], y: start[1], name: wayIn ? "Waypoint" : "the start" };
  }
  if (state.fmLit && state.fmLit.key === zoneKey()) marks.filter((m) => (typeof g2ChipName === "function" ? g2ChipName(m.toName) : fmQuestName(m.toName) || m.toName) === state.fmLit.name && inPart(m.x, m.y)).forEach((m) => { const [x, y] = T(m.x, m.y); fmRing(g, x, y, 1); fmOvDot("ring", x, y, "", "", ""); });
  fmZoneLabels(g, c.width, c.height);
  if (here) {
    const [x, y] = T(here[0], here[1]);
    g.fillStyle = "rgba(255,255,255,0.25)"; g.beginPath(); g.arc(x, y, 15, 0, 7); g.fill();
    g.fillStyle = "#FFFFFF"; g.strokeStyle = "#0A0C10"; g.lineWidth = 2.5; g.beginPath(); g.arc(x, y, 8, 0, 7); g.fill(); g.stroke();
    fmOv.here = [x, y];
  }
  fmOv.g2Start = g2From ? { at: T(g2From.x, g2From.y), name: g2From.name } : null;
  if (g2From && !here) { const [x, y] = T(g2From.x, g2From.y); g.fillStyle = "rgba(70,210,110,0.22)"; g.strokeStyle = "#46D26E"; g.lineWidth = 3; g.beginPath(); g.arc(x, y, 12, 0, 7); g.fill(); g.stroke();
    g.fillStyle = "#46D26E"; g.beginPath(); g.arc(x, y, 5, 0, 7); g.fill(); }
  state.zpath = path;
  fmOv.path = path.length > 1 ? fmOvPath(path.map((p) => { const q = T(p[0], p[1]); if (p.gap) q.gap = 1; return q; })) : [];
  fmCheckpointLegend(marks.some((m) => fmIsCheckpoint(m.toName)));
  $("zone-sub").textContent += here ? " · Following you" : "";
  const card = $("zone-step");
  card.textContent = "";
  if ((target || via) && path.length > 1) {
    let run = 0, aim = path[path.length - 1];
    for (let i = 1; i < path.length; i++) {
      run += Math.hypot(path[i][0] - path[i - 1][0], path[i][1] - path[i - 1][1]);
      if (run >= 260) { aim = path[i]; break; }
    }
    const goal = via ? [via.x, via.y] : [target.x, target.y];
    const a = U(path[0][0], path[0][1]), b = U(goal[0], goal[1]);
    const deg = ((Math.atan2(-(b[1] - a[1]), b[0] - a[0]) * 180 / Math.PI) + 360) % 360;
    const comp = COMPASS[Math.floor((deg + 22.5) / 45) % 8];
    const exitName = target ? (typeof g2SpeakName === "function" && g2Poe2() ? g2SpeakName(target.toName || target.label || "") : target.toName) || "the exit" : "";
    const name = via ? (via.words ? (via.on === false ? "the way into " + via.words : via.words) : "the way through") : exitName;
    const text = state.zchain ? "To " + state.zchain[0] + (state.zchain[1] ? ", then on to " + state.zchain[1] : "") : "To " + name + (via && exitName ? ", then on to " + exitName : "");
    const fmPlain = !fmGo && typeof g3PlainStep === "function" ? g3PlainStep(path, goal, d, via ? null : target) : "";
    state.zplain = fmPlain;
    state.zsteps = [{ text: fmPlain || text, deg, to: name }];
    const row = h("div", "step first");
    const arrow = h("span", "step-arrow", "→");
    arrow.style.transform = "rotate(" + (-deg) + "deg)";
    if (fmPlain) row.append(h("span", "step-text", fmPlain)); else row.append(arrow, h("span", "step-dir", comp), h("span", "step-text", text));
    card.append(row);
    const said = zoneKey() + "|" + (target ? target.n : "none") + (via ? "|" + via.n : "");
    const goalKey = said, words = fmPlain || SPOKEN[comp] + " to " + name, now = Date.now();
    const fresh = state.zspokenGoal !== goalKey;
    let left = 0;
    for (let i = 1; i < path.length; i++) left += Math.hypot(path[i][0] - path[i - 1][0], path[i][1] - path[i - 1][1]);
    const again = !fresh && state.zspokenWords !== words && now - (state.zspokenAt || 0) > 25000 && left > 700 && (state.zspokenTimes || 0) < 3;
    if (state.voice && !z.quiet && (fresh || again)) {
      const fmSay = typeof g3SayWay === "function" ? g3SayWay(words, goal, d, fresh, again) : words;
      if (fmSay) post({ type: "say", text: fmSay });
      state.zspokenTimes = fresh ? 1 : (state.zspokenTimes || 1) + 1;
      state.zspokenGoal = goalKey; state.zspokenWords = words; state.zspokenAt = now;
    }
    state.zspoken = said;
  } else if (fmPortal) {
    state.zsteps = [];
    const row = h("div", "step first");
    row.append(h("span", "step-text", fmPortal));
    card.append(row);
    if (state.zspokenGoal !== zoneKey() + "|portal") {
      if (state.voice && !z.quiet) post({ type: "say", text: fmPortal });
      state.zspokenGoal = zoneKey() + "|portal"; state.zspokenWords = fmPortal; state.zspokenAt = Date.now();
    }
  } else if (fmHeld) {
    state.zspokenGoal = null;
    const row = h("div", "step first");
    row.append(h("span", "step-text", fmHeld.text));
    card.append(row);
  } else if (!from) {

  }
  card.classList.toggle("hidden", card.childElementCount === 0);
}

function sendMissOverlay() {
  if (!state.overlay) { post({ type: "overlay", png: null }); return; }
  const size = state.sideScale || 1;
  const t = size >= 1 ? Math.min(1.1, Math.pow(size, 0.12)) : Math.max(0.75, size);
  const w = Math.round(470 * size), pad = Math.round(14 * t), bar = Math.round(74 * t);
  const cardW = Math.min(w, Math.round(470 * Math.max(1, t) * 1.05)), cardX = state.overlayLeft ? 0 : w - cardW;
  const c = document.createElement("canvas");
  const guideH = guideOnOverlay(null, 0, 0, cardW, t, true);
  const sh = fmSplitH(t);
  c.width = w; c.height = sh + bar + (guideH ? 6 + guideH : 0);
  const g = c.getContext("2d");
  fmSplitDraw(g, cardX, cardW, t);
  g.translate(0, sh);
  if (guideH) guideOnOverlay(g, cardX, bar + 6, cardW, t, false);
  g.fillStyle = OV.card;
  g.beginPath(); g.roundRect(cardX, 0, cardW, bar, 12 * t); g.fill();
  g.textAlign = "left";
  g.fillStyle = "#FFD98A"; g.font = "700 " + 22 * t + "px 'Inter Tight', 'Inter', sans-serif";
  g.fillText("No plan for this zone", cardX + pad, 30 * t);
  g.fillStyle = "#D5DAE1"; g.font = "500 " + 15 * t + "px 'Inter', sans-serif";
  g.fillText("Its layout is not matched yet", cardX + pad, 56 * t);
  post({ type: "overlay", png: c.toDataURL("image/png"), scale: size });
}

function sendZoneOverlay() {
  if (!state.zone || !state.overlay) { post({ type: "overlay", png: null }); return; }
  const src = $("zone-plan"), steps = state.zsteps || [];
  const size = state.sideScale || 1;
  const t = size >= 1 ? Math.min(1.1, Math.pow(size, 0.12)) : Math.max(0.75, size);
  const w = Math.round(470 * size), pad = Math.round(14 * t);
  const bar = steps.length ? Math.round(16 * t + 40 * t) : 0;
  const planH = zonePlanOnScreen ? Math.round(w * src.height / src.width) : 0;
  const cardW = Math.min(w, Math.round(470 * Math.max(1, t) * 1.05)), cardX = state.overlayLeft ? 0 : w - cardW;
  const guideH = guideOnOverlay(null, 0, 0, cardW, t, true);
  const sh = fmSplitH(t);
  if (!bar && !planH && !guideH && !sh) { post({ type: "overlay", png: null }); return; }
  const c = document.createElement("canvas");
  c.width = w; c.height = sh + bar + (bar ? 6 : 0) + guideH + (planH ? planH + 8 : 0);
  const g = c.getContext("2d");
  fmSplitDraw(g, cardX, cardW, t);
  g.translate(0, sh);
  if (guideH) guideOnOverlay(g, cardX, bar ? bar + 6 : 0, cardW, t, false);
  if (bar) {
    const s = steps[0];
    g.fillStyle = OV.card;
    g.beginPath(); g.roundRect(cardX, 0, cardW, bar, 12 * t); g.fill();
    let x = cardX + pad;
    const y = 8 * t, comp = COMPASS[Math.floor((s.deg + 22.5) / 45) % 8];
    g.save(); g.translate(x + 14 * t, y + 20 * t); g.rotate(-s.deg * Math.PI / 180); g.scale(t, t);
    g.strokeStyle = "#FFEB5A"; g.lineWidth = 4; g.lineCap = "round"; g.lineJoin = "round";
    g.beginPath(); g.moveTo(-12, 0); g.lineTo(12, 0); g.moveTo(4, -8); g.lineTo(12, 0); g.lineTo(4, 8); g.stroke();
    g.restore();
    x += 38 * t;
    g.fillStyle = "#FFFFFF"; g.font = "700 " + 26 * t + "px 'Inter Tight', 'Inter', sans-serif"; g.textAlign = "left";
    g.fillText(comp, x, y + 29 * t); x += g.measureText(comp).width + 10 * t;
    g.fillStyle = "#D5DAE1"; g.font = "500 " + 16 * t + "px 'Inter', sans-serif";
    const full = state.zone.data && state.zone.data.matched === false && !state.zone.data.partial && !(typeof g2Poe2 === "function" && g2Poe2()) ? "Not confirmed · " + s.text : s.text;
    let text = full;
    while (g.measureText(text).width > cardX + cardW - pad - x && text.length > 8) text = text.slice(0, -2);
    g.fillText(text === full ? text : text + "…", x, y + 27 * t);
  }
  if (planH) {
    const top = (bar ? bar + 6 : 0) + guideH + (bar || guideH ? 2 : 0);
    g.drawImage(src, 0, 0, src.width, src.height, 0, top, w, planH);
    const img = g.getImageData(0, top + sh, w, planH), d = img.data;
    for (let i = 0; i < d.length; i += 4) {
      const r = d[i], gg = d[i + 1], b = d[i + 2];
      if (r < 24 && gg < 26 && b < 34) d[i + 3] = 0;
      else if (b > r + 14 && b > gg && b < 130 && r < 90) d[i + 3] = 110;
    }
    g.putImageData(img, 0, top + sh);
  }
  post({ type: "overlay", png: c.toDataURL("image/png"), scale: size });
}

state.follow = { scale: 0.76, squash: 0.75, lost: false };
let guideSwitch = null;
(function addGuideSwitch() {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-guide";
  page.innerHTML = '<div class="page-head"><div><div class="eyebrow">Campaign</div><h1>Leveling Guide</h1>' +
    '<p class="lead">The campaign route, step by step. Turn it on and the next steps show under the zone plan on the Zones page, and on your game screen</p>' +
    '</div></div>';
  $("page-zone").after(page);
  const navBtn = h("button", "nav");
  navBtn.dataset.page = "guide"; navBtn.title = "Leveling Guide";
  navBtn.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M3 13.5V3.5a1 1 0 0 1 1-1h8v11H4a1 1 0 0 0-1 1z"/><path d="M6 5.5h4M6 8h4"/></svg>';
  navBtn.append(h("span", "", "Leveling Guide"));
  navBtn.addEventListener("click", () => showPage("guide", "First Mate", "Leveling Guide"));
  const zonesNav = document.querySelector('#nav .nav[data-page="zone"]');
  if (zonesNav) zonesNav.after(navBtn);
  const panel = h("div", "panel");
  panel.append(h("div", "panel-title", "Leveling Guide"));
  const row = h("label", "row");
  const text = h("span", "row-text");
  const note = h("span", "row-note", "");
  text.append(h("span", "row-label", "Show the leveling guide"), note);
  const btn = h("input", "toggle");
  btn.type = "checkbox"; btn.id = "guide-on";
  row.append(text, btn);
  panel.append(row);
  page.append(panel);
  guideSwitch = () => {
    const done = guide.steps.length > 0 && guide.at >= guide.steps.length;
    btn.checked = !!guide.on;
    note.textContent = guide.on ? (done ? "On, and the route is finished: nothing is shown. Start again from Act 1 by turning it off and on" : "On: the next steps show under the zone plan on the Zones page, and on the game") : "Off: the Zones page shows only the zone and its plan";
  };
  btn.addEventListener("change", () => {
    guide.on = btn.checked;
    if (guide.on && guide.steps.length && guide.at >= guide.steps.length) { guide.at = 0; guide.done = {}; }
    keepGuide(); drawGuide(); if (state.zone) drawZone(); sendOverlay();
  });
})();
state.trackSeed = null;
function roomKeyDone(room, piece, here) {
  state.keyDone = state.keyDone || {};
  if (here && Math.hypot(here[0] - piece.x, here[1] - piece.y) < 120) state.keyDone[room.seed] = 1;
  return !!state.keyDone[room.seed];
}
function roomHere(room) { return state.pos && state.posSeed === room.seed ? [state.pos.x, state.pos.y] : null; }
const arrowOn = false;
const followKey = () => (!arrowOn || !state.overlay ? null : state.zone ? (fmZoneFollows(state.zone.data) ? zoneKey() : null)
  : state.room && state.run && view !== "guide" && state.exact[state.room.seed] && !state.exact[state.room.seed].failed ? state.room.seed : null);

function fmZoneFollows(d) {
  return !!d && d.matched === true && !!d.floor && d.bw > 0 && d.bh > 0;
}
function fmPlanRaw(area) { try { return !(JSON.parse(localStorage.getItem("fmPlanFlip2") || "[]") || []).includes(area); } catch (e) { return true; } }
function fmPlanUp(d) {
  if (!d || d.fmUp || d.fmRaw || typeof d.floor !== "string" || !(d.bw > 0) || !(d.bh > 0) || !(d.step > 0)) return;
  if (fmPlanRaw(d.area)) { d.fmRaw = true; return; }
  d.fmUp = true;
  fmPlanTurn(d);
}
function fmPlanTurn(d) {
  if (d.road) { const r = { area: d.area, bw: d.bw, bh: d.bh, step: d.step, floor: d.road }; d.road = ""; fmPlanTurn(r); d.road = r.floor; }
  const H = d.bh * d.step, raw = atob(d.floor), out = new Uint8Array(raw.length);
  for (let y = 0; y < d.bh; y++) {
    const a = y * d.bw, b = (d.bh - 1 - y) * d.bw;
    for (let x = 0; x < d.bw; x++) {
      const i = a + x;
      if ((raw.charCodeAt(i >> 3) >> (i & 7)) & 1) { const j = b + x; out[j >> 3] |= 1 << (j & 7); }
    }
  }
  let s = "";
  for (let i = 0; i < out.length; i += 8192) s += String.fromCharCode.apply(null, out.subarray(i, i + 8192));
  d.floor = s.length ? btoa(s) : d.floor;
  const turn = (o, depth) => {
    if (!o || typeof o !== "object" || depth > 4) return;
    if (Array.isArray(o)) { o.forEach((v) => turn(v, depth + 1)); return; }
    if (typeof o.x === "number" && typeof o.y === "number") o.y = H - o.y;
    Object.keys(o).forEach((k) => { if (k !== "floor") turn(o[k], depth + 1); });
  };
  Object.keys(d).forEach((k) => { if (k !== "floor") turn(d[k], 1); });
}
let lastWalk = null;
function noteWalk() {}
function tuneFollow() {}

function followStart() {}

function sendArrow() {}

const labOverlay = sendOverlay;
sendOverlay = function () {
  if (state.zone) fmZoneOverlay(); else if (state.zoneMiss) fmMissOverlay(); else if (state.room && state.run) fmLabOverlay(); else sendGuideOverlay();
  followStart();
  sendArrow();
};
let lastPosDraw = 0;

if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (m.type === "area") {
      if (!fmFollowGame(m.game || fmGameOf(m.area), m.live)) return;
      if (/^MapWorlds/.test(m.area || "") && (state.mapShownFor !== m.area || Date.now() - (state.mapShownAt || 0) > 15000)) {
        state.mapShownFor = m.area; state.mapShownAt = Date.now();
        if (currentPage !== "zone") showPage("zone", "Lab", "Zones");
      }
      const was = guide.at;
      guide.inGame = true;
      routeNote(m.from, m.area);
      guideArea(m.area);
      drawGuide();
      const first = guideBlock(1)[0];
      if (state.voice && first && guide.at !== was && /town/i.test(m.area || "")) post({ type: "say", text: first.t.replace(/^\u2192\s*/, "Go to ") });
    } else if (m.type === "zone") {
      if (!fmFollowGame(m.game || fmGameOf(m.data && m.data.area))) return;
      if (m.data && (m.game || fmGameOf(m.data.area)) === "poe2") fmPlanUp(m.data);
      const same = state.zone && state.zone.seed === m.seed;
      if (m.data) zoneCustom(m.data);
      if (same && m.data && m.data.road && !(state.zone.data || {}).road) { state.zfield = null; if (typeof G2X !== 'undefined') G2X.cache = null; }
      state.zone = { from: m.from, seed: m.seed, quiet: m.quiet, data: m.data };
      if (m.data && !same) routeNote(m.from, m.data.area);
      if (m.data && m.data.area !== guide.last) { guideArea(m.data.area); drawGuide(); }
      if (m.data && m.data.area === "1_1_1" && Object.keys(trialsDone).length) { trialsDone = {}; keepTrials(); }
      state.zoneIdle = null; state.zoneMiss = false; if (!same) state.zmark = null;
      drawZone(); sendOverlay();
      if (document.getElementById("map-notes") && !document.getElementById("map-notes").classList.contains("hidden")) renderMapNotes();
      if (!m.quiet && currentPage === "map") showPage("zone", "Lab", "Zones");
    } else if (m.type === "mapnotes") {
      drawMapNotes(m);
    } else if (m.type === "testrun") {
      drawTestRun(m);
    } else if (m.type === "mapleft") {
      askMapCleared(m);
    } else if (m.type === "zoneidle") {
      const had = !!state.zone;
      const hadMiss = !!state.zoneMiss;
      state.zone = null; state.zoneIdle = m.text; state.zoneMiss = !!m.miss; state.zfield = null; state.zlayer = null;
      if (/^At character select/.test(m.text || "")) guide.inGame = false;
      drawZone();
      sendOverlay();
      if (currentPage === "map" && !/^In the lab/.test(m.text || "")) showPage("zone", "Lab", "Zones");
    } else if (m.type === "room") {
      if (state.zone) { state.zone = null; drawZone(); }
      if (currentPage === "zone") showPage("map", "Lab", "Today's lab");
    } else if (m.type === "pos") {
      if (state.trackSeed === null) return;
      if (typeof fmOffPlan === "function" && fmOffPlan(m.x, m.y)) { const had = !!state.pos; state.pos = null; state.fmOffWait = true; if (had) { if (state.zone) drawZone(); sendOverlay(); } return; }
      if (state.fmOffWait) { state.fmOffWait = false; state.waitFind = false; }
      if (state.waitFind && !m.found) return;
      state.waitFind = false;
      const was = state.pos && state.posSeed === state.trackSeed ? [state.pos.x, state.pos.y] : state.zone ? state.zcame : null;
      if (m.found && state.zone && was && Math.hypot(was[0] - m.x, was[1] - m.y) > 150) state.zspoken = null;
      state.pos = { x: m.x, y: m.y }; state.posSeed = state.trackSeed;
      if (state.zone && state.zone.data) {
        (state.zone.data.exits || []).filter((e) => e.kind !== "Entrance").forEach((e) => {
          if (Math.hypot(e.x - m.x, e.y - m.y) < 110) { state.wused = state.wused || {}; if (!state.wused[zoneKey() + "|" + e.n]) { state.wused[zoneKey() + "|" + e.n] = 1; state.zspoken = null; } }
        });
      }
      if (state.zone && (state.zstops || []).length) {
        const at = state.zstops.find((k) => Math.hypot(k.x - m.x, k.y - m.y) < 90 && !(state.greached || {})[zoneKey() + "|" + k.n]);
        if (at) { state.greached = state.greached || {}; state.greached[zoneKey() + "|" + at.n] = 1; state.zspoken = null; }
      }
      if (state.zone && state.zone.data && !trialsDone[state.zone.data.area]) {
        const tm = (state.zone.data.marks || []).find((k) => /lab(yrinth)? trial/i.test(k.name || ""));
        if (tm && Math.hypot(tm.x - m.x, tm.y - m.y) < 90) {
          trialsDone[state.zone.data.area] = 1; keepTrials();
          if (state.zmark && state.zmark.n === tm.n) state.zmark = null;
          state.zspoken = null;
        }
      }
      if (state.zone && typeof state.trackSeed === "string") lastPlaces[state.trackSeed] = [m.x, m.y];
      const now = Date.now();
      if (now - lastPosDraw > 230) {
        lastPosDraw = now;
        if (state.zone) { drawZone(); sendOverlay(); } else drawRoom();
      }
    } else if (m.type === "labchecked") {
      let pill = document.getElementById("lab-check");
      if (!pill) { pill = document.createElement("span"); pill.id = "lab-check"; const lead = document.getElementById("map-lead"); if (lead) lead.after(pill); }
      pill.className = "lab-check " + (m.fits ? "ok" : "bad");
      pill.textContent = m.fits ? "✓ " + m.name + " confirmed in game" : "✗ " + m.name + " doesn't fit today's file";
    } else if (m.type === "follow") {
      state.follow.lost = !!m.lost; sendArrow();
    } else if (m.type === "followscale") {
      state.follow.scale = m.scale; state.follow.squash = m.squash;
    } else if (m.type === "idle") {
      followStart(); sendArrow();
    } else if (m.type === "overlaysize" && m.arrow) {
      state.arrowScale = m.arrow; sendArrow();
    } else if ((m.type === "redraw" || m.type === "overlaysize" || m.type === "state") && (state.zone || state.zoneMiss)) {
      if (m.type === "state" && state.zone) drawZone();
      sendOverlay();
    }
  });
}
drawZone();
showPage("zone", "Lab", "Zones");

const baseExactGuide = exactGuide;
exactGuide = function (d) {
  if (d && !d.made && Array.isArray(d.pieces) && d.pieces.some((p) => p.kind === "darkshrine")) d.pieces = d.pieces.filter((p) => p.kind !== "Hidden");
  return baseExactGuide(d);
};

const guide = { steps: [], names: {}, at: 0, on: true, last: null, done: {}, here: -1, alias: {},
  game: "poe2",
  char2: (() => { try { const c = localStorage.getItem("fmChar2"); return c === null ? undefined : c; } catch (e) { return undefined; } })() };
const guideKey = (k) => (guide.game === "poe2" ? "guide2" + (guide.char2 === undefined ? "" : ":" + (guide.char2 || "?")) : "guide") + k;
function guideLoadState() {
  guide.at = 0; guide.last = null; guide.done = {}; guide.here = -1;
  try {
  guide.at = parseInt(localStorage.getItem(guideKey("At")) || "0", 10) || 0; guide.on = localStorage.getItem("fmGuideOn") === "1";
  guide.last = localStorage.getItem(guideKey("Last")); guide.done = JSON.parse(localStorage.getItem(guideKey("Done")) || "{}"); guide.here = parseInt(localStorage.getItem(guideKey("Here")) || "-1", 10);
  if (guide.game === "poe1" && localStorage.getItem("guideFix") !== "2") { guide.at = 0; guide.last = null; guide.done = {}; guide.here = -1; localStorage.setItem("guideFix", "2"); }
  } catch (e) {  }
}
guideLoadState();
const keepGuide = () => {
  try {
    localStorage.setItem(guideKey("At"), String(guide.at)); localStorage.setItem("fmGuideOn", guide.on ? "1" : "0");
    localStorage.setItem(guideKey("Done"), JSON.stringify(guide.done)); localStorage.setItem(guideKey("Here"), String(guide.here));
    if (guide.last) localStorage.setItem(guideKey("Last"), guide.last);
  } catch (err) {  }
};
const guideTown = (act) => (act <= 5 ? "1_" : "2_") + act + "_town";
const guideMoves = (s, area) => s.enter === area || s.wp === area || (s.town && (guide.game === "poe2" ? /_town$/i.test(area) && (s.act > 4 || area === "G" + s.act + "_town") : guideTown(s.act) === area));
const guideIsMove = (s) => !!(s.enter || s.wp || s.town);
function guideSettle() {
  while (guide.at < guide.steps.length && guide.done[guide.at]) { delete guide.done[guide.at]; guide.at++; }
  for (const k of Object.keys(guide.done)) if (+k < guide.at) delete guide.done[k];
}
function guideHereSteps() {
  const out = [];
  if (guide.here < 0) return out;
  for (let i = guide.here + 1; i < guide.steps.length && !guideIsMove(guide.steps[i]); i++) if (!guide.done[i] && i >= guide.at) out.push(i);
  return out;
}
function guideBlock(max) {
  const out = [];
  if (!guide.on) return out;
  const most = max || 5;
  guideHereSteps().forEach((i) => { if (out.length < most) out.push(Object.assign({ i }, guide.steps[i])); });
  const ahead = out.length > 0 || guide.here >= 0;
  for (let i = guide.at; i < guide.steps.length && out.length < most; i++) {
    if (guide.done[i]) continue;
    const st = guide.steps[i];
    out.push(Object.assign({ i }, st, ahead && out.every((o) => !o.back) ? { back: true, t: "Still to do: " + st.t.replace(/^\u2192\s*/, "go to ") } : ahead ? { back: true } : {}));
    if (guideIsMove(st)) break;
  }
  return out;
}
const GUIDE_ALIAS = { "high templar avarius": "innocence", "lunaris, eternal moon & solaris, eternal sun": "solaris & lunaris", "glyph": "nest", "pillar push": "the beacon" };
function guideStops(marks, key) {
  const out = [];
  if (!guide.on) return out;
  if (guide.game === "poe2") return guideStops2(marks, key);
  const same = (a, b) => { a = String(a || "").toLowerCase(); b = String(b || "").toLowerCase(); b = GUIDE_ALIAS[b] || b; return a.length > 2 && b.length > 2 && (a.includes(b) || b.includes(a) || a.split(/[ ,]/)[0] === b.split(/[ ,]/)[0]); };
  const open = (k) => !out.includes(k) && !(state.greached || {})[key + "|" + k.n];
  const pick = (fits) => marks.find((k) => fits(k) && open(k)) || null;
  for (const st of guideBlock(8)) {
    if (st.back) break;
    let m = null;
    if (st.getwp) m = pick((k) => k.toName === "Waypoint");
    if (!m && st.recipe) m = pick((k) => /crafting recipe/i.test(k.toName));
    if (!m && st.kill) m = pick((k) => same(k.toName, st.kill));
    const item = String(st.find || "").replace(/^\d+x\s*/i, "");
    if (!m && st.find) m = pick((k) => same(k.toName, item));
    if (!m && !st.enter && !st.wp && !st.town) m = pick((k) => !/^(Waypoint|Shrine|Strongbox|Vaal side area|Crafting recipe|Labyrinth trial|Special room|Quest chest|Hidden)/.test(k.toName) && k.toName.length > 4 && st.t.toLowerCase().includes(k.toName.toLowerCase()));
    if (!m && st.find && !st.kill && !marks.some((k) => same(k.toName, item))) m = pick((k) => /^Quest chest/.test(k.toName));
    if (m) out.push(m);
    if (guideIsMove(st)) break;
  }
  return out;
}
var guideHoldOf = new Map();
function guideStops2(marks, key) {
  const out = [];
  const bare = (s) => String(s || "").toLowerCase().replace(/^quest:\s*/, "").replace(/^the\s+/, "").replace(/\s+\d+$/, "").trim();
  const word = (s) => bare(s).split(/[ ,&]+/)[0];
  const same = (a, b) => { a = bare(a); b = bare(b); return a.length > 2 && b.length > 2 && (a.includes(b) || b.includes(a) || (word(a).length > 3 && word(a) === word(b))); };
  const plain = /^(Waypoint|Checkpoint|Boss|Shrine|Strongbox|Vaal side area|Crafting recipe|Labyrinth trial|Special room|Hidden|Nest|Medicine chest)/i;
  const open = (k) => !out.includes(k) && !(state.greached || {})[key + "|" + k.n];
  const pick = (fits, stay) => marks.find((k) => fits(k) && (stay ? !out.includes(k) : open(k))) || null;
  guideHoldOf = new Map();
  for (const st of guideBlock(8)) {
    if (st.back) break;
    let m = null;
    if (st.getwp) m = pick((k) => k.toName === "Waypoint");
    if (!m && st.cp) m = pick((k) => /^Checkpoint/i.test(k.toName));
    const want = st.mark || st.kill || st.find;
    const stay = !!st.kill && st.need !== "optional";
    if (!m && want) m = pick((k) => !plain.test(k.toName) && same(k.toName, want), stay);
    if (!m && st.kill && !st.side) {
      const bosses = marks.filter((k) => /^Boss( \d+)?$/i.test(k.toName));
      const at = typeof st.i === "number" ? st.i : guide.steps.indexOf(st);
      let dead = 0;
      const zoneOf = (s) => (s.enter && !/town/i.test(s.enter) ? s.enter : s.wp && !/town/i.test(s.wp) ? s.wp : "");
      let zone = "", mine = "";
      const before = [];
      for (let i = 0; i <= at && i < guide.steps.length; i++) {
        const s = guide.steps[i];
        if (guideIsMove(s)) zone = zoneOf(s);
        if (i === at) mine = zone; else if (s.kill && !s.side && (i < guide.at || guide.done[i])) before.push(zone);
      }
      if (mine) dead = before.filter((z) => z === mine).length;
      m = bosses.slice(Math.min(dead, Math.max(0, bosses.length - 1))).find((k) => !out.includes(k)) || null;
    }
    if (st.via) marks.forEach((k) => { if (open(k) && k !== m && !/^(Waypoint|Checkpoint)/i.test(k.toName) && same(k.toName, st.via)) out.push(k); });
    if (m) out.push(m);
    if (m && stay) guideHoldOf.set(m, { text: guide.steps[st.i] ? guide.steps[st.i].t : st.t, kill: st.kill });
    if (m && want && /\s\d+$/.test(m.toName)) marks.forEach((k) => { if (k !== m && open(k) && !plain.test(k.toName) && bare(k.toName) === bare(m.toName)) out.push(k); });
    if (guideIsMove(st)) break;
  }
  return out;
}
function guideBoss(st) {
  if (guide.game !== "poe2" || !st || !st.kill || st.back) return null;
  return (window.bosses2 || []).find((b) => b.guide === st.kill) || null;
}
function guideNextEnter() {
  if (!guide.on) return null;
  for (let i = guide.at, seen = 0; i < guide.steps.length && seen < 8; i++) {
    if (guide.done[i]) continue;
    seen++;
    const st = guide.steps[i];
    if (st.enter) return st.enter;
    if (st.wp || st.town) return null;
  }
  return null;
}
function guideArea(area) {
  if (!area) return;
  if (guide.game === "poe2" && guide.alias[area]) area = guide.alias[area];
  if (!guide.steps.length || !routeReady) { guide.pending = area; return; }
  if (area === guide.last) return;
  guide.last = area;
  const n = guide.steps.length;
  if (area === (guide.game === "poe2" ? "G1_1" : "1_1_1") && !(guide.game === "poe2" && guide.char2)) { guide.at = 0; guide.done = {}; guide.here = -1; keepGuide(); return; }
  if (guide.here >= 0) { guideHereSteps().forEach((i) => { guide.done[i] = 1; }); guide.here = -1; }
  guideSettle();
  let next = -1;
  for (let i = guide.at; i < n; i++) if (!guide.done[i] && guideIsMove(guide.steps[i])) { next = i; break; }
  if (next >= 0 && guideMoves(guide.steps[next], area)) {
    for (let i = guide.at; i <= next; i++) delete guide.done[i];
    guide.at = next + 1; guideSettle(); keepGuide(); return;
  }
  if (/town/i.test(area)) { keepGuide(); return; }
  let hit = -1;
  for (let i = guide.at; i < n && hit < 0; i++) if (!guide.done[i] && guide.steps[i].enter === area) hit = i;
  if (hit < 0) { keepGuide(); return; }
  let waits = -1;
  if (hit - guide.at > 20) guide.at = hit - 20;
  for (let i = guide.at; i < hit && waits < 0; i++) if (!guide.done[i] && guide.steps[i].enter && !/town/i.test(guide.steps[i].enter) && !runSeen[guide.steps[i].enter]) waits = i;
  if (waits < 0) { guide.at = hit + 1; guideSettle(); keepGuide(); return; }
  let from = waits;
  while (from > guide.at && !guideIsMove(guide.steps[from - 1])) from--;
  guide.at = from;
  guide.done[hit] = 1; guide.here = hit;
  guideSettle(); keepGuide();
}
function drawGuide() {
  const box = $("guide-card");
  if (!box) return;
  box.textContent = "";
  const away = !guide.on || (guide.steps.length > 0 && guide.at >= guide.steps.length);
  box.classList.toggle("hidden", away);
  if (guideSwitch) guideSwitch();
  if (away) return;
  const cur = guide.steps[Math.min(guide.at, guide.steps.length - 1)];
  const head = h("div", "panel-title");
  head.append(h("span", "", "Leveling Guide"), h("span", "sm-sub", !guide.steps.length ? "no route loaded" : guide.on ? (guide.game === "poe2" && cur.act > 4 ? "Interludes" : "Act " + cur.act) + " · Step " + (Math.min(guide.at, guide.steps.length - 1) + 1) + " of " + guide.steps.length : "off"));
  box.append(head);
  const rewardLine = fmRewardLine1();
  if (rewardLine) box.append(h("div", "guide-reward", rewardLine));
  if (typeof fmCoachBlock === "function") fmCoachBlock(box);
  if (guide.on) {
    const list = h("div", "guide-list");
    if (guide.at >= guide.steps.length && guide.steps.length) list.append(h("div", "guide-line first", "The route is finished"));
    if (guide.here >= 0) list.append(h("div", "guide-sub", "You are ahead of the route here. This zone's steps come first; the skipped steps are kept"));
    guideBlock(7).forEach((s, i) => {
      list.append(h("div", "guide-line" + (i === 0 ? " first" : "") + (i >= 5 ? " fm-g-more" : ""), s.t));
      if (i === 0) (s.subs || []).forEach((t) => list.append(h("div", "guide-sub", t)));
      const boss = i === 0 ? guideBoss(s) : null;
      if (boss) { list.append(h("div", "guide-boss", boss.name)); boss.tips.forEach((t) => list.append(h("div", "guide-sub", t))); }
    });
    box.append(list);
  }
  const row = h("div", "guide-buttons");
  const btn = (text, fn) => { const b = h("button", "exit-chip", text); b.addEventListener("click", () => { fn(); keepGuide(); drawGuide(); if (state.zone) drawZone(); sendOverlay(); }); row.append(b); };
  if (guide.on) {
    btn("Back a step", () => { guide.at = Math.max(0, guide.at - 1); delete guide.done[guide.at]; });
    btn("Step done", () => { const first = guideBlock(1)[0]; if (first && first.i !== guide.at) guide.done[first.i] = 1; else guide.at = Math.min(guide.steps.length, guide.at + 1); guideSettle(); });
    btn("Start of this act", () => { const a = (guide.steps[Math.min(guide.at, guide.steps.length - 1)] || {}).act; guide.at = Math.max(0, guide.steps.findIndex((s) => s.act === a)); });
    btn("Next act", () => { const a = (guide.steps[Math.min(guide.at, guide.steps.length - 1)] || {}).act; const i = guide.steps.findIndex((s) => s.act > a); if (i >= 0) guide.at = i; });
  }
  btn("Turn guide off", () => { guide.on = false; });
  box.append(row);
}
const guideMeasure = document.createElement("canvas").getContext("2d");
let guideRowsKey = "", guideRowsMemo = null;
function guideOnOverlay(g, x, y, cardW, t, measureOnly) {
  const steps = guideBlock(4);
  if (!steps.length) return 0;
  const lh = 24 * t, pad = 12 * t;
  const key = fmRewardLine() + "|" + cardW + "|" + t.toFixed(3) + "|" + steps.map((s) => (s.back ? "~" : "") + s.t).join("\n");
  if (key === guideRowsKey && guideRowsMemo) return drawGuideRows(g, x, y, cardW, t, measureOnly, guideRowsMemo, lh, pad);
  const rows = [];
  fmRewardRows(rows, cardW, t, pad);
  steps.forEach((s, i) => {
    const font = (i === 0 ? "700 " : "500 ") + 16 * t + "px 'Inter', sans-serif";
    guideMeasure.font = font;
    const words = ((i === 0 ? "" : "· ") + s.t).split(" ");
    let line = "", made = 0;
    const most = i === 0 ? 3 : 2;
    for (const word of words) {
      const next = line ? line + " " + word : word;
      if (guideMeasure.measureText(next).width > cardW - pad * 2 - (made ? 14 * t : 0) && line && made < most - 1) {
        rows.push({ text: line, font, first: i === 0, more: made > 0, back: !!s.back }); made++; line = word;
      } else line = next;
    }
    while (guideMeasure.measureText(line).width > cardW - pad * 2 - (made ? 14 * t : 0) && line.length > 8) line = line.slice(0, -2);
    rows.push({ text: line, font, first: i === 0, more: made > 0, back: !!s.back });
    const boss = i === 0 ? guideBoss(s) : null;
    if (boss) {
      const small = "500 " + 15 * t + "px 'Inter', sans-serif", room = cardW - pad * 2 - 14 * t;
      guideMeasure.font = small;
      [boss.name].concat(boss.tips).forEach((tip) => {
        let text = "", made = 0;
        for (const word of tip.split(" ")) {
          const next = text ? text + " " + word : word;
          if (guideMeasure.measureText(next).width > room && text && made < 1) { rows.push({ text, font: small, more: true, tip: true }); made++; text = word; } else text = next;
        }
        while (guideMeasure.measureText(text).width > room && text.length > 8) text = text.slice(0, -2);
        rows.push({ text, font: small, more: true, tip: true });
      });
    }
  });
  guideRowsKey = key; guideRowsMemo = rows;
  return drawGuideRows(g, x, y, cardW, t, measureOnly, rows, lh, pad);
}

function drawGuideRows(g, x, y, cardW, t, measureOnly, rows, lh, pad) {
  const hgt = Math.round(rows.length * lh + pad * 1.4);
  if (measureOnly) return hgt + Math.round(6 * t);
  g.fillStyle = OV.card;
  g.beginPath(); g.roundRect(x, y, cardW, hgt, 12 * t); g.fill();
  g.textAlign = "left";
  rows.forEach((r, i) => {
    g.fillStyle = r.reward ? "#FFB070" : r.tip ? "#9AA3B2" : r.first ? "#FFEB5A" : r.back ? "#8F97A6" : "#C9CFD8";
    g.font = r.font;
    g.fillText(r.text, x + pad + (r.more ? 14 * t : 0), y + pad * 0.7 + lh * (i + 0.72));
  });
  return hgt + Math.round(6 * t);
}
function sendGuideOverlay() {
  if (!state.overlay || !guide.inGame || !guideBlock(1).length || /^At character select|^In the lab/.test(state.zoneIdle || "")) { post({ type: "overlay", png: null }); return; }
  const size = state.sideScale || 1;
  const t = size >= 1 ? Math.min(1.1, Math.pow(size, 0.12)) : Math.max(0.75, size);
  const w = Math.round(470 * size);
  const cardW = Math.min(w, Math.round(470 * Math.max(1, t) * 1.05)), cardX = state.overlayLeft ? 0 : w - cardW;
  const c = document.createElement("canvas");
  c.width = w; c.height = guideOnOverlay(null, 0, 0, cardW, t, true);
  guideOnOverlay(c.getContext("2d"), cardX, 0, cardW, t, false);
  post({ type: "overlay", png: c.toDataURL("image/png"), scale: size });
}
(function addGuide() {
  const card = document.createElement("div");
  card.className = "panel sm-panel guide-panel"; card.id = "guide-card";
  const page = document.getElementById("page-zone");
  const planPanel = $("zone-plan") && $("zone-plan").closest(".panel");
  if (planPanel) planPanel.after(card); else page.append(card);
  const s = document.createElement("script");
  s.src = "extra/guide.js";
  s.onload = () => {
    const r = window.guideRoute || {};
    guide.steps = r.steps || []; guide.names = r.names || {};
    guide.route1 = { steps: guide.steps, names: guide.names, alias: {} };
    guide.steps.forEach((st, i) => {
      st.t = st.t.replace(/^Take Take /, "Take ").replace(/^Place Open a portal/, "Open a portal").replace(/, place Open a portal/, ", open a portal");
      if (!/^Take your portal to town$/.test(st.t)) return;
      let move = null;
      for (let j = i - 1; j >= 0 && !move; j--) if (guideIsMove(guide.steps[j])) move = guide.steps[j];
      if (!move || !(move.town || /town$/.test(move.wp || ""))) return;
      let opened = -1;
      for (let j = i - 1; j >= 0 && opened < 0; j--) if (/open a portal here/i.test(guide.steps[j].t)) opened = j;
      let area = null;
      for (let j = opened; j >= 0 && !area; j--) if (guide.steps[j].enter) area = guide.steps[j].enter;
      if (opened < 0 || !area) return;
      st.t = "Take your portal back to " + (guide.names[area] || "where you opened it");
      delete st.town; st.enter = area;
    });
    guide.steps.forEach((st) => { if (/Cathedral Apex, kill Plaguewing/.test(st.t)) { st.t = "Kill Plaguewing and free Bannon, near the end of the zone on the way to The Ravaged Square"; st.subs = []; } });
    guideUseRoute();
    if (state.zone && state.zone.data && state.zone.data.area !== guide.last) guideArea(state.zone.data.area);
    guideCatchUp();
    drawGuide();
    if (state.zone) drawZone();
    sendOverlay();
  };
  document.head.append(s);
  const s2 = document.createElement("script");
  s2.src = "extra/guide2.js";
  const s3 = document.createElement("script");
  s3.src = "extra/bosses2.js";
  s3.onload = () => { if (guide.game === "poe2") { guideRowsKey = ""; drawGuide(); sendOverlay(); } };
  document.head.append(s3);
  s2.onload = () => {
    const r = window.guideRoute2 || {};
    guide.route2 = { steps: r.steps || [], names: r.names || {}, alias: r.alias || {} };
    if (guide.game !== "poe2") return;
    guideUseRoute();
    if (state.zone && state.zone.data && state.zone.data.area !== guide.last) guideArea(state.zone.data.area);
    guideCatchUp(); drawGuide(); if (state.zone) drawZone(); sendOverlay();
  };
  document.head.append(s2);
  drawGuide();
})();
function guideUseRoute() {
  const r = guide.game === "poe2" ? guide.route2 : guide.route1;
  guide.steps = r ? r.steps : []; guide.names = r ? r.names : {}; guide.alias = (r && r.alias) || {};
  guideRowsKey = "";
}
function guideSetGame(game) {
  if (game === guide.game) return false;
  keepGuide();
  guide.game = game;
  guide.pending = null;
  guideLoadState();
  guideUseRoute();
  return true;
}

const NOTE_GROUPS = [
  { id: "map", name: "In the map", hint: "", color: "#E8B45A", items: [["Beyond", "Beyond"], ["Delirium", "Delirium"], ["Eagon (memory tear)", "Eagon"], ["Eldritch altar", "Eldritch altar"], ["Essence", "Essence"], ["Harbinger", "Harbinger"], ["Harvest", "Harvest"],
    ["Mirage", "Mirage"], ["Delve", "Niko"], ["Rogue exile", "Rogue exile"], ["Sentinel", "Sentinel"], ["Mercenary", "Mercenary"], ["Deepwater", "Deepwater"], ["Forbidden Tome", "Sanctum"], ["Heist", "Heist"], ["Legion", "Legion"], ["Abyss", "Abyss"], ["Breach", "Breach"], ["Blight", "Blight"], ["Expedition", "Expedition"], ["Ritual", "Ritual"], ["Ultimatum", "Ultimatum"], ["Bestiary", "Einhar"], ["Incursion", "Alva"], ["Metamorph", "Metamorph"], ["Memory tear", "Memory tear"], ["Starfall crater", "Starfall crater"], ["Strongbox", "Strongbox"], ["Tormented spirit", "Tormented spirit"], ["Wildwood", "Wildwood"]] },
  { id: "side", name: "Side areas", hint: "", color: "#8E6CF0", items: [["Trial of Ascendancy", "Trial"], ["Abyssal depths", "Abyssal depths"], ["Went into a side area", "I went in"]] },
  { id: "betrayal", name: "Betrayal", hint: "Usually 3 of the 4", color: "#E5484D", items: [["Fortification", "Fortification"], ["Research lab", "Research lab"], ["Transportation", "Transportation"], ["Intervention", "Intervention"]] },
  { id: "ore", name: "Ore type", hint: "Tick each kind you saw", color: "#C98A4B", items: [["Ore: Crimson Iron", "Crimson Iron"], ["Ore: Orichalcum", "Orichalcum"], ["Ore: Petrified Amber", "Petrified Amber"], ["Ore: Bismuth", "Bismuth"], ["Ore: Verisium", "Verisium"]] },
];
const CLEARED = "Cleared the whole map: nothing else in it";
let notesSeen = [];
let notesAuto = [];
let notesSeed = 0;
let notesArea = "";
function notesImplied(a) {
  a = a.filter((x) => x !== "Ore" && x !== "Shrines");
  if (a.some((x) => x.startsWith("Ore: "))) a.push("Ore");
  if (a.some((x) => /^Shrines: [1-9]/.test(x))) a.push("Shrines");
  return a;
}
function prettyArea(a) { return (a || "").replace(/^MapWorlds/, "").replace(/([a-z])([A-Z])/g, "$1 $2"); }
function drawMapNotes(m) {
  const box = document.getElementById("map-notes");
  if (!box) return;
  box.classList.toggle("hidden", !m.show);
  notesSeen = m.show ? (m.seen || []) : [];
  if (typeof testRun !== "undefined" && testRun) drawTestRun(testRun);
  if (!m.show) return;
  notesAuto = m.auto || [];
  notesArea = m.area || notesArea;
  notesSeed = m.seed || notesSeed;
  renderMapNotes();
}
function renderMapNotes() {
  const box = document.getElementById("map-notes");
  const save = () => { post({ type: "mapnotesset", seen: (notesSeen = notesImplied(notesSeen)) }); renderMapNotes(); };
  const toggle = (tag) => { notesSeen = notesSeen.includes(tag) ? notesSeen.filter((x) => x !== tag) : [...notesSeen, tag]; save(); };
  box.textContent = "";
  const head = h("div", "mn-head");
  const title = h("div", "mn-title");
  title.append(h("div", "mn-eyebrow", "Map notes · " + prettyArea(notesArea)));
  const ticks = notesSeen.length;
  const pill = h("div", "mn-saved" + (ticks ? " on" : ""), ticks ? "✓ Saved · " + ticks + " noted" : "Tick what you see");
  const z = state.zone && state.zone.seed === notesSeed ? state.zone.data : null;
  const pills = h("div", "mn-pills");
  if (z) pills.append(h("div", "mn-engine" + (z.matched ? " ok" : ""), z.matched ? "✓ Map matched" : "We're still learning this map: your ticks help"));
  pills.append(pill);
  head.append(title, pills);
  box.append(head);
  const quick = h("div", "mn-quick");
  const shrines = h("div", "mn-block");
  shrines.append(h("div", "mn-block-label", "Shrines"));
  const seg = h("div", "mn-seg");
  ["0", "1", "2", "3", "4", "5+"].forEach((n) => {
    const tag = "Shrines: " + n;
    const b = h("button", "mn-seg-btn" + (notesSeen.includes(tag) ? " on" : ""), n); b.type = "button";
    b.addEventListener("click", () => { const had = notesSeen.includes(tag); notesSeen = notesSeen.filter((x) => !x.startsWith("Shrines: ")); if (!had) notesSeen.push(tag); save(); });
    seg.append(b);
  });
  shrines.append(seg);
  const threads = h("div", "mn-block");
  threads.append(h("div", "mn-block-label", "Threads in the device"));
  const tseg = h("div", "mn-seg");
  ["0", "1", "2", "3", "4", "5", "6", "7", "8"].forEach((n) => {
    const tag = "Thread count: " + n;
    const b = h("button", "mn-seg-btn" + (notesSeen.includes(tag) ? " on" : ""), n); b.type = "button";
    b.addEventListener("click", () => { const had = notesSeen.includes(tag); notesSeen = notesSeen.filter((x) => !x.startsWith("Thread count: ")); if (!had) notesSeen.push(tag); save(); });
    tseg.append(b);
  });
  threads.append(tseg);
  const cleared = h("button", "mn-cleared" + (notesSeen.includes(CLEARED) ? " on" : "")); cleared.type = "button";
  const check = h("span", "mn-check", notesSeen.includes(CLEARED) ? "✓" : "");
  const ct = h("span", "mn-cleared-text");
  ct.append(h("b", "", "I cleared the whole map"), h("span", "", notesSeen.includes(CLEARED) ? "We know nothing else was in this map" : "Tick this when you've seen every part of it: anything not ticked was not there"));
  cleared.append(check, ct);
  cleared.addEventListener("click", () => toggle(CLEARED));
  box.append(cleared);
  box.append(shrines);
  const grid = h("div", "mn-grid");
  NOTE_GROUPS.forEach((g) => {
    const card = h("div", "mn-card");
    card.style.setProperty("--accent", g.color);
    const ch = h("div", "mn-card-head");
    const count = g.items.filter(([tag]) => notesSeen.includes(tag)).length;
    ch.append(h("span", "mn-dot"), h("span", "mn-card-name", g.name), h("span", "mn-card-hint", count ? count + " noted" : g.hint));
    card.append(ch);
    const tiles = h("div", "mn-tiles");
    const first = ["Thread already on the map", "I added a thread"], last = ["Went into a side area", "Thread: other"];
    const sorted = [...g.items.filter(([t]) => first.includes(t)),
      ...g.items.filter(([t]) => !first.includes(t) && !last.includes(t)).sort((a, b) => a[1].localeCompare(b[1])),
      ...g.items.filter(([t]) => last.includes(t))];
    sorted.forEach(([tag, label]) => {
      const t = h("button", "mn-tile" + (notesSeen.includes(tag) ? " on" : "")); t.type = "button";
      t.append(h("span", "mn-tick", notesSeen.includes(tag) ? "✓" : ""), h("span", "", label));
      if (notesAuto.includes(tag) && notesSeen.includes(tag)) { t.append(h("span", "mn-auto", "auto")); t.title = "Ticked from the game log"; }
      t.addEventListener("click", () => toggle(tag));
      tiles.append(t);
    });
    card.append(tiles);
    grid.append(card);
  });
  box.append(grid);
}

function askMapCleared(m) {
  let pop = document.getElementById("map-left");
  if (!pop) { pop = h("div", "welcome hidden"); pop.id = "map-left"; document.body.append(pop); }
  pop.textContent = "";
  const box = h("div", "welcome-box ml-box");
  const name = prettyArea(m.area);
  box.append(h("div", "welcome-sub", "Map notes"), h("div", "welcome-title", "Did you clear " + name + "?"),
    h("p", "welcome-lead", "Clearing it all tells us that anything you didn't tick wasn't in the map"));
  const answer = (a) => { pop.classList.add("hidden"); if (a !== "still") post({ type: "mapleftanswer", seed: m.seed, answer: a }); };
  const opts = h("div", "ml-opts");
  [["cleared", "✓", "Yes, I cleared it all", "Nothing else was in the map", "ml-yes"],
    ["notcleared", "–", "No, not all of it", "Some of it I didn't see", "ml-no"],
    ["still", "↻", "Still going", "Just portalled out. Ask me again next time", "ml-still"]].forEach(([a, icon, title, note, cls]) => {
    const b = h("button", "ml-opt " + cls); b.type = "button";
    const t = h("span", "ml-text"); t.append(h("b", "", title), h("span", "", note));
    b.append(h("span", "ml-icon", icon), t);
    b.addEventListener("click", () => answer(a));
    opts.append(b);
  });
  box.append(opts);
  pop.append(box);
  pop.classList.remove("hidden");
}

(function addIncursionPage() {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-incursion";
  page.innerHTML =
    '<div class="page-head"><div><div class="eyebrow">Alva</div><h1>Incursion Temples</h1>' +
    '<p class="lead" id="inc-lead">Open the Temple of Atzoatl screen in game (Ctrl + click Alva, or your Incursion map key). Then press the Fate Cards key (<span class="fm-key">Ctrl</span>): First Mate reads it once and tells you what to kill and which door to open</p></div></div>' +
    '<div class="inc-wrap"><div class="inc-main"><div class="panel inc-advice hidden" id="inc-advice"></div>' +
    '<div class="panel inc-temple"><div class="inc-map" id="inc-map"></div><div class="inc-foot" id="inc-foot"></div></div>' +
    '<div class="panel inc-plan hidden" id="inc-plan"></div></div>' +
    '<div class="panel inc-side"><div class="panel-title">What each room line is worth to you</div><div id="inc-worth"></div></div></div>';
  const atlasPage = document.getElementById("page-atlas");
  (atlasPage || document.querySelector(".page:last-of-type")).after(page);
  const button = h("button", "nav");
  button.dataset.page = "incursion"; button.title = "Incursion Temples";
  button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M8 1.5 14.5 13h-13zM5 13V9.5h6V13M8 5.2v2.3"/></svg>';
  button.append(h("span", "", "Incursion Temples"));
  button.addEventListener("click", () => { showPage("incursion", "Mechanics", "Incursion Temples"); post({ type: "incursionget" }); });
  const groups = [...document.querySelectorAll("#nav .group")];
  const league = groups.find((g) => ["League", "Mechanics"].includes((g.querySelector(".group-label") || {}).textContent));
  (league || groups[1] || document.getElementById("nav")).append(button);
})();

const inc = { last: null, chains: [], powerStruggle: 1 };
function incDraw() {
  const m = inc.last, map = $("inc-map"), adv = $("inc-advice"), foot = $("inc-foot");
  if (!map) return;
  map.textContent = ""; foot.textContent = "";
  if (!m || !m.rooms || !m.rooms.length) {
    adv.classList.add("hidden");
    map.append(h("div", "inc-empty", "No temple read yet. Open the Temple of Atzoatl screen in the game and it appears here"));
    return;
  }
  adv.textContent = "";
  if (m.headline) {
    adv.classList.remove("hidden");
    adv.append(h("div", "inc-k", "This incursion: " + m.offered), h("div", "inc-head", m.headline), h("div", "inc-why", m.why));
    if (m.door) adv.append(h("div", "inc-door", m.door));
    const opts = h("div", "inc-opts");
    (m.options || []).forEach((o) => {
      const best = Math.max(...m.options.map((x) => x.score)) === o.score;
      const row = h("div", "inc-opt" + (best ? " best" : ""));
      row.append(h("b", "", "Kill " + o.kill), h("span", "", o.result), h("i", "", "worth " + o.score));
      opts.append(row);
    });
    adv.append(opts);
  } else { adv.classList.add("hidden"); }
  const s = m.scale || 1, xs = m.rooms.map((r) => r.x / s), ys = m.rooms.map((r) => r.y / s);
  const x0 = Math.min(...xs) - 130, y0 = Math.min(...ys) - 70, w = Math.max(...xs) - x0 + 130, hgt = Math.max(...ys) - y0 + 70;
  map.style.aspectRatio = w + " / " + hgt;
  const svg = document.createElementNS("http://www.w3.org/2000/svg", "svg");
  svg.setAttribute("viewBox", "0 0 " + w + " " + hgt); svg.classList.add("inc-lines");
  (m.doors || []).forEach(([a, b]) => {
    const l = document.createElementNS("http://www.w3.org/2000/svg", "line");
    l.setAttribute("x1", xs[a] - x0); l.setAttribute("y1", ys[a] - y0); l.setAttribute("x2", xs[b] - x0); l.setAttribute("y2", ys[b] - y0);
    svg.append(l);
  });
  map.append(svg);
  m.rooms.forEach((r, i) => {
    const tile = h("div", "inc-room" + (r.name === m.offered ? " offered" : "") + (r.worth >= 9 ? " top" : r.worth >= 6 ? " good" : r.chain ? " low" : " plain"));
    tile.style.left = ((xs[i] - x0) / w * 100) + "%"; tile.style.top = ((ys[i] - y0) / hgt * 100) + "%";
    tile.append(h("b", "", r.name));
    if (r.chain) tile.append(h("span", "", "Tier " + r.tier + (r.tier < 3 ? " · towards " + r.top : "")));
    else tile.append(h("span", "", r.name === "Entrance" || r.name === "Apex of Atzoatl" ? "" : "empty: any architect can build here"));
    if (r.gives) tile.title = r.gives;
    map.append(tile);
  });
  const plan = $("inc-plan"); plan.textContent = "";
  if ((m.odds && m.odds.length) || (m.protect && m.protect.length) || (m.doorsNeeded && m.doorsNeeded.length)) {
    plan.classList.remove("hidden");
    plan.append(h("div", "panel-title", "The plan for this temple"));
    if (m.tip) plan.append(h("div", "inc-tip", m.tip));
    const cols = h("div", "inc-cols");
    const odds = h("div", "inc-col"); odds.append(h("div", "inc-k", "Chance of ending at tier 3, reachable"));
    (m.odds || []).forEach((o) => { const r = h("div", "inc-odd"); const bar = h("i", ""); bar.style.width = Math.max(2, o.percent) + "%"; r.append(h("b", "", o.room), h("span", "", o.percent + "%"), bar); odds.append(r); });
    if (!(m.odds || []).length) odds.append(h("div", "inc-none", "Nothing likely yet"));
    const keep = h("div", "inc-col"); keep.append(h("div", "inc-k", "Never kill (they aren't in the temple yet)"));
    (m.protect || []).forEach((t) => keep.append(h("div", "inc-line", t)));
    if (!(m.protect || []).length) keep.append(h("div", "inc-none", "No one to protect"));
    if ((m.killed || []).length) { keep.append(h("div", "inc-k inc-gap", "Already killed this temple")); m.killed.forEach((t) => keep.append(h("div", "inc-line dead", t))); }
    const doors = h("div", "inc-col"); doors.append(h("div", "inc-k", "Doors still to open, most useful first"));
    (m.doorsNeeded || []).forEach((t) => doors.append(h("div", "inc-line", t)));
    if (!(m.doorsNeeded || []).length) doors.append(h("div", "inc-none", "Every room worth reaching is connected"));
    cols.append(odds, keep, doors);
    plan.append(cols, h("div", "inc-note", "Worked out by playing the rest of this temple 1,500 times for each choice. It assumes every unfinished room is equally likely to come up, and about one Stone of Passage per incursion"));
  } else { plan.classList.add("hidden"); }
  foot.append(h("span", "", (m.remaining >= 0 ? m.remaining + " incursions remaining" : "") + (m.at ? " · read at " + m.at : "")),
    h("span", "inc-legend", "Lines are open doors. Gold rooms are your top targets"));
}
function incWorth() {
  const box = $("inc-worth");
  if (!box) return;
  box.textContent = "";
  const ps = h("div", "inc-ps");
  ps.append(h("div", "inc-ps-title", "Your Power Struggle atlas passive"));
  const sw = h("div", "mode-switch"); sw.setAttribute("role", "group"); sw.setAttribute("aria-label", "Power Struggle");
  [[1, "Visitor kill: one more tier"], [2, "Resident kill: tier is kept"], [0, "Not taken"]].forEach(([v, text]) => {
    const b = h("button", "mode" + (inc.powerStruggle === v ? " active" : ""), text); b.type = "button";
    b.addEventListener("click", () => { inc.powerStruggle = v; post({ type: "incursionworth", key: "_powerStruggle", worth: v }); incWorth(); });
    sw.append(b);
  });
  ps.append(sw, h("div", "inc-ps-note", inc.powerStruggle === 1 ? "A tier 1 room goes straight to tier 3 when you kill the visitor" : inc.powerStruggle === 2 ? "A room built by killing the resident starts at the old room's tier" : "One tier per visitor kill, a changed room starts at tier 1"));
  box.append(ps);
  inc.chains.slice().sort((a, b) => b.worth - a.worth).forEach((c) => {
    const row = h("label", "inc-w");
    const name = h("span", "inc-w-name"); name.append(h("b", "", c.rooms[2]), h("i", "", c.architect + " · " + c.gives));
    const num = h("output", "", String(c.worth));
    const slider = document.createElement("input"); slider.type = "range"; slider.min = "0"; slider.max = "10"; slider.value = String(c.worth);
    slider.addEventListener("input", () => { num.textContent = slider.value; });
    slider.addEventListener("change", () => { c.worth = +slider.value; post({ type: "incursionworth", key: c.key, worth: c.worth }); });
    row.append(name, slider, num);
    box.append(row);
  });
}
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (m && m.type === "incursion") { inc.last = m.remaining === -1 && !m.rooms ? inc.last : m; incDraw(); }
    if (m && m.type === "incursionworth") { inc.chains = m.chains || []; inc.powerStruggle = m.powerStruggle === undefined ? 1 : m.powerStruggle; incWorth(); incDraw(); }
  });
}

(function addCharacterLine() {
  const page = $("page-zone");
  if (!page) return;
  const panel = h("div", "panel char-panel");
  panel.id = "char-panel";
  page.append(panel);
  let last = null, open = false;
  const draw = () => {
    const m = last;
    panel.textContent = "";
    if (!m) return;
    const asking = m.status === "ask";
    panel.classList.toggle("ask", asking);
    const row = h("div", "char-row");
    if (asking) {
      row.append(h("span", "char-q", m.note || "Which character is this?"));
    } else if (m.current) {
      row.append(h("span", "", "Playing as "), h("b", "", m.current.name));
      const meta = [m.current.cls, m.current.level ? "level " + m.current.level : "", m.current.league || ""].filter(Boolean).join(" · ");
      if (meta) row.append(h("span", "char-meta", meta));
      if (m.status === "switched" && m.note) row.append(h("span", "char-note", "Switched: " + m.note));
    } else {
      row.append(h("span", "char-q", "Which character are you playing?"));
    }
    const change = h("button", "chip char-change", open || asking ? "Close" : "Change");
    change.type = "button";
    change.addEventListener("click", () => { open = !(open || asking); if (asking) { last.status = "ok"; } draw(); });
    if (m.current || open) row.append(change);
    panel.append(row);
    if (!asking && m.current && m.current.questsMissing && m.current.questsMissing.length) {
      const q = h("div", "char-row char-quests");
      q.append(h("span", "char-q", "Missing quest passives: "));
      q.append(h("span", "", m.current.questsMissing.map((x) => x.quest + (x.act ? " (Act " + x.act + ")" : "")).join(", ")));
      panel.append(q);
    }
    if (!(open || asking || !m.current)) return;
    const pick = h("div", "char-pick");
    const names = (asking && m.ask && m.ask.length ? m.ask : (m.list || []).map((c) => c.name)).filter((n) => n.indexOf(" (earlier, ") < 0);
    const byName = new Map((m.list || []).map((c) => [c.name, c]));
    names.slice(0, 12).forEach((n) => {
      const c = byName.get(n) || { name: n };
      const b = h("button", "chip", c.name);
      b.type = "button";
      const meta = [c.cls, c.level ? c.level : ""].filter(Boolean).join(" ");
      if (meta) b.append(h("small", "", meta));
      b.addEventListener("click", () => { open = false; post({ type: "charpick", name: c.name }); });
      pick.append(b);
    });
    panel.append(pick);
    const add = h("div", "char-add");
    const name = h("input"); name.type = "text"; name.placeholder = "Another character's name"; name.maxLength = 23;
    const cls = h("input"); cls.type = "text"; cls.placeholder = "Class"; cls.maxLength = 30; cls.size = 12;
    const lvl = h("input"); lvl.type = "number"; lvl.placeholder = "Level"; lvl.min = "1"; lvl.max = "100"; lvl.style.width = "80px";
    const LEAGUES = ["Trade", "SSF", "Hardcore", "HC SSF", "Ruthless", "Standard", "Private"];
    const lg = document.createElement("select"); lg.className = "char-league";
    [["", "League"]].concat(LEAGUES.map((x) => [x, x])).forEach(([v, t]) => { const o = document.createElement("option"); o.value = v; o.textContent = t; lg.append(o); });
    const ok = h("button", "chip", "Add"); ok.type = "button";
    ok.addEventListener("click", () => {
      if (!name.value.trim()) { name.focus(); return; }
      open = false;
      post({ type: "charadd", name: name.value.trim(), cls: cls.value.trim(), level: lvl.value ? +lvl.value : undefined, league: lg.value || undefined });
    });
    if (m.current && !asking) {
      const cur = h("div", "char-add");
      const cl = document.createElement("select"); cl.className = "char-league";
      [["", "League for " + m.current.name]].concat(LEAGUES.map((x) => [x, x])).forEach(([v, t]) => { const o = document.createElement("option"); o.value = v; o.textContent = t; if (v === (m.current.league || "")) o.selected = true; cl.append(o); });
      cl.addEventListener("change", () => post({ type: "charleague", league: cl.value }));
      cur.append(cl);
      panel.append(cur);
    }
    add.append(name, cls, lvl, lg, ok, h("span", "char-key", "Or press Ctrl+Shift+C with the character panel or the character select screen open: First Mate reads the name, level and class once"));
    panel.append(add);
  };
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (m && m.type === "character") { last = m; if (m.status === "ask") open = false; draw(); }
    });
  }
})();

window.fmSignIn = (el, { waiting = false, error = null, onSignIn, onHelp, img = "signin-plan.jpg", icon = "signin-icon.svg" } = {}) => {
  let s = el.querySelector(".fsi");
  if (!s) {
    const D = "M-41 292L20 248L32 242L48 235L52 233L68 214L193 123L197 118L199 114L199 111L198 107L194 100L181 89L179 84L179 81L181 76L185 71L193 66L202 63L208 63L217 63L224 66L231 69L420 205";
    s = document.createElement("div"); s.className = "fsi";
    s.innerHTML = `<div class="fsi-s"><div class="fsi-z"><svg viewBox="0 0 558 651" preserveAspectRatio="xMaxYMin slice" aria-hidden="true"><image width="558" height="651"/><path d="${D}" pathLength="100" fill="none" stroke="#fff" stroke-width="9" stroke-linecap="round" stroke-linejoin="round" stroke-dasharray="9 200"/><circle r="13" fill="#fff" stroke="#0B0906" stroke-width="5"/><g class="fsi-b"><rect x="372" y="108" width="173" height="52" rx="10"/><text x="458.5" y="145" text-anchor="middle">Blackjaw</text></g></svg></div>
<div class="fsi-l"><img alt="">First Mate</div><h1>Your Discord is your First&nbsp;Mate account</h1>
<button class="fsi-go" type="button"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M19.5 5.5A16 16 0 0 0 15.6 4.3l-.5 1a14.8 14.8 0 0 0-6.2 0l-.5-1a16 16 0 0 0-3.9 1.2C2 9.2 1.3 12.8 1.6 16.3a16 16 0 0 0 4.8 2.4l1-1.6a10 10 0 0 1-1.6-.8l.4-.3a11.4 11.4 0 0 0 11.6 0l.4.3a10 10 0 0 1-1.6.8l1 1.6a16 16 0 0 0 4.8-2.4c.4-4-.6-7.6-2.9-10.8ZM8.9 14.2c-.9 0-1.7-.9-1.7-2s.7-2 1.7-2 1.7.9 1.7 2-.7 2-1.7 2Zm6.2 0c-.9 0-1.7-.9-1.7-2s.7-2 1.7-2 1.7.9 1.7 2-.7 2-1.7 2Z"/></svg><span></span></button>
<p class="fsi-r"><b>Required</b><span>No email, no new password</span></p><p class="fsi-m">Stay in our Discord and you stay signed in</p>
<p class="fsi-e" role="alert" hidden></p><button class="fsi-h" type="button" hidden>Get Help</button></div>`;
    s.querySelector("image").setAttribute("href", img);
    s.querySelector("img").src = icon;
    el.append(s);
    const path = s.querySelector(".fsi-z path"), dot = s.querySelector("circle"), still = matchMedia("(prefers-reduced-motion:reduce)").matches;
    let on = false, len = 0;
    const set = (k) => { path.style.strokeDashoffset = 9 - 100 * k; path.style.opacity = k > 0 && k < 1 ? .85 : 0; const q = path.getPointAtLength(len * k); dot.setAttribute("transform", `translate(${q.x} ${q.y})`); };
    const step = (t) => { if (!on || !s.isConnected) return; set(Math.min(1, Math.max(0, (t / 1000 % 7 - .6) / 4.8))); requestAnimationFrame(step); };
    new IntersectionObserver((es) => {
      const was = on; on = es[es.length - 1].isIntersecting;
      if (!on || was) return;
      len = path.getTotalLength(); set(0);
      if (!still) requestAnimationFrame(step);
    }).observe(s);
  }
  const go = s.querySelector(".fsi-go"), why = s.querySelector(".fsi-e"), help = s.querySelector(".fsi-h");
  go.querySelector("span").textContent = waiting ? "Waiting For Discord" : "Sign In With Discord";
  go.onclick = () => { if (onSignIn) onSignIn(); };
  if (why.textContent !== (error || "")) why.textContent = error || "";
  why.hidden = help.hidden = !error;
  help.onclick = () => { if (onHelp) onHelp(); };
};

const fmGateBox = { el: null, on: false, st: null, failed: null };
const FM_GATE_HELP = ["support", "ideas", "feedback"];
function fmGate(m) {
  const G = fmGateBox;
  if (m) { if (G.st && G.st.tooLong && !m.tooLong) G.failed = null; G.st = m; if (m.error) G.failed = m.error; else if (m.signingIn) G.failed = null; }
  if (!G.st) return;
  const was = G.on, on = !G.st.joined && !G.st.unofficial;
  document.documentElement.classList.toggle("fm-gated", on);
  document.documentElement.classList.toggle("fm-unofficial", !!G.st.unofficial);
  if (on && !was && FM_GATE_HELP.includes(currentPage)) showPage("zone", "Zones", "Zones");
  G.on = on;
  if (!on) G.failed = null;
  fmGateDraw();
}
function fmGateDraw() {
  const G = fmGateBox, show = G.on && !FM_GATE_HELP.includes(currentPage);
  if (!G.el) {
    if (!show) return;
    G.el = h("div", "fm-gate"); G.el.id = "fm-gate";
    document.body.append(G.el);
  }
  const el = G.el, st = G.st;
  el.classList.toggle("hidden", !show);
  [...document.body.children].forEach((c) => { if (c !== el && c.tagName !== "SCRIPT") c.inert = show; });
  if (!show) return;
  fmSignIn(el, {
    waiting: st.signingIn, error: G.failed, img: "extra/signin-plan.jpg", icon: "extra/signin-icon.svg",
    onSignIn: () => post({ type: "fmsignin" }), onHelp: () => showPage("support", "Help", "Support"),
  });
}
const fmGateShowPage = showPage;
showPage = function (id, section, name) {
  if (fmGateBox.on && FM_GATE_HELP.includes(currentPage) && !FM_GATE_HELP.includes(id) && !(navigator.userActivation && navigator.userActivation.isActive)) return;
  fmGateShowPage(id, section, name);
  if (fmGateBox.on) fmGateDraw();
};
function fmDiscordWord(m) {
  const b = $("side-discord"), w = b && b.querySelector("span");
  if (!w) return;
  const on = !!(m.joined && m.signedIn);
  if (!b.dataset.fm) b.addEventListener("click", (e) => { if (b.dataset.fm === "open") { e.stopImmediatePropagation(); post({ type: "fmdiscord" }); } }, true);
  b.dataset.fm = on ? "open" : "join";
  w.removeAttribute("data-i18n"); b.removeAttribute("data-i18n-title");
  w.textContent = b.title = on ? "Open Discord" : "Join Our Discord";
}
(function addSharing() {
  const page = $("page-zone");
  if (!page) return;
  const card = h("div", "panel fm-share hidden");
  card.id = "fm-share";
  const head = page.querySelector(".page-head");
  (head || page.firstChild).after(card);
  let st = { agreed: false, joined: false, online: true, error: null };
  const draw = () => {
    card.textContent = "";
    if (st.unofficial) {
      card.classList.remove("hidden");
      card.append(h("div", "panel-title", "Unofficial Build"), h("p", "fm-share-text", st.unofficial));
      return;
    }
    const need = !st.joined;
    card.classList.toggle("hidden", need || !st.error);
    if (st.error) card.append(h("p", "fm-share-error", st.error));
  };
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (m && m.type === "updateprogress") fmUpdateWord(String(m.s || ""));
      if (m && m.type === "updatelater" && fmUpdLast.startsWith("ready:")) fmUpdateWord(m.failed ? "failed:Could not restart. Close First Mate and open it again" : "failed:It goes in when this run ends");
      if (m && m.type === "checked" && /^(ready:|download:|failed:)/.test(fmUpdLast)) { const keep = fmUpdLast; setTimeout(() => fmUpdateWord(keep), 2600); }
      if (m && m.type === "fmopen" && typeof fmSetGame === "function") fmSetGame(m.game);
      if (m && m.type === "fmstate") { st = m; draw(); fmGate(m); fmDiscordWord(m); fmFirst.st = m; fmFirstRun(); }
    });
  }
  const settings = $("page-settings");
  if (settings) {
    const panels = settings.querySelectorAll(".panel");
    const zonesPanel = [...panels].find((p) => (p.querySelector(".panel-title") || {}).textContent === "Zones");
    if (zonesPanel) {
      const acct = h("div", "row");
      const acctText = h("span", "row-text");
      const acctLabel = h("span", "row-label", "Discord account");
      const acctNote = h("span", "row-note", "Not signed in");
      acctText.append(acctLabel, acctNote);
      const out = h("button", "btn", "Sign Out");
      out.type = "button";
      out.addEventListener("click", () => post({ type: "fmsignout" }));
      acct.id = "row-discord"; acct.append(acctText, out);
      zonesPanel.append(acct);
      window.chrome && window.chrome.webview && window.chrome.webview.addEventListener("message", (e) => {
        const m = e.data;
        if (!m || m.type !== "fmstate") return;
        acctNote.textContent = m.unofficial ? "Unofficial build: there is no sign-in" : m.signedIn ? "Signed in as " + (m.name || "you") + (m.beta ? "" : " · Not in our Discord") : "Not signed in";
        out.classList.toggle("hidden", !m.signedIn || !!m.unofficial);
      });
    }
  }
  draw();
  post({ type: "fmhello" });
})();

(function addMapNotes() {
  const sub = $("zone-sub");
  if (!sub) return;
  const line = h("div", "fm-notes hidden");
  line.id = "fm-notes";
  (sub.closest(".panel-title") || sub).after(line);
  const maps = h("span", "fm-maps hidden");
  sub.after(maps);
  let seed = 0;
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (!m) return;
      if (m.type === "zone" && m.seed !== seed) { line.classList.add("hidden"); line.textContent = ""; }
      if (m.type === "fmmaps") {
        const n = m.today || 0, nth = n % 10 === 1 && n % 100 !== 11 ? "st" : n % 10 === 2 && n % 100 !== 12 ? "nd" : n % 10 === 3 && n % 100 !== 13 ? "rd" : "th";
        maps.textContent = n ? n + nth + " map today" : "";
        maps.classList.toggle("hidden", !n);
      }
      if (m.type === "fmnotes") {
        seed = m.seed;
        const n = (m.notes || []);
        line.classList.toggle("hidden", !n.length || !state.zone || state.zone.seed !== m.seed);
        line.textContent = n.length ? "In this zone: " + n.join(" · ") : "";
      }
    });
  }
})();

(function addDecksPage() {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-decks";
  page.innerHTML = '<div class="page-head"><div><div class="eyebrow">Mechanics</div><h1>Stacked Decks</h1>' +
    '<p class="lead">Every card you draw from a Stacked Deck, with what it’s worth today</p></div></div>' +
    '<div class="panel"><div class="dk-totals" id="dk-totals"></div></div><div class="panel"><div class="panel-title">Cards</div><div class="dk-list" id="dk-list"></div></div>';
  const last = document.querySelector(".page:last-of-type");
  last.after(page);
  const button = h("button", "nav");
  button.dataset.page = "decks"; button.title = "Stacked Decks";
  button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M4 3h7v10H4z"/><path d="M6 1.5h7v10"/></svg>';
  button.append(h("span", "", "Stacked Decks"));
  button.addEventListener("click", () => showPage("decks", "Mechanics", "Stacked Decks"));
  const inc = document.querySelector('#nav .nav[data-page="incursion"]');
  if (inc) inc.after(button);
  const fmt = (c) => (c >= 100 ? Math.round(c).toLocaleString() : c.toFixed(1)) + "c";
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (!m || m.type !== "fmdecks") return;
      const totals = $("dk-totals"), list = $("dk-list");
      totals.textContent = ""; list.textContent = "";
      if (!m.ready) { totals.textContent = "Reading your log…"; return; }
      const worth = (cards, key) => cards.reduce((s, c) => s + c[key] * c.chaos, 0);
      const row = (label, n, value) => {
        const r = h("div", "dk-total");
        r.append(h("b", "", String(n)), h("span", "", label), h("span", "dk-val", value > 0 ? fmt(value) + (m.deck > 0 && n > 0 ? " · " + fmt(value / n) + " a deck, a deck costs " + fmt(m.deck) : "") : ""));
        return r;
      };
      totals.append(row("today", m.today, worth(m.cards, "today")), row("all time", m.all, worth(m.cards, "all")));
      m.cards.filter((c) => c.all > 0).slice(0, 60).forEach((c) => {
        const r = h("div", "dk-card");
        r.append(h("span", "dk-name", c.card), h("span", "dk-n", (c.today ? c.today + " today · " : "") + c.all + " in all"), h("span", "dk-val", c.chaos > 0 ? fmt(c.chaos) + " each" : ""));
        list.append(r);
      });
    });
  }
})();

var fmRewards = { known: false, missing: [], bandit: false, area: null, leaving: null, line: "" };
function fmRewardLeaving() {
  if (fmRewards.leaving) return fmRewards.leaving;
  const r = guide.route1;
  if (!r || !r.steps || !r.steps.length) return null;
  const enters = {};
  r.steps.forEach((s) => { if (s.enter) (enters[s.act] = enters[s.act] || []).push(s.enter); });
  const out = {};
  for (let a = 1; a <= 10; a++) {
    (enters[a] || []).slice(-2).forEach((z) => { out[z] = a; });
    const first = (enters[a + 1] || []).find((z) => !/town/i.test(z));
    if (first && !(first in out)) out[first] = a;
  }
  fmRewards.leaving = out;
  return out;
}
function fmRewardLine() {
  return [fmRewardLine1(), typeof fmCoachLine === "function" ? fmCoachLine() : ""].filter(Boolean).join(". ");
}
function fmRewardLine1() {
  if (!fmRewards || guide.game === "poe2" || !fmRewards.known || !fmRewards.area) return "";
  const leaving = fmRewardLeaving();
  const act = leaving && leaving[fmRewards.area];
  if (!act) return "";
  const named = (q) => q.quest + (q.where ? " in " + q.where : "");
  const sure = [], maybe = [];
  fmRewards.missing.forEach((m) => {
    if (!m.quests.every((q) => q.act <= act)) return;
    if (m.quests.length === 1) sure.push(named(m.quests[0]));
    else maybe.push({ n: m.count, text: m.count > 1 ? m.count + " of " + m.quests.map((q) => q.quest).join(", ") : m.quests.map((q) => q.quest).join(" or ") });
  });
  const bandit = fmRewards.bandit && act >= 2;
  const books = sure.length + maybe.reduce((s, m) => s + m.n, 0);
  if (!books && !bandit) return "";
  const head = act >= 10 ? "Before maps: " : "Before Act " + (act + 1) + ": ";
  const parts = sure.slice(0, 2).concat(maybe.slice(0, 1).map((m) => m.text));
  const more = Math.max(0, sure.length - 2) + Math.max(0, maybe.length - 1);
  let text = "";
  if (books === 1 && sure.length === 1) text = "you skipped the skill book from " + sure[0];
  else if (books === 1) text = "you skipped a skill book, " + parts[0];
  else if (books > 1) text = "you skipped " + books + " skill books: " + parts.join(", ") + (more > 0 ? " and " + more + " more" : "");
  if (bandit) text += (text ? ", and " : "") + "you haven't dealt with the bandits yet (help one or kill all three)";
  if (maybe.length) text += ". Type /passives in chat to see which";
  return head + text;
}
function fmRewardRows(rows, cardW, t, pad) {
  const line = fmRewardLine();
  if (!line) return;
  const font = "600 " + 15 * t + "px 'Inter', sans-serif", room = cardW - pad * 2;
  guideMeasure.font = font;
  let text = "", made = 0;
  for (const word of line.split(" ")) {
    const next = text ? text + " " + word : word;
    if (guideMeasure.measureText(next).width > room && text && made < 4) { rows.push({ text, font, reward: true }); made++; text = word; } else text = next;
  }
  while (guideMeasure.measureText(text).width > room && text.length > 8) text = text.slice(0, -2);
  rows.push({ text, font, reward: true });
}
function fmRewardRedraw() {
  const line = fmRewardLine();
  if (line === fmRewards.line) return;
  fmRewards.line = line;
  guideRowsKey = "";
  drawGuide();
  sendOverlay();
}

const FM_ATLAS_EMPTY = "Maps you haven’t entered this league show here once First Mate has read your log";
(function addAtlasPage() {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-atlas";
  page.innerHTML = '<div class="page-head"><div><div class="eyebrow">Maps</div><h1>Atlas completion</h1>' +
    '<p class="lead">The maps on this league’s atlas you haven’t run yet, from your game log. A map counts once you’ve entered it</p></div></div>' +
    '<div class="panel"><div class="dk-totals" id="atlas-totals"></div></div><div class="panel"><div class="panel-title">Still to run</div><div id="atlas-list"><div class="fm-empty">' + FM_ATLAS_EMPTY + '</div></div></div>';
  const after = $("page-guide") || $("page-zone");
  if (after) after.after(page);
  const button = h("button", "nav");
  button.dataset.page = "atlas"; button.title = "Atlas completion";
  button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><circle cx="8" cy="8" r="5.5"/><path d="M8 2.5v11M2.5 8h11"/></svg>';
  button.append(h("span", "", "Atlas"));
  button.addEventListener("click", () => showPage("atlas", "First Mate", "Atlas completion"));
  const near = document.querySelector('#nav .nav[data-page="guide"]') || document.querySelector('#nav .nav[data-page="zone"]');
  if (near) near.after(button);
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "area" && (m.game || fmGameOf(m.area)) !== "poe2") { fmRewards.area = m.area; fmRewardRedraw(); return; }
    if (m.type === "fmrewards") {
      fmRewards.known = !!(m.ready && m.known); fmRewards.missing = m.missing || []; fmRewards.bandit = !!m.bandit;
      fmRewardRedraw();
      return;
    }
    if (m.type !== "fmatlas") return;
    const totals = $("atlas-totals"), list = $("atlas-list");
    totals.textContent = ""; list.textContent = "";
    if (!m.ready) { totals.textContent = "Reading your log…"; list.append(h("div", "fm-empty", FM_ATLAS_EMPTY)); return; }
    const total = (n, label) => { const r = h("div", "dk-total"); r.append(h("b", "", String(n)), h("span", "", label)); return r; };
    totals.append(total(m.done + " of " + m.total, "maps run this league"), total(m.total - m.done, "still to run"));
    const open = (m.tiers || []).filter((t) => t.left.length);
    if (!open.length) { list.append(h("div", "atlas-none", "Every map on the atlas has been run")); return; }
    open.forEach((t) => {
      const row = h("div", "atlas-tier");
      row.append(h("span", "atlas-tier-name", "Tier " + t.tier), h("span", "atlas-tier-n", t.left.length + " of " + t.all + " left"), h("span", "atlas-maps", t.left.join(", ")));
      list.append(row);
    });
  });
})();

const fmAtlas = { tree: null, have: new Set(), last: "", recent: [], view: null, hover: null, asked: false, read: false, n: 1 };
(function addAtlasPassives() {
  const page = $("page-atlas");
  if (!page) return;
  const part = document.createElement("div");
  part.className = "fm-atlas-passives";
  part.innerHTML = '<div class="panel-title fm-atlas-title">Atlas passives</div>' +
    '<p class="fm-atlas-lead">Your atlas tree, rebuilt from your game log</p>' +
    '<div class="atlas-bar"><div class="mode-switch" id="fm-atlas-trees" role="group" aria-label="Atlas tree in use" title="Switching trees in the game writes nothing to its log: pick the tree you’re on and First Mate keeps each one apart">' +
    '<button class="mode" type="button" data-tree="1">Tree 1</button><button class="mode" type="button" data-tree="2">Tree 2</button><button class="mode" type="button" data-tree="3">Tree 3</button></div>' +
    '<span class="atlas-count" id="fm-atlas-count"></span></div>' +
    '<div class="atlas-wrap fm-atlas-wrap"><div class="panel atlas-panel"><canvas id="fm-atlas-canvas" width="1200" height="820"></canvas>' +
    '<div class="atlas-tip hidden" id="fm-atlas-tip"></div><div class="atlas-help">Drag to move · Wheel to zoom · Hover a passive for its stats</div></div>' +
    '<div class="panel atlas-side fm-atlas-side" id="fm-atlas-side"></div></div>' +
    '<div class="panel atlas-target" id="fm-atlas-target"></div>';
  page.append(part);
  part.querySelectorAll("#fm-atlas-trees button").forEach((b) => b.addEventListener("click", () => post({ type: "fmatlastree", tree: +b.dataset.tree })));
  const nav = document.querySelector('#nav .nav[data-page="atlas"]');
  if (nav) nav.addEventListener("click", fmAtlasOpen);
  const c = $("fm-atlas-canvas");
  let drag = null;
  const pos = (e) => { const r = c.getBoundingClientRect(); return [(e.clientX - r.left) * c.width / r.width, (e.clientY - r.top) * c.height / r.height]; };
  c.addEventListener("mousedown", (e) => { drag = pos(e); });
  window.addEventListener("mouseup", () => { drag = null; });
  c.addEventListener("mousemove", (e) => {
    if (!fmAtlas.view || !fmAtlas.tree) return;
    const [x, y] = pos(e), v = fmAtlas.view;
    if (drag) { v.x += x - drag[0]; v.y += y - drag[1]; drag = [x, y]; fmAtlasDraw(); return; }
    let best = null, bd = 18;
    for (const [k, n] of Object.entries(fmAtlas.tree.nodes)) {
      if (n.k === "m") continue;
      const d = Math.hypot(v.x + n.x * v.s - x, v.y + n.y * v.s - y);
      if (d < bd) { bd = d; best = k; }
    }
    const tip = $("fm-atlas-tip");
    if (best !== fmAtlas.hover) { fmAtlas.hover = best; fmAtlasDraw(); }
    if (!best) { tip.classList.add("hidden"); return; }
    const n = fmAtlas.tree.nodes[best];
    tip.textContent = "";
    tip.append(h("b", "", n.t || "Atlas start"));
    (n.s || []).forEach((s) => tip.append(h("span", "", s)));
    const held = fmAtlasKeys().has(best), tpn = fmAtlasPlanNow(fmAtlasKeys());
    tip.append(h("i", "", !tpn ? (held ? "Allocated" : "Not allocated") : held ? (tpn.want.has(best) ? "Allocated · In the target" : "Allocated · Not in the target") : tpn.want.has(best) ? "To take" : "Not in the target"));
    const r = c.getBoundingClientRect();
    tip.style.left = Math.min(e.clientX - r.left + 14, r.width - 260) + "px"; tip.style.top = (e.clientY - r.top + 14) + "px";
    tip.classList.remove("hidden");
  });
  c.addEventListener("mouseleave", () => { $("fm-atlas-tip").classList.add("hidden"); });
  c.addEventListener("wheel", (e) => {
    if (!fmAtlas.view) return;
    e.preventDefault();
    const [x, y] = pos(e), f = e.deltaY < 0 ? 1.2 : 1 / 1.2, v = fmAtlas.view;
    v.x = x - (x - v.x) * f; v.y = y - (y - v.y) * f; v.s *= f; fmAtlasDraw();
  }, { passive: false });
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || m.type !== "fmatlaspassives") return;
    fmAtlas.have = new Set(m.ids || []); fmAtlas.last = m.last || ""; fmAtlas.recent = m.recent || []; fmAtlas.read = !!m.ready; fmAtlas.n = m.tree || 1;
    $("fm-atlas-count").textContent = (m.ids || []).length + " points on this tree";
    document.querySelectorAll("#fm-atlas-trees button").forEach((b) => b.classList.toggle("on", +b.dataset.tree === fmAtlas.n));
    fmAtlasDraw();
  });
})();
function fmAtlasOpen() {
  if (!fmAtlas.tree && !document.getElementById("fm-atlas-tree-js")) {
    const sc = document.createElement("script"); sc.id = "fm-atlas-tree-js"; sc.src = "extra/atlas-tree.js";
    sc.onload = () => { fmAtlas.tree = window.ATLAS_TREE; fmAtlasFit(); fmAtlasDraw(); };
    document.head.append(sc);
    ["atlas-import", "atlas-choices"].forEach((name) => {
      const more = document.createElement("script"); more.src = "extra/" + name + ".js";
      more.onload = () => { fmAtlasT.sig = ""; fmAtlasDraw(); };
      document.head.append(more);
    });
  }
  if (!fmAtlas.asked) { fmAtlas.asked = true; post({ type: "fmatlasget" }); }
  fmAtlasDraw();
}
function fmAtlasFit() {
  const c = $("fm-atlas-canvas"), b = fmAtlas.tree.bounds;
  const s = Math.min(c.width / (b[2] - b[0]), c.height / (b[3] - b[1])) * 0.95;
  fmAtlas.view = { s, x: c.width / 2 - s * (b[0] + b[2]) / 2, y: c.height / 2 - s * (b[1] + b[3]) / 2 };
}
function fmAtlasKeys() { const t = fmAtlas.tree; return new Set([...fmAtlas.have].map((id) => t.ids[id]).filter(Boolean)); }
function fmAtlasDraw() {
  const c = $("fm-atlas-canvas");
  if (!c || !fmAtlas.tree || !fmAtlas.view) { fmAtlasSide(null); return; }
  const g = c.getContext("2d"), t = fmAtlas.tree, v = fmAtlas.view, on = fmAtlasKeys();
  on.add("29045");
  const tp = fmAtlasPlanNow(on), want = tp ? tp.want : null, nextKey = tp && tp.plan.next ? tp.plan.next.node : null;
  fmAtlasSendNext(on, tp);
  g.fillStyle = "#0B0E13"; g.fillRect(0, 0, c.width, c.height);
  const P = (n) => [v.x + n.x * v.s, v.y + n.y * v.s];
  const drawn = new Set();
  for (const [k, n] of Object.entries(t.nodes)) {
    for (const o of n.o) {
      const m = t.nodes[o];
      if (!m || n.k === "m" || m.k === "m" || (n.k === "w" && m.k === "w")) continue;
      const key = k < o ? k + "-" + o : o + "-" + k;
      if (drawn.has(key)) continue;
      drawn.add(key);
      const both = on.has(k) && on.has(o);
      const planned = !both && want && (want.has(k) || on.has(k)) && (want.has(o) || on.has(o));
      g.strokeStyle = both ? "#E8C26A" : planned ? "rgba(63,199,184,.6)" : "rgba(140,150,165,.28)"; g.lineWidth = both ? Math.max(2, 5 * v.s * 10) : planned ? Math.max(1.5, 4 * v.s * 10) : Math.max(1, 3 * v.s * 10);
      const [x1, y1] = P(n), [x2, y2] = P(m);
      g.beginPath();
      if (n.g === m.g && n.r === m.r && n.r > 0) {
        const gc = t.groups[n.g], cx = v.x + gc[0] * v.s, cy = v.y + gc[1] * v.s, rad = t.radii[n.r] * v.s;
        const a1 = Math.atan2(y1 - cy, x1 - cx), a2 = Math.atan2(y2 - cy, x2 - cx);
        let d = a2 - a1;
        while (d > Math.PI) d -= 2 * Math.PI;
        while (d < -Math.PI) d += 2 * Math.PI;
        g.arc(cx, cy, rad, a1, a1 + d, d < 0);
      } else { g.moveTo(x1, y1); g.lineTo(x2, y2); }
      g.stroke();
    }
  }
  const size = { k: 34, n: 22, w: 26, s: 30, p: 13, m: 0 };
  for (const [k, n] of Object.entries(t.nodes)) {
    const r = size[n.k] * v.s * 3;
    if (!r) continue;
    const [x, y] = P(n), taken = on.has(k);
    g.beginPath(); g.arc(x, y, Math.max(r, 1.5), 0, 7);
    const extra = want && taken && !want.has(k) && k !== "29045", todo = want && !taken && want.has(k);
    g.fillStyle = extra ? "#B4524A" : taken ? (n.k === "k" ? "#FFD666" : n.k === "n" ? "#F0C35A" : "#E8C26A") : todo ? "#14454C" : (n.k === "k" ? "#3A3F4B" : n.k === "n" ? "#2E3440" : "#232833");
    g.fill();
    g.lineWidth = todo || n.k === "n" || n.k === "k" ? 2 : 1; g.strokeStyle = extra ? "#FF8A80" : taken ? "#FFF3CF" : todo ? "#3FC7B8" : n.k === "k" ? "#8A93A3" : "#4A5262"; g.stroke();
    if (k === nextKey) { g.beginPath(); g.arc(x, y, Math.max(r, 1.5) + 6, 0, 7); g.strokeStyle = "#FFFFFF"; g.lineWidth = 3; g.shadowColor = "#3FC7B8"; g.shadowBlur = 16; g.stroke(); g.shadowBlur = 0; }
    if (fmAtlas.hover === k) { g.strokeStyle = "#5B9BFF"; g.lineWidth = 3; g.stroke(); }
  }
  fmAtlasSide(on);
  fmAtlasTargetRender(tp);
}
function fmAtlasSide(on) {
  const box = $("fm-atlas-side");
  if (!box) return;
  box.textContent = "";
  const t = fmAtlas.tree;
  if (!t || !on) { box.append(h("div", "atlas-sub", "Loading the atlas tree…")); return; }
  box.append(h("div", "atlas-points", (on.size - 1) + " of " + t.total + " points"));
  box.append(h("div", "atlas-sub", !fmAtlas.read ? "Reading your log…" : fmAtlas.last ? "Last change " + fmAtlas.last.slice(5, 16).replace("/", " ") : "No atlas passives allocated since the league began"));
  const list = (title, kind) => {
    const items = [...on].map((k) => t.nodes[k]).filter((n) => n && n.k === kind).map((n) => n.t);
    if (!items.length) return;
    box.append(h("div", "atlas-h", title));
    const counts = {};
    items.forEach((x) => { counts[x] = (counts[x] || 0) + 1; });
    Object.entries(counts).sort((a, b) => a[0].localeCompare(b[0])).forEach(([n, c]) => box.append(h("div", "atlas-li", n + (c > 1 ? " ×" + c : ""))));
  };
  list("Keystones", "k"); list("Notables", "n");
  const small = {};
  [...on].map((k) => t.nodes[k]).filter((n) => n && n.k === "p").forEach((n) => { small[n.t] = (small[n.t] || 0) + 1; });
  if (Object.keys(small).length) {
    box.append(h("div", "atlas-h", "Small passives"));
    Object.entries(small).sort((a, b) => b[1] - a[1]).forEach(([n, c]) => box.append(h("div", "atlas-li", n + " ×" + c)));
  }
  if (fmAtlas.recent.length) {
    box.append(h("div", "atlas-h", "Recent changes"));
    fmAtlas.recent.forEach((r) => box.append(h("div", "atlas-li " + (r.on ? "add" : "del"), (r.on ? "+ " : "− ") + r.name + " · " + r.when.slice(5, 16))));
  }
}

const fmAtlasT = { saved: [], active: "", error: "", note: "", loaded: false, sig: "", built: false };
const FM_ATLAS_MONTHS = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
const fmAtlasDay = (d) => { const m = /^\d{4}-(\d\d)-(\d\d)/.exec(d || ""); return m ? Number(m[2]) + " " + FM_ATLAS_MONTHS[Number(m[1]) - 1] : ""; };
function fmAtlasActive() { return fmAtlasT.saved.find((t) => t.id === fmAtlasT.active && Array.isArray(t.variants)) || null; }
function fmAtlasPlanNow(on) {
  const t = fmAtlasActive();
  if (!t || !fmAtlas.tree || !window.AtlasImport) return null;
  const v = t.variants[t.v] || t.variants[0];
  if (!v) return null;
  return { target: t, variant: v, want: new Set(v.nodes), plan: window.AtlasImport.plan(fmAtlas.tree, on, v) };
}
function fmAtlasStore() {
  post({ type: "fmatlasstore", state: { saved: fmAtlasT.saved, active: fmAtlasT.active } });
  fmAtlasT.sig = ""; fmAtlasDraw();
}
function fmAtlasPoe2() { try { return fmGame === "poe2"; } catch (e) { return false; } }
function fmAtlasSendNext() { }
(function addAtlasState() {
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => { if (e.data && e.data.type === "fmatlasstate") fmAtlasStateIn(e.data.state); });
  post({ type: "fmatlasstate" });
})();
function fmAtlasStateIn(state) {
  fmAtlasT.saved = (state && Array.isArray(state.saved) ? state.saved.filter((t) => t && t.id && Array.isArray(t.variants)) : []).slice(0, 3);
  fmAtlasT.active = (state && typeof state.active === "string" && state.active) || "";
  fmAtlasT.loaded = true; fmAtlasT.sig = "";
  if (fmAtlasT.active) fmAtlasOpen(); else fmAtlasDraw();
}
function fmAtlasSay(error, note) { fmAtlasT.error = error || ""; fmAtlasT.note = note || ""; fmAtlasT.sig = ""; fmAtlasDraw(); }
function fmAtlasImport(text) {
  if (!fmAtlas.tree || !window.AtlasImport) return;
  const c = window.AtlasImport.classify(text);
  if (c.kind === "empty") return;
  if (c.kind === "fetch") { fmAtlasSay("That link only works on its own site: paste the full tree link or the tree's share code"); return; }
  try { fmAtlasAdopt(window.AtlasImport.decode(c, text, fmAtlas.tree)); } catch (e) { fmAtlasSay(e.message); }
}
function fmAtlasNotes(t) {
  const gz = t.notesGz;
  delete t.notesGz;
  if (!gz || !gz.length || typeof DecompressionStream === "undefined") return;
  try {
    const stream = new Blob([new Uint8Array(gz)]).stream().pipeThrough(new DecompressionStream("gzip"));
    new Response(stream).text().then((text) => { if (text.trim()) { t.intro = [{ title: "Notes", text: text.trim() }]; fmAtlasStore(); } }).catch(() => {});
  } catch (e) {  }
}
function fmAtlasAdopt(t) {
  const list = fmAtlasT.saved, at = list.findIndex((x) => x.id === t.id || (t.url && x.url === t.url));
  if (at < 0 && list.length >= 3) { fmAtlasSay("Three targets are saved: remove one to add another"); return; }
  const names = list.filter((x, i) => i !== at).map((x) => x.name);
  let n = 2;
  const base = t.name;
  while (names.includes(t.name)) t.name = base + " " + n++;
  if (at >= 0) list[at] = t; else list.push(t);
  fmAtlasNotes(t);
  fmAtlasT.active = t.id; fmAtlasT.error = ""; fmAtlasT.note = t.warn || "";
  const box = $("fm-atlas-paste");
  if (box) box.value = "";
  fmAtlasStore();
}
function fmAtlasCentre(key) {
  const n = fmAtlas.tree && fmAtlas.tree.nodes[key], c = $("fm-atlas-canvas");
  if (!n || !c || !fmAtlas.view) return;
  const s = Math.max(fmAtlas.view.s, 0.22);
  fmAtlas.view = { s, x: c.width / 2 - n.x * s, y: c.height / 2 - n.y * s };
  fmAtlasDraw();
  c.scrollIntoView({ behavior: "smooth", block: "nearest" });
}
function fmAtlasTargetRender(tp) {
  const box = $("fm-atlas-target");
  if (!box || !fmAtlas.tree) return;
  if (!fmAtlasT.built) {
    fmAtlasT.built = true;
    const title = h("div", "panel-title", "Atlas target");
    const row = h("div", "at-row"), input = document.createElement("input"), go = h("button", "btn primary", "Import");
    input.id = "fm-atlas-paste"; input.type = "text"; input.placeholder = "Paste an atlas tree link"; input.spellcheck = false; input.autocomplete = "off";
    input.title = "A pathofexile.com or poeplanner tree link, a Maxroll share code, or a list of passive names";
    go.type = "button"; go.addEventListener("click", () => fmAtlasImport(input.value));
    input.addEventListener("keydown", (e) => { if (e.key === "Enter") fmAtlasImport(input.value); });
    input.addEventListener("paste", () => setTimeout(() => { if (/^https?:\/\/\S+$/.test(input.value.trim())) fmAtlasImport(input.value); }, 0));
    row.append(input, go);
    const msg = h("div", "at-msg hidden"); msg.id = "fm-atlas-msg";
    const body = h("div", "at-body"); body.id = "fm-atlas-body";
    box.append(title, row, msg, body);
  }
  const t = tp ? tp.target : null, pl = tp ? tp.plan : null;
  const sig = [fmAtlasT.active, t ? t.v : "", pl ? pl.taken.length + "/" + pl.todo.length + "/" + pl.refund.length + "/" + (pl.next ? pl.next.node : "") : "", fmAtlasT.error, fmAtlasT.note,
    fmAtlasT.saved.map((x) => x.id + x.name).join(), fmAtlasT.loaded, !!window.ATLAS_CHOICES].join("|");
  if (sig === fmAtlasT.sig) return;
  fmAtlasT.sig = sig;
  const msg = $("fm-atlas-msg"), body = $("fm-atlas-body"), tree = fmAtlas.tree, name = (k) => (tree.nodes[k] && tree.nodes[k].t) || "Passive";
  msg.textContent = fmAtlasT.error || fmAtlasT.note;
  msg.className = "at-msg" + (fmAtlasT.error ? " bad" : fmAtlasT.note ? " warn" : " hidden");
  body.textContent = "";
  if (!fmAtlasT.saved.length) { body.append(h("div", "atlas-sub", "Paste the tree you want and First Mate shows the next point to take, here and on the game's atlas")); return; }
  const chips = h("div", "at-chips");
  fmAtlasT.saved.forEach((s) => {
    const chip = h("button", "at-chip" + (s.id === fmAtlasT.active ? " on" : ""), s.name);
    chip.type = "button"; chip.title = s.source + (s.url ? " · " + s.url : "");
    chip.addEventListener("click", () => { fmAtlasT.active = fmAtlasT.active === s.id ? "" : s.id; fmAtlasT.error = ""; fmAtlasT.note = (fmAtlasActive() || {}).warn || ""; fmAtlasStore(); });
    const x = h("span", "at-x", "×"); x.title = "Remove this target";
    x.addEventListener("click", (e) => { e.stopPropagation(); fmAtlasT.saved = fmAtlasT.saved.filter((o) => o !== s); if (fmAtlasT.active === s.id) fmAtlasT.active = ""; fmAtlasStore(); });
    chip.append(x); chips.append(chip);
  });
  if (t) { const clear = h("button", "btn at-clear", "Clear"); clear.type = "button"; clear.title = "Stop showing a target"; clear.addEventListener("click", () => { fmAtlasT.active = ""; fmAtlasT.error = ""; fmAtlasT.note = ""; fmAtlasStore(); }); chips.append(clear); }
  body.append(chips);
  if (!t || !pl) return;
  const v = tp.variant, head = h("div", "at-head");
  const nm = document.createElement("input");
  nm.className = "at-name edit"; nm.value = t.name; nm.maxLength = 40; nm.title = "Rename this target"; nm.spellcheck = false;
  nm.addEventListener("change", () => { t.name = nm.value.trim() || t.name; fmAtlasStore(); });
  head.append(nm);
  const credit = [t.author ? t.author + ", " + t.source : t.source, fmAtlasDay(t.date)].filter(Boolean).join(" · ");
  if (t.url) { const a = h("button", "at-credit link", credit); a.type = "button"; a.title = "Open " + t.url; a.addEventListener("click", () => post({ type: "fmatlasopen", url: t.url })); head.append(a); }
  else head.append(h("div", "at-credit", credit));
  body.append(head);
  if (t.variants.length > 1) {
    const vs = h("div", "at-vars");
    t.variants.forEach((x, i) => { const b = h("button", "at-var" + (i === t.v ? " on" : ""), x.name || "Tree " + (i + 1)); b.type = "button"; b.addEventListener("click", () => { t.v = i; fmAtlasStore(); }); vs.append(b); });
    body.append(vs);
  }
  const stats = h("div", "at-stats");
  [["Taken", pl.taken.length, "have"], ["To take", pl.todo.length, "todo"], ["To refund", pl.refund.length, "del"]].forEach(([label, n, cls]) => {
    const s = h("div", "at-stat " + cls); s.append(h("b", "", String(n)), h("span", "", label)); stats.append(s);
  });
  const nx = h("button", "at-next"); nx.type = "button";
  if (pl.next) {
    const n = tree.nodes[pl.next.node], goal = tree.nodes[pl.next.toward];
    nx.append(h("span", "at-next-k", "Next point"), h("b", "", name(pl.next.node)));
    const why = pl.next.steps > 1 && goal ? "Toward " + goal.t + " · " + pl.next.steps + " points" : n.s && n.s[0] ? n.s[0].replace(/\n/g, " ") : "";
    if (why) nx.append(h("span", "at-next-why", why));
    const pick = v.choices && v.choices[pl.next.node], opt = pick && window.ATLAS_CHOICES && (window.ATLAS_CHOICES[pl.next.node] || {})[pick];
    if (opt) nx.append(h("span", "at-next-opt", "Choose: " + opt));
    nx.title = "Show it on the tree"; nx.addEventListener("click", () => fmAtlasCentre(pl.next.node));
  } else { nx.disabled = true; nx.append(h("span", "at-next-k", "Target"), h("b", "", pl.refund.length ? "All " + pl.total + " points taken" : "Complete")); }
  stats.append(nx); body.append(stats);
  const cols = h("div", "at-cols");
  const col = (title, lines, cls) => {
    if (!lines.length) return;
    const c = h("div", "at-col"); c.append(h("div", "atlas-h", title));
    lines.forEach((l) => { const row = h("div", "atlas-li " + (cls || ""), l.text); if (l.key) { row.classList.add("go"); row.addEventListener("click", () => fmAtlasCentre(l.key)); } c.append(row); });
    cols.append(c);
  };
  const bigTodo = pl.todo.filter((k) => tree.nodes[k].k !== "p"), smallTodo = pl.todo.length - bigTodo.length;
  const takeLines = bigTodo.slice(0, 40).map((k) => ({ text: name(k), key: k }));
  if (smallTodo) takeLines.push({ text: "+ " + smallTodo + " small passive" + (smallTodo === 1 ? "" : "s") });
  col(v.ordered ? "To take, in the guide's order" : "To take", takeLines);
  const counts = {};
  pl.refund.forEach((k) => { const n2 = name(k); (counts[n2] = counts[n2] || []).push(k); });
  col("To refund", Object.entries(counts).map(([n2, ks]) => ({ text: n2 + (ks.length > 1 ? " ×" + ks.length : ""), key: ks[0] })), "del");
  const ch = Object.entries(v.choices || {}).map(([k, e]) => { const o = window.ATLAS_CHOICES && (window.ATLAS_CHOICES[k] || {})[e]; return o ? { text: name(k) + ": " + o, key: k } : null; }).filter(Boolean);
  col("Choices", ch);
  if (cols.children.length) body.append(cols);
  const notes = h("div", "at-notes");
  const sec = (title, text) => { if (!text) return; const s = h("div", "at-sec"); s.append(h("div", "atlas-h", title), h("p", "", text)); notes.append(s); };
  (t.intro || []).forEach((s) => sec(s.title, s.text));
  (v.sections || []).forEach((s) => sec(s.title, s.text));
  if (notes.children.length) body.append(notes);
}

var fmSplits = { m: null, m1: null, m2: null, at: 0, at1: 0, at2: 0, timing: "real", onGame: true, drawn: "", forget: null };
try {
  fmSplits.timing = localStorage.getItem("fmSplitTiming") === "game" ? "game" : "real";
  fmSplits.onGame = localStorage.getItem("fmSplitOverlay") !== "off";
} catch (e) {  }
function fmSplitDelta(ms) { return (ms < 0 ? "−" : "+") + clockText(Math.abs(ms) / 1000); }
function fmSplitGame() {
  if (typeof guide !== "undefined" && guide.game === "poe2") return "poe2";
  if (state.zone && state.zone.data && fmGameOf(state.zone.data.area) === "poe2") return "poe2";
  return "poe1";
}
function fmSplitPick() {
  const two = fmSplitGame() === "poe2";
  fmSplits.m = two ? fmSplits.m2 : fmSplits.m1; fmSplits.at = two ? fmSplits.at2 : fmSplits.at1;
}
function fmSplitName(m, i) {
  const k = m && m.stages ? m.stages[i] : null;
  if (!k) return "Act " + (i + 1);
  if (/^G\d+$/.test(k)) return "Act " + k.slice(1);
  return k === "P" ? "Interludes" : k;
}
function fmSplitKeyName(k) { return !k ? "" : /^G\d+$/.test(k) ? "act " + k.slice(1) : k === "P" ? "the Interludes" : k; }
function fmSplitSeg(m, a, i) { return m.stages ? a.segments.find((s) => s.key === m.stages[i]) : a.segments[i]; }
function fmSplitNow() {
  fmSplitPick();
  const m = fmSplits.m;
  if (!m || !m.active) return null;
  const a = m.active, more = a.frozen ? 0 : Date.now() - fmSplits.at, game = fmSplits.timing === "game";
  const done = a.segments.length, table = m[fmSplits.timing];
  const last = done ? (game ? a.segments[done - 1].game : a.segments[done - 1].real) : 0;
  const at = m.stages ? m.stages.indexOf(a.segments[done - 1] && a.segments[done - 1].key) : done - 1;
  const pace = fmSplitPace(m);
  const mine = fmSplitPaceOn(m) && done ? a.segments[done - 1].real : last;
  const delta = done && pace && at >= 0 && pace[at] ? mine - pace[at] : null;
  const name = m.stages ? fmSplitName(m, Math.max(0, m.stages.indexOf(a.stage))) : "Act " + a.act;
  return { a, act: a.act, name, total: (game ? a.game : a.real) + more, seg: (game ? a.segGame : a.segReal) + more, delta };
}
const FM_PACES = {
  top: { name: "Top runner (maps at 3:47)", note: "GuyThatDies, 0.5, no ascendancy", at: { G1: 2225, G2: 5245, G3: 7795, G4: 11040, P: 13599 } },
  expert: { name: "Expert with both trials (maps at about 4:27)", note: "Lexyu, 0.5.5, Ice Nova Stormweaver", at: { G1: 2459, G2: 6128, G3: 9996, G4: 13521, P: 15990 } },
};
try { fmSplits.pace = localStorage.getItem("fmSplitPace") || ""; } catch (e) { fmSplits.pace = ""; }
function fmSplitPaceOn(m) { return !!(m && m.stages && FM_PACES[fmSplits.pace]); }
function fmSplitPace(m) {
  if (!fmSplitPaceOn(m)) return m[fmSplits.timing].pb;
  const p = FM_PACES[fmSplits.pace].at;
  return m.stages.map((k) => (p[k] ? p[k] * 1000 : null));
}
function fmSplitPaceWhere(m, total) {
  const p = FM_PACES[fmSplits.pace];
  if (!p || !m.stages) return "";
  for (let i = 0; i < m.stages.length; i++) { const end = p.at[m.stages[i]]; if (end && total < end * 1000) return fmSplitName(m, i); }
  return "maps";
}
function fmSplitOverlay() {
  if (!fmSplits.onGame) return null;
  const n = fmSplitNow();
  const sec = Math.floor(n ? n.total / 1000 : 0), hh = Math.floor(sec / 3600), mm = Math.floor((sec % 3600) / 60), ss = sec % 60;
  const clock = (hh ? hh + ":" + String(mm).padStart(2, "0") : String(mm)) + ":" + String(ss).padStart(2, "0");
  return n ? { text: clock, delta: n.delta } : null;
}
function fmSplitH(t) { return fmSplitOverlay() ? Math.round(30 * t) : 0; }
function fmSplitDraw(g, cardX, cardW, t) {
  const o = fmSplitOverlay();
  if (!o) return;
  const pad = Math.round(10 * t), font = "600 " + 15 * t + "px 'Inter', 'Segoe UI', sans-serif";
  g.font = font;
  const d = o.delta === null ? "" : "  " + fmSplitDelta(o.delta);
  const w = g.measureText(o.text).width + (d ? g.measureText(d).width : 0) + pad * 2;
  const x = state.overlayLeft ? cardX : cardX + cardW - w;
  g.fillStyle = OV.card;
  g.beginPath(); g.roundRect(x, 0, w, 24 * t, 8 * t); g.fill();
  g.textAlign = "left";
  g.fillStyle = "#D5DAE1"; g.fillText(o.text, x + pad, 17 * t);
  if (d) { g.fillStyle = o.delta <= 0 ? "#46D26E" : "#FF8A80"; g.fillText(d, x + pad + g.measureText(o.text).width, 17 * t); }
}
(function addSplitsPage() {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-splits";
  page.innerHTML = '<div class="page-head"><div><div class="eyebrow">Campaign</div><h1>Splits</h1>' +
    '<p class="lead" id="sp-lead">Your act times through the campaign, from your game log. A run starts when a new character enters The Twilight Strand and splits as you reach each new act</p></div></div>' +
    '<div class="panel"><div class="panel-title">This run' +
    '<div class="mode-switch fm-title-switch" id="sp-timing" role="group" aria-label="Timing"><button class="mode" type="button" data-t="real">With loading screens</button><button class="mode" type="button" data-t="game">Without loading screens</button></div></div>' +
    '<div id="sp-now"></div>' +
    '<label class="row"><span class="row-text"><span class="row-label">Run clock on the game screen</span><span class="row-note">The act and run time, small at the top of the zone overlay</span></span><input type="checkbox" class="toggle" id="sp-ongame"></label></div>' +
    '<div class="panel"><div class="panel-title">Acts</div><div id="sp-acts"></div><div class="sp-sum" id="sp-sum"></div></div>' +
    '<div class="panel"><div class="panel-title">Runs</div><div id="sp-runs"></div></div>';
  const after = $("page-guide") || $("page-zone");
  if (after) after.after(page);
  const button = h("button", "nav");
  button.dataset.page = "splits"; button.title = "Splits";
  button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><circle cx="8" cy="9" r="5.5"/><path d="M8 9V6M6.5 1.5h3"/></svg>';
  button.append(h("span", "", "Splits"));
  button.addEventListener("click", () => { showPage("splits", "First Mate", "Splits"); post({ type: "fmsplitsget" }); fmSplitPage(); });
  const near = document.querySelector('#nav .nav[data-page="guide"]') || document.querySelector('#nav .nav[data-page="zone"]');
  if (near) near.after(button);
  page.querySelectorAll("#sp-timing button").forEach((b) => b.addEventListener("click", () => {
    fmSplits.timing = b.dataset.t;
    try { localStorage.setItem("fmSplitTiming", fmSplits.timing); } catch (e) {  }
    fmSplitPage(); sendOverlay();
  }));
  const paceRow = h("label", "row fm-pace-row");
  const paceText = h("span", "row-text"); paceText.append(h("span", "row-label", "Race a speedrunner"), h("span", "row-note", "Path of Exile 2. Your act ends against a real run instead of your own best"));
  const pacePick = document.createElement("select"); pacePick.className = "fm-planner-pick fm-pace-pick";
  [["", "Off: your best run"]].concat(Object.keys(FM_PACES).map((k) => [k, FM_PACES[k].name])).forEach(([v, t]) => { const o = document.createElement("option"); o.value = v; o.textContent = t; pacePick.append(o); });
  pacePick.value = fmSplits.pace;
  paceRow.append(paceText, pacePick);
  $("sp-now").after(paceRow);
  pacePick.addEventListener("change", () => {
    fmSplits.pace = pacePick.value;
    try { localStorage.setItem("fmSplitPace", fmSplits.pace); } catch (e) {  }
    fmSplitPage(); sendOverlay();
  });
  new MutationObserver(() => paceRow.classList.toggle("hidden", !document.body.classList.contains("fm-poe2"))).observe(document.body, { attributes: true, attributeFilter: ["class"] });
  paceRow.classList.toggle("hidden", !document.body.classList.contains("fm-poe2"));
  $("sp-ongame").addEventListener("change", () => {
    fmSplits.onGame = $("sp-ongame").checked;
    try { localStorage.setItem("fmSplitOverlay", fmSplits.onGame ? "on" : "off"); } catch (e) {  }
    fmSplitPage(); sendOverlay();
  });
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || (m.type !== "fmsplits" && m.type !== "fmsplits2")) return;
    if (m.type === "fmsplits2") { fmSplits.m2 = m; fmSplits.at2 = Date.now(); } else { fmSplits.m1 = m; fmSplits.at1 = Date.now(); }
    fmSplitPage();
  });
  post({ type: "fmsplitsget" });
})();
const FM_SP_NO_ACTS = "Your act times show here after your next new character reaches Act 2";
const FM_SP_NO_RUNS = "Each campaign run you play is kept here";
function fmSplitPage() {
  const now = $("sp-now"), acts = $("sp-acts"), runs = $("sp-runs"), sum = $("sp-sum");
  if (!now) return;
  document.querySelectorAll("#sp-timing button").forEach((b) => b.classList.toggle("on", b.dataset.t === fmSplits.timing));
  $("sp-ongame").checked = fmSplits.onGame;
  fmSplitPick();
  const m = fmSplits.m, two = fmSplitGame() === "poe2", start = two ? "The Riverbank" : "The Twilight Strand";
  $("sp-lead").textContent = "Your act times through the campaign, from your game log. A run starts when a new character enters " + start + " and splits as you reach each new act";
  now.textContent = ""; acts.textContent = ""; runs.textContent = ""; sum.textContent = "";
  if (!m || !m.ready) {
    now.append(h("div", "sp-idle", "Reading your log…"));
    acts.append(h("div", "fm-empty", FM_SP_NO_ACTS)); runs.append(h("div", "fm-empty", FM_SP_NO_RUNS));
    return;
  }
  const game = fmSplits.timing === "game", table = m[fmSplits.timing], n = fmSplitNow();
  if (n) {
    const a = n.a;
    now.append(h("div", "sp-clock", clockText(n.total / 1000)));
    now.append(h("div", "sp-who", n.name + " · " + (a.character ? a.character + (a.cls ? " (" + a.cls + ")" : "") + ", level " + a.level : "A new character") +
      (a.deaths ? " · " + a.deaths + (a.deaths === 1 ? " death" : " deaths") : "")));
    now.append(h("div", "sp-sub", (two ? "This part " : "This act ") + clockText(n.seg / 1000) + (a.frozen ? " · Paused while you’re out of the campaign" : "") +
      (n.delta !== null ? " · " + fmSplitDelta(n.delta) + (fmSplitPaceOn(m) ? " on the pace run" : " on your best run") : "")));
    if (fmSplitPaceOn(m)) now.append(h("div", "sp-sub", FM_PACES[fmSplits.pace].name + ": at this time they'd be " + (fmSplitPaceWhere(m, n.total) === "maps" ? "in maps" : "in " + fmSplitPaceWhere(m, n.total))));
  } else {
    now.append(h("div", "sp-idle", "No run being timed. Make a new character and the clock starts on " + start));
  }
  const segs = n ? n.a.segments : [];
  if (!n && !table.pb && !(table.best || []).some((b) => b > 0)) acts.append(h("div", "fm-empty", FM_SP_NO_ACTS));
  else {
  const head = h("div", "sp-row sp-head");
  [two ? "Part" : "Act", "This run", "Act time", "Best run", "Difference", "Best act"].forEach((x) => head.append(h("span", "", x)));
  acts.append(head);
  const rows = m.stages ? m.stages.length : 10;
  for (let i = 0; i < rows; i++) {
    const s = n ? fmSplitSeg(m, n.a, i) : undefined, current = n && !s && (m.stages ? m.stages[i] === n.a.stage : i === segs.length);
    const cum = s ? (game ? s.game : s.real) : current ? n.total : null;
    const seg = s ? (game ? s.segGame : s.segReal) : current ? n.seg : null;
    const pb = table.pb ? table.pb[i] : null, best = table.best[i];
    const row = h("div", "sp-row" + (current ? " now" : s ? "" : " future"));
    const diff = s && pb ? cum - pb : null;
    const gold = s && best > 0 && seg <= best;
    row.append(h("span", "", fmSplitName(m, i)), h("span", "", cum === null ? "" : clockText(cum / 1000)), h("span", gold ? "sp-gold" : "", seg === null ? "" : clockText(seg / 1000)),
      h("span", "sp-dim", pb ? clockText(pb / 1000) : ""), h("span", diff === null ? "" : diff <= 0 ? "sp-ahead" : "sp-behind", diff === null ? "" : fmSplitDelta(diff)),
      h("span", "sp-dim", best > 0 ? clockText(best / 1000) : ""));
    acts.append(row);
  }
  }
  const parts = [];
  if (table.pb) parts.push("Best run " + clockText((table.pbTotal || table.pb[table.pb.length - 1]) / 1000) + (table.pbWho ? " by " + table.pbWho : "") + (table.pbWhen ? ", " + table.pbWhen : ""));
  if (table.sumOfBest) parts.push("Best acts added up " + clockText(table.sumOfBest / 1000));
  if (m.group) parts.push("Compared with group runs only");
  sum.textContent = parts.length ? parts.join(" · ") : acts.querySelector(".fm-empty") ? "" : "Finish the campaign once and your best run shows here";
  if (!m.runs.length) { runs.append(h("div", "fm-empty", FM_SP_NO_RUNS)); return; }
  m.runs.forEach((r) => {
    const row = h("div", "sp-run");
    const time = game ? r.game : r.real;
    row.append(h("span", "sp-dim", r.started), h("span", "", (r.character || "Unknown") + (r.cls ? " (" + r.cls + ")" : "") + (r.group ? " · Group" : "")),
      h("span", r.state === "finished" ? "sp-done" : "sp-dim", r.state === "finished" ? "Finished in " + clockText(time / 1000) : r.state === "running" ? "Running" : "Stopped " + (r.stage ? "after " + fmSplitKeyName(r.stage) : "in act " + (r.acts + 1)) + " at " + clockText(time / 1000)));
    const forget = h("button", "btn sp-forget", fmSplits.forget === r.id ? "Forget it?" : "Forget");
    forget.type = "button";
    forget.addEventListener("click", () => {
      if (fmSplits.forget !== r.id) { fmSplits.forget = r.id; fmSplitPage(); return; }
      fmSplits.forget = null; post(two ? { type: "fmsplitsdelete", id: r.id, game: "poe2" } : { type: "fmsplitsdelete", id: r.id });
    });
    row.append(forget);
    runs.append(row);
  });
}
setInterval(() => {
  fmSplitPick();
  if (currentPage === "splits" && fmSplits.m && fmSplits.m.active && !fmSplits.m.active.frozen && !document.hidden) {
    const n = fmSplitNow(), c = document.querySelector("#sp-now .sp-clock");
    if (n && c) c.textContent = clockText(n.total / 1000);
  }
  const o = fmSplitOverlay(), text = o ? o.text + "|" + o.delta : "";
  if (text !== fmSplits.drawn && (state.zone || state.zoneMiss || fmSplits.drawn)) { fmSplits.drawn = text; sendOverlay(); }
}, 1000);

(function addRunCard() {
  const page = $("page-splits");
  if (!page) return;
  const panel = h("div", "panel");
  panel.append(h("div", "panel-title", "Run card"));
  const row = h("div", "fm-build-row");
  const make = h("button", "btn primary", "Make run card"); make.type = "button";
  const copy = h("button", "btn hidden", "Copy picture"); copy.type = "button";
  const save = h("button", "btn hidden", "Save picture"); save.type = "button";
  const lab = document.createElement("label"); lab.className = "fm-rc-name";
  const tick = document.createElement("input"); tick.type = "checkbox";
  lab.append(tick, document.createTextNode(" Show the character's name"));
  const note = h("span", "fm-build-problem", "");
  row.append(make, copy, save, lab, note);
  const shot = document.createElement("canvas"); shot.className = "fm-rc-pic hidden";
  panel.append(row, shot);
  page.append(panel);
  let png = "";
  make.addEventListener("click", () => {
    png = fmRunCard(shot, tick.checked);
    shot.classList.toggle("hidden", !png);
    copy.classList.toggle("hidden", !png); save.classList.toggle("hidden", !png);
    note.textContent = png ? "" : "No run yet. Start a new character and the card fills in as you play";
  });
  tick.addEventListener("change", () => { if (png) make.click(); });
  copy.addEventListener("click", () => {
    shot.toBlob((b) => {
      if (!b || !navigator.clipboard || typeof ClipboardItem === "undefined") { note.textContent = "Copy isn't available here: use Save picture"; return; }
      navigator.clipboard.write([new ClipboardItem({ "image/png": b })]).then(() => { note.textContent = "Copied. Paste it into Discord or anywhere"; }, () => { note.textContent = "Couldn't copy: use Save picture"; });
    }, "image/png");
  });
  save.addEventListener("click", () => {
    const a = document.createElement("a");
    a.href = png; a.download = "run-card.png"; document.body.append(a); a.click(); a.remove();
  });
})();
function fmRunCard(c, withName) {
  fmSplitPick();
  const m = fmSplits.m;
  if (!m || !m.ready) return "";
  const game = fmSplits.timing === "game", n = fmSplitNow(), two = fmSplitGame() === "poe2";
  const last = !n && m.runs && m.runs.length ? m.runs[0] : null;
  if (!n && !last) return "";
  const lines = [];
  let total, who, deaths = 0, status;
  if (n) {
    const a = n.a;
    const rows = m.stages ? m.stages.length : 10;
    for (let i = 0; i < rows; i++) {
      const s = fmSplitSeg(m, a, i);
      if (s) lines.push([fmSplitName(m, i), clockText((game ? s.segGame : s.segReal) / 1000)]);
    }
    lines.push([n.name + " (now)", clockText(n.seg / 1000)]);
    total = n.total; deaths = a.deaths || 0;
    who = [withName && a.character ? a.character : "", a.cls || "", a.level ? "Level " + a.level : ""].filter(Boolean).join(" · ");
    status = "In progress";
  } else {
    total = game ? last.game : last.real;
    who = [withName && last.character ? last.character : "", last.cls || ""].filter(Boolean).join(" · ");
    status = last.state === "finished" ? "Campaign finished" : "Stopped " + (last.stage ? "after " + fmSplitKeyName(last.stage) : "in act " + (last.acts + 1));
  }
  const W = 640, rowH = 30, H = 200 + lines.length * rowH;
  c.width = W; c.height = H;
  const g = c.getContext("2d");
  g.fillStyle = "#0E1116"; g.fillRect(0, 0, W, H);
  g.fillStyle = "#FFB070"; g.fillRect(0, 0, 6, H);
  g.textAlign = "left";
  g.fillStyle = "#7D8592"; g.font = "600 14px 'Inter', 'Segoe UI', sans-serif";
  g.fillText((two ? "PATH OF EXILE 2" : "PATH OF EXILE") + " · CAMPAIGN", 32, 40);
  g.fillStyle = "#F2F4F7"; g.font = "700 44px 'Inter', 'Segoe UI', sans-serif";
  g.fillText(clockText(total / 1000), 32, 92);
  g.fillStyle = "#C9CFD8"; g.font = "500 17px 'Inter', 'Segoe UI', sans-serif";
  g.fillText([status, who, deaths ? deaths + (deaths === 1 ? " death" : " deaths") : ""].filter(Boolean).join(" · "), 32, 124);
  g.fillStyle = "#2A303A"; g.fillRect(32, 144, W - 64, 1);
  g.font = "500 17px 'Inter', 'Segoe UI', sans-serif";
  lines.forEach(([name, t], i) => {
    const y = 176 + i * rowH;
    g.fillStyle = "#C9CFD8"; g.textAlign = "left"; g.fillText(name, 32, y);
    g.fillStyle = "#F2F4F7"; g.textAlign = "right"; g.fillText(t, W - 32, y);
  });
  g.textAlign = "right"; g.fillStyle = "#5C6470"; g.font = "500 13px 'Inter', 'Segoe UI', sans-serif";
  g.fillText((game ? "Without loading screens" : "With loading screens") + " · First Mate", W - 32, H - 16);
  return c.toDataURL("image/png");
}

var fmStats = { period: "today", m: {} };
try { fmStats.period = localStorage.getItem("fmStatsPeriod") || "today"; } catch (e) {  }
function fmStatsGame() { return document.body.classList.contains("fm-poe2") ? "poe2" : "poe1"; }
(function addStatsPage() {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-stats";
  page.innerHTML = '<div class="page-head"><div><div class="eyebrow">Your play</div><h1>Statistics</h1>' +
    '<p class="lead">Worked out on this PC from your game log: zones entered, levels gained and deaths. None of it is sent anywhere</p></div></div>' +
    '<div class="panel"><div class="panel-title">Totals<div class="mode-switch fm-title-switch" id="st-period" role="group" aria-label="Period">' +
    '<button class="mode" type="button" data-p="today">Today</button><button class="mode" type="button" data-p="week">7 days</button><button class="mode" type="button" data-p="all">All time</button></div></div>' +
    '<div class="dk-totals" id="st-totals"></div></div>' +
    '<div class="panel"><div class="panel-title">The last 14 days</div><div class="st-days" id="st-days"></div></div>' +
    '<div class="panel"><div class="panel-title">Where the time went</div><div id="st-zones"></div></div>' +
    '<div class="panel"><div class="panel-title">Characters</div><div id="st-chars"></div><div class="st-note" id="st-note"></div></div>';
  const after = $("page-atlas") || $("page-guide") || $("page-zone");
  if (after) after.after(page);
  const button = h("button", "nav");
  button.dataset.page = "stats"; button.title = "Statistics";
  button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M2.5 13.5h11M4.5 11V7M8 11V3.5M11.5 11V8.5"/></svg>';
  button.append(h("span", "", "Statistics"));
  button.addEventListener("click", () => { showPage("stats", "First Mate", "Statistics"); fmStatsAsk(); fmStatsDraw(); });
  const near = document.querySelector('#nav .nav[data-page="atlas"]') || document.querySelector('#nav .nav[data-page="guide"]');
  if (near) near.after(button);
  page.querySelectorAll("#st-period button").forEach((b) => b.addEventListener("click", () => {
    fmStats.period = b.dataset.p;
    try { localStorage.setItem("fmStatsPeriod", fmStats.period); } catch (e) {  }
    fmStatsDraw();
  }));
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || m.type !== "fmstats") return;
    fmStats.m[m.game] = m;
    fmStatsDraw();
    if (!m.ready && m.found) setTimeout(fmStatsAsk, 1500);
  });
})();
function fmStatsAsk() { post({ type: "fmstatsget", game: fmStatsGame() }); }
const fmHours = (x) => (x >= 1 ? x.toFixed(1) + " h" : Math.round(x * 60) + " min");
const fmMins = (x) => (x >= 60 ? (x / 60).toFixed(1) + " h" : Math.round(x) + " min");
function fmStatsDraw() {
  const totals = $("st-totals"), days = $("st-days"), zones = $("st-zones"), chars = $("st-chars"), note = $("st-note");
  if (!totals) return;
  document.querySelectorAll("#st-period button").forEach((b) => b.classList.toggle("on", b.dataset.p === fmStats.period));
  [totals, days, zones, chars, note].forEach((x) => { x.textContent = ""; });
  const d = fmStats.m[fmStatsGame()];
  const empty = () => {
    days.append(h("div", "fm-empty", "A bar for each day you play"));
    zones.append(h("div", "fm-empty", "The zones you spent the most time in"));
    chars.append(h("div", "fm-empty", "Each character you play, with level and deaths"));
  };
  if (!d || !d.ready) { totals.append(h("div", "st-idle", d && d.ready === false ? "Reading your log. The first time takes a few seconds for a big log" : "Reading your log…")); empty(); return; }
  if (!d.found) { totals.append(h("div", "st-idle", "Your game log wasn’t found. Play once and it appears here")); empty(); return; }
  const s = d[fmStats.period] || d.today;
  const total = (big, label) => { const r = h("div", "dk-total"); r.append(h("b", "", big), h("span", "", label)); return r; };
  totals.append(total(fmHours(s.hours), "played · " + s.areas + " zones entered"),
    total(String(s.maps), s.maps ? "Maps · About " + Math.round(s.mapMinutes) + " min each" : "Maps"),
    total(String(s.levelUps), s.levelsPerHour ? "levels gained · " + s.levelsPerHour + " an hour" : "levels gained"),
    total(String(s.deaths), s.deaths === 1 ? "death" : "deaths"));
  const max = Math.max(0.5, ...d.days.map((x) => x.hours));
  d.days.forEach((x) => {
    const col = h("div", "st-day");
    col.title = x.date + ": " + fmHours(x.hours) + ", " + x.areas + " zones";
    const bar = h("div", "st-day-bar" + (x.hours > 0 ? " on" : ""));
    bar.style.height = Math.round((x.hours / max) * 100) + "%";
    col.append(bar, h("span", "st-day-label", x.date.slice(8)));
    days.append(col);
  });
  if (!s.zones.length) zones.append(h("div", "st-idle", "Nothing in this period yet"));
  const top = Math.max(1, ...s.zones.map((z) => z.minutes));
  s.zones.forEach((z) => {
    const row = h("div", "st-zone"), track = h("span", "st-track"), fill = h("i", "");
    fill.style.width = Math.round((z.minutes / top) * 100) + "%";
    track.append(fill);
    row.append(h("span", "st-zone-name", z.name), track, h("span", "st-zone-val", fmMins(z.minutes) + " · " + z.visits + "×"));
    zones.append(row);
  });
  if (!s.characters.length) chars.append(h("div", "st-idle", "No character played in this period"));
  s.characters.forEach((c) => {
    const row = h("div", "st-char");
    row.append(h("span", "", c.name + (c.cls ? " · " + c.cls : "")),
      h("span", "st-dim", (c.to ? "Level " + (c.from ? c.from + " to " : "") + c.to : "") + (c.ups ? " · " + c.ups + " gained" : "") + " · " + fmHours(c.hours) + (c.deaths ? " · " + c.deaths + " died" : "")));
    chars.append(row);
  });
  note.textContent = (d.lastLine ? "Log up to " + d.lastLine + ". " : "") + "A stay in one zone counts for at most 30 minutes, so a game left open isn’t counted as play";
}
setInterval(() => { if (currentPage === "stats" && !document.hidden) fmStatsAsk(); }, 10000);

function fmAddPage(id, eyebrow, title, lead, icon, label, after, near) {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-" + id;
  const head = h("div", "page-head"), box = h("div");
  box.append(h("div", "eyebrow", eyebrow), h("h1", "", title), h("p", "lead", lead));
  head.append(box); page.append(head);
  const at = $(after) || $("page-zone");
  if (at) at.after(page);
  const button = h("button", "nav");
  button.dataset.page = id; button.title = label;
  button.innerHTML = icon;
  button.append(h("span", "", label));
  button.addEventListener("click", () => { showPage(id, "First Mate", label); fmPageOpened(id); });
  const n = document.querySelector('#nav .nav[data-page="' + near + '"]') || document.querySelector('#nav .nav[data-page="zone"]');
  if (n) n.after(button);
  return page;
}
function fmPageOpened(id) {
  if (id === "dust") post({ type: "fmdustget" });
  if (id === "lookup") { const i = $("lk-input"); if (i) i.focus(); }
}
const fmNum = (x) => Number(x).toLocaleString();

const fmLk = { results: [], info: null, q: "", ready: true, game: "poe1" };
const fmLkTwo = () => document.body.classList.contains("fm-poe2");
function fmLkAsk() { post({ type: "fmlookup", q: fmLk.q, game: fmLk.game }); }
function fmLkGame() {
  const game = fmLkTwo() ? "poe2" : "poe1";
  if (game === fmLk.game) return;
  fmLk.game = game; fmLk.results = []; fmLk.info = null;
  const page = $("page-lookup"), input = $("lk-input");
  const lead = page && page.querySelector(".lead");
  if (lead) lead.textContent = game === "poe2" ? "Type a PoE 2 unique's name, its base or its slot to see what it does" : "Type a unique's name, its slot or a boss to see its tier, where it comes from and what it disenchants for";
  if (input) input.placeholder = game === "poe2" ? "Ab Aeterno, belt, Kaom…" : "Kaom belt, Headhunter, Sirus…";
  if (fmLk.q.trim()) fmLkAsk();
  fmLkDraw();
}
(function addLookup() {
  const page = fmAddPage("lookup", "Items", "Look up", "Type a unique's name, its slot or a boss to see its tier, where it comes from and what it disenchants for",
    '<svg viewBox="0 0 16 16" aria-hidden="true"><circle cx="7" cy="7" r="4.5"/><path d="M10.5 10.5l3 3"/></svg>', "Look up", "page-stats", "stats");
  const panel = h("div", "panel fm-lk");
  const input = h("input", "fm-lk-input");
  input.id = "lk-input"; input.type = "text"; input.autocomplete = "off"; input.spellcheck = false;
  input.placeholder = "Kaom belt, Headhunter, Sirus…"; input.setAttribute("aria-label", "Unique name");
  let timer = 0;
  input.addEventListener("input", () => { fmLk.q = input.value; clearTimeout(timer); timer = setTimeout(fmLkAsk, 120); });
  input.addEventListener("keydown", (e) => { if (e.key === "Enter" && fmLk.results[0]) post({ type: "fmunique", name: fmLk.results[0].name, variant: fmLk.results[0].variant, game: fmLk.game }); });
  const cols = h("div", "fm-lk-cols"), list = h("div", "fm-lk-list"), card = h("div", "fm-lk-card");
  list.id = "lk-list"; card.id = "lk-card";
  cols.append(list, card); panel.append(input, cols); page.append(panel);
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "fmlookupres" && m.q === fmLk.q && (m.game || "poe1") === fmLk.game) { fmLk.results = m.results || []; fmLk.ready = m.ready; fmLkDraw(); }
    if (m.type === "fmuniqueinfo" && (m.game || "poe1") === fmLk.game) { fmLk.info = m.info; fmLkDraw(); }
  });
  fmLkDraw();
})();
function fmLkDraw() {
  const list = $("lk-list"), card = $("lk-card");
  if (!list) return;
  list.textContent = ""; card.textContent = "";
  if (!fmLk.ready) list.append(h("div", "st-idle", "The unique list couldn’t be read"));
  else if (!fmLk.q.trim()) list.append(h("div", "st-idle", "Type a unique, a slot or a boss"));
  else if (!fmLk.results.length) list.append(h("div", "st-idle", "Nothing with that name"));
  fmLk.results.forEach((r) => {
    const b = h("button", "fm-lk-hit" + (fmLk.info && fmLk.info.name === r.name ? " on" : ""));
    b.type = "button";
    b.append(h("span", "fm-lk-name", r.name), h("span", "fm-lk-tier", fmLk.game === "poe2" ? r.category || "" : r.tier || "No tier"));
    b.title = r.baseType || "";
    b.addEventListener("click", () => post({ type: "fmunique", name: r.name, variant: r.variant, game: fmLk.game }));
    list.append(b);
  });
  const i = fmLk.info;
  if (!i) return;
  if (i.game === "poe2") { fmLkDraw2(card, i); return; }
  card.append(h("div", "fm-lk-tier big", i.tier || "Not in the tier list"), h("h2", "fm-lk-title", i.name), h("div", "st-dim", [i.baseType, i.league].filter(Boolean).join(" · ")));
  if (i.variants.length > 1) {
    const v = h("div", "fm-lk-vars");
    i.variants.forEach((x) => {
      const b = h("button", "btn" + (x.variant === i.variant ? " primary" : ""), (x.variant || "Normal") + " " + x.tier);
      b.type = "button";
      b.addEventListener("click", () => post({ type: "fmunique", name: i.name, variant: x.variant }));
      v.append(b);
    });
    card.append(v);
  }
  if (i.dropText) card.append(h("div", "st-dim", i.dropText));
  const sec = (title) => { const s = h("div", "fm-lk-sec"); s.append(h("div", "panel-title", title)); card.append(s); return s; };
  const from = sec("Where it comes from");
  if (i.sources.length) { const ul = h("ul", "fm-lk-src"); i.sources.forEach((s) => ul.append(h("li", "", s))); from.append(ul); }
  else from.append(h("div", "st-idle", "No source is known for it"));
  if (i.sources.some((s) => /%/.test(s))) from.append(h("div", "st-dim", "Percentages are estimates"));
  const worth = sec("Worth");
  worth.append(h("div", "fm-lk-row", i.dust != null ? fmNum(i.dust) + " dust · " + i.dustNote : i.dustNote));
  worth.append(h("div", "fm-lk-row", i.price ? "Price today: " + i.price : "No price listed today"));
}

function fmLkDraw2(card, i) {
  card.append(h("div", "fm-lk-tier big", i.category || "Unique"), h("h2", "fm-lk-title", i.name),
    h("div", "st-dim", [i.baseType, i.level > 1 ? "Level " + i.level + " needed" : ""].filter(Boolean).join(" · ")));
  const sec = (title) => { const s = h("div", "fm-lk-sec"); s.append(h("div", "panel-title", title)); card.append(s); return s; };
  const does = sec("What it does"), ul = h("ul", "fm-lk-src");
  (i.mods || []).forEach((m) => ul.append(h("li", "", m)));
  does.append(ul);
  if (i.cultivated && i.cultivated.length) {
    const c = sec("Cultivated, it can also have"), cl = h("ul", "fm-lk-src");
    i.cultivated.forEach((m) => cl.append(h("li", "", m)));
    c.append(cl);
  }
  sec("Where it comes from").append(h("div", "st-idle", "No drop place is known for it"));
  card.append(h("div", "st-dim", "From poe2db, patch 0.5"));
}

const fmDn = { d: null, take: false, problem: "" };
try { fmDn.take = localStorage.getItem("fmDustTake") === "1"; } catch (e) {  }
(function addDust() {
  const page = fmAddPage("dust", "Items", "Dust notes", "Copy an item in the game with Ctrl+Alt+C, disenchant it, then type the dust it gave. After a few rares First Mate works out an estimate",
    '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M8 2.5l1.6 3.4 3.4 1.6-3.4 1.6L8 12.5l-1.6-3.4L3 7.5l3.4-1.6z"/></svg>', "Dust notes", "page-lookup", "lookup");
  const panel = h("div", "panel");
  const row = h("label", "row"), text = h("span", "row-text"), sw = h("input", "toggle");
  sw.type = "checkbox"; sw.id = "dn-take"; sw.checked = fmDn.take;
  text.append(h("span", "row-label", "Note the items I copy"), h("span", "row-note", "While this is on, every item you copy in the game is added here. Only the item's text, kept on this PC. Nothing is pressed for you"));
  row.append(text, sw);
  sw.addEventListener("change", () => { fmDn.take = sw.checked; try { localStorage.setItem("fmDustTake", sw.checked ? "1" : "0"); } catch (e) {  } post({ type: "fmdusttake", on: sw.checked }); });
  const paste = h("textarea", "fm-dn-paste");
  paste.placeholder = "Or paste an item’s text here"; paste.rows = 3;
  const add = h("button", "btn", "Add");
  add.type = "button";
  add.addEventListener("click", () => { if (paste.value.trim()) { post({ type: "fmdustadd", text: paste.value }); paste.value = ""; } });
  const addRow = h("div", "fm-dn-add");
  addRow.append(paste, add);
  const model = h("div", "fm-dn-model"), list = h("div", "fm-dn-list");
  model.id = "dn-model"; list.id = "dn-list";
  panel.append(row, addRow, model);
  const notes = h("div", "panel");
  notes.append(h("div", "panel-title", "Noted items"), list);
  page.append(panel, notes);
  list.append(h("div", "st-idle", fmDnEmpty()));
  sw.addEventListener("change", () => { if (!fmDn.d || !fmDn.d.notes.length) list.replaceChildren(h("div", "st-idle", fmDnEmpty())); });
  post({ type: "fmdusttake", on: fmDn.take });
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || m.type !== "fmdust") return;
    fmDn.d = m.data; fmDn.problem = m.problem || "";
    fmDnDraw();
  });
})();
function fmDnEmpty() {
  return fmDn.take ? "Copy an item in the game with Ctrl+Alt+C and it shows here" : "Turn on Note the items I copy, then copy an item in the game with Ctrl+Alt+C and it shows here";
}
function fmDnDraw() {
  const model = $("dn-model"), list = $("dn-list"), d = fmDn.d;
  if (!list || !d) return;
  model.textContent = ""; list.textContent = "";
  if (fmDn.problem) model.append(h("div", "fm-dn-problem", fmDn.problem));
  model.append(h("div", "st-dim", d.model ? "Estimate from " + d.model.count + " rares: item level adds " + d.model.levelPercent + "% a level, each influence " + d.model.influencePercent + "%"
    : d.rares + " of " + d.needed + " rares with their dust noted. The estimate starts after that"));
  if (!d.notes.length) list.append(h("div", "st-idle", fmDnEmpty()));
  d.notes.forEach((n) => {
    const r = h("div", "fm-dn-note");
    const words = h("div", "fm-dn-words");
    words.append(h("span", "fm-dn-name", n.name || n.baseType), h("span", "st-dim", [n.rarity, n.itemLevel ? "Item level " + n.itemLevel : "", n.corrupted ? "Corrupted" : "", n.hasTiers ? "" : "No mod tiers (copy with Ctrl+Alt+C)"].filter(Boolean).join(" · ")));
    if (n.estimate) words.append(h("span", "st-dim", "Estimate " + fmNum(n.estimate.low) + " to " + fmNum(n.estimate.high)));
    const box = h("input", "fm-dn-dust");
    box.type = "text"; box.inputMode = "numeric"; box.placeholder = "Dust"; box.value = n.dust ? String(n.dust) : "";
    box.setAttribute("aria-label", "Dust it gave");
    box.addEventListener("change", () => { const v = Number(box.value.replace(/[ ,.]/g, "")); post({ type: "fmdustset", id: n.id, dust: v > 0 ? v : null }); });
    const del = h("button", "btn", "Delete");
    del.type = "button";
    del.addEventListener("click", () => post({ type: "fmdustdel", id: n.id }));
    r.append(words, box, del);
    list.append(r);
  });
}

(function addPerms() {
  const page = $("page-guide");
  if (!page || typeof guide === "undefined") return;
  const panel = h("div", "panel fm-perms hidden");
  panel.id = "fm-perms";
  page.append(panel);
  let hand = {};
  try { hand = JSON.parse(localStorage.getItem("fmPermsHand") || "{}") || {}; } catch (e) { hand = {}; }
  const handBase = () => (guide.game === "poe2" && guide.char2 !== undefined ? "poe2:" + (guide.char2 || "?") : guide.game);
  const handKey = (p) => handBase() + ":" + p.i;
  const keepHand = () => { try { localStorage.setItem("fmPermsHand", JSON.stringify(hand)); } catch (e) {  } };
  const baseOf = (k) => k.slice(0, k.lastIndexOf(":"));
  window.fmPermsClear = (base) => { Object.keys(hand).forEach((k) => { if (baseOf(k) === (base || handBase())) delete hand[k]; }); keepHand(); };
  window.fmPermsMove = (from, to) => {
    Object.keys(hand).forEach((k) => { if (baseOf(k) === from) { hand[to + k.slice(from.length)] = hand[k]; delete hand[k]; } });
    keepHand();
  };
  const actName = (a) => (a > 4 ? "Interludes" : "Act " + a);
  const byLog = (i) => i < guide.at || !!guide.done[i];
  const passed = (p) => byLog(p.i) || !!hand[handKey(p)];
  const item = (p) => {
    const got = passed(p);
    const r = h("div", "fm-perm" + (got ? " got" : ""));
    r.setAttribute("role", "checkbox"); r.setAttribute("aria-checked", got ? "true" : "false"); r.tabIndex = 0;
    r.title = byLog(p.i) ? "Taken, from the game's log" : got ? "Ticked by hand. Click to untick" : "Click to tick by hand";
    r.append(h("span", "fm-perm-mark", got ? "✓" : ""), h("span", "fm-perm-what", p.what), h("span", "fm-perm-how", p.how));
    const flip = () => { if (byLog(p.i)) return; if (hand[handKey(p)]) delete hand[handKey(p)]; else hand[handKey(p)] = 1; keepHand(); draw(); };
    r.addEventListener("click", flip);
    r.addEventListener("keydown", (e) => { if (e.key === " " || e.key === "Enter") { e.preventDefault(); flip(); } });
    return r;
  };
  const next = h("div", "fm-next-reward hidden");
  next.id = "fm-next-reward";
  const placeNext = () => {
    if (next.isConnected) return;
    const plan = $("zone-plan") && $("zone-plan").closest(".panel");
    if (plan) plan.after(next);
  };
  const draw = () => {
    const on = guide.game === "poe2" && guide.steps.length > 0;
    panel.classList.toggle("hidden", !on);
    placeNext();
    if (!on) { next.classList.add("hidden"); return; }
    const perms = [];
    guide.steps.forEach((s, i) => {
      const line = (s.subs || []).find((x) => /^Permanent:\s*/i.test(x));
      if (line) {
        const raw = line.replace(/^Permanent:\s*/i, "");
        perms.push({ i, act: s.act, raw, what: raw.replace(/^./, (c) => c.toUpperCase()), how: s.t });
      }
    });
    const cur = guide.steps[Math.min(guide.at, guide.steps.length - 1)].act;
    const got = perms.filter(passed).length;
    const count = (a) => { const all = perms.filter((p) => p.act === a); return all.filter(passed).length + " of " + all.length; };
    panel.replaceChildren(h("div", "panel-title", "Permanent rewards"), h("div", "row-note fm-perms-sum", got + " of " + perms.length + " taken on this route"));
    const left = perms.filter((p) => p.act === cur && !passed(p));
    if (left.length) {
      panel.append(h("div", "fm-perms-act now", "Still to get in " + (cur > 4 ? "the Interludes" : "Act " + cur) + " · " + count(cur)));
      left.forEach((p) => panel.append(item(p)));
    }
    [...new Set(perms.map((p) => p.act))].forEach((a) => {
      const these = perms.filter((p) => p.act === a && !(a === cur && !passed(p)));
      if (!these.length) return;
      panel.append(h("div", "fm-perms-act" + (a === cur && !left.length ? " now" : ""), actName(a) + " · " + count(a)));
      these.forEach((p) => panel.append(item(p)));
    });
    const n = left[0];
    next.classList.toggle("hidden", !(guide.on && n));
    if (guide.on && n) next.textContent = "Next reward: " + n.raw + ", " + n.how.replace(/^./, (c) => c.toLowerCase());
  };
  const before = drawGuide;
  drawGuide = function () { const out = before.apply(this, arguments); try { draw(); } catch (e) {  } return out; };
  draw();
})();

var fmChar2 = { level: 0 };
const FM_GUIDE_KEYS = ["At", "Done", "Here", "Last", "Check"];
const fmGuideBase = (name) => "guide2" + (name === undefined ? "" : ":" + (name || "?"));
const fmPermBase = (name) => "poe2" + (name === undefined ? "" : ":" + (name || "?"));
function fmGuideMove(from, to) {
  try {
    FM_GUIDE_KEYS.forEach((k) => {
      const v = localStorage.getItem(from + k);
      if (v !== null) localStorage.setItem(to + k, v);
      localStorage.removeItem(from + k);
    });
  } catch (e) {  }
}
function fmGuideForget(base) {
  try { FM_GUIDE_KEYS.forEach((k) => localStorage.removeItem(base + k)); } catch (e) {  }
}
const fmGuideHas = (base) => { try { return localStorage.getItem(base + "At") !== null; } catch (e) { return false; } };
function fmGuideRedraw() {
  guideRowsKey = "";
  drawGuide();
  if (state.zone) drawZone();
  sendOverlay();
}
function fmChar2Use(name, level, fresh) {
  const from = guide.char2;
  if (fresh) {
    if (guide.game === "poe2" && from !== "") keepGuide();
    fmGuideForget(fmGuideBase(""));
    if (window.fmPermsClear) fmPermsClear(fmPermBase(""));
  } else if (name === from) {
    if (guide.game === "poe2") fmGuideRedraw();
    return;
  } else {
    if (guide.game === "poe2") keepGuide();
    if (name && !fmGuideHas(fmGuideBase(name))) {
      if (from === "") {
        fmGuideMove(fmGuideBase(""), fmGuideBase(name));
        if (window.fmPermsMove) fmPermsMove(fmPermBase(""), fmPermBase(name));
      } else if (from === undefined && level > 2) {
        fmGuideMove(fmGuideBase(undefined), fmGuideBase(name));
        if (window.fmPermsMove) fmPermsMove(fmPermBase(undefined), fmPermBase(name));
      }
    }
  }
  guide.char2 = fresh ? "" : name;
  try { localStorage.setItem("fmChar2", guide.char2); } catch (e) {  }
  if (guide.game !== "poe2") return;
  guide.pending = null;
  guideLoadState();
  fmGuideRedraw();
}
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => {
  const m = e.data;
  if (!m || m.type !== "fmchar2" || typeof m.name !== "string") return;
  fmChar2.level = m.level || 0;
  fmChar2.name = m.name;
  fmChar2Use(m.name, fmChar2.level, !!m.fresh);
  if (typeof fmCoachRedraw === "function") fmCoachRedraw();
});

(function addNewCharacter() {
  const on = $("guide-on");
  const panel = on && on.closest(".panel");
  if (!panel) return;
  const row = h("div", "row"), text = h("span", "row-text");
  text.append(h("span", "row-label", "Start a new character"), h("span", "row-note", "The guide goes back to its first step and the reward ticks are cleared. In Path of Exile 2 it also happens by itself when a new character makes its first zone, and each character keeps its own place"));
  const btn = h("button", "btn", "Start over");
  btn.type = "button";
  let armed = 0;
  btn.addEventListener("click", () => {
    if (!armed) {
      btn.textContent = "Click again to start over";
      armed = setTimeout(() => { armed = 0; btn.textContent = "Start over"; }, 4000);
      return;
    }
    clearTimeout(armed); armed = 0; btn.textContent = "Start over";
    if (guide.game === "poe2") {
      keepGuide();
      fmChar2Use("", 1, true);
    } else {
      guide.at = 0; guide.done = {}; guide.here = -1; guide.last = null;
      try { localStorage.removeItem(guideKey("Last")); } catch (e) {  }
      if (window.fmPermsClear) fmPermsClear();
      keepGuide();
      fmGuideRedraw();
    }
  });
  row.append(text, btn);
  panel.append(row);
})();

var fmLevel = { on: true, weapon: {}, flask: {}, level1: 0 };
const FM_FLASK2 = [["Lesser", 1], ["Medium", 4], ["Greater", 10], ["Grand", 16], ["Giant", 23], ["Colossal", 30], ["Gargantuan", 40], ["Transcendent", 50], ["Ultimate", 60]];
const FM_COIN2 = [
  ["G1_5", "G1_12", "Use your Orbs of Transmutation and Augmentation on your weapon, or on a better base from the vendor"],
  ["G1_13_2", "G2_1", "The blacksmith's chest in Ogham Village has an Artificer's Orb: it adds a rune socket to a weapon or armour"],
  ["G2_1", "G2_4_3", "Keep your Regal Orbs for a good magic weapon you'll use for a while, not one you'll replace in a few levels"],
  ["G2_4_3", "G2_8", "Use your Lesser Jeweller's Orb on your main skill gem: one more support socket"],
  ["G4_8a", "G4_10", "The two bells here give Exalted and Regal Orbs. Spend them on gear you'll keep into maps"],
];
const fmLevelNow = () => (guide.game === "poe2" ? fmChar2.level : fmLevel.level1) || 0;
function fmCoinTip() {
  if (guide.game !== "poe2" || !guide.steps.length) return "";
  const first = (area) => guide.steps.findIndex((s) => s.enter === area);
  for (const [from, to, tip] of FM_COIN2) {
    const a = first(from), b = first(to);
    if (a >= 0 && b > a && guide.at > a && guide.at <= b) return tip;
  }
  return "";
}
function fmCoachGone() { try { const v = JSON.parse(localStorage.getItem(guideKey("CoachGone")) || "[]"); return Array.isArray(v) ? v : []; } catch (e) { return []; } }
function fmCoachHide(id) {
  const gone = fmCoachGone().filter((x) => x !== id).concat(id).slice(-60);
  try { localStorage.setItem(guideKey("CoachGone"), JSON.stringify(gone)); } catch (e) {  }
  guideRowsKey = ""; drawGuide(); sendOverlay();
}
function fmCoachLine() { return fmCoachNotes().map((n) => n.text).join(". "); }
function fmCoachBlock(box) {
  const notes = fmCoachNotes();
  if (!notes.length) return;
  const wrap = h("div", "fm-coach");
  notes.forEach((n) => {
    const row = h("div", "guide-reward fm-coach-note");
    const x = h("button", "fm-coach-x", "\u00d7");
    x.type = "button"; x.title = "Hide this note";
    x.addEventListener("click", () => fmCoachHide(n.id));
    row.append(h("span", "", n.text), x);
    wrap.append(row);
  });
  box.append(wrap);
}
function fmCoachNotes() {
  if (typeof fmLevel === "undefined" || !fmLevel || !fmLevel.on) return [];
  const all = [], gone = fmCoachGone();
  const out = { push: (text, id) => all.push({ text, id: id || text }) };
  const level = fmLevelNow(), w = fmLevel.weapon[guide.game];
  if (level > 0 && w && w.level > 0 && level - w.level >= 6) out.push("Your weapon is " + (level - w.level) + " levels old: check the vendor", "weapon|" + w.level + "|" + Math.floor((level - w.level) / 3));
  const f = fmLevel.flask[guide.game];
  if (guide.game === "poe2" && level > 0 && f) {
    const best = FM_FLASK2.reduce((n, s, i) => (s[1] <= level ? i : n), 0), have = FM_FLASK2.reduce((n, s, i) => (s[1] <= f.level ? i : n), 0);
    if (best - have >= 2) out.push("Your life flask is " + (best - have) + " sizes behind: look for a " + FM_FLASK2[best][0] + " Life Flask at the vendor", "flask|" + best);
  }
  const due = guide.game === "poe2" && typeof fmPlannerDue === "function" ? fmPlannerDue(level) : "";
  if (due) out.push(due, "build|" + due.replace(/ at level \d+/, ""));
  const coin = fmCoinTip();
  if (coin) out.push(coin);
  return all.filter((n) => !gone.includes(n.id));
}
function fmCoachRedraw() { if (typeof fmRewardRedraw === "function") fmRewardRedraw(); }

const FM_ELEMENTS = [["fire", /\b(fire|burning|fiery|flames?)\b/i], ["cold", /\b(ice|cold|frost|freeze)\b/i], ["lightning", /\blightning\b/i], ["chaos", /\b(poison|chaos)\b/i]];
const fmBossBase = guideBoss;
guideBoss = function (st) {
  const b = fmBossBase(st);
  if (!b || !fmLevel.on) return b;
  const kinds = FM_ELEMENTS.filter(([, re]) => b.tips.some((t) => re.test(t))).map(([k]) => k);
  if (!kinds.length) return b;
  const words = kinds.length === 1 ? kinds[0] : kinds.slice(0, -1).join(", ") + " and " + kinds[kinds.length - 1];
  return { name: b.name, guide: b.guide, area: b.area, tips: b.tips.concat("It hits with " + words + ": check your " + words + " resistance first") };
};

(function addLevellingTips() {
  const sw = fmSwitchRow("set-levelling", "Leveling tips", "Copy a weapon (Ctrl+C) to compare it with yours and your build, a flask or charm (Path of Exile 2) to see how it fits your level. The guide says when your weapon or life flask falls behind, what to do with your currency and which resistances a boss tests. Uses your level from the log, nothing is sent", true);
  sw.addEventListener("change", () => post({ type: "fmlevelling", on: sw.checked }));
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "character" && m.current && m.current.level > 0) { fmLevel.level1 = m.current.level; fmCoachRedraw(); return; }
    if (m.type !== "fmlevelling") return;
    fmLevel.on = !!m.on; fmLevel.weapon = m.weapon || {}; fmLevel.flask = m.flask || {};
    sw.checked = fmLevel.on;
    guideRowsKey = "";
    fmCoachRedraw();
  });
  post({ type: "fmlevelling" });
})();

var fmGx = { open: "" };
function fmGxName(area) { return (area && (guide.names[area] || area)) || ""; }
function fmGxMoveFrom(i) {
  for (let j = Math.max(0, i); j < guide.steps.length; j++) if (guideIsMove(guide.steps[j])) return j;
  return -1;
}
function fmGxStuck(box) {
  const cur = guide.steps[Math.min(guide.at, guide.steps.length - 1)];
  if (!cur) return;
  const here = guide.last;
  const add = (cls, text) => box.append(h("div", cls, text));
  add("fm-gx-title", "Where am I stuck?");
  if (here) add("guide-sub", "You're in " + fmGxName(here));
  let ahead = -1, behind = -1;
  if (here && !/town/i.test(here)) {
    for (let i = guide.at; i < guide.steps.length && ahead < 0; i++) if (guide.steps[i].enter === here) ahead = i;
    for (let i = guide.at - 1; i >= 0 && behind < 0; i--) if (guide.steps[i].enter === here) behind = i;
  }
  const curArea = (() => { for (let i = guide.at - 1; i >= 0; i--) if (guide.steps[i].enter) return guide.steps[i].enter; return ""; })();
  if (ahead > guide.at + 1 && here !== curArea) {
    add("guide-sub", "The guide is behind you: it still has steps before " + fmGxName(here));
    const b = h("button", "exit-chip", "Move the guide to " + fmGxName(here));
    b.addEventListener("click", () => {
      fmGx.open = "";
      if (typeof fmCkOn === "function" && fmCkOn()) {
        fmCk.list.forEach((o) => { if (o.i <= ahead && !fmCkDone(o)) fmCk.state[o.id] = o.go ? "seen" : "skipped"; });
        fmCkKeep(); fmCkRedraw();
        return;
      }
      guide.at = ahead + 1; guide.done = {}; guide.here = -1; keepGuide(); drawGuide(); if (state.zone) drawZone(); sendOverlay();
    });
    box.append(b);
  } else if (behind >= 0 && here !== curArea && ahead < 0) {
    add("guide-sub", "You're back in " + fmGxName(here) + ". The guide carries on from " + (fmGxName(curArea) || "where you were"));
  }
  add("fm-gx-label", "What to do now");
  add("guide-line first", cur.t);
  (cur.subs || []).forEach((t) => add("guide-sub", t));
  const boss = typeof guideBoss === "function" ? guideBoss(cur) : null;
  if (boss) { add("guide-boss", boss.name); boss.tips.forEach((t) => add("guide-sub", t)); }
  const way = [];
  let at = guide.at;
  while (way.length < 3) {
    const m = fmGxMoveFrom(at);
    if (m < 0) break;
    const s = guide.steps[m];
    way.push(s.enter ? fmGxName(s.enter) : s.wp ? "the " + fmGxName(s.wp) + " waypoint" : "town");
    at = m + 1;
  }
  if (way.length) { add("fm-gx-label", "The way on"); add("guide-sub", way.join(" → ")); }
  add("fm-gx-label", "Still stuck?");
  add("guide-sub", "Quest items show on the map with a marker. If the guide is wrong about where you are, use Back a step or Step done");
}
function fmGxAct(box) {
  const cur = guide.steps[Math.min(guide.at, guide.steps.length - 1)];
  if (!cur) return;
  const act = cur.act;
  const title = guide.game === "poe2" && act > 4 ? "Interludes" : "Act " + act;
  box.append(h("div", "fm-gx-title", title + " overview"));
  const seen = new Set(), zones = [];
  let left = 0;
  guide.steps.forEach((s, i) => {
    if (s.act !== act) return;
    if (i >= guide.at && !guide.done[i]) left++;
    if (!s.enter || /town/i.test(s.enter) || seen.has(s.enter)) return;
    seen.add(s.enter);
    zones.push({ area: s.enter, i });
  });
  box.append(h("div", "guide-sub", left === 0 ? "Every step of this act is done" : left + " step" + (left === 1 ? "" : "s") + " left in this act"));
  zones.forEach((z) => {
    const done = z.i < guide.at, now = z.area === guide.last;
    const r = h("div", "fm-gx-zone" + (done ? " done" : "") + (now ? " now" : ""), (done ? "✓ " : now ? "● " : "○ ") + fmGxName(z.area));
    box.append(r);
  });
}
const fmGxBase = drawGuide;
drawGuide = function () {
  fmGxBase();
  const card = $("guide-card");
  if (!card || card.classList.contains("hidden") || !guide.on || !guide.steps.length) return;
  const row = card.querySelector(".guide-buttons");
  if (!row) return;
  const chip = (text, key) => {
    const b = h("button", "exit-chip" + (fmGx.open === key ? " fm-gx-on" : ""), text);
    b.addEventListener("click", () => { fmGx.open = fmGx.open === key ? "" : key; drawGuide(); });
    row.prepend(b);
  };
  chip("Act overview", "act");
  chip("Where am I stuck?", "stuck");
  if (!fmGx.open) return;
  const box = h("div", "fm-gx-box");
  if (fmGx.open === "stuck") fmGxStuck(box); else fmGxAct(box);
  row.after(box);
};

const FM_BOSS_EXTRA = { G1_3: "The Devourer (optional)", G1_4: "The Brambleghast (optional)", G1_6: "The Rotten Druid (optional)", G1_10: "The Rotten Druid" };
const FM_BOSS_OPTIONAL = ["Beira of the Rotten Pack", "The Crowbell", "The King in the Mists", "Candlemass, the Living Rite"];
const FM_LONE_CHECKPOINT = { G1_4: "Areagne's Hut", G1_9: "Embattled Trove", G1_14: "The Gallows", G1_7: "Sarcophagus", G1_8: "Forgotten Riches" };
function fmLoneCheckpoint(d) {
  const name = FM_LONE_CHECKPOINT[d.area];
  if (!name || d.fmLone) return;
  d.fmLone = true;
  const first = name.toLowerCase().replace(/^the /, "").split(/[ ']/)[0];
  if (d.marks.some((m) => m && String(m.name || "").toLowerCase().indexOf(first) >= 0)) return;
  const near = (d.exits || []).filter(Boolean).map((e) => [e.x, e.y]).concat(d.marks.filter((m) => m && !/^Checkpoint/i.test(m.name || "")).map((m) => [m.x, m.y]));
  const alone = d.marks.filter((m) => m && /^Checkpoint/i.test(m.name || "") && Number.isFinite(m.x) && Number.isFinite(m.y) && !near.some(([x, y]) => Math.hypot(x - m.x, y - m.y) < 170));
  if (alone.length !== 1) return;
  alone[0].name = name;
  state.zlayer = null;
}
function fmBossNames(d) {
  if (!d || !Array.isArray(d.marks)) return;
  d.marks.forEach((m) => {
    const named = m && /^(Boss|Side|NPC):\s*(.+)$/i.exec(m.name || "");
    if (named) { m.name = named[2].trim(); m.was = named[1].toLowerCase(); state.zlayer = null; }
  });
  fmLoneCheckpoint(d);
  if (!window.bosses2) return;
  let here = window.bosses2.filter((b) => b.area === d.area);
  if (!here.length && FM_BOSS_EXTRA[d.area]) here = [{ name: FM_BOSS_EXTRA[d.area] }];
  if (here.length !== 1) return;
  let changed = false;
  d.marks.forEach((m) => { if (m && /^Boss( \d+)?$/i.test(m.name || "")) { m.name = here[0].name + (FM_BOSS_OPTIONAL.includes(here[0].name) ? " (optional)" : ""); changed = true; } });
  if (changed) state.zlayer = null;
}
const fmDzBase = drawZone;
drawZone = function () {
  if (state.zone && state.zone.data && fmGameOf(state.zone.data.area) === "poe2") fmBossNames(state.zone.data);
  return fmDzBase.apply(this, arguments);
};
function fmGxZoneOf(i) {
  for (let j = Math.min(i, guide.steps.length - 1); j >= 0; j--) {
    const s = guide.steps[j];
    if (s.enter && !/town/i.test(s.enter) && (j < i || !guideIsMove(guide.steps[i]))) return s.enter;
    if (j < i && s.wp) return /town/i.test(s.wp) ? "" : s.wp;
    if (j < i && (s.town || (s.enter && /town/i.test(s.enter)))) return "";
  }
  return "";
}
function fmGxUnmarked(st) {
  const want = st && (st.mark || st.kill || st.find);
  const d = state.zone && state.zone.data;
  if (!want || !d || !Array.isArray(d.marks) || fmGxZoneOf(st.i) !== guide.last) return false;
  if (st.kill && !st.side && !st.mark && d.marks.some((m) => /^Boss( [0-9]+)?$/i.test(m.name || ""))) return false;
  const word = String(want).toLowerCase().replace(/^[0-9]+x /, "").replace(/^the /, "").split(/[ ,]+/)[0];
  if (word.length <= 2) return false;
  return !d.marks.some((m) => String(m.name || "").toLowerCase().indexOf(word) >= 0);
}
const fmGbBase = guideBlock;
guideBlock = function (max) {
  const out = fmGbBase(max);
  if (guide.game !== "poe2" || !out.length) return out;
  const firstZone = out[0].back || guideIsMove(out[0]) ? "" : fmGxZoneOf(out[0].i);
  out.forEach((s, k) => {
    if (guideIsMove(s)) return;
    const area = fmGxZoneOf(s.i), zone = fmGxName(area);
    if (!zone || s.t.toLowerCase().indexOf(zone.toLowerCase()) >= 0) return;
    if (s.back) {
      const rest = s.t.replace(/^Still to do: /, "");
      s.t = (area !== guide.last ? "Still to do, back in " + zone + ": " : "Still to do here: ") + rest;
    } else if (k === 0 || area !== firstZone) {
      s.t = zone + ": " + s.t;
    }
  });
  if (!out[0].back && fmGxUnmarked(out[0])) out[0].t += " (not on the map yet: the arrow shows the step after)";
  return out;
};
const fmGx2Base = drawGuide;
drawGuide = function () {
  fmGx2Base();
  const card = $("guide-card");
  if (!card || card.classList.contains("hidden") || !guide.on || !guide.steps.length) return;
  const list = card.querySelector(".guide-list"), row = card.querySelector(".guide-buttons");
  if (!list || !row) return;
  const old = (text) => [...row.querySelectorAll("button")].find((b) => b.textContent === text);
  const back = old("Back a step"), done = old("Step done");
  const bar = h("div", "fm-gx-nav");
  const mk = (text, cls, target) => {
    const b = h("button", "btn " + cls, text);
    b.type = "button";
    b.addEventListener("click", () => { if (target) target.click(); });
    return b;
  };
  bar.append(mk("‹ Back", "fm-gx-back", back), mk("Done, next step ›", "primary fm-gx-next", done));
  if (back) back.classList.add("hidden");
  if (done) done.classList.add("hidden");
  list.before(bar);
  const first = list.querySelector(".guide-line.first");
  if (first) first.before(h("div", "fm-gx-now", "Do this now"));
  const sub = card.querySelector(".panel-title .sm-sub"), now = guideBlock(1)[0];
  if (sub && now && guide.game === "poe2" && !now.back) {
    let a0 = now.i, b0 = now.i;
    while (a0 > 0 && !guideIsMove(guide.steps[a0 - 1])) a0--;
    while (b0 + 1 < guide.steps.length && !guideIsMove(guide.steps[b0 + 1])) b0++;
    const act = guide.steps[now.i].act, zone = fmGxName(fmGxZoneOf(now.i));
    const where = (act > 4 ? "Interludes" : "Act " + act) + (zone ? " · " + zone : "");
    const mv = guide.steps[now.i], to = mv.enter || mv.wp;
    sub.textContent = guideIsMove(mv) ? (act > 4 ? "Interludes" : "Act " + act) + " · On the way to " + (to && !/town/i.test(to) ? fmGxName(to) : "town")
      : where + " · Step " + (now.i - a0 + 1) + " of " + (b0 - a0 + 1) + " here";
  }
  if (guide.game !== "poe2" || !first) return;
  const cur = guideBlock(1)[0];
  if (!cur || cur.back || guideIsMove(cur)) return;
  const want = fmGxZoneOf(cur.i), here = guide.last;
  if (!want || !here) return;
  const same = want === here || (guide.alias && guide.alias[here] === want);
  first.after(h("div", "fm-gx-where " + (same ? "ok" : "go"), same ? "✓ You're in the right zone" : "You're in " + fmGxName(here) + ". Go to " + fmGxName(want) + " for this step"));
};

function fmHideWay(e) { return !!e && /^arena$/i.test(String(e.words || "").trim()); }

function fmOffPlan(x, y) {
  const d = state.zone && state.zone.data;
  if (!d || typeof d.floor !== "string" || !(d.step > 0)) return false;
  const fl = zoneFloor(d), cx = Math.round(x / fl.step), cy = Math.round(y / fl.step);
  for (let dy = -3; dy <= 3; dy++) for (let dx = -3; dx <= 3; dx++) if (fl.at(cx + dx, cy + dy)) return false;
  return true;
}

var fmCk = { list: [], byId: {}, state: {}, key: "", leaving: null, made: null };
const FM_CK_HOW = {};

const FM_CK_NEEDS = {
  "a1:town:go": ["a1:G1_1:the-bloated-miller"],
  "a2:G2_1:go": ["a1:G1_15:geonor"],
  "a1:G1_4:runic-seal": ["a1:town:get-the-runed-spikes-from-renly"],
  "a1:town:give-the-lute-to-una": ["a1:G1_13_1:lute"],
};
const FM_CK_FIND = { "Weapon Rack": "Refined Arms", "Hanged": "Gallows" };
const FM_CK_MARK = { "G1_5|The Rust King": "Obelisk of Rust", "G2_5_2|Iktab & Ekbab": "Ekbab", "G2_8|Vultures": "Watchful Twins",
  "G3_4|Venom": "Corpse", "G3_2_2|Lever": "Canal Mechanism", "G4_4_2|Totem": "Test", "G4_1_1|Fossil": "Doomed Mine", "G4_1_2|Golem": "Magma Twins", "G4_8a|Shield": "Church Barrier", "P2_3|Pedestal": "Djinn", "P1_2|Boss": "Siora" };
function fmCkOn() { return guide.game === "poe2" && guide.on && guide.steps.length > 0; }
function fmCkSlug(s) { return String(s || "").toLowerCase().replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "").slice(0, 40); }

function fmCkBuild() {
  if (fmCk.made === guide.steps) return;
  fmCk.made = guide.steps;
  fmCk.list = []; fmCk.byId = {};
  let zone = guide.steps.length && guide.steps[0].act === 1 && !guideIsMove(guide.steps[0]) ? "G1_1" : "";
  let visit = null;
  const used = {};
  guide.steps.forEach((s, i) => {
    const go = guideIsMove(s);
    if (go) zone = s.enter && !/town/i.test(s.enter) ? s.enter : s.wp && !/town/i.test(s.wp) ? s.wp : "";
    if (s.fmFind0 === undefined) s.fmFind0 = s.find || "";
    let id = "a" + s.act + ":" + (zone || "town") + ":" + (go ? "go" : s.key || fmCkSlug(s.kill || s.fmFind0 || s.t));
    used[id] = (used[id] || 0) + 1;
    if (used[id] > 1) id += ":" + used[id];
    const subs = s.subs || [];
    const optional = !!s.side || subs.some((x) => /^optional/i.test(x)) || /\boptional\b/i.test(s.t);
    const cap = (x) => (x ? x.charAt(0).toUpperCase() + x.slice(1) : x);
    if (s.fmSubs0 === undefined) s.fmSubs0 = subs.slice();
    const why = subs.filter((x) => /^(Reward|Permanent|Gives|Opens)/i.test(x)).map((x) => cap(x.replace(/^(Reward|Permanent):\s*/i, ""))).concat(s.why ? [s.why] : []).join(" · ");
    if (!go && FM_CK_FIND[s.fmFind0]) s.find = FM_CK_FIND[s.fmFind0];
    if (!go && FM_CK_MARK[zone + "|" + (s.kill || s.fmFind0)]) s.mark = FM_CK_MARK[zone + "|" + (s.kill || s.fmFind0)];
    const note = !go && (!!s.note || (!s.kill && !s.perm && !s.getwp && /\b(for better|if you pass|if you meet|for XP)\b/i.test(s.t) && !/\bgem\b/i.test(s.t)));
    const o = { id, i, zone, act: s.act, go, note, visit: go ? null : visit, need: s.perm ? "permanent" : s.need || (optional ? "optional" : "required"), why, text: s.t.replace(/^→\s*/, ""),
      how: s.how || FM_CK_HOW[id] || "", doneText: s.done || "", tips: s.tips || [], parts: s.parts || [], lvl: go && s.lvl > 0 ? s.lvl : 0 };
    if (go) visit = id;
    else {
      const words = s.t + " " + subs.join(" ");
      o.gem = s.gem !== undefined ? s.gem || null : /support gem/i.test(words) ? "support" : /spirit gem/i.test(words) ? "spirit" : /\bgem\b/i.test(words) ? "skill" : null;
    }
    fmCk.list.push(o); fmCk.byId[id] = o;
  });
}
function fmCkLoad() {
  const key = guideKey("Check");
  if (fmCk.key === key) return;
  fmCk.key = key;
  fmCk.leaving = null;
  fmCk.heard = {}; fmCk.ask = null;
  fmCk.state = {};
  let stored = null;
  try { stored = localStorage.getItem(key); fmCk.state = JSON.parse(stored || "null") || {}; } catch (e) { fmCk.state = {}; }
  fmCk.fileAsked = null;
  if (!stored) { fmCk.fileAsked = key; post({ type: "guideload", key }); }
  if (fmCk.state._made && !fmCk.state._fix2) {
    const firstOpen = fmCk.list.findIndex((o) => !o.go && o.need !== "optional" && !fmCk.state[o.id]);
    if (firstOpen >= 0) fmCk.list.slice(firstOpen).forEach((o) => { if (fmCk.state[o.id] === "seen") delete fmCk.state[o.id]; });
    fmCk.state._fix2 = 1;
    if (guide.last) fmCkEntered((guide.alias && guide.alias[guide.last]) || guide.last);
    fmCkKeep();
  }
  if (fmCk.state._made && !fmCk.state._fix3) {
    for (let n = 3; n <= 5; n++) { const v = fmCk.state["a1:town:go:" + (n + 1)]; if (v) fmCk.state["a1:town:go:" + n] = v; else delete fmCk.state["a1:town:go:" + n]; }
    delete fmCk.state["a1:town:go:6"];
    let front = -1;
    fmCk.list.forEach((o, k) => { if (fmCk.state[o.id] === "seen" || fmCk.state[o.id] === "ticked") front = k; });
    fmCk.list.forEach((o, k) => { if (k < front && !o.go && !o.note && !fmCk.state[o.id] && (o.need === "optional" || o.need === "recommended")) fmCk.state[o.id] = "skipped"; });
    fmCk.state._fix3 = 1;
    fmCkKeep();
  }
  if (fmCk.state._made && !fmCk.state._fix4) {
    fmCk.list.filter((o) => !o.go && o.visit && fmCk.state[o.id] === "seen" && !fmCk.state[o.visit]).forEach((o) => fmCkMark(o, null));
    const got = {};
    fmCk.list.forEach((o) => { if (o.need === "permanent" && fmCkDone(o)) got[o.id] = 1; });
    fmCk.state._got = got;
    fmCk.state._fix4 = 1;
    fmCkKeep();
  }
  if (!fmCk.state._made) {
    fmCk.list.forEach((o) => { if (o.i < guide.at || guide.done[o.i]) fmCk.state[o.id] = "seen"; });
    fmCk.state._made = 1;
    fmCk.state._fix2 = 1;
    fmCk.state._fix3 = 1;
    fmCk.state._fix4 = 1;
    const had = {};
    fmCk.list.forEach((o) => { if (o.need === "permanent" && fmCkDone(o)) had[o.id] = 1; });
    fmCk.state._got = had;
    fmCkKeep();
  }
}
function fmCkKeep() {
  try { localStorage.setItem(fmCk.key, JSON.stringify(fmCk.state)); } catch (e) {  }
  clearTimeout(fmCk.fileTimer);
  const key = fmCk.key;
  fmCk.fileTimer = setTimeout(() => { if (fmCk.key === key && fmCk.fileAsked !== key) post({ type: "guidesave", key, state: JSON.stringify(fmCk.state) }); }, 2000);
}
function fmCkFromFile(m) {
  if (m.key !== fmCk.key || fmCk.fileAsked !== m.key) return;
  fmCk.fileAsked = null;
  let st = null;
  try { st = typeof m.state === "string" ? JSON.parse(m.state) : null; } catch (e) { st = null; }
  const ticked = (o) => Object.keys(o || {}).filter((k) => k.charAt(0) !== "_").length;
  if (st && typeof st === "object" && !Array.isArray(st) && st._made && ticked(st) > ticked(fmCk.state)) { fmCk.state = st; fmCkKeep(); fmCkRedraw(); }
  else fmCkKeep();
}
const fmCkDone = (o) => !!fmCk.state[o.id];
function fmCkHere() { const a = guide.last || ""; return (guide.alias && guide.alias[a]) || a; }

function fmCkPlan() {
  const here = fmCkHere(), inTown = /town/i.test(here);
  const open = fmCk.list.filter((o) => !fmCkDone(o) && !o.note);
  let front = -1;
  fmCk.list.forEach((o, k) => { if (fmCkDone(o)) front = k; });
  const begun = (o) => !o.visit || !!fmCk.state[o.visit];
  let lastGo = null;
  fmCk.list.forEach((o) => { if (o.go && fmCkDone(o)) lastGo = o; });
  const townNow = (o) => o.zone === "" && fmCk.list.indexOf(o) <= front + 12 && (o.need === "required" || o.need === "permanent" || !lastGo || o.visit === lastGo.id);
  const hereOpen = !here ? [] : open.filter((o) => !o.go && begun(o) && (inTown ? townNow(o) : o.zone === here));
  const ranked = hereOpen;
  const nextGo = open.find((o) => o.go && fmCk.list.indexOf(o) > front) || open.find((o) => o.go) || null;
  const inHand = lastGo ? open.find((o) => !o.go && o.visit === lastGo.id && o.need !== "optional" && o.need !== "recommended" && fmCk.list.indexOf(o) > fmCk.list.indexOf(lastGo)) || null : null;
  const now = ranked[0] || inHand || nextGo || open[0] || null;
  const behind = open.filter((o) => !o.go && o !== now && !hereOpen.includes(o) && begun(o) && fmCk.list.indexOf(o) < front);
  const hereAll = fmCk.list.filter((o) => !o.go && !o.note && !inTown && !!here && o.zone === here && begun(o));
  const notes = !here || inTown ? [] : fmCk.list.filter((o) => o.note && o.zone === here && begun(o));
  const later = !here || inTown ? [] : open.filter((o) => !o.go && o.zone === here && !begun(o));
  return { now, also: ranked.filter((o) => o !== now), behind, hereAll, later, notes, here };
}
function fmCkSync() {
  if (!fmCkOn()) return;
  fmCkBuild(); fmCkLoad();
  const p = fmCkPlan();
  guide.here = -1;
  guide.done = {};
  if (!p.now) { guide.at = guide.steps.length; return; }
  guide.at = p.now.i;
  const st = guide.steps[p.now.i];
  if (fmCk.subsOn && fmCk.subsOn !== st && fmCk.subsOn.fmSubs0) fmCk.subsOn.subs = fmCk.subsOn.fmSubs0.slice();
  fmCk.subsOn = st || null;
  if (st && st.fmSubs0) {
    const partsOpen = p.now.parts.filter((x, k) => !fmCkPartDone(p.now, k));
    const pts = fmCkPtsGet();
    const cameIn = p.here ? fmCk.list.filter((o) => o.go && o.zone === p.here && o.lvl > 0 && fmCkDone(o)).pop() : null;
    const extra = [];
    if (pts.n > 0) extra.push(pts.n + " Passive point" + (pts.n === 1 ? "" : "s") + " to spend");
    if (cameIn && pts.level > 0 && pts.level < cameIn.lvl) extra.push("You're level " + pts.level + ": be about level " + cameIn.lvl + " here");
    st.subs = extra.concat(st.fmSubs0, p.now.go ? [] : partsOpen.length ? [partsOpen[0]] : p.now.how ? [p.now.how] : []);
  }
  fmCk.list.forEach((o) => { if (o.i > guide.at && (fmCkDone(o) || o.note)) guide.done[o.i] = 1; });
}
function fmCkPartDone(o, k) { const p = (fmCk.state._parts || {})[o.id]; return Array.isArray(p) && p.includes(k); }
function fmCkPartSet(o, k, on) {
  const all = fmCk.state._parts || {};
  const p = (Array.isArray(all[o.id]) ? all[o.id] : []).filter((x) => x !== k);
  if (on) p.push(k);
  all[o.id] = p;
  fmCk.state._parts = all;
  if (on && o.parts.every((x, n) => p.includes(n))) { fmCkSet(o, "ticked"); return; }
  fmCkKeep();
  fmCkRedraw();
}
function fmCkRedraw() { fmCkSync(); keepGuide(); guideRowsKey = ""; drawGuide(); if (state.zone) drawZone(); sendOverlay(); }
function fmCkGems() { const g = fmCk.state._gems || {}; return { skill: g.skill || 0, support: g.support || 0, spirit: g.spirit || 0 }; }
function fmCkGemAdd(kind, n) { const g = fmCkGems(); g[kind] = Math.max(0, g[kind] + n); fmCk.state._gems = g; }
function fmCkMark(o, how) {
  const had = fmCk.state[o.id] === "seen" || fmCk.state[o.id] === "ticked";
  const has = how === "seen" || how === "ticked";
  if (o.gem && has !== had) fmCkGemAdd(o.gem, has ? 1 : -1);
  if (how) fmCk.state[o.id] = how; else { delete fmCk.state[o.id]; if (fmCk.state._parts) delete fmCk.state._parts[o.id]; }
  if (has) (FM_CK_NEEDS[o.id] || []).forEach((id) => { const need = fmCk.byId[id]; if (need && !fmCkDone(need)) fmCkMark(need, "seen"); });
}
function fmCkSet(o, how) {
  fmCkMark(o, how);
  fmCkKeep();
  fmCkRedraw();
}

function fmCkEntered(area) {
  const town = /town/i.test(area);
  const k = fmCk.list.findIndex((o) => o.go && !fmCkDone(o) && (town ? o.zone === "" : o.zone === area));
  if (k < 0) return;
  const before = fmCk.list.slice(0, k).filter((o) => o.go && !fmCkDone(o));
  if (before.some((o) => o.zone !== "" && o.zone !== area)) return;
  if (town && before.length) return;
  before.forEach((o) => { fmCk.state[o.id] = "seen"; });
  fmCkMark(fmCk.list[k], "seen");
}

const fmCkAreaBase = guideArea;
guideArea = function (area) {
  if (guide.game !== "poe2" || !guide.steps.length || !routeReady) return fmCkAreaBase(area);
  if (!area) return;
  if (guide.alias[area]) area = guide.alias[area];
  if (area === guide.last) return;
  const from = guide.last;
  guide.last = area;
  fmCkBuild(); fmCkLoad();
  if (area === "G1_1" && !guide.char2) { fmCk.state = { _made: 1, _fix2: 1, _fix3: 1, _fix4: 1 }; }
  fmCkLeft(from);
  fmCkEntered(area);
  const left = from && !/town/i.test(from) ? fmCk.list.filter((o) => !o.go && !o.note && o.zone === from && !fmCkDone(o) && o.need !== "optional" && !o.parts.length && (!o.visit || !!fmCk.state[o.visit])) : [];
  const sentAway = from ? fmCk.list.some((o) => !o.go && o.zone === from && o.parts.length && !fmCkDone(o) && (!o.visit || !!fmCk.state[o.visit])) : false;
  fmCk.leaving = left.length && !sentAway ? { zone: from, ids: left.map((o) => o.id) } : null;
  fmCkKeep();
  fmCkSync();
  keepGuide();
};

const fmCkDrawBase = drawGuide;
drawGuide = function () {
  if (fmCkOn()) fmCkSync();
  fmCkDrawBase();
  if (!fmCkOn()) { fmCkKeyStop(); return; }
  const card = $("guide-card");
  if (!card || card.classList.contains("hidden")) return;
  const list = card.querySelector(".guide-list");
  if (!list) return;
  const p = fmCkPlan();
  const zoneName = (z) => (z ? fmGxName(z) : "Town");
  const sub = card.querySelector(".panel-title .sm-sub");
  if (sub) {
    const act = p.now ? p.now.act : (guide.steps[guide.steps.length - 1] || {}).act;
    const done = p.hereAll.filter(fmCkDone).length;
    sub.textContent = (act > 4 ? "Interludes" : "Act " + act) + (p.here && !/town/i.test(p.here) ? ", " + zoneName(p.here) + (p.hereAll.length ? ": " + done + " of " + p.hereAll.length + " done here" : "") : ", in town");
  }
  card.querySelectorAll(".fm-gx-nav, .fm-gx-now, .fm-gx-where").forEach((x) => x.remove());
  const coach = card.querySelector(".fm-coach");
  if (coach) list.after(coach);
  const typingIn = document.activeElement && document.activeElement.classList && document.activeElement.classList.contains("fm-ck-wrong-words") ? document.activeElement : null;
  const typing = !!typingIn, caret = typingIn ? typingIn.selectionStart || 0 : 0;
  list.textContent = "";
  const line = (o, cls) => {
    const row = h("label", "fm-ck-row " + cls + (fmCkDone(o) ? " done" : ""));
    const box = document.createElement("input");
    box.type = "checkbox"; box.checked = fmCkDone(o);
    box.addEventListener("change", () => fmCkSet(o, box.checked ? "ticked" : ""));
    const words = h("span", "fm-ck-words");
    const where = o.zone !== p.here && !(o.zone === "" && /town/i.test(p.here)) ? zoneName(o.zone) + ": " : "";
    words.append(h("span", "fm-ck-text", (o.go ? o.text : where + o.text)));
    const tags = [o.need === "optional" ? "Optional" : o.need === "recommended" ? "Recommended" : o.need === "permanent" ? "Permanent reward, don't skip" : "", o.why].filter(Boolean).join(" · ");
    if (tags) words.append(h("span", "fm-ck-why", tags));
    row.append(box, words);
    return row;
  };
  const head = (text) => list.append(h("div", "fm-gx-label", text));
  if (fmCk.leaving) {
    const open = fmCk.leaving.ids.map((id) => fmCk.byId[id]).filter((o) => o && !fmCkDone(o));
    if (open.length && fmCk.leaving.zone !== p.here) {
      const note = h("div", "fm-ck-leave");
      note.append(h("div", "fm-ck-leave-text", "You left " + zoneName(fmCk.leaving.zone) + " with this still open: " + open.map((o) => o.text + (o.why ? " (" + o.why + ")" : "")).join("; ")));
      const row = h("div", "fm-gx-nav");
      const did = h("button", "btn", "I did " + (open.length === 1 ? "it" : "them"));
      did.type = "button";
      did.addEventListener("click", () => { open.forEach((o) => fmCkMark(o, "ticked")); fmCk.leaving = null; fmCkKeep(); fmCkRedraw(); });
      const skip = h("button", "btn", "Skip " + (open.length === 1 ? "it" : "them"));
      skip.type = "button";
      skip.addEventListener("click", () => { open.forEach((o) => { fmCk.state[o.id] = "skipped"; }); fmCk.leaving = null; fmCkKeep(); fmCkRedraw(); });
      const later = h("button", "btn", "I'll go back");
      later.type = "button";
      later.addEventListener("click", () => { fmCk.leaving = null; drawGuide(); });
      row.append(did, later, skip);
      note.append(row);
      list.append(note);
    } else fmCk.leaving = null;
  }
  const diedAt = fmCk.died && fmCk.byId[fmCk.died.id] && !fmCkDone(fmCk.byId[fmCk.died.id]) && fmCk.byId[fmCk.died.id].zone === p.here ? fmCk.byId[fmCk.died.id] : null;
  if (!diedAt) fmCk.died = null;
  if (diedAt) {
    const st = guide.steps[diedAt.i], boss = guideBoss(Object.assign({ i: diedAt.i }, st));
    const tips = (boss ? boss.tips : []).concat(diedAt.tips);
    const box = h("div", "fm-ck-leave fm-ck-died");
    box.append(h("div", "fm-ck-leave-text", "You died at " + (st.kill || diedAt.text) + (fmCk.died.n > 1 ? ", " + fmCk.died.n + " times now" : "") + (tips.length ? ". For the next try" : "")));
    tips.forEach((x) => box.append(h("div", "guide-sub", x)));
    if (fmCk.died.n >= 3) box.append(h("div", "guide-sub", diedAt.need === "required" ? "Three tries: go back a zone for a level or two, and check your gear in town" : "Three tries: this one can wait. Come back a few levels higher"));
    const ok = h("button", "btn fm-small-btn", "Got it");
    ok.type = "button";
    ok.addEventListener("click", () => { fmCk.died = null; drawGuide(); });
    box.append(ok);
    list.append(box);
  }
  const asked = fmCk.ask && fmCk.byId[fmCk.ask] && !fmCkDone(fmCk.byId[fmCk.ask]) ? fmCk.byId[fmCk.ask] : null;
  if (asked) {
    const who = guide.steps[asked.i].kill || asked.text;
    const q = h("div", "fm-ck-leave");
    q.append(h("div", "fm-ck-leave-text", "Did you kill " + who + "?"));
    const row = h("div", "fm-gx-nav");
    const yes = h("button", "btn primary", "Yes");
    yes.type = "button";
    yes.addEventListener("click", () => { fmCk.ask = null; delete fmCk.heard[asked.id]; fmCkSet(asked, "ticked"); });
    const no = h("button", "btn", "Not yet");
    no.type = "button";
    no.addEventListener("click", () => { fmCk.ask = null; if (fmCk.heard[asked.id]) fmCk.heard[asked.id].no = true; drawGuide(); });
    row.append(yes, no);
    q.append(row);
    list.append(q);
  }
  fmCkPtsBlock(list);
  const cameIn = p.here ? fmCk.list.filter((o) => o.go && o.zone === p.here && o.lvl > 0 && fmCkDone(o)).pop() : null;
  const myLevel = fmCkPtsGet().level;
  if (cameIn && myLevel > 0 && myLevel < cameIn.lvl) list.append(h("div", "fm-gx-where go", "You're level " + myLevel + ". Be about level " + cameIn.lvl + " here: fight what you pass on the way"));
  if (!p.now) { list.append(h("div", "guide-line first", "Everything on the list is done")); fmCkGemBlock(list, head); return; }
  head("Do this now");
  list.append(line(p.now, "now"));
  const step = guide.steps[p.now.i];
  if (!p.now.go) {
    if (p.now.zone && p.now.zone === p.here && !fmGxUnmarked(Object.assign({ i: p.now.i }, step))) list.append(h("div", "fm-gx-where ok", "Here in " + zoneName(p.here) + ": follow the yellow line"));
    if (p.now.zone && p.now.zone !== p.here) list.append(h("div", "fm-gx-where go", "You're in " + zoneName(p.here) + ". This one is in " + zoneName(p.now.zone)));
    else if (fmGxUnmarked(Object.assign({ i: p.now.i }, step))) list.append(h("div", "fm-gx-where go fm-ck-big", "Here in " + zoneName(p.here) + ". Not on the map yet, so no line is drawn: look for it as you explore"));
    if (p.now.how) list.append(h("div", "guide-sub fm-ck-how", p.now.how));
    p.now.parts.forEach((text, k) => {
      const row = h("label", "fm-ck-row fm-ck-part" + (fmCkPartDone(p.now, k) ? " done" : ""));
      const box = document.createElement("input");
      box.type = "checkbox"; box.checked = fmCkPartDone(p.now, k);
      box.addEventListener("change", () => fmCkPartSet(p.now, k, box.checked));
      row.append(box, h("span", "fm-ck-text", text));
      list.append(row);
    });
    (step.fmSubs0 || step.subs || []).filter((x) => !/^(Reward|Permanent)/i.test(x)).forEach((x) => list.append(h("div", "guide-sub", x)));
    p.now.tips.forEach((x) => list.append(h("div", "guide-sub", x)));
    if (p.now.doneText) list.append(h("div", "guide-sub fm-ck-donewhen", "Done when: " + p.now.doneText.charAt(0).toLowerCase() + p.now.doneText.slice(1)));
    const boss = guideBoss(Object.assign({ i: p.now.i }, step));
    if (boss) { list.append(h("div", "guide-boss", boss.name)); boss.tips.forEach((x) => list.append(h("div", "guide-sub", x))); }
  }
  if (p.now.go) fmCkTravel(p, step).forEach(([cls, text]) => list.append(h("div", cls, text)));
  const nav = h("div", "fm-gx-nav");
  const done = h("button", "btn primary fm-gx-next", p.now.go ? "I'm there" : "Done, next ›");
  done.type = "button";
  done.addEventListener("click", () => fmCkSet(p.now, "ticked"));
  nav.append(done);
  if (p.now.need === "optional" || p.now.need === "recommended") {
    const skip = h("button", "btn", "Skip");
    skip.type = "button";
    skip.addEventListener("click", () => fmCkSet(p.now, "skipped"));
    nav.append(skip);
  }
  if (fmCk.wrongSent === p.now.id) nav.append(h("span", "fm-ck-sent", "Sent"));
  else if (fmCk.wrongNot === p.now.id) nav.append(h("span", "fm-ck-sent", "Not sent: sharing is off"));
  else if (fmCk.wrong !== p.now.id) {
    const wrong = h("button", "btn fm-ck-wrong", "Step is wrong");
    wrong.type = "button";
    wrong.addEventListener("click", () => { fmCk.wrong = p.now.id; fmCk.wrongWords = ""; drawGuide(); });
    nav.append(wrong);
  }
  list.append(nav);
  if (fmCk.wrong === p.now.id) {
    const box = h("div", "fm-ck-leave");
    const input = document.createElement("input");
    input.type = "text"; input.maxLength = 200; input.className = "fm-ck-wrong-words"; input.placeholder = "What should it say? One line is plenty";
    input.value = fmCk.wrongWords || "";
    input.addEventListener("input", () => { fmCk.wrongWords = input.value; });
    const row = h("div", "fm-gx-nav");
    const send = h("button", "btn primary", "Send");
    send.type = "button";
    const sendIt = () => {
      const d = state.zone && state.zone.data;
      post({ type: "guidewrong", id: p.now.id, text: p.now.text, zone: p.now.zone, here: p.here, words: (fmCk.wrongWords || "").trim(),
        marks: d && Array.isArray(d.marks) ? d.marks.filter(Boolean).map((m) => String(m.name || "")).slice(0, 40) : [] });
      fmCk.wrongSent = null; fmCk.wrongNot = null; fmCk.wrong = null; fmCk.wrongWords = "";
      drawGuide();
    };
    send.addEventListener("click", sendIt);
    input.addEventListener("keydown", (e) => { if (e.key === "Enter") sendIt(); });
    const cancel = h("button", "btn", "Cancel");
    cancel.type = "button";
    cancel.addEventListener("click", () => { fmCk.wrong = null; drawGuide(); });
    row.append(send, cancel);
    box.append(input, row);
    list.append(box);
    if (typing) { input.focus(); try { input.setSelectionRange(caret, caret); } catch (e) {  } }
  }
  fmCkGemBlock(list, head);
  if (p.also.length) { head("Also here"); p.also.forEach((o) => list.append(line(o, ""))); }
  if (p.notes.length) { head("While you're here"); p.notes.forEach((o) => list.append(h("div", "fm-ck-note", o.text))); }
  if (p.later.length) { head("Later here, after other zones"); p.later.forEach((o) => list.append(h("div", "fm-ck-later", o.text))); }
  const doneHere = p.hereAll.filter(fmCkDone);
  if (doneHere.length) { head("Done here"); doneHere.forEach((o) => list.append(line(o, ""))); }
  if (p.behind.length) {
    head("Left behind");
    p.behind.slice(-8).forEach((o) => {
      const r = line(o, "behind");
      if (o.need !== "permanent") {
        const skip = h("button", "btn fm-small-btn", "Skip");
        skip.type = "button";
        skip.addEventListener("click", (e) => { e.preventDefault(); fmCkSet(o, "skipped"); });
        r.append(skip);
      }
      list.append(r);
    });
  }
  fmCkPermBlock(list, p);
  fmCkKeyRow(list);
  card.querySelectorAll(".guide-buttons button").forEach((b) => { if (/^(Back a step|Step done|Start of this act|Next act)$/.test(b.textContent)) b.classList.add("hidden"); });
};

fmCk.heard = {};
fmCk.ask = null;
function fmCkSameName(kill, who) {
  const bare = (s) => String(s || "").toLowerCase().replace(/^the\s+/, "").trim();
  const a = bare(kill), b = bare(who);
  if (a.length < 3 || b.length < 3) return false;
  return a === b || b.startsWith(a + ",") || b.startsWith(a + " ") || a.startsWith(b + ",") || a.startsWith(b + " ");
}
function fmCkLeft(from) {
  if (!from) return;
  Object.keys(fmCk.heard).forEach((id) => {
    const o = fmCk.byId[id], hd = fmCk.heard[id];
    if (!o || o.zone !== from) return;
    if (!fmCkDone(o) && !hd.death && !hd.no && !fmCk.ask) { fmCk.ask = id; hd.asked = true; return; }
    if (fmCk.ask !== id) delete fmCk.heard[id];
  });
}
function fmCkLog(m) {
  if (!fmCkOn()) return;
  fmCkBuild(); fmCkLoad();
  const here = fmCkHere();
  if (m.kind === "speech" && here && !/town/i.test(here)) {
    const o = fmCk.list.find((x) => !x.go && x.zone === here && !fmCkDone(x) && (!x.visit || fmCk.state[x.visit]) && guide.steps[x.i].kill && fmCkSameName(guide.steps[x.i].kill, m.who));
    if (o) {
      const was = fmCk.heard[o.id] || {}, fresh = !(was.at && !was.death && Date.now() - was.at < 40000);
      fmCk.heard[o.id] = { at: Date.now(), death: false, no: !!was.no, asked: !!was.asked };
      if (fresh && state.zone) { drawZone(); sendOverlay(); }
    }
    return;
  }
  if (m.kind === "death") {
    const at = Object.keys(fmCk.heard).filter((id) => !fmCk.heard[id].death).map((id) => fmCk.byId[id]).filter((x) => x && x.zone === here && !fmCkDone(x)).sort((a, b) => fmCk.heard[b.id].at - fmCk.heard[a.id].at)[0];
    if (at) fmCk.died = { id: at.id, n: fmCk.died && fmCk.died.id === at.id ? fmCk.died.n + 1 : 1 };
    Object.keys(fmCk.heard).forEach((id) => { fmCk.heard[id].death = true; });
    if (fmCk.ask) { fmCk.ask = null; drawGuide(); }
    return;
  }
  if (m.kind === "passive") { fmCkPts(-1); return; }
  if (m.kind === "unpassive") { fmCkPts(1); return; }
  if (m.kind === "points" && m.n > 0 && m.n < 10) { fmCkPts(m.n); m = { kind: "reward", text: "passive points" }; }
  if (m.kind === "reward" && typeof m.text === "string") {
    const words = m.text.toLowerCase().replace(/[^a-z ]+/g, " ").trim().split(/\s+/).filter((w) => w !== "to" && w !== "maximum");
    const tail = words.slice(-2).join(" ");
    if (tail.length < 4) return;
    let front = -1;
    fmCk.list.forEach((x, k) => { if (fmCkDone(x)) front = k; });
    if (!fmCk.state._got || typeof fmCk.state._got !== "object") fmCk.state._got = {};
    const got = fmCk.state._got;
    const fits = fmCk.list.filter((x, k) => !x.go && !fmCkDone(x) && x.need === "permanent" && x.why.toLowerCase().includes(tail) && k <= front + 15 && (!x.visit || !!fmCk.state[x.visit]));
    const mine = fmCk.list.filter((x, k) => !x.go && x.need === "permanent" && fmCkDone(x) && !got[x.id] && x.why.toLowerCase().includes(tail) && k >= front - 12).pop();
    if (mine && !fits.some((x) => x.zone === here)) { got[mine.id] = 1; fmCkKeep(); return; }
    const o = fits.find((x) => x.zone === here) || fits.sort((x, y) => Math.abs(fmCk.list.indexOf(x) - front) - Math.abs(fmCk.list.indexOf(y) - front))[0];
    if (o) { got[o.id] = 1; delete fmCk.heard[o.id]; if (fmCk.ask === o.id) fmCk.ask = null; fmCkSet(o, "seen"); }
  }
}
function fmCkPtsGet() { const p = fmCk.state._pts || {}; return { n: p.n > 0 ? p.n : 0, level: p.level > 0 ? p.level : 0 }; }
function fmCkPts(by) {
  const p = fmCkPtsGet();
  p.n = Math.max(0, Math.min(40, p.n + by));
  fmCk.state._pts = p;
  fmCkKeep();
  drawGuide();
}
function fmCkLevel(level, live) {
  if (!fmCkOn() || !(level > 0)) return;
  fmCkBuild(); fmCkLoad();
  const p = fmCkPtsGet();
  if (live && level > p.level) p.n = Math.min(40, p.n + (p.level > 0 ? Math.min(3, level - p.level) : 1));
  if (p.level === level && fmCk.state._pts) return;
  p.level = level;
  fmCk.state._pts = p;
  fmCkKeep();
  drawGuide();
}
function fmCkPtsBlock(list) {
  const p = fmCkPtsGet();
  if (!p.n) return;
  const r = h("div", "fm-ck-gem-line fm-ck-points");
  const b = h("button", "btn fm-small-btn", "Spent them");
  b.type = "button";
  b.addEventListener("click", () => fmCkPts(-40));
  r.append(h("span", "", p.n + " Passive point" + (p.n === 1 ? "" : "s") + " to spend"), b);
  list.append(r);
}
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (m && m.type === "fmlog2") fmCkLog(m);
    if (m && m.type === "fmchar2" && typeof m.level === "number") setTimeout(() => fmCkLevel(m.level, m.live === true), 0);
  });
}
function fmCkTravel(p, step) {
  const name = (z) => (!z ? "" : guide.names[z] ? guide.names[z] : /town/i.test(z) ? "town" : "");
  const out = [];
  const inTown = !p.here || /town/i.test(p.here);
  const hereName = name(p.here) || "town";
  out.push(["fm-gx-where go", "You are in " + hereName + (inTown && p.here && !/town|encampment|caravan/i.test(hereName) ? " (town)" : "")]);
  const to = step.enter || step.wp || "";
  const toTown = !!step.town || /town/i.test(to);
  const toName = name(to) || "the next zone";
  const been = (z) => fmCk.list.some((o) => o.go && o.zone === z && o.i < p.now.i && fmCkDone(o));
  const byWaypoint = /^Waypoint to /.test(p.now.text) || !!step.wp;
  const how = (text) => out.push(["guide-sub fm-ck-how", text]);
  if (toTown) how("Open a portal and step through it. A waypoint works too: click it and pick the town on the map");
  else if (byWaypoint && been(to)) how("Click " + (inTown ? "the waypoint in town" : "a waypoint") + ". On the map that opens, click " + toName);
  else if (byWaypoint) {
    let from = "";
    fmCk.list.forEach((o) => { if (o.go && o.zone && o.i < p.now.i && fmCkDone(o)) from = o.zone; });
    how("You have not been to " + toName + ", so it is not on the waypoint map yet. " + (name(from) ? "Click a waypoint, pick " + name(from) + " and go on foot from there" : "Go there on foot"));
  } else if (inTown && step.act === 2) how("Open the desert map on the caravan and pick " + toName);
  else if (inTown && step.act === 4) how("Pick " + toName + " on the sea map");
  else if (inTown) how("Walk out of town to the exit marked " + toName);
  else how("Walk to the exit marked " + toName + ". The yellow line on the plan leads there");
  const after = fmCk.list.find((o) => o.i > p.now.i && !o.note && !fmCkDone(o) && o.need !== "optional");
  if (after) out.push(["guide-sub", "After that: " + after.text.replace(/\.\s*$/, "")]);
  return out;
}
function fmCkFighting() {
  if (!fmCkOn()) return "";
  const here = fmCkHere(), now = Date.now();
  const id = Object.keys(fmCk.heard).find((k) => { const hd = fmCk.heard[k], o = fmCk.byId[k]; return o && o.zone === here && !fmCkDone(o) && !hd.death && now - hd.at < 40000; });
  return id ? guide.steps[fmCk.byId[id].i].t : "";
}
setInterval(() => {
  if (!fmCkOn() || fmCk.ask) return;
  const now = Date.now();
  const id = Object.keys(fmCk.heard).find((k) => { const hd = fmCk.heard[k]; return !hd.death && !hd.no && !hd.asked && now - hd.at > 30000 && fmCk.byId[k] && !fmCkDone(fmCk.byId[k]); });
  if (!id) return;
  fmCk.heard[id].asked = true;
  fmCk.ask = id;
  drawGuide();
}, 5000);

function fmCkPermBlock(list, p) {
  const act = p.now ? p.now.act : 0;
  let front = -1;
  fmCk.list.forEach((o, k) => { if (fmCkDone(o)) front = k; });
  const all = fmCk.list.filter((o) => !o.go && o.need === "permanent" && (o.act === act || fmCk.list.indexOf(o) < front));
  if (!all.length) return;
  const got = all.filter((o) => fmCk.state[o.id] === "seen" || fmCk.state[o.id] === "ticked");
  const missed = all.filter((o) => !got.includes(o) && fmCk.list.indexOf(o) < front);
  const b = h("button", "exit-chip" + (fmCk.permOpen ? " fm-gx-on" : ""), "Permanent rewards: " + got.length + " of " + all.length + (missed.length ? ", " + missed.length + " missed" : ""));
  b.type = "button";
  b.addEventListener("click", () => { fmCk.permOpen = !fmCk.permOpen; drawGuide(); });
  const wrap = h("div", "fm-ck-perm");
  wrap.append(b);
  if (fmCk.permOpen) {
    const name = (z) => (z ? fmGxName(z) : "Town");
    all.forEach((o) => {
      const has = got.includes(o), miss = missed.includes(o);
      wrap.append(h("div", "fm-ck-perm-row" + (has ? " has" : miss ? " miss" : ""), (has ? "\u2713 " : miss ? "Missed: " : "\u25CB ") + (o.why.split(" · ")[0] || o.text) + " \u00B7 " + o.text + ", " + name(o.zone)));
    });
  }
  list.append(wrap);
}

fmCk.keyName = ""; fmCk.keyAt = 0;
function fmCkKeyStop() {
  if (!fmCk.keyPick) return;
  window.removeEventListener("keydown", fmCk.keyPick.key, true);
  window.removeEventListener("mousedown", fmCk.keyPick.mouse, true);
  fmCk.keyPick = null;
}
function fmCkKeyRow(list) {
  const row = h("div", "fm-ck-key");
  const set = h("button", "btn fm-small-btn", fmCk.keyPick ? "Press a key or mouse button" : "Set key");
  set.type = "button";
  const MOUSE = { 1: [4, "Middle mouse"], 3: [5, "Mouse 4"], 4: [6, "Mouse 5"] };
  const done = (vk, name) => {
    window.removeEventListener("keydown", fmCk.keyPick.key, true);
    window.removeEventListener("mousedown", fmCk.keyPick.mouse, true);
    fmCk.keyPick = null;
    if (vk >= 0) post({ type: "guidekeyset", vk, name });
    drawGuide();
  };
  set.addEventListener("click", () => {
    if (fmCk.keyPick) return;
    fmCk.keyPick = {
      key: (e) => { e.preventDefault(); e.stopPropagation(); if (e.key === "Escape" || e.keyCode === 229 || !(e.keyCode > 0)) { done(-1, ""); return; } done(e.keyCode, e.code && /^F[0-9]+$/.test(e.code) ? e.code : (e.key.length === 1 ? e.key.toUpperCase() : e.code || e.key)); },
      mouse: (e) => { if (!MOUSE[e.button]) return; e.preventDefault(); e.stopPropagation(); done(MOUSE[e.button][0], MOUSE[e.button][1]); },
    };
    set.textContent = "Press a key or mouse button";
    setTimeout(() => { if (!fmCk.keyPick) return; window.addEventListener("keydown", fmCk.keyPick.key, true); window.addEventListener("mousedown", fmCk.keyPick.mouse, true); }, 0);
  });
  row.append(h("span", "fm-ck-key-text", "Key for Done, next: " + (fmCk.keyName || "None") + (fmCk.keyPick ? ". Pick one you don't type with" : "")), set);
  if (fmCk.keyName) {
    const none = h("button", "btn fm-small-btn", "None");
    none.type = "button";
    none.addEventListener("click", () => post({ type: "guidekeyset", vk: 0, name: "" }));
    row.append(none);
  }
  list.append(row);
}
function fmCkKeyDone() {
  const now = Date.now();
  if (now - fmCk.keyAt < 500) return;
  fmCk.keyAt = now;
  if (fmCkOn()) { fmCkBuild(); fmCkLoad(); const p = fmCkPlan(); if (p.now) fmCkSet(p.now, "ticked"); return; }
  const b = guide.on ? document.querySelector("#guide-card .fm-gx-next") : null;
  if (b) b.click();
}
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (m && m.type === "fmguidekey") { fmCk.keyName = typeof m.name === "string" && m.vk > 0 ? m.name.slice(0, 24) : ""; drawGuide(); }
    if (m && m.type === "fmguidedone") fmCkKeyDone();
    if (m && m.type === "fmguidestate" && typeof m.key === "string") fmCkFromFile(m);
    if (m && m.type === "fmguidewrong" && typeof m.id === "string") { if (m.ok) fmCk.wrongSent = m.id; else fmCk.wrongNot = m.id; drawGuide(); }
  });
  setTimeout(() => post({ type: "guidekeyget" }), 1500);
}

function fmCkGemBlock(list, head) {
  const g = fmCkGems(), total = g.skill + g.support + g.spirit;
  const plural = (n, w) => n + " " + w + (n === 1 ? " gem" : " gems");
  const row = h("div", "fm-ck-gems");
  const bump = (kind, n) => { fmCkGemAdd(kind, n); fmCkKeep(); drawGuide(); };
  const btn = (text, fn, cls) => { const b = h("button", "btn fm-small-btn" + (cls ? " " + cls : ""), text); b.type = "button"; b.addEventListener("click", fn); return b; };
  if (total > 0) {
    head("Uncut gems waiting");
    list.append(h("div", "fm-ck-gem-count", [g.skill ? plural(g.skill, "Skill") : "", g.support ? plural(g.support, "Support") : "", g.spirit ? plural(g.spirit, "Spirit") : ""].filter(Boolean).join(", ")));
    const b = typeof fmPlannerBuild === "function" ? fmPlannerBuild() : null;
    const level = typeof fmPlannerLevel === "function" ? fmPlannerLevel() || 1 : 1;
    const stage = b ? fmPlannerStage(b, level) : null;
    const cut = fmCk.state._cut || [];
    const use = (kind, name) => { fmCk.state._cut = cut.concat(name); fmCkGemAdd(kind, -1); fmCkKeep(); drawGuide(); };
    const packSkills = typeof fmPackSkills === "function" ? fmPackSkills(level) : null;
    if (stage || packSkills) {
      const skills = packSkills || stage.skills.filter((k) => k.from <= level && level <= k.to);
      const nextSkill = skills.find((k) => !cut.includes(k.name) && !/ascendancy skill/.test(k.name));
      let nextSup = null;
      skills.forEach((k) => { if (nextSup) return; const s = (k.supports || []).find((x) => !cut.includes(x + " > " + k.name) && !(typeof fmPackFull === "function" && fmPackFull(x))); if (s) nextSup = { sup: s, skill: k.name }; });
      const have = (name) => { fmCk.state._cut = cut.concat(name); fmCkKeep(); drawGuide(); };
      if (g.skill && nextSkill) { const r = h("div", "fm-ck-gem-line"); r.append(h("span", "", "Cut a Skill gem into " + nextSkill.name + (nextSkill.key ? ", on " + nextSkill.key : "")), btn("Have it", () => have(nextSkill.name)), btn("Cut it", () => use("skill", nextSkill.name), "primary")); list.append(r); }
      if (g.support && nextSup) { const r = h("div", "fm-ck-gem-line"); r.append(h("span", "", "Cut a Support gem into " + nextSup.sup + " and put it in " + nextSup.skill), btn("Have it", () => have(nextSup.sup + " > " + nextSup.skill)), btn("Cut it", () => use("support", nextSup.sup + " > " + nextSup.skill), "primary")); list.append(r); }
      if ((g.skill && !nextSkill) || (g.support && !nextSup)) list.append(h("div", "guide-sub", "Your build has nothing more to cut at this level"));
    } else list.append(h("div", "guide-sub", "Pick your build on the Build page and this says what to cut"));
    if (g.spirit) { const r = h("div", "fm-ck-gem-line"); r.append(h("span", "", "A Spirit gem to cut"), btn("Cut it", () => bump("spirit", -1), "primary")); list.append(r); }
  }
  fmCkGemsNow(list, head);
  row.append(h("span", "fm-ck-gem-found", "Your uncut gems"));
  [["skill", "Skill"], ["support", "Support"], ["spirit", "Spirit"]].forEach(([kind, label]) => {
    const box = h("span", "fm-ck-gem-box");
    const minus = btn("−", () => bump(kind, -1));
    minus.title = "One fewer " + label + " gem"; minus.disabled = g[kind] <= 0;
    const plus = btn("+", () => bump(kind, 1));
    plus.title = "One more " + label + " gem";
    box.append(h("span", "fm-ck-gem-kind", label), minus, h("span", "fm-ck-gem-n", String(g[kind])), plus);
    row.append(box);
  });
  list.append(row);
}

function fmCkGemsNow(list, head) {
  const level = typeof fmPlannerLevel === "function" ? fmPlannerLevel() || 1 : 1;
  const packSkills = typeof fmPackSkills === "function" ? fmPackSkills(level) : null;
  const b = typeof fmPlannerBuild === "function" ? fmPlannerBuild() : null;
  const stage = b ? fmPlannerStage(b, level) : null;
  const skills = (packSkills || (stage ? (stage.skills || []).filter((k) => k.from <= level && level <= k.to) : [])).filter((k) => k && typeof k.name === "string" && !/ascendancy skill/i.test(k.name));
  if (!skills.length) return;
  const cut = fmCk.state._cut || [];
  const flip = (id) => { fmCk.state._cut = cut.includes(id) ? cut.filter((x) => x !== id) : cut.concat(id); fmCkKeep(); drawGuide(); };
  const full = (s) => (typeof fmPackFull === "function" ? fmPackFull(s) : "");
  const noRoom = [];
  const chip = (text, id, cls) => {
    const has = cut.includes(id);
    const el = h("button", "fm-ck-now-gem " + cls + (has ? "" : " todo"), text);
    el.type = "button";
    el.title = has ? "You have it. Click if you do not" : cls === "support" && full(text) ? "No room yet: " + full(text) + ". Click when you have it" : "Still to cut. Click when you have it";
    el.addEventListener("click", () => flip(id));
    return el;
  };
  head("Your gems at level " + level);
  let nextSkill = "", nextSup = "";
  skills.forEach((k) => {
    const row = h("div", "fm-ck-now");
    row.append(chip(k.name, k.name, "skill"));
    if (k.key) row.append(h("span", "fm-ck-now-key", k.key));
    (k.supports || []).forEach((s) => {
      row.append(chip(s, s + " > " + k.name, "support"));
      if (cut.includes(s + " > " + k.name)) return;
      if (full(s)) { if (!noRoom.includes(s + " (" + full(s) + ")")) noRoom.push(s + " (" + full(s) + ")"); return; }
      if (!nextSup) nextSup = s + ", in " + k.name;
    });
    if (!nextSkill && !cut.includes(k.name)) nextSkill = k.name + (k.key ? ", on " + k.key : "");
    list.append(row);
  });
  if (nextSkill) list.append(h("div", "fm-ck-now-next", "Next Skill gem: " + nextSkill));
  if (nextSup) list.append(h("div", "fm-ck-now-next", "Next Support gem: " + nextSup));
  if (noRoom.length) list.append(h("div", "guide-sub", "No room yet for " + noRoom.slice(0, 3).join(", ")));
  if (!nextSkill && !nextSup && !noRoom.length) list.append(h("div", "fm-ck-now-next", "Nothing more to cut at this level"));
}

function fmCkHoldLine() {
  if (!fmCkOn()) return false;
  const p = fmCkPlan();
  return !!(p.now && !p.now.go && p.now.zone === p.here && fmGxUnmarked(Object.assign({ i: p.now.i }, guide.steps[p.now.i])));
}
const fmCkStops2Base = guideStops2;
guideStops2 = function (marks, key) { return fmCkHoldLine() ? [] : fmCkStops2Base(marks, key); };

function fmSwitchRow(id, label, note, checked) {
  const row = h("label", "row"), text = h("span", "row-text"), sw = h("input", "toggle");
  sw.type = "checkbox"; sw.id = id; sw.checked = !!checked;
  text.append(h("span", "row-label", label), h("span", "row-note", note));
  row.append(text, sw);
  const settings = $("page-settings");
  if (settings) { const p = h("div", "panel"); p.append(row); settings.append(p); }
  return sw;
}
const fmOnMessage = (type, f) => { if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => { if (e.data && e.data.type === type) f(e.data); }); };

(function addWhispers() {
  const sw = fmSwitchRow("set-whisper", "Whisper alert", "A short sound when someone whispers you in the game, and a list of this session's whispers here. Reads only whispers in the game's log, nothing is kept or sent", true);
  const panel = sw.closest(".panel");
  const volRow = h("div", "row"), volText = h("span", "row-text"), volNote = h("span", "row-note", "");
  volText.append(h("span", "row-label", "Whisper volume"), volNote);
  const vol = document.createElement("input");
  vol.type = "range"; vol.min = "10"; vol.max = "100"; vol.step = "5"; vol.className = "voice-vol"; vol.id = "set-whisper-vol";
  volRow.append(volText, vol);
  const listRow = h("div", "row fm-whisper-row hidden");
  const list = h("div", "fm-whispers");
  listRow.append(list);
  const sndRow = h("div", "row"), sndText = h("span", "row-text"), sndPick = h("div", "mode-switch g2-switch");
  sndText.append(h("span", "row-label", "Whisper sound"));
  [["chime", "Chime"], ["bell", "Bell"], ["ping", "Ping"], ["low", "Low"]].forEach(([k, name]) => {
    const b = h("button", "mode", name); b.type = "button"; b.dataset.sound = k;
    b.addEventListener("click", () => post({ type: "fmwhisper", sound: k, test: true }));
    sndPick.append(b);
  });
  const play = h("button", "chip", "Play"); play.type = "button";
  play.addEventListener("click", () => post({ type: "fmwhisper", test: true }));
  const sndRight = h("span", "fm-whisper-pick"); sndRight.append(sndPick, play);
  sndRow.append(sndText, sndRight);
  if (panel) panel.append(sndRow, volRow, listRow);
  const show = () => { volNote.textContent = vol.value + "%"; };
  vol.addEventListener("input", show);
  vol.addEventListener("change", () => post({ type: "fmwhisper", volume: parseInt(vol.value, 10), test: true }));
  sw.addEventListener("change", () => post({ type: "fmwhisper", on: sw.checked }));
  fmOnMessage("fmwhisper", (m) => {
    sw.checked = !!m.on;
    vol.value = String(m.volume || 60); show();
    volRow.classList.toggle("hidden", !m.on);
    sndRow.classList.toggle("hidden", !m.on);
    sndPick.querySelectorAll("button").forEach((b) => b.classList.toggle("on", b.dataset.sound === (m.sound || "chime")));
    const items = m.items || [];
    listRow.classList.toggle("hidden", !items.length);
    list.replaceChildren(...items.slice(0, 12).map((w) => {
      const line = h("div", "fm-whisper");
      line.append(h("span", "fm-whisper-time", w.time + (w.game === "poe2" ? " · PoE 2" : "")), h("span", "fm-whisper-from", w.from), h("span", "fm-whisper-text", w.text));
      return line;
    }));
  });
  post({ type: "fmwhisper" });
})();

var fmBuild = { m: {} };
function fmBuildGame() { return document.body.classList.contains("fm-poe2") ? "poe2" : "poe1"; }
(function addBuildPage() {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-build";
  page.innerHTML = '<div class="page-head"><div><div class="eyebrow">Your build</div><h1>Build</h1>' +
    '<p class="lead">Paste your Path of Building code or a pobb.in link. It’s opened on this PC and kept here, one build for each game</p></div></div>' +
    '<div class="panel" id="bd-import"><div class="panel-title">Import</div>' +
    '<div class="fm-build-folded hidden" id="bd-folded"><span class="fm-build-sum" id="bd-sum"></span>' +
    '<button class="btn fm-small-btn" type="button" id="bd-change">Change</button><button class="btn fm-small-btn" type="button" id="bd-clear">Clear</button></div>' +
    '<div id="bd-open"><textarea id="bd-code" class="fm-build-code" rows="3" spellcheck="false" placeholder="Paste a Path of Building code or a pobb.in link"></textarea>' +
    '<div class="fm-build-row"><button class="btn primary" type="button" id="bd-use">Use this build</button>' +
    '<button class="btn hidden" type="button" id="bd-cancel">Cancel</button><span class="fm-build-problem" id="bd-problem"></span></div>' +
    '<p class="fm-build-hint" id="bd-hint">Paste a code from Path of Building (Ctrl+V). Your class, skills and passive tree show here</p></div></div>' +
    '<div class="panel bd-shown hidden"><div class="panel-title">Character</div><div id="bd-char"></div></div>' +
    '<div class="panel bd-shown hidden"><div class="panel-title">Skills</div><div id="bd-skills"></div></div>' +
    '<div class="panel bd-shown hidden"><div class="panel-title">Passive tree</div><div id="bd-tree"></div></div>';
  const after = $("page-stats") || $("page-atlas") || $("page-zone");
  if (after) after.after(page);
  const button = h("button", "nav");
  button.dataset.page = "build"; button.title = "Build";
  button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M8 2.5v11M2.5 8h11M4.5 4.5l7 7M11.5 4.5l-7 7"/></svg>';
  button.append(h("span", "", "Build"));
  button.addEventListener("click", () => { showPage("build", "Play", "Build"); fmBuildAsk(); fmBuildDraw(); });
  const near = document.querySelector('#nav .nav[data-page="stats"]') || document.querySelector('#nav .nav[data-page="atlas"]');
  if (near) near.after(button);
  $("bd-use").addEventListener("click", () => {
    const code = $("bd-code").value.trim();
    if (!code) { $("bd-problem").textContent = "Paste a code first"; return; }
    post({ type: "fmbuildset", game: fmBuildGame(), code });
  });
  $("bd-clear").addEventListener("click", () => { $("bd-code").value = ""; fmBuild.changing = false; post({ type: "fmbuildclear", game: fmBuildGame() }); });
  $("bd-change").addEventListener("click", () => { fmBuild.changing = true; fmBuildDraw(); $("bd-code").focus(); });
  $("bd-cancel").addEventListener("click", () => { fmBuild.changing = false; $("bd-code").value = ""; fmBuildDraw(); });
  new MutationObserver(() => { if (currentPage === "build") { fmBuildAsk(); fmBuildDraw(); } }).observe(document.body, { attributes: true, attributeFilter: ["class"] });
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || m.type !== "fmbuild") return;
    fmBuild.m[m.game] = m;
    if (!m.problem && m.build) { $("bd-code").value = ""; fmBuild.changing = false; }
    fmBuildDraw();
  });
})();
function fmBuildAsk() { post({ type: "fmbuildget", game: fmBuildGame() }); }
function fmBuildDraw() {
  const ch = $("bd-char"), sk = $("bd-skills"), tr = $("bd-tree"), pr = $("bd-problem");
  if (!ch) return;
  [ch, sk, tr].forEach((x) => { x.textContent = ""; });
  const m = fmBuild.m[fmBuildGame()];
  pr.textContent = m && m.problem ? m.problem : "";
  const b = m && m.build;
  document.querySelectorAll("#page-build .bd-shown").forEach((p) => p.classList.toggle("hidden", !b));
  const open = !b || fmBuild.changing;
  $("bd-open").classList.toggle("hidden", !open);
  $("bd-folded").classList.toggle("hidden", open);
  $("bd-cancel").classList.toggle("hidden", !b);
  $("bd-hint").classList.toggle("hidden", !!b);
  if (!b) return;
  const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
  const d = /^(\d{4})-(\d{2})-(\d{2})$/.exec((m && m.imported) || "");
  const when = d ? ", imported " + Number(d[3]) + " " + months[Number(d[2]) - 1] : "";
  $("bd-sum").textContent = "Build: " + [b.className || "Unknown class", b.ascendancy].filter(Boolean).join(" · ") + when;
  const row = (label, note) => { const r = h("div", "row"); const t = h("span", "row-text"); t.append(h("span", "row-label", label), h("span", "row-note", note)); r.append(t); return r; };
  ch.append(row(b.ascendancy ? b.ascendancy + " (" + b.className + ")" : b.className || "Unknown class", b.level ? "Level " + b.level + " in Path of Building" : ""));
  if (!b.groups.length) sk.append(h("div", "fm-empty", "No skill gems in this build"));
  b.groups.forEach((g) => {
    const skills = g.gems.filter((x) => !x.support).map((x) => x.name);
    const sup = g.gems.filter((x) => x.support).map((x) => x.name);
    const name = (skills.length ? skills.join(", ") : g.label || "Supports") + (g.main ? " ★" : "");
    const where = [g.slot, sup.length ? "With " + sup.join(", ") : "No supports"].filter(Boolean).join(" · ");
    sk.append(row(name, where));
  });
  tr.append(row(b.nodes + " passive points", ""));
  if (b.keystones && b.keystones.length) tr.append(row("Keystones", b.keystones.join(", ")));
  if (b.notables && b.notables.length) tr.append(row("Notables", b.notables.join(", ")));
  if (!b.keystones) tr.append(h("div", "fm-empty", "Keystone and notable names show for Path of Exile 1 builds"));
}

(function addEndgamePage() {
  const page = document.createElement("section");
  page.className = "page"; page.id = "page-endgame2";
  page.innerHTML = '<div class="page-head"><div><div class="eyebrow">Path of Exile 2</div><h1>Endgame mechanics</h1>' +
    '<p class="lead">What each one is and what to do, in a few plain lines</p></div></div>';
  const text = [
    ["Breach", "#A274E8", "A purple tear in a map, or added to your maps with a Breach Tablet",
      "Touch it, keep killing so it stays open, then close it in the middle when the strong ones come",
      "Breach Splinters. A full stack becomes a Wombgift",
      "The Genesis Tree turns a Wombgift into a Breachstone"],
    ["Ritual", "#E05A4F", "A ring of stones in a map, called an altar",
      "Kill the monsters in its circles, start the Ritual, then beat them again when they come back",
      "Tribute to spend on rewards at the altar. Pay part of the cost to keep one for later, or reroll the choices",
      ""],
    ["Delirium", "#D8DCE2", "A mirror in a map. Walk through it and a fog spreads around you",
      "Stay inside the fog. Monsters in it are stronger, and it fades if you leave",
      "More drops from the monsters in the fog, and Simulacrum Splinters in maps of level 75 and up",
      "Fill the fog all the way for a Simulacrum"],
    ["Expedition", "#E8A23A", "An old burial site full of buried treasure",
      "Place a chain of explosives and set it off to dig up chests and monsters. A blown Remnant makes what follows harder but better",
      "Artifacts to trade with Dannig, Gwennen, Rog and Tujen",
      "Use a Logbook for a bigger Expedition"],
  ];
  const search = h("input", "fm-endgame-search");
  search.type = "search"; search.placeholder = "Search, for example splinters"; search.spellcheck = false;
  page.append(search);
  const cards = text.map(([name, colour, is, todo, get, harder]) => {
    const p = h("div", "panel fm-endgame-card");
    p.style.setProperty("--fm-mech", colour);
    p.append(h("div", "panel-title", name));
    const line = (label, words) => { const r = h("div", "fm-endgame-line"); r.append(h("span", "fm-endgame-label", label), h("span", "fm-endgame-text", words)); p.append(r); };
    line("What it is", is);
    line("What to do", todo);
    line("What you get", get);
    if (harder) line("Make it harder", harder);
    page.append(p);
    return p;
  });
  const none = h("div", "fm-empty hidden", "Nothing matches. Try another word");
  page.append(none);
  search.addEventListener("input", () => {
    const q = search.value.trim().toLowerCase();
    let shown = 0;
    cards.forEach((c) => { const hit = !q || c.textContent.toLowerCase().includes(q); c.classList.toggle("hidden", !hit); if (hit) shown++; });
    none.classList.toggle("hidden", shown > 0);
  });
  const after = $("page-guide") || $("page-zone");
  if (after) after.after(page);
  const button = h("button", "nav fm-poe2-only");
  button.dataset.page = "endgame2"; button.title = "Endgame mechanics";
  button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M8 2l5.5 3v6L8 14l-5.5-3V5z M8 2v12"/></svg>';
  button.append(h("span", "", "Endgame"));
  button.addEventListener("click", () => showPage("endgame2", "Play", "Endgame"));
  const near = document.querySelector('#nav .nav[data-page="map"]') || document.querySelector('#nav .nav[data-page="guide"]');
  if (near) near.after(button);
  const sync = () => {
    const two = document.body.classList.contains("fm-poe2");
    button.classList.toggle("fm-off", !two);
    if (!two && currentPage === "endgame2") showPage("zone", "Lab", "Zones");
  };
  new MutationObserver(sync).observe(document.body, { attributes: true, attributeFilter: ["class"] });
  sync();
})();

var fmPlanner = { m: null };
function fmStarter(b) { return /^starter:/.test((b && b.key) || ""); }
function fmStarterShow(b) { const c = fmGemsClassNow(); return !fmStarter(b) || b.ascendancy === c || !c; }
function fmPlannerBuild() {
  const m = fmPlanner.m;
  return m && m.picked ? (m.builds || []).find((b) => b.key === m.picked) || null : null;
}
function fmPlannerLevel() { return (typeof fmChar2 !== "undefined" && fmChar2.level) || 0; }
function fmPlannerStage(b, level) {
  if (!b || !b.stages || !b.stages.length) return null;
  const l = level || 1, list = b.stages;
  let at = list[0];
  for (let n = 0; n < list.length && l > at.to; n++) {
    const cur = at;
    const next = list.find((s) => s !== cur && s.from > cur.to && s.from <= l)
      || list.find((s) => s !== cur && s.from > cur.from && s.from <= l && s.to >= l);
    if (!next) break;
    at = next;
  }
  return at;
}
function fmPlannerNext(b, s) {
  if (!b || !s) return null;
  return b.stages.find((x) => x !== s && x.from > s.to) || null;
}
function fmPackSkills(level) {
  const pack = window.fmPack;
  if (!pack) return null;
  const out = [];
  pack.stages.filter((s) => (s.from || 1) <= level).forEach((s) => (s.skills || []).forEach((k) => {
    if (!k || typeof k.name !== "string") return;
    const at = out.findIndex((x) => x.name === k.name);
    const one = { name: k.name, key: typeof k.key === "string" ? k.key : "", from: s.from || 1, to: 100, supports: (k.supports || []).filter((x) => typeof x === "string") };
    if (at >= 0) out[at] = one; else out.push(one);
  }));
  return out;
}
function fmPackFull(sup) {
  const p = window.fmPack;
  const c = p && p.colours ? p.colours[sup] : "";
  const k = c && p.cap ? p.cap[c] : null;
  return k && k.used >= k.max ? { str: "Str", dex: "Dex", int: "Int" }[c] + " " + k.used + " of " + k.max : "";
}
function fmPackSay(level) {
  const pack = window.fmPack;
  if (!pack) return "";
  const s = pack.stages.filter((x) => (x.from || 1) <= level).pop();
  return s && typeof s.say === "string" && level - (s.from || 1) <= 2 ? s.say : "";
}
function fmPlannerDue(level) {
  if (window.fmPack && level > 0 && document.body.classList.contains("fm-poe2")) { const say = fmPackSay(level); return say ? "Your build at level " + level + ": " + say : ""; }
  const b = fmPlannerBuild();
  if (!b || level <= 0 || !document.body.classList.contains("fm-poe2")) return "";
  const out = [];
  const s = fmPlannerStage(b, level);
  if (s && s.from >= level - 1 && s.from > 1 && b.stages.indexOf(s) > 0) out.push("switch the tree to “" + s.name + "” in the game's Build Planner");
  if (s) {
    s.skills.forEach((k) => { if (k.from > 1 && k.from >= level - 1 && k.from <= level) out.push("add " + k.name + (k.supports.length ? " with " + k.supports.join(", ") : "")); });
    s.gear.forEach((g) => { if (g.from > 1 && g.from >= level - 1 && g.from <= level) out.push("look for " + g.item + " (" + g.slot.toLowerCase() + ")"); });
  }
  return out.length ? "Your build at level " + level + ": " + out.slice(0, 3).join(", ") : "";
}
(function addPlannerPanel() {
  const imp = $("bd-import");
  if (!imp) return;
  const panel = h("div", "panel hidden");
  panel.id = "bd-planner";
  panel.append(h("div", "panel-title", "Follow a build"));
  const top = h("div", "fm-build-row");
  const pick = document.createElement("select");
  pick.id = "bd-planner-pick"; pick.className = "fm-planner-pick";
  const again = h("button", "btn fm-small-btn", "Look again");
  again.type = "button";
  top.append(pick, again);
  const body = h("div", "");
  body.id = "bd-planner-body";
  panel.append(top, body);
  imp.after(panel);
  pick.addEventListener("change", () => post({ type: "fmplannerpick", build: pick.value }));
  again.addEventListener("click", () => post({ type: "fmplannerget" }));
  new MutationObserver(() => fmPlannerDraw()).observe(document.body, { attributes: true, attributeFilter: ["class"] });
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "fmchar2") { setTimeout(() => { fmPlannerDraw(); if (typeof fmCoachRedraw === "function") fmCoachRedraw(); }, 0); return; }
    if (m.type !== "fmplanner") return;
    fmPlanner.m = m;
    if (!m.picked && !m.declined && (m.builds || []).filter((b) => !fmStarter(b)).length === 1 && !fmPlanner.auto) { fmPlanner.auto = true; post({ type: "fmplannerpick", build: m.builds.find((b) => !fmStarter(b)).key }); return; }
    fmPlannerDraw();
    if (typeof guideRowsKey !== "undefined") guideRowsKey = "";
    if (typeof fmCoachRedraw === "function") fmCoachRedraw();
  });
  post({ type: "fmplannerget" });
})();
function fmPlannerDraw() {
  const panel = $("bd-planner"), pick = $("bd-planner-pick"), body = $("bd-planner-body");
  if (!panel) return;
  const two = document.body.classList.contains("fm-poe2");
  panel.classList.toggle("hidden", !two);
  if (!two) return;
  const m = fmPlanner.m;
  body.textContent = "";
  const wanted = (m && m.picked) || "", builds = ((m && m.builds) || []).filter((b) => fmStarterShow(b) || b.key === wanted);
  pick.textContent = "";
  const none = document.createElement("option");
  none.value = ""; none.textContent = builds.length ? "Pick a build to follow" : "No builds found";
  pick.append(none);
  builds.forEach((b) => { const o = document.createElement("option"); o.value = b.key; o.textContent = b.name + (b.author ? " · " + b.author : ""); pick.append(o); });
  pick.value = wanted;
  pick.disabled = !builds.length;
  const row = (label, note) => { const r = h("div", "row"); const t = h("span", "row-text"); t.append(h("span", "row-label", label), h("span", "row-note", note || "")); r.append(t); return r; };
  const sub = (words) => h("div", "fm-planner-sub", words);
  if (!builds.length) {
    body.append(h("div", "fm-empty", "No Build Planner builds on this PC yet. On a build guide press Download Build File and save it in Documents › My Games › Path of Exile 2 › BuildPlanner, then press Look again"));
    return;
  }
  const b = fmPlannerBuild();
  if (!b) { body.append(h("div", "fm-empty", "Pick a build and this shows what it wants at your level")); return; }
  const level = fmPlannerLevel();
  const s = fmPlannerStage(b, level);
  if (m.fromGame) body.append(h("div", "fm-empty", (m.several ? "Using the newest build loaded in the game: " : "Using the build loaded in the game: ") + b.name));
  body.append(row(b.name, [b.ascendancy, b.author ? "By " + b.author : ""].filter(Boolean).join(" · ")));
  if (!s) return;
  body.append(row("Now: " + s.name, level ? "Your level " + level : "Your level isn't known yet: showing the first stage"));
  const l = level || 1;
  const skills = s.skills.filter((k) => k.from <= l && l <= k.to);
  const gear = s.gear.filter((g) => g.from <= l && l <= g.to);
  body.append(sub("Skills"));
  if (!skills.length) body.append(h("div", "fm-empty", "No skills for this level"));
  skills.forEach((k) => body.append(row(k.name, k.supports.length ? "With " + k.supports.join(", ") : "No supports")));
  body.append(sub("Gear"));
  if (!gear.length) body.append(h("div", "fm-empty", "No gear named for this level"));
  gear.forEach((g) => body.append(row(g.slot + ": " + g.item, g.mods.join(", "))));
  const next = fmPlannerNext(b, s);
  const soon = [];
  s.skills.forEach((k) => { if (k.from > l) soon.push([k.from, k.name + (k.supports.length ? " with " + k.supports.join(", ") : "")]); });
  s.gear.forEach((g) => { if (g.from > l) soon.push([g.from, g.item + " (" + g.slot.toLowerCase() + ")"]); });
  if (next) soon.push([next.from, "Switch to " + next.name]);
  soon.sort((a, c) => a[0] - c[0]);
  if (soon.length) {
    body.append(sub("Coming up"));
    soon.slice(0, 8).forEach(([at, what]) => body.append(row("Level " + at, what)));
  }
  body.append(sub("Passive tree"));
  body.append(row(s.passives + " passives in this stage", "In the game, open the passive tree and pick “" + s.name + "” in its Build Planner list to see them"));
}

function fmKey(e, key) {
  if (!e) return e;
  e.dataset.i18n = key;
  e.textContent = window.t ? t(key) : key;
  return e;
}
function fmWords(e, english) {
  if (!e) return e;
  e.dataset.fmEn = english;
  if (!window.I18N || I18N.lang === "en") e.textContent = english;
  return e;
}
if (window.I18N) I18N.onChange((code) => { if (code === "en") document.querySelectorAll("[data-fm-en]").forEach((e) => { e.textContent = e.dataset.fmEn; }); });
(function tidyPages() {
  const noI18n = (e, text) => { if (e) { e.removeAttribute("data-i18n"); e.textContent = text; } };
  document.querySelectorAll('#nav .group-label[data-i18n="nav.group.fates"]').forEach((l) => fmWords(l, "Mechanics"));
  fmKey(document.querySelector('#nav .nav[data-page="fates"] span'), "nav.group.fates");
  fmKey(document.querySelector("#page-fates h1"), "page.fates.eyebrow");
  [...document.querySelectorAll("#page-check .row-label")].forEach((l) => {
    if (l.dataset.i18n === "page.check.where_lab_mate_is.label" || l.textContent.trim() === "Where First Mate is") {
      const note = l.parentElement.querySelector(".row-note");
      noI18n(note, "An ordinary window. Keep it open while you play: each zone's plan comes up as you enter it");
    }
  });
  const page = $("page-settings");
  if (page) {
    const head = page.querySelector(".page-head");
    const rows = [...page.querySelectorAll(".row")];
    const english = (l) => (l && l.dataset && l.dataset.i18n && window.I18N && I18N.en ? I18N.en[l.dataset.i18n] : null);
    const rowBy = (label) => rows.find((r) => {
      const l = r.querySelector(".row-label");
      return !!l && ((l.textContent || "").trim() === label || english(l) === label);
    });
    const group = (title, labels) => {
      const p = h("div", "panel");
      p.append(h("div", "panel-title", title));
      labels.map(rowBy).filter(Boolean).forEach((r) => p.append(r));
      return p;
    };
    const groups = [
      group("Account", ["Discord account"]),
      group("On the game screen", ["Show overlays", "Zone plan on the game screen", "Move or resize", "Overlays in recordings"]),
      group("Leveling", ["Leveling tips"]),
      group("Alerts", ["Whisper alert", "Whisper volume"]),
      group("Voice", ["Spoken directions", "Voice", "Volume"]),
      group("Lab", ["Room guide on the overlay", "Use hidden doors", "Straight to Izaro after the font shrine", "Lab run timer"]),
      group("General", ["Language", "Looking for the game"]),
    ];
    const hiddenRows = ["Exact room plan (test)", "Start with Windows", "Side of the screen"].map(rowBy).filter(Boolean);
    const more = h("div", "panel");
    more.append(h("div", "panel-title", "More"));
    rows.forEach((r) => { if (!hiddenRows.includes(r) && !groups.some((g) => g.contains(r))) more.append(r); });
    groups.push(more);
    const kept = h("div", "hidden");
    [...page.children].forEach((c) => { if (c !== head) kept.append(c); });
    groups.forEach((g) => { if (g.querySelectorAll(".row").length) page.append(g); });
    page.append(kept);
  }
  const does = $("page-does");
  if (does) {
    const point = (yes, label, note) => {
      const p = h("div", "point" + (yes ? " yes" : " no"));
      const t = h("span", "row-text"), n = h("span", "row-note");
      (Array.isArray(note) ? note : [note]).forEach((x) => n.append(x));
      const l = h("span", "row-label");
      (Array.isArray(label) ? label : [label]).forEach((x) => l.append(x));
      t.append(l, n);
      p.append(h("span", "point-mark", yes ? "✓" : "✕"), t);
      return p;
    };
    const goTo = (pageId, id) => {
      const nav = document.querySelector('#nav .nav[data-page="' + pageId + '"]');
      if (nav) nav.click(); else showPage(pageId, "", "");
      const e = $(id), row = e && (e.closest(".row") || e);
      if (!row) return;
      row.scrollIntoView({ block: "center" });
      row.classList.add("fm-flash");
      setTimeout(() => row.classList.remove("fm-flash"), 1600);
    };
    const link = (text, act) => { const a = h("button", "fm-does-link", text); a.type = "button"; a.addEventListener("click", act); return a; };
    const item = (label, short, details, switches) => {
      const p = point(true, label, short);
      const n = p.querySelector(".row-note");
      const more = h("span", "fm-does-more hidden");
      if (details) (Array.isArray(details) ? details : [details]).forEach((x) => more.append(x));
      const links = h("span", "fm-does-links");
      if (details) {
        const d = link("Details", () => { const open = more.classList.toggle("hidden"); d.textContent = open ? "Details" : "Hide details"; });
        links.append(d);
      }
      (switches || []).forEach(([words, pageId, id]) => links.append(link(words, () => goTo(pageId, id))));
      if (links.children.length) n.after(links);
      links.after(more);
      return p;
    };
    const group = (title, ...items) => { const p = h("div", "panel"); p.append(h("div", "panel-title", title), ...items); return p; };
    const keySpan = () => h("span", "fm-key", "Ctrl");
    const head = does.querySelector(".page-head");
    noI18n(does.querySelector(".lead"), "The plan of every zone and map you enter, the lab fully explored, and a helper for Fate cards. It follows your game from its log and never touches the game");
    const reads = group("Reads",
      item("The game's log file", "Which zone you're in, its seed and layout fingerprint, the lab's rooms",
        ["Only the lines the game writes as you play. Chat lines are skipped, except whispers to you while the Whisper alert is on: ",
          "they chime and go on a list in Settings for this session only, never saved or sent"],
        [["Whisper alert setting", "settings", "set-whisper"]]),
      item("Items you copy (Ctrl+C), only the text", "While the game is in front, to show an item's tier, price and dust by your mouse",
        "Or for a Path of Exile 2 uncut gem, what your build can cut it into, and for a rune or soul core, what it gives in a weapon and in armour. With Dust notes on, the item is also kept on this PC",
        [["Dust notes", "dust", "dn-take"]]),
      item("Leveling tips: your level and the gear you copy", "From the log's level ups and your Ctrl+C copies, kept on this PC",
        "A weapon you copy twice (or the first one) is saved as yours to compare others with, and the life flask you copy last is saved, so the guide can say when they fall behind your level. " +
        "In Path of Exile 2 the character's name from its level ups keeps each character's own place in the guide. Nothing is sent",
        [["Leveling tips setting", "settings", "set-levelling"]]),
      item("The build code you paste", "On the Build page. It's opened and kept on this PC, nothing about the build is sent",
        "A pobb.in link is fetched from pobb.in to get its code. No other link is opened"),
      item("The atlas tree you paste", "On the Atlas page, as your target. It's read and kept on this PC, nothing is sent",
        "A pathofexile.com or poeplanner tree link, a Maxroll share code or a list of passive names. Links aren't opened unless you click the guide's name"));
    const keyLook = item(["When you press the Fate Cards key (", keySpan(), ") or Ctrl+Shift+C"], "Once per press",
      ["The Fate Cards key reads the Fate cards, a Fate boss's loot or Alva's temple. ",
        "Ctrl+Shift+C reads your character's name, level and class"]);
    const looks = group("Looks at the game only when you press a key", keyLook);
    const sendsTo = group("Sends to us",
      item("Each zone's layout details, to build its plan", "And gets the plan back. That's all it sends about the zone",
        "The zone's area, level, seed, layout fingerprint and the map's size (the game build for Path of Exile 2), the league NPCs (like Alva or Niko) heard in it and your map ticks. " +
        "With it, the app's version and install number. Also usage counts"),
      item("Fate boss loot and counts of framed cards", "Of what it sees on the screen, only these go to us",
        "A Fate boss's loot (item names and counts) and how many Fate cards it framed"),
      item("Problem reports you send", "A picture of the game, First Mate's log, what you type, and your voice if you press Talk"),
      item("Your Discord id and name, from signing in", "So we know who's testing. Never your password"));
    const also = group("Also",
      item("Shows overlays on top of the game", "The zone plan, the lab and the Fate cards, in their own windows over the game",
        "", [["Overlay settings", "settings", "set-overlay"]]),
      item("Updates itself", "From firstmate.gg, signed by First Mate Labs LLC"));
    const no = h("div", "panel");
    no.append(h("div", "panel-title", "What it never does"),
      point(false, "Touch the game", "It never reads the game's memory or changes its files"),
      point(false, "Press keys or click for you", ""),
      point(false, "Send the game's log, your chat or your game account", ""),
      point(false, "Sell your data", ""));
    [...does.children].forEach((c) => { if (c !== head) c.classList.add("hidden"); });
    does.append(reads, looks, sendsTo, also, no);
  }
  const sends = [...document.querySelectorAll("#page-about .panel")].find((p) => /sends us/.test((p.querySelector(".panel-title") || {}).textContent || ""));
  if (sends) {
    const item = (label, note) => {
      const p = h("div", "point");
      const t = h("span", "row-text");
      t.append(h("span", "row-label", label), h("span", "row-note", note));
      p.append(h("span", "point-mark", "•"), t);
      return p;
    };
    const first = sends.querySelector(".point");
    const add = [item("The zones you enter", "Area, level, seed, layout fingerprint and map size, and the league NPCs (like Alva or Niko) heard in it, to build each zone's plan"),
      item("Your Discord account", "Your Discord id and name, from signing in, so we know who's testing")];
    add.forEach((p) => (first ? first.before(p) : sends.append(p)));
  }
})();

(function fmMenuGroups() {
  const nav = $("nav");
  if (!nav) return;
  const btn = (id) => nav.querySelector('.nav[data-page="' + id + '"]');
  const make = (label, ids) => {
    const g = h("div", "group");
    g.append(h("div", "group-label", label));
    ids.map(btn).filter(Boolean).forEach((b) => g.append(b));
    return g;
  };
  const old = [...nav.querySelectorAll(".group")];
  const play = make("Play", ["zone", "guide", "build", "map", "endgame2"]);
  const progress = make("Progress", ["splits", "atlas", "stats"]);
  const items = make("Items", ["lookup", "dust"]);
  if (old[0] && !old[0].querySelector(".group-label")) old[0].querySelectorAll(".nav").forEach((b) => play.append(b));
  nav.prepend(play, progress, items);
  old.forEach((g) => { if (!g.querySelector(".nav")) g.remove(); });
  [play, progress, items].forEach((g) => { if (!g.querySelector(".nav")) g.remove(); });
})();

const FM_TOOL_CRUMBS = { support: ["Help", "Support"], ideas: ["Help", "Suggestions"], settings: ["System", "Settings"],
  check: ["System", "Setup Check"], about: ["System", "About"], does: ["System", "What It Does"] };
const FM_TOOL_OF = { ideas: "support", does: "about" };
(function fmToolRow() {
  const nav = $("nav"), discord = $("side-discord");
  if (!nav || !discord) return;
  const btn = (id) => document.querySelector('.nav[data-page="' + id + '"]');
  const row = h("div", "fm-tools");
  row.id = "fm-tools";
  ["support", "settings", "check", "about"].map(btn).filter(Boolean).forEach((b) => { b.classList.add("fm-tool"); row.append(b); });
  const kept = h("div", "hidden");
  ["ideas", "does"].map(btn).filter(Boolean).forEach((b) => kept.append(b));
  discord.before(row);
  row.after(kept);
  nav.querySelectorAll(".group").forEach((g) => { if (!g.querySelector(".nav")) g.remove(); });
  const ideas = kept.querySelector('.nav[data-page="ideas"]'), support = row.querySelector('.nav[data-page="support"]');
  if (ideas && support) {
    const mirror = () => support.classList.toggle("fm-news-idea", ideas.classList.contains("news"));
    new MutationObserver(mirror).observe(ideas, { attributes: true, attributeFilter: ["class"] });
    mirror();
  }
  const tabs = (on) => {
    const t = h("div", "fm-help-tabs");
    [["support", "Problem"], ["ideas", "Idea"]].forEach(([id, words]) => {
      const b = h("button", "fm-help-tab" + (id === on ? " on" : ""), words);
      b.type = "button";
      b.addEventListener("click", () => showPage(id, "Help", FM_TOOL_CRUMBS[id][1]));
      t.append(b);
    });
    return t;
  };
  [["support", "page-support"], ["ideas", "page-ideas"]].forEach(([id, pid]) => { const p = $(pid); if (p) p.prepend(tabs(id)); });
  ["page-support", "page-ideas"].forEach((pid) => {
    const p = $(pid);
    if (!p) return;
    new MutationObserver(() => { const t = p.querySelector(":scope > .fm-help-tabs"); if (t && p.firstElementChild !== t) p.prepend(t); }).observe(p, { childList: true });
  });
  const about = $("page-about"), head = about && about.querySelector(".page-head");
  if (head) {
    const a = h("button", "fm-does-link fm-about-does", "What First Mate Does");
    a.type = "button";
    a.addEventListener("click", () => showPage("does", "System", "What It Does"));
    head.after(a);
  }
  const fmShowPage = showPage;
  showPage = function (id) {
    const out = fmShowPage.apply(this, arguments);
    const tool = FM_TOOL_OF[id];
    if (tool) { const b = row.querySelector('.nav[data-page="' + tool + '"]'); if (b) b.classList.add("on"); }
    return out;
  };
})();
showCrumbs = function (id, section, name) {
  crumbsShown = [id, section, name];
  if (FM_TOOL_CRUMBS[id]) { $("crumb-section").textContent = FM_TOOL_CRUMBS[id][0]; $("crumb-page").textContent = FM_TOOL_CRUMBS[id][1]; return; }
  const b = document.querySelector('#nav .nav[data-page="' + id + '"]');
  const label = b && b.closest(".group") && b.closest(".group").querySelector(".group-label");
  const words = b && b.querySelector("span");
  $("crumb-section").textContent = label ? label.textContent : section;
  $("crumb-page").textContent = words ? words.textContent : name;
};
if (crumbsShown) showCrumbs(...crumbsShown);

(function fmSettingsWords() {
  const set = (key, text) => fmWords(document.querySelector('#page-settings [data-i18n="' + key + '"]'), text);
  set("page.settings.show_overlays.note", "The zone plan, the lab route and Fate Cards, over the game. Clicks pass straight through");
  set("page.settings.room_guide_on_the.label", "Lab room plan on the overlay");
  set("page.settings.spoken_directions.note", "Says the way to go as you enter a zone or lab room");
  if (typeof voicePanel !== "undefined" && voicePanel) {
    [voicePanel.pick.closest(".row"), voicePanel.vol.closest(".row")].forEach((r) => { if (r) r.classList.add("fm-sub"); });
    const pickRow = voicePanel.pick.closest(".row");
    if (pickRow) pickRow.classList.add("fm-sub-pick");
    if (window.I18N && I18N.en) { I18N.en["voice.note"] = "Hear how the voice sounds"; I18N.en["voice.play"] = "Play Sample"; }
    if (pickRow) pickRow.querySelectorAll("button").forEach((b) => { if (b.textContent === "Play sample") b.textContent = "Play Sample"; });
    const note = $("voice-row-note");
    if (note && note.textContent === "Speaks the directions out loud. Press Play sample to hear it") note.textContent = "Hear how the voice sounds";
  }
  const move = $("move-overlays"), reset = $("reset-overlays");
  if (move && reset) {
    const pair = h("span", "fm-btn-pair");
    move.before(pair);
    [move, reset].forEach((b) => { b.className = "btn fm-small-btn"; b.type = "button"; pair.append(b); });
    const back = h("button", "btn fm-small-btn", "Put the map back on the game");
    back.type = "button";
    back.id = "fm-overlay-back";
    back.addEventListener("click", () => {
      if (back.disabled) return;
      back.disabled = true;
      post({ type: "fmovback" });
      back.textContent = "Done";
      setTimeout(() => { back.textContent = "Put the map back on the game"; back.disabled = false; }, 2000);
    });
    pair.append(back);
    const note = move.closest(".row") && move.closest(".row").querySelector(".row-note");
    fmWords(note, "Hold Alt in the game, then drag to move and scroll to resize. Drag it off the game to put it on another monitor");
  }
})();

(function fmFateWords() {
  const page = $("page-fates");
  if (!page) return;
  fmKey(page.querySelector('[data-i18n="fates.panel.title"]'), "nav.group.fates");
  fmWords(page.querySelector('[data-i18n="fates.on.label"]'), "Frame the best card");
  const title = page.querySelector('[data-i18n="fates.how.title"]');
  const how = title && title.closest(".panel");
  if (!how) return;
  const head = page.querySelector(".page-head");
  if (head) head.after(how);
  how.classList.add("fm-how");
  const fold = h("button", "link-button fm-how-fold");
  fold.type = "button";
  title.append(fold);
  let folded = false;
  try { folded = localStorage.getItem("fmFateHow") === "folded"; } catch (e) {  }
  const show = () => { how.classList.toggle("folded", folded); fold.textContent = folded ? "Show" : "Hide"; };
  const keep = () => { try { localStorage.setItem("fmFateHow", folded ? "folded" : "open"); } catch (e) {  } };
  fold.addEventListener("click", () => { folded = !folded; keep(); show(); });
  show();
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (!m || m.type !== "fateruns" || !(m.runs || []).length) return;
      let chosen = null;
      try { chosen = localStorage.getItem("fmFateHow"); } catch (err) {  }
      if (chosen) return;
      folded = true; keep(); show();
    });
  }
})();

if (typeof drawRoom === "function") {
  const fmDrawRoom = drawRoom;
  drawRoom = function () {
    const out = fmDrawRoom.apply(this, arguments);
    const idle = $("plan-idle");
    if (idle && !idle.classList.contains("hidden") && (!idle.textContent.trim() || /^Waiting for a lab room$/.test(idle.textContent.trim()))) {
      idle.textContent = "Enter the lab and each room's plan shows here";
    }
    return out;
  };
  try { drawRoom(); } catch (e) {  }
}

if (typeof WHATS_NEW !== "undefined" && typeof showWhatsNew === "function") {
  Object.keys(WHATS_NEW).forEach((k) => { delete WHATS_NEW[k]; });
  WHATS_NEW["0.1.55"] = {
    lead: "Our biggest update yet. Here's what changed",
    items: [
      { svg: "guide", title: "A new look", text: "A cleaner menu, overlays that are easier to read in a fight, and it works on portrait screens. Hold Alt and drag the map overlay off the game onto a second monitor. Settings has a button to put it back" },
      { icon: "art/news/room-guide.png", title: "Lab", text: "The exact room plan as soon as it's ready, and a warning if a room doesn't fit today's lab" },
      { svg: "route", title: "Leveling Guide", text: "Reminds you before you leave an act if you skipped a skill book or the bandit choice" },
      { svg: "shield", title: "New pages", text: "Atlas shows the maps you haven't run this league and your atlas passives, with a target tree that shows your next point. Splits has act times, your best runs and a run clock on the overlay. Statistics has time played, zones and deaths. On Build, paste a Path of Building code to see your skills and passive tree" },
      { icon: "art/news/chaos-orb.png", title: "Items and alerts", text: "Look up any unique and keep Dust notes on items you copy. A Whisper alert, off by default" },
      { icon: "art/news/fate-cards.png", title: "Fate Cards and Betrayal", text: "Fate Cards has a new look on offers and boss cauldrons. Betrayal safehouse maps now fill in the Syndicate rooms" },
    ],
  };
  const lmShowWhatsNew = showWhatsNew;
  showWhatsNew = function () {
    state.mapBeta = false;
    return lmShowWhatsNew.apply(this, arguments);
  };
}

(function () { const lh = document.querySelector("#page-loot h1"); if (lh) { lh.removeAttribute("data-i18n"); lh.textContent = "Fate boss loot"; } })();

const FM_POE1_ONLY = ["map", "loot", "fates", "incursion", "decks", "atlas", "dust"];
function fmGameOf(area) {
  if (!area) return null;
  if (/^(C_)?G\d+_|^P\d+_/.test(area)) return "poe2";
  if (/^\d+_\d+/.test(area) || /^MapWorlds/.test(area) || /Labyrinth/.test(area)) return "poe1";
  return null;
}
let fmGame = null, fmLive = null;
function fmFollowGame(game, live) {
  if (live) fmLive = game;
  if (game && fmLive === game) fmSetGame(game);
  return !game || game === fmGame;
}
function fmSetGame(game) {
  if (game !== "poe1" && game !== "poe2") return;
  const moved = typeof guideSetGame === "function" && guideSetGame(game);
  if (game !== fmGame) {
    fmGame = game;
    try { localStorage.setItem("fmGame", game); } catch (e) {  }
    const two = game === "poe2";
    document.body.classList.toggle("fm-poe2", two);
    document.querySelectorAll("#nav .nav").forEach((b) => { if (FM_POE1_ONLY.includes(b.dataset.page)) b.classList.toggle("fm-off", two); });
    document.querySelectorAll("#nav .group").forEach((g) => {
      const items = [...g.querySelectorAll(".nav")];
      g.classList.toggle("fm-off", two && items.length > 0 && items.every((b) => b.classList.contains("fm-off")));
    });
    const tag = $("fm-game-tag");
    if (tag) tag.classList.toggle("hidden", !two);
    if (two && FM_POE1_ONLY.includes(currentPage)) showPage("zone", "Lab", "Zones");
  }
  if (moved) { drawGuide(); if (state.zone) drawZone(); sendOverlay(); }
  if (typeof fmSplitPage === "function") fmSplitPage();
  if (typeof fmLkGame === "function") fmLkGame();
}
(function addGameTag() {
  const crumbs = document.querySelector(".top .crumbs");
  if (crumbs) { const tag = h("span", "fm-game-tag hidden", "PoE 2"); tag.id = "fm-game-tag"; tag.title = "Path of Exile 2"; crumbs.append(tag); }
  let last = "poe1";
  last = "poe2";
  fmSetGame(last);
})();

(function (root) {
  "use strict";

  function make(route, saved, opts) {
    const speedList = !!opts && opts.route === "speedrun" && !!route && Array.isArray(route.speedJobs) && route.speedJobs.length > 0;
    const jobs = (speedList ? route.speedJobs : route && route.jobs) || [];
    const byId = {};
    jobs.forEach((j, i) => { j._i = i; byId[j.id] = j; });
    const towns = new Set((route && route.towns) || []);
    const foldOf = {};
    jobs.forEach((j) => { if (j.folded) (j.also || []).forEach((id) => { (foldOf[id] = foldOf[id] || []).push(j); }); });
    const st = Object.assign({ v: 1, cnt: {}, cntSaid: {}, done: {}, seg: 0, zones: {}, here: null, last: null, portal: null, undo: [], seen: {}, spoke: {}, hidden: false, died: false, due: {} }, saved || {});
    if (!st.due || typeof st.due !== "object") st.due = {};
    if (!st.cnt || typeof st.cnt !== "object") st.cnt = {};
    if (!st.cntSaid || typeof st.cntSaid !== "object") st.cntSaid = {};
    const listName = speedList ? "speed" : "main";
    if (saved && (st.list || "main") !== listName) {
      let s = 0;
      jobs.forEach((j, i) => { if (j.type === "go" && st.done[j.id]) s = i; });
      st.seg = s; st.portal = null; delete st.pick; delete st.ask; st.undo = [];
    }
    st.list = listName;
    const o = Object.assign({ route: "regular", extras: true, tips: true, expert: false, build: false }, opts || {});
    o.tips = o.expert !== true;
    let flash = null, fight = null, changed = false, firstOf = null, far;

    const has = (j, tag) => (j.tags || []).indexOf(tag) >= 0;
    const isDone = (j) => !!st.done[j.id];
    const isOpt = (j) => has(j, "optional") && (o.expert === true || !!j.optAll);
    const reallyDone = (id) => !byId[id] || (!!st.done[id] && st.done[id] !== "cleared" && st.done[id] !== "passed");
    const followUp = (j) => !!(j.needs && j.needs.length) && j.needs.every(reallyDone);
    const sideLine = (j) => isOpt(j) && !followUp(j);
    const chainAt = [], chains = {};
    function makeChains() {
      chainAt.length = 0; Object.keys(chains).forEach((k) => delete chains[k]);
      for (let i = 0, c = null; i < jobs.length; i++) {
        const j = jobs[i];
        if (!isOpt(j)) { c = null; continue; }
        if (j.type === "go" && !c) { c = { id: j.id, s: i, e: i + 1 }; chains[j.id] = c; }
        if (c) { c.e = i + 1; chainAt[i] = c; }
      }
    }
    makeChains();
    const isStart = (j) => !!j && j._i === 0 && j.type === "go";
    const GEMS = { skill: 1, support: 1, spirit: 1 };
    const gemLine = (j) => j.type === "use" && !!j.build && !!GEMS[j.build.kind] && (!!j.clicks || !!j.newOnly || /^Right-click the Uncut/.test(j.text || ""));
    const parentOf = (j) => String(j.id).replace(/-(pick|use)$/, "");
    function firsts() {
      firstOf = {};
      jobs.forEach((j) => {
        if (!(j.clicks || j.newOnly) || !j.build || firstOf[j.build.kind]) return;
        if ((o.route === "speedrun" && j.skip) || (!o.extras && has(j, "optional"))) return;
        if ((j.needs || []).some((id) => !reallyDone(id))) return;
        firstOf[j.build.kind] = parentOf(j);
      });
      return firstOf;
    }
    const moment = (j) => !!j && !!j.clicks && o.expert !== true && !!j.build && firsts()[j.build.kind] === j.id;
    function modeWhy(j) {
      if (j.track) return "";
      if (j.folded) return "On the boss line";
      const expert = o.expert === true;
      if (j.expertOff && expert) return "Expert guide";
      if (j.beginner || j.newOnly) {
        if (expert) return "Expert guide";
        if (j.early) return "";
        if (j.newOnly && j.build && firsts()[j.build.kind] === parentOf(j)) return "";
        return "Beginner first zones only";
      }
      if (gemLine(j) && expert) return "Expert guide";
      return "";
    }
    function outWhy(j) {
      const m = modeWhy(j);
      if (m) return m;
      if (o.route === "speedrun" && j.skip) return "Skipped: " + j.skip.charAt(0).toLowerCase() + j.skip.slice(1);
      if (!o.extras && has(j, "optional")) return "Optional extras are off";
      const need = (j.needs || []).map((id) => byId[id]).find((n) => n && !reallyDone(n.id));
      if (need) return "Only after: " + need.text;
      return "";
    }
    const inRun = (j) => !outWhy(j);
    const open = (j) => inRun(j) && !isDone(j);
    const step = (j) => open(j) && !j.track && !j.side;
    const chainOk = (i) => { const c = chainAt[i]; return !!c && (st.pick === c.id || chainAt[st.seg] === c); };
    function spent(g) {
      if (!g || g.type !== "go" || isTown(g.to)) return false;
      let e = jobs.length;
      for (let k = g._i + 1; k < jobs.length; k++) if (jobs[k].type === "go" && inRun(jobs[k]) && !(chainAt[k] && chainAt[k] !== chainAt[g._i])) { e = k; break; }
      const vs = jobs.slice(g._i + 1, e).filter((j) => j.type !== "go" && j.zone === g.to && inRun(j) && !j.track && !j.side && !j.soft && !inBag(j) && !has(j, "optional"));
      return vs.length > 0 && vs.every((j) => isDone(j));
    }
    function mainGoFrom(i0) {
      for (let i = Math.max(0, i0); i < jobs.length; i++) { const g = jobs[i]; if (g.type === "go" && open(g) && !isStart(g) && (!isOpt(g) || chainOk(i)) && !spent(g)) return g; }
      return null;
    }
    function picked() {
      if (!st.pick) return null;
      const c = chains[st.pick], j = byId[st.pick];
      if (c ? !jobs.slice(c.s, c.e).some((x) => open(x) && !x.track) || st.seg >= c.e : !j || !open(j)) { delete st.pick; changed = true; return null; }
      return c ? { chain: c } : { job: j };
    }
    function togglePick(id) {
      if (!id || (!chains[id] && !byId[id])) return false;
      if (st.pick === id) delete st.pick; else st.pick = id;
      changed = true;
      return st.pick === id;
    }
    function clearSoft(test, list) {
      for (let pass = 0; pass < 3; pass++) {
        let any = false;
        jobs.forEach((k) => { if (k.soft && k.type !== "go" && open(k) && !isOpt(k) && test(k)) { st.done[k.id] = "cleared"; list.push(k.id); any = true; changed = true; } });
        if (!any) break;
      }
    }
    const carried = (k) => (!!k.carry || has(k, "optional") || !!k.side) && jobs.some((x) => x._i > st.seg && x.act === k.act && x.type === "go" && x.to === k.zone && !st.done[x.id] && !has(x, "optional"));
    const warnable = (j) => !!j && !!j.warn && (j.track ? open(j) : !!j.expertOff && !isDone(j) && inRun0(j));
    const inRun0 = (j) => !(modeWhy(j) && o.expert !== true) || o.expert === true;
    const isTown = (a) => towns.has(a) || /^Hideout/i.test(a || "");
    const fought = (j) => (st.spoke[j.id] || 0) >= 3;
    const inBag = (j) => !!j.anywhere || (j.type === "use" && /^Right-click /.test(j.text || ""));
    const known = new Set();
    jobs.forEach((j) => { if (j.zone) known.add(j.zone); if (j.to) known.add(j.to); });

    const edge = (k, at) => jobs[k].type === "go" && !(chainAt[k] && chainAt[k] !== chainAt[at]) && (k === at || inRun(jobs[k]));
    function segEnd(from) {
      for (let i = from + 1; i < jobs.length; i++) if (edge(i, from)) return i;
      return jobs.length;
    }
    const reach = (j, end) => j._i < end || (!!st.here && j.zone === st.here.area && jobs.slice(end, j._i).every((k) => has(k, "optional")));
    function segStartOf(i) {
      for (let k = i; k > 0; k--) if (edge(k, i)) return k;
      return 0;
    }
    function shownEnd(from) {
      let e = segEnd(from);
      for (let n = 0; n < 6 && jobs[e] && jobs[e].type === "go" && has(jobs[e], "optional") && !chainAt[e]; n++) e = segEnd(e);
      return e;
    }
    const segZone = () => { const g = jobs[st.seg]; return g ? (g.type === "go" ? g.to : g.zone) : null; };

    function mark(j, how, list) {
      if (!j || st.done[j.id]) return;
      st.done[j.id] = how; list.push(j.id); changed = true;
      (j.also || []).forEach((id) => mark(byId[id], "linked", list));
      (foldOf[j.id] || []).forEach((k) => mark(k, "linked", list));
    }
    function did(j, how, quiet) {
      const list = [];
      mark(j, how, list);
      if (!list.length) return false;
      st.undo.push({ ids: list, seg: st.seg, how });
      if (st.undo.length > 200) st.undo.shift();
      if (!quiet) flash = { text: "Done: " + j.text, id: j.id, you: how === "you" };
      return true;
    }

    function pick() {
      const here = st.here ? st.here.area : null, end = segEnd(st.seg);
      const first = jobs[st.seg];
      if (st.ask) {
        const b = byId[st.ask.id];
        if (b && open(b) && here && isTown(here)) return { mode: "ask", cur: b, to: st.ask.area, then: null };
        delete st.ask; changed = true;
      }
      if (st.look && here && here === st.look.area) {
        const g = jobs.find((j) => j.type === "go" && j.to === here && j._i > st.seg && open(j));
        const early = g && jobs.slice(st.seg + 1, g._i).some((j) => j.type !== "go" && step(j) && !j.soft && has(j, "required") && j.zone !== here);
        if (g && !early) {
          const e = segEnd(g._i), c = jobs.slice(g._i + 1, e).find((j) => j.type !== "go" && j.zone === here && step(j) && !sideLine(j));
          if (c) return { mode: "job", cur: c, then: jobs.slice(c._i + 1, e).find((j) => j.type !== "go" && step(j) && !sideLine(j)) || null, look: true, lookAt: g._i };
          const on = jobs[e] && jobs[e].type === "go" && open(jobs[e]) ? jobs[e] : null;
          if (on && jobs.slice(g._i + 1, e).some((j) => j.side && open(j) && j.zone === here)) return { mode: "job", cur: on, then: null, look: true, lookAt: g._i };
        }
      }
      if (first && first.type === "go" && open(first) && !isStart(first)) return { mode: "job", cur: first, then: jobs.slice(first._i + 1).find((j) => open(j)) || null };
      const optVisit = !!first && first.type === "go" && has(first, "optional");
      const inSeg = [];
      const passedBy = (j) => !!j.soft && !j.clicks && jobs.slice(j._i + 1, end).some((k) => k.type !== "go" && k.zone === j.zone && (has(j, "optional") ? ["you", "log", "linked"] : ["log"]).includes(st.done[k.id]));
      for (let i = st.seg; i < end; i++) if (step(jobs[i]) && jobs[i].type !== "go" && (optVisit || !sideLine(jobs[i])) && !passedBy(jobs[i])) inSeg.push(jobs[i]);
      const nextGo = mainGoFrom(end);
      const fighting = here ? jobs.find((j) => reach(j, end) && j.type === "kill" && j.zone === here && step(j) && (st.spoke[j.id] || 0) >= 2) : null;
      if (fighting) return { mode: "job", cur: fighting, then: inSeg.find((j) => j !== fighting) || null };
      const pk = picked();
      if (pk && pk.job && (pk.job.zone === here || inBag(pk.job))) return { mode: "job", cur: pk.job, then: inSeg[0] || nextGo, picked: true };
      if (pk && pk.job && here && pk.job.zone !== here && !isTown(pk.job.zone)) return { mode: "back", cur: null, to: pk.job.zone, then: pk.job, picked: true };
      if (pk && pk.chain && chainAt[st.seg] !== pk.chain) {
        const g = jobs.slice(pk.chain.s, pk.chain.e).find((x) => x.type === "go" && open(x));
        if (g) return { mode: "job", cur: g, then: inSeg[0] || null, picked: true };
      }
      const inHand = (j) => (j.also && j.also.length ? j.also.every((id) => !byId[id] || isDone(byId[id])) : !inSeg.slice(0, inSeg.indexOf(j)).some((x) => !inBag(x)));
      const old = here ? jobs.find((j) => j._i < st.seg && inBag(j) && step(j) && has(j, "permanent") && j.also && j.also.length && inHand(j)) : null;
      if (old && old.zone === here) return { mode: "job", cur: old, then: inSeg[0] || null, bag: true, behind: true };
      const bag = here ? inSeg.find((j) => inBag(j) && inHand(j)) : null;
      if (bag && !inSeg.slice(0, inSeg.indexOf(bag)).some((j) => j.zone === here)) {
        const rest = inSeg.filter((j) => j !== bag);
        return { mode: "job", cur: bag, then: rest[0] || null, bag: true };
      }
      const zone = segZone();
      const behindHere = here ? jobs.filter((j) => j._i < st.seg && j.zone === here && j.type !== "go" && step(j) && !sideLine(j) && !has(j, "optional") && (has(j, "required") || has(j, "permanent") || !isTown(j.zone))) : [];
      if (st.portal && here && isTown(here) && !(nextGo && nextGo.to === here && !inSeg.length)) {
        const townJobs = inSeg.filter((j) => j.zone === here);
        if (townJobs.length) return { mode: "job", cur: townJobs[0], then: townJobs[1] || null };
        const there = inSeg.filter((j) => j.zone === st.portal.area);
        if (there.length) return { mode: "portal", cur: null, to: st.portal.area, then: there[0] };
        if (!inSeg.length && nextGo && nextGo.by !== "waypoint" && nextGo.by !== "portal") return { mode: "portal", cur: null, to: st.portal.area, then: nextGo };
      }
      const notTownTrip = (j) => !(here && !isTown(here) && isTown(j.zone));
      if (here && !isTown(here)) { for (let i = inSeg.length - 1; i >= 0; i--) if (!notTownTrip(inSeg[i])) inSeg.splice(i, 1); }
      if (here && zone && here !== zone && (known.has(here) || isTown(here))) {
        if (behindHere.length) return { mode: "job", cur: behindHere[0], then: behindHere[1] || null, behind: true };
        const hereJobs = inSeg.filter((j) => j.zone === here);
        if (hereJobs.length) return { mode: "job", cur: hereJobs[0], then: hereJobs[1] || inSeg.find((j) => j.zone !== here) || nextGo };
        if (inSeg.length) return { mode: "back", cur: null, to: inSeg[0].zone, then: inSeg[0] };
      }
      if (inSeg.length) {
        const cur = inSeg.find((j) => !here || j.zone === here) || inSeg[0];
        if (here && cur.zone !== here && (known.has(here) || isTown(here))) return { mode: "back", cur: null, to: cur.zone, then: cur };
        const rest = inSeg.filter((j) => j !== cur);
        return { mode: "job", cur, then: rest[0] || nextGo };
      }
      if (behindHere.length && !inSeg.length && here === zone) return { mode: "job", cur: behindHere[0], then: behindHere[1] || nextGo, behind: true };
      if (nextGo) { const after = jobs.slice(nextGo._i + 1).find((j) => open(j)); return { mode: "job", cur: nextGo, then: after || null }; }
      return { mode: "end", cur: null, then: null };
    }

    const LOOK_MS = o && typeof o.lookMs === "number" ? o.lookMs : typeof __fmLookMs === "number" ? __fmLookMs : 60000;
    function commitLook() {
      const t = st.look;
      if (!t) return false;
      delete st.look;
      if (!st.here || st.here.area !== t.area) return false;
      const here = st.here;
      st.here = t.from; zoneIn(t.area, t.seed, here.level, t.how, true);
      return true;
    }
    function lookAged() { if (st.look && st.here && st.here.area === st.look.area && Date.now() - st.look.at >= LOOK_MS) commitLook(); }
    function zoneIn(area, seed, level, how, committing) {
      if (st.look && !committing) {
        const t = st.look;
        if (area === (t.from && t.from.area)) delete st.look;
        else if (area !== t.area && (!isTown(area) || Date.now() - t.at >= LOOK_MS)) commitLook();
        else if (area !== t.area) delete st.look;
      }
      const key = area + "|" + seed, from = st.here, segBefore = st.seg;
      const same = !!st.zones[key];
      const firstTime = !Object.keys(st.zones).some((k) => k.split("|")[0] === area);
      if (st.died && from && from.area === area) {
        st.died = false; fight = null; changed = true;
        st.here = { area, seed: String(seed), level: level || from.level || 0 };
        st.zones[key] = { at: Date.now(), n: ((st.zones[key] || {}).n || 0) + 1 };
        return { moved: false, same, respawn: true };
      }
      st.died = false;
      st.last = from; st.here = { area, seed: String(seed), level: level || 0 };
      st.zones[key] = { at: Date.now(), n: ((st.zones[key] || {}).n || 0) + 1 };
      const keys = Object.keys(st.zones);
      if (keys.length > 60) keys.sort((a, b) => st.zones[a].at - st.zones[b].at).slice(0, keys.length - 60).forEach((k) => delete st.zones[k]);
      fight = null; changed = true;
      if (from && from.area !== area) {
        if (!isTown(area)) jobs.forEach((j) => { if (j.type === "kill" && j.zone === from.area && fought(j) && open(j) && did(j, "log")) st.undo[st.undo.length - 1].guess = true; });
        delete st.ask;
        if (isTown(area)) {
          const b = jobs.find((j) => j.type === "kill" && j.boss && j.zone === from.area && open(j) && (st.spoke[j.id] || 0) >= 1);
          if (b) { st.ask = { id: b.id, area: from.area }; changed = true; }
        }
        Object.keys(st.spoke).forEach((id) => { if (byId[id] && byId[id].zone === from.area) delete st.spoke[id]; });
        jobs.forEach((j) => { if (warnable(j) && j.zone === from.area &&(j.also || []).length && j.also.every((id) => !byId[id] || isDone(byId[id]))) st.due[j.id] = 1; });
        if (how === "waypoint") jobs.forEach((j) => { if ((j.done || []).some((d) => d.on === "waypoint") && (j.zone === from.area || j.zone === area) && open(j)) did(j, "log", true); });
      }
      const end = segEnd(st.seg);
      const zone = segZone();
      const next = mainGoFrom(Math.min(st.seg, jobs.length - 1));
      const holds = (j) => j.type !== "go" && step(j) && !has(j, "optional") && (has(j, "required") || has(j, "permanent") || j.type === "kill")
        && !(firstTime && (j.done || []).some((d) => d.on === "enter" && d.area === area));
      const segOpen = jobs.slice(st.seg, end).some(holds);
      const lookHolds = (j) => j.type !== "go" && step(j) && !has(j, "optional") && (has(j, "required") || has(j, "permanent") || j.type === "kill") && !(firstTime && (j.done || []).some((d) => d.on === "enter" && d.area === area));
      const segOpenLook = jobs.slice(st.seg, end).some(lookHolds);
      try {
        const looking = LOOK_MS > 0 && !committing && !!from && from.area !== area && !(st.look && st.look.area === area) && segOpenLook && !isTown(area) && area !== zone && !isTown(from.area);
        if (looking && (next && next.to === area || jobs.slice(end).some((j) => j.type === "go" && j.to === area && open(j)))) {
          st.look = { area, seed: String(seed), how: how || "", at: Date.now(), from };
          return { moved: false, same, look: true };
        }
        if (next && next.to === area) {
          if (isTown(area) && segOpen && next._i >= end && zone !== area && !(firstTime && next.by === "walk")) {
            const left = jobs.slice(st.seg, end).filter(holds);
            if (!left.every((j) => (j.done || []).some((d) => d.on === "enter" && d.area === area))) return portalOut(from, area, how);
            left.forEach((j) => did(j, "log", true));
          }
          enterGo(next);
          return { moved: true, same };
        }
        if (area === zone) { if (st.portal && st.portal.area === area) st.portal = null; return { moved: false, same }; }
        if (isTown(area)) {
          if (!from && !Object.keys(st.done).length) {
            const g = jobs.find((j) => j.type === "go" && j.to === area && open(j));
            if (g) { enterGo(g); return { moved: true, same, jumped: true }; }
          }
          if (firstTime && from) {
            for (let i = end; i < jobs.length; i++) {
              const j = jobs[i];
              if (j.type === "go" && j.to === area && open(j) && j.act > (jobs[st.seg] || j).act) { enterGo(j); return { moved: true, same, jumped: true }; }
            }
          }
          return from && from.area === zone ? portalOut(from, area, how) : { moved: false, town: true };
        }
        for (let i = st.seg + 1; i < end; i++) {
          const j = jobs[i];
          if (j.type === "go" && chainAt[i] && chainAt[i].s === i && j.to === area && open(j)) { enterGo(j); return { moved: true, same, jumped: true }; }
        }
        for (let i = end; i < jobs.length; i++) {
          const j = jobs[i];
          if (j.type === "go" && j.to === area && open(j)) {
            if (how === "walk" && (j.by === "waypoint" || j.by === "portal")) continue;
            enterGo(j); return { moved: true, same, jumped: true };
          }
        }
        return { moved: false, same, back: true };
      } finally {
        implied(area, firstTime);
        if (from && from.area !== area && !(st.look && st.look.area === area)) {
          const left = [], upTo = segEnd(st.seg), trip = isTown(area) && segZone() === from.area;
          const reached = (k) => typeof far !== "number" || k._i <= far || has(k, "optional") || !!k.side || has(k, "required") || /^Right-click /.test(k.text || "");
              const pastTown = !isTown(from.area) || (st.seg !== segBefore && segZone() !== from.area);
              clearSoft((k) => k.zone === from.area && k._i < upTo && (!trip || k._i < st.seg) && reached(k) && !carried(k) && pastTown, left);
          if (isTown(from.area) && !isTown(area) && st.seg !== segBefore && segZone() !== from.area) {
            jobs.forEach((k) => { if (k.zone === from.area && k._i < upTo && k.type !== "go" && open(k) && !(k.track && k.warn) && !has(k, "permanent") && !isOpt(k)) { st.done[k.id] = "cleared";    left.push(k.id); changed = true; } });
          }
          if (left.length) { const u = st.undo[st.undo.length - 1]; if (u && isMove(u)) u.ids = u.ids.concat(left); else { st.undo.push({ ids: left, seg: st.seg, how: "cleared", move: true }); if (st.undo.length > 200) st.undo.shift(); } }
          if (st.pick && !chains[st.pick] && byId[st.pick] && byId[st.pick].zone === from.area && !isTown(area)) delete st.pick;
        }
        if (from && from.area !== area && !isTown(area) && jobs[st.seg]) {
          const actNow = jobs[st.seg].act;
          jobs.forEach((k) => { if (k.zone === area && k.act === actNow && k.type !== "go" && has(k, "optional") && st.done[k.id] === "cleared" && inRun(k)) { delete st.done[k.id]; changed = true; } });
        }
      }
    }
    function portalOut(from, town, how) {
      if (how !== "waypoint" && from && !isTown(from.area) && from.area === segZone()) st.portal = { area: from.area, seed: from.seed };
      return { moved: false, town: true };
    }
    function enterGo(j) {
      const list = [];
      for (let i = 0; i < j._i; i++) { const p = jobs[i]; if (!st.done[p.id] && inRun(p) && !(p.type !== "go" && carried(p)) && (p.type === "go" || (has(p, "required") && !has(p, "permanent"))) && !(p.type !== "go" && p.soft && !p.side && typeof far === "number" && p._i > far)) { st.done[p.id] = "passed"; list.push(p.id); (foldOf[p.id] || []).forEach((k) => { if (!st.done[k.id]) { st.done[k.id] = "passed"; list.push(k.id); } }); } }
      mark(j, "log", list);
      const before = st.seg;
      st.seg = j._i;
      if (st.portal && st.portal.area !== j.to) st.portal = null;
      st.undo.push({ ids: list, seg: before, how: "log", move: true });
      if (st.undo.length > 200) st.undo.shift();
    }
    function implied(area, firstTime) {
      if (isTown(area) && !firstTime) return;
      jobs.forEach((j) => {
        if (j.type === "go" || !open(j) || j._i > segEnd(st.seg)) return;
        if ((j.done || []).some((d) => d.on === "enter" && d.area === area)) did(j, "log", j._i < st.seg);
      });
    }
    const norm = (s) => String(s || "").toLowerCase().replace(/[^a-z0-9]+/g, " ").trim();
    function logDoes(test) {
      const end = segEnd(st.seg), here = st.here ? st.here.area : null;
      const can = jobs.filter((j) => j._i < end && j.type !== "go" && open(j) && !j.every && (j.done || []).some(test));
      if (!can.length) {
        const act = jobs[st.seg] ? jobs[st.seg].act : 0;
        const on = jobs.find((j) => j._i >= end && j.act === act && inBag(j) && open(j) && (j.done || []).some(test));
        return on && did(on, "log") ? on : null;
      }
      const pickOne = can.filter((j) => j.zone === here).pop() || can.filter((j) => j._i >= st.seg).shift() || can.pop();
      return did(pickOne, "log") ? pickOne : null;
    }
    function reward(text) {
      lookReal();
      const t = norm(text);
      return logDoes((d) => d.on === "reward" && t.indexOf(norm(d.has)) >= 0);
    }
    function lookReal() { if (st.look && st.here && st.here.area === st.look.area) commitLook(); }
    function points(n) { lookReal(); return logDoes((d) => d.on === "points" && (!d.n || d.n === n)); }
    function passive(id) {
      const end = segEnd(st.seg), waits = (j) => !!j && j.type !== "go" && open(j) && (j.done || []).some((d) => d.on === "passive" && (!d.id || String(id || "").indexOf(d.id) === 0));
      const cur = pick().cur;
      const firm = (j) => waits(j) && !j.soft;
      const j = firm(cur) ? cur : jobs.slice(st.seg, end).find(firm) || (waits(cur) ? cur : jobs.slice(st.seg, end).find(waits));
      return j && did(j, "log") ? j : null;
    }
    function bossOf(who) {
      const w = norm(who), here = st.here ? st.here.area : null;
      const all = jobs.filter((j) => j.type === "kill" && j.boss && (norm(j.boss) === w || (j.voices || []).some((x) => norm(x) === w)));
      return all.find((j) => j.zone === here) || all[0] || null;
    }
    function speech(who, text) {
      lookReal();
      const w = norm(who), said = norm(text);
      const end = segEnd(st.seg), here = st.here ? st.here.area : null;
      const counting = jobs.find((j) => j.count && j.countSays && open(j) && j.zone === here && !st.done[j.id]);
      if (counting) {
        const i = counting.countSays.findIndex((x) => said.indexOf(norm(x)) >= 0);
        if (i >= 0 && !st.cntSaid[counting.id + "|" + i]) {
          st.cntSaid[counting.id + "|" + i] = 1;
          const back = [];
          (counting.backs || []).forEach((id) => { const b = byId[id]; if (b && (!st.done[id] || st.done[id] === "passed" || st.done[id] === "cleared")) { delete st.done[id]; mark(b, "linked", back); } });
          if (back.length) { st.undo.push({ ids: back, seg: st.seg, how: "log" }); if (st.undo.length > 200) st.undo.shift(); }
          countOne(counting, "log");
        }
      }
      const boss = jobs.find((j) => reach(j, end) && j.type === "kill" && open(j) && j.zone === here && j.boss && (norm(j.boss) === w || (j.voices || []).some((x) => norm(x) === w))
        && !(j.also || []).some((id) => byId[id] && byId[id].count && !st.done[id] && !(counting === byId[id] && st.done[id])));
      if (boss) {
        st.spoke[boss.id] = (st.spoke[boss.id] || 0) + 1; changed = true; if (st.spoke[boss.id] >= 2) fight = { id: boss.id, at: Date.now() };
        const s0 = segStartOf(boss._i), cl = [];
        clearSoft((k) => k._i >= s0 && k._i < boss._i && k.zone === here && !carried(k), cl);
        if (cl.length) { st.undo.push({ ids: cl, seg: st.seg, how: "cleared", move: true }); if (st.undo.length > 200) st.undo.shift(); }
      }
      const test = (d) => d.on === "speech" && norm(d.who) === w && (!d.area || d.area === here) && (!d.says || (!!said && said.indexOf(norm(d.says)) >= 0));
      let every = null;
      jobs.forEach((j) => {
        if (!j.every || every || j._i >= end || !open(j) || !(j.done || []).some(test)) return;
        const heard = (st.heard = st.heard || {})[j.id] = Object.assign({}, (st.heard || {})[j.id] || {});
        heard[w] = 1; changed = true;
        if ((j.done || []).filter((d) => d.on === "speech").every((d) => heard[norm(d.who)]) && did(j, "log")) every = j;
      });
      if (every) return every;
      const hit = logDoes(test);
      if (hit || !here || !isTown(here)) return hit;
      let next = null;
      for (let i = end; i < jobs.length; i++) if (jobs[i].type === "go" && open(jobs[i])) { next = jobs[i]; break; }
      if (!next || next.to !== here) return null;
      const j = jobs.slice(next._i + 1, segEnd(next._i)).find((x) => open(x) && (x.done || []).some((d) => test(d) && !!d.says));
      if (!j) return null;
      did(j, "log");
      enterGo(next);
      return j;
    }
    function death() { fight = null; st.died = true; changed = true; if (Object.keys(st.spoke).length) st.spoke = {}; }

    function answer(yes) {
      const b = st.ask && byId[st.ask.id];
      delete st.ask; changed = true;
      if (!b || !yes) return null;
      const list = [];
      mark(b, "you", list);
      jobs.forEach((k) => { if (k.type === "take" && (k.also || []).includes(b.id) && open(k)) mark(k, "you", list); });
      st.undo.push({ ids: list, seg: st.seg, how: "you" });
      const here = st.here ? st.here.area : null, end = segEnd(st.seg), next = mainGoFrom(st.seg);
      const holdsAny = jobs.slice(st.seg, end).some((k) => k.type !== "go" && step(k) && !k.soft && !has(k, "optional") && (has(k, "required") || has(k, "permanent") || k.type === "kill"));
      if (here && next && next.to === here && !holdsAny) { st.portal = null; enterGo(next); }
      return b;
    }
    function done() {
      const p = pick();
      if (p.mode === "ask") return answer(true);
      if ((p.mode === "portal" || p.mode === "back") && p.then && p.then.type !== "go") {
        if (countOne(p.then, "you")) return p.then;
        did(p.then, "you");
        return p.then;
      }
      if (!p.cur) return null;
      if (p.cur.type === "go") return null;
      if (countOne(p.cur, "you")) return p.cur;
      did(p.cur, "you");
      return p.cur;
    }
    function countOne(j, how) {
      if (!j || !j.count || st.done[j.id]) return false;
      const n = (st.cnt[j.id] || 0) + 1;
      if (n >= j.count) { st.cnt[j.id] = j.count; did(j, how); if (how === "you") st.undo.push({ ids: [], cnt: j.id }); return true; }
      st.cnt[j.id] = n; changed = true;
      if (how === "you") { st.undo.push({ ids: [], cnt: j.id }); flash = { text: "Done: " + j.text + " " + n + "/" + j.count, id: j.id, you: true }; }
      return true;
    }
    function goByHand(g) {
      if (!g || st.done[g.id]) return;
      enterGo(g);
      const u = st.undo[st.undo.length - 1];
      if (u) { delete u.move; u.how = "you"; u.handGo = true; }
      st.done[g.id] = "you"; changed = true;
    }
    function tick(id, on) {
      const j = byId[id];
      if (!j) return;
      if (on && j.type === "go") return;
      else if (on) did(j, "you"); else if (st.done[id]) { delete st.done[id]; changed = true; }
    }
    function settle(quiet) {
      const here = st.here ? st.here.area : null;
      if (!here || st.portal || st.ask || st.look) return;
      const next = mainGoFrom(st.seg);
      if (!next || next.to !== here || segZone() === here) return;
      const end = segEnd(st.seg);
      const holds = (k) => k.type !== "go" && step(k) && !k.soft && !has(k, "optional") && (has(k, "required") || has(k, "permanent") || k.type === "kill");
      const left = jobs.slice(st.seg, end).filter(holds);
      if (!left.length) { enterGo(next); changed = true; return; }
      const b = !quiet && isTown(here) && left.find((k) => k.type === "kill" && k.boss);
      if (b) { st.ask = { id: b.id, area: segZone() }; changed = true; }
    }
    const isMove = (u) => !!u && !u.handGo && (u.move === true || (u.ids || []).some((id) => byId[id] && byId[id].type === "go" && st.done[id] !== "you"));
    const isMine = (u) => !!u && !isMove(u) && (!!u.cnt || !!u.adopt || !!u.guess || u.how === "you");
    function undo() {
      if (st.ask && pick().mode === "ask") { answer(false); return { ids: [], how: "not yet" }; }
      let at = st.undo.length - 1;
      while (at >= 0 && !isMine(st.undo[at])) at--;
      if (at < 0) return null;
      const u = st.undo.splice(at, 1)[0];
      if (u.adopt) {
        Object.keys(u.adopt).forEach((id) => { if (st.done[id] === u.adopt[id]) delete st.done[id]; });
        if (st.seg === u.toSeg) st.seg = u.seg;
        if (u.cnt0) { Object.keys(u.cnt0).forEach((id) => { st.cnt[id] = u.cnt0[id]; }); (u.said0 || []).forEach((k) => { delete st.cntSaid[k]; }); }
        changed = true;
        return u;
      }
      if (u.cnt) {
        if (st.done[u.cnt]) { const t = st.undo.length - 1; if (t >= 0 && (st.undo[t].ids || []).includes(u.cnt)) st.undo.splice(t, 1); delete st.done[u.cnt]; }
        st.cnt[u.cnt] = Math.max(0, (st.cnt[u.cnt] || 0) - 1); changed = true;
        return u;
      }
      (u.ids || []).forEach((id) => { if (!byId[id] || byId[id].type !== "go" || st.done[id] === "you") delete st.done[id]; });
      if (fight && (u.ids || []).includes(fight.id)) fight = null;
      (u.ids || []).forEach((id) => { if (st.spoke[id]) delete st.spoke[id]; });
      if (u.handGo && typeof u.seg === "number") {
        if (st.here && jobs[st.seg] && jobs[st.seg].to === st.here.area) st.done[jobs[st.seg].id] = "log"; else st.seg = u.seg;
      }
      changed = true;
      settle();
      return u;
    }
    function adopt(ns) {
      if (!ns || typeof ns !== "object" || !ns.done) return false;
      const filled = {};
      Object.keys(ns.done).forEach((id) => { if (byId[id] && !st.done[id] && ns.done[id]) { st.done[id] = ns.done[id]; filled[id] = ns.done[id]; } });
      const seg0 = st.seg;
      const cnt0 = {}, said0 = [];
      Object.keys(ns.cnt || {}).forEach((id) => { if ((ns.cnt[id] || 0) > (st.cnt[id] || 0)) { cnt0[id] = st.cnt[id] || 0; st.cnt[id] = ns.cnt[id]; } });
      Object.keys(ns.cntSaid || {}).forEach((k) => { if (!st.cntSaid[k]) { said0.push(k); st.cntSaid[k] = 1; } });
      if (typeof ns.seg === "number" && ns.seg > st.seg) st.seg = ns.seg;
      if (!st.here && ns.here) st.here = ns.here;
      st.zones = Object.assign({}, ns.zones || {}, st.zones || {});
      st.undo.push({ ids: [], adopt: filled, seg: seg0, toSeg: st.seg, how: "catchup", cnt0, said0 });
      if (st.undo.length > 200) st.undo.shift();
      delete st.ask; delete st.look; changed = true;
      try { settle(); } catch (e) {  }
      return Object.keys(filled).length > 0 || st.seg !== seg0 || Object.keys(cnt0).length > 0;
    }
    function hide(on) { st.hidden = on === undefined ? !st.hidden : !!on; changed = true; return st.hidden; }

    function counter(j) {
      if (j && !j.item) j = (foldOf[j.id] || []).find((k) => k.item) || j;
      if (!j || !j.item) return null;
      const group = jobs.filter((x) => x.item && x.item.name === j.item.name && x.act === j.act);
      return { name: j.item.name, have: group.filter(isDone).length, of: j.item.of || group.length };
    }
    function view() {
      lookAged();
      const p = pick();
      const cur = p.cur, here = st.here ? st.here.area : null;
      const inFight = fight && Date.now() - fight.at < 40000 && cur && cur.id === fight.id;
      const actNow = (jobs[st.seg] || {}).act;
      const behind = jobs.filter((j) => j._i < st.seg && j.act === actNow && j.type !== "go" && step(j) && (has(j, "required") || has(j, "permanent")));
      const warns = Object.keys(st.due).map((id) => byId[id]).filter((j) => j && warnable(j)).sort((a, b) => b._i - a._i).map((j) => ({ id: j.id, text: j.warn || "You have not used it" }));
      const g0 = jobs[0], areas = new Set(Object.keys(st.zones).map((k) => k.split("|")[0]));
      const welcome = st.here && g0 && g0.type === "go" && st.here.area === g0.to && areas.size <= 1 && !jobs.some((j) => j.type !== "go" && st.done[j.id])
        ? { act: g0.act, area: g0.to, level: st.here.level || 1 } : null;
      if (p.mode === "job" && cur && cur.type !== "go" && cur.zone === here && !(far >= cur._i)) far = cur._i;
      let then = p.then || null;
      const realStep = (j) => !!j && (j.type === "go" ? open(j) && !isStart(j) && (!isOpt(j) || chainOk(j._i)) : step(j) && (!sideLine(j) || st.pick === j.id));
      if (then && !realStep(then)) then = jobs.slice((cur ? cur._i : st.seg) + 1).find((j) => realStep(j) && (!cur || j.id !== cur.id)) || null;
      const out = {
        mode: p.mode, cur, then, bag: !!p.bag, picked: !!p.picked, to: p.to || null, hidden: !!st.hidden, fight: !!inFight,
        here, seg: st.seg, zone: segZone(), portal: st.portal, counter: counter(cur),
        mark: cur && cur.zone === here && !inFight ? (cur.mark || null) : null, via: cur && cur.zone === here ? (cur.via || []) : [],
        clue: cur && !cur.mark ? (cur.clue || "") : "", behind, warns, welcome,
        side: (p.look ? jobs.slice(p.lookAt, segEnd(p.lookAt)) : jobs.slice(st.seg, segEnd(st.seg))).filter((j) => j.side && j.zone === here && open(j) && cur && jobs.slice(j._i + 1).find((k) => !k.side && !k.track && inRun(k) && !sideLine(k)) === cur)
          .concat(cur ? jobs.slice(0, st.seg).filter((j) => j.side && j.zone === here && j.act === cur.act && open(j) && !j.track && inRun(j)) : []),
        moment: moment(cur),
        tip: cur && cur.tip && ((o.tips && !st.seen[cur.id]) || (cur.type === "kill" && cur.boss && o.expert !== true)) ? cur.tip : "",
        spoke: !!(cur && fought(cur)), level: st.here ? st.here.level : 0,
        flash,
      };
      return out;
    }
    function auto(j) {
      if (!j) return false;
      if (j.type === "go" || j.soft || j.track || j.side) return true;
      return (j.done || []).some((d) => !d.likely);
    }
    function tipSeen(id) { if (!st.seen[id]) { st.seen[id] = 1; changed = true; } }
    function takeFlash() { const f = flash; flash = null; return f; }
    function list() {
      return jobs.map((j) => ({ job: j, done: st.done[j.id] || "", out: outWhy(j), gone: !!modeWhy(j) || !!j.track || isStart(j), now: j._i >= st.seg && j._i < segEnd(st.seg) }));
    }
    function optLines() {
      const out = [], end = segEnd(st.seg), first = jobs[st.seg];
      if (first && first.type === "go" && isOpt(first)) return out;
      const zoneNow = (st.here && st.here.area) || segZone(), actNow = first ? first.act : 0;
      for (let i = 0; i < st.seg; i++) {
        const j = jobs[i];
        if (j.zone === zoneNow && j.act === actNow && j.type !== "go" && has(j, "optional") && open(j) && !j.track && !j.side && !chainAt[i]) out.push({ id: j.id, text: j.line || j.text, job: j, mark: j.mark || null, picked: st.pick === j.id });
      }
      for (let i = st.seg; i < end; i++) {
        const j = jobs[i];
        if (j.type !== "go" && sideLine(j) && open(j) && !j.track && !j.side && !chainAt[i]) out.push({ id: j.id, text: j.line || j.text, job: j, mark: j.mark || null, picked: st.pick === j.id });
      }
      const starts = [];
      for (let i = st.seg + 1; i < end; i++) if (chainAt[i] && chainAt[i].s === i) starts.push(i);
      for (let i = end; i < jobs.length && chainAt[i] && chainAt[i].s === i; i = chainAt[i].e) starts.push(i);
      for (const i of starts) {
        const g = jobs[i], c = chainAt[i];
        if (open(g)) {
          const inner = jobs.slice(c.s + 1, c.e).find((x) => x.type !== "go" && open(x)) || null;
          const name = ((route && route.names) || {})[g.to] || g.zoneName || g.to;
          const r = inner && inner.reward && (inner.reward.kind === "gem" || inner.reward.kind === "item") ? String(inner.reward.text).split(",")[0] : "";
          out.push({ id: c.id, text: g.line || (name + ": " + (inner ? inner.text : g.text) + (r ? " (" + r + ")" : "")), job: g, chain: true, mark: null, picked: st.pick === c.id });
        }
      }
      return out;
    }
    function setOpts(n) { Object.assign(o, n || {}); o.tips = o.expert !== true; firstOf = null; makeChains(); changed = true; }
    function takeChanged() { const c = changed; changed = false; return c; }
    if (saved) { try { settle(); } catch (e) {  } }

    const countOf = (j) => (j && j.count ? { have: st.done[j.id] ? j.count : st.cnt[j.id] || 0, of: j.count } : null);
    return { countOf, adopt, state: st, opts: o, answer, reach, optLines, togglePick, isOpt, sideLine, modeWhy, moment, auto, zoneIn, reward, points, speech, passive, bossOf, death, done, tick, undo, hide, view, list, setOpts, takeFlash, takeChanged, tipSeen, segEnd, shownEnd, segStartOf, chainOf: (j) => (j && chainAt[j._i] ? chainAt[j._i].id : null), jobs, byId, isTown };
  }

  const api = { make };
  if (typeof module !== "undefined" && module.exports) module.exports = api; else root.fmGuide2Core = api;
})(typeof window !== "undefined" ? window : globalThis);

(function (root) {
  "use strict";

  function make(route, saved, opts) {
    const jobs = (opts && opts.mode !== "speedrun" && route && route.jobsNormal) || (route && route.jobs) || [];
    const byId = {};
    jobs.forEach((j, i) => { j._i = i; byId[j.id] = j; });
    const towns = new Set((route && route.towns) || []);
    const st = Object.assign({ v: 3, done: {}, cnt: {}, zones: {}, picks: {}, here: null, last: null, undo: [], seen: {}, hidden: false, seg: 0 }, saved && saved.v === 3 ? saved : {});
    if (!st.picks || typeof st.picks !== "object") st.picks = {};
    if (saved && saved.v !== 3) {
      Object.keys(saved.done || {}).forEach((id) => { if (byId[id] && saved.done[id]) st.done[id] = "passed"; });
      st.here = saved.here || null; st.zones = saved.zones || {};
    }
    const o = Object.assign({ mode: "speedrun" }, opts || {});
    let flash = null, changed = false;

    const has = (j, tag) => (j.tags || []).indexOf(tag) >= 0;
    const isOpt = (j) => !!j && (!!j.optional || has(j, "optional"));
    const isTown = (a) => towns.has(a) || /^Hideout/i.test(a || "");
    const isStart = (j) => !!j && j._i === 0 && j.type === "go";
    const isAuto = (j) => !!j && String(j.id).indexOf("auto.") === 0;
    const isNew = (a) => !!a && ((route.next || []).indexOf(a) >= 0 || /^G[5-9]_/.test(a));
    const noStep = (a) => isNew(a) && !jobs.some((j) => j.zone === a || j.to === a);
    function pastOld() {
      const been = new Set(Object.keys(st.zones || {}).map((k) => k.split("|")[0]).filter(isNew));
      if (!been.size) return;
      let last = -1;
      jobs.forEach((j) => { if (isAuto(j) && j.type === "go" && been.has(j.to)) last = j._i; });
      jobs.forEach((j) => { if (!st.done[j.id] && (j._i <= last || !isAuto(j))) { st.done[j.id] = "passed"; changed = true; } });
    }
    const norm = (s) => String(s || "").toLowerCase().replace(/[^a-z0-9]+/g, " ").trim();
    const isDone = (j) => !!(st.done[j.id] || (j.with && st.done[j.with]));
    const pieceOf = (j) => j.opt || j.id;
    const pickKey = (id) => (o.mode === "speedrun" ? "speedrun:" : "normal:") + id;
    const worthOn = (id) => jobs.some((j) => pieceOf(j) === id && (j.worth === true || (Array.isArray(j.worth) && j.worth.includes(o.mode === "speedrun" ? "speedrun" : "normal"))));
    const one = () => o.mode === "speedrun";
    const picked = (id) => { if (one()) return false; const k = pickKey(id); if (typeof st.picks[k] === "boolean") return st.picks[k]; return worthOn(id); };
    const isStep = (j) => !!j && !j.after && (!isOpt(j) || picked(pieceOf(j)));
    const wpOnly = (j) => (j.done || []).length > 0 && (j.done || []).every((d) => d.on === "waypoint");
    const proofs = (j) => (j.done || []).length > 0 && !wpOnly(j);
    const ends = (j) => proofs(j) && (j.type === "go" || (j.done || []).some((d) => d.on !== "enter" && d.on !== "waypoint"));

    function reopen(id) { st.reopened = st.reopened || {}; st.reopened[id] = 1; }
    const lateDue = (j) => !!j.late && one() && !isDone(j) && !!byId[j.late] && !isDone(byId[j.late]) && !!st.here && (st.here.area === j.zone || (j.lateAfter || []).every((id) => !byId[id] || isDone(byId[id])));
    const kept = (j) => !!(st.reopened && st.reopened[j.id]) || lateDue(j);
    function firmIdx() {
      let m = -1;
      for (let i = 0; i < jobs.length; i++) { const d = st.done[jobs[i].id]; if (d && d !== "you" && d !== "dot" && d !== "far" && !jobs[i].float && isStep(jobs[i])) m = i; }
      return m;
    }
    function missed() {
      const f = firmIdx(), act = (jobs[Math.max(0, f)] || {}).act;
      return jobs.filter((j) => j._i < f && isStep(j) && !isDone(j) && !isStart(j) && j.type !== "go" && !kept(j));
    }
    const floatHere = () => (st.here ? jobs.find((j) => j.float && j.float === al(st.here.area) && isStep(j) && !isDone(j)) : null);
    function floatEarly(z) {
      const i = jobs.findIndex((j) => j.float === z);
      return i >= 0 && jobs.slice(mainIdx(), i).some((j) => isStep(j) && !isDone(j) && !(isTown(j.zone) && j.type !== "go"));
    }
    function floatTown(from) {
      const z = from && al(from.area), all = z ? jobs.filter((j) => j.float === z) : [], open = all.filter((j) => !isDone(j));
      if (!all.length || !open.length || open.length === all.length) return false;
      const did = all.some((j) => (j.boss || (j.done || []).some((d) => d.on === "passive")) && isDone(j));
      if (did) { open.forEach((j) => { st.done[j.id] = j.type === "go" ? "log" : "passed"; }); push({ ids: open.map((j) => j.id), how: "log" }); }
      else if (floatEarly(z)) all.forEach((j) => { delete st.done[j.id]; });
      else return false;
      changed = true; sync();
      try { post({ type: "g2log", text: "Guide3 block " + z + ": " + (did ? "done" : "left unfinished, open again for later") }); } catch (e) {  }
      return true;
    }
    function curIdx() { const j = floatHere(); return j ? j._i : mainIdx(); }
    function mainIdx() {
      const f = firmIdx();
      for (let i = 0; i < jobs.length; i++) if (isStep(jobs[i]) && !isDone(jobs[i]) && (i > f || kept(jobs[i]))) return i;
      return jobs.length;
    }
    function group() {
      const out = [];
      const f = firmIdx();
      for (let i = curIdx(); i < jobs.length; i++) {
        const j = jobs[i];
        if (!isStep(j) || isDone(j) || isStart(j) || (i < f && !kept(j))) continue;
        out.push(j);
        if (ends(j) || (j.alone && !isOpt(j))) break;
      }
      const lead = [], hold = [];
      out.forEach((j) => {
        if (isOpt(j) && !proofs(j)) { hold.push(j); return; }
        lead.push(j);
        if (!isOpt(j) && hold.length) lead.push(...hold.splice(0));
      });
      return lead.concat(hold);
    }
    const killed = (id) => { const d = st.done[id]; return d === "bossbar" || d === "log" || (d === "you" && !!(st.deadIn && st.deadIn[id])); };
    const wayOn = (j) => jobs.slice(j._i + 1).find((x) => isStep(x) && x.type === "go");
    const afters = () => (one() ? jobs.filter((j) => j.after && byId[j.after] && !isDone(j) && !(j.type === "go" && !isTown(j.to) && wayOn(j) && isDone(wayOn(j))) && killed(j.after) && j.act === (jobs[Math.min(curIdx(), jobs.length - 1)] || {}).act) : []);
    const late = (j) => !!j.after && !!(st.aftLate && st.aftLate[j.id]);
    function afterIn(area) {
      const open = afters();
      if (!open.length) return;
      const town = isTown(area);
      const take = (j, how) => { st.done[j.id] = how; changed = true; try { post({ type: "g2log", text: "Guide3 after " + j.after + ": " + j.id + " done (" + how + ")" }); } catch (e) {  } };
      const mine = (j) => byId[j.after].zone;
      open.forEach((j) => {
        if (j.type === "go" && isTown(j.to)) { if (area === j.to) take(j, "log"); }
        else if (j.type === "go") { if (!town && area !== mine(j) && !open.some((x) => x.type === "go" && isTown(x.to))) take(j, "log"); }
        else if (!town && st.last && st.last.area === j.zone) {
          if (st.aftSpoke && st.aftSpoke[j.id]) take(j, "log");
          else { st.aftLate = st.aftLate || {}; st.aftLate[j.id] = 1; changed = true; }
        }
      });
    }
    function afterSpoke(who) {
      afters().forEach((j) => { if (j.who && norm(j.who) === norm(who) && st.here && st.here.area === j.zone) { st.aftSpoke = st.aftSpoke || {}; st.aftSpoke[j.id] = 1; changed = true; } });
    }
    const goPiece = (here) => (one() && st.go ? pieces(here).find((x) => x.id === st.go) : null);
    function goOpt(id, by) {
      if (/^_miss:/.test(id)) return missDo(id.slice(6), "go");
      const j = byId[id], pid = j && pieceOf(j);
      if (!j || !one() || !isOpt(j) || isDone(j)) return false;
      if (st.go === pid) return true;
      push({ ids: [], how: "you", go: st.go || null }); st.go = pid; changed = true;
      try { post({ type: "g2log", text: "Guide3 optional " + pid + ": Go (" + by + ")" }); } catch (e) {  }
      return true;
    }
    function skipOpt(id, by) {
      if (/^_miss:/.test(id)) return missDo(id.slice(6), "skip");
      const j = byId[id], pid = j && pieceOf(j);
      if (!j || !one() || !isOpt(j) || isDone(j)) return false;
      const ids = jobs.filter((x) => isOpt(x) && pieceOf(x) === pid && !isDone(x)).map((x) => x.id);
      ids.forEach((x) => { st.done[x] = "skip"; });
      push({ ids, how: "you", go: st.go || null });
      if (st.go === pid) st.go = null;
      changed = true;
      try { post({ type: "g2log", text: "Guide3 optional " + pid + ": Skip (" + by + ")" }); } catch (e) {  }
      return true;
    }
    function goZone(area) {
      if (!one() || isTown(area)) return;
      const p = pieces(area).find((x) => x.inside);
      if (p) { if (st.go !== p.id) { st.go = p.id; changed = true; try { post({ type: "g2log", text: "Guide3 optional " + p.id + ": Go (walked in)" }); } catch (e) {  } } return; }
      const part = (a) => jobs.some((x) => isOpt(x) && pieceOf(x) === st.go && !isDone(x) && x.zone === a && x.oz !== a);
      if (st.go && ((st.last && part(st.last.area)) || !jobs.some((x) => isOpt(x) && pieceOf(x) === st.go && !isDone(x) && (x.oz === area || x.zone === area || x.to === area)))) {
        try { post({ type: "g2log", text: "Guide3 optional " + st.go + " let go (now in " + area + ")" }); } catch (e) {  }
        st.go = null; changed = true;
      }
    }
    const al = (a) => (route.alias && route.alias[a]) || a;
    const fromOf = (j) => { if (j.oz && j.oz !== j.to) return j.oz; for (let i = j._i - 1; i >= 0; i--) if (!isOpt(jobs[i]) && !jobs[i].after) return al(jobs[i].zone); return null; };
    function nextHop(a, b) {
      const next = {}, link = (x, y) => { (next[x] = next[x] || []).push(y); };
      jobs.forEach((j) => { const f = j.type === "go" && j.by === "walk" && !j.after ? fromOf(j) : null; if (f && f !== al(j.to)) { link(f, al(j.to)); link(al(j.to), f); } });
      const seen = { [a]: null }, q = [a];
      while (q.length) { const x = q.shift(); if (x === b) { let y = b; while (seen[y] !== a) y = seen[y]; return y; } (next[x] || []).forEach((y) => { if (!(y in seen)) { seen[y] = x; q.push(y); } }); }
      return b;
    }
    const townBy = (here, to) => (isTown(here) ? "Take your Waypoint to " : "Take your Portal to ") + String((route.names || {})[to] || "town").replace(/^The /, "the ").replace(/^Ziggurat/, "the Ziggurat");
    const DESERT = jobs.filter((x) => x.type === "go" && (x.desert || /^Desert Map to /.test(x.text))).map((x) => { x.desert = x.desert || { map: x.text, sub: x.sub }; return { j: x, to: al(x.to), map: x.desert.map, sub: x.desert.sub }; }), DOOR = "Go Through the Door to ", SAIL = jobs.filter((x) => x.type === "go" && /^Sail to /.test(x.text)), atSea = (a) => /^G4_/.test(a);
    function desertWords() {
      const a = st.here && al(st.here.area);
      if (st.caravan && a !== st.caravan && DESERT.some((x) => x.to === a)) delete st.caravan;
      DESERT.forEach((x) => { const at = st.caravan === x.to; x.j.text = at ? DOOR + x.map.slice(14).replace(/^The /, "the ") : x.map; if (at) x.j.sub = "Beside Asala"; else if (x.sub === undefined) delete x.j.sub; else x.j.sub = x.sub; });
      SAIL.forEach((x) => { x.sub = /^G4_(1_2|5_2|7|3_2)$/.test(a || "") ? "Click Return to Ship, then Makoru" : "Talk to Makoru"; });
    }
    function caravan(to) {
      if (st.caravan === to || !DESERT.some((x) => x.to === to) || !st.here || st.here.area !== "G2_town") return false;
      st.caravan = to; changed = true; desertWords(); return true;
    }
    const backTo = (here, to, name) => (isTown(here) && !/^G(1_1|1_3|2_3a|3_10|3_12|4_8a)$/.test(to) ? "Take your Waypoint to " : "Go back to ") + name;
    function wayRow(j, here) {
      const been = (a) => Object.keys(st.zones || {}).some((k) => al(k.split("|")[0]) === a);
      const to = j.type !== "go" ? al(j.zone) : isTown(j.to) || been(al(j.to)) ? al(j.to) : fromOf(j);
      if (!to || to === here) return null;
      const gos = jobs.filter((x) => x.type === "go" && al(x.to) === to), own = gos.filter((x) => x._i <= j._i && !x.after && fromOf(x) === here).pop();
      const said = gos.map((x) => (/^(?:Go Through the Door|Go|Take your Waypoint|Sail|Travel|Desert Map|Take your Portal)(?: back)? to (.+)$/.exec(x.text) || [])[1]).find((x) => x && x !== "town");
      const name = said || String((route.names || {})[to] || to).replace(/^The /, "the ");
      const door = here === "G2_town" && st.caravan === to && DESERT.some((x) => x.to === to) && !(st.here && st.here.port === to), text = door ? DOOR + name.replace(/^The /, "the ") : isTown(to) ? townBy(here, to) : isTown(here) && st.here && st.here.port === to ? "Take your Portal back to " + name : isTown(here) && st.here && (st.here.way === to || (j.late && been(to))) ? (here === "G2_town" ? "Desert Map to " : "Take your Waypoint to ") + name : been(to) ? backTo(here, to, name) : own ? own.text : "Go to " + name;
      return { id: "_way:" + to, way: to, type: "go", zone: here, to: isTown(to) ? to : nextHop(here, to), text, act: j.act, _i: j._i, done: [], tags: [], ...(door ? { sub: "Beside Asala" } : {}) };
    }
    function onlyHere(rows, area) {
      const here = al(area), out = [];
      for (const j of rows) {
        if (j.type === "go") { if (al(j.to) !== here && (isAuto(j) || fromOf(j) === here || (!out.length && rows[0] === j && (isTown(j.to) ? !isTown(here) : isTown(here) ? /^(Sail|Take your Waypoint) to /.test(j.text) : atSea(here) && SAIL.includes(j))))) out.push(j); break; }
        if (al(j.zone) !== here) break;
        out.push(j);
      }
      if (out.length || !rows.length) return out;
      const w = wayRow(rows[0], here), b = rows[0], after = (j) => jobs.slice(j._i + 1).find(isStep);
      const trip = w && isTown(here) && st.held && byId[st.held.trip], held = trip && trip.to === here && rows.includes(trip) ? rows.slice(0, rows.indexOf(trip)).filter((j) => workOpen(j) && al(j.zone) === al(b.zone)) : [];
      if (held.length) return [w].concat(held);
      return w ? (isTown(here) && workOpen(b) && ((after(b) && after(b).to === here && Object.keys(st.zones || {}).some((k) => al(k.split("|")[0]) === al(b.zone)))) ? [w, b] : [w]) : rows;
    }
    const ASK = { go: "a2.badlands.go", trial: "a2.sekhemas.go", later: ["G2_5_1", "G2_5_2", "G2_4_1"] };
    function askRows(rows) {
      const i = rows.findIndex((j) => j.id === ASK.go), t = byId[ASK.trial];
      if (i < 0 || !one() || !st.here || !isTown(st.here.area) || !t || !t.float || st.when === "later" || jobs.some((j) => j.float === t.float && isDone(j))) return rows;
      const row = (k, text) => ({ id: "_choose:" + k, choose: k, type: "choose", zone: st.here.area, text, act: t.act, _i: rows[i]._i, done: [], tags: [] });
      return rows.slice(0, i).concat(st.when === "now" ? [t] : [row("now", "Do the Trial of the Sekhemas Now"), row("later", "Do It Later (About Level 22)")]);
    }
    function answer(k, how) {
      if (st.when === k) return;
      if (how === "you") push({ ids: [], how: "you", when: st.when || "" });
      st.when = k; changed = true;
      try { post({ type: "g2log", text: "Guide3 the Trial: " + k + " (" + (how === "you" ? "his tick" : "he went to " + how) + ")" }); } catch (e) {  }
    }
    function shown() {
      const rows = askRows(shownNow()), here = st.here && st.here.area;
      const own = one() && here ? jobs.filter((j) => j.early && j.zone === here && !isDone(j) && st.done[j.early] && j.act === (jobs[Math.min(curIdx(), jobs.length - 1)] || {}).act) : [];
      return own.length ? own.concat(rows.filter((j) => !own.includes(j))) : rows;
    }
    function shownNow() {
      const here = st.here ? st.here.area : null, main = one() && here ? onlyHere(group(), here) : group();
      if (!one() || !here) return main;
      const p = pieces(here).find((x) => x.inside);
      if (p) return [p.job];
      const gone = goPiece(here) || missRows(here).find((x) => x.lead);
      if (gone) return gone.trip || [gone.job];
      const open = afters();
      if (!open.length) return main;
      const town = isTown(here), first = open[0], home = byId[first.after];
      if (town) {
        const now = open.filter((j) => !late(j) && !(j.type === "go" && isTown(j.to)) && (j.type === "go" || j.zone === here));
        return now.length ? now : main.concat(open.filter((j) => j.zone === here && j.type !== "go"));
      }
      const out = open.filter((j) => !late(j) && (j.type !== "go" || isTown(j.to)));
      if (!open.some((j) => j.type === "go" && isTown(j.to))) return here === home.zone ? open.filter((j) => j.type === "go").concat(main).slice(0, 1) : main;
      if (here === home.zone) return out;
      if (here === home.oz) return main.filter((j) => j.zone === here && j.type !== "go").concat(out);
      return main;
    }
    function segStartOf(i) { for (let k = Math.min(i, jobs.length - 1); k > 0; k--) if (jobs[k].type === "go" && isStep(jobs[k])) return k; return 0; }
    function segEnd(from) { for (let i = from + 1; i < jobs.length; i++) if (jobs[i].type === "go" && isStep(jobs[i])) return i; return jobs.length; }
    let curWas = "", curAt = 0, spoke = { who: "", at: 0 };
    function sync() { const i = Math.min(curIdx(), jobs.length - 1); st.seg = segStartOf(i); noteCur(); }
    function noteCur() { const j = jobs[Math.min(curIdx(), jobs.length - 1)]; if (j && j.id !== curWas) { curWas = j.id; curAt = Date.now(); } }
    const segZone = () => { const g = jobs[st.seg]; return g ? (g.type === "go" ? g.to : g.zone) : null; };

    function push(u) { st.undo.push(u); if (st.undo.length > 200) st.undo.shift(); }
    function prove(j, how) {
      if (!j || isDone(j)) return false;
      const ids = [], own = j.float && floatEarly(j.float);
      for (let i = 0; i < j._i; i++) { const p = jobs[i]; if (isStep(p) && !isDone(p) && (!own || p.float === j.float)) { if (p.stay && st.here && st.here.area === p.zone) { reopen(p.id); continue; } if (p.late && one() && byId[p.late] && j._i < byId[p.late]._i) continue; st.done[p.id] = "passed"; ids.push(p.id); } }
      st.done[j.id] = how; ids.push(j.id);
      if (j.count) st.cnt[j.id] = j.count;
      push({ ids, how });
      ids.forEach((id) => { const x = byId[id]; if (x && isOpt(x) && id !== j.id) { try { post({ type: "g2log", text: "Guide3 optional " + id + " " + (st.done[id] === "you" ? "done" : "passed") + " with " + j.id }); } catch (e) {  } } });
      skipUnvisited(ids);
      if (ids.length > 1) { try { post({ type: "g2log", text: "Guide3 catch-up " + ids[0] + " -> " + j.id + " (" + (ids.length - 1) + " passed, by " + how + ")" }); } catch (e) {  } }
      changed = true; sync();
      flash = { text: "Done: " + j.text, id: j.id, you: false };
      return true;
    }
    const entered = (area) => Object.keys(st.zones || {}).some((k) => k.indexOf(area + "|") === 0);
    function skipPiece(pid, why) {
      st.picks[pickKey(pid)] = false;
      jobs.forEach((x) => { if (isOpt(x) && pieceOf(x) === pid && st.done[x.id] !== "you") delete st.done[x.id]; });
      try { post({ type: "g2log", text: "Guide 3: optional " + pid + " skipped (" + why + ")" }); } catch (e) {  }
      changed = true;
    }
    function skipUnvisited(ids) {
      const gone = {};
      (ids || []).forEach((id) => {
        const x = byId[id];
        if (x && isOpt(x) && x.type === "go" && x.to && st.done[id] === "passed" && !entered(x.to)) gone[pieceOf(x)] = x.to;
      });
      Object.keys(gone).forEach((pid) => skipPiece(pid, "passed without going into " + gone[pid]));
      if (Object.keys(gone).length) sync();
    }
    function optDone(j, how) {
      const ids = jobs.filter((x) => isOpt(x) && pieceOf(x) === pieceOf(j) && !isDone(x)).map((x) => x.id);
      ids.forEach((x) => { st.done[x] = how; });
      if (how === "you") { st.deadIn = st.deadIn || {}; if (st.here && st.here.area === j.zone && j.type !== "go") st.deadIn[j.id] = 1; else delete st.deadIn[j.id]; }
      if (ids.length && (how === "you" || how === "dot")) push({ ids, how });
      try { post({ type: "g2log", text: "Guide3 optional " + pieceOf(j) + " off the card (" + how + ")" }); } catch (e) {  }
      changed = true;
      return j;
    }
    function proveBy(test, cap) {
      if (one()) { const x = jobs.find((j) => isOpt(j) && !isDone(j) && st.here && j.zone === st.here.area && j.type !== "go" && (j.done || []).some(test)); if (x) return optDone(x, "log"); }
      const c = curIdx();
      for (let i = 0; i < c; i++) {
        const j = jobs[i];
        if (isStep(j) && st.done[j.id] === "passed" && (j.done || []).some(test)) { st.done[j.id] = "log"; changed = true; return j; }
      }
      const act = (jobs[c] || {}).act;
      let n = 0;
      for (let i = c; i < jobs.length; i++) {
        const j = jobs[i];
        if (!isStep(j) || isDone(j)) continue;
        n++;
        if (!(j.done || []).some(test)) continue;
        if (n <= (cap || 9) && j.act === act) return prove(j, "log") ? j : null;
        st.done[j.id] = "far"; push({ ids: [j.id], how: "far", jump: true });
        changed = true; sync();
        try { post({ type: "g2log", text: "Guide3 proof far ahead (" + (n - 1) + " steps, act " + j.act + "): only " + j.id + " ticked" }); } catch (e) {  }
        return j;
      }
      return null;
    }

    const bossOpen = (j) => isStep(j) && !isDone(j) && j.type === "kill" && !!j.boss && !(o.dead && o.dead[j.id]);
    const trails = (j) => !!j.trail && !!st.done[j.trail] && st.done[j.trail] !== "passed";
    const workOpen = (j) => isStep(j) && !isOpt(j) && !isDone(j) && j.type !== "go" && !wpOnly(j) && !trails(j) && !(o.dead && o.dead[j.id]);
    const hasEnter = (j, area) => (j.done || []).some((d) => d.on === "enter" && d.area === area);
    function bossInWay(to, area, all) {
      let first = null;
      for (let i = to._i; i >= curIdx(); i--) { const j = jobs[i]; if (j.type !== "go" && (all || (j.type === "kill" && j.boss)) && isStep(j) && hasEnter(j, area)) break; if (i < to._i && (all ? workOpen(j) : bossOpen(j))) first = j; }
      return first;
    }
    function hold(b, what, trip) {
      st.held = trip ? { id: b.id, trip: trip.id } : null; changed = true;
      try { post({ type: "g2log", text: "Guide3 " + what + ": " + b.id + " not done, card stays" + (bossOpen(b) && st.last ? (st.barIn === st.last.area + "|" + st.last.seed ? " (a boss bar was seen there, no kill)" : " (no boss bar seen there)") : "") }); } catch (e) {  }
    }
    function townHit(area) {
      const hits = group().filter((j) => hasEnter(j, area)), last = hits[hits.length - 1], b = last && bossInWay(last, area, one());
      let hit = b ? hits.filter((j) => !bossInWay(j, area, one())).pop() : last;
      if (b) hold(b, "town trip", last);
      else if (hit) { const n = jobs.slice(hit._i + 1).find((x) => isStep(x) && !isDone(x)); if (n && n.type === "go" && n.to === area) hit = n; }
      return hit || null;
    }
    function tripNow(j) {
      if (!one() || !st.here || st.here.area === j.zone || j.type === "go") return;
      if (!isTown(st.here.area)) { const n = jobs[curIdx()]; if (n && n.type === "go" && hasEnter(n, st.here.area)) prove(n, "log"); return; }
      if (isTown(j.zone)) return;
      const hit = townHit(st.here.area);
      if (hit && prove(hit, "log")) st.held = null;
    }
    function tripBack(u) {
      const target = (u.ids || [])[(u.ids || []).length - 1];
      (u.ids || []).forEach((id) => { if (st.done[id] === "passed" || id === target) delete st.done[id]; });
      sync();
      const a = (byId[target] || {}).act;
      if (isTown(u.zoneIn) && st.actLeft && st.actLeft[a] && lastTown[a] && curIdx() < lastTown[a]._i) { delete st.actLeft[a]; if (st.leave && st.leave.act === a) st.leave = null; }
      changed = true;
      return target;
    }

    function zoneInCore(area, seed, level, how) {
      const from = st.here;
      st.last = from; st.here = { area, seed: String(seed || ""), level: level || (from && from.level) || 0 };
      if (from && how === "waypoint" && isTown(area) && !isTown(from.area)) st.here.way = al(from.area);
      if (from && how === "walk" && /^G[13]_town$/.test(area) && !isTown(from.area)) {
        const a = al(from.area), t = al(area), foot = jobs.some((j) => { const f = j.type === "go" && j.by === "walk" && !j.portal ? fromOf(j) : null; return f && ((f === a && al(j.to) === t) || (f === t && al(j.to) === a)); });
        if (!foot) st.here.port = a;
      }
      const key = area + "|" + seed, beenHere = Object.keys(st.zones).some((k) => k.indexOf(area + "|") === 0);
      st.zones[key] = { at: Date.now(), n: ((st.zones[key] || {}).n || 0) + 1 };
      const keys = Object.keys(st.zones);
      if (keys.length > 60) keys.sort((a, b) => st.zones[a].at - st.zones[b].at).slice(0, keys.length - 60).forEach((k) => delete st.zones[k]);
      changed = true;
      if (jobs[0] && isStart(jobs[0]) && !isDone(jobs[0])) { st.done[jobs[0].id] = "log"; sync(); }
      if (from && from.area === area && (!isTown(area) || st.noTick === key)) return { moved: false, reload: true };
      if (st.noTick) st.noTick = "";
      let tookBack = false;
      if (!isTown(area)) {
        const u = st.undo[st.undo.length - 1];
        const tgt = u && byId[(u.ids || [])[(u.ids || []).length - 1]];
        const trail = (j) => !!j.trail && !!st.done[j.trail] && st.done[j.trail] !== "passed";
        const nextGo = jobs.slice(curIdx()).find((j) => isStep(j) && !isDone(j) && j.type === "go");
        const back = u && u.fromKey && (u.fromKey === area + "|" + String(seed || "") || (isTown(u.zoneIn) && u.fromKey.split("|")[0] === area && !(nextGo && nextGo.to === area && !jobs.slice(curIdx(), nextGo._i).some((j) => isStep(j) && !isDone(j) && ends(j)))));
        if (u && (u.jump || back) && u.zoneIn && u.zoneIn !== area && tgt && (u.ids || []).some((id) => byId[id] && !trail(byId[id]) && byId[id].zone === area && byId[id].act === tgt.act && byId[id].type !== "go" && (st.done[id] === "passed" || (back && id === (u.ids || [])[(u.ids || []).length - 1])))) {
          st.undo.pop();
          const target = tripBack(u);
          st.takeBacks = (st.takeBacks || 0) + 1; tookBack = !!back;
          try { post({ type: "g2log", text: "Guide3 " + (back && !u.jump ? "trip to " + u.zoneIn : "jump") + " to " + target + " taken back: he went into " + area + ", which it had passed" }); } catch (e) {  }
        }
      }
      if (how === "waypoint" && from) waypointTrip(from.area, area);
      const enters = (j) => (j.done || []).some((d) => d.on === "enter" && d.area === area);
      if (isTown(area) && floatTown(from)) return { moved: true, town: true };
      { const z = jobs.find((j) => j.float === area), m = z ? mainIdx() : 0, a = z && jobs.slice(m, m + 6).find((j) => !j.float && isStep(j) && !isDone(j) && hasEnter(j, area)); if (a) prove(a, "log"); }
      if (isTown(area)) {
        const on = jobs[Math.min(curIdx(), jobs.length - 1)], far = one() && on && jobs.find((j) => isStep(j) && j.type === "go" && j.to === area), hit = far && !isDone(far) && far.act === on.act + 1 && far.act >= 4 ? far : townHit(area);
        if (hit && prove(hit, "log") && st.undo.length) Object.assign(st.undo[st.undo.length - 1], { zoneIn: area, fromKey: from ? from.area + "|" + from.seed : "" });
        return { moved: !!hit, town: true };
      }
      if (tookBack) return { moved: true, back: true };
      const h = st.held && byId[st.held.id], trip = st.held && byId[st.held.trip];
      if (h && trip && !isDone(trip) && jobs.slice(h._i, trip._i).some((j) => isStep(j) && !isDone(j) && hasEnter(j, area))) prove(trip, "log");
      if (trip && isDone(trip)) st.held = null;
      const c = curIdx();
      let cardZone = jobs[c] && jobs[c].zone;
      if (jobs[c] && jobs[c].type === "go") { cardZone = null; for (let i = c - 1; i >= 0; i--) if (isStep(jobs[i])) { cardZone = jobs[i].zone; break; } }
      const onCard = !!cardZone && cardZone === area;
      for (let i = c; i < jobs.length; i++) {
        const j = jobs[i];
        if (!isStep(j) || isDone(j) || !enters(j)) continue;
        if (onCard && j.type === "go" && group().indexOf(j) < 0) continue;
        if (j.type === "go" && how === "walk" && (j.by === "waypoint" || j.by === "portal") && i !== c && group().indexOf(j) < 0) continue;
        let k = i;
        while (k + 1 < jobs.length && (!isStep(jobs[k + 1]) || (!isDone(jobs[k + 1]) && enters(jobs[k + 1])))) k++;
        while (!isStep(jobs[k])) k--;
        for (;;) {
          let m = k + 1;
          while (m < jobs.length && m - k <= 5 && (!isStep(jobs[m]) || (!isDone(jobs[m]) && isTown(jobs[m].zone) && !enters(jobs[m]) && (jobs[m].type === "go" || jobs[m].optional || (jobs[m].tags || []).includes("optional"))))) m++;
          if (m > k + 1 && m < jobs.length && m - k <= 5 && isStep(jobs[m]) && !isDone(jobs[m]) && enters(jobs[m]) && jobs[m].act === jobs[k].act) {
            k = m;
            while (k + 1 < jobs.length && (!isStep(jobs[k + 1]) || (!isDone(jobs[k + 1]) && enters(jobs[k + 1])))) k++;
            while (!isStep(jobs[k])) k--;
            continue;
          }
          break;
        }
        if (one() && jobs[k].type !== "go") {
          let m = k + 1;
          while (m < jobs.length && jobs[m].act === jobs[k].act && !(isStep(jobs[m]) && jobs[m].type === "go" && jobs[m].to === area) && !(isStep(jobs[m]) && !isDone(jobs[m]) && jobs[m].type !== "go" && isTown(jobs[m].zone))) m++;
          const n = jobs[m];
          if (n && n.act === jobs[k].act && n.type === "go" && n.to === area && !isDone(n) && !(how === "walk" && (n.by === "waypoint" || n.by === "portal"))) k = m;
        }
        const inWay = one() && beenHere ? bossInWay(jobs[k], area) : null;
        if (inWay) { hold(inWay, "trip to " + area); return { moved: false, back: true }; }
        const far = group().indexOf(jobs[k]) < 0;
        prove(jobs[k], "log");
        if (st.undo.length) Object.assign(st.undo[st.undo.length - 1], { zoneIn: area, fromKey: from ? from.area + "|" + from.seed : "" }, far ? { jump: true } : {});
        return { moved: true, jumped: far };
      }
      return { moved: false, back: true };
    }
    const zoneAct = {}, lastTown = {};
    jobs.forEach((j) => {
      if (j.zone && zoneAct[j.zone] == null) zoneAct[j.zone] = j.act;
      if (j.type === "go" && j.to && zoneAct[j.to] == null) zoneAct[j.to] = j.act;
    });
    jobs.forEach((j) => { if (j.type === "go" && j.to && isTown(j.to) && zoneAct[j.to] === j.act && !/^Hideout/i.test(j.to)) lastTown[j.act] = j; });
    const actOf = (area) => (/^Hideout/i.test(area || "") ? 0 : zoneAct[area] || 0);
    function noteAct(area) {
      const a = actOf(area);
      if (!a) return;
      st.actLeft = st.actLeft || {};
      const prev = st.campAct || 0;
      let leave = 0, why = "";
      if (prev && a > prev && !st.actLeft[prev]) { leave = prev; why = "entered " + area + ", Act " + a; }
      else if (isTown(area) && lastTown[a] && !st.actLeft[a] && curIdx() >= lastTown[a]._i) { leave = a; why = "entered the town that ends Act " + a; }
      if (a > prev) st.campAct = a;
      if (!leave) return;
      st.actLeft[leave] = 1;
      st.leave = { act: leave, zone: area, why };
      changed = true;
    }
    function zoneIn(area, seed, level, how) {
      if (one() && byId[ASK.go] && !isDone(byId[ASK.go]) && mainIdx() > (byId["a2.halanigates.asala"] || { _i: 1e9 })._i) { if (al(area) === "G2_13") answer("now", area); else if (ASK.later.includes(area)) answer("later", area); }
      if (one() && isTown(area) && st.here) jobs.forEach((x) => { if (x.outOf && x.zone === st.here.area && !isDone(x) && byId[x.outOf] && isDone(byId[x.outOf])) { st.done[x.id] = "log"; push({ ids: [x.id], how: "log" }); changed = true; } });
      const r = zoneInCore(area, seed, level, how);
      if (isNew(area)) pastOld();
      if (one() && !isTown(area) && !r.reload) Object.keys(RELICS).forEach((id) => {
        const R = byId[id], m = st.miss && st.miss[id];
        if (R && R.zone !== area && st.done[id] === "passed" && !relicGot(id) && !m && R.act === (jobs[Math.min(curIdx(), jobs.length - 1)] || {}).act && st.relicFrom) relicMiss(id, "no proof he got it");
        if (m && m.go && area !== R.zone && area !== AZ) { delete m.go; changed = true; }
      });
      if (one() && !isTown(area) && !r.reload) Object.keys(STOPS).forEach((id) => {
        const R = byId[id], m = st.miss && st.miss[id], cur = jobs[Math.min(curIdx(), jobs.length - 1)];
        if (R && R.zone !== area && (st.done[id] === "passed" || (isOpt(R) && !st.done[id] && cur && R._i < cur._i)) && !m && cur && R.act === cur.act && st.stopFrom && !stopBeen(id)) relicMiss(id, "left without it");
        if (m && m.go && area !== R.zone) { delete m.go; changed = true; }
      });
      if (one() && !isTown(area) && !r.reload) Object.keys(st.miss || {}).forEach((id) => { if (PERMS[id] && st.miss[id].go && !permTrip(id).some((s) => s.go === area)) { delete st.miss[id].go; changed = true; } });
      if (!r.reload) afterIn(area);
      goZone(area);
      try { noteAct(area); } catch (e) {  }
      return r;
    }
    const PERM = /spirit|passive|resist|life|mana|stun|charm slot|attribute|skill point/i;
    const rewardStep = (j) => !!j && (j.done || []).some((d) => d.on === "points" || (d.on === "reward" && PERM.test(String(d.has || ""))));
    function rewardLabel(j) {
      const d = (j.done || []).find((x) => x.on === "points" || x.on === "reward") || {};
      if (d.on === "points") return (d.n || 2) + " Passive Points";
      const w = String(d.has || "").replace(/^(to|of) /i, "").replace(/\b([a-z])/g, (m) => m.toUpperCase());
      return w || "Reward";
    }
    function missedRewards(act, proof) {
      const ok = typeof proof === "function" ? proof : (j) => !!st.done[j.id] && st.done[j.id] !== "passed";
      return jobs.filter((j) => j.act === act && isStep(j) && rewardStep(j) && !ok(j)).map((j) => {
        const zn = ((route && route.names) || {})[j.zone] || j.zone;
        return { id: j.id, act, label: rewardLabel(j), zone: j.zone, zoneName: zn, step: j.text, text: rewardLabel(j) + " (" + zn + ": " + j.text + ")" };
      });
    }
    const leaving = () => st.leave || null;
    function takeLeave(proof) {
      const lv = st.leave;
      if (!lv) return null;
      st.leave = null; changed = true;
      const seen = jobs.filter((j) => j.act === lv.act && ["log", "linked", "you", "dot", "bossbar"].indexOf(st.done[j.id]) >= 0).length;
      if (seen < 3) {
        try { post({ type: "g2log", text: "Guide: Act " + lv.act + " left (" + lv.why + "), only " + seen + " of its steps seen by the log: no missed-rewards list" }); } catch (e) {  }
        return { act: lv.act, zone: lv.zone, lines: [], skipped: true };
      }
      const lines = missedRewards(lv.act, proof);
      try { post({ type: "g2log", text: lines.length ? "Guide: missed rewards in Act " + lv.act + ": " + lines.map((x) => x.text).join("; ") : "Guide: Act " + lv.act + " left (" + lv.why + "), no reward missed" }); } catch (e) {  }
      return { act: lv.act, zone: lv.zone, lines };
    }

    function waypointTrip(a, b) {
      const c = curIdx(), act = (jobs[c] || {}).act;
      for (let i = c; i < jobs.length; i++) {
        const j = jobs[i];
        if (j.act !== act) break;
        if (isStep(j) && !isDone(j) && (j.zone === a || j.zone === b) && (j.done || []).some((d) => d.on === "waypoint")) {
          if (group().indexOf(j) >= 0 && !bossInWay(j, "")) { prove(j, "log"); return true; }
          st.done[j.id] = "far"; push({ ids: [j.id], how: "far" }); changed = true; sync();
          return true;
        }
      }
      return false;
    }
    function speech(who, text) {
      spoke = { who: String(who || "").toUpperCase(), at: Date.now() };
      const w = norm(who), said = norm(text), here = st.here ? st.here.area : null;
      afterSpoke(who);
      const back = heardBefore(who, text) ? bossAlive(here, who) : null;
      return back || proveBy((d) => d.on === "speech" && norm(d.who) === w && (!d.area || d.area === here) && (!d.says || (!!said && said.indexOf(norm(d.says)) >= 0)));
    }
    function reward(text) { const t = norm(text); if (/charm slot/.test(t) && byId[ALTAR] && st.here && st.here.area === AZ) { st.miss = null; if (st.done[ALTAR]) st.done[ALTAR] = "log"; changed = true; } const e = { k: "reward", text }; return permGot(e, true) || proveBy((d) => d.on === "reward" && t.indexOf(norm(d.has)) >= 0) || permGot(e); }
    function points(n) { const e = { k: "points", n }; return permGot(e, true) || proveBy((d) => d.on === "points" && (!d.n || d.n === n), one() ? 12 : 9) || permGot(e); }
    function passive(id) { return proveBy((d) => d.on === "passive" && (!d.id || String(id || "").indexOf(d.id) === 0)); }
    function rawIn(a) { return proveBy((d) => d.on === "raw" && String(a || "").indexOf(d.area) === 0); }
    function barUp(area, name) { return name && st.here && st.here.area === area ? proveBy((d) => d.on === "bar" && d.area === area && nameScore(name, d.boss) >= 0.55) : null; }
    function death() {  }
    function nameScore(a, b) { const s = String(b || "").split(",")[0]; return Math.max(nameScore1(a, b), s !== b && String(a || "").indexOf(",") < 0 && norm(a).length >= 5 && norm(a).length <= s.length + 2 ? nameScore1(a, s) * 0.95 : 0); }
    function nameScore1(a, b) {
      const pairs = (s) => { const t = norm(s).replace(/^the /, "").replace(/[^a-z]/g, ""), out = []; for (let i = 0; i + 1 < t.length; i++) out.push(t.slice(i, i + 2)); return out; };
      const x = pairs(a), y = pairs(b);
      if (!x.length || !y.length) return 0;
      const left = y.slice(); let hit = 0;
      x.forEach((p) => { const k = left.indexOf(p); if (k >= 0) { hit++; left.splice(k, 1); } });
      const dice = 2 * hit / (x.length + y.length);
      const p = norm(a).replace(/^the /, "").replace(/[^a-z]/g, ""), q = norm(b).replace(/^the /, "").replace(/[^a-z]/g, "");
      let row = Array.from({ length: q.length + 1 }, (_, i) => i);
      for (let i = 1; i <= p.length; i++) {
        const nx = [i];
        for (let k = 1; k <= q.length; k++) nx.push(Math.min(row[k] + 1, nx[k - 1] + 1, row[k - 1] + (p[i - 1] === q[k - 1] ? 0 : 1)));
        row = nx;
      }
      return Math.max(dice, 1 - row[q.length] / Math.max(p.length, q.length, 1));
    }
    function bossBar(area, name, health) {
      if (!area || isTown(area)) return { job: null, why: "in town" };
      const cands = jobs.filter((x) => x.type === "kill" && x.boss && x.zone === area && !isDone(x));
      if (!cands.length) return { job: null, why: "no boss step left in this zone" };
      let j = null;
      if (name) {
        const scored = cands.map((x) => ({ x, s: Math.max(nameScore(name, x.boss), ...(x.voices || []).map((v) => nameScore(name, v))) })).sort((a, b) => b.s - a.s);
        const half = (x) => x.boss.toLowerCase().split(",")[0];
        if (scored[1] && scored[0].s - scored[1].s < 0.15 && half(scored[0].x) === half(scored[1].x) && scored[0].x._i > scored[1].x._i) scored.shift();
        if (scored[1] && half(scored[0].x) === half(scored[1].x)) scored.splice(1, 1);
        if (scored[0].s < 0.55 || (scored[1] && scored[0].s - scored[1].s < 0.15)) return { job: null, why: "the name read is none of this zone's bosses for sure" };
        j = scored[0].x;
      } else if (cands.length === 1 && jobs.filter((x) => x.type === "kill" && x.zone === area && !isDone(x)).length === 1) j = cands[0];
      else return { job: null, why: "no name read and " + cands.length + " bosses in this zone" };
      st.lastBoss = { id: j.id, area, seed: st.here && st.here.area === area ? String(st.here.seed) : "", hp: +health || 0, at: Date.now(), n: st.undo.length };
      if (one() && isOpt(j)) { st.lastBoss.ids = jobs.filter((x) => isOpt(x) && pieceOf(x) === pieceOf(j) && !isDone(x)).map((x) => x.id); optDone(j, "bossbar"); return { job: null, why: j.boss + " is optional: off the card, nothing else moved" }; }
      if (!isStep(j)) return { job: null, why: j.boss + " is an optional not ticked" };
      const ok = prove(j, "bossbar");
      st.lastBoss.ids = ok ? (st.undo[st.undo.length - 1] || {}).ids || [] : []; st.lastBoss.n = st.undo.length;
      if (ok) tripNow(j);
      return ok ? { job: j, why: "" } : { job: null, why: "already done" };
    }
    function bossAlive(area, who, re) {
      const b = st.lastBoss, j = b && byId[b.id];
      if (re) {
        if (!j || !b.ids || !b.ids.length || b.area !== area || !b.seed || !st.here || st.here.area !== area || String(st.here.seed) !== b.seed || st.done[b.id] !== "bossbar") return null;
        if (Math.max(nameScore(re, j.boss), ...(j.voices || []).map((v) => nameScore(re, v))) < 0.55) return null;
        if (jobs.some((x) => x !== j && x.type === "kill" && x.boss && x.zone === area && !isDone(x) && nameScore(re, x.boss) >= nameScore(re, j.boss))) return null;
        b.ids.forEach((id) => { delete st.done[id]; });
        st.undo = st.undo.filter((u) => !(u.ids || []).includes(b.id));
        st.lastBoss = null; changed = true; sync();
        try { post({ type: "g2log", text: "Boss bar: " + j.boss + " met alive again in the same copy of the zone: " + b.ids.join(", ") + " back on the card" }); } catch (e) {  }
        return j;
      }
      if (who && b && (Date.now() - b.at < 10000 || b.hp <= 0.08)) return null;
      if (!j || !b.ids || !b.ids.length || b.area !== area || !st.here || st.here.area !== area || Date.now() - b.at > 90000 || st.done[b.id] !== "bossbar" || st.undo.length !== b.n) return null;
      if (who && bossOf(who) !== j) return null;
      b.ids.forEach((id) => { delete st.done[id]; });
      if (!isOpt(j)) st.undo.pop();
      st.lastBoss = null; changed = true; sync();
      try { post({ type: "g2log", text: "Boss bar: " + j.boss + " is alive (" + (who ? "spoke again" : "the bar is back") + "): " + b.ids.join(", ") + " back on the card" }); } catch (e) {  }
      return j;
    }

    const heard = {};
    function heardBefore(who, text) { const k = norm(who) + "|" + norm(text), b = st.lastBoss, was = heard[k]; if (!b || Date.now() - b.at > 90000) heard[k] = Date.now(); return !!(was && b && was <= b.at && b.at - was < 300000); }

    function togglePick(id, by) {
      if (!jobs.some((j) => isOpt(j) && pieceOf(j) === id)) return false;
      const on = !picked(id);
      st.picks[pickKey(id)] = on;
      if (on) jobs.forEach((j) => { if (isOpt(j) && pieceOf(j) === id) reopen(j.id); });
      try { post({ type: "g2log", text: "Guide 3: optional " + id + (on ? " ticked" : " unticked") + " by " + (by || "click") + " (" + o.mode + ")" }); } catch (e) {  }
      changed = true; sync();
      return on;
    }
    function done() { return null; }
    const copyOf = () => (st.here ? st.here.area + "|" + st.here.seed : "");
    function dotSteps(click) {
      const c = curIdx(), here = st.here && st.here.area, act = (jobs[c] || {}).act, out = [];
      if (!here || isTown(here)) return out;
      let on = true;
      for (let i = c; i < jobs.length && jobs[i].act === act; i++) { const j = jobs[i]; if (!isOpt(j) && j.type === "go" && !isDone(j) && al(j.to) !== al(here)) on = false; if (on && (j.dot || j.spots) && j.zone === here && !isDone(j) && (!dotBack(j.id) || (click && click > ((st.noDotAt || {})[j.id] || Infinity)))) out.push(j); }
      return out;
    }
    const many = (j) => !!j && (j.dot > 1 || j.spots > 1);
    const placesOf = (id) => { const p = st.at && st.at[id]; return p && p.copy === copyOf() ? p.n : []; };
    function placeDone(id, n, need) {
      const l = placesOf(id); if (l.includes(n)) return l.length;
      st.at = st.at || {}; st.at[id] = { copy: copyOf(), n: l.concat(n), need }; changed = true;
      return l.length + 1;
    }
    const RELICS = { "a2.bonepits.sun-relic": ["Sun Clan Relic", "the Bone Pits"], "a2.keth.kabala-relic": ["Kabala Clan Relic", "Keth"] }, ALTAR = "a2.valley.relic-altar", AZ = "G2_6";
    const STOPS = { "a3.marsh.orok": ["Orok Campfire", "the Sandswept Marsh"], "a4.kin.mine.g": ["Doomed Mine", "the Isle of Kin"], "a4.isleofkin.fossil": ["Fossilised Formation", "the Isle of Kin"], "a4.kedgebay.shipwreck": ["Shipwreck", "Kedge Bay"] }, ORBS = Object.keys(STOPS);
    const zoneSaid = (z) => (jobs.map((j) => (j.type === "go" && j.to === z && /^Go (?:back )?to ([^,|(]+)$/.exec(j.text || "")) || null).find(Boolean) || [])[1] || String(((route && route.names) || {})[z] || z).replace(/^The /, "the ").replace(/^(Vastiri|Mastodon|Valley|Sandswept|Isle|Abandoned|Eye|Halls|Venom|Jungle|Infested|Azak|Drowned|Bone|Lost|Buried|Dreadnought|Titan|Spires) /, "the $&");
    const chained = new Set(Object.keys(RELICS).concat(ALTAR, "a4.prison.goddess", "a4.halls.totem", "a4.ngakanu.lesson", "a4.halls.tattoo-use"));
    const stopsMore = () => { Object.keys(PERMS).forEach((id) => [id].concat(PERMS[id]).forEach((x) => chained.add(x)));
      jobs.forEach((j) => { if (!STOPS[j.id] && !chained.has(j.id) && j.mark && !isTown(j.zone) && ["take", "use", "kill"].includes(j.type) && !(j.done || []).length && /Uncut (Skill|Support|Spirit) Gem|\(Permanent\)/.test([].concat(j.sub || "", j.reward || "").join(" "))) STOPS[j.id] = [j.text, zoneSaid(j.zone)]; }); };
    const stopThere = (id) => { const d = typeof G3Q !== "undefined" && G3Q.near ? G3Q.near[id] : undefined; return d <= (byId[id] && byId[id].type === "kill" ? 90 : 45) ? d : -1; };
    function stopBeen(id) {
      const d = STOPS[id] && byId[id] ? stopThere(id) : -1; if (d < 0) return false;
      if (st.miss) delete st.miss[id];
      st.done[id] = "dot"; changed = true; try { post({ type: "g2log", text: "Guide3 stop: " + id + " counts as done, he was " + d + " away from it" }); } catch (e) {  }
      return true;
    }
    const stopWhy = (id) => { const t = byId[id].text; return "Left " + STOPS[id][1] + " without " + (/^Open/.test(t) ? "opening it" : /^(Take|Loot)/.test(t) ? "taking it" : /^Kill/.test(t) ? "killing it" : "doing it"); };
    const PERMS = {
      "a1.clearfell.beira-head": ["a1.clearfell.beira"], "a1.huntinggrounds.crowbell-book": ["a1.huntinggrounds.crowbell"], "a1.freythorn.king-skull": ["a1.freythorn.king"],
      "a1.town.una-book": ["a1.farmlands.lute", "a1.town.una-lute"], "a1.manor.candlemass-essence": ["a1.manor.candlemass"], "a2.keth.kabala-book": ["a2.keth.kabala"],
      "a2.caravan.shambrin-book": ["a2.deshar.letter", "a2.caravan.shambrin"], "a2.spires.garukhan": [], "a3.ruins.silverfist-book": ["a3.ruins.silverfist"], "a3.machinarium.blackjaw": [],
      "a3.bog.skull": ["a3.bog.ignagduk"], "a3.aggorat.heart-altar": ["a3.utzaal.heart"], "a4.eye.navalis-rest": [],
    };
    const permWant = (j) => (j.done || []).find((d) => d.on === "reward" || d.on === "points") || {};
    const permFits = (j, e) => { const d = permWant(j); return d.on === e.k && (e.k === "points" ? (d.n || 2) === e.n : norm(e.text).indexOf(norm(d.has)) >= 0); };
    function permTrip(id) {
      const out = []; let z = "";
      PERMS[id].concat(id).forEach((x) => { const j = byId[x]; if (!j) return; if (j.zone !== z) { z = j.zone; out.push({ go: z }); } out.push({ j }); });
      return out;
    }
    function permRow(id, here) {
      const m = st.miss[id], R = byId[id], all = permTrip(id), key = "_miss:" + id, zn = zoneSaid;
      let now = m.n || 0;
      while (now < all.length - 1 && all[now].go === here) now++;
      const s0 = all.map((s) => s.j && s.j.perm).find(Boolean) || "", reward = s0 || rewardLabel(R);
      const row = (s, n) => Object.assign({ id: n === now ? key : key + "#" + (n + 1), opt: key, optional: true, trip: n + 1, miss: id, act: R.act, _i: R._i, zone: n === now ? here : "_trip", done: n === now ? [] : [{ on: "trip" }], tags: ["optional"] },
        s.go ? { type: "go", to: s.go, text: backTo(here, s.go, zn(s.go)) } : Object.assign({ type: s.j.type, text: s.j.text + (s.j.zone === here ? "" : " in " + zn(s.j.zone)), sub: s.j.sub, perm: s.j.perm }, s.j.boss ? { boss: s.j.boss } : {}, s.j.zone === here && s.j.mark ? { mark: s.j.mark } : { nomark: true }));
      const trip = all.map(row).slice(now), src = byId[PERMS[id][0]] || R;
      return { id: key, text: trip[0].text, name: src.text + " in " + zn(src.zone), why: "Its reward isn't in the game's log", on: false, reward, job: trip[0], trip, lead: !!m.go || (!isTown(here) && all.some((s) => s.go === here)) };
    }
    function permGot(e, first) {
      const here = st.here && st.here.area, id = Object.keys(st.miss || {}).find((x) => PERMS[x] && byId[x] && permFits(byId[x], e) && (!first || st.miss[x].go || permTrip(x).some((s) => s.go === here)));
      if (!id) return null;
      delete st.miss[id]; st.done[id] = "log"; changed = true;
      try { post({ type: "g2log", text: "Guide3 missed reward: " + id + " got (the game's line)" }); } catch (err) {  }
      return byId[id];
    }
    function catchMiss(events) {
      if (!one() || !Array.isArray(events)) return [];
      const lv = events.find((e) => e.k === "level"), z = events.find((e) => e.k === "zone"), zi = z ? jobs.findIndex((j) => al(j.zone) === al(z.area) && j.type !== "go") : -1;
      const from = lv && lv.n <= 2 ? 0 : lv && zi >= 0 ? zi : 1e9, got = events.filter((e) => e.k === "reward" || e.k === "points"), was = JSON.stringify(st.miss || null), out = [];
      const list = jobs.filter((j) => PERMS[j.id]), key = (j) => { const d = permWant(j); return d.on + (d.n || "") + (d.has || ""); };
      const spare = {};
      jobs.filter((j) => permWant(j).on).forEach((j) => { const k = key(j); if (!(k in spare)) spare[k] = got.filter((e) => permFits(j, e)).length; if (st.done[j.id] === "log") spare[k]--; });
      list.forEach((j) => {
        if (st.done[j.id] !== "passed") return;
        if (spare[key(j)] > 0) { spare[key(j)]--; st.done[j.id] = "log"; return; }
        if (j._i < from) { st.done[j.id] = "you"; return; }
        st.miss = st.miss || {}; if (!st.miss[j.id]) { st.miss[j.id] = {}; out.push(j.id); }
      });
      const slot = got.some((e) => e.k === "reward" && /charm slot/i.test(e.text || ""));
      Object.keys(RELICS).concat(Object.keys(STOPS)).forEach((id) => { const j = byId[id]; if ((st.done[id] === "passed" || (STOPS[id] && j && isOpt(j) && !st.done[id] && j._i < curIdx())) && ((slot && RELICS[id]) || (STOPS[id] && !ORBS.includes(id)) || (j && j._i < from))) st.done[id] = "you"; });
      const u = st.undo[st.undo.length - 1]; if (u && out.length && !u.miss) u.miss = was;
      changed = true;
      try { post({ type: "g2log", text: "Guide3 catch-up, permanent rewards: " + (from > 1e8 ? "the log cannot tell" : out.length ? "not in the log, offered as Optional: " + out.join(", ") : "none missed") + (from && from < 1e8 ? " (the log begins at " + jobs[from].id + ")" : "") }); } catch (e) {  }
      return out;
    }
    const relicGot = (id) => !!(st.relic && st.relic[id]);
    function relicMiss(id, why) {
      st.miss = st.miss || {}; if (st.miss[id] || !byId[id]) return;
      st.miss[id] = {}; changed = true; try { post({ type: "g2log", text: "Guide3 " + (STOPS[id] ? "stop" : "relic") + ": " + id + " is missing (" + why + "): offered on the card" }); } catch (e) {  }
    }
    function missRows(here) {
      const act = (jobs[Math.min(curIdx(), jobs.length - 1)] || {}).act;
      if (!st.miss || !here || /^Sanctum/.test(here) || !one()) return [];
      const near = (id) => isTown(here) || st.miss[id].go || (PERMS[id] ? permTrip(id).some((s) => s.go === here) : here === byId[id].zone || (RELICS[id] && here === AZ));
      return Object.keys(st.miss).filter((id) => byId[id] && !st.miss[id].skip && near(id) && (byId[id].act === act || (PERMS[id] && byId[id].act < act && (isTown(here) || st.miss[id].go || permTrip(id).some((s) => s.go === here))))).map((id) => {
        if (PERMS[id]) return permRow(id, here);
        if (STOPS[id]) {
          const m = st.miss[id], R = byId[id], at = here === R.zone, key = "_miss:" + id, now = at || m.there ? 2 : 1;
          const row = (n) => Object.assign({ id: n === now ? key : key + "#" + n, opt: key, optional: true, trip: n, miss: id, act: R.act, _i: R._i, zone: n === now ? here : "_trip", done: n === now ? [] : [{ on: "trip" }], tags: ["optional"] },
            n === 1 ? { type: "go", by: "waypoint", to: R.zone, text: backTo(here, R.zone, STOPS[id][1]) } : Object.assign({ type: R.type, text: R.text + (at ? "" : " in " + STOPS[id][1]), sub: R.sub }, at ? { mark: R.mark } : { nomark: true }));
          const trip = [1, 2].filter((n) => n >= now).map(row);
          return { id: key, text: trip[0].text, name: STOPS[id][0] + " in " + STOPS[id][1], why: stopWhy(id), on: false, reward: R.reward || [].concat(R.sub || []).filter((s) => /^Reward: /.test(s)).map((s) => s.slice(8))[0] || "", job: trip[0], trip, lead: !!m.go };
        }
        const m = st.miss[id], R = byId[id], at = here === (m.got ? AZ : R.zone), who = RELICS[id][0], key = "_miss:" + id, now = m.got ? (at || m.back ? 4 : 3) : at || m.there ? 2 : 1, reward = "Reward: +1 Charm Slot (Permanent)";
        const row = (n) => Object.assign({ id: n === now ? key : key + "#" + n, opt: key, optional: true, trip: n, miss: id, act: 2, _i: R._i, zone: n === now ? here : "_trip", done: n === now ? [] : [{ on: "trip" }], tags: ["optional"] },
          n === 1 ? { type: "go", by: "waypoint", to: R.zone, text: backTo(here, R.zone, RELICS[id][1]) } : n === 2 ? { type: "take", nomark: true, text: "Find the " + who + (at ? "" : " in " + RELICS[id][1]), sub: "Kill Monsters, Random Drop" }
            : n === 3 ? { type: "go", by: "waypoint", to: AZ, text: backTo(here, AZ, "the Valley of the Titans") } : { type: "use", text: "Place the " + who + (here === AZ ? "" : " in the Valley of the Titans"), sub: ["Beside the Waypoint", reward, "Pick Charm Charges (Can Swap Later)"] }, n !== 4 ? {} : here === AZ ? { mark: "Quest: Offering to Amrit" } : { nomark: true });
        const trip = [1, 2, 3, 4].filter((n) => n >= now).map(row);
        return { id: key, text: trip[0].text, name: m.got ? "Place the " + who : "Get the " + who + " in " + RELICS[id][1], why: m.got ? "" : "Not seen picked up", on: false, reward: "+1 Charm Slot (Permanent)", job: trip[0], trip, lead: !!m.go || at };
      });
    }
    function missDo(key, what) {
      const id = key.split("#")[0], m = st.miss && st.miss[id]; if (!m) return false;
      const r = what === "done" && missRows(st.here && st.here.area).find((x) => x.job.miss === id), n = r ? +key.split("#")[1] || r.job.trip : 0;
      push({ ids: [], how: "you", miss: JSON.stringify(st.miss) });
      if (what === "go") m.go = 1; else if (what === "skip") m.skip = 1; else if (PERMS[id]) { if (n < permTrip(id).length) { m.n = n; m.go = 1; } else { delete st.miss[id]; st.done[id] = "you"; } } else if (STOPS[id]) { if (n === 1) m.there = m.go = 1; else { delete st.miss[id]; st.done[id] = "you"; } } else if (n === 1) m.there = m.go = 1; else if (n === 2) m.got = m.go = 1; else if (n === 3) m.got = m.back = m.go = 1; else delete st.miss[id];
      changed = true; try { post({ type: "g2log", text: "Guide3 relic: " + id + ", " + what + (n ? " " + n + " of 4" : "") + " (his click)" }); } catch (e) {  }
      return true;
    }
    function bannerFits(b, t) {
      if (t.length > b.length * 1.5 + 6) return 0;
      let row = new Array(t.length + 1).fill(0);
      for (let i = 1; i <= b.length; i++) { const next = [i]; for (let k = 1; k <= t.length; k++) next[k] = Math.min(row[k] + 1, next[k - 1] + 1, row[k - 1] + (b[i - 1] === t[k - 1] ? 0 : 1)); row = next; }
      const off = Math.min(...row); return off <= (b.length < 14 ? 1 : Math.floor(b.length / 5)) ? 1 - off / b.length : 0;
    }
    function bannerStep(area, t) {
      const cur = jobs[Math.min(curIdx(), jobs.length - 1)];
      if (bannerFits("QUESTCOMPLETE", t)) {
        const who = String((cur && cur.mark) || "").replace(/^NPC: /, "").toUpperCase(), other = /^NPC: /.test((cur && cur.mark) || "") && Date.now() - spoke.at < 45000 && who.indexOf(spoke.who) < 0 && spoke.who.indexOf(who) < 0;
        return cur && cur.questEnd && cur.zone === area && !isDone(cur) && cur.id === curWas && Date.now() - curAt > 8000 && !other ? cur : null;
      }
      return jobs.find((j) => {
        if (!j.banner || isDone(j) || (j.zone !== area && j.bannerIn !== area)) return false;
        const f = j.banner.map((b) => bannerFits(b, t)), top = Math.max(...f), i = top > 0 ? f.indexOf(top) : -1;
        if (i >= 0 && (j.bannerNot || []).some((b) => bannerFits(b, t) >= top)) return false;
        if (j.bannerAll && f.filter((x) => x === top).length > 1) return false;
        if (i < 0 || !j.bannerAll) return i >= 0;
        st.lines = st.lines || {}; const s = st.lines[j.id] = st.lines[j.id] || [];
        if (!s.includes(i)) { s.push(i); changed = true; }
        return s.length >= j.banner.length;
      });
    }
    const bannerOpen = () => { noteCur(); const a = st.here && st.here.area, c = curIdx(); return !!a && jobs.some((j) => (j.zone === a || j.bannerIn === a) && j._i < c + 25 && !isDone(j) && (j.banner || j.questAll || j.questOne || (j.questEnd && j._i === c))); };
    function quest(area, text) {
      const t = String(text || "").toUpperCase().replace(/[^A-Z]/g, ""), here = st.here && st.here.area;
      if (!here || here !== area) return "";
      const rid = Object.keys(RELICS).find((id) => byId[id] && byId[id].zone === area);
      if (rid && /RELIC/.test(t) && !/ANOTHER/.test(t) && !relicGot(rid)) {
        st.relic = st.relic || {}; st.relic[rid] = 1; changed = true;
        if (st.miss && st.miss[rid]) st.miss[rid].got = 1;
        if (!isDone(byId[rid])) { st.done[rid] = "log"; push({ ids: [rid], how: "log" }); } else st.done[rid] = "log";
        sync(); return rid + " done";
      }
      if (area === AZ && /ANOTHERRELIC/.test(t)) {
        const no = Object.keys(RELICS).filter((id) => byId[id] && !relicGot(id));
        if (no.length !== 1) return "another relic wanted, not known which (" + no.length + " without proof)";
        if (st.miss && st.miss[no[0]] && !st.miss[no[0]].got && !st.miss[no[0]].skip) return "";
        if (st.miss) delete st.miss[no[0]];
        relicMiss(no[0], "the altar wants another");
        if (byId[ALTAR]) st.done[ALTAR] = "passed";
        sync(); return no[0] + " is the one missing";
      }
      const s = jobs.find((j) => j.questAll && j.zone === area && !isDone(j) && bannerFits(j.questAll, t)) || bannerStep(area, t);
      const p0 = s && s.past && s.past.map((id) => byId[id]).filter(Boolean).sort((x, y) => x._i - y._i)[0];
      if (p0 && curIdx() < p0._i && !Object.keys(st.zones || {}).some((k) => al(k.split("|")[0]) === al(p0.zone))) return "too early for " + s.id;
      if (s && one() && isOpt(s)) { optDone(s, "log"); sync(); return s.id + " done"; }
      if (s) { const ids = [s.id].concat((s.past || []).filter((id) => byId[id] && !isDone(byId[id]))); ids.forEach((id) => { st.done[id] = "log"; }); push({ ids, how: "log" }); changed = true; sync(); return ids.join(", ") + " done"; }
      return "";
    }
    function wheel(there, clicked) {
      const here = st.here && st.here.area, cur = jobs[Math.min(curIdx(), jobs.length - 1)];
      const j = here === "G2_town" && cur && jobs.find((x) => !isDone(x) && x.act === cur.act && (there ? x.wheelUp === there : x.wheel === clicked && x._i <= cur._i));
      if (!j) return "";
      st.done[j.id] = "log"; push({ ids: [j.id], how: "log" }); changed = true; sync(); return j.id;
    }
    const dotBack = (id) => !many(byId[id]) && !!(st.noDot && st.noDot[id] === copyOf());
    const foundToo = (j) => { const l = (j.found || []).filter((id) => byId[id] && !isDone(byId[id])); l.forEach((id) => { st.done[id] = "passed"; }); return [j.id].concat(l); };
    function dotTick(id, past) {
      const j = byId[id];
      if (!j || isDone(j)) return false;
      if (past && one() && ORBS.includes(id) && !isOpt(j) && stopThere(id) < 0) { st.done[id] = "passed"; push({ ids: [id], how: "dot" }); changed = true; sync(); tripNow(j); return true; }
      if (one() && isOpt(j)) optDone(j, "dot"); else { st.done[id] = "dot"; push({ ids: foundToo(j), how: "dot" }); }
      changed = true; sync();
      if (!isOpt(j)) tripNow(j);
      flash = { text: "Done: " + j.text, id, you: false };
      return true;
    }
    const talkNear = (j) => !!j && /^(NPC|Quest): /.test(j.mark || "") && (j.type === "talk" || j.id === "a4.kingsmarch.charter" || j.id === "a3.town.time-portal") && /^(Talk|Give|Show|Take|Enter) /.test(j.text) && j.id !== "a4.ancestors.navali" && !(j.done || []).some((d) => d.on === "reward" || d.on === "points");
    const noDot = (id) => { const p = st.at && st.at[id]; if (many(byId[id])) { if (p && p.n.length >= p.need) p.n = p.n.slice(0, -1); return; } if (byId[id] && (byId[id].dot || talkNear(byId[id]))) { st.noDot = st.noDot || {}; st.noDotAt = st.noDotAt || {}; st.noDotAt[id] = Date.now(); const l = st.last && byId[id].zone === st.last.area && (!st.here || st.here.area !== st.last.area) ? st.last.area + "|" + st.last.seed : copyOf(); st.noDot[id] = l; } };
    function tick(id, on) {
      const j = byId[id], c = /^_choose:(now|later)$/.exec(id);
      if (c) { if (on) { answer(c[1], "you"); sync(); } return; }
      if (/^_miss:/.test(id)) { if (on) missDo(id.slice(6), "done"); return; }
      const des = on && DESERT.find((x) => x.j.id === id || (id === "_way:" + x.to && st.here && st.here.way === x.to)); if (des && caravan(des.to)) return;
      if (!j) return;
      if (!on) noDot(id);
      if (on && one() && isOpt(j)) { optDone(j, "you"); return; }
      if (on && isOpt(j) && j.type === "go" && j.to && !entered(j.to)) { skipPiece(pieceOf(j), "its box ticked before going in"); sync(); return; }
      if (on && !isDone(j)) { st.done[id] = "you"; push({ ids: foundToo(j), how: "you" }); if (isOpt(j) && !proofs(j)) { try { post({ type: "g2log", text: "Guide3 optional " + id + " done (his tick)" }); } catch (e) {  } } } else if (!on) { delete st.done[id]; reopen(id); }
      changed = true; sync();
      if (on && !isOpt(j)) tripNow(j);
    }
    function jumpTo(id) {
      const j = byId[id];
      if (j && one() && (isOpt(j) || j.after) && !isDone(j)) {
        st.pin = st.pin && st.pin.id === id ? null : { id, area: st.here ? st.here.area : null, opt: true };
        changed = true; return true;
      }
      if (!j || !isStep(j)) return false;
      const ids = [], own = j.float && floatHere() && floatEarly(j.float);
      for (let i = 0; i < j._i; i++) { const p = jobs[i]; if (isStep(p) && !isDone(p) && (!own || p.float === j.float)) { st.done[p.id] = "passed"; ids.push(p.id); } }
      const was = st.done[j.id];
      if (was) delete st.done[j.id];
      reopen(j.id);
      if (st.pin && st.pin.id !== j.id) { try { post({ type: "g2log", text: "Guide3 route target " + st.pin.id + " dropped: " + j.id + " clicked" }); } catch (e) {  } }
      st.pin = { id: j.id, area: st.here ? st.here.area : null };
      push({ ids, how: "jump", jump: true, back: was ? { id: j.id, how: was } : null });
      changed = true; sync();
      return true;
    }
    function syncTo(ns) {
      if (!ns || !ns.done) return false;
      const before = JSON.parse(JSON.stringify(st.done));
      const next = {};
      Object.keys(ns.done).forEach((id) => { if (byId[id] && ns.done[id]) next[id] = ns.done[id]; });
      if (one()) Object.keys(before).forEach((id) => { if (byId[id] && (isOpt(byId[id]) || byId[id].after)) next[id] = before[id]; });
      Object.keys(next).forEach((id) => { if (next[id] === "passed" && before[id] === "you") next[id] = "you"; });
      const missWas = JSON.stringify(st.miss || null);
      if (one() && ns.miss) Object.keys(ns.miss).forEach((id) => { if (next[id] === "passed" && !(st.miss && st.miss[id])) { st.miss = st.miss || {}; st.miss[id] = {}; } });
      st.done = next;
      const land = curIdx();
      Object.keys(before).forEach((id) => { if (before[id] === "you" && byId[id] && byId[id]._i < land && !st.done[id]) st.done[id] = "you"; });
      if (ns.here) st.here = ns.here;
      st.zones = Object.assign({}, st.zones || {}, ns.zones || {});
      st.pin = null;
      push({ ids: [], how: "sync", sync: before, miss: missWas });
      changed = true; sync();
      return true;
    }
    const cardSig = () => JSON.stringify([shown().map((j) => j.id), pieces(st.here ? st.here.area : segZone()).map((p) => p.id), st.go || ""]);
    function undo() {
      const was = cardSig(), keep = JSON.stringify([st.done, st.undo, st.reopened || {}, st.go || null, st.held || null, st.when || ""]);
      while (st.undo.length) {
        const u = undoOne();
        const top = shown()[0];
        if (!u.sync && (cardSig() === was || (top && top.type === "go" && !top.after && st.here && al(top.to) === al(st.here.area)))) continue;
        if (st.here) st.noTick = st.here.area + "|" + st.here.seed;
        return u;
      }
      const k = JSON.parse(keep);
      st.done = k[0]; st.undo = k[1]; st.reopened = k[2]; st.go = k[3]; st.held = k[4]; st.when = k[5]; sync();
      return null;
    }
    function undoOne() {
      const u = st.undo.pop();
      if (u.sync) { st.done = u.sync; if (u.miss) st.miss = JSON.parse(u.miss); changed = true; sync(); return u; }
      if (u.adopt) Object.keys(u.adopt).forEach((id) => { if (st.done[id] === u.adopt[id]) delete st.done[id]; });
      (u.ids || []).forEach((id) => { noDot(id); delete st.done[id]; });
      if (u.how === "you" || u.how === "dot") (u.ids || []).forEach((id) => { if (byId[id] && isStep(byId[id]) && byId[id]._i < firmIdx()) reopen(id); });
      if (u.zoneIn && isTown(u.zoneIn) && (u.ids || []).length > 1) { const t = byId[u.ids[u.ids.length - 1]], b = jobs.slice(0, t._i).find((j) => u.ids.includes(j.id) && workOpen(j)); if (b) st.held = { id: b.id, trip: t.id }; }
      if (u.back && u.back.id) st.done[u.back.id] = u.back.how;
      if ("go" in u) st.go = u.go;
      if (u.miss) st.miss = JSON.parse(u.miss);
      if ("when" in u) st.when = u.when;
      changed = true; sync();
      return u;
    }
    function adopt(ns) {
      if (!ns || !ns.done) return false;
      const filled = {};
      Object.keys(ns.done).forEach((id) => { if (byId[id] && !st.done[id] && ns.done[id]) { st.done[id] = ns.done[id]; filled[id] = ns.done[id]; } });
      if (!st.here && ns.here) st.here = ns.here;
      st.zones = Object.assign({}, ns.zones || {}, st.zones || {});
      push({ ids: [], adopt: filled, how: "catchup" });
      changed = true; sync();
      return Object.keys(filled).length > 0;
    }
    function hide(on) { st.hidden = on === undefined ? !st.hidden : !!on; changed = true; return st.hidden; }

    function pieces(zone) {
      const c = curIdx(), act = (jobs[c] || {}).act, seen = {}, out = [];
      let firstHere = -1;
      for (let i = c; i < jobs.length; i++) if (jobs[i].zone === zone) { firstHere = i; break; }
      const thisVisit = (j) => (one()
        ? !jobs.slice(Math.min(c, j._i + 1), Math.max(c, j._i)).some((x) => !isOpt(x) && !x.after && x.zone !== zone)
        : firstHere >= 0 && j._i >= firstHere && !jobs.slice(firstHere, j._i).some((x) => !isOpt(x) && x.zone !== zone));
      jobs.forEach((j) => {
        if (!isOpt(j)) return;
        const id = pieceOf(j);
        if (seen[id]) return;
        const all = jobs.filter((x) => isOpt(x) && pieceOf(x) === id);
        if (one() && j.act === act && !jobs.some((x) => !isOpt(x) && !x.after && x.act === act && x.zone === zone)) {
          const at = all.map((x) => x.type === "go" && x.to === zone).lastIndexOf(true), next = at >= 0 ? all[at + 1] : null;
          if (next) { seen[id] = 1; if (!isDone(next)) { const r = typeof next.reward === "string" ? next.reward : ""; out.push({ id, text: next.text, name: next.text, why: "", on: false, job: next, reward: r, inside: true }); } return; }
        }
        if (j.oz !== zone || j.act !== act || !thisVisit(j)) return;
        seen[id] = 1;
        if (all.some(isDone)) return;
        const go = all.find((x) => x.type === "go"), inner = all.find((x) => x.type !== "go");
        const name = go ? ((route.names || {})[go.to] || go.to) : "";
        const subRw = one() ? String(all.map((x) => [].concat(x.sub || []).find((y) => /^Reward: /.test(String(y)))).find(Boolean) || "").slice(8) : "";
        const rw0 = (all.find((x) => typeof x.reward === "string" && x.reward) || {}).reward || subRw;
        const rw = rw0 && !all.some((x) => (x.text || "").indexOf(rw0) >= 0) ? rw0 : "";
        const words = go ? name + (inner ? ": " + inner.text : "") : all[0].text;
        const why0 = (all.find((x) => typeof x.why === "string" && x.why) || {}).why || "";
        const why = why0 ? why0.charAt(0).toUpperCase() + why0.slice(1) : "";
        out.push({ id, text: words + (rw ? " · Reward: " + rw : ""), name: words, why, on: picked(id), job: all[0], reward: rw });
      });
      return out;
    }
    function view() {
      desertWords(); sync();
      const building = noStep(st.here && st.here.area), grp = building ? [] : shown(), cur = grp[0] || null, here = st.here ? st.here.area : null;
      const g0 = jobs[0], areas = new Set(Object.keys(st.zones).map((k) => k.split("|")[0]));
      const welcome = st.here && g0 && g0.type === "go" && st.here.area === g0.to && areas.size <= 1 && !jobs.some((j) => j.type !== "go" && st.done[j.id])
        ? { act: g0.act, area: g0.to, level: st.here.level || 1 } : null;
      const raw = building ? [] : group(), req = grp.filter((j) => (!isOpt(j) || proofs(j)) && !late(j));
      let pin = st.pin && byId[st.pin.id];
      if (st.pin) {
        const why = !pin ? "gone from the route" : isDone(pin) ? "done" : here && st.pin.area && here !== st.pin.area ? "zone changed" : !st.pin.opt && !grp.includes(pin) && !raw.includes(pin) ? "no longer in hand" : "";
        if (why) { try { post({ type: "g2log", text: "Guide3 route target " + st.pin.id + " dropped: " + why }); } catch (e) {  } st.pin = null; pin = null; changed = true; }
      }
      const pinHere = pin && (st.pin.opt || grp.includes(pin));
      if (pin && !st.pin.opt && pinHere) { grp.splice(grp.indexOf(pin), 1); grp.unshift(pin); }
      const aim = (pinHere && pin) || (cur && cur.trip ? cur : null) || req.find((j) => j.zone === here && j.type !== "go") || req.find((j) => j.type === "go") || req[0] || cur;
      return {
        mode: cur ? "job" : building || ((route.next || []).length && !/^Map/.test(here || "")) ? "new" : "end", cur: aim, first: raw[0] || cur, raw, group: grp, then: null, bag: false, picked: false, to: null, hidden: !!st.hidden, fight: false,
        here, seg: st.seg, zone: segZone(), portal: null, counter: null,
        mark: aim && aim.zone === here ? (aim.mark || null) : null, via: aim && aim.zone === here ? (aim.via || []) : [],
        clue: aim && !aim.mark ? (aim.clue || "") : "", behind: [], warns: [], welcome, side: [], moment: false, tip: "",
        spoke: false, level: st.here ? st.here.level : 0, flash,
        pieces: pieces(here || segZone()).concat(missRows(here)), pinned: pin ? pin.id : null,
      };
    }
    const auto = () => true;
    if (saved) pastOld();
    function list() {
      const c = curIdx(), s = segStartOf(c), e = segEnd(s);
      return jobs.map((j) => ({ job: j, done: st.done[j.id] || "", out: "", gone: !isStep(j) || isStart(j), now: j._i >= s && j._i < e }));
    }
    function optLines() { return []; }
    function setOpts(n) { Object.assign(o, n || {}); changed = true; sync(); }
    function takeFlash() { const f = flash; flash = null; return f; }
    function takeChanged() { const x = changed; changed = false; return x; }
    function tipSeen(id) { if (!st.seen[id]) { st.seen[id] = 1; changed = true; } }
    const countOf = (j) => (j && j.count ? { have: st.done[j.id] ? j.count : st.cnt[j.id] || 0, of: j.count } : null);
    function bossOf(who) {
      const w = norm(who);
      return jobs.find((j) => j.type === "kill" && j.boss && (norm(j.boss) === w || (j.voices || []).some((x) => norm(x) === w))) || null;
    }
    if (one() && saved && !st.tripFix) {
      let at = st.undo.length - 1;
      while (at >= 0 && st.undo[at].how === "you") at--;
      const u = st.undo[at], b = u && u.zoneIn && isTown(u.zoneIn) && st.here && st.here.area === u.zoneIn ? (u.ids || []).map((id) => byId[id]).find((j) => j && j.type === "kill" && j.boss && st.done[j.id] === "passed" && !hasEnter(j, u.zoneIn)) : null;
      if (b) { st.undo.splice(at, 1); tripBack(u); hold(b, "town trip taken back"); }
    }
    if (!st.mechFix) { st.mechFix = 1; if (saved && byId["a3.waterways.mechanism"] && isDone(byId["a3.waterways.levers"]) && !isDone(byId["a3.waterways.mechanism"])) { st.done["a3.waterways.mechanism"] = st.done["a3.waterways.levers"]; changed = true; } }
    if (one() && saved && (st.tripFix || 0) < 2 && isDone(byId["a1.manor.candlemass"] || {})) ["a1.village.tools", "a1.village.smith-chest", "a1.town.renly-tools", "a1.town.renly-rune"].forEach((id) => { if (byId[id] && !isDone(byId[id])) { st.done[id] = "you"; if (st.reopened) delete st.reopened[id]; changed = true; } });
    if (one() && !st.relicFrom) {
      st.relicFrom = 1; changed = true;
      if (saved && st.done[ALTAR] === "you" && st.done["a2.bonepits.sun-relic"] === "you" && st.done["a2.keth.kabala-relic"] === "you") { st.relic = { "a2.keth.kabala-relic": 1 }; relicMiss("a2.bonepits.sun-relic", "the altar asked for another"); }
      else if (saved) Object.keys(RELICS).forEach((id) => { if (st.done[id] === "passed") st.done[id] = "you"; });
    }
    stopsMore();
    if (one() && (st.stopFrom || 0) < 2) {
      const was = st.stopFrom, cur = curIdx(); st.stopFrom = 2; changed = true;
      if (saved) Object.keys(STOPS).forEach((id) => { const j = byId[id]; if (j && (!was || !ORBS.includes(id)) && (st.done[id] === "passed" || (isOpt(j) && !st.done[id] && j._i < cur))) st.done[id] = "you"; });
      if (saved && was && st.miss && st.miss["a3.marsh.orok"]) { delete st.miss["a3.marsh.orok"]; st.done["a3.marsh.orok"] = "you"; try { post({ type: "g2log", text: "Guide3 stop: a3.marsh.orok marked done, he opened it" }); } catch (e) {  } }
    }
    jobs.forEach((j) => (j.done || []).forEach((d) => { if (d.on === "bar" && !isDone(j) && jobs.some((k) => k.boss === d.boss && k.zone === j.zone && isDone(k))) { st.done[j.id] = "passed"; changed = true; } }));
    Object.keys(st.actLeft || {}).forEach((a) => { if (one() && +a === st.campAct && lastTown[a] && curIdx() < lastTown[a]._i) { delete st.actLeft[a]; changed = true; } });
    if ((st.tripFix || 0) < 2) { st.tripFix = 2; changed = true; }
    if (one() && !st.one) {
      st.one = 1; changed = true;
      const N = (route && route.jobsNormal) || [], at = {};
      N.forEach((x, i) => { at[x.id] = i; });
      const f = firmIdx();
      if (saved && f >= 0 && N.length) {
        let nf = -1;
        N.forEach((x, i) => { const d = st.done[x.id]; if (d && d !== "you" && d !== "dot" && d !== "far" && !isOpt(x)) nf = i; });
        const open = jobs.filter((x) => x._i < f && x.act === jobs[f].act && isStep(x) && !isDone(x) && !isStart(x) && at[x.id] > nf);
        open.forEach((x) => reopen(x.id));
        if (open.length) { try { post({ type: "g2log", text: "Guide3 one guide: still to do from Normal's order: " + open.map((x) => x.id).join(", ") }); } catch (e) {  } }
      }
    }
    sync();
    const g = {
      g3: true, goOpt, skipOpt, jumpTo, syncTo, catchMiss, bossBar, bossAlive, nameScore, countOf, adopt, state: st, opts: o, answer: () => null, reach: () => true, optLines, togglePick, picked, pieces, group, dotBack, many, placesOf, placeDone, quest, bannerFits, bannerOpen,
      isOpt, isStep, sideLine: () => false, modeWhy: () => "", moment: () => false, auto, zoneIn, rawIn, barUp, reward, points, speech, passive, bossOf,
      death, done, tick, undo, hide, view, list, setOpts, dotSteps, dotTick, talkNear, wheel, caravan, takeFlash, takeChanged, tipSeen, segEnd, shownEnd: segEnd, segStartOf,
      chainOf: () => null, jobs, byId, isTown, missed, actOf, missedRewards, takeLeave, leaving, rewardStep,
    };
    Object.assign(g, { __x: true, baseView: view, zoneJobs: () => [], order: () => null, bossHeard: () => null, bossNow: () => null });
    return g;
  }

  const rewardText = (s) => String(s || "").toLowerCase().replace(/[^a-z0-9% ]/g, " ").replace(/\s+/g, " ").trim();
  function rewardProven(j, doneState, hist, jobs, extra) {
    if (doneState && doneState !== "passed") return true;
    const ds = (j.done || []).filter((d) => d.on === "reward" || d.on === "points");
    if (!ds.length) return false;
    if (!hist || !hist.loaded) return true;
    return ds.some((d) => {
      if (d.on === "points") {
        const n = d.n || 0, got = (hist.points || []).filter((x) => !n || x === n).length;
        let ord = 0;
        for (const x of jobs || []) { if ((x.done || []).some((y) => y.on === "points" && (y.n || 0) === n)) ord++; if (x.id === j.id) break; }
        return ord > 0 && got >= ord;
      }
      const want = rewardText(d.has);
      if (want.length >= 4 && (hist.rewards || []).some((r) => r.indexOf(want) >= 0)) return true;
      return !!(extra && extra(j, d));
    });
  }

  const api = { make, rewardProven, rewardText };
  if (typeof module !== "undefined" && module.exports) module.exports = api;
  else {
    root.fmGuide3Core = api;
    if (root.fmGuide2Core) { const old = root.fmGuide2Core.make; root.fmGuide2Core.make = (route, saved, opts) => (route && route.g3 ? make(route, saved, opts) : old(route, saved, opts)); }
  }
})(typeof window !== "undefined" ? window : globalThis);

const G2 = {
  g: null, who: null, route: null, cardScale: 1, flash: null, flashUntil: 0, keys: {}, rebinding: null, saveTimer: 0, last: "",
  opts: (() => { let o; try { o = Object.assign({ route: "regular", extras: true, tips: true, size: "detailed", asked: false, expert: false, see: 4 }, JSON.parse(localStorage.getItem("g2Opts") || "{}")); } catch (e) { o = { route: "regular", extras: true, tips: true, size: "detailed", asked: false, expert: false, see: 4 }; } o.build = false; return g2Mode(o); })(),
};
function g2Off(m) { return m === "beginner"; }
const G2_MODES = [["beginner", "Normal", "Not ready yet"], ["speedrun", "Speedrun", "Act 1 to the end of Act 4"]];
function g2Mode(o, m) {
  if (!o.g3) { o.g3 = true; if (!m && !o.mode) o.mode = "beginner"; }
  if (m) o.mode = m;
  if (!o.mode) o.mode = "beginner";
  if (o.mode !== "beginner" && o.mode !== "speedrun") o.mode = "speedrun";
  if (g2Off(o.mode)) o.mode = "speedrun";
  o.expert = o.mode !== "beginner";
  o.route = o.mode === "speedrun" ? "speedrun" : "regular";
  o.extras = o.mode !== "speedrun";
  o.tips = o.mode === "beginner";
  return o;
}
function g2SyncBuild() {
  const b = typeof g2bKey === "function" ? (() => { try { return !!g2bKey(); } catch (e) { return false; } })() : false;
  G2.opts.build = b;
  if (G2.g && G2.g.opts.build !== b) G2.g.setOpts({ build: b });
}
function g2Later(j) { return !!j && !G2.opts.expert && j.type === "use" && /^Right-click the (Uncut (Skill|Support|Spirit) Gem|\w+ Skull, then the gem)$/.test(j.text || "") && !(G2.g && G2.g.moment(j)); }
function g2Clicks(j) {
  if (j && G2.g && g2Later(j)) return [];
  if (!j || !G2.g || !G2.g.moment(j)) return [];
  if (j.build && j.build.kind === "support") {
    let n = "";
    try { n = typeof g2bGemName === "function" ? g2bGemName(j) || "" : ""; } catch (e) { n = ""; }
    const at = n.indexOf(" > ");
    return at > 0 ? ["Engrave " + n.slice(0, at) + " (search All Gems)", "Attach " + n.slice(0, at) + " to " + n.slice(at + 3)] : ["Engrave a Support gem", "Attach it to a skill"];
  }
  return typeof g2bClickWords === "function" ? g2bClickWords(j) : (j.clicks || []).slice(0, 3);
}
function g2ClickLines(j) { return g2Clicks(j); }
const G2_SUPPORT_SLOTS = 2;
function g2UseGem(j) {
  const kind = (j && j.build && j.build.kind) || "skill";
  let n = "";
  try { n = typeof g2bGemName === "function" ? g2bGemName(j) || "" : ""; } catch (e) { n = ""; }
  const at = n.indexOf(" > ");
  if (kind === "support") return at > 0 ? "Engrave " + n.slice(0, at) + " · Attach it to " + n.slice(at + 3) : "Engrave a Support gem · Attach it to " + g2FreeSkill(j);
  const skull = (/^Right-click the (\w+ Skull), then the gem$/.exec(j && j.text || "") || [])[1];
  const wait = !n && typeof g2bWaitPick === "function" ? g2bWaitPick(kind) : null;
  if (wait) {
    try { const bx = g2bBx(); if (!bx.wait || bx.wait.name !== wait.name) { bx.wait = { name: wait.name, from: wait.from, kind }; } } catch (e) {  }
    return skull ? "Right-click the " + skull : (j && j.text) || "";
  }
  if (kind === "spirit") return (skull ? "Right-click the " + skull + " · " : "") + "Engrave " + (n || "a Spirit gem") + " · Press G, switch it on";
  return "Engrave " + (n || "a Skill gem") + " · Put it on your skill bar";
}
function g2FreeSkill(j) {
  try {
    if (typeof g2bKey !== "function" || !g2bKey() || typeof g2bSkills !== "function" || typeof g2bBx !== "function") return "a skill";
    const skills = (g2bSkills() || []).filter((k) => !G2B_SPIRIT.has(k.name)), got = g2bBx().got || {}, used = {}, done = G2.g.state.done || {};
    const of = typeof g2bChains === "function" ? g2bChains().of : {};
    const next = () => { const k = skills.find((x) => (used[x.name] || 0) < G2_SUPPORT_SLOTS); return k ? k.name : ""; };
    const mine = j ? of[j.id] || j.id : "", seen = {};
    G2.g.jobs.forEach((x) => {
      const c = of[x.id] || x.id;
      if (c === mine || seen[c] || !done[x.id] || !x.build || x.build.kind !== "support") return;
      seen[c] = 1;
      const v = String(got[c] || ""), at = v.indexOf(" > "), to = at > 0 ? v.slice(at + 3) : next();
      if (to) used[to] = (used[to] || 0) + 1;
    });
    return next() || "a skill";
  } catch (e) { return "a skill"; }
}
function g2Auto(j) { return !!G2.g && G2.g.auto(j); }
const G2_FLASKS = [[4, "Medium"], [10, "Greater"], [16, "Grand"], [23, "Giant"], [30, "Colossal"]];
function g2FlaskLevel(level, live) {
  if (!G2.g || !(level > 0)) return;
  const st = G2.g.state, fx = st.fx && typeof st.fx === "object" ? st.fx : (st.fx = { lvl: 0 });
  const was = fx.lvl || 0;
  if (level <= was) return;
  fx.lvl = level;
  if (live && was > 0) { const t = G2_FLASKS.filter((x) => x[0] > was && x[0] <= level).pop(); if (t) { fx.tier = t[1]; fx.at = t[0]; fx.stage = "now"; delete fx.town; } }
  g2Keep();
}
function g2FlaskZone(area) {
  const fx = G2.g && G2.g.state.fx;
  if (!fx || !fx.stage) return;
  const town = G2.g.isTown(area);
  if (fx.stage === "now" && town) { fx.stage = "town"; fx.town = area; }
  else if (fx.stage === "town" && area !== fx.town) { delete fx.stage; delete fx.town; }
  g2Keep();
}
function g2FlaskDone() { const fx = G2.g && G2.g.state.fx; if (fx) { delete fx.stage; delete fx.town; g2Keep(); } }
function g2FlaskLine() {
  const fx = G2.g && G2.g.state.fx;
  if (!fx || !fx.stage) return "";
  const vend = { 1: "Una", 2: "Zarka", 3: "Servi", 4: "Rog" }[(/^G(\d)_town$/.exec(fx.town || "") || [])[1]];
  return fx.stage === "town" ? (vend ? vend + ": Buy a " : "Buy a ") + fx.tier + " Life Flask" : "";
}
function g2PassiveInfo(v) {
  try {
    if (!v || G2PLUS.tree) return null;
    if (v.cur && v.cur.build && v.cur.build.kind === "passive" && v.cur.type !== "kill") return null;
    const n = g2PlusCount(g2Unspent());
    if (!(n > 0)) return null;
    let pick = typeof g2bPassiveNow === "function" && typeof g2bKey === "function" && (g2bKey() || g2bFollows()) ? g2bPassiveNow(n) || "" : "";
    if (/^Follow your build/.test(pick)) pick = "";
    return { n, pick };
  } catch (e) { return null; }
}
const G2PLUS = { on: null, digit: 0, want: false, tree: false, loose: false };
function g2PlusCount(n) {
  const want = n > 0;
  if (want !== G2PLUS.want) { G2PLUS.want = want; post({ type: "g2pluswant", on: want }); if (!want) { G2PLUS.on = null; G2PLUS.digit = 0; } }
  if (!want || G2PLUS.on !== true) return 0;
  return G2PLUS.digit === 1 || G2PLUS.digit === 2 ? G2PLUS.digit : n;
}
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => {
  const m = e.data;
  if (m && m.type === "g2aside") {
    const open = (m.panels || []).includes("open_passive_skills_panel");
    if (open !== G2PLUS.tree) { G2PLUS.tree = open; if (open) G2PLUS.was = g2Unspent(); else if (g2Unspent() > (G2PLUS.was || 0)) G2PLUS.loose = true; G2.last = "?"; try { g2SendBadge(); g3SendWarn(); } catch (err) {  } }
    return;
  }
  if (m && m.type === "g2plus" && (!m.on || m.digit === 1 || m.digit === 2)) G2PLUS.loose = false;
  if (!m || m.type !== "g2plus" || (G2PLUS.on === m.on && G2PLUS.digit === m.digit)) return;
  G2PLUS.on = m.on; G2PLUS.digit = m.digit || 0;
  post({ type: "g2log", text: "Skill points: the log says " + g2Unspent() + ", the game's + button " + (m.on ? "is there" + (m.digit === 1 || m.digit === 2 ? " with " + m.digit : "") : "isn't") });
  G2.last = "?"; try { g2SendBadge(); g3SendWarn(); } catch (err) {  }
});
function g2Unspent() { try { const p = typeof g2bUnspent === "function" ? g2bUnspent() : null; return p && p.n > 0 ? p.n : 0; } catch (e) { return 0; } }
function g2PassiveNudge(v) {
  try {
    if (G2.opts.expert || !v || v.fight || typeof g2bUnspent !== "function") return "";
    if (v.cur && v.cur.build && v.cur.build.kind === "passive" && v.cur.type !== "kill") return "";
    const p = g2bUnspent();
    if (!p || !(p.n > 0)) return "";
    const exact = typeof g2bPassiveNow === "function" && typeof g2bKey === "function" && g2bKey() ? g2bPassiveNow(p.n) : "";
    const pob = typeof g2bPobAttr === "function" ? g2bPobAttr() : null;
    return "Spend your passive point" + (p.n > 1 ? "s (" + p.n + ")" : "") + (exact ? ": " + exact : "") + (pob && !/Attribute/.test(exact) ? " · On an Attribute pick " + pob[0][0] : "");
  } catch (e) { return ""; }
}
function g2WelcomeLine(v) {
  if (!v || !v.welcome) return "";
  const lvl = (typeof fmChar2 === "object" && fmChar2 && fmChar2.level) || v.welcome.level || 1;
  if (lvl > 1) return "";
  return "New character · Act " + v.welcome.act + " · " + g2ZoneName(v.welcome.area) + " · Level " + lvl;
}
const g2IsOpt = (j) => !!j && (j.tags || []).includes("optional") && !!G2.opts && (G2.opts.expert === true || !!j.optAll);
const G2_CASTERS = new Set(["Sorceress", "Witch"]);
function g2ArmsFor() {
  try {
    if (typeof g2bKey !== "function" || !g2bKey()) return { out: false, cls: "" };
    const cls = typeof g2bClass === "function" ? g2bClass() : "";
    return { out: G2_CASTERS.has(cls), cls };
  } catch (e) { return { out: false, cls: "" }; }
}
function g2ArmsLine(j, text) {
  if (!j || !j.attack) return text;
  const a = g2ArmsFor();
  return a.out ? text : "Arms";
}
const G2_COLOUR = { go: "#F2C14E", kill: "#FF9F5A", take: "#6FDB8F", use: "#6FDB8F", talk: "#FFFFFF", perm: "#B9A2FF", gem: "#5BB4FF", item: "#6FDB8F", points: "#B9A2FF" };
const G2_CHIP = { perm: "Permanent", gem: "Gem", item: "Quest item", points: "Permanent" };
function g2PermText(j) {
  const lasting = (r) => !!r && (r.kind === "perm" || r.kind === "points") && !!r.text;
  let at = j;
  for (let hop = 0; at && hop < 4; hop++) {
    if (lasting(at.reward)) return at.reward.text;
    const id = at.id;
    at = G2.g.jobs.find((k) => (k.also || []).indexOf(id) >= 0 && (k.tags || []).includes("permanent"));
  }
  return j.reward && j.reward.text ? j.reward.text : "A lasting bonus";
}
function g2RewardText(j) {
  const r = j && j.reward, plain = (r && r.text) || "";
  try {
    if (!r || r.kind !== "gem" || !j.build || typeof g2bGemName !== "function") return plain;
    const n = g2bGemName(j), at = n ? n.indexOf(" > ") : -1;
    return n ? plain + ": " + (at > 0 ? n.slice(0, at) + ", in " + n.slice(at + 3) : n) : plain;
  } catch (e) { return plain; }
}
function g2GemChip(j) {
  const r = j && j.reward;
  if (!r || r.kind !== "gem") return null;
  try {
    const n = j.build && typeof g2bGemName === "function" ? g2bGemName(j) : "", at = n ? n.indexOf(" > ") : -1;
    if (!n) return { text: r.text || "", skill: "" };
    return at > 0 ? { text: n.slice(0, at), skill: n.slice(at + 3) } : { text: n, skill: "" };
  } catch (e) { return { text: r.text || "", skill: "" }; }
}
function g2PointNode(p) {
  const node = String((p && p.pick) || "").replace(/^Take (an )?/, "").replace(/^Attribute: /, "Attribute: ");
  if (!node || !G2.opts || G2.opts.mode !== "beginner") return node;
  const attr = /^Attribute: (.+)$/.exec(node);
  if (attr) return "press P, click the Attribute node by your path, pick " + attr[1];
  return "press P, search " + node + ", click the lit node by your path";
}
function g2PointsWords(p) {
  if (!p) return "";
  const node = g2PointNode(p);
  return "+" + p.n + (p.n > 1 ? " Skill Points" : " Skill Point") + (node ? ": " + node : "");
}
const G2_GEMCOL = { skill: "#6EC8FF", support: "#C39BFF", spirit: "#4FD8C4" };
function g2GemLine(j) {
  const r = j && j.reward;
  if (!r || r.kind !== "gem") return null;
  const kind = (j.build && j.build.kind) || (/Support/i.test(r.text || "") ? "support" : /Spirit/i.test(r.text || "") ? "spirit" : "skill");
  const type = kind.charAt(0).toUpperCase() + kind.slice(1) + " Gem", gc = g2GemChip(j);
  const named = gc && gc.text && gc.text !== (r.text || "");
  return { kind, colour: G2_GEMCOL[kind] || G2_GEMCOL.skill, text: named ? type + ": " + gc.text + (gc.skill ? " → " + gc.skill : "") : type };
}
function g2OptLines() {
  try {
    if (!G2.g || typeof G2.g.optLines !== "function") return [];
    return G2.g.optLines().filter((x) => !x.picked && !(x.job && x.job.attack && g2ArmsFor().out)).map((x) => (x.job && x.job.attack ? Object.assign({}, x, { text: g2ArmsLine(x.job, x.text) }) : x));
  } catch (e) { return []; }
}
function g2RowTag(j) {
  const tags = j.tags || [];
  if (tags.includes("permanent")) return "Permanent: " + g2PermText(j);
  if (tags.includes("required")) return "Required";
  if (g2IsOpt(j)) return "Optional";
  return "";
}
function g2Poe2() { return guide.game === "poe2"; }
function g2ClassGem() {
  try { const s = typeof g2bSkills === "function" ? g2bSkills() : null; return s && s.length && s[0].name ? s[0].name : ""; } catch (e) { return ""; }
}
function g2Words(j) {
  const w = g2WordsBase(j), c = j && G2.g && G2.g.countOf ? G2.g.countOf(j) : null;
  if (!c || !w) return w;
  const at = G2.g.placesOf ? G2.g.placesOf(j.id).length : 0;
  if (at && at < c.of) return w + " (" + (c.of - at) + " Left)";
  return w.replace(/\b(the )\d+ (?=[A-Z])/i, "$1").replace(/\bthree (?=[A-Z])/, "") + " (" + c.of + ")";
}
function g2WordsBase(j) {
  if (j && j.expertText && G2.opts && G2.opts.expert === true) {
    let gem = "";
    try { const b = typeof g2BuildLine === "function" ? g2BuildLine(j) : ""; gem = (/ into (.+)$/.exec(b || "") || [])[1] || ""; } catch (e) { gem = ""; }
    const t = (G2.opts.route === "speedrun" && j.speedText) || j.expertText;
    return t + (gem ? ", " + gem : "");
  }
  if (j && j.beginText && G2.opts && G2.opts.expert !== true) return j.beginText;
  if (j && j.id === "a1.riverbank.class-gem" && g2ClassGem()) return "Right-click the " + g2ClassGem() + " gem to equip it";
  if (j && j.id === "a1.riverbank.class-gem-bar" && g2ClassGem()) return "Click a skill bar slot, then " + g2ClassGem();
  if (j && j.newOnly && typeof g2bNewWords === "function") return g2bNewWords(j);
  if (g2Later(j)) return g2UseGem(j);
  if (j && (G2.opts.tips || (G2.g && G2.g.moment(j))) && j.type === "use" && /^Right-click the Uncut (Skill|Spirit) Gem$/.test(j.text || "")) return j.text + " in your bag";
  return j ? j.text : "";
}
function g2HideMark(name, m) {
  if (!g2Poe2()) return false;
  if (m && m.sure === false && G2.opts && G2.opts.hideUnsure === true) return true;
  const s = String(name || "").trim();
  if (/^(side: |quest: )?runic seal( [0-9]+)?$/i.test(s)) return true;
  const low = g2MarkLow(s).replace(/ \d+$/, "");
  if (!!G2.g && G2.g.jobs.some((j) => j.nomark && j.boss && j.boss.toLowerCase() === low)) return true;
  if ((/^side: /i.test(s) || (m && m.was === "side")) && G2.g && !g2UsedMarks().has(low)) return true;
  if (/[A-Za-z0-9]_[A-Za-z0-9]/.test(s) && !(G2.g && g2UsedMarks().has(low))) return true;
  const all = arguments[2];
  if (m && all && G2.g && g2NpcAtLandmark(m, { marks: all })) {
    const here = G2.g.state.here && G2.g.state.here.area;
    if (!G2.g.jobs.some((j) => j.zone === here && [j.mark].concat(j.via || []).some((x) => x && g2MarkLow(x).replace(/ \d+$/, "") === low))) return true;
  }
  return false;
}
function g2NpcAtLandmark(m, d) {
  if (!g2Poe2() || !d) return false;
  const all = d.marks || [], o = all.find((k) => k.n === m.n);
  if (!o || !(o.was === "npc" || /^npc: /i.test(String(o.name || "")))) return false;
  return all.some((k) => k !== o && (k.was === "side" || /^(quest|side): /i.test(String(k.name || ""))) && !g2HideMark(k.name, k, all) && Math.hypot(k.x - o.x, k.y - o.y) <= 110);
}
function g2UsedMarks() {
  if (G2.usedMarks && G2.usedMarksFor === G2.g) return G2.usedMarks;
  const out = new Set();
  (G2.g ? G2.g.jobs : []).forEach((j) => [j.mark].concat(j.via || []).forEach((m) => { if (m) out.add(g2MarkLow(m).replace(/ \d+$/, "")); }));
  G2.usedMarks = out; G2.usedMarksFor = G2.g;
  return out;
}
function g2Tour(list, from) {
  if (!from || list.length < 2) return list.slice();
  const left = list.slice(), out = [];
  let at = from;
  while (left.length) {
    let b = 0;
    left.forEach((k, i) => { if (Math.hypot(k.x - at.x, k.y - at.y) < Math.hypot(left[b].x - at.x, left[b].y - at.y)) b = i; });
    at = left.splice(b, 1)[0]; out.push(at);
  }
  return out;
}
const G2_LABEL = { "side: refined arms": "Arms", "refined arms": "Arms", "side: arms": "Arms", "obelisk of rust": "Obelisk", "quest: obelisk of rust": "Obelisk", "side: switch": "Lever", "switch": "Lever", "quest: canal lever": "Plate", "canal lever": "Plate" };
function g2Plain(words) {
  if (!g2Poe2()) return words;
  const s = String(words || "").replace(/ \d+$/, "");
  return G2_LABEL[s.toLowerCase()] || fmShortName(s);
}
function g2ChipName(name) { return g2Plain(fmQuestName(name) || name); }
function g2LevelLine(v) {
  const mine = (typeof fmChar2 === "object" && fmChar2 && fmChar2.level) || 0, zone = v.level || 0;
  if (!mine || !zone || !v.here || G2.g.isTown(v.here)) return { text: "", warn: false };
  const lc = v.cur;
  if (v.mode === "portal" || v.mode === "back" || (lc && lc.type === "go" && /^(waypoint|portal)$/.test(lc.by || ""))) return { text: "", warn: false };
  if (G2.opts.mode === "speedrun") {
    const target = G2.g.jobs.reduce((m, j) => ((j.type === "go" ? j.to : j.zone) === v.here && j.speedLevel > m ? j.speedLevel : m), 0);
    if (target && mine < target) return { text: "Be level " + target + " here, you're " + mine, warn: true };
  }
  const w = g2UnderLevel(zone, mine, g2BossZone(v.here), G2.opts.mode);
  return w ? { text: w, warn: true } : { text: "", warn: false };
}
function g2UnderLevel(zone, mine, boss, mode) {
  const gap = zone - mine, safe = 3 + Math.floor(mine / 16);
  if (!(gap > 1)) return "";
  if (mode !== "speedrun" && boss && gap >= safe - 1) return "You're " + gap + " levels under. Kill a few packs first";
  if (gap > safe) return "You're " + gap + " levels under. Less XP here";
  return "";
}
function g2BossZone(area) { return !!G2.g && G2.g.jobs.some((j) => j.zone === area && j.type === "kill" && !!j.boss && !(j.tags || []).includes("optional")); }
function g2MarksToCome() {
  const by = {};
  G2.g.jobs.forEach((j) => { if (j.type !== "go" && !j.mark && !G2.g.isTown(j.zone)) by[j.act] = (by[j.act] || 0) + 1; });
  return Object.keys(by).sort().map((a) => (a > 4 ? "Interludes " : "Act " + a + " ") + by[a]).join(" · ");
}
function g2Newer(a, b) {
  const p = (s) => String(s || "").split(/[^0-9]+/).filter(Boolean).map(Number);
  const x = p(a), y = p(b);
  for (let i = 0; i < Math.max(x.length, y.length); i++) { if ((x[i] || 0) !== (y[i] || 0)) return (x[i] || 0) > (y[i] || 0); }
  return false;
}
const G2_BRAIN = 1;
let g2GuideN = 0;
function g2TakeGuide(m) {
  if (!window.fmRoute3 || !window.bosses2 || !G2.route) { setTimeout(() => g2TakeGuide(m), 1000); return; }
  const was = [window.fmRoute3, window.bosses2, window.fmBossCard, window.fmBossFacts, G2.route, G2.g];
  const say = (t) => post({ type: "g2log", text: "Master guide " + m.n + ": " + t });
  try {
    const now = Math.max(g2GuideN, +was[0].n || 0), x = m.guide || {}, r = x.route;
    if (m.n <= now) { if (m.n !== g2GuideN) say("not needed, this copy has " + now); return; }
    if (!(x.needs <= G2_BRAIN)) { say("needs a newer First Mate"); return; }
    const ids = r && r.g3 && Array.isArray(r.jobs) ? r.jobs.map((j) => j && j.id) : [];
    if (ids.length < 100 || !r.names || !Array.isArray(r.towns) || ids.some((i) => typeof i !== "string" || !i) || new Set(ids).size !== ids.length || !Array.isArray(x.bosses) || !x.card || !x.facts) { say("not used, not whole"); return; }
    const keep = G2.g ? JSON.parse(JSON.stringify(G2.g.state)) : null;
    fmGuide2Core.make(r, keep ? JSON.parse(JSON.stringify(keep)) : null, G2.opts).view();
    window.fmRoute3 = r; window.bosses2 = x.bosses; window.fmBossCard = x.card; window.fmBossFacts = x.facts;
    G2.route = r;
    if (keep) { G2.g = fmGuide2Core.make(r, keep, G2.opts); G2.last = "?"; g2Redraw(); }
    else if (g2Poe2()) { guideUseRoute(); g2Use(false); g2Redraw(); }
    g2GuideN = m.n;
    say("in use, " + ids.length + " steps, no restart");
  } catch (e) {
    [window.fmRoute3, window.bosses2, window.fmBossCard, window.fmBossFacts, G2.route, G2.g] = was;
    say("not used, " + e.message);
    try { G2.last = "?"; g2Redraw(); } catch (err) {  }
  }
}
function g2On() { return g2Poe2() && guide.on && !!G2.g; }
G2.closed = {};
function g2AnyClosed() { return g2Poe2() && (!!G2.closed.card || !!G2.closed.plan || !!G2.closed.clock || !!G2.closed.badge || !!G2.closed.warn || !!G2.closed.race); }
function g2Hidden() { return g2On() && !!G2.g.state.hidden; }
function g2LogEvent(m) {
  g2LastLoad();
  let did = null, quiet = false;
  if (m.kind === "reward") did = G2.g.reward(m.text);
  else if (m.kind === "points") { did = G2.g.points(m.n); g2bPoints(m.n); }
  else if (m.kind === "wspoints") quiet = false;
  else if (m.kind === "speech") did = G2.g.speech(m.who, m.text);
  else if (m.kind === "death") { G2.g.death(); g2bDeath(); }
  else if (m.kind === "passive") { g2bPassive(m); did = G2.g.passive(m.id); }
  else if (m.kind === "unpassive") g2bUnpassive(m);
  else if (m.kind === "map") { G2.mapAt = Date.now(); quiet = true; }
  else if (m.kind === "load" || m.kind === "afk" || m.kind === "identified") quiet = true;
  else return;
  try { g2TraceLog(m, did); } catch (err) {  }
  if (quiet) return;
  g2Changed();
}
setInterval(() => { if (G2.g && G2.early && G2.early.length && g2Poe2()) { const list = G2.early.splice(0); post({ type: "g2log", text: "Guide3 catch-up: " + list.length + " log lines read at start" }); list.forEach((x) => { try { g2LogEvent(x); } catch (e) {  } }); } }, 500);
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => { const m = e.data; if (m && m.type === "fmsaid") (G2.said = G2.said || []).push(m); });
setInterval(() => {
  if (!G2.said || !G2.said.length || !G2.g || !g2Poe2() || !G2.g.state.here) return;
  const at = G2.g.state.here, mine = (m) => m.area === at.area && String(m.seed) === String(at.seed);
  if (!G2.said.some(mine)) return;
  const all = G2.said, low = (s) => String(s || "").toLowerCase(), here = at.area, use = G2.g.jobs.filter((j) => j.gate >= 0 && j.zone === here);
  G2.said = all.filter((m) => !mine(m));
  const list = all.filter((m) => mine(m) && use.some((j) => j.done.some((d) => d.on === "speech" && low(d.who) === low(m.who) && low(m.text).includes(low(d.says)))));
  if (!list.length) return;
  post({ type: "g2log", text: "Guide3 gates: " + list.length + " lines said here before the restart read back" });
  list.forEach((m) => { try { g2LogEvent({ type: "fmlog2", kind: "speech", who: m.who, text: m.text }); } catch (err) {  } });
}, 500);
function g2RaceOn() { try { return localStorage.getItem("fmRaceBar") !== "off"; } catch (e) { return true; } }
function g2RaceSet(on) { try { localStorage.setItem("fmRaceBar", on ? "on" : "off"); } catch (e) {  } G3RACE.sent = "?"; g3SendRace(); }
function g2Gone(which) { return g2Poe2() && (!G2.opts.asked || g2Hidden() || !!G2.closed[which] || (which === "race" && !g2RaceOn())); }
function g2HideKey(by) {
  if (!g2On()) return;
  const show = g2Hidden() || g2AnyClosed();
  G2.closed = {};
  G2.g.hide(!show);
  try { g2TraceLog({ kind: "hide", text: (show ? "shown" : "hidden") + " by the " + (by === "key" ? "Hide key" : "window button") }, null); } catch (e) {  }
  G2.last = "?";
  g2Changed();
}
function g2Close(g, cx, cy) { if (g2Bare()) return; g.save(); g.strokeStyle = G2F.muted; g.lineWidth = 1.7; g.lineCap = "round"; g.beginPath(); g.moveTo(cx - 4.5, cy - 4.5); g.lineTo(cx + 4.5, cy + 4.5); g.moveTo(cx + 4.5, cy - 4.5); g.lineTo(cx - 4.5, cy + 4.5); g.stroke(); g.restore(); }
function g2Name() { return guide.char2 === undefined || guide.char2 === null || guide.char2 === "" ? "_new" : String(guide.char2); }
function g2ZoneName(area) {
  const R = G2.route || {}, n = R.names && (R.names[area] || R.names[(R.alias || {})[area]]);
  if (n) return n;
  if (/^Sanctum_/.test(area || "")) return "Trial of the Sekhemas";
  if (!area) return "";
  if (/^Hideout/i.test(area)) return "Hideout";
  if (/^[A-Za-z]\d+(_|$)/.test(area)) return "";
  return area.replace(/_/g, " ").replace(/([a-z])([A-Z])/g, "$1 $2").replace(/\s+/g, " ").trim();
}
function g2KeepOpts() { try { localStorage.setItem("g2Opts", JSON.stringify(G2.opts)); } catch (e) {  } }

function g2Use(fresh) {
  if (!G2.route) return;
  if (!fresh && G2.heldFor && G2.g && G2.heldFor === G2.who && G2.heldName === undefined) G2.heldName = g2Name();
  if (!fresh && G2.heldFor && G2.g && g2Name() === G2.heldName) return;
  G2.heldFor = null; G2.heldName = undefined;
  const who = g2Name();
  if (G2.g && G2.who === who && !fresh) return;
  let saved = null;
  if (!fresh) { try { saved = JSON.parse(localStorage.getItem("g2:" + who) || "null"); } catch (e) { saved = null; } }
  if (!fresh && !saved && who.charAt(0) !== "_") {
    try {
      const lvl = (typeof fmChar2 === "object" && fmChar2 && fmChar2.level) || 0;
      const keys = Object.keys(localStorage).filter((k) => /^g2:.+\*$/.test(k) && (parseInt(localStorage.getItem("g2lvl:" + k.slice(3)) || "0", 10) || 0) <= lvl && lvl > 1);
      if (keys.length === 1) {
        saved = JSON.parse(localStorage.getItem(keys[0]) || "null");
        localStorage.removeItem(keys[0]); localStorage.removeItem("g2lvl:" + keys[0].slice(3));
      }
    } catch (e) { saved = null; }
  }
  if (!fresh && G2.g && who.charAt(0) !== "_" && (G2.who === "_new" || (!saved && G2.who.charAt(0) === "_"))) {
    G2.who = who;
    try { localStorage.removeItem("g2:_new"); localStorage.removeItem("g2:_unknown"); } catch (e) {  }
    g2Keep();
    return;
  }
  if (!fresh && G2.unsure && G2.g && G2.unsure.who === G2.who) {
    try { localStorage.setItem("g2:" + G2.who, G2.unsure.state); post({ type: "g2save", name: G2.who, state: JSON.parse(G2.unsure.state) }); } catch (e) {  }
  }
  G2.unsure = null;
  G2.who = who;
  const fixed = g2RepairUndo1(saved);
  G2.g = fmGuide2Core.make(G2.route, saved, G2.opts);
  if (fixed) g2Keep();
  if (!saved && !fresh) post({ type: "g2load", name: who });
  if (fresh) g2Keep();
}
function g2RepairUndo1(st) {
  try {
    if (!st || typeof st !== "object" || !st.done || (st.fix && st.fix.undo1) || !G2.route) return false;
    const J = G2.route.jobs, at = (id) => J.findIndex((j) => j.id === id), rv = at("a1.redvale.go");
    if (rv < 0 || !st.done["a1.redvale.go"] || st.done["a1.redvale.rustking"]) return false;
    if (!((st.seg || 0) < rv || st.done["a1.town.go-2"])) return false;
    J.forEach((j, i) => { if (i > rv) delete st.done[j.id]; });
    ["a1.grelwood.brambleghast", "a1.grelwood.brambleghast-cut"].forEach((id) => delete st.done[id]);
    ["a1.grimtangle.go", "a1.grelwood.go-wp", "a1.redvale.go"].forEach((id) => { if (!st.done[id] || st.done[id] === "passed") st.done[id] = "log"; });
    const gone = (id) => !st.done[id];
    st.undo = (Array.isArray(st.undo) ? st.undo : []).filter((u) => u && Array.isArray(u.ids) && !u.ids.some(gone));
    st.undo.push({ ids: ["a1.grimtangle.go", "a1.grelwood.go-wp", "a1.redvale.go"], seg: at("a1.grelwood.go"), how: "log", move: true });
    st.seg = rv;
    st.portal = null; delete st.ask; delete st.pick; st.spoke = {}; st.due = {}; st.died = false;
    if (st.bx && typeof st.bx === "object") {
      ["a1.grelwood.brambleghast", "a1.grelwood.areagne"].forEach((id) => { if (st.bx.got) delete st.bx.got[id]; });
      if (st.bx.grant) delete st.bx.grant["a1.grelwood.brambleghast"];
    }
    st.fix = Object.assign({}, st.fix || {}, { undo1: 1 });
    return true;
  } catch (e) { return false; }
}
function g2Keep() {
  if (!G2.g) return;
  try { localStorage.setItem("g2:" + G2.who, JSON.stringify(G2.g.state)); } catch (e) {  }
  clearTimeout(G2.saveTimer);
  G2.saveTimer = setTimeout(() => { if (G2.g) post({ type: "g2save", name: G2.who, state: G2.g.state }); }, 1500);
}
const g2Tracing = () => !!(window.fmDev || window.fmPlay);
function g2Trace() {
  if (!g2Tracing() || !G2.g) return;
  const st = G2.g.state, v = G2.g.view(), was = G2.traceWas || { done: {}, cur: "", here: "" };
  const at = st.here ? st.here.area + "|" + st.here.seed : "", cur = v.mode + ":" + (v.cur ? v.cur.id : v.to || "");
  const out = [];
  if (!G2.traceWas) {
    out.push({ ev: "load", done: Object.keys(st.done).length });
    Object.keys(st.done).forEach((id) => { was.done[id] = st.done[id]; });
  }
  Object.keys(st.done).forEach((id) => { if (!was.done[id]) out.push({ ev: "tick", id, how: st.done[id], text: (G2.g.byId[id] || {}).text || "" }); });
  Object.keys(was.done).forEach((id) => { if (!st.done[id]) out.push({ ev: "untick", id, text: (G2.g.byId[id] || {}).text || "" }); });
  if (at !== was.here) {
    const secs = G2.mapAt ? Math.round((Date.now() - G2.mapAt) / 100) / 10 : null;
    G2.mapAt = 0;
    out.push({ ev: "zone", area: st.here ? st.here.area : "", seed: st.here ? st.here.seed : "", level: st.here ? st.here.level : 0, mapOpenedSecondsBefore: secs !== null && secs <= 120 ? secs : null, by: G2.zoneBy || "" });
  }
  if (cur !== was.cur) out.push({ ev: "step", mode: v.mode, id: v.cur ? v.cur.id : "", text: v.cur ? v.cur.text : v.mode === "portal" || v.mode === "back" ? v.mode + " " + (v.to || "") : v.mode, mark: v.mark || "", noMark: G2.noMark === (v.cur ? v.cur.id : null) });
  G2.traceWas = { done: Object.assign({}, st.done), cur, here: at };
  if (!out.length) return;
  const ts = new Date().toISOString();
  out.forEach((o) => post({ type: "g2trace", line: Object.assign({ ts, who: G2.who, zone: st.here ? st.here.area : "", route: (G2.route || {}).version || "" }, o) }));
}
function g2TraceClick(what) {
  if (!g2Tracing() || !G2.g) return;
  const v = G2.g.view();
  try { post({ type: "g2trace", line: { ts: new Date().toISOString(), who: G2.who, ev: "click", what, mode: G2.opts.mode || "", id: v.cur ? v.cur.id : v.mode || "" } }); } catch (e) {  }
}
if (typeof document !== "undefined" && document.addEventListener) document.addEventListener("visibilitychange", () => {
  if (!g2Tracing()) return;
  try { post({ type: "g2trace", line: { ts: new Date().toISOString(), who: G2.who, ev: "app", on: document.visibilityState === "visible" } }); } catch (e) {  }
});
const G2_PEOPLE = new Set(["Una", "Renly", "Finn", "Leitis", "Delwyn", "Mortimer", "Farrow", "Zarka", "Shambrin", "Risu", "Asala", "Balbala", "Servi", "Oswald", "Alva", "Doryani", "Dannig", "Tujen", "Rog", "Gwennen"]);
function g2Person(who) {
  const w = String(who || "");
  if (/[ ,]/.test(w) || G2_PEOPLE.has(w)) return true;
  return G2.g.jobs.some((j) => (j.done || []).some((d) => d.on === "speech" && d.who === w));
}
function g2TraceLog(m, did) {
  if (!g2Tracing() || !G2.g) return;
  const st = G2.g.state, line = { ev: "log", kind: m.kind };
  if (m.kind === "speech") {
    const boss = G2.g.bossOf(m.who);
    if (!boss && !g2Person(m.who)) return;
    line.speaker = String(m.who).slice(0, 60); line.text = String(m.text || "").slice(0, 120);
    if (boss) { line.boss = boss.id; line.bossDone = st.done[boss.id] || ""; }
  } else if (m.kind === "reward") line.text = String(m.text || "").slice(0, 120);
  else if (m.kind === "points" || m.kind === "wspoints" || m.kind === "identified" || m.kind === "level") line.n = m.n;
  else if (m.kind === "passive") { line.id = m.id; line.text = String(m.name || "").slice(0, 80); line.inBuild = g2bInBuild(m.id); }
  else if (m.kind === "unpassive") line.id = m.id || "";
  else if (m.kind === "map") line.text = String(m.act || "").slice(0, 40);
  else if (m.kind === "hide") line.text = String(m.text || "").slice(0, 60);
  else if (m.kind === "load") { line.text = String(m.zone || "").slice(0, 60); line.seconds = m.seconds; }
  else if (m.kind === "afk") line.on = !!m.on;
  if (did && did.id) line.ticked = did.id;
  if (m.kind === "passive" || m.kind === "unpassive" || m.kind === "points" || m.kind === "wspoints" || m.kind === "level") { const p = g2bUnspent(); line.unspent = p.n; line.unspentSure = p.sure; }
  post({ type: "g2trace", line: Object.assign({ ts: new Date().toISOString(), who: G2.who, zone: st.here ? st.here.area : "", route: (G2.route || {}).version || "" }, line) });
}
function g2Changed() {
  if (!G2.g) return;
  try { g2SyncBuild(); } catch (e) {  }
  if (G2.guessCp && G2.g.state.done[G2.guessCp.id]) {
    G2.cpUsed = G2.cpUsed || {};
    (G2.cpUsed[G2.guessCp.at] = G2.cpUsed[G2.guessCp.at] || []).push(G2.guessCp.n);
    G2.guessCp = null;
  }
  try { g2Trace(); } catch (e) {  }
  const f = G2.g.takeFlash();
  if (f) { const ms = 2500; G2.flash = f; G2.flashAt = Date.now(); G2.flashUntil = Date.now() + ms; setTimeout(g2Redraw, ms + 100); }
  if (G2.g.takeChanged()) g2Keep();
  try { g2NoteDone(); } catch (e) {  }
  try { g2bSync(); } catch (e) {  }
  g2Redraw();
}
function g2Redraw() { try { g2LastLoad(); } catch (e) {  } guideRowsKey = ""; if (state.zone) drawZone(); drawGuide(); sendOverlay(); }
function g2TargetFollowsStep() {
  if (!g2On()) return false;
  let id = "";
  try { const v = G2.g.view(); id = (v.cur && v.cur.id) || v.mode || ""; } catch (e) { return false; }
  if (id === G2.planStep) return false;
  const first = G2.planStep === undefined;
  G2.planStep = id;
  if (first) return false;
  state.zmark = null; state.zpickKey = null; state.zsteps = [];
  return true;
}
const g2DrawZoneBase = drawZone;
drawZone = function () { g2Dock(); g2TargetFollowsStep(); const undo = g2GreenLine(); let out; try { out = g2DrawZoneBase.apply(this, arguments); } finally { undo(); } g2OneName(); return out; };
function g2GreenLine() {
  const c = g2Poe2() && typeof $ === "function" && $("zone-plan"), g = c && c.getContext ? c.getContext("2d") : null;
  if (!g || typeof g2mShade !== "function") return () => {};
  const base = { moveTo: g.moveTo, lineTo: g.lineTo, stroke: g.stroke, beginPath: g.beginPath };
  let pts = [];
  g.beginPath = function () { pts = []; return base.beginPath.apply(this, arguments); };
  g.moveTo = function (x, y) { pts.push([x, y, 1]); return base.moveTo.apply(this, arguments); };
  g.lineTo = function (x, y) { pts.push([x, y]); return base.lineTo.apply(this, arguments); };
  g.stroke = function () {
    if (String(this.strokeStyle).toLowerCase() !== "#ffeb5a" || this.lineWidth !== 4 || pts.length < 3) return base.stroke.apply(this, arguments);
    const own = pts; let total = 0;
    for (let i = 1; i < own.length; i++) if (!own[i][2]) total += Math.hypot(own[i][0] - own[i - 1][0], own[i][1] - own[i - 1][1]);
    let run = 0;
    for (let i = 1; i < own.length; i++) {
      if (own[i][2]) continue;
      const d = Math.hypot(own[i][0] - own[i - 1][0], own[i][1] - own[i - 1][1]);
      base.beginPath.call(this); base.moveTo.call(this, own[i - 1][0], own[i - 1][1]); base.lineTo.call(this, own[i][0], own[i][1]);
      this.strokeStyle = g2mShade(total ? (run + d / 2) / total : 1); base.stroke.call(this);
      run += d;
    }
    this.strokeStyle = "#FFEB5A"; pts = [];
  };
  return () => { Object.assign(g, base); delete g.moveTo; delete g.lineTo; delete g.stroke; delete g.beginPath; };
}
function g2OneName() {
  if (!g2Poe2()) return;
  const fix = (t) => { const m = /^To (.+), then on to (.+)$/.exec(t || ""); return m && m[1].toLowerCase() === m[2].toLowerCase() ? "To " + m[1] : t; };
  (state.zsteps || []).forEach((s) => { s.text = fix(s.text); });
  const el = typeof document.querySelector === "function" ? document.querySelector("#zone-step .step-text") : null;
  if (el) el.textContent = fix(el.textContent);
}

const g2UseRouteBase = guideUseRoute;
guideUseRoute = function () { g2UseRouteBase(); if (g2Poe2()) { guide.steps = []; } };
const g2OnOverlayBase = guideOnOverlay;
guideOnOverlay = function (g, x, y, w, t, measure) { return g2Poe2() ? 0 : g2OnOverlayBase(g, x, y, w, t, measure); };
const g2ZoneOverlayBase = fmZoneOverlay;
fmZoneOverlay = function () {
  if (!g2On()) { g2ZoneOverlayBase(); return; }
  const keep = state.zsteps;
  state.zsteps = [];
  try { g2ZoneOverlayBase(); } finally { state.zsteps = keep; }
};
function g2MarkLow(s) { return String(s || "").toLowerCase().trim().replace(/^(boss|side|npc|quest): */, ""); }
function g2Named(marks, name) { return marks.filter((k) => { const a = g2MarkLow(k.toName), b = g2MarkLow(name); return a === b || (a.startsWith(b + " ") && /^\d+$/.test(a.slice(b.length + 1))); }); }
function g2SpeakName(name) {
  const words = g2MarkWords(name);
  try {
    if (!g2Poe2() || !G2.g) return words;
    const low = String(words || "").toLowerCase(), raw = String(name || "");
    const j = G2.g.jobs.find((x) => x.short && (x.mark === raw || String(x.boss || "").toLowerCase() === low || (x.voices || []).some((v) => v.toLowerCase() === low)));
    return j ? j.short : fmShortName(words);
  } catch (e) { return words; }
}
function g2MarkWords(name) {
  if (!g2Poe2()) return name;
  const s = String(name || "").replace(/^(Boss|Side|NPC|Quest): */i, "").replace(/ \d+$/, "");
  const lab = G2_LABEL[s.toLowerCase()];
  return lab ? (lab === "Lever" ? "the lever" : lab === "Plate" ? "the plate" : lab) : s;
}
function g2LastLoad() {
  if (!G2.g || G2.doneFor === G2.g) return;
  G2.doneFor = G2.g; G2.doneSeen = Object.assign({}, G2.g.state.done); G2.inBy = "";
  let m = null;
  try { m = JSON.parse(localStorage.getItem("g2Last:" + G2.who) || "null"); } catch (e) { m = null; }
  if (m && m.area) m = { [m.area + "|" + m.seed]: [{ id: m.id, mark: m.mark, at: 1 }] };
  G2.places = m && typeof m === "object" ? m : {};
}
function g2PlaceAdd(key, p) {
  const l = (G2.places[key] || []).filter((x) => x.id || x.way || x.door);
  l.push(Object.assign({ at: Date.now() }, p)); G2.places[key] = l.slice(-8);
  const keys = Object.keys(G2.places), newest = (k) => (G2.places[k][G2.places[k].length - 1] || {}).at || 0;
  if (keys.length > 20) keys.sort((x, y) => newest(x) - newest(y)).slice(0, keys.length - 20).forEach((k) => delete G2.places[k]);
  try { localStorage.setItem("g2Last:" + G2.who, JSON.stringify(G2.places)); } catch (e) {  }
}
function g2PlaceIn(from, area, seed, by) {
  if (from && from.area !== area && G2.g.isTown(area)) { const k = area + "|" + seed; delete G2.places[k]; G2.inBy = by === "walk" ? "door" : "waypoint"; g2PlaceAdd(k, by === "walk" ? { door: from.area } : { way: 1 }); return; }
  if (!from || from.area === area) { if (!from) G2.inBy = ""; return; }
  const key = area + "|" + seed, town = G2.g.isTown(from.area);
  G2.inBy = by === "waypoint" ? "waypoint" : town ? "portal" : "door";
  if (by === "waypoint") g2PlaceAdd(key, { way: 1 });
  else if (!town) g2PlaceAdd(key, { door: from.area });
}
function g2StartAt(marks) {
  const here = g2On() && G2.g.state.here;
  if (!here) return null;
  g2LastLoad();
  if (!state.zone || !state.zone.data || ((G2.route.alias && G2.route.alias[state.zone.data.area]) || state.zone.data.area) !== here.area) return null;
  const l = G2.places[here.area + "|" + here.seed] || [];
  for (let i = l.length - 1; i >= 0; i--) {
    const p = l[i];
    if (p.door) {
      const e = fmDoorTo(state.zone.data, p.door);
      if (!e) continue;
      return i === l.length - 1 && G2.inBy === "door" ? null : { x: e.x, y: e.y, name: e.toName || "the way in", why: "the way he last walked in" };
    }
    if (p.id && !G2.g.state.done[p.id]) continue;
    const k = g2Named(marks, p.way ? "Waypoint" : p.mark)[0];
    if (k) return { x: k.x, y: k.y, name: g2SpeakName(k.toName), why: p.way ? "came in by Waypoint" : "last step done here, " + p.id };
  }
  return null;
}
function g2NoteDone() {
  const g = G2.g, done = g.state.done;
  if (G2.doneFor !== g) { g2LastLoad(); return; }
  const here = g.state.here;
  const was = here && g.isTown(here.area) && g.state.last && !g.isTown(g.state.last.area) ? g.state.last : null;
  const fresh = Object.keys(done).filter((id) => !G2.doneSeen[id]).map((id) => g.byId[id]).filter((j) => j && j.mark && j.type !== "go" && here && (j.zone === here.area || (was && j.zone === was.area)));
  if (state.zgo && (fresh.length || Object.keys(done).some((id) => !G2.doneSeen[id] && done[id] === "you"))) g2GoDrop("a step done");
  G2.doneSeen = Object.assign({}, done);
  const j = fresh.filter((x) => !g.isTown(x.zone)).sort((a, b) => a._i - b._i).pop(), at = j && (j.zone === here.area ? here : was);
  if (at) g2PlaceAdd(at.area + "|" + at.seed, { id: j.id, mark: j.mark });
}
const g2Stops2Base = guideStops2;
guideStops2 = function (marks, key) {
  if (!g2Poe2()) return g2Stops2Base(marks, key);
  if (!g2On()) return [];
  if (g2OldPlan()) { G2.dirFor = null; G2.planMarks = { key: "", marks: [] }; return []; }
  G2.planMarks = { key: G2.g.state.here ? G2.g.state.here.area + "|" + G2.g.state.here.seed : "", marks };
  guideHoldOf = new Map();
  const v = G2.g.view(), out = [];
  if (g2ByWp(v)) { const w = g2Named(marks, "Waypoint")[0]; G2.dirFor = v.cur.id; g2AimSay(v.cur.id, w ? "the Waypoint" : "nothing (no Waypoint on this plan)"); return w ? [w] : out; }
  if (g2ByPortal(v)) { G2.dirFor = v.cur.id; g2AimSay(v.cur.id, "nothing (his own Portal)"); return out; }
  if (g2BySail(v)) { const w = g2Named(marks, "Makoru")[0]; G2.dirFor = v.cur.id; g2AimSay(v.cur.id, w ? "Makoru" : "nothing (no Makoru on this plan)"); return w ? [w] : out; }
  if (v.mode !== "job" || !v.cur || v.fight || v.cur.zone !== v.here) { if (v.fight) G2.dirFor = null; return out; }
  G2.dirFor = v.cur ? v.cur.id : null;
  const from = (typeof g2StartAt === "function" && g2StartAt(marks)) || (state.zstart ? { x: state.zstart[0], y: state.zstart[1] } : null);
  const named = (name) => { const l = g2Named(marks, name); return from && l.length > 1 && /^(checkpoint|waypoint)$/i.test(String(name || "").trim()) ? l.slice().sort((a, b) => Math.hypot(a.x - from.x, a.y - from.y) - Math.hypot(b.x - from.x, b.y - from.y)) : l; };
  const via = [], several = !!(G2.g.many && G2.g.many(v.cur));
  (several ? [] : v.via || []).forEach((name) => named(name).forEach((k) => { if (!via.includes(k) && !fmMapPassed(k)) via.push(k); }));
  g2Tour(via, from).forEach((k) => { if (!out.includes(k)) out.push(k); });
  const nearest = (l) => (from && l.length > 1 ? l.slice().sort((a, b) => Math.hypot(a.x - from.x, a.y - from.y) - Math.hypot(b.x - from.x, b.y - from.y)) : l);
  let ownK = null;
  const gate = () => { const w = named("Waypoint")[0]; return named(v.mark).slice().sort((a, b) => (w ? Math.hypot(a.x - w.x, a.y - w.y) - Math.hypot(b.x - w.x, b.y - w.y) : 0))[v.cur.gate] || null; };
  if (v.mark) { const me = several && typeof fmMapSpot === "function" ? fmMapSpot() : null, k = v.cur.gate >= 0 ? gate() : several ? g3dNext(v.cur, named(v.mark), me ? { x: me[0], y: me[1] } : from)[0] : nearest(named(v.mark))[0]; ownK = k || null; if (k && !out.includes(k)) { out.push(k); if (v.cur.type === "kill") guideHoldOf.set(k, { text: v.cur.text, kill: g2SpeakName(k.toName) }); } }
  let fell = null;
  if (!ownK && !out.length && !v.cur.nomark) {
    const gr0 = v.group || [];
    for (let i = gr0.indexOf(v.cur) + 1; i > 0 && i < gr0.length; i++) {
      const g = gr0[i];
      if (g.type === "go" || g.zone !== v.here) break;
      if (!g.mark || g.nomark) continue;
      const k = G2.g.many && G2.g.many(g) ? g3dNext(g, named(g.mark), from)[0] : nearest(named(g.mark))[0];
      if (k) { out.push(k); fell = g; if (g.type === "kill") guideHoldOf.set(k, { text: g.text, kill: g2SpeakName(k.toName) }); break; }
    }
  }
  const gr = v.group || [], g1 = gr[gr.indexOf(v.cur) + 1];
  if (out.length && !several && g1 && g1.type !== "go" && g1.zone === v.here && g1.mark && !g1.nomark) { const k = nearest(named(g1.mark))[0]; if (k && !out.includes(k)) out.push(k); }
  G2.guessCp = null;
  if (!out.length && !v.bag && !v.picked && !v.cur.nomark) {
    const cps = marks.filter((k) => /^checkpoint/i.test(k.toName || ""));
    const named2 = marks.filter((k) => !/^(checkpoint|waypoint)/i.test(k.toName || "") && !k.exit);
    const xs = marks.map((k) => k.x), ys = marks.map((k) => k.y);
    const diag = Math.hypot(Math.max(...xs) - Math.min(...xs), Math.max(...ys) - Math.min(...ys)) || 1;
    const here = (st) => (st.here ? st.here.area + "|" + st.here.seed : "");
    const used = (G2.cpUsed && G2.cpUsed[here(G2.g.state)]) || [];
    const lone = cps.filter((c) => !named2.some((k) => Math.hypot(k.x - c.x, k.y - c.y) < diag * 0.06) && !used.includes(c.n));
    if (lone.length === 1) { out.push(lone[0]); G2.guessCp = { id: v.cur.id, n: lone[0].n, at: here(G2.g.state) }; }
  }
  const noWay = !out.length && !v.bag && !v.cur.nomark && !v.cur.anywhere && v.cur.type !== "go" && !G2.g.isTown(v.here) && !/^Right-click /.test(v.cur.text || "") ? v.cur.id : null;
  if (G2.exitFor !== noWay) { G2.exitFor = noWay; setTimeout(() => { try { drawZone(); } catch (e) {  } }, 0); }
  const missing = !!v.mark && !out.length ? v.cur.id : null;
  if (G2.noMark !== missing) { G2.noMark = missing; G2.last = "?"; }
  g2AimSay(v.cur.id, fell ? out[out.length - 1].toName + " (its own step has no mark here: the next one, " + fell.id + ")" : out.length ? out[out.length - 1].toName : missing ? "nothing (no " + v.mark + " on this plan)" + (noWay ? ", the way out" : "") : noWay ? "the way out (no place of its own)" : v.cur.type === "go" ? null : "nothing");
  return out;
};
function g2AimSay(stepId, what) {
  if (!what) return;
  const k = stepId + "|" + what;
  if (G2.aimSaid === k) return;
  G2.aimSaid = k;
  try { post({ type: "g2log", text: "Zone plan: aiming at " + what + " for " + stepId }); } catch (e) {  }
}
const g2ByWp = (v) => v.mode === "job" && !!v.cur && !v.fight && v.cur.type === "go" && /^Take your Waypoint to /.test(v.cur.text) && !!v.here;
const g2ByPortal = (v) => v.mode === "job" && !!v.cur && !v.fight && v.cur.type === "go" && /^Take your Portal (?:back )?to /.test(v.cur.text) && (G2.g.route && G2.g.route.towns || (window.fmRoute3 || {}).towns || []).includes(v.cur.to);
const g2BySail = (v) => v.mode === "job" && !!v.cur && !v.fight && v.cur.type === "go" && /^Sail to /.test(v.cur.text);
function g2Dock() {
  const d = state.zone && state.zone.data; if (!d || d.area !== "G4_town" || d.docked) return;
  d.docked = true; (d.marks || []).forEach((m) => { if (m.x > 2000 && /(Makoru|Rhodri|Matiki)$/.test(m.name || "")) { m.x -= 1220; m.y += d.fmUp ? 508 : -508; } });
}
function g2NoExit() { if (!g2On()) return false; if (g2BySail(G2.g.view()) || g2ByWp(G2.g.view()) || g2ByPortal(G2.g.view())) return true; const v = G2.g.view(), gr = v.group || [], g1 = gr[gr.indexOf(v.cur) + 1]; return !(v.mode === "job" && !!v.cur && !v.fight && (v.cur.type === "go" || G2.exitFor === v.cur.id || (g1 && g1.type === "go" && g1.zone === v.here && !(G2.g.many && G2.g.many(v.cur))))); }
const g2NextEnterBase = guideNextEnter;
function g2OldPlan() {
  const d = state.zone && state.zone.data, h = G2.g && G2.g.state.here;
  return !!(d && h && d.seed && h.seed && String(d.seed) !== String(h.seed));
}
guideNextEnter = function () {
  if (!g2Poe2()) return g2NextEnterBase();
  if (!g2On()) return null;
  const v = G2.g.view();
  if (g2OldPlan()) { G2.dirFor = null; return null; }
  G2.dirFor = v.cur ? v.cur.id : null;
  if (g2ByWp(v) || g2ByPortal(v) || g2BySail(v)) return null;
  if (v.mode === "job" && v.cur && v.cur.type === "go") { g2AimSay(v.cur.id, "the way to " + g2ZoneName(v.cur.to)); return v.cur.to; }
  const go = [v.then].concat(G2.g.jobs.slice(v.cur ? v.cur._i + 1 : 0)).find((j) => j && j.type === "go" && !G2.g.state.done[j.id] && !(g2IsOpt(j) && G2.g.state.pick !== j.id && !g2IsOpt(G2.g.jobs[G2.g.state.seg] || {})));
  return go ? go.to : null;
};

function g2AskName(j) { return String((j && j.text) || "").replace(/^Kill /, ""); }
function g2Lines() {
  const v = G2.g.view(), out = { v, dir: "", deg: null, step: "", colour: "#FFFFFF", chip: null, count: "", then: "", sub: "", flash: "", build: "", opt: false, clicks: [], auto: false,
    side: (v.side || []).map((j) => g2Words(j)),
    welcome: g2WelcomeLine(v), warns: (v.warns || []).map((x) => x.text), nudge: g2PassiveNudge(v), flask: g2FlaskLine() };
  if (G2.flash && Date.now() < G2.flashUntil) out.flash = G2.flash.text;
  const z = G2.dirFor === (v.cur ? v.cur.id : null) ? (state.zsteps || [])[0] : null;
  if (v.fight) { out.step = g2Words(v.cur); out.colour = G2_COLOUR.kill; }
  else if (v.mode === "portal") { out.step = "Take your Portal back to " + g2ZoneName(v.to); out.colour = G2_COLOUR.go; }
  else if (v.mode === "back") { out.step = "Go back to " + g2ZoneName(v.to); out.colour = G2_COLOUR.go; }
  else if (v.mode === "end" || v.mode === "new") { out.step = v.mode === "new" ? "This part of the guide is being built" : "The campaign route is done"; }
  else if (v.mode === "ask") { out.step = "Did you kill " + g2AskName(v.cur) + "?"; out.colour = G2_COLOUR.kill; }
  else if (v.cur) {
    out.step = g2Words(v.cur); out.colour = G2_COLOUR[v.cur.type] || "#FFFFFF";
    out.opt = g2IsOpt(v.cur);
    out.clicks = g2ClickLines(v.cur); out.auto = g2Auto(v.cur);
    out.build = G2.opts.tips === false || g2Later(v.cur) || (v.cur.reward && v.cur.reward.kind === "gem") ? "" : g2BuildLine(v.cur);
    const inZone = v.cur.zone === v.here || v.cur.type === "go";
    if (z && state.zone && state.zone.data && state.zone.data.area === v.here && inZone && (v.mark || v.cur.type === "go")) { out.deg = z.deg; out.dir = "To " + z.to; }
    else if (G2.opts.tips !== false && v.cur.type !== "go" && !v.bag && v.cur.zone === v.here && (!v.mark || G2.noMark === v.cur.id)) out.sub = G2.g.isTown(v.here) ? v.clue : v.clue || "";
    if (v.cur.reward && v.cur.reward.text) out.chip = { kind: v.cur.reward.kind, label: G2_CHIP[v.cur.reward.kind] || "Reward", text: g2RewardText(v.cur) };
    const gl = g2GemLine(v.cur);
    if (gl && out.chip) { out.chip.text = gl.text; out.chip.colour = gl.colour; }
    if (out.clicks.length) { out.sub = ""; out.build = ""; }
    const more = g2More(v.cur);
    if (more && v.mode === "job") out.sub = more + (out.sub && out.sub !== more ? " · " + out.sub : "");
    if (v.counter) out.count = v.counter.name + " " + v.counter.have + "/" + v.counter.of;
  }
  if (out.chip && out.step && out.step.indexOf(String(out.chip.text || "")) >= 0 && out.chip.text) out.chip = null;
  if (v.then && !v.fight) out.then = "Then: " + (g2IsOpt(v.then) ? "Optional · " : "") + g2Words(v.then);
  return out;
}

const G2F = { bg: "rgba(16,12,8,0.97)", frame: "rgba(196,160,96,0.55)", hi: "rgba(255,220,150,0.08)", head: "rgba(196,160,96,0.10)", text: "#F1E7D6", muted: "#A8997F", now: "#E8B84A", nowFill: "rgba(232,184,74,0.10)", r: 6,
  zone: "#F2C14E", boss: "#FF8A3D", item: "#5BD67A", perm: "#C39BFF", done: "#46D26E" };
const G2SEE = [1, 0.75, 0.5, 0.25, 0];
function g2SeeLevel() { const i = typeof G2 === "object" && G2 && G2.opts ? (G2.opts.see | 0) : 0; return Math.max(0, Math.min(G2SEE.length - 1, i)); }
function g2SeeF() { return G2SEE[g2SeeLevel()]; }
function g2Bare() { return !g2SeeF() && !G2.hover; }
Object.defineProperties(G2F, {
  bg: { get: () => "rgba(16,12,8," + (0.97 * g2SeeF()).toFixed(3) + ")" },
  head: { get: () => "rgba(196,160,96," + (0.10 * g2SeeF()).toFixed(3) + ")" },
  hi: { get: () => "rgba(255,220,150," + (0.08 * g2SeeF()).toFixed(3) + ")" },
  frame: { get: () => { const f = g2SeeF(); return "rgba(196,160,96," + (f ? 0.55 * Math.max(f, 0.5) : 0).toFixed(3) + ")"; } },
});
const g2Font = (w, s, tight) => w + " " + s + "px " + (tight ? OV.head : OV.font);
function g2FitFont(g, parts, w, size, tight, maxW) {
  const text = parts.map((p) => (typeof p === "string" ? p : p.t)).join("");
  for (let s = size; s >= 12; s--) { g.font = g2Font(w, s, tight); if (!maxW || g.measureText(text).width <= maxW) return g.font; }
  return g2Font(w, 12, tight);
}
let g2UndoRect = null;
function g2UndoPill(g, xr, y) {
  g.font = g2Font(700, 13); const tw = g.measureText("Undo").width + 24;
  g2rr(g, xr - tw, y, tw, 24, 12, "rgba(255,255,255,0.10)", G2F.text, 1.2);
  g.fillStyle = G2F.text; g.fillText("Undo", xr - tw + 12, y + 17);
  const m = g.getTransform();
  g2UndoRect = [Math.round(m.e + (xr - tw) * m.a), Math.round(m.f + y * m.d), Math.round(tw * m.a), Math.round(24 * m.d)];
  return tw + 8;
}
function g2More(j) {
  if (!j) return "";
  if (j.more) return j.more;
  if (G2.opts.mode !== "beginner" || !j.moreB) return "";
  let chip = ""; try { chip = j.reward ? String(g2RewardText(j) || j.reward.text || "") : ""; } catch (e) { chip = j.reward ? String(j.reward.text || "") : ""; }
  const low = (x) => String(x).toLowerCase().replace(/[^a-z0-9+%]+/g, " ").trim();
  return chip && (low(chip).indexOf(low(j.moreB)) >= 0 || low(j.moreB).indexOf(low(chip)) >= 0) ? "" : j.moreB;
}
function g2rr(g, x, y, w, h, r, fill, stroke, lw) { g.beginPath(); g.roundRect(x, y, w, h, r); if (fill) { g.fillStyle = fill; g.fill(); } if (stroke) { g.strokeStyle = stroke; g.lineWidth = lw || 1; g.stroke(); } }
function g2Panel(g, x, y, w, h) {
  if (!g2SeeF()) return;
  g.save(); g.shadowColor = "rgba(0,0,0," + (0.55 * g2SeeF()).toFixed(3) + ")"; g.shadowBlur = 14; g.shadowOffsetY = 4; g2rr(g, x, y, w, h, G2F.r, G2F.bg); g.restore();
  g2rr(g, x + 0.5, y + 0.5, w - 1, h - 1, G2F.r, null, G2F.frame, 1);
  g.save(); g.beginPath(); g.roundRect(x + 1, y + 1, w - 2, h - 2, G2F.r); g.clip(); g.fillStyle = G2F.hi; g.fillRect(x, y + 1, w, 1); g.restore();
}
function g2SizeGrip(g, x, y, left, top) { if (g2Bare()) return; const sx = left ? -1 : 1, sy = top ? -1 : 1; g.save(); g.strokeStyle = G2F.muted; g.lineWidth = 1.6; g.lineCap = "round"; g.beginPath(); for (const n of [4, 8, 12]) { g.moveTo(x - sx * n, y - sy * 2); g.lineTo(x - sx * 2, y - sy * n); } g.stroke(); g.restore(); }
function g2Grip(g, x, y) { if (g2Bare()) return; g2rr(g, x - 6, y - 6, 18, 24, 4, "rgba(14,16,20,0.95)", "rgba(232,184,74,0.55)", 1); g.fillStyle = "#D8CFBC"; for (let r = 0; r < 3; r++) for (let c = 0; c < 2; c++) { g.beginPath(); g.arc(x + c * 6, y + r * 6, 1.6, 0, 7); g.fill(); } }
function g2Tick(g, x, y, s, st, key) {
  if (st === "travel") { g.save(); g.font = g2Font(800, Math.round(s * 0.72)); g.fillStyle = "#F2C14E"; g.textAlign = "center"; g.textBaseline = "middle"; g.fillText("\u279C", x + s / 2, y + s / 2 + 1); g.restore(); return; }
  if (st === "done") { g2rr(g, x, y, s, s, 7, G2F.done); g.strokeStyle = "#0B1A10"; g.lineWidth = s * 0.11; g.lineCap = "round"; g.lineJoin = "round"; g.beginPath(); g.moveTo(x + s * .26, y + s * .52); g.lineTo(x + s * .44, y + s * .7); g.lineTo(x + s * .76, y + s * .32); g.stroke(); return; }
  if (st === "now") { g2rr(g, x - 3, y - 3, s + 6, s + 6, 9, null, G2F.now, 1); g2rr(g, x, y, s, s, 7, "rgba(0,0,0,0.35)", G2F.now, 2.4); }
  else if (st === "todo") g2rr(g, x, y, s, s, 6, "rgba(0,0,0,0.3)", G2F.now, 2);
  else g2rr(g, x, y, s, s, 6, "rgba(0,0,0,0.25)", "rgba(196,160,96,0.30)", 1.4);
}
function g2Parts(j, text) {
  if (!text && j) text = g2Words(j);
  const s = text || j.text, cut = /^Desert Map /.test(s) ? "Desert Map".length : s.indexOf(" ");
  const c = !j ? null : (j.tags || []).includes("permanent") ? G2F.perm : j.type === "go" ? G2F.zone : j.type === "kill" ? G2F.boss : j.type === "take" || j.type === "use" ? G2F.item : null;
  return !c || cut < 0 ? [s] : [s.slice(0, cut + 1), { t: s.slice(cut + 1), c }];
}
function g2Rich(g, parts, x, y, font, base, maxW) {
  g.font = font;
  let w = 0;
  for (const p of parts) {
    let s = typeof p === "string" ? p : p.t;
    g.font = p && p.w ? font.replace(/\b[1-9]00\b/, String(p.w)) : font;
    if (maxW && w + g.measureText(s).width > maxW) { while (s.length > 1 && w + g.measureText(s + "…").width > maxW) s = s.slice(0, -1); s += "…"; }
    g.fillStyle = typeof p === "string" ? base : p.c;
    if (g2SeeF() < 0.5) { g.save(); g.lineJoin = "round"; g.lineWidth = 3; g.strokeStyle = "rgba(0,0,0,0.85)"; g.strokeText(s, x + w, y); g.restore(); }
    g.fillText(s, x + w, y); w += g.measureText(s).width;
    if (maxW && w >= maxW - 1) break;
  }
  return w;
}
function g2Fit(g, text, weight, from, least, maxW) { let s = from; for (; s > least; s--) { g.font = g2Font(weight, s, true); if (g.measureText(text).width <= maxW) break; } return s; }
function g2Chip(g, text, xr, y) { g.font = g2Font(700, 13); const tw = g.measureText(text).width + 20; g2rr(g, xr - tw, y, tw, 24, 12, "rgba(195,155,255,0.16)", G2F.perm, 1.2); g.fillStyle = G2F.perm; g.fillText(text, xr - tw + 10, y + 17); return tw; }
function g2CardData() {
  const v = G2.g.view(), cur = v.cur, key = (G2.keys.done || {}).name || "";
  const d = { v, head: "", step: "", parts: [], sub: "", clicks: [], manual: false, key: "", rows: [], done: 0, total: 0, flash: null, chip: "", welcome: g2WelcomeLine(v) };
  const visit = G2.g.list().slice(v.seg, G2.g.shownEnd(v.seg)).filter((x) => !x.out && !x.gone && x.job.type !== "go" && !x.job.side && (!G2.g.sideLine(x.job) || (!!cur && x.job.id === cur.id) || G2.g.isOpt(G2.g.jobs[v.seg] || {})));
  const coming = G2.g.list().slice(v.seg, G2.g.shownEnd(v.seg)).filter((x) => !x.done && /^Only after: /.test(x.out || "") && !x.job.side && !G2.g.sideLine(x.job)
    && (x.job.needs || []).every((id) => { const n = G2.g.byId[id]; return n && n._i >= v.seg && !G2.g.state.done[id] && !G2.g.sideLine(n); }));
  d.total = visit.length + coming.length; d.done = visit.filter((x) => x.done).length;
  const hereJob = v.here ? (cur && cur.zone === v.here ? cur : G2.g.jobs.find((j) => j.zone === v.here)) : null;
  const act = v.mode === "end" ? (G2.g.jobs[G2.g.jobs.length - 1] || {}).act || 5 : hereJob ? hereJob.act : cur ? cur.act : (G2.g.jobs[v.seg] || {}).act || 1;
  const lab = (hereJob && hereJob.actLabel) || (cur && cur.actLabel) || "";
  d.head = (lab || (act > 4 ? "Interludes" : "Act " + act)) + " · " + g2ZoneName(v.here || v.zone) + (lab ? " · Being written live" : "");
  if (G2.flash && Date.now() < G2.flashUntil) { const fj = G2.g.byId[G2.flash.id]; d.flash = { text: G2.flash.you && /\d+\/\d+$/.test(G2.flash.text) ? G2.flash.text.replace(/^Done: /, "") : fj ? fj.text : G2.flash.text.replace(/^Done: /, ""), chip: fj && fj.reward ? fj.reward.text : "", you: !!G2.flash.you }; }
  const g2OptPre = cur && (v.picked || (g2IsOpt(cur) && G2.g.sideLine(cur))) ? [{ t: v.picked ? "◆ " : "◇ ", c: G2F.now }, { t: "OPTIONAL  ", c: G2F.now }] : [];
  if (v.fight) { d.parts = g2OptPre.concat(g2Parts(cur)); d.manual = true; d.gold = false; d.sub = G2.opts.mode === "beginner" ? v.tip || cur.tip || "" : ""; if (cur.reward) d.chip = G2.opts.expert === true ? cur.reward.text || "" : g2RewardText(cur); }
  else if (v.mode === "portal") { d.parts = ["Take your Portal back to ", { t: g2ZoneName(v.to), c: G2F.zone }]; d.manual = true; }
  else if (v.mode === "back") { d.parts = ["Go back to ", { t: g2ZoneName(v.to), c: G2F.zone }]; d.manual = true; }
  else if (v.mode === "end" || v.mode === "new") { d.parts = [v.mode === "new" ? "This part of the guide is being built" : "The campaign route is done"]; }
  else if (v.mode === "ask") { d.parts = ["Did you kill ", { t: g2AskName(cur), c: G2F.boss }, "?"]; d.manual = true; d.gold = true; }
  else if (cur) {
    d.parts = g2OptPre.concat(g2Parts(cur));
    const auto = cur.type === "go" || (cur.done || []).length > 0 || (v.spoke && cur.type === "kill");
    const soft = cur.type !== "go" && (cur.done || []).length > 0 && (cur.done || []).every((c) => c.on === "speech" || c.on === "passive");
    d.manual = !auto || soft || (v.spoke && cur.type === "kill");
    d.gold = !g2Auto(cur);
    const bits = [], tips = G2.opts.tips !== false;
    if (v.counter) bits.push(v.counter.name + " " + v.counter.have + "/" + v.counter.of);
    d.clicks = g2ClickLines(cur);
    if (G2.guessCp && G2.guessCp.id === cur.id && !G2.g.isTown(v.here)) bits.push("Probably at this Checkpoint");
    else if (tips && cur.type !== "go" && !v.bag && cur.zone === v.here && (!v.mark || G2.noMark === cur.id) && !d.clicks.length) bits.push(G2.g.isTown(v.here) ? v.clue : v.clue || "");
    if (G2.opts.mode === "beginner" && cur.type === "kill" && cur.boss && v.tip) bits.push(v.tip);
    const lv = g2LevelLine(v);
    if (lv.warn) bits.unshift(lv.text.split(" · ").pop());
    const exact = tips && !d.clicks.length && !g2Later(cur) && !(cur.expertText && G2.opts.expert === true) && !(cur.reward && cur.reward.kind === "gem") ? g2BuildLine(cur) : "";
    if (exact) bits.unshift(exact);
    const passiveStep = visit.some((x) => !x.done && ((x.job.done || []).some((c) => c.on === "passive") || (x.job.build && x.job.build.kind === "passive")));
    const pas = passiveStep ? null : g2PassiveInfo(v);
    if (pas && G2.opts.mode === "beginner") d.pasRow = pas;
    if (pas && G2.opts.mode === "expert") d.pts = pas;
    d.flask = v.fight || v.boss ? "" : g2FlaskLine();
    (v.warns || []).slice(0, 1).forEach((x) => bits.unshift(x.text));
    if (g2More(cur) && v.mode === "job") bits.unshift(g2More(cur));
    d.sub = bits.filter((b, i) => b && bits.indexOf(b) === i).join(" · ");
    if (cur.reward) d.chip = G2.opts.expert === true ? cur.reward.text || "" : g2RewardText(cur);
    const gl = G2.opts.expert === true ? null : g2GemLine(cur);
    if (gl) { d.chip = ""; d.gem = gl; }
  }
  if (!d.pasRow && !d.pts && !(cur && v.mode === "job")) {
    const pas2 = g2PassiveInfo(v);
    if (pas2 && G2.opts.mode === "beginner") d.pasRow = pas2;
    if (pas2 && G2.opts.mode === "expert") d.pts = pas2;
  }
  d.step = d.parts.map((p) => (typeof p === "string" ? p : p.t)).join("");
  if (d.gold === undefined) d.gold = !!d.manual;
  d.travel = v.mode === "portal" || v.mode === "back" || (!!cur && v.mode === "job" && !v.fight && cur.type === "go");
  d.side = v.side && v.side.length && !v.fight ? v.side.map((j) => g2Words(j)) : [];
  d.key = d.manual ? key : "";
  d.opt = v.fight ? [] : g2OptLines().map((x) => x.text);
  d.strip = G2.opts.mode === "expert" || G2.opts.mode === "speedrun";
  d.tag = G2.opts.mode === "speedrun" && G2.g.g3 ? "Speedrun" : "";
  if (d.strip) { if (d.welcome) d.head = d.welcome; d.welcome = ""; d.flash = null; }
  if (d.strip && G2.opts.mode === "speedrun" && !v.fight) { const lw = g2LevelLine(v); const m = lw.warn && /^Be level (\d+)/.exec(lw.text); if (m) d.head = "Be level " + m[1] + " · " + g2ZoneName(v.here || v.zone); }
  if (d.strip && G2.opts.mode === "expert" && !v.fight) { const lw = g2LevelLine(v); if (lw.warn) d.head = (/(\d+) levels under/.exec(lw.text) || ["", "?"])[1] + " levels under · " + g2ZoneName(v.here || v.zone); }
  const longNow = !d.strip && G2.opts.mode === "beginner" && cur && v.mode === "job" && !v.fight && String(d.step || "").length > 40 && g2Words(cur).indexOf(": ") > 0;
  if (longNow) { d.chipKeep = true; d.gem = null; }
  if ((d.strip || longNow) && cur && v.mode === "job") {
    const w = g2Words(cur), at = w.indexOf(": ");
    if (at > 0) {
      d.chip = w.slice(at + 2);
      d.parts = d.parts.slice(0, d.parts.length - g2Parts(cur).length).concat(g2Parts(cur, w.slice(0, at)));
      d.step = d.parts.map((p) => (typeof p === "string" ? p : p.t)).join("");
    }
  }
  if (d.chip && d.step && d.step.indexOf(String(d.chip)) >= 0) d.chip = "";
  const others = visit.filter((x) => (!cur || x.job.id !== cur.id) && !x.job.side && !(d.flash && G2.flash && x.job.id === G2.flash.id));
  const rowCap = (d.clicks || []).length ? 3 : 4;
  const openRows = others.filter((x) => !x.done), doneRows = others.filter((x) => x.done), room = Math.max(0, rowCap - openRows.length);
  d.rows = openRows.concat(room ? doneRows.slice(-room) : []).slice(0, rowCap);
  if (G2.opts.mode === "beginner" && !v.fight) { const left = d.opt.length ? g2OptLines().filter((x) => x.job && x.job._i < v.seg) : []; if (left.length) { d.rows = left.map((x) => ({ job: x.job, done: "" })).concat(d.rows).slice(0, rowCap); d.opt = d.opt.filter((s) => !left.some((x) => x.text === s)); } }
  return d;
}
function g2SendCard() {
  if (!g2On() || !state.overlay || g2Gone("card")) { if (G2.last !== "") { G2.last = ""; post({ type: "g2card", png: null }); } return; }
  const d = g2CardData(), k = G2.cardScale || 1, compact = G2.opts.size === "compact" && G2.opts.mode !== "beginner";
  const strip = !!d.strip;
  const sig = JSON.stringify([d.head, d.step, d.sub, d.key, d.chip, d.done, d.total, d.flash, d.rows.map((x) => x.job.id + (x.done ? 1 : 0)), k, compact, d.welcome, d.gold, d.side, strip, d.opt, d.clicks, d.pasRow, d.pts, d.flask, d.tag]);
  if (sig === G2.last) return;
  G2.last = sig;
  const W = compact && !strip ? 460 : 520, M = 14;
  const m = document.createElement("canvas").getContext("2d");
  let H, box = null, draw;
  if (strip) {
    const lineH = 58;
    H = 38 + lineH;
    const parts = d.parts;
    draw = (g) => {
      g2Panel(g, 0, 0, W, H);
      g.save(); g.beginPath(); g.roundRect(0, 0, W, 38, [G2F.r, G2F.r, 0, 0]); g.fillStyle = G2F.head; g.fill(); g.restore();
      g.fillStyle = G2F.frame; g.fillRect(1, 38, W - 2, 1);
      g2Grip(g, 14, 13); g2Close(g, W - 19, 19);
      const R = 38;
      g.font = g2Font(600, 13); const lab = d.total ? d.done + "/" + d.total : "", lw = g.measureText(lab).width;
      g.fillStyle = G2F.muted; g.fillText(lab, W - R - lw, 24);
      const segs = d.pts ? 0 : Math.min(d.total, 8);
      for (let i = 0; i < segs; i++) g2rr(g, W - R - lw - 12 - (segs - i) * 22, 16, 18, 6, 3, i < Math.round(d.done * segs / Math.max(1, d.total)) ? G2F.done : i === Math.round(d.done * segs / Math.max(1, d.total)) ? G2F.now : "rgba(255,255,255,0.16)");
      let ptsW = 0;
      if (d.pts) {
        const badge = "+" + d.pts.n, label = g2PointNode(d.pts) || ("Skill Point" + (d.pts.n > 1 ? "s" : ""));
        g.font = g2Font(700, 12); const tw = g.measureText(label).width, pw = tw + 40, px = W - R - lw - 12 - segs * 22 - 8 - pw;
        g2rr(g, px, 8, pw, 23, 11.5, "rgba(232,184,74,0.18)", G2F.now, 1.2);
        g.beginPath(); g.arc(px + 13, 19.5, 8, 0, 7); g.fillStyle = G2F.now; g.fill();
        g.font = g2Font(800, 9.5); g.fillStyle = "#1A1208"; g.textAlign = "center"; g.fillText(badge, px + 13, 23); g.textAlign = "left";
        g.font = g2Font(700, 12); g.fillStyle = G2F.text; g.fillText(label, px + 27, 24); ptsW = pw + 8;
      }
      let tagW = 0;
      if (d.tag) {
        g.font = g2Font(800, 9.5); g.letterSpacing = "1.2px"; const tw = g.measureText(d.tag.toUpperCase()).width, pw = tw + 14, px = W - R - lw - 12 - segs * 22 - 8 - ptsW - pw;
        g2rr(g, px, 11, pw, 17, 8.5, "rgba(232,184,74,0.10)", G2F.now, 1);
        g.fillStyle = G2F.now; g.fillText(d.tag.toUpperCase(), px + 7, 23.5); g.letterSpacing = "0px"; tagW = pw + 8;
      }
      g.letterSpacing = "1.5px";
      const headW = W - 34 - R - lw - 12 - segs * 22 - 12 - ptsW - tagW;
      let headT = d.head.toUpperCase(); g.font = g2Font(700, 11, true); if (g.measureText(headT).width > headW) headT = headT.replace(/^ACT \d+ · /, "");
      g2Rich(g, [{ t: headT, c: G2F.zone }], 34, 25, g2FitFont(g, [headT], 700, 13, false, headW), G2F.zone, headW); g.letterSpacing = "0px";
      const cy = 38, s = 30, tx = 24 + s + 16;
      if (d.flash) {
        g.save(); g.beginPath(); g.roundRect(0, cy, W, lineH, [0, 0, G2F.r, G2F.r]); g.clip(); g.fillStyle = "rgba(70,210,110,0.22)"; g.fillRect(0, cy, W, lineH); g.restore();
        g2Tick(g, 24, cy + (lineH - s) / 2, s, "done");
        const uW = d.flash.you ? g2UndoPill(g, W - 20, cy + (lineH - 24) / 2) : 0, fw = d.flash.you ? "Step done  " : "Done  ";
        if (d.flash.you) box = [24, cy + (lineH - s) / 2, s, s];
        g2Rich(g, [{ t: fw, c: G2F.done }, d.flash.text], tx, cy + lineH / 2 + 7, g2FitFont(g, [fw, d.flash.text], 800, 19, true, W - tx - 20 - uW), G2F.text, W - tx - 20 - uW);
        return;
      }
      g2Tick(g, 24, cy + (lineH - s) / 2, s, d.travel ? "travel" : d.gold ? "now" : "nowfaint"); if (!d.travel) box = [24, cy + (lineH - s) / 2, s, s];
      const words = parts.map((p) => (typeof p === "string" ? p : p.t)).join("");
      g.font = g2Font(700, 13); const chipNeed = d.chip ? g.measureText(d.chip).width + 32 : 0;
      g.font = g2Font(800, 15, true); const roomy = !d.chip || g.measureText(words).width <= W - tx - 20 - chipNeed;
      const chipW = d.chip && roomy ? g2Chip(g, d.chip, W - 20, cy + (lineH - 26) / 2) + 12 : 0;
      const size = g2Fit(g, words, 800, 20, 12, W - tx - 20 - chipW);
      g.save(); if (!d.gold) g.globalAlpha = 0.78;
      g2Rich(g, parts, tx, cy + lineH / 2 + 7, g2Font(800, size, true), G2F.text, W - tx - 20 - chipW);
      g.restore();
    };
  } else if (compact) {
    const wy = d.welcome ? 24 : 0;
    H = 58 + wy;
    const HT = H;
    draw = (g) => {
      g2Panel(g, 0, 0, W, HT); g2Close(g, W - 16, 16);
      if (wy) { g2Rich(g, [{ t: d.welcome, c: G2F.zone }], 16, 19, g2Font(700, 13), G2F.zone, W - 16 - 38); g.translate(0, wy); }
      g2Grip(g, 12, 58 / 2 - 6);
      const H = 58;
      const s = 30, tx = 30 + s + 16, count = d.done + " / " + d.total, R = 38;
      g.font = g2Font(700, 13); const cw = g.measureText(count).width;
      if (d.flash) {
        g.save(); g.beginPath(); g.roundRect(0, 0, W, H, G2F.r); g.clip(); g.fillStyle = "rgba(70,210,110,0.22)"; g.fillRect(0, 0, W, H); g.restore();
        g2rr(g, 0.5, 0.5, W - 1, H - 1, G2F.r, null, "rgba(70,210,110,0.85)", 1.5);
        g2Tick(g, 30, (H - s) / 2, s, "done");
        const uW = d.flash.you ? g2UndoPill(g, W - R, (H - 24) / 2) : 0, fw = d.flash.you ? "Step done  " : "Done  ";
        if (d.flash.you) box = [30, (H - s) / 2 + wy, s, s];
        g.font = g2Font(700, 13); const chipW = !uW && d.flash.chip ? g.measureText(d.flash.chip).width + 16 : 0;
        g2Rich(g, [{ t: fw, c: G2F.done }, d.flash.text], tx, H / 2 + 7, g2FitFont(g, [fw, d.flash.text], 800, 19, true, W - tx - R - chipW - uW), G2F.text, W - tx - R - chipW - uW);
        if (chipW) { g.font = g2Font(700, 13); g.fillStyle = G2F.perm; g.fillText(d.flash.chip, W - R - g.measureText(d.flash.chip).width, H / 2 + 5); }
        return;
      }
      g2Tick(g, 30, (H - s) / 2, s, d.travel ? "travel" : d.gold ? "now" : "nowfaint"); if (!d.travel) box = [30, (H - s) / 2 + wy, s, s];
      const size = g2Fit(g, d.step, 800, 20, 15, W - tx - R - 10 - cw);
      g.save(); if (!d.gold) g.globalAlpha = 0.78;
      g2Rich(g, d.parts, tx, H / 2 + 7, g2Font(800, size, true), G2F.text, W - tx - R - 10 - cw);
      g.restore();
      g.font = g2Font(700, 13); g.fillStyle = G2F.muted; g.fillText(count, W - R - cw, H / 2 + 5);
    };
  } else {
    const clickH = 20, clicks = d.flash ? [] : (d.clicks || []).concat(d.flask ? [d.flask] : []);
    const pasH = d.pasRow && !d.flash ? 40 : 0;
    const chipH = (d.gem || d.chip) && (!d.flash || d.chipKeep) ? 26 : 0;
    const rowH = 36, nowH = 104 + chipH + clicks.length * clickH, flashH = d.flash ? 52 : 0, welH = d.welcome ? 30 : 0, wayH = d.side.length ? 30 + d.side.length * 26 : 0, optH = (d.opt || []).length ? 10 + d.opt.length * 26 : 0;
    H = 38 + welH + flashH + wayH + optH + nowH + pasH + d.rows.length * rowH + (d.rows.length ? 12 : 4);
    draw = (g) => {
      g2Panel(g, 0, 0, W, H);
      g.save(); g.beginPath(); g.roundRect(0, 0, W, 38, [G2F.r, G2F.r, 0, 0]); g.fillStyle = G2F.head; g.fill(); g.restore();
      g.fillStyle = G2F.frame; g.fillRect(1, 38, W - 2, 1);
      g2Grip(g, 14, 13); g2Close(g, W - 19, 19);
      const R = 38;
      g.font = g2Font(600, 13); const lab = d.total ? d.done + "/" + d.total : "", lw = g.measureText(lab).width;
      g.fillStyle = G2F.muted; g.fillText(lab, W - R - lw, 24);
      const segs = Math.min(d.total, 8);
      for (let i = 0; i < segs; i++) g2rr(g, W - R - lw - 12 - (segs - i) * 22, 16, 18, 6, 3, i < Math.round(d.done * segs / Math.max(1, d.total)) ? G2F.done : i === Math.round(d.done * segs / Math.max(1, d.total)) ? G2F.now : "rgba(255,255,255,0.16)");
      g.font = g2Font(700, 13); g.letterSpacing = "1.5px"; g.fillStyle = G2F.zone;
      g2Rich(g, [{ t: d.head.toUpperCase(), c: G2F.zone }], 34, 25, g2FitFont(g, [d.head.toUpperCase()], 700, 13, false, W - 34 - R - lw - 12 - segs * 22 - 12), G2F.zone, W - 34 - R - lw - 12 - segs * 22 - 12); g.letterSpacing = "0px";
      let cy = 38;
      if (welH) { g2Rich(g, [{ t: d.welcome, c: G2F.zone }], 24, cy + 22, g2Font(700, 14), G2F.zone, W - 48); cy += welH; }
      if (d.flash) {
        g2rr(g, 8, cy + 8, W - 16, flashH - 8, 10, "rgba(70,210,110,0.18)", "rgba(70,210,110,0.7)", 1.4);
        g2Tick(g, 20, cy + 16, 26, "done");
        const uW = d.flash.you ? g2UndoPill(g, W - 24, cy + 18) : 0;
        if (d.flash.you) box = [20, cy + 16, 26, 26];
        const chipW = !uW && d.flash.chip ? g2Chip(g, d.flash.chip, W - 24, cy + 18) : 0;
        const fw = d.flash.you ? "Step done  " : "Done  ";
        g2Rich(g, [{ t: fw, c: G2F.done }, d.flash.text], 58, cy + 36, g2FitFont(g, [fw, d.flash.text], 700, 16, true, W - 58 - 30 - chipW - uW), G2F.text, W - 58 - 30 - chipW - uW);
        cy += flashH;
      }
      if (wayH) {
        g.font = g2Font(700, 11); g.letterSpacing = "1.5px"; g.fillStyle = G2F.muted; g.fillText("ON THE WAY", 38, cy + 24); g.letterSpacing = "0px";
        d.side.forEach((t, i) => {
          const y = cy + 30 + i * 26 + 16;
          g.save(); g.translate(46, y - 5); g.rotate(Math.PI / 4); g.fillStyle = G2F.now; g.fillRect(-3.5, -3.5, 7, 7); g.restore();
          g2Rich(g, [t], 60, y, g2Font(500, 15), G2F.text, W - 60 - 20);
        });
        cy += wayH;
      }
      g2rr(g, 8, cy + 8, W - 16, nowH - 12, 10, G2F.nowFill);
      g.save(); g.beginPath(); g.roundRect(8, cy + 8, W - 16, nowH - 12, 10); g.clip(); g.fillStyle = G2F.now; g.fillRect(8, cy + 8, 3, nowH - 12); g.restore();
      const s = 36, tx = 24 + s + 18;
      g2Tick(g, 24, cy + 22, s, d.travel ? "travel" : d.gold ? "now" : "nowfaint"); if (!d.travel) box = [24, cy + 22, s, s];
      g.font = g2Font(700, 12); g.fillStyle = G2F.muted; g.fillText("NOW", tx, cy + 34);
      const size = g2Fit(g, d.step, 800, 24, 17, W - tx - 24);
      g.save(); if (!d.gold) g.globalAlpha = 0.78;
      g2Rich(g, d.parts, tx, cy + 64, g2Font(800, size, true), G2F.text, W - tx - 24);
      g.restore();
      if (chipH) {
        const txt = d.gem ? d.gem.text : d.chip, col = d.gem ? d.gem.colour : G2F.perm;
        g.font = g2Font(700, 12.5); const cw2 = Math.min(W - tx - 24, g.measureText(txt).width + 20);
        const rgb = col.slice(1).match(/../g).map((x) => parseInt(x, 16)).join(",");
        g2rr(g, tx, cy + 74, cw2, 21, 10.5, "rgba(" + rgb + ",0.12)", col, 1);
        g2Rich(g, [{ t: txt, c: col }], tx + 10, cy + 89, g2Font(700, 12.5), col, cw2 - 18);
      }
      clicks.forEach((c2, i) => g2Rich(g, [c2], tx, cy + 86 + chipH + i * clickH, g2Font(600, 14), G2F.text, W - tx - 24));
      const subW = W - tx - 24, subFit = (t) => { for (let z = 13; z >= 11; z -= 0.5) { g.font = g2Font(500, z); if (g.measureText(t).width <= subW) return z; } return 0; };
      let subT = String(d.sub || ""), subS = subFit(subT);
      while (!subS && subT.split(" · ").length > 2) { const ps = subT.split(" · "); ps.splice(ps.length - 2, 1); subT = ps.join(" · "); subS = subFit(subT); }
      if (!subS) subS = 11;
      g2Rich(g, [subT], tx, cy + 86 + chipH + clicks.length * clickH, g2Font(500, subS), G2F.muted, W - tx - 24);
      cy += nowH;
      if (pasH) {
        g2rr(g, 8, cy + 2, W - 16, pasH - 8, 8, "rgba(232,184,74,0.16)", G2F.now, 1.2);
        const by = cy + 2 + (pasH - 8) / 2, badge = "+" + d.pasRow.n;
        g.font = g2Font(800, 12); const bw = g.measureText(badge).width + 10;
        g2rr(g, 20, by - 10, bw, 20, 4, G2F.now); g.fillStyle = "#1A1208"; g.fillText(badge, 25, by + 4);
        const node = g2PointNode(d.pasRow), lab = "Skill Point" + (d.pasRow.n > 1 ? "s" : "") + (node ? ":  " : "");
        const parts = [{ t: lab, c: G2F.now }].concat(node ? [{ t: node, c: G2F.text }] : []);
        g2Rich(g, parts, 20 + bw + 10, by + 5, g2Font(700, 14.5, true), G2F.text, W - 20 - bw - 10 - 20);
        cy += pasH;
      }
      if (optH) {
        d.opt.forEach((t, i) => {
          const y = cy + 8 + i * 26 + 17;
          g.save(); g.translate(38, y - 5); g.rotate(Math.PI / 4); g.strokeStyle = G2F.now; g.lineWidth = 1.3; g.strokeRect(-3.5, -3.5, 7, 7); g.restore();
          g.font = g2Font(700, 11); g.letterSpacing = "1.2px"; g.fillStyle = G2F.now; g.fillText("OPTIONAL", 52, y - 1); const lw = g.measureText("OPTIONAL").width; g.letterSpacing = "0px";
          g2Rich(g, [t], 52 + lw + 12, y, "italic " + g2Font(400, 14.5), G2F.muted, W - 52 - lw - 12 - 20);
        });
        cy += optH;
      }
      d.rows.forEach((x) => {
        const quiet = !x.done && g2Auto(x.job);
        g2Tick(g, 30, cy + 7, 22, x.done ? "done" : x.job.type === "go" ? "travel" : quiet ? "faint" : "todo");
        g.save(); if (x.done) g.globalAlpha = 0.55; else if (quiet) g.globalAlpha = 0.72;
        const opt = g2IsOpt(x.job) && !x.done ? [{ t: "Optional · ", c: G2F.muted }] : [];
        let rw = g2Words(x.job);
        g.font = g2Font(500, 15.5);
        if (g.measureText((opt.length ? "Optional · " : "") + rw).width > W - 66 - 20 && rw.indexOf(": ") > 0) rw = rw.slice(0, rw.indexOf(": "));
        const rsz = g2Fit(g, (opt.length ? "Optional · " : "") + rw, 500, 15.5, 12, W - 66 - 20);
        const ww = g2Rich(g, opt.concat(g2Parts(x.job, rw)), 66, cy + 24, g2Font(500, rsz), G2F.text, W - 66 - 20);
        if (x.done) { g.strokeStyle = G2F.text; g.lineWidth = 1.3; g.beginPath(); g.moveTo(66, cy + 19); g.lineTo(66 + ww, cy + 19); g.stroke(); }
        g.restore();
        cy += rowH;
      });
    };
  }
  const foot = !strip && typeof g2xFoot === "function" ? g2xFoot(d, compact, W) : null;
  const c = document.createElement("canvas");
  c.width = Math.round((W + M * 2) * k); c.height = Math.round((H + (foot ? foot.h : 0) + M * 2) * k);
  const g = c.getContext("2d");
  g.scale(k, k); g.translate(M, M); g.textBaseline = "alphabetic"; g.textAlign = "left";
  g2UndoRect = null;
  draw(g);
  if (foot) foot.draw(g, H);
  post({ type: "g2card", png: c.toDataURL("image/png"), scale: k, box: box ? box.map((n, i) => Math.round((n + (i < 2 ? M : 0)) * k)) : null, undo: g2UndoRect,
    grip: (strip ? [17 - 14 + M, 19 - 14 + M, 28, 28] : [(compact ? 15 : 17) - 14 + M, (compact ? H - 29 : 19) - 14 + M, 28, 28]).map((n) => Math.round(n * k)),
    close: (strip ? [W - 19 - 14 + M, 19 - 14 + M, 28, 28] : [W - (compact ? 16 : 19) - 14 + M, (compact ? 16 : 19) - 14 + M, 28, 28]).map((n) => Math.round(n * k)) });
}
const g2SendOverlayBase = sendOverlay;
sendOverlay = function () { g2SendOverlayBase(); try { g2SendCard(); } catch (e) {  } };

function g2Button(text, cls, f) { const b = h("button", cls, text); b.type = "button"; b.addEventListener("click", f); return b; }
function g2FirstRun() {
  if (!G2.g || G2.opts.asked) return;
  G2.opts.asked = true;
  const mode = g2Off(G2.opts.mode0) ? "speedrun" : G2.opts.mode0 || G2.opts.mode || "speedrun";
  const where = typeof fmWhereChosen === "function" && fmWhereChosen() ? fmWhereNow() : "both";
  if (typeof fmWhereSet === "function") fmWhereSet(where);
  G2.opts.mode0 = mode; g2Mode(G2.opts, mode); g2SetOpt("asked", true);
  drawGuide();
  try { if (typeof sendOverlay === "function") sendOverlay(); } catch (e) {  }
  try { if (typeof drawZone === "function" && state.zone) drawZone(); } catch (e) {  }
  post({ type: "g2log", text: "Guide: started by itself (" + mode + ", " + where + ")" });
}
function g2FirstZone(area) {
  if (G2.opts.asked || !area) return;
  if (!G2.g) { setTimeout(() => g2FirstZone(area), 1000); return; }
  g2FirstRun();
}
(function g2FirstRunStart() { const t = setInterval(() => { if (G2.opts.asked) { clearInterval(t); return; } if (G2.g) { clearInterval(t); g2FirstRun(); } }, 500); })();
function g2Choice(label, options, value, set) {
  const row = h("div", "g2-choice"), sw = h("div", "mode-switch g2-switch");
  if (label) row.append(h("span", "g2-choice-label", label));
  sw.setAttribute("role", "group");
  options.forEach(([v, text]) => { sw.append(g2Button(text, "mode" + (v === value ? " on" : ""), () => { set(v); })); });
  row.append(sw);
  return row;
}
function g2SetOpt(k, v) {
  const o = G2.opts;
  if (k === "mode") g2Mode(o, v);
  else if (k === "expert") g2Mode(o, v === true ? (o.mode === "speedrun" ? "speedrun" : "expert") : "beginner");
  else if (k === "route") g2Mode(o, v === "speedrun" ? "speedrun" : o.mode === "speedrun" ? "expert" : o.mode);
  else { o[k] = v; g2Mode(o); }
  g2KeepOpts();
  if (G2.g && !G2.g.g3 && (G2.g.state.list === "speed") !== (G2.opts.route === "speedrun") && G2.route && G2.route.speedJobs) G2.g = fmGuide2Core.make(G2.route, G2.g.state, G2.opts);
  else if (G2.g) G2.g.setOpts(G2.opts);
  G2.last = "?"; g2Changed(); }
function g2KeyRow(which, label) {
  const row = h("div", "g2-key");
  row.append(h("span", "g2-choice-label", label), g2Keycaps(which));
  return row;
}
const G2_ACTS = ["done", "undo", "hide"];
G2.keyHover = null; G2.keyFlash = {};
function g2KeyParts(k) {
  if (!k || !k.vk || !k.name) return [];
  const m = k.mods | 0, parts = [];
  if (m & 1) parts.push("Ctrl");
  if (m & 2) parts.push("Shift");
  if (m & 4) parts.push("Alt");
  parts.push(String(k.name).replace(/^((Ctrl|Shift|Alt)\+)+/, "") || String(k.name));
  return parts;
}
function g2KeyLabel(e) {
  const c = e.keyCode;
  if (c === 0xC0) return "~";
  if ((c >= 0x30 && c <= 0x39) || (c >= 0x41 && c <= 0x5A)) return String.fromCharCode(c);
  if (c >= 0x70 && c <= 0x87) return "F" + (c - 0x6F);
  if (c >= 0x60 && c <= 0x69) return "Num " + (c - 0x60);
  const named = { 9: "Tab", 13: "Enter", 19: "Pause", 20: "Caps Lock", 32: "Space", 33: "Page Up", 34: "Page Down", 35: "End", 36: "Home", 37: "Left", 38: "Up", 39: "Right", 40: "Down", 45: "Insert", 46: "Delete" };
  if (named[c]) return named[c];
  return e.key.length === 1 ? e.key.toUpperCase() : e.key;
}
function g2CapsInto(el, which) {
  el.textContent = "";
  const parts = g2KeyParts((G2.keys || {})[which]);
  if (!parts.length) { el.append(h("span", "g2-kc none", "No Key Set")); return; }
  parts.forEach((p, i) => { if (i) el.append(h("span", "g2-kc-plus", "+")); el.append(h("span", "g2-kc", p)); });
}
function g2KeyTarget(el, which, draw) {
  el.dataset.which = which;
  el.classList.add("g2-keyhover");
  el._fill = () => {
    const listen = G2.keyHover === which && el.matches(":hover");
    el.classList.toggle("listen", listen);
    draw(listen, (G2.keyFlash[which] || 0) > Date.now());
  };
  el.addEventListener("mouseenter", () => { G2.keyHover = which; try { window.focus(); } catch (e) {  } el._fill(); });
  el.addEventListener("mouseleave", () => { if (G2.keyHover === which) G2.keyHover = null; el._fill(); });
  el._fill();
  requestAnimationFrame(() => { if (G2.keyHover === which && el.isConnected) el._fill(); });
}
function g2Keycaps(which) {
  const box = h("div", "g2-keycaps"), caps = h("span", "g2-kc-row");
  box.title = "Hover and press a key to change it. Backspace clears it, Esc cancels";
  box.append(caps, h("span", "g2-kc-ask", "Press a Key to Change"));
  g2KeyTarget(box, which, (listen, set) => { box.classList.toggle("set", set); g2CapsInto(caps, which); });
  return box;
}
function g2KeyButton(which, words, cls, f) {
  const a = h("div", "g2-act"), b = g2Button(words, cls, f);
  a.append(b);
  return a;
}
const G2_PICTURE_VK = 124;
function g2DropPictureKey() {
  const keys = {};
  Object.keys(G2.keys || {}).forEach((o) => { const k = G2.keys[o]; if (k && k.vk === G2_PICTURE_VK) keys[o] = { vk: 0, mods: 0, name: "" }; });
  if (!Object.keys(keys).length) return;
  G2.keys = Object.assign({}, G2.keys, keys);
  try { post({ type: "g2keysset", keys }); } catch (e) {  }
}
function g2KeyHovering() {
  const which = G2.keyHover;
  if (!which) return false;
  if (typeof document === "undefined" || typeof document.querySelectorAll !== "function") return true;
  const on = [...document.querySelectorAll('.g2-keyhover[data-which="' + which + '"]')].some((b) => b.isConnected && b.matches(":hover"));
  if (!on) G2.keyHover = null;
  return on;
}
function g2KeycapsRefresh() { document.querySelectorAll(".g2-keyhover").forEach((b) => { if (b._fill) b._fill(); }); }
window.addEventListener("keydown", (e) => {
  const which = G2.keyHover;
  if (!which) return;
  if (![...document.querySelectorAll('.g2-keyhover[data-which="' + which + '"]')].some((b) => b.matches(":hover"))) { G2.keyHover = null; g2KeycapsRefresh(); return; }
  e.preventDefault(); e.stopPropagation(); e.stopImmediatePropagation();
  if (["Control", "Shift", "Alt", "Meta", "AltGraph", "OS"].includes(e.key) || e.repeat || e.keyCode === G2_PICTURE_VK) return;
  if (e.key === "Escape") { G2.keyHover = null; g2KeycapsRefresh(); return; }
  const none = { vk: 0, mods: 0, name: "" }, keys = {};
  if (e.key === "Backspace") keys[which] = none;
  else {
    const mods = (e.ctrlKey ? 1 : 0) | (e.shiftKey ? 2 : 0) | (e.altKey ? 4 : 0);
    const name = (e.ctrlKey ? "Ctrl+" : "") + (e.shiftKey ? "Shift+" : "") + (e.altKey ? "Alt+" : "") + g2KeyLabel(e);
    keys[which] = { vk: e.keyCode, mods, name };
    G2_ACTS.forEach((o) => { const k = (G2.keys || {})[o]; if (o !== which && k && k.vk === e.keyCode && (k.mods | 0) === mods) keys[o] = none; });
  }
  const until = Date.now() + 1000;
  G2.keys = Object.assign({}, G2.keys, keys);
  Object.keys(keys).forEach((o) => { G2.keyFlash[o] = until; });
  post({ type: "g2keysset", keys });
  g2KeycapsRefresh();
  setTimeout(g2KeycapsRefresh, 1050);
}, true);

function g2DrawSettings() {
  const page = $("page-guide");
  if (!page || !G2.g || !g2Poe2()) { const old = $("g2-settings"); if (old) old.classList.add("hidden"); return; }
  let set = $("g2-settings");
  if (!set) { set = h("div", "panel"); set.id = "g2-settings"; page.append(set); }
  set.classList.remove("hidden");
  set.textContent = "";
  set.append(h("div", "panel-title", "Guide settings"));
  set.append(g2Choice("Card on the game", [["detailed", "Detailed"], ["compact", "Compact"]], G2.opts.size, (x) => g2SetOpt("size", x)));
  set.append(g2Choice("Zone plan size", [["fixed", "Fixed Size"], ["fit", "Fits the Zone"]], G2.opts.planSize || "fixed", (x) => g2SetOpt("planSize", x)));
  const over = h("div", "g2-key");
  over.append(h("span", "g2-choice-label", "Start over"));
  over.append(g2Button(G2.overArmed ? "Click Again to Clear Every Tick" : "Start Over", "chip", () => {
    if (!G2.overArmed) { G2.overArmed = true; setTimeout(() => { G2.overArmed = false; drawGuide(); }, 4000); drawGuide(); return; }
    G2.overArmed = false; G2.at = null; g2Use(true);
    state.zone = null; state.zoneMiss = null; state.zsteps = []; state.zoneIdle = "Waiting for a zone";
    g2Keep(); G2.last = "?"; g2Redraw(); drawZone(); sendOverlay();
  }));
  set.append(over);
  set.append(h("div", "g2-sub", "Alt and drag moves the card or the plan on the game. Alt and the wheel sizes it"));
}
function g2Draw() {
  g2DropPictureKey();
  const box = $("guide-card");
  if (!box) return;
  box.textContent = "";
  box.classList.toggle("hidden", !guide.on);
  if (guideSwitch) guideSwitch();
  if (!guide.on) return;
  if (!G2.g) { box.append(h("div", "panel-title", "Leveling Guide"), h("div", "g2-sub", "Loading the route")); return; }
  if (!G2.opts.asked) { g2FirstRun(); return; }
  const L = g2Lines(), v = L.v, cur = v.cur;
  const head = h("div", "panel-title");
  const hz = v.here || (cur ? cur.zone : ""), hzJob = hz ? G2.g.jobs.find((j) => j.zone === hz) : null, hAct = hzJob ? hzJob.act : cur ? cur.act : 0;
  const hLab = (hzJob && hzJob.actLabel) || (cur && cur.actLabel) || "";
  head.append(h("span", "", "Leveling Guide"), h("span", "sm-sub", hAct ? (hLab || (hAct > 4 ? "Interludes" : "Act " + hAct)) + " · " + g2ZoneName(hz) + (hLab ? " · Being written live" : "") : ""));
  const modes = h("span", "g2-modes");
  G2_MODES.forEach(([m, label, title]) => {
    const on = G2.opts.mode === m;
    const b = g2Button(label, "btn fm-small-btn g2-tips g2-level" + (on ? " on" : "") + (g2Off(m) ? " g2-off" : ""), () => { if (!on) { g2TraceClick("mode"); g2SetOpt("mode", m); } });
    if (g2Off(m)) b.disabled = true;
    b.setAttribute("aria-pressed", on ? "true" : "false");
    b.title = title;
    modes.append(b);
  });
  head.append(modes);
  box.append(head);
  const pas = g2PassiveInfo(v);
  if (pas) {
    const row = h("div", "g2-pas"), words = g2PointsWords(pas), badge = "+" + pas.n;
    row.append(h("span", "g2-pas-n", badge), h("span", "g2-pas-lab", words.slice(badge.length + 1).replace(/:.*$/, "") + (pas.pick ? ":" : "")));
    if (pas.pick) row.append(h("span", "g2-pas-pick", words.slice(words.indexOf(": ") + 2)));
    box.append(row);
  }
  if (v.hidden || g2AnyClosed()) {
    const off = h("div", "g2-warn", v.hidden ? "Overlays hidden" : "An overlay is closed");
    off.append(g2Button("Show Overlays", "chip", () => g2HideKey("button")));
    box.append(off);
  }
  const now = h("div", "g2-now");
  now.style.borderLeftColor = L.colour;
  if (L.welcome) now.append(h("div", "g2-welcome", L.welcome));
  if (L.flash) now.append(h("div", "g2-flash", "✓ " + L.flash));
  if ((L.warns || []).length) {
    const wl = h("div", "g2-warn", L.warns[0] + (L.warns.length > 1 ? " +" + (L.warns.length - 1) + " more" : "")), id = (v.warns[0] || {}).id;
    wl.append(g2Button("Used It", "chip", () => { G2.g.tick(id, true); g2Changed(); }));
    now.append(wl);
  }
  if (L.flask) { const fl = h("div", "g2-warn", L.flask); fl.append(g2Button("Done", "chip", () => { g2FlaskDone(); g2Changed(); })); now.append(fl); }
  if (L.dir) now.append(h("div", "g2-dir", L.dir));
  const stepRow = h("div", "g2-step" + (L.auto && !v.fight ? " g2-quiet" : "") + (v.picked ? " g2-picked" : ""));
  const travelRow = v.mode === "portal" || v.mode === "back" || (cur && v.mode === "job" && !v.fight && cur.type === "go");
  if (travelRow) stepRow.append(h("span", "g2-travel", "➜"));
  else if (cur && v.mode === "job") {
    const tb = h("input", "g2-box" + (L.auto ? " faint" : " gold")); tb.type = "checkbox";
    tb.addEventListener("change", () => { G2.g.done(); g2Changed(); });
    stepRow.append(tb);
  }
  if (L.opt || v.picked) stepRow.append(h("span", "g2-optdia", v.picked ? "◆" : "◇"), h("span", "g2-optlab", "OPTIONAL"));
  const words = h("span", "", L.step);
  if (v.picked) { words.title = "Click to let it go"; words.addEventListener("click", () => { G2.g.togglePick(G2.g.state.pick); G2.last = "?"; g2Changed(); }); }
  stepRow.append(words);
  now.append(stepRow);
  const ownName = cur && v.mode === "job" && cur.type === "use" && /^Right-click the (Uncut|Gembloom)/.test(cur.text || "") && cur.build && G2B_GEM[cur.build.kind] && typeof g2bGemName === "function" && !G2.opts.expert ? g2bGemName(cur) : "";
  if (ownName) {
    const row = h("div", "g2-chips");
    row.append(g2Button("Have It", "chip", () => { g2TraceClick("haveit"); g2bOwn(ownName); G2.last = "?"; g2Changed(); }));
    row.title = "You made " + ownName.replace(/ > .*$/, "") + " already: the guide names the next gem you need";
    now.append(row);
  }
  if (v.mode === "ask") {
    const yn = h("div", "g2-buttons");
    yn.append(g2Button("Yes", "btn primary", () => { G2.g.answer(true); g2Changed(); }), g2Button("Not Yet", "btn", () => { G2.g.answer(false); g2Changed(); }));
    now.append(yn);
  }
  (L.clicks || []).forEach((c) => now.append(h("div", "g2-build", c)));
  if ((L.side || []).length && !v.fight) {
    const way = h("div", "g2-way");
    way.append(h("div", "g2-way-label", "On the way"));
    L.side.forEach((s2) => way.append(h("div", "g2-way-line", s2)));
    box.append(way);
  }
  if (L.build) now.append(h("div", "g2-build", L.build));
  if (L.chip || L.count) {
    const row = h("div", "g2-chips");
    if (L.chip) { const c = h("span", "g2-reward", L.chip.text); if (L.chip.colour) { c.style.color = L.chip.colour; c.style.borderColor = L.chip.colour; } row.append(c); }
    if (L.count) row.append(h("span", "g2-count", L.count));
    now.append(row);
  }
  if (L.sub) now.append(h("div", "g2-warn", L.sub));
  const optl = g2OptLines();
  if (optl.length && !v.fight) {
    const wrap = h("div", "g2-optlines");
    optl.forEach((x) => {
      const line = h("div", "g2-optline");
      line.title = "Pick it: the guide leads you there";
      if (G2.opts.mode === "beginner") line.append(h("span", "g2-optdia", "○"), h("span", "g2-opttext", x.job ? g2Words(x.job) : x.text));
      else line.append(h("span", "g2-optdia", "◇"), h("span", "g2-optlab", "OPTIONAL"), h("span", "g2-opttext", x.text));
      line.addEventListener("click", () => { G2.g.togglePick(x.id); G2.last = "?"; g2Changed(); });
      wrap.append(line);
    });
    now.append(wrap);
  }
  const lv = g2LevelLine(v);
  if (lv.text) now.append(h("div", lv.warn ? "g2-warn" : "g2-then", lv.text));
  const bossList = !!cur && cur.type === "kill" && !!cur.boss && typeof g2xTips === "function" && g2xTips(cur).length > 0;
  if (G2.opts.mode === "speedrun" && cur && cur.speedTip && v.mode === "job") now.append(h("div", "g2-tip", cur.speedTip));
  if (v.tip && !bossList) { const tip = h("div", "g2-tip"); tip.append(h("span", "", v.tip), g2Button("Got it", "chip", () => { G2.g.tipSeen(cur.id); g2Changed(); })); now.append(tip); }
  const basic = g2Basics(v)[0];
  if (basic) { const tip = h("div", "g2-tip"); tip.append(h("span", "", basic.text), g2Button("Got it", "chip", () => { G2.g.tipSeen(basic.id); g2Changed(); })); now.append(tip); }
  if (L.then) now.append(h("div", "g2-then", L.then));
  const keys = h("div", "g2-buttons");
  keys.append(g2KeyButton("undo", "Undo Last Step", "btn", () => { g2TraceClick("undo"); G2.g.undo(); g2Changed(); }));
  keys.append(g2KeyButton("hide", v.hidden || g2AnyClosed() ? "Show Overlays" : "Hide Overlays", "btn", () => { g2TraceClick("hide"); g2HideKey("button"); }));
  now.append(keys);
  box.append(now);
  if (v.behind.length) {
    const b = h("details", "g2-fold"); b.open = v.behind.some((j) => j.zone === v.here);
    b.append(h("summary", "", "Left behind: " + v.behind.length));
    v.behind.slice(-12).forEach((j) => { const row = h("div", "g2-row"), box2 = h("input", ""); box2.type = "checkbox"; box2.addEventListener("change", () => { G2.g.tick(j.id, box2.checked); g2Changed(); }); const words = h("span", "", j.text); row.append(box2, words, h("span", "g2-rowzone", g2ZoneName(j.zone))); b.append(row); });
    box.append(b);
  }
  const ref = h("details", "g2-fold"); ref.open = G2.refOpen === true;
  ref.addEventListener("toggle", () => { G2.refOpen = ref.open; });
  ref.append(h("summary", "", "Steps in this zone"));
  const start = v.seg, end = G2.g.shownEnd(v.seg);
  let rows = G2.g.list().slice(start, Math.min(end + 1, G2.g.jobs.length));
  if (v.here && v.here !== v.zone) {
    rows = rows.filter((x) => x.job.zone === v.here && x.job.type !== "go");
    if (!rows.length) ref.append(h("div", "g2-row g2-quiet", "Nothing to do in " + g2ZoneName(v.here)));
  }
  const seenChain = new Set();
  rows.forEach((x) => {
    if (x.gone) return;
    if (x.out) return;
    if (x.job.attack && g2ArmsFor().out) return;
    if (x.job.side) { ref.append(h("div", "g2-row g2-quiet", "On the way · " + g2Words(x.job) + (x.done ? " ✓" : ""))); return; }
    const ch = G2.g.chainOf(x.job);
    if (ch) { if (seenChain.has(ch)) return; seenChain.add(ch); const line = (G2.g.optLines().find((o) => o.id === ch) || {}).text; if (line) { ref.append(h("div", "g2-row g2-quiet", "Optional · " + line)); return; } }
    const j = x.job, quiet = G2.g.auto(j), row = h("div", "g2-row" + (x.out ? " out" : "") + (x.done ? " done" : quiet ? " g2-quiet" : "")), box2 = h("input", "g2-box" + (quiet ? " faint" : " gold"));
    box2.type = "checkbox"; box2.checked = !!x.done; box2.disabled = !!x.out || (j.type === "go" && !!x.done);
    box2.addEventListener("change", () => { G2.g.tick(j.id, box2.checked); g2Changed(); });
    const tag = x.out || g2RowTag(j);
    let words = g2IsOpt(j) && j.line ? g2ArmsLine(j, j.line) : g2Words(j);
    const tail = /^Permanent: (.+)$/.exec(tag || "");
    if (tail && words.endsWith(": " + tail[1])) words = words.slice(0, -(tail[1].length + 2));
    const wordsEl = h("span", "", words);
    const lead = j.type === "go" ? h("span", "g2-travel" + (x.done ? " done" : ""), x.done ? "✓" : "➜") : box2;
    row.append(lead, wordsEl, h("span", "g2-rowzone" + (!x.out && /^Permanent: /.test(tag) ? " g2-reward" : ""), tag));
    ref.append(row);
  });
  box.append(ref);
  g2Dedupe(now);
}
function g2Dedupe(el) {
  try {
    const seen = new Set();
    Array.from(el.children || []).forEach((c) => {
      if (!/\b(g2-warn|g2-tip|g2-build|g2-then|g2x-item)\b/.test(c.className || "")) return;
      const t = String(c.textContent || "").replace(/(Got it|Used It|Done)$/, "").trim();
      if (!t) return;
      if (seen.has(t)) c.remove(); else seen.add(t);
    });
  } catch (e) {  }
}
const g2DrawGuideBase = drawGuide;
drawGuide = function () { if (g2Poe2()) { try { if (g2TargetFollowsStep() && state.zone) drawZone(); } catch (e) {  } try { g2Draw(); } catch (e) {  } try { g2DrawSettings(); } catch (e) {  } return; } return g2DrawGuideBase.apply(this, arguments); };

if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || !m.type) return;
    if (m.type === "area" && (m.game || "") === "poe2") {
      try { g2FirstZone(m.area); } catch (e) {  }
      if (g2AnyClosed()) { G2.closed = {}; G2.last = "?"; setTimeout(() => { try { sendOverlay(); } catch (err) {  } }, 0); }
      setTimeout(() => {
        g2Use(false);
        if (!G2.g) return;
        const area = (G2.route.alias && G2.route.alias[m.area]) || m.area;
        if (G2.afterSelect) {
            G2.afterSelect = false;
            const act = (a) => String(a || "").split("_")[0];
            const at = G2.g.state.here ? G2.g.state.here.area : null;
            const mine = !!at && (at === area || (G2.g.isTown(area) && act(at) === act(area)));
            if (!mine) {
              let other = null, n = 0;
              try {
                Object.keys(localStorage).filter((k) => k.indexOf("g2:") === 0 && k !== "g2:" + G2.who).forEach((k) => {
                  const s = JSON.parse(localStorage.getItem(k) || "null");
                  if (s && s.here && s.here.area === area) { other = { who: k.slice(3), state: s }; n++; }
                });
              } catch (e) { other = null; }
              if (other && n === 1) { G2.who = other.who; G2.g = fmGuide2Core.make(G2.route, other.state, G2.opts); G2.heldFor = other.who; }
              else if (at) { G2.who = "_unknown"; G2.g = fmGuide2Core.make(G2.route, null, G2.opts); G2.heldFor = "_unknown"; }
            } else {
              try { G2.unsure = { who: G2.who, state: JSON.stringify(G2.g.state) }; } catch (e) { G2.unsure = null; }
            }
        }
        G2.at = { area, seed: m.seed === undefined ? 0 : m.seed, level: m.level || 0 };
        G2.zoneBy = G2.mapAt && Date.now() - G2.mapAt <= 10000 ? "waypoint" : "walk";
        const cameFrom = G2.g.state.here;
        try { g2LastLoad(); } catch (err) {  }
        G2.g.zoneIn(area, G2.at.seed, G2.at.level, G2.zoneBy);
        if (m.area !== area && G2.g.rawIn) G2.g.rawIn(m.area);
        try { const s = cameFrom && G2.zoneBy === "walk" && /^G[24]_town$/.test(area) && !G2.g.isTown(cameFrom.area) && fmSpots[cameFrom.area + "|" + cameFrom.seed]; if (s && s.deep && Date.now() - s.t < 60000) { G2.g.state.here.port = cameFrom.area; post({ type: "g2log", text: "Guide3 town trip: by Portal from " + cameFrom.area + " (" + s.deep + " from any way out)" }); } } catch (err) {  }
        try { g2PlaceIn(cameFrom, area, String(G2.at.seed), G2.zoneBy); } catch (err) {  }
        try { g2FlaskZone(area); } catch (err) {  }
        g2Changed();
        G2.mapAt = 0;
      }, 0);
    } else if (m.type === "zone" && m.game === "poe2" && m.data && m.data.area) {
      setTimeout(() => {
        g2Use(false);
        if (!G2.g) return;
        const area = (G2.route.alias && G2.route.alias[m.data.area]) || m.data.area;
        if (G2.g.state.here && G2.g.state.here.area === area) return;
        G2.at = { area, seed: m.seed === undefined ? 0 : m.seed, level: m.data.level || 0 };
        G2.g.zoneIn(area, G2.at.seed, G2.at.level);
        g2Changed();
      }, 0);
    } else if (m.type === "fmlog2" && g2Poe2()) {
      if (!G2.g) { (G2.early = G2.early || []).push(m); if (G2.early.length > 300) G2.early.shift(); return; }
      g2LogEvent(m);
    } else if (m.type === "fmchar2" && typeof m.name === "string") {
      let lower = false;
      if (m.name && typeof m.level === "number" && m.level > 0) {
        try {
          const k = "g2lvl:" + m.name, before = parseInt(localStorage.getItem(k) || "0", 10) || 0;
          lower = m.live === true && before > 0 && m.level < before;
          localStorage.setItem(k, String(m.level));
          if (lower) {
            localStorage.removeItem("g3res:" + m.name); localStorage.removeItem("g2:" + m.name); localStorage.removeItem("g2Last:" + m.name); post({ type: "g2save", name: m.name, state: {} });
            try {
              if (typeof fmGems === "object" && fmGems && fmGems.pickBy && fmGems.pickBy[m.name]) { delete fmGems.pickBy[m.name]; localStorage.setItem("fmGemsPickByChar", JSON.stringify(fmGems.pickBy)); }
              if (typeof fmGemsOffered === "object" && fmGemsOffered && fmGemsOffered[m.name]) { delete fmGemsOffered[m.name]; localStorage.setItem("fmGemsStarterOffered", JSON.stringify(fmGemsOffered)); }
            } catch (e2) {  }
            post({ type: "g2log", text: "Character: new character detected under reused name " + m.name + " (level " + m.level + ", the old one was " + before + "): its guide place, race, missed rewards and build pick wiped" });
          }
        } catch (e) { lower = false; }
      }
      setTimeout(() => {
        const was = G2.who;
        if (lower && G2.who === m.name) { G2.g = null; G2.who = null; }
        g2Use(!!m.fresh);
        if (m.fresh && G2.g && G2.at) { G2.g.zoneIn(G2.at.area, G2.at.seed, G2.at.level); g2Keep(); }
        else if (!m.fresh && G2.g && G2.who !== was && G2.at && (!G2.g.state.here || G2.g.state.here.area !== G2.at.area || String(G2.g.state.here.seed) !== String(G2.at.seed))) { G2.g.zoneIn(G2.at.area, G2.at.seed, G2.at.level); g2Changed(); }
        if (m.live === true && m.name === G2.who) G2.unsure = null;
        if (G2.g && (m.fresh || m.name === G2.who)) {
          try { g2bLevelSeen(m.level || 0, !!m.fresh, m.live === true); if (m.live === true && !m.fresh) g2TraceLog({ kind: "level", n: m.level || 0 }, null); } catch (err) {  }
          try { g2FlaskLevel(m.level || 0, m.live === true); } catch (err) {  }
        }
        g2Redraw();
      }, 0);
    } else if (m.type === "fmstate") { window.fmPlay = !!m.play;
    } else if (m.type === "g2aside") {
      if (g2Tracing()) post({ type: "g2trace", line: { ts: new Date().toISOString(), who: G2.who, ev: "aside", why: m.why, panels: m.panels, card: !!m.card, plan: !!m.plan } });
    } else if (m.type === "g2tickbox" && g2On()) {
      if (G2.flash && G2.flash.you && Date.now() < G2.flashUntil) return;
      g2TraceClick("box"); G2.g.done(); g2Changed();
    } else if (m.type === "g2undo" && g2On()) {
      g2TraceClick("undo"); G2.g.undo(); G2.flashUntil = 0; g2Changed();
    } else if (m.type === "g2close" && g2Poe2() && (m.which === "card" || m.which === "plan" || m.which === "clock" || m.which === "warn" || m.which === "race")) {
      if (m.which === "clock" || m.which === "race") {
        if (m.which === "clock") { const sp = $("sp-ongame"); if (sp) { sp.checked = false; sp.dispatchEvent(new Event("change")); } } else g2RaceSet(false);
        post({ type: "g2log", text: "Overlay: " + m.which + " closed by its X (off until Settings turns it on)" });
        if (typeof fmDevSync === "function") fmDevSync();
        return;
      }
      G2.closed[m.which] = true; G2.last = "?"; post({ type: "g2log", text: "Overlay: " + m.which + " closed by its X (back at the next zone)" }); g2Redraw();
      if (m.which === "warn") { G3W.last = "?"; g3SendWarn(); } else if (m.which === "race") { G3RACE.sent = "?"; g3SendRace(); }
    } else if (m.type === "zoneidle" && typeof m.text === "string" && m.text.indexOf("character select") >= 0) { G2.afterSelect = true; G2.at = null;
    } else if (m.type === "g3guide") { g2TakeGuide(m);
    } else if (m.type === "g2keys" && m.keys) { G2.keys = m.keys; if (g2Poe2()) drawGuide(); }
    else if (m.type === "g2state" && m.name === G2.who && m.state && G2.g && !Object.keys(G2.g.state.done).length) {
      const fixed = g2RepairUndo1(m.state);
      G2.g = fmGuide2Core.make(G2.route, m.state, G2.opts); if (fixed) g2Keep(); g2Redraw();
    } else if (m.type === "overlaysize" && typeof m.card === "number") { G2.cardScale = m.card; G2.last = "?"; g2SendCard(); }
    else if (m.type === "g2gripat" && (m.which === "card" || m.which === "plan")) {
      G2.gripAt = G2.gripAt || {}; G2.gripAt[m.which] = { left: !!m.left, top: !!m.top }; G2.last = "?"; g2Redraw();
    }
  });
}
let g2ToldOn = null;
setInterval(() => { const on = g2On(); if (on !== g2ToldOn) { g2ToldOn = on; post({ type: "g2on", on }); } }, 1000);

(function g2DefaultOn() {
  try { if (localStorage.getItem("g2OnOnce") === null) { localStorage.setItem("g2OnOnce", "1"); localStorage.setItem("fmGuideOn", "1"); guide.on = true; } } catch (e) { guide.on = true; }
})();
(function g2Load() {
  const s = document.createElement("script");
  s.src = "extra/route3.js";
  s.onload = () => {
    G2.route = window.fmRoute3 || null;
    if (!G2.route) return;
    if (g2Poe2()) { guideUseRoute(); g2Use(false); g2Redraw(); }
    post({ type: "g2routeget" });
    post({ type: "g2stepaside", on: G2.opts.stepAside !== false });
    post({ type: "g2keepup", on: G2.opts.stayUp !== false });
  };
  document.head.append(s);
})();

const G2B_NAMES = (() => {
  const out = {};
  Object.entries(window.fmPasNames || {}).forEach(([n, ids]) => ids.split(" ").forEach((id) => { if (!out[id]) out[id] = n; }));
  try { Object.assign(out, JSON.parse(localStorage.getItem("g2PasNames") || "{}")); } catch (e) {  }
  return out;
})();
const G2B_SPIRIT = new Set(["Blasphemy", "Arctic Armour", "Raging Spirits", "Herald of Ash", "Herald of Ice", "Herald of Thunder", "Herald of Plague", "Herald of Blood", "Blink", "Grim Feast",
  "Cast on Shock", "Cast on Freeze", "Cast on Ignite", "Cast on Critical", "Cast on Minion Death", "Cast on Dodge", "Cast on Block", "Cast on Elemental Ailment",
  "Wind Dancer", "Ghost Dance", "Magma Barrier", "Scavenged Plating", "War Banner", "Defiance Banner", "Dread Banner", "Time of Need", "Overwhelming Presence", "Berserk",
  "Attrition", "Combat Frenzy", "Alchemist's Boon", "Plague Bearer", "Withering Presence", "Elemental Invocation", "Elemental Conflux", "Charge Infusion", "Charge Regulation",
  "Sacrifice", "Shard Scavenger", "Reaper's Invocation", "Barrier Invocation", "Lingering Illusion", "Mana Remnants", "Mirage Archer", "Feral Invocation", "Trail of Caltrops",
  "Iron Ward", "Siphon Elements", "Convalescence", "Mantra of Destruction"]);
const G2B_GEM = { skill: 1, support: 1, spirit: 1 };

const G2B_BASE = { Stormweaver: "Sorceress", Chronomancer: "Sorceress", "Disciple of Varashta": "Sorceress", Infernalist: "Witch", "Blood Mage": "Witch", Lich: "Witch",
  Titan: "Warrior", Warbringer: "Warrior", "Smith of Kitava": "Warrior", Deadeye: "Ranger", Pathfinder: "Ranger", Amazon: "Huntress", Ritualist: "Huntress",
  Invoker: "Monk", "Acolyte of Chayula": "Monk", Witchhunter: "Mercenary", "Gemling Legionnaire": "Mercenary", Tactician: "Mercenary", Shaman: "Druid", Oracle: "Druid" };
const G2B_MAIN = { Sorceress: "Intelligence", Witch: "Intelligence", Warrior: "Strength", Ranger: "Dexterity", Huntress: "Dexterity", Monk: "Dexterity", Mercenary: "Strength" };
const G2B_CLS = (() => { try { const o = JSON.parse(localStorage.getItem("g2Class") || "{}"); return o && typeof o === "object" ? o : {}; } catch (e) { return {}; } })();
function g2bClassSeen(name, cls) {
  if (!name || typeof cls !== "string" || !cls || cls.length > 40 || G2B_CLS[name] === cls) return;
  G2B_CLS[name] = cls;
  try { localStorage.setItem("g2Class", JSON.stringify(G2B_CLS)); } catch (e) {  }
}
function g2bClass() { const c = (typeof G2 === "object" && G2 && G2.who && G2B_CLS[G2.who]) || ""; return G2B_BASE[c] || c; }
function g2bPobAttr() {
  try {
    if (g2bOtherClass()) return null;
    const p = g2bPob(), a = p && p.attrs;
    if (!a) return null;
    const list = [["Strength", a.str | 0], ["Dexterity", a.dex | 0], ["Intelligence", a.int | 0]].filter((x) => x[1] > 0).sort((x, y) => y[1] - x[1]);
    return list.length ? list : null;
  } catch (e) { return null; }
}
function g2bAttr() { const p = g2bPobAttr(); return p ? p[0][0] : G2B_MAIN[g2bClass()] || ""; }
function g2bAttrTip() {
  const pob = g2bPobAttr();
  if (pob) return "On an Attribute point pick " + pob[0][0] + ": your build takes it " + pob[0][1] + (pob[0][1] === 1 ? " time" : " times") + (pob.length > 1 ? ", " + pob.slice(1).map((x) => x[0] + " " + x[1]).join(", ") : "");
  const attr = g2bAttr(), cls = g2bClass();
  if (!attr) return "On an Attribute point pick the one your gems ask for: a red number on a gem means it needs more of it";
  let skill = "";
  try { const s = g2bSkills(); skill = s && s.length ? s[0].name : ""; } catch (e) { skill = ""; }
  return "On an Attribute point pick " + attr + ": " + (skill ? skill + " and your other " + cls + " skills need it" : "a " + cls + "'s gems and gear need it");
}

function g2bBx() {
  const st = G2.g.state;
  if (!st.bx || typeof st.bx !== "object") st.bx = {};
  const b = st.bx;
  ["got", "pas", "grant"].forEach((k) => { if (!b[k] || typeof b[k] !== "object") b[k] = {}; });
  if (typeof b.zn !== "number") b.zn = 0;
  return b;
}
function g2bLevel() { return (typeof fmPlannerLevel === "function" && fmPlannerLevel()) || 1; }
function g2bPob() { const m = typeof fmBuild === "object" && fmBuild && fmBuild.m ? fmBuild.m.poe2 : null; return m && m.build && Array.isArray(m.build.groups) ? m.build : null; }
function g2bPlanner() { return typeof fmPlannerBuild === "function" ? fmPlannerBuild() : null; }
function g2bStage() { const b = g2bPlanner(); return b && typeof fmPlannerStage === "function" ? fmPlannerStage(b, g2bLevel()) : null; }
function g2bKey() {
  if (window.fmPack) return "pack";
  if (g2bOtherClass()) return "";
  const b = g2bPlanner();
  if (b) { const s = g2bStage(); return "planner|" + b.key + "|" + (s ? s.name : ""); }
  return g2bPob() ? "pob" : "";
}
function g2bBuildClass() {
  try {
    const b = g2bPlanner();
    if (b && b.ascendancy) return G2B_BASE[b.ascendancy] || b.ascendancy;
    const p = g2bPob();
    if (p) return G2B_BASE[p.ascendancy] || p.className || "";
  } catch (e) {  }
  return "";
}
function g2bOtherClass() {
  const mine = g2bClass(), theirs = g2bBuildClass();
  return !!mine && !!theirs && mine !== theirs;
}
function g2bGone(name) { try { const p = g2bPlanner(), g = fmGemNow(); return !!p && !!g && g.b.key === p.key && fmGemGone(name); } catch (e) { return false; } }
function g2bSkills() {
  if (g2bOtherClass()) return null;
  const level = g2bLevel(), seen = new Set();
  const clean = (list) => list.filter((k) => k && typeof k.name === "string" && k.name && !/ascendancy skill/i.test(k.name) && !seen.has(k.name) && seen.add(k.name))
    .map((k) => ({ name: k.name, from: typeof k.from === "number" ? k.from : 1, supports: (k.supports || []).filter((s) => typeof s === "string" && s) }));
  const pack = typeof fmPackSkills === "function" ? fmPackSkills(level) : null;
  if (pack) return clean(pack);
  if (g2bPlanner()) { const s = g2bStage(); return s ? clean((s.skills || []).filter((k) => k.from <= level && level <= k.to && (k.gem !== false || G2B_SPIRIT.has(k.name)) && !g2bGone(k.name))) : []; }
  const pob = g2bPob();
  if (!pob) return null;
  const out = [];
  pob.groups.forEach((g) => {
    const gems = Array.isArray(g.gems) ? g.gems : [], sup = gems.filter((x) => x && x.support).map((x) => x.name);
    gems.filter((x) => x && !x.support).forEach((x) => out.push({ name: x.name, supports: sup }));
  });
  return clean(out);
}
function g2bChains() {
  if (G2.bChainsFor === G2.g.jobs) return G2.bChains;
  const of = {}, list = [], byId = {}, last = {}, seen = [];
  G2.g.jobs.forEach((j) => {
    const kind = j.build && j.build.kind;
    if (!G2B_GEM[kind]) return;
    const text = j.text || "";
    let head = null;
    const forWhat = /^Take .+ reward for (?:the )?(.+)$/.exec(text);
    if (forWhat) head = seen.filter((p) => p.build.kind === kind && p.text.toLowerCase().indexOf(forWhat[1].toLowerCase()) >= 0).pop() || null;
    else if (j.newOnly || /^(Right-click the Uncut|Choose a skill|Cut )/.test(text)) head = ((j.needs || []).map((id) => seen.find((p) => p.id === id)).find(Boolean)) || last[kind] || null;
    seen.push(j);
    if (head) { const c = byId[of[head.id]]; of[j.id] = c.id; c.jobs.push(j.id); if (!forWhat && !/-use$/.test(j.id)) c.cuts.push(j.id); return; }
    const c = { id: j.id, kind, jobs: [j.id], cuts: [] };
    of[j.id] = j.id; byId[j.id] = c; list.push(c); last[kind] = j;
  });
  G2.bChainsFor = G2.g.jobs; G2.bChains = { of, list, byId };
  return G2.bChains;
}
function g2bNext(kind, skills, got, notChain) {
  const had = new Set(Object.keys(got).filter((c) => c !== notChain).map((c) => got[c]).filter(Boolean));
  Object.keys(g2bOwned()).forEach((n) => had.add(n));
  if (kind !== "support") { const k = skills.find((x) => G2B_SPIRIT.has(x.name) === (kind === "spirit") && !had.has(x.name)); return k ? k.name : ""; }
  const full = (s) => (typeof fmPackFull === "function" ? fmPackFull(s) : "");
  const order = skills.filter((k) => had.has(k.name)).concat(skills.filter((k) => !had.has(k.name)));
  for (const k of order) { const s = k.supports.find((x) => !had.has(x + " > " + k.name) && !full(x)); if (s) return s + " > " + k.name; }
  return "";
}
function g2bStill(kind, name, skills) {
  if (!name) return false;
  if (kind !== "support") return skills.some((k) => k.name === name);
  const at = name.indexOf(" > ");
  return skills.some((k) => k.name === name.slice(at + 3) && k.supports.includes(name.slice(0, at)));
}
function g2bOrder() {
  if (g2bOtherClass() && !g2bFollows()) return null;
  const s = g2bStage();
  return s && Array.isArray(s.order) && s.order.length ? s.order.filter((id) => typeof id === "string" && !/^Ascendancy/i.test(id)) : null;
}
function g2bFollows() {
  try {
    const s = g2bStage(), order = s && Array.isArray(s.order) ? s.order : [], mine = Object.keys(g2bBx().pas).filter((id) => !/^Ascendancy/i.test(id)), hit = mine.filter((id) => order.includes(id)).length;
    return hit >= 3 && hit >= mine.length * 0.8;
  } catch (e) { return false; }
}
function g2bTaken(order) {
  const pas = g2bBx().pas, out = Object.assign({}, pas);
  let off = (g2bUnspent() || {}).off || 0;
  const last = order.reduce((n, id, i) => (pas[id] ? i : n), -1);
  for (let i = 0; i < last && off > 0; i++) if (!out[order[i]]) { out[order[i]] = 1; off--; }
  return out;
}
function g2bPassiveWhy() {
  try {
    const order = g2bOrder();
    if (!g2bKey() && !g2bFollows()) return "no build for this class";
    if (!order) return g2bOtherClass() ? "the build is another class's" : "the build has no order";
    const t = g2bTaken(order), id = order.find((x) => !t[x]);
    return !id ? "all of this stage's are taken" : !G2B_NAMES[id] ? "no name for " + id : "count not sure";
  } catch (e) { return "error"; }
}
function g2bPassiveNow(n) {
  n = 1;
  const follow = "Follow your build's tree", order = g2bOrder();
  if (!order || !order.length) return follow;
  const taken = g2bTaken(order);
  if (!Object.keys(taken).some((id) => order.includes(id)) && g2bLevel() > 2 && !(typeof g2bUnspent === "function" && (g2bUnspent() || {}).sure)) return follow;
  const rest = order.filter((id) => !taken[id]);
  if (!rest.length) return "";
  const names = rest.slice(0, Math.max(1, n)).map((id) => G2B_NAMES[id] || "");
  if (!names[0]) return follow;
  const attr = g2bAttr(), isAttr = (x) => x === "Attribute";
  const say = (x) => (isAttr(x) ? (attr ? "an Attribute (" + attr + ")" : "an Attribute") : x);
  const times = names.length === 2 ? " twice" : " " + names.length + " times";
  if (names.length === 1) return isAttr(names[0]) ? "Take an Attribute: " + (attr || "the one your gems need") : "Take " + names[0];
  if (names.slice(1).some((x) => !x)) return "Take " + say(names[0]) + ", then follow your build's tree";
  if (names.every((x) => x === names[0])) return isAttr(names[0]) ? "Take an Attribute" + times + (attr ? ": " + attr + " each time" : "") : "Take " + names[0] + times;
  return "Take " + names.map(say).join(", then ");
}
function g2bTipsGem(cur) {
  if (!(cur && cur.build && G2B_GEM[cur.build.kind])) return false;
  if (cur.newOnly) return true;
  return !!G2.g && typeof G2.g.moment === "function" && G2.g.moment(cur);
}
function g2bClickWords(cut) {
  const plain = Array.isArray(cut && cut.clicks) ? cut.clicks.slice(0, 3) : [];
  try {
    const kind = cut.build && cut.build.kind, name = g2bGemName(cut);
    if (!name) return plain;
    if (kind === "support") {
      const at = name.indexOf(" > ");
      if (at < 0) return plain;
      const sup = name.slice(0, at), skill = name.slice(at + 3);
      return ["Click " + sup + ", then Engrave", "Open Skills and drag " + sup + " onto " + skill];
    }
    if (kind === "skill") return ["Engrave " + name + " (search All Gems)", "Put " + name + " on your skill bar"];
    return ["Click " + name + ", then Engrave", "Press G, right-click " + name + " to switch it on", "On = a spinning ring round its icon"];
  } catch (e) { return plain; }
}
function g2bOwned() {
  try { const b = G2.g.state.bx; return b && b.own && typeof b.own === "object" ? b.own : {}; } catch (e) { return {}; }
}
function g2bOwn(name) {
  if (!name || !G2.g) return;
  const bx = g2bBx();
  if (!bx.own || typeof bx.own !== "object") bx.own = {};
  bx.own[name] = 1;
  const skills = g2bSkills() || [], chains = g2bChains();
  Object.keys(bx.got).forEach((c) => {
    if (bx.got[c] !== name || c === "a1.riverbank.class-gem") return;
    const ch = chains.byId[c], cutDone = ch && ch.cuts.some((id) => G2.g.state.done[id]);
    if (!cutDone) bx.got[c] = g2bNext(ch ? ch.kind : "skill", skills, bx.got, c);
  });
  g2Keep();
}
function g2bWaitPick(kind) {
  try {
    if (!g2bPlanner() || g2bOtherClass() || kind === "support") return null;
    const s = g2bStage(), level = g2bLevel(), bx = g2bBx();
    const had = new Set(Object.values(bx.got || {}).filter(Boolean).concat(Object.keys(g2bOwned())));
    const later = ((s && s.skills) || []).filter((k) => k.from > level && (k.gem !== false || G2B_SPIRIT.has(k.name)) && G2B_SPIRIT.has(k.name) === (kind === "spirit") && !had.has(k.name)).sort((a, b) => a.from - b.from)[0];
    return later ? { name: later.name, from: later.from } : null;
  } catch (e) { return null; }
}
function g2bGemName(cur) {
  try {
    if (!cur || !cur.build || !G2.g || !g2Poe2() || !G2B_GEM[cur.build.kind] || !g2bKey()) return "";
    const skills = g2bSkills();
    if (!skills || !skills.length) return "";
    const kind = cur.build.kind, bx = g2bBx(), chain = g2bChains().of[cur.id] || cur.id;
    return (g2bStill(kind, bx.got[chain], skills) && !g2bOwned()[bx.got[chain]] ? bx.got[chain] : g2bNext(kind, skills, bx.got, chain)) || "";
  } catch (e) { return ""; }
}
function g2bNewWords(j) {
  const kind = j.build && j.build.kind, name = g2bGemName(j), use = /-use$/.test(j.id);
  if (kind === "support") {
    const at = name.indexOf(" > "), sup = at > 0 ? name.slice(0, at) : "", skill = at > 0 ? name.slice(at + 3) : "";
    if (!sup) return j.text;
    return use ? "Open Skills and drag " + sup + " onto " + skill : "Click " + sup + ", then Engrave";
  }
  if (!name) return j.text;
  if (kind === "skill") return use ? "Put " + name + " on your skill bar" : "Engrave " + name + " (search All Gems)";
  return use ? "Click a skill bar slot, then " + name : "Click " + name + ", then Engrave";
}
function g2BuildLine(cur) {
  try {
    if (!cur || !cur.build || !G2.g || !g2Poe2()) return "";
    if (g2bTipsGem(cur)) return "";
    if (cur.type === "kill") return "";
    if (cur.id === "a1.riverbank.class-gem") return "";
    const kind = cur.build.kind, key = g2bKey();
    if (!key) return "";
    const bx = g2bBx();
    if (kind === "passive") return bx.pin && bx.pin.id === cur.id && bx.pin.key === key ? bx.pin.line : g2bPassiveNow(cur.build.n || 1);
    if (!G2B_GEM[kind]) return "";
    const skills = g2bSkills();
    if (!skills || !skills.length) return "";
    const chain = g2bChains().of[cur.id] || cur.id;
    const name = g2bStill(kind, bx.got[chain], skills) ? bx.got[chain] : g2bNext(kind, skills, bx.got, chain);
    if (!name) return "";
    if (kind === "support") { const at = name.indexOf(" > "); return "Put " + name.slice(0, at) + " in " + name.slice(at + 3); }
    if (/^Choose /.test(cur.text || "")) return "Choose " + name;
    if (/^Right-click the Uncut/.test(cur.text || "")) return "Press Engrave on " + name;
    if (/gem/i.test(cur.text || "")) return "Cut it into " + name;
    return "Cut the " + (kind === "spirit" ? "Spirit" : "Skill") + " Gem into " + name;
  } catch (e) { return ""; }
}

function g2bGot(how, id) {
  if (!how || how === "passed") return false;
  if (how !== "cleared") return true;
  const j = G2.g && G2.g.byId[id];
  return !(j && (j.tags || []).includes("optional"));
}
function g2bSync() {
  if (!G2.g || !g2Poe2()) return;
  const st = G2.g.state, fresh = !st.bx, bx = g2bBx(), chains = g2bChains();
  let dirty = fresh;
  const at = st.here ? st.here.area : "";
  if (at && bx.at !== at) { bx.at = at; bx.zn++; dirty = true; if (bx.died && bx.died !== at) delete bx.died; }
  const skills = g2bSkills();
  const chest = chains.byId["a1.riverbank.class-gem"] || (st.list === "speed" ? { id: "a1.riverbank.class-gem" } : null);
  const hasChestGem = chest && (st.done[chest.id] || st.done["a1.riverbank.chest"] || st.done["a1.riverbank.miller"] || st.done["a1.town.go"]);
  if (chest && skills && skills.length && hasChestGem) {
    const first = skills.find((k) => !G2B_SPIRIT.has(k.name));
    if (first && bx.got[chest.id] === undefined) {
      bx.got[chest.id] = first.name; dirty = true;
      Object.keys(bx.got).forEach((c) => { if (c !== chest.id && bx.got[c] === first.name) { delete bx.got[c]; dirty = true; } });
    }
  }
  chains.list.forEach((c) => {
    const givers = c.jobs.filter((id) => c.cuts.indexOf(id) < 0 && !/-(pick|use)$/.test(id)), lastGiver = givers[givers.length - 1] || c.id;
    if (c === chest ? !hasChestGem : !g2bGot(st.done[lastGiver], lastGiver)) {
      if (c.id in bx.got) { delete bx.got[c.id]; dirty = true; }
      if (c.id in bx.grant) { delete bx.grant[c.id]; dirty = true; }
      return;
    }
    if (bx.grant[c.id] === undefined) { bx.grant[c.id] = fresh ? -1 : bx.zn; dirty = true; }
    if (skills && skills.length && bx.got[c.id] === undefined) { bx.got[c.id] = g2bNext(c.kind, skills, bx.got, c.id); dirty = true; }
  });
  const cur = G2.g.view().cur, key = g2bKey();
  if (cur && cur.build && cur.build.kind === "passive" && key) {
    if (!bx.pin || bx.pin.id !== cur.id || bx.pin.key !== key) { bx.pin = { id: cur.id, key, line: g2bPassiveNow(cur.build.n || 1) }; dirty = true; }
  } else if (bx.pin) { delete bx.pin; dirty = true; }
  if (dirty) g2Keep();
  g2bTreeTell();
}
let g2bTreeWas = "";
function g2bTreeTell() {
  try {
    const order = g2bOrder(), pas = order ? g2bTaken(order) : g2bBx().pas;
    const taken = Object.keys(pas).filter((k) => pas[k]).sort();
    const next = order && order.length ? (order.find((id) => !pas[id]) || "") : "";
    const plan = order ? order.slice(0, 60) : [];
    const points = typeof g2Unspent === "function" ? g2Unspent() : 1;
    const key = next + "|" + taken.join(",") + "|" + plan.join(",") + "|" + points;
    if (key === g2bTreeWas) return;
    g2bTreeWas = key;
    post({ type: "g2tree", next, name: next ? (G2B_NAMES[next] || "") : "", taken, plan, points });
  } catch (e) {  }
}
function g2bUnspent() {
  const bx = g2bBx();
  if (!bx.pts || typeof bx.pts !== "object") bx.pts = { n: 0, lvl: 0, sure: false };
  return bx.pts;
}
function g2bCount(events) {
  let lvl = 0, pts = 0, spent = 0, any = false, pas = {}, off = 0;
  (events || []).forEach((e) => {
    if (!e || typeof e.k !== "string") return;
    if (e.k === "level" && e.n > 0) { if (lvl && e.n <= lvl) { pts = 0; spent = 0; pas = {}; off = 0; lvl = 0; } off += Math.max(0, e.n - (lvl || 1) - 1); lvl = e.n; pts++; any = true; }
    else if (e.k === "points" && e.n > 0 && e.n <= 20) pts += e.n;
    else if (e.k === "passive" && !/^Ascendancy/i.test(e.id || "")) { spent++; if (e.id) pas[e.id] = 1; }
    else if (e.k === "unpassive" && !/^Ascendancy/i.test(e.id || "")) { spent--; if (e.id) delete pas[e.id]; }
  });
  if (!any) return null;
  return { n: Math.max(0, pts - spent), lvl, pas, off };
}
function g2bAskCount() {
  clearTimeout(G2.bCountTimer);
  G2.bCountTimer = setTimeout(() => { try { if (G2.g && G2.who && G2.who.charAt(0) !== "_") post({ type: "g2pts", name: G2.who }); } catch (e) {  } }, 2500);
}
function g2bTakeCount(m) {
  if (!G2.g || !m || m.name !== G2.who || !m.found) return;
  const c = g2bCount(m.events);
  if (!c) return;
  const p = g2bUnspent(), bx = g2bBx();
  const samePas = JSON.stringify(Object.keys(bx.pas).sort()) === JSON.stringify(Object.keys(c.pas || {}).sort());
  if (p.n === c.n && p.lvl === c.lvl && p.sure && samePas && (p.off || 0) === c.off) return;
  p.n = c.n; p.off = c.off; p.lvl = Math.max(p.lvl || 0, c.lvl); p.sure = true;
  bx.pas = Object.assign({}, c.pas || {});
  g2Keep(); G2.last = "?";
  g2bTreeTell();
  try { g2Redraw(); } catch (e) {  }
}
function g2bLevelSeen(level, fresh, live) {
  if (!G2.g || !(level > 0)) return;
  const p = g2bUnspent();
  if (fresh) { p.n = 0; p.lvl = 1; p.sure = true; }
  else if (!p.lvl) { p.lvl = level; p.sure = level <= 1; }
  else if (level > p.lvl) { if (live) p.n += level - p.lvl; else p.sure = false; p.lvl = level; }
  else return;
  g2Keep();
}
function g2bPoints(n) {
  if (!G2.g || !(n > 0) || n > 20) return;
  g2bUnspent().n += n;
  g2Keep();
}
function g2bUnpassive(m) {
  if (!G2.g || (m && typeof m.id === "string" && /^Ascendancy/i.test(m.id))) return;
  const bx = g2bBx();
  if (m && typeof m.id === "string" && bx.pas[m.id]) delete bx.pas[m.id];
  g2bUnspent().n++;
  g2Keep();
}
function g2bInBuild(id) {
  try { const s = g2bStage(), order = s && Array.isArray(s.order) ? s.order : null; return order && order.length ? order.indexOf(id) >= 0 : null; } catch (e) { return null; }
}
function g2bPassive(m) {
  if (!G2.g || typeof m.id !== "string" || !m.id) return;
  const bx = g2bBx();
  if (!/^Ascendancy/i.test(m.id)) { const p = g2bUnspent(); p.n--; if (p.n < 0) { p.n = 0; p.sure = false; } }
  if (!bx.pas[m.id] && Object.keys(bx.pas).length < 400) bx.pas[m.id] = 1;
  if (typeof m.name === "string" && m.name && G2B_NAMES[m.id] !== m.name && m.name.length <= 80) {
    G2B_NAMES[m.id] = m.name;
    try { const kept = JSON.parse(localStorage.getItem("g2PasNames") || "{}"); kept[m.id] = m.name; localStorage.setItem("g2PasNames", JSON.stringify(kept)); } catch (e) {  }
  }
  g2Keep();
}
function g2bDeath() {
  if (!G2.g || !G2.g.state.here) return;
  const here = G2.g.state.here.area, now = Date.now();
  G2.bDeaths = (G2.bDeaths || []).filter((d) => d.area === here && now - d.at < 300000);
  G2.bDeaths.push({ area: here, at: now });
  if (G2.bDeaths.length >= 2 && !G2.g.isTown(here)) { g2bBx().died = here; g2Keep(); }
}

function g2Basics(v) {
  if (!G2.g || !G2.opts.tips || G2.opts.expert || !v || v.fight) return [];
  const st = G2.g.state, bx = g2bBx(), cur = v.cur, here = v.here, out = [];
  const add = (id, text) => { if (!st.seen[id]) out.push({ id, text }); };
  if (cur && cur.build && G2B_GEM[cur.build.kind] && cur.type === "use" && /^Right-click the (Uncut|Gembloom)/.test(cur.text || "") && !g2bKey()) add("basic.build", "Import a build to get gem names");
  const plan = g2bPlanner();
  if (plan && !g2bOtherClass() && (G2.g.state.here && /^G1_/.test(G2.g.state.here.area))) {
    const stage = g2bStage(), pick = (stage && stage.name) || ((plan.stages || [])[0] || {}).name || plan.name || "your build";
    add("basic.planner", (plan.inGame === false ? "Restart the game so it loads your build. Then press " : "Press ") + "P, open Build Planner (top left), pick " + pick);
  }
  if (bx.wait && g2bLevel() >= bx.wait.from && !g2bOwned()[bx.wait.name]) {
    const w = bx.wait;
    add("basic.wait." + w.name, "Cut " + w.name + (w.kind === "spirit" ? " · Press G, switch it on" : " · Put it on your skill bar"));
  }
  if (here && bx.died === here) add("basic.died", "Died twice here: check your level, refill your flasks, or come back a level higher");
  const held = (c) => {
    const givers = c.jobs.filter((id) => c.cuts.indexOf(id) < 0 && !/-(pick|use)$/.test(id));
    const last = givers[givers.length - 1] || c.id;
    return g2bGot(st.done[last], last) && st.done[last] !== "cleared" && c.cuts.length > 0 && c.cuts.some((id) => !st.done[id] && !(G2.g.list().find((x) => x.job.id === id) || {}).out);
  };
  const waiting = g2bChains().list.filter((c) => bx.grant[c.id] >= 0 && bx.zn - bx.grant[c.id] >= 2 && held(c));
  if (waiting.length) add("basic.uncut", "You have an uncut gem waiting: right-click it");
  if (cur && cur.type === "kill" && cur.boss && !v.tip) add("basic.boss", "Go in at full life, and stay out of the marks on the ground");
  if (cur && cur.build && cur.build.kind === "support") add("basic.support", "Each skill takes only so many Support gems of one color");
  if (cur && cur.build && cur.build.kind === "passive") add("basic.attr", g2bAttrTip());
  if (here && G2.g.isTown(here)) {
    add("basic.gear", "Empty gear slots make you much weaker: wear something in every slot");
    const said = (cur && v.tip && /shown in red/i.test(v.tip)) || Object.keys(st.seen).some((id) => G2.g.byId[id] && /shown in red/i.test(G2.g.byId[id].tip || ""));
    if (!said) add("basic.red", "Items shown in red can't be used by you: sell them");
  }
  const clearfell = G2.g.jobs.find((j) => j.type === "go" && j.to === "G1_2");
  const zmarks = (typeof state === "object" && state && state.zone && state.zone.data && state.zone.data.area === here && state.zone.data.marks) || [];
  const sideRitual = zmarks.some((k) => /^side: *ritual altar/i.test(String(k.name || "")));
  if (here && here !== "G1_12" && sideRitual && !G2.g.isTown(here) && clearfell && st.done[clearfell.id]) add("basic.ritual", "Ritual altars are optional: skip them if they hurt");
  return out;
}

if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "g2pts") { try { g2bTakeCount(m); } catch (err) {  } return; }
    if ((m.type === "fmlog2" && (m.kind === "passive" || m.kind === "unpassive" || m.kind === "points")) || m.type === "fmchar2" || (m.type === "area" && m.game === "poe2")) {
      try { g2bAskCount(); } catch (err) {  }
    }
    if (m.type !== "fmplanner" && m.type !== "fmbuild" && m.type !== "fmchar2") return;
    if (m.type === "fmchar2") g2bClassSeen(m.name, m.cls);
    setTimeout(() => { if (!g2On()) return; try { if (typeof g2SyncBuild === "function") g2SyncBuild(); g2bSync(); } catch (err) {  } G2.last = "?"; g2Redraw(); }, 0);
  });
  try { post({ type: "fmbuildget", game: "poe2" }); } catch (e) {  }
}

const G2M = { green: "#46D26E", yellow: "#FFE146", dark: "#0B0D11", areaH: 0.74, zoomUnder: 0.6, zoomPad: 0.25, stops: [[0, 70, 210, 110], [0.35, 184, 224, 90], [1, 255, 225, 70]] };
function g2mShade(f) {
  const s = G2M.stops, i = f <= s[1][0] ? 0 : 1, a = s[i], b = s[i + 1], k = Math.max(0, Math.min(1, (f - a[0]) / (b[0] - a[0])));
  return "rgb(" + [1, 2, 3].map((n) => Math.round(a[n] + (b[n] - a[n]) * k)).join(",") + ")";
}
const g2PersonSaid = new Set();
function g2PersonQuiet(name) {
  const k = (typeof zoneKey === "function" ? zoneKey() : "") + "|" + name;
  if (g2PersonSaid.has(k)) return;
  g2PersonSaid.add(k);
  try { post({ type: "g2log", text: "Zone plan: no name on " + name + " (stands by another mark)" }); } catch (e) {  }
}
function g2mUpper(s) { return String(s || "").replace(/^the way /i, "").toUpperCase(); }
function g2mBare(s) { return fmShortName(String(s || "").replace(/^(boss|side|npc|quest): */i, "")); }
function g2mCap(s) { s = String(s || ""); return s ? s[0].toUpperCase() + s.slice(1) : s; }

function g2mRoute(g, pts, t) {
  const run = [0];
  for (let i = 1; i < pts.length; i++) run.push(run[i - 1] + (pts[i].gap ? 0 : Math.hypot(pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1])));
  const total = run[run.length - 1] || 1;
  const at = (d) => {
    d = Math.max(0, Math.min(total, d));
    let i = 1;
    while (i < pts.length - 1 && (run[i] < d || pts[i].gap)) i++;
    const len = run[i] - run[i - 1] || 1, f = (d - run[i - 1]) / len;
    return [pts[i - 1][0] + (pts[i][0] - pts[i - 1][0]) * f, pts[i - 1][1] + (pts[i][1] - pts[i - 1][1]) * f];
  };
  g.lineJoin = "round"; g.lineCap = "round";
  g.save(); g.shadowColor = "rgba(255,225,70,0.55)"; g.shadowBlur = 14 * t;
  g.beginPath(); pts.forEach((p, i) => (i && !p.gap ? g.lineTo(p[0], p[1]) : g.moveTo(p[0], p[1])));
  g.strokeStyle = "rgba(0,0,0,0.9)"; g.lineWidth = 9 * t; g.stroke(); g.restore();
  g.lineWidth = 4.5 * t;
  for (let i = 1; i < pts.length; i++) {
    if (pts[i].gap) continue;
    g.strokeStyle = g2mShade((run[i - 1] + run[i]) / 2 / total);
    g.beginPath(); g.moveTo(pts[i - 1][0], pts[i - 1][1]); g.lineTo(pts[i][0], pts[i][1]); g.stroke();
  }
  g.strokeStyle = G2M.dark; g.lineWidth = 2.2 * t;
  for (let d = 18 * t; d < total - 20 * t; d += 34 * t) {
    const a = at(d - 5 * t), b = at(d + 5 * t), c = at(d);
    g.save(); g.translate(c[0], c[1]); g.rotate(Math.atan2(b[1] - a[1], b[0] - a[0]));
    g.beginPath(); g.moveTo(-3 * t, -4 * t); g.lineTo(2 * t, 0); g.lineTo(-3 * t, 4 * t); g.stroke(); g.restore();
  }
}

function g2mSpot(x, y, bw, bh, spots, W, H, avoid) {
  const hit = (a, b) => a.x < b.x + b.w + 2 && b.x < a.x + a.w + 2 && a.y < b.y + b.h + 2 && b.y < a.y + a.h + 2;
  const all = spots.map(([dx, dy]) => ({ x: x + dx, y: y + dy, w: bw, h: bh }));
  const ok = all.find((r) => r.x >= 2 && r.y >= 2 && r.x + r.w <= W - 2 && r.y + r.h <= H - 2 && !avoid.some((b) => hit(r, b)));
  const r = ok || all[0];
  r.x = Math.max(2, Math.min(W - 2 - r.w, r.x)); r.y = Math.max(2, Math.min(H - 2 - r.h, r.y));
  return r;
}

function g2mGoal(end, P) {
  const v = G2.g.view(), cur = v.cur;
  const near = fmOv.dots.filter((o) => o.text && o.kind !== "start").map((o) => { const p = P(o.x, o.y); return [Math.hypot(p[0] - end[0], p[1] - end[1]), o]; }).sort((a, b) => a[0] - b[0])[0];
  const dotName = near && near[0] < 30 ? near[1].text.replace(/^Way into /, "") : "";
  const step = (state.zsteps || [])[0];
  const picked = (state.zmark && state.zmark.key === zoneKey()) || state.zpickKey === zoneKey();
  const chain = state.zchain || [];
  if (state.zplain && !(state.zgo && state.zgo.key === zoneKey())) return state.zplain;
  if (state.zgo && state.zgo.key === zoneKey()) return g2mCap(g2GoName(g2SpeakName(state.zgo.name)));
  let name = "";
  if (!picked && chain.length < 2 && v.mode === "job" && cur) name = cur.type === "go" ? g2ZoneName(cur.to) : (typeof g2SpeakName === "function" ? g2SpeakName(v.mark) : g2mBare(v.mark));
  return g2mCap(name || g2mBare(dotName) || g2mBare(chain.length ? chain[chain.length - 1] : step && step.to) || "");
}

function g2mView(pw, ph, AW, AH, kFit) {
  const kAll = Math.min(AW / pw, AH / ph);
  const whole = () => {
    const dw = Math.max(1, Math.round(pw * kAll)), dh = Math.max(1, Math.round(ph * kAll));
    return { sx: 0, sy: 0, sw: pw, sh: ph, dx: Math.round((AW - dw) / 2), dy: Math.round((AH - dh) / 2), dw, dh, k: kAll, whole: true };
  };
  const raw = (fmOv.path || []).filter((p) => p);
  if (!(kAll < G2M.zoomUnder * kFit) || raw.length < 2) return whole();
  let x0 = 1e9, x1 = -1e9, y0 = 1e9, y1 = -1e9;
  raw.forEach(([x, y]) => { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; });
  let rw = Math.max((x1 - x0) * (1 + 2 * G2M.zoomPad), 60 / kFit), rh = Math.max((y1 - y0) * (1 + 2 * G2M.zoomPad), 60 / kFit);
  if (rw / rh < AW / AH) rw = rh * AW / AH; else rh = rw * AH / AW;
  let k = AW / rw;
  if (k > kFit) { k = kFit; rw = AW / k; rh = AH / k; }
  if (!(k > kAll)) return whole();
  rw = Math.min(rw, pw); rh = Math.min(rh, ph);
  const sx = Math.max(0, Math.min(pw - rw, (x0 + x1) / 2 - rw / 2)), sy = Math.max(0, Math.min(ph - rh, (y0 + y1) / 2 - rh / 2));
  const dw = Math.max(1, Math.min(AW, Math.round(rw * k))), dh = Math.max(1, Math.min(AH, Math.round(rh * k)));
  return { sx, sy, sw: rw, sh: rh, dx: Math.round((AW - dw) / 2), dy: Math.round((AH - dh) / 2), dw, dh, k, whole: false };
}

G2M.user = null; G2M.userKey = "";
function g2mUserView(vw, pw, ph, AW, AH) {
  const u = G2M.user;
  if (!u || !(u.z > 1.001) && !u.moved) return vw;
  const k = vw.k * Math.max(1, u.z);
  const sw = Math.min(pw, AW / k), sh = Math.min(ph, AH / k);
  const sx = sw >= pw ? 0 : Math.max(0, Math.min(pw - sw, u.cx - sw / 2)), sy = sh >= ph ? 0 : Math.max(0, Math.min(ph - sh, u.cy - sh / 2));
  u.cx = sx + sw / 2; u.cy = sy + sh / 2;
  const dw = Math.max(1, Math.round(sw * k)), dh = Math.max(1, Math.round(sh * k));
  return { sx, sy, sw, sh, dx: Math.round((AW - dw) / 2), dy: Math.round((AH - dh) / 2), dw, dh, k, whole: false };
}
(function g2mUserHook() {
  if (!(window.chrome && window.chrome.webview)) return;
  let logT = 0;
  const say = (how) => { clearTimeout(logT); logT = setTimeout(() => { const u = G2M.user; post({ type: "g2log", text: "Zone plan on the game: " + how + (u ? " (zoom " + u.z.toFixed(2) + "x)" : "") }); }, 700); };
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data, vw = G2M.lastView;
    if (m && m.type === "g2planreset") { G2M.user = null; say("back to the whole plan"); g2mRedraw(); return; }
    if (m && m.type === "g2planclick") { g2mClick(+m.x - ((G2M.areaAt || [0])[0] || 0), +m.y - ((G2M.areaAt || [0, 0])[1] || 0)); return; }
    if (!m || !vw || (m.type !== "g2planzoom" && m.type !== "g2planpan")) return;
    const u = G2M.user || (G2M.user = { z: 1, cx: vw.sx + vw.sw / 2, cy: vw.sy + vw.sh / 2 });
    if (m.type === "g2planzoom") {
      const z0 = u.z, z = Math.max(1, Math.min(6, z0 * Math.pow(m.d > 0 ? 1.15 : 1 / 1.15, Math.max(1, Math.min(10, +m.n || 1)))));
      if (z === z0) return;
      const ax = m.x !== undefined ? +m.x - ((G2M.areaAt || [0])[0] || 0) : vw.dx + vw.dw / 2, ay = m.y !== undefined ? +m.y - ((G2M.areaAt || [0, 0])[1] || 0) : vw.dy + vw.dh / 2;
      const px = vw.sx + (ax - vw.dx) / vw.k, py = vw.sy + (ay - vw.dy) / vw.k, k = vw.k / z0 * z;
      const sw = vw.sw * vw.k / k, sh = vw.sh * vw.k / k;
      u.z = z; u.cx = px - (ax - vw.dx) / k + sw / 2; u.cy = py - (ay - vw.dy) / k + sh / 2;
      if (z <= 1.001 && !u.moved) G2M.user = null;
      say(z > z0 ? "zoomed in" : "zoomed out");
    } else {
      u.cx -= (+m.dx || 0) / vw.k; u.cy -= (+m.dy || 0) / vw.k; u.moved = true;
      say("moved");
    }
    g2mRedraw();
  });
})();
const G2MT = { n: 0, ms: 0, slow: 0, at: 0 };
function g2mRedraw() {
  {
    const t0 = performance.now();
    try { fmZoneOverlay(); } catch (e) {  }
    const ms = performance.now() - t0;
    G2MT.n++; G2MT.ms += ms; G2MT.slow = Math.max(G2MT.slow, ms);
    if (!G2MT.at) G2MT.at = Date.now();
    if (Date.now() - G2MT.at > 3000) {
      post({ type: "g2log", text: "Zone plan: pan/zoom " + Math.round(G2MT.ms / G2MT.n) + " ms per frame (" + G2MT.n + " frames, slowest " + Math.round(G2MT.slow) + " ms)" });
      G2MT.n = 0; G2MT.ms = 0; G2MT.slow = 0; G2MT.at = 0;
    }
  }
}
function g2mClick(x, y) { g2GoAt(x, y, G2M.clickDots || [], G2M.clickBoxes || [], G2M.clickT || 1, "game plan"); }
const g2mZoneOverlayBase = fmZoneOverlay;
fmZoneOverlay = function () {
  const layer = state.zlayer && state.zlayer.pic;
  if (g2Gone("plan")) { post({ type: "overlay", png: null }); return; }
  const dz = state.zone && state.zone.data;
  if (g2Poe2() && dz && dz.matched === false && !dz.partial && !dz.fixedNote) {
    const k = dz.area + "|" + dz.seed;
    if (G2M.noPlan !== k) { G2M.noPlan = k; post({ type: "g2log", text: "Zone plan: not on the game, not matched (" + k + ")" }); }
    post({ type: "overlay", png: null }); return;
  }
  if (!g2On() || !state.zone || !state.overlay || !zonePlanOnScreen || !layer) { g2mZoneOverlayBase(); return; }
  const src = $("zone-plan"), d = state.zone.data || {};
  const size = state.sideScale || 1, t = ovScale(size);
  const M = Math.round(14 * size), pad = 10 * t, w = Math.round(520 * size + 2 * M);
  const note = d.partial ? "Exact, " + (d.how || "all but Alva's rooms") : "";
  const noteH = note ? 24 : 0, headH = (38 + noteH + 6) * t;
  const split = g2Poe2() ? null : fmSplitOverlay(), sh = split ? Math.round(30 * t) : 0;
  const top = sh ? sh + Math.round(4 * t) : M;
  const wide = Math.round(w - 2 * M - 2 * pad);
  const fit = fmPlanFit(wide, Math.round(wide * src.height / src.width), top + headH + pad + M, size);
  const fixed = G2.opts.planSize !== "fit";
  let planW = fit.w, planH = fit.h, headUse = headH, vw;
  if (fixed) {
    headUse = (38 + 24 + 6) * t;
    const box = fmPlanFit(wide, Math.round(w * G2M.areaH), top + headUse + pad + M, size);
    if (!box.h || wide < 80) { g2mZoneOverlayBase(); return; }
    const kFit = fit.h && fit.w >= 80 ? fit.w / src.width : wide / src.width;
    planW = w - 2 * M - 2 * pad; planH = box.h;
    vw = g2mView(src.width, src.height, planW, planH, kFit);
  } else {
    if (!planH || planW < 80) { g2mZoneOverlayBase(); return; }
    vw = { sx: 0, sy: 0, sw: src.width, sh: src.height, dx: 0, dy: 0, dw: planW, dh: planH, k: planW / src.width, whole: true };
  }
  const userKey = (state.zone.seed || "") + "|" + (d.area || "") + "|" + (fixed ? "f" : "z");
  if (userKey !== G2M.userKey) { G2M.userKey = userKey; G2M.user = null; }
  G2M.base = vw; vw = g2mUserView(vw, src.width, src.height, planW, planH); G2M.lastView = vw;
  const P = (x, y) => [(x - vw.sx) * vw.k + vw.dx, (y - vw.sy) * vw.k + vw.dy];
  const panelW = planW + 2 * pad, panelH = headUse + planH + pad;
  const panelX = state.overlayLeft ? M : w - M - panelW;
  const c = document.createElement("canvas");
  c.width = w; c.height = Math.ceil(top + panelH + M);
  const g = c.getContext("2d");
  g.textBaseline = "alphabetic"; g.textAlign = "left";

  if (split) {
    g.font = g2Font(600, 15 * t);
    const dl = split.delta === null ? "" : "  " + fmSplitDelta(split.delta), sp = 10 * t;
    const sw = g.measureText(split.text).width + (dl ? g.measureText(dl).width : 0) + sp * 2;
    const sx = state.overlayLeft ? panelX : panelX + panelW - sw;
    g2rr(g, sx, 1, sw, 24 * t, G2F.r * t, G2F.bg, G2F.frame, 1);
    g.fillStyle = G2F.text; g.fillText(split.text, sx + sp, 1 + 17 * t);
    if (dl) { g.fillStyle = split.delta <= 0 ? G2F.done : "#FF8A80"; g.fillText(dl, sx + sp + g.measureText(split.text).width, 1 + 17 * t); }
  }

  g.save(); g.translate(panelX, top); g.scale(t, t);
  const PW = panelW / t, PH = panelH / t;
  g2Panel(g, 0, 0, PW, PH);
  g.save(); g.beginPath(); g.roundRect(0, 0, PW, 38, [G2F.r, G2F.r, 0, 0]); g.fillStyle = G2F.head; g.fill(); g.restore();
  g.fillStyle = G2F.frame; g.fillRect(1, 38, PW - 2, 1);
  g2Grip(g, 14, 13); g2Close(g, PW - 19, 19);
  g.font = g2Font(700, 13); g.letterSpacing = "1.5px"; g.fillStyle = G2F.zone;
  if (!g2Bare()) g.fillText("ZONE PLAN", 34, 25);
  const titleW = g.measureText("ZONE PLAN").width; g.letterSpacing = "0px";
  const known = g2ZoneName(d.area), zname = known && known !== d.area ? known : d.name || known;
  g.font = g2Font(600, 13);
  const zn = ovFit(g, zname, Math.max(40, PW - 38 - 34 - titleW - 16));
  g.fillStyle = G2F.muted; if (!g2Bare()) g.fillText(zn, PW - 38 - g.measureText(zn).width, 24);
  if (note) {
    g.fillStyle = unsure ? G2F.nowFill : "rgba(255,255,255,0.04)"; g.fillRect(1, 39, PW - 2, noteH);
    g.font = g2Font(600, 13); g.fillStyle = unsure ? G2F.now : G2F.muted; g.fillText(ovFit(g, note, PW - 28), 14, 39 + 17);
  }
  g.restore();

  const planX = panelX + pad, planY = top + headUse;
  const lx = layer.width / src.width, ly = layer.height / src.height;
  const floor = vw.whole && !fixed ? ovFloor(layer, 0, 0, layer.width, layer.height, planW, planH,
    (r, gg, b, a) => a > 70 && r > 44, (r, gg, b, a) => a > 70 && r <= 44, false)
    : ovFloor(layer, vw.sx * lx, vw.sy * ly, vw.sw * lx, vw.sh * ly, vw.dw, vw.dh,
      (r, gg, b, a) => a > 70 && r > 44, (r, gg, b, a) => a > 70 && r <= 44, false);
  g.drawImage(floor, planX + vw.dx, planY + vw.dy);
  g.save(); g.translate(planX, planY);
  g.beginPath(); g.rect(0, 0, planW, planH); g.clip();

  const pts = (fmOv.path || []).filter((p) => p).map((p) => { const q = P(p[0], p[1]); if (p.gap) q.gap = 1; return q; });
  const route = pts.length > 1;
  const lineBoxes = [];
  if (route) for (let i = 1; i < pts.length; i++) {
    const [ax, ay] = pts[i - 1], [bx, by] = pts[i], n = Math.max(1, Math.ceil(Math.hypot(bx - ax, by - ay) / (6 * t)));
    for (let k = 0; k <= n; k++) { const x = ax + (bx - ax) * k / n, y = ay + (by - ay) * k / n; lineBoxes.push({ x: x - 4 * t, y: y - 4 * t, w: 8 * t, h: 8 * t }); }
  }
  const here = fmOv.here ? P(fmOv.here[0], fmOv.here[1]) : null;
  const end = route ? pts[pts.length - 1] : null;
  const g2s = fmOv.g2Start || null;
  const inDot = fmOv.dots.find((o) => o.kind === "start") || fmOv.dots.find((o) => o.kind === "exit" && /^In from /.test(o.text || "")) || null;
  let startAt = inDot ? P(inDot.x, inDot.y) : route && !g2s && !here ? pts[0] : null;
  if (startAt && route && !g2s && !here && Math.hypot(startAt[0] - pts[0][0], startAt[1] - pts[0][1]) > 30 * t) startAt = pts[0];
  if (startAt && route && Math.hypot(startAt[0] - pts[pts.length - 1][0], startAt[1] - pts[pts.length - 1][1]) < 26 * t) startAt = null;
  const inView = (p, m) => p[0] >= m && p[1] >= m && p[0] <= planW - m && p[1] <= planH - m;
  const startOff = !!startAt && !inView(startAt, 6 * t);
  const lastRaw = g2s && !here && !(inDot && Math.hypot(inDot.x - g2s.at[0], inDot.y - g2s.at[1]) < 3) ? P(g2s.at[0], g2s.at[1]) : null;
  const lastAt = lastRaw && inView(lastRaw, 0) ? lastRaw : null;

  const far = (o) => { const p = P(o.x, o.y); return Math.hypot(p[0] - end[0], p[1] - end[1]); };
  const endDot = !end ? null : fmOv.dots.filter((o) => o.text && o !== inDot && far(o) < 20 * t)
    .sort((a, b) => far(a) - far(b))[0] || null;
  const tiles = (r) => { const n = Math.max(1, Math.round(r.w / r.h)), out = []; for (let i = 0; i < n; i++) out.push({ x: r.x + i * r.w / n, y: r.y, w: r.w / n, h: r.h }); return out; };
  const taken = [], labels = [];
  G2M.areaAt = [planX, planY]; G2M.clickDots = []; G2M.clickBoxes = []; G2M.clickT = t;
  const mid = fmOv.mid || [src.width / 2, src.height / 2];
  fmOv.dots.forEach((o) => {
    const [x, y] = P(o.x, o.y);
    if (o.go && x >= 0 && y >= 0 && x <= planW && y <= planH) G2M.clickDots.push({ x, y, o });
    if (startAt && o === inDot) return;
    if (!vw.whole && (x < -16 * t || y < -16 * t || x > planW + 16 * t || y > planH + 16 * t)) return;
    if (o.kind === "ring") { fmRing(g, x, y, t); return; }
    if (o.kind === "cp") { taken.push(fmCheckpointIcon(g, x, y, t)); return; }
    let letter = "", shape = "dot";
    if (o.kind === "wp") letter = "WP";
    else if (o.kind === "mark") shape = "diamond";
    else if (o.kind === "start" || o.kind === "way") shape = "small";
    else letter = typeof g2xNoCompass === "function" && g2xNoCompass() ? "" : compText(COMPASS_DEG(Math.atan2(-(o.y - mid[1]), o.x - mid[0]) * 180 / Math.PI));
    if (o.unsure) { g.save(); g.globalAlpha = 0.45; }
    taken.push(ovDot(g, x, y, o.fill, letter, t, shape));
    if (o.unsure) g.restore();
    if (o.text && o !== endDot && o.kind !== "start" && !/^In from /.test(o.text) && !/[A-Za-z0-9]_[A-Za-z0-9]/.test(o.text)) labels.push({ x, y, o, kind: o.kind, text: o.text, unsure: !!o.unsure, colour: o.fill === "#7C828B" ? o.fill : o.colour === FM_QUEST ? FM_QUEST : "#E9EDF2", r: shape === "small" ? 9 * t : 13 * t });
  });

  g.textAlign = "left";
  g.save(); g.globalAlpha = 0.28; g.fillStyle = "#000"; g.fillRect(0, 0, planW, planH); g.restore();

  let pill = null, flag = null, startText = "", goal = "", edge = null, lastPill = null;
  if (startAt) {
    const how = !inDot ? "" : inDot.kind === "exit" ? inDot.text.replace(/^In from /, "") : /waypoint/i.test(inDot.text) ? "Waypoint" : /left/i.test(inDot.text) ? "Where you left" : "";
    startText = "START" + (how ? " · " + g2mUpper(how) : "");
    g.font = g2Font(800, 13 * t, true);
    startText = ovFit(g, startText, planW - 16 * t);
    let ax = startAt[0], ay = startAt[1];
    if (startOff) {
      const cx = planW / 2, cy = planH / 2, dx = ax - cx, dy = ay - cy, e = 16 * t;
      const s = Math.min(dx ? (cx - e) / Math.abs(dx) : 1e9, dy ? (cy - e) / Math.abs(dy) : 1e9);
      ax = cx + dx * s; ay = cy + dy * s; edge = [ax, ay, Math.atan2(dy, dx)];
    }
    const pw = g.measureText(startText).width + 16 * t, ph = 22 * t, gap = 18 * t;
    pill = g2mSpot(ax, ay, pw, ph, [[gap, -ph / 2], [-gap - pw, -ph / 2], [-pw / 2, gap], [-pw / 2, -gap - ph], [gap, gap * 0.4], [-gap - pw, gap * 0.4]], planW, planH,
      end ? [{ x: end[0] - 20 * t, y: end[1] - 20 * t, w: 40 * t, h: 40 * t }] : []);
    taken.push({ x: ax - 14 * t, y: ay - 14 * t, w: 28 * t, h: 28 * t }, ...tiles(pill));
  }
  if (route) {
    goal = g2mGoal(end, P); if (goal && fmAtStairs()) goal = "Stairs";
    { let pinned = false; try { pinned = !!(G2.g.view().pinned || (state.zgo && state.zgo.key === zoneKey())); } catch (e) {  } if (pinned && goal) goal = "Route: " + goal; }
    g.font = g2Font(800, 16 * t, true);
    goal = ovFit(g, goal, planW - 16 * t);
    const fw = g.measureText(goal).width + 20 * t, fh = 28 * t;
    flag = g2mSpot(end[0], end[1], fw, fh, [[24 * t, -34 * t], [-24 * t - fw, -34 * t], [24 * t, 8 * t], [-24 * t - fw, 8 * t], [-fw / 2, -52 * t], [-fw / 2, 26 * t]], planW, planH, (pill ? [pill] : []).concat(lineBoxes));
    if (endDot) G2M.clickBoxes.push({ x: flag.x, y: flag.y, w: flag.w, h: flag.h, o: endDot });
    taken.push({ x: end[0] - 19 * t, y: end[1] - 19 * t, w: 38 * t, h: 38 * t }, ...tiles(flag));
  }
  if (lastAt) {
    g.font = g2Font(700, 12 * t);
    const lw = g.measureText("Last step").width + 14 * t, lh2 = 20 * t, gap = 20 * t;
    lastPill = g2mSpot(lastAt[0], lastAt[1], lw, lh2, [[-lw / 2, gap], [-lw / 2, -gap - lh2], [gap, -lh2 / 2], [-gap - lw, -lh2 / 2]], planW, planH, [pill, flag].filter((r) => r));
    taken.push({ x: lastAt[0] - 18 * t, y: lastAt[1] - 18 * t, w: 36 * t, h: 36 * t }, ...tiles(lastPill));
  }

  const isPerson = (s) => typeof G2_PEOPLE !== "undefined" && G2_PEOPLE.has(String(s || "").trim());
  const others = fmOv.dots.filter((o) => o.text && !isPerson(o.text) && (o.kind === "mark" || o.kind === "wp" || o.kind === "cp")).map((o) => P(o.x, o.y));
  for (let i = labels.length - 1; i >= 0; i--) {
    const it = labels[i];
    if (isPerson(it.text) && others.some(([x, y]) => Math.hypot(x - it.x, y - it.y) <= 80 * t)) { labels.splice(i, 1); g2PersonQuiet(it.text); }
  }
  const lf = g2Font(600, 13 * t), lpad = 6 * t, lh = 20 * t;
  g.font = lf;
  labels.forEach((it) => { it.shown = ovFit(g, it.text, planW - 16 * t); it.w = g.measureText(it.shown).width + lpad * 2; });
  if (route) g2mRoute(g, pts, t);
  g.save(); g.globalAlpha = 0.9;
  try { if (typeof g2xNumbered === "function") g2xNumbered().forEach((p) => { const [x, y] = P(p.o.x, p.o.y); lineBoxes.push({ x: x + 9 * t, y: y - 27 * t, w: Math.max(18 * t, (10 + 8 * String(p.text).length) * t), h: 18 * t }); }); } catch (e) {  }
  fmPlaceLabels(labels, taken, planW, planH, lh, t, lineBoxes).forEach((p) => {
    if (p.it.unsure) { g.save(); g.globalAlpha = 0.45; }
    G2M.clickBoxes.push({ x: p.x, y: p.y, w: p.w, h: p.h, o: p.it.o });
    if (p.lead) fmLeader(g, p, t);
    g.font = lf;
    g2rr(g, p.x, p.y, p.w, p.h, 5 * t, "rgba(8,10,14,0.78)");
    g.fillStyle = p.it.colour; g.textAlign = "left"; g.textBaseline = "middle";
    g.fillText(p.it.shown, p.x + lpad, p.y + lh / 2 + 0.5 * t);
    g.textBaseline = "alphabetic";
    if (p.it.unsure) g.restore();
  });
  g.restore();

  if (typeof g2xPills === "function") g2xPills(g, P, t);
  const dotAt = lastAt || (startAt && !edge ? startAt : null);
  if (dotAt) {
    g.beginPath(); g.arc(dotAt[0], dotAt[1], 13 * t, 0, 7); g.fillStyle = "rgba(70,210,110,0.22)"; g.fill(); g.lineWidth = 3 * t; g.strokeStyle = G2M.green; g.stroke();
    g.beginPath(); g.arc(dotAt[0], dotAt[1], 5.5 * t, 0, 7); g.fillStyle = G2M.green; g.fill();
  }
  if (startAt && edge) {
    const [ex, ey, ea] = edge;
    g.beginPath(); g.arc(ex, ey, 11 * t, 0, 7); g.fillStyle = G2M.green; g.fill(); g.lineWidth = 2 * t; g.strokeStyle = G2M.dark; g.stroke();
    g.save(); g.translate(ex, ey); g.rotate(ea);
    g.beginPath(); g.moveTo(6 * t, 0); g.lineTo(-4 * t, -5.5 * t); g.lineTo(-4 * t, 5.5 * t); g.closePath(); g.fillStyle = G2M.dark; g.fill();
    g.restore();
  }

  if (route) {
    const [fx, fy] = end;
    g.save(); g.shadowColor = "rgba(255,225,70,0.8)"; g.shadowBlur = 18 * t; g.beginPath(); g.arc(fx, fy, 18 * t, 0, 7); g.lineWidth = 3 * t; g.strokeStyle = G2M.yellow; g.stroke(); g.restore();
    const jx = Math.max(flag.x, Math.min(fx, flag.x + flag.w)), jy = Math.max(flag.y, Math.min(fy, flag.y + flag.h));
    const jl = Math.hypot(jx - fx, jy - fy) || 1;
    g.strokeStyle = G2M.yellow; g.lineWidth = 2 * t; g.beginPath(); g.moveTo(fx + (jx - fx) / jl * 12 * t, fy + (jy - fy) / jl * 12 * t); g.lineTo(jx, jy); g.stroke();
    g.beginPath(); g.arc(fx, fy, 11 * t, 0, 7); g.fillStyle = G2M.yellow; g.fill(); g.lineWidth = 2 * t; g.strokeStyle = G2M.dark; g.stroke();
    g.beginPath(); g.arc(fx, fy, 4 * t, 0, 7); g.fillStyle = G2M.dark; g.fill();
    g2rr(g, flag.x, flag.y, flag.w, flag.h, 7 * t, G2M.yellow);
    g.fillStyle = "#1A1404"; g.textAlign = "left";
    g.font = g2Font(800, 16 * t, true); g.fillText(goal, flag.x + 10 * t, flag.y + 20 * t);
  }
  if (here) {
    g.fillStyle = "rgba(255,255,255,0.3)"; g.beginPath(); g.arc(here[0], here[1], 15 * t, 0, 7); g.fill();
    g.fillStyle = "#FFFFFF"; g.strokeStyle = "#000"; g.lineWidth = 2.5 * t; g.beginPath(); g.arc(here[0], here[1], 8 * t, 0, 7); g.fill(); g.stroke();
  }
  g.restore();
  const ga = (typeof G2 !== "undefined" && G2.gripAt && G2.gripAt.plan) || {};
  g.save(); g.translate(panelX, top); g.scale(t, t); g2SizeGrip(g, ga.left ? 4 : panelW / t - 4, ga.top ? 4 : panelH / t - 4, ga.left, ga.top); g.restore();
  post({ type: "overlay", png: c.toDataURL("image/png"), scale: size, grip: [panelX + 3 * t, top + 5 * t, 28 * t, 28 * t].map((n) => Math.round(n)),
    close: [panelX + (PW - 33) * t, top + 5 * t, 28 * t, 28 * t].map((n) => Math.round(n)),
    resize: [panelX + (ga.left ? 0 : panelW - 26 * t), top + (ga.top ? 0 : panelH - 26 * t), 26 * t, 26 * t].map((n) => Math.round(n)),
    area: [planX, planY, planW, planH].map((n) => Math.round(n)), areaAt: [Math.round(planX), Math.round(planY)] });
};

function g2MergeMarks(d) {
  if (!d || !Array.isArray(d.marks) || !/^G\d|^P\d/.test(d.area || "")) return;
  const base = (m) => String(m.name || "").replace(/^(Boss|Quest|NPC|Side): */i, "").trim().toLowerCase();
  const rank = (m) => { const p = /^(Boss|NPC|Quest|Side):/i.exec(String(m.name || "")); return p ? ["boss", "npc", "quest", "side"].indexOf(p[1].toLowerCase()) : 4; };
  const kept = [];
  d.marks.filter(Boolean).slice().sort((a, b) => rank(a) - rank(b)).forEach((m) => {
    const twin = Number.isFinite(m.x) && kept.find((k) => base(k) === base(m) && !/^(checkpoint|waypoint)$/.test(base(m)) && Number.isFinite(k.x) && Math.hypot(k.x - m.x, k.y - m.y) < 250);
    if (!twin) kept.push(m);
  });
  if (kept.length !== d.marks.length) d.marks = d.marks.filter((m) => kept.includes(m));
}
function g2Riverbank(d) {
  if (d && Array.isArray(d.exits)) d.exits = d.exits.filter((e) => !/DNT/.test((e.toName || "") + (e.name || "")));
  g2MergeMarks(d);
  if (d && d.area === "G2_3" && Array.isArray(d.marks)) {
    const w = d.marks.concat(d.ways || []).find((m) => m && /^waypoint/i.test(m.name || "")), g = d.marks.filter((m) => m && /gate mechanism/i.test(m.name || ""));
    if (w && g.length === 2) {
      g.sort((a, b) => Math.hypot(a.x - w.x, a.y - w.y) - Math.hypot(b.x - w.x, b.y - w.y));
      const ax = Math.abs(g[1].x - g[0].x) > Math.abs(g[1].y - g[0].y) ? "x" : "y", la = ax === "x" ? "y" : "x";
      if (Math.abs(Math.abs(g[1][ax] - g[0][ax]) - 828) < 30) d.marks.push(Object.assign({}, g[1], { n: 983, name: "Quest: Gate Mechanism 3", [ax]: 2 * g[1][ax] - g[0][ax], [la]: g[0][la] + (w[la] > g[0][la] ? 50 : -50) }));
    }
  }
  if (!d || d.area !== "G1_1" || !d.floor || !d.bw) return;
  d.marks = d.marks || [];
  const large = d.marks.filter((m) => m && /^(side: *)?large chest\b/i.test(String(m.name || "")));
  if (large.length) {
    const real = large.find((m) => /\b2$/.test(String(m.name))) || large[0];
    d.marks = d.marks.filter((m) => !large.includes(m) || m === real);
    real.name = "Side: Chest";
  }
  const has = (re) => d.marks.some((m) => m && re.test(String(m.name || "")));
  const needMan = !has(/wounded man/i), needChest = !has(/(^|: *)chest$/i);
  if (!needMan && !needChest) return;
  const gate = (d.exits || []).find((e) => e && e.kind === "Entrance");
  if (!gate) return;
  const fl = zoneFloor(d), beach = farFrom(d, fl, gate);
  if (!beach) return;
  const seed = state.zone && state.zone.seed;
  const path = zonePath(fl, zoneField(fl, [gate.x, gate.y], "g2rb|" + seed + "|" + gate.x + "|" + gate.y), beach);
  if (path.length < 10) return;
  const at = (f) => path[Math.min(path.length - 1, Math.max(0, Math.round(path.length * f)))];
  if (needMan) { const p = at(0.06); d.marks.push({ n: 980, name: "NPC: Wounded Man", kind: "quest", x: p[0], y: p[1] }); }
  if (needChest) {
    let best = null;
    const chests = d.marks.filter((m) => m && /large chest/i.test(String(m.name || "")) && Number.isFinite(m.x));
    (chests.length ? chests : d.marks.filter((m) => m && /^checkpoint/i.test(String(m.name || "")) && Number.isFinite(m.x))).forEach((m) => {
      let bi = -1, bd = Infinity;
      for (let i = 0; i < path.length; i += 2) { const q = Math.hypot(path[i][0] - m.x, path[i][1] - m.y); if (q < bd) { bd = q; bi = i; } }
      if (bd < 400 && (!best || bi < best.i)) best = { i: bi, m };
    });
    const p = best ? [best.m.x, best.m.y] : at(0.2);
    d.marks.push({ n: 981, name: "Side: Chest", kind: "quest", x: p[0] + 1, y: p[1] + 1 });
  }
}

const FM_SHORT = {
  "beira of the rotten pack": "Beira", "lachlann of endless lament": "Lachlann", "vargir the feral mutt": "Vargir", "count geonor": "Geonor",
  "l'im the impaler": "L'im", "ekbab, ancient steed & iktab, the deathlord": "Iktab and Ekbab", "watchful twins": "The Twins", "sekhema asala": "Asala", "gate mechanism": "Gate",
  "mighty silverfist": "Silverfist", "narag of the vile word": "Narag", "captain hartlin": "Hartlin", "freya hartlin": "Freya",
  "scourge of the skies": "The Scourge", "the scourge of the skies": "The Scourge", "yama the white": "Yama",
  "heldra of the black pyre": "Heldra", "isolde of the white shroud": "Isolde", "godwin of the shattered creed": "Godwin", "sigbert of the sullied oath": "Sigbert",
  "lady elswyth": "Elswyth", "thane wulfric": "Wulfric", "the abominable yeti": "The Yeti"
};
function fmShortName(name) {
  const m = /^(.*?)( \(optional\))?$/i.exec(String(name || "")), s = m[1], own = FM_SHORT[s.toLowerCase().trim()];
  if (own) return own + (m[2] || "");
  const c = /^([^,&]+), [^,&]+$/.exec(s);
  return (c ? c[1] : s) + (m[2] || "");
}
function fmShortStep(text) {
  const m = /^(Kill|Defeat) (the )?([^:]+)(:.*)?$/.exec(String(text || ""));
  if (!m) return text;
  const n = fmShortName(m[3]);
  return n === m[3] ? text : m[1] + " " + n.replace(/^The /, "the ") + (m[4] || "");
}
if (typeof module === "object" && module.exports) module.exports = { fmShortName, fmShortStep };

(function (root) {
  "use strict";
  const has = (j, tag) => (j.tags || []).indexOf(tag) >= 0;
  const inBag = (j) => !!j.anywhere || (j.type === "use" && /^Right-click /.test(j.text || ""));
  function openOf(g) { const m = {}; g.list().forEach((x) => { m[x.job.id] = !x.done && !x.out; }); return m; }
  const alias = (route, a) => (route && route.alias && route.alias[a]) || a;

  function bestOrder(items, start, end, dist) {
    if (!items || items.length < 2 || !start || typeof dist !== "function") return null;
    const lead = [], marked = [], rest = [];
    items.forEach((it) => { if (it.pts && it.pts.length) marked.push(it); else (marked.length ? rest : lead).push(it); });
    const k = marked.length;
    if (k < 2) return null;
    const pre = marked.map((it, i) => {
      const before = (it.job.also || []).concat(it.job.needs || [], it.job.after || []);
      let mask = 0;
      marked.forEach((o, j) => { if (j !== i && (before.indexOf(o.job.id) >= 0 || (it.job.type === "talk" && o.job._i < it.job._i))) mask |= 1 << j; });
      return mask;
    });
    const memo = new Map();
    let apart = false;
    const D = (a, b) => {
      const key = a[0] + "," + a[1] + ">" + b[0] + "," + b[1];
      if (!memo.has(key)) { let d = dist(a, b); if (!(d >= 0) || !isFinite(d)) { apart = true; d = 1e7 + Math.hypot(a[0] - b[0], a[1] - b[1]); } memo.set(key, d); }
      return memo.get(key);
    };
    const inner = marked.map((it) => { let s = 0; for (let i = 1; i < it.pts.length; i++) s += D(it.pts[i - 1], it.pts[i]); return s; });
    const first = (i) => marked[i].pts[0], last = (i) => marked[i].pts[marked[i].pts.length - 1];
    const step = (from, i) => D(from, first(i)) + inner[i];
    marked.forEach((it, i) => { D(start, first(i)); marked.forEach((o, j) => { if (i !== j) D(last(i), first(j)); }); });
    if (apart) return null;
    let order = null;
    if (k <= 10) {
      const full = (1 << k) - 1, cost = new Float64Array((1 << k) * k).fill(Infinity), back = new Int16Array((1 << k) * k).fill(-1);
      for (let i = 0; i < k; i++) if (!pre[i]) cost[(1 << i) * k + i] = step(start, i);
      for (let mask = 1; mask <= full; mask++) for (let i = 0; i < k; i++) {
        const c = cost[mask * k + i];
        if (!(mask & (1 << i)) || c === Infinity) continue;
        for (let j = 0; j < k; j++) {
          if (mask & (1 << j) || (pre[j] & mask) !== pre[j]) continue;
          const m2 = mask | (1 << j), c2 = c + step(last(i), j);
          if (c2 < cost[m2 * k + j]) { cost[m2 * k + j] = c2; back[m2 * k + j] = i; }
        }
      }
      let best = -1, bc = Infinity;
      for (let i = 0; i < k; i++) { const c = cost[full * k + i] + (end ? D(last(i), end) : 0); if (c < bc) { bc = c; best = i; } }
      if (best < 0) return null;
      order = [];
      for (let mask = full, i = best; i >= 0;) { order.unshift(i); const p = back[mask * k + i]; mask &= ~(1 << i); i = p; }
    } else {
      order = []; let at = start, done = 0;
      while (order.length < k) {
        let pickI = -1, pc = Infinity;
        for (let i = 0; i < k; i++) if (!(done & (1 << i)) && (pre[i] & done) === pre[i]) { const c = step(at, i); if (c < pc) { pc = c; pickI = i; } }
        if (pickI < 0) return null;
        order.push(pickI); done |= 1 << pickI; at = last(pickI);
      }
    }
    const placed = order.map((i) => marked[i]), tail = [];
    rest.forEach((it) => {
      const k = placed.findIndex((m) => (it.job.needs || []).indexOf(m.job.id) >= 0);
      if (k >= 0) placed.splice(k + 1, 0, it); else tail.push(it);
    });
    return lead.concat(placed, tail).map((it) => it.job);
  }

  function decorate(g, hooks) {
    if (!g || g.__x) return g;
    hooks = hooks || {};
    const baseView = g.view, baseDone = g.done, baseZoneIn = g.zoneIn, st = g.state;
    let busy = false;
    g.__x = true;
    g.baseView = baseView;
    g.zoneJobs = function () {
      const here = st.here && st.here.area;
      if (!here || g.isTown(here)) return [];
      const end = g.segEnd(st.seg), open = openOf(g);
      return g.jobs.slice(st.seg, end).filter((j) => j.type !== "go" && j.zone === here && open[j.id] && !inBag(j) && !j.side && !j.track);
    };
    g.order = function () { try { const jobs = g.zoneJobs(); return jobs.length > 1 && hooks.order ? hooks.order(g, jobs) || null : null; } catch (e) { return null; } };
    g.bossHeard = function (who) {
      const b = g.bossOf(who), here = st.here && st.here.area;
      const near = !!b && (typeof g.reach === "function" ? g.reach(b, g.segEnd(st.seg)) : b._i < g.segEnd(st.seg));
      if (!b || b.zone !== here || st.done[b.id] || !near || !openOf(g)[b.id]) return null;
      if (!st.gx || typeof st.gx !== "object") st.gx = {};
      const now = Date.now();
      if (st.gx.zoneAt && now - st.gx.zoneAt < 8000) return null;
      const heard = (st.gx.heard && st.gx.heard.id === b.id && now - st.gx.heard.at < 20000) ? st.gx.heard.n + 1 : 1;
      st.gx.heard = { id: b.id, at: now, n: heard };
      if (heard < 2) return null;
      if (st.gx.boss !== b.id) st.gx.boss = b.id;
      return b;
    };
    g.bossNow = function () {
      const id = st.gx && st.gx.boss, b = id ? g.byId[id] : null, here = st.here && st.here.area;
      if (!b) return null;
      if (st.done[b.id]) { delete st.gx.boss; return null; }
      return b.zone === here ? b : null;
    };
    g.zoneIn = function (area, seed, level) {
      const r = baseZoneIn.apply(g, arguments);
      if (st.gx && st.gx.boss && (!g.byId[st.gx.boss] || g.byId[st.gx.boss].zone !== area)) delete st.gx.boss;
      if (!st.gx || typeof st.gx !== "object") st.gx = {};
      st.gx.zoneAt = Date.now();
      return r;
    };
    const baseDeath = g.death;
    g.death = function () {
      if (st.gx) { delete st.gx.boss; delete st.gx.heard; }
      return baseDeath.apply(g, arguments);
    };
    function retarget(v, j) {
      const here = v.here;
      v.cur = j; v.mode = "job"; v.bag = false;
      v.mark = j.zone === here ? j.mark || null : null;
      v.via = j.zone === here ? j.via || [] : [];
      v.clue = !j.mark ? j.clue || "" : "";
      v.tip = g.opts.tips && g.opts.expert !== true && j.tip && !st.seen[j.id] ? j.tip : "";
      v.spoke = (st.spoke[j.id] || 0) >= 3;
      if (j.item) { const group = g.jobs.filter((x) => x.item && x.item.name === j.item.name && x.act === j.act); v.counter = { name: j.item.name, have: group.filter((x) => st.done[x.id]).length, of: j.item.of || group.length }; }
      else v.counter = null;
    }
    g.view = function () {
      const v = baseView();
      if (busy) return v;
      busy = true;
      try {
        v.order = null; v.boss = null;
        const boss = g.bossNow();
        if (boss) {
          if (!v.cur || v.cur.id !== boss.id) v.then = null;
          retarget(v, boss);
          v.fight = false; v.boss = boss;
          return v;
        }
        if (v.mode === "job" && g.opts.expert !== true && !v.picked) {
          const here0 = st.here && st.here.area, end0 = g.segEnd(st.seg);
          const cut = g.jobs.slice(st.seg, end0).find((k) => k.clicks && !st.done[k.id] && (k.needs || []).length && k.needs.every((id) => st.done[id] && g.byId[id] && g.byId[id].zone === here0) && g.list().some((x) => x.job.id === k.id && !x.out && !x.gone));
          if (cut && (!v.cur || v.cur.id !== cut.id)) { retarget(v, cut); return v; }
        }
        const jobs = g.zoneJobs();
        if (v.mode === "job" && v.cur && v.cur.type !== "go" && !v.bag && !v.fight && !v.picked && jobs.indexOf(v.cur) >= 0) {
          let order = g.order();
          const lineOnly = (j) => (typeof g.isOpt === "function" ? g.isOpt(j) : has(j, "optional"));
          if (order && !lineOnly(v.cur)) order = order.filter((j) => !lineOnly(j));
          if (order && order.length > 1) {
            const opt = (j) => has(j, "optional") && !(j.type === "kill" && j.boss);
            order.filter((j) => j.type === "kill" && !!j.boss).forEach((b) => {
              const before = order.filter((j) => opt(j) && j._i < b._i);
              if (!before.length) return;
              const rest = order.filter((j) => j !== b);
              let at = -1;
              rest.forEach((j, k) => { if (before.includes(j)) at = k; });
              rest.splice(at + 1, 0, b);
              order = rest;
            });
          }
          if (order && order.length) {
            v.order = order;
            if (order[0] !== v.cur) { const was = v.then; retarget(v, order[0]); v.then = order[1] || was; }
            else if (order[1]) v.then = order[1];
          }
        }
        if (v.mode === "job" && v.cur && !v.mark && !v.fight && v.cur.zone === v.here && v.cur.type !== "go" && hooks.markOf) {
          const m = hooks.markOf(v.cur);
          if (m) { v.mark = m; v.clue = ""; }
        }
      } catch (e) {  } finally { busy = false; }
      return v;
    };
    g.done = function () {
      const v = g.view(), b = baseView();
      if (v.mode === "job" && v.cur && v.cur.type !== "go" && (b.mode !== "job" || !b.cur || b.cur.id !== v.cur.id)) { g.tick(v.cur.id, true); return v.cur; }
      return baseDone.apply(g, arguments);
    };
    return g;
  }

  function pinned(g) {
    const st = g.state, end = g.segEnd(st.seg), open = openOf(g);
    if (g.opts && g.opts.expert === true) return [];
    return g.jobs.filter((j) => j._i < end && inBag(j) && has(j, "permanent") && open[j.id] && !j.inStep && (j.also || []).length && j.also.every((id) => st.done[id]));
  }

  function townList(g, v) {
    const st = g.state, here = st.here && st.here.area;
    if (!here || !g.isTown(here)) return [];
    v = v || g.view();
    const end = g.segEnd(st.seg), open = openOf(g), out = [];
    const add = (j) => { if (j && out.indexOf(j) < 0) out.push(j); };
    if (v.mode === "job" && v.cur && v.cur.type !== "go") add(v.cur);
    const inHand = (j) => { const need = (j.also || []).concat(j.needs || []); return need.length > 0 && need.every((id) => st.done[id]); };
    g.jobs.slice(st.seg, end).forEach((j) => { if (j.type !== "go" && j.zone === here && open[j.id] && !(inBag(j) && !inHand(j))) add(j); });
    if (g.opts && g.opts.expert === true) return out;
    g.jobs.slice(0, end).forEach((j) => { if (inBag(j) && open[j.id] && inHand(j) && (has(j, "permanent") || j._i >= st.seg)) add(j); });
    return out;
  }

  function catchUp(make, route, opts, st, events) {
    const r = make(JSON.parse(JSON.stringify(route)), null, opts);
    const out = { filled: 0, level: 0, firstLevel: 0, spent: 0, points: 0, pas: {}, zones: 0, missing: [] };
    (events || []).forEach((e) => {
      try {
        if (e.k === "zone") { r.zoneIn(alias(route, e.area), e.seed, e.level || 0); if (r.rawIn && alias(route, e.area) !== e.area) r.rawIn(e.area); out.zones++; }
        else if (e.k === "reward") r.reward(e.text || "");
        else if (e.k === "points") { r.points(e.n); out.points += e.n || 0; }
        else if (e.k === "wspoints") out.points += e.n || 0;
        else if (e.k === "speech") r.speech(e.who || "", e.text || "");
        else if (e.k === "death") r.death();
        else if (e.k === "passive") { r.passive(e.id); out.spent++; if (e.id) out.pas[e.id] = 1; }
        else if (e.k === "unpassive") { out.spent--; if (e.id) delete out.pas[e.id]; }
        else if (e.k === "level") { if (!out.firstLevel) out.firstLevel = e.n; out.level = Math.max(out.level, e.n || 0); }
      } catch (err) {  }
    });
    const rs = r.state;
    let latest = -1;
    r.jobs.forEach((j) => { const d = rs.done[j.id]; if ((d === "log" || d === "linked") && !(j.type === "go" && r.isTown(j.to)) && !j.float) latest = Math.max(latest, j._i); });
    r.jobs.forEach((j) => { if (j._i < latest && !rs.done[j.id] && has(j, "required")) rs.done[j.id] = "passed"; });
    Object.keys(rs.done).forEach((id) => { if (!st.done[id]) { st.done[id] = rs.done[id] === "you" ? "log" : rs.done[id]; out.filled++; } });
    if (rs.seg > (st.seg || 0)) st.seg = rs.seg;
    if (!st.here && rs.here) st.here = rs.here;
    st.zones = st.zones || {};
    Object.keys(rs.zones || {}).forEach((k) => { if (!st.zones[k]) st.zones[k] = rs.zones[k]; });
    return out;
  }
  function missing(g) {
    const st = g.state;
    return g.list().filter((x) => x.job._i < st.seg && !x.done && !x.out && has(x.job, "permanent") && x.job.reward && (x.job.reward.kind === "perm" || x.job.reward.kind === "points")).map((x) => x.job);
  }

  function autoCatch(make, route, opts, g, history, here, level) {
    const events = Array.isArray(history) ? history.slice() : [];
    const fromLog = events.length > 0, zones = events.filter((e) => e.k === "zone");
    if (here && (!zones.length || zones[zones.length - 1].area !== here)) events.push({ k: "zone", area: here, seed: 0, level: 0 });
    if (!events.length) return { none: true, fromLog: false, events, how: "", passing: false, z: "", end: 0, r: null };
    const copy = JSON.parse(JSON.stringify(g.state));
    const r = catchUp(make, route, opts, copy, events);
    let how = "";
    if (r.filled > 0) { g.adopt(copy); how = r.filled + " steps"; }
    const z = here ? alias(route, here) : "", jobs = route.jobs || [];
    const zAct = (jobs.find((x) => x.zone === z) || {}).act || 0, now0 = g.view(), cur0 = now0.cur || (now0.group || [])[0];
    const ends = (route.pace && route.pace.actEnd) || [], end = (ends.find((e) => e.act === zAct) || {}).level || 0;
    const passing = !!(zAct && end && level > end + 10);
    if (z && !passing && (!how || (zAct && cur0 && (cur0.act || 0) < zAct))) {
      const j = jobs.find((x) => x.zone === z && g.jumpTo(x.id));
      if (j) how = (how ? how + ", then " : "") + "the first step of " + z;
    }
    let missed = []; if (how && fromLog && g.catchMiss) missed = g.catchMiss(Array.isArray(history) ? history : []);
    return { none: false, fromLog, how, passing, z, end, r, events, missed };
  }

  function syncPlan(make, route, opts, history, here, level) {
    const g = make(JSON.parse(JSON.stringify(route)), null, opts);
    const a = autoCatch(make, route, opts, g, history, here, level);
    const st = g.state, v = g.view();
    let last = null;
    g.jobs.forEach((j) => { const d = st.done[j.id]; if ((d === "log" || d === "linked") && j.type !== "go" && (!last || j._i > last._i)) last = j; });
    return { a, state: st, last, cur: v.cur || (v.group || [])[0] || null };
  }

  function askPlan(o) {
    if (!o || o.asked) return "none";
    if (!o.ownRecord) return !o.lv ? "wait" : o.lv === 1 ? "fresh" : "auto";
    if (o.lv === 1) return "fresh";
    if (o.hasCx || o.handTick) return "none";
    return "history";
  }

  const api = { bestOrder, decorate, pinned, townList, catchUp, missing, inBag, autoCatch, askPlan, syncPlan };
  if (typeof module !== "undefined" && module.exports) module.exports = api; else root.fmGuide2X = api;
})(typeof window !== "undefined" ? window : globalThis);

const G2X = { baseMake: null, cache: null, fieldKeys: [], fieldZone: "", footSig: "", asked: {}, askTimer: 0, mctx: null };

G2X.baseMake = fmGuide2Core.make;
G2X.hooks = { order: (g, jobs) => g2xOrder(g, jobs), markOf: (j) => g2xMarkOf(j) };
fmGuide2Core.make = function (route, saved, opts) { return fmGuide2X.decorate(G2X.baseMake(route, saved, opts), G2X.hooks); };
if (G2.g) fmGuide2X.decorate(G2.g, G2X.hooks);

function g2xOn() { return typeof g2On === "function" && g2On(); }
function g2xTown() { return g2xOn() && !!G2.g.state.here && G2.g.isTown(G2.g.state.here.area); }
function g2xArea(a) { return (G2.route && G2.route.alias && G2.route.alias[a]) || a; }
function g2xPlan() {
  const z = state.zone, here = G2.g && G2.g.state.here;
  if (!z || !z.data || !z.data.floor || !here || g2xArea(z.data.area) !== here.area) return null;
  return z;
}
function g2xMarks(d) {
  return (d.marks || []).filter((m, i, all) => typeof g2HideMark !== "function" || !g2HideMark(m.name, m, all))
    .map((m) => ({ n: m.n, x: m.x, y: m.y, toName: m.name === "Incursion" ? "Alva" : markName(m.name, d.area) }));
}
function g2xMarkOf(j) {
  if (!j || j.mark || !/^Touch the Waypoint/i.test(j.text || "")) return null;
  const z = g2xPlan();
  return z && g2xArea(z.data.area) === j.zone && (z.data.marks || []).some((m) => m.name === "Waypoint") ? "Waypoint" : null;
}
function g2xWayIn(z) {
  const d = z.data, from = g2xArea(z.from || "");
  const door = (d.exits || []).find((e) => e.kind === "Entrance" && e.to && g2xArea(e.to) === from);
  if (door) return [door.x, door.y];
  const wp = (d.marks || []).find((m) => m.name === "Waypoint");
  if (wp) return [wp.x, wp.y];
  const s = (d.starts || []).find((x) => x.on !== false);
  return s ? [s.x, s.y] : null;
}

function g2xDist(z, key) {
  const fl = zoneFloor(z.data);
  if (G2X.fieldZone !== key) {
    if (state.zfield) G2X.fieldKeys.forEach((k) => { delete state.zfield[k]; });
    G2X.fieldKeys = []; G2X.fieldZone = key;
  }
  return (a, b) => {
    const fk = "g2x|" + key + "|" + Math.round(b[0]) + "," + Math.round(b[1]);
    if (!state.zfield || !state.zfield[fk]) G2X.fieldKeys.push(fk);
    const p = zonePath(fl, zoneField(fl, b, fk), a);
    if (p.length < 2) return Math.hypot(a[0] - b[0], a[1] - b[1]) <= fl.step * 3 ? 0 : Infinity;
    let s = 0;
    for (let i = 1; i < p.length; i++) s += Math.hypot(p[i][0] - p[i - 1][0], p[i][1] - p[i - 1][1]);
    return s;
  };
}
function g2xOrder(g, jobs) {
  const z = g2xPlan();
  if (!z) return null;
  const here = g.state.here, key = here.area + "|" + here.seed, marks = g2xMarks(z.data);
  const at = (name) => { const k = name ? g2Named(marks, name)[0] : null; return k ? [k.x, k.y] : null; };
  const items = jobs.map((j) => {
    const own = at(j.mark || g2xMarkOf(j));
    if (!own) return { job: j, pts: null };
    return { job: j, pts: (j.via || []).map(at).filter(Boolean).concat([own]) };
  });
  const s = g2StartAt(marks), start = s ? [s.x, s.y] : g2xWayIn(z);
  const list = g.list(), next = list.slice(g.segEnd(g.state.seg)).find((x) => x.job.type === "go" && !x.done && !x.out);
  let end = null;
  if (next && next.job.by === "waypoint") end = at("Waypoint");
  else if (next && next.job.by !== "portal") { const door = (z.data.exits || []).find((e) => e.kind === "Entrance" && e.to && g2xArea(e.to) === next.job.to); if (door) end = [door.x, door.y]; }
  const sig = [key, z.data.area, jobs.map((j) => j.id).join(","), start ? start.map(Math.round) : "", end ? end.map(Math.round) : ""].join("|");
  if (G2X.cache && G2X.cache.sig === sig) return G2X.cache.order;
  let order = null;
  try { order = fmGuide2X.bestOrder(items, start, end, g2xDist(z, key)); } catch (e) { order = null; }
  G2X.cache = { sig, order };
  return order;
}
function g2xNumbered() {
  if (!g2xOn() || g2xTown()) return [];
  const all = G2.g.order();
  if (!all) return [];
  const shown = new Map(G2.g.list().map((x) => [x.job.id, x]));
  let ord = all.filter((j) => { const x = shown.get(j.id); return x && !x.out && !x.gone && !(G2.opts.expert === true && G2.g.isOpt(j)); });
  const cur0 = G2.g.view().cur;
  if (cur0 && ord.some((j) => j.id === cur0.id)) ord = [cur0].concat(ord.filter((j) => j.id !== cur0.id));
  const dots = fmOv.dots.filter((o) => (o.kind === "mark" || o.kind === "wp") && o.text).map((o) => ({ toName: o.raw || o.text, o }));
  const at = new Map();
  ord.forEach((j, i) => {
    const name = j.mark || g2xMarkOf(j), all3 = name ? g2Named(dots, name) : [];
    const endAt = (fmOv.path || []).length ? fmOv.path[fmOv.path.length - 1] : null;
    const k = all3.length > 1 && endAt && cur0 && j.id === cur0.id ? all3.slice().sort((a, b) => Math.hypot(a.o.x - endAt[0], a.o.y - endAt[1]) - Math.hypot(b.o.x - endAt[0], b.o.y - endAt[1]))[0] : all3[0] || null;
    if (!k) return;
    if (!at.has(k.o)) at.set(k.o, []);
    at.get(k.o).push(i + 1);
  });
  return [...at.entries()].map(([o, ns]) => ({ o, text: ns.join("·"), first: ns[0] === 1 }));
}
function g2xPill(g, x, y, text, first, t) {
  g.save();
  g.font = g2Font(800, 12 * t, true);
  const w = Math.max(18 * t, g.measureText(text).width + 10 * t), hh = 18 * t, px = x + 9 * t, py = y - 9 * t - hh;
  g2rr(g, px, py, w, hh, 9 * t, first ? "#FFE146" : "rgba(16,12,8,0.92)", first ? "#1A1404" : "rgba(232,184,74,0.9)", 1.4 * t);
  g.fillStyle = first ? "#1A1404" : "#E8B84A"; g.textAlign = "center"; g.textBaseline = "middle";
  g.fillText(text, px + w / 2, py + hh / 2 + 0.5 * t);
  g.restore();
}
function g2xPills(g, P, t) { try { g2xNumbered().forEach((p) => { const [x, y] = P(p.o.x, p.o.y); g2xPill(g, x, y, p.text, p.first, t); }); } catch (e) {  } }
function g2xNoCompass() { return g2xTown(); }

const g2xDrawZoneBase = drawZone;
drawZone = function () {
  const town = g2xTown();
  if (town && state.zone) state.zone.quiet = true;
  const r = g2xDrawZoneBase.apply(this, arguments);
  try {
    if (town) { const s = $("zone-step"); if (s) { s.textContent = ""; s.classList.add("hidden"); } state.zsteps = []; }
    else if (state.zone) { const c = $("zone-plan"), g = c.getContext("2d"); g2xNumbered().forEach((p) => g2xPill(g, p.o.x, p.o.y, p.text, p.first, 1.25)); }
  } catch (e) {  }
  return r;
};

function g2xCardTips(j) {
  const all = g2xTips(j), norm = (s) => String(s || "").toLowerCase().replace(/[^a-z0-9]+/g, " ").trim();
  const names = [j.boss].concat(j.voices || []).map(norm);
  const b = (window.bosses2 || []).find((x) => names.includes(norm(x.name)) || names.includes(norm(x.guide)));
  return all.slice(0, b && b.actEnd ? 4 : 3);
}
function g2xTips(j) {
  if (G2.opts.tips === false || G2.opts.expert === true) return [];
  const norm = (s) => String(s || "").toLowerCase().replace(/[^a-z0-9]+/g, " ").trim();
  const names = [j.boss].concat(j.voices || []).map(norm);
  const b = (window.bosses2 || []).find((x) => names.includes(norm(x.name)) || names.includes(norm(x.guide)));
  if (b && Array.isArray(b.tips) && b.tips.length) return b.tips.filter((x) => typeof x === "string" && x).slice(0, 7);
  return String(j.tip || "").split(" · ").map((x) => x.trim()).filter(Boolean).slice(0, 2);
}
function g2xBossName(j) { return String(j.boss || String(j.text || "").replace(/^Kill /, "")).replace(/^The /, "the "); }

const g2xBuildLineBase = g2BuildLine;
g2BuildLine = function (cur) {
  const line = g2xBuildLineBase(cur);
  try {
    if (!cur || !cur.build || cur.type === "kill" || !g2Poe2()) return line;
    if (typeof g2bTipsGem === "function" && g2bTipsGem(cur)) return "";
    const kind = cur.build.kind;
    if (kind !== "skill" && kind !== "support" && kind !== "spirit") return line;
    if (!/^(Right-click the Uncut|Choose a skill|Cut )/.test(cur.text || "")) return line;
    if (line) {
      const m = kind === "support" ? /^Put (.+) in (.+)$/.exec(line) : null;
      const full = m && typeof fmPackFull === "function" ? fmPackFull(m[1]) : "";
      return full ? line + " · No room for its color yet: " + full : line;
    }
    if (typeof g2bKey === "function" && g2bKey()) return "";
    return kind === "support" ? "Press Engrave on a Support gem for a skill you use" : kind === "spirit" ? "Press Engrave on a Spirit gem you will use" : "Press Engrave on a skill you will use";
  } catch (e) { return line; }
};

const g2xLinesBase = g2Lines;
g2Lines = function () {
  const out = g2xLinesBase(), v = out.v;
  if (v.boss) { out.step = g2Words(v.boss);
    out.colour = G2_COLOUR.kill; out.dir = ""; out.deg = null; out.then = ""; out.sub = ""; out.build = ""; out.bossTips = g2xTips(v.boss); }
  if (v.here && G2.g.isTown(v.here)) { out.dir = ""; out.deg = null; out.then = ""; }
  return out;
};

const g2xCardBase = g2CardData;
g2CardData = function () {
  const d = g2xCardBase(), v = d.v;
  let foot = null;
  try {
    if (v.boss) {
      const w = g2Words(v.boss), at = w.indexOf(": ");
      const longB = !d.strip && G2.opts.mode === "beginner" && at > 0 && w.length > 40;
      const pk = v.picked && v.cur === v.boss, optPre = pk || (g2IsOpt(v.boss) && G2.g.sideLine(v.boss)) ? [{ t: pk ? "◆ " : "◇ ", c: G2F.now }, { t: "OPTIONAL  ", c: G2F.now }] : [];
      if ((d.strip || longB) && at > 0) { d.parts = g2Parts(v.boss, w.slice(0, at)); d.chip = w.slice(at + 2); if (longB) { d.chipKeep = true; d.gem = null; } } else { d.parts = g2Parts(v.boss, w); if (!d.strip) d.chip = ""; }
      d.parts = optPre.concat(d.parts);
      d.step = d.parts.map((p) => (typeof p === "string" ? p : p.t)).join("");
      d.gold = false; d.sub = ""; d.rows = [];
      const tips = g2xCardTips(v.boss);
      if (tips.length) foot = { kind: "boss", lines: tips.map((x) => ({ parts: [x] })) };
    } else if (v.here && G2.g.isTown(v.here)) {
      const all = fmGuide2X.townList(G2.g, v).filter((j) => !v.cur || j.id !== v.cur.id);
      const bag = all.filter((j) => fmGuide2X.inBag(j) && j.zone !== v.here), jobsHere = all.filter((j) => bag.indexOf(j) < 0).slice(0, 3);
      const lines = jobsHere.map((j) => ({ parts: g2Parts(j) }));
      if (bag.length) lines.push({ parts: [{ t: "In your bag  ", c: G2F.perm }].concat(g2Parts(bag[bag.length - 1]), bag.length > 1 ? [{ t: "  +" + (bag.length - 1) + " more", c: G2F.muted }] : []) });
      if (lines.length) foot = { kind: "town", lines };
    } else {
      const pin = fmGuide2X.pinned(G2.g).filter((j) => !v.cur || j.id !== v.cur.id);
      if (pin.length) foot = { kind: "bag", lines: [{ parts: [{ t: "In your bag  ", c: G2F.perm }].concat(g2Parts(pin[pin.length - 1]), pin.length > 1 ? [{ t: "  +" + (pin.length - 1) + " more", c: G2F.muted }] : []) }] };
    }
    if (foot && (foot.kind === "bag" || foot.kind === "town")) d.sub = String(d.sub || "").split(" · ").filter((s) => !/^You have not used /.test(s)).join(" · ");
    if (d.strip) { foot = null; d.sub = ""; d.opt = []; d.side = []; d.rows = []; d.clicks = []; d.pasRow = null; d.flask = ""; }
  } catch (e) { foot = null; }
  d.foot = foot;
  const sig = JSON.stringify(foot);
  if (sig !== G2X.footSig) { G2X.footSig = sig; G2.last = "?"; }
  return d;
};
function g2xFoot(d, compact, W) {
  if (!d || !d.foot || !d.foot.lines.length) return null;
  if (d.foot.kind === "town" && !compact && d.rows && d.rows.length) return null;
  if (!G2X.mctx) G2X.mctx = document.createElement("canvas").getContext("2d");
  const m = G2X.mctx, font = g2Font(500, 14.5), lh = 21, pad = 10, gap = 6, left = 30, maxW = W - left - 16;
  m.font = font;
  const rows = [];
  const lineCap = d.foot.kind === "boss" ? (d.foot.lines.length > 3 ? 4 : 3) : Infinity;
  let full = false;
  d.foot.lines.forEach((ln) => {
    if (full) return;
    if (d.foot.kind === "boss") {
      const words = String(ln.parts[0]).split(" ");
      let cur = "";
      const out = [];
      words.forEach((w) => { const t = cur ? cur + " " + w : w; if (m.measureText(t).width > maxW && cur) { out.push(cur); cur = w; } else cur = t; });
      if (cur) out.push(cur);
      if (rows.length && rows.length + out.length > lineCap) { full = true; return; }
      out.forEach((s, i) => rows.push({ parts: [s], bullet: i === 0 }));
    } else rows.push({ parts: ln.parts, bullet: true });
  });
  const h = gap + pad * 2 + rows.length * lh;
  return {
    h,
    draw(g, H) {
      const y0 = H + gap;
      g2Panel(g, 0, y0, W, h - gap);
      rows.forEach((r, i) => {
        const y = y0 + pad + i * lh + 15;
        if (r.bullet) { g.fillStyle = d.foot.kind === "boss" ? G2F.boss : d.foot.kind === "bag" ? G2F.perm : G2F.now; g.beginPath(); g.arc(17, y - 5, 3, 0, 7); g.fill(); }
        g2Rich(g, r.parts, left, y, font, G2F.text, maxW);
      });
    },
  };
}

const g2xDrawBase = g2Draw;
g2Draw = function () {
  g2xDrawBase();
  try { g2xWindow(); } catch (e) {  }
};
function g2xWindow() {
  const box = $("guide-card");
  if (!box || !guide.on || !G2.g || !G2.opts.asked || !g2Poe2()) return;
  const now = box.querySelector(".g2-now");
  if (!now) return;
  const g = G2.g, st = g.state, v = g.view();
  try { g2CatchMeRow(box, now); } catch (e) {  }
  const top = [];
  if (st.cx && !st.cx.seen && !st.cx.fresh) {
    const miss = fmGuide2X.missing(g);
    if (st.cx.n > 0 || miss.length) {
      const bits = [];
      if (st.cx.n > 0) bits.push("Caught up from the log: " + st.cx.n + (st.cx.n === 1 ? " step" : " steps") + (st.cx.level ? ", level " + st.cx.level : "") + (st.cx.spent > 0 ? ", " + st.cx.spent + " passives spent" : ""));
      if (miss.length) bits.push("Not taken yet: " + miss.slice(0, 2).map((j) => j.reward.text + " (" + g2ZoneName(j.zone) + ")").join(", ") + (miss.length > 2 ? " and " + (miss.length - 2) + " more" : ""));
      const row = h("div", "g2-tip g2x-catch");
      row.append(h("span", "", bits.join(" · ")), g2Button("Got it", "chip", () => { st.cx.seen = 1; g2Keep(); drawGuide(); }));
      top.push(row);
    }
  }
  const pins = new Map();
  fmGuide2X.pinned(g).filter((j) => !v.cur || j.id !== v.cur.id).forEach((j) => { const k = j.text; if (pins.has(k)) pins.get(k).n++; else pins.set(k, { j, n: 1 }); });
  [...pins.values()].slice(0, 3).forEach(({ j, n }) => {
    const row = h("div", "g2x-pin");
    row.append(h("span", "g2x-pin-tag", "In your bag"), h("span", "", j.text + (n > 1 ? " (" + n + ")" : "")), h("span", "g2-rowzone g2-reward", j.reward ? j.reward.text : ""));
    top.push(row);
  });
  top.forEach((el) => box.insertBefore(el, now));
  if (pins.size) now.querySelectorAll(".g2-warn").forEach((w) => { if (/^You have not used /.test(w.textContent || "")) w.remove(); });
  const step = now.querySelector(".g2-step");
  const after = (el) => { if (step) step.after(el); else now.prepend(el); };
  const bossJ = v.boss || (v.cur && v.cur.type === "kill" && v.cur.boss && v.mode === "job" ? v.cur : null);
  const tipsB = bossJ ? g2xTips(bossJ) : [];
  if (tipsB.length) {
    const list = h("div", "g2x-list g2x-boss"), seen = new Set(), uniq = tipsB.filter((x) => !seen.has(x) && seen.add(x));
    uniq.slice(0, 3).forEach((x) => list.append(h("div", "g2x-item", x)));
    if (uniq.length > 3) {
      const more = h("details", "g2x-more");
      more.append(h("summary", "", "More (" + (uniq.length - 3) + ")"));
      uniq.slice(3).forEach((x) => more.append(h("div", "g2x-item", x)));
      list.append(more);
    }
    after(list);
  } else if (v.here && g.isTown(v.here)) {
    const jobs = fmGuide2X.townList(g, v).filter((j) => (!v.cur || j.id !== v.cur.id) && !(fmGuide2X.inBag(j) && j.zone !== v.here));
    if (jobs.length) {
      const list = h("div", "g2x-list");
      list.append(h("div", "g2x-head", "Also in town"));
      jobs.slice(0, 6).forEach((j) => list.append(h("div", "g2x-item", g2Words(j))));
      after(list);
    }
  }
  if (typeof g2Dedupe === "function") g2Dedupe(now);
}

function g2xSpeakers() {
  const out = new Set();
  G2.g.jobs.forEach((j) => { if (j.boss) out.add(j.boss); (j.voices || []).forEach((x) => out.add(x)); (j.done || []).forEach((d) => { if (d.on === "speech" && d.who) out.add(d.who); }); });
  return [...out].slice(0, 400);
}
function g3CharLevel() { const c = typeof fmChar2 === "object" && fmChar2; return c && c.name === G2.who ? c.level || 0 : 0; }
function g3OwnRecord(st) {
  if (st && st.auto3) return true;
  const n = Object.keys((st && st.done) || {}).length, lv = g3CharLevel();
  return n > 0 && (lv < 10 || n >= lv);
}
function g3NeedCatch() { return !!(G2.g && G2X.needCatch && G2X.needCatch === G2.who && !g3OwnRecord(G2.g.state) && g3CharLevel() > 1); }
function g2xAsk() {
  if (!g2xOn() || !G2.who || G2.who.charAt(0) === "_") return;
  const st = G2.g.state, lv = g3CharLevel();
  const plan = fmGuide2X.askPlan({ asked: !!G2X.asked[G2.who], lv, ownRecord: g3OwnRecord(st), hasCx: !!st.cx, handTick: Object.keys(st.done).some((id) => st.done[id] === "you") });
  if (plan === "none" || plan === "wait") return;
  if (plan === "fresh") { G2X.asked[G2.who] = 1; if (!st.cx) { st.cx = { fresh: 1, n: 0 }; g2Keep(); } post({ type: "g2log", text: "Guide: " + G2.who + " is level 1, a new character: not caught up from the log" }); return; }
  G2X.asked[G2.who] = 1;
  if (plan === "auto") {
    G2X.auto = G2.who;
    post({ type: "g2log", text: "Guide: " + G2.who + " (level " + lv + ") has " + (Object.keys(st.done || {}).length ? "only " + Object.keys(st.done).length + " steps ticked" : "no guide record") + " here: catching it up from the game's log" });
  }
  post({ type: "g2history", name: G2.who, who: g2xSpeakers() });
}
function g3AutoCatch(m) {
  G2X.auto = null;
  const st = G2.g.state, hist = Array.isArray(m.events) ? m.events : [];
  const here = G2X.lastArea || "";
  const fromLog = hist.length > 0;
  const src = [fromLog ? "its history in the game's log (" + hist.length + " lines)" : "", here ? "the zone it is in (" + here + ")" : ""].filter(Boolean).join(" and ");
  const a = fmGuide2X.autoCatch(G2X.baseMake, G2.route, G2.opts, G2.g, hist, here, g3CharLevel());
  if (a.none) {
    G2X.needCatch = G2.who; G2X.needLog = false; G2.last = "?";
    post({ type: "g2log", text: "Guide: nothing tells where " + G2.who + " is (no history, no zone): the card says the guide starts at the next zone" });
    g2Changed();
    return;
  }
  if (a.passing) post({ type: "g2log", text: "Guide: " + G2.who + " (level " + g3CharLevel() + ") is in " + a.z + ", an act that ends near level " + a.end + ": not taken as where it is" });
  if (!a.how) { G2X.needCatch = G2.who; G2X.needLog = fromLog; post({ type: "g2log", text: "Guide: " + G2.who + "'s history and zone prove no step: " + (fromLog ? "the card says New Character Here? Catch Me Up" : "the card says the guide starts at the next zone, tried again on each zone") }); G2.last = "?"; g2Changed(); return; }
  G2.g.state.auto3 = 1;
  G2.g.state.cx = { n: a.r.filled, level: a.r.level, at: Date.now(), auto: 1 };
  G2X.needCatch = null;
  const v = G2.g.view(), land = v.cur ? g2Words(v.cur) : (v.group && v.group[0] ? g2Words(v.group[0]) : "the route's end");
  post({ type: "g2log", text: "Guide: caught up " + G2.who + " from " + src + ", lands on " + land + " (" + a.how + "; Undo takes it back)" });
  g2Keep(); G2.last = "?"; G2X.cache = null;
  g2Changed();
}
function g2xAskSoon() { clearTimeout(G2X.askTimer); G2X.askTimer = setTimeout(() => { try { g2xAsk(); } catch (e) {  } }, 1500); }
function g2CatchMeAsk() {
  if (!G2.g) return;
  if (!G2.who || G2.who.charAt(0) === "_") { G2X.cmu = { none: "First Mate learns your character's name at your next level up. Catch Me Up works from then on" }; drawGuide(); return; }
  G2X.cmu = { wait: true, at: Date.now() }; drawGuide();
  post({ type: "g2history", name: G2.who, who: g2xSpeakers() });
  setTimeout(() => { if (G2X.cmu && G2X.cmu.wait && Date.now() - G2X.cmu.at >= 29000) { G2X.cmu = { none: "The game's log could not be read just now. Try again in a moment" }; drawGuide(); } }, 30000);
}
function g2CatchMeGot(m) {
  if (!Array.isArray(m.events) || !m.events.length) { G2X.cmu = { none: m.found === false ? "Nothing about this character in the game's log yet" : "Nothing new in the game's log" }; drawGuide(); return; }
  const copy = JSON.parse(JSON.stringify(G2.g.state));
  const r = fmGuide2X.catchUp(G2X.baseMake, G2.route, G2.opts, copy, m.events);
  const look = G2X.baseMake(JSON.parse(JSON.stringify(G2.route)), JSON.parse(JSON.stringify(copy)), G2.opts);
  const v = look.view();
  const land = v.mode === "job" && v.cur ? g2Words(v.cur) : v.mode === "portal" ? "Take your Portal back to " + g2ZoneName(v.to) : v.mode === "back" ? "Go back to " + g2ZoneName(v.to) : v.mode === "ask" && v.cur ? "Did you kill " + g2AskName(v.cur) + "?" : "";
  const now = G2.g.view(), same = now.cur && v.cur ? now.cur.id === v.cur.id : now.mode === v.mode;
  G2X.cmu = r.filled > 0 || !same ? { events: m.events, n: r.filled, land } : { none: "You are caught up: the log has nothing more" };
  if (!G2.g.state.cx) { G2.g.state.cx = { n: 0, at: Date.now() }; g2Keep(); }
  drawGuide();
}
function g2CatchMeRow(box, now) {
  const c = G2X.cmu;
  if (!c) return;
  const row = h("div", "g2-tip g2x-catch");
  if (c.wait) row.append(h("span", "", "Reading the game's log..."), g2Button("Cancel", "chip", () => { G2X.cmu = null; drawGuide(); }));
  else if (c.none) row.append(h("span", "", c.none), g2Button("Got It", "chip", () => { G2X.cmu = null; drawGuide(); }));
  else {
    row.append(h("span", "", "Catch Me Up: " + c.n + (c.n === 1 ? " step" : " steps") + " from the log. Lands on: " + (c.land || "the next step")));
    row.append(g2Button("Move There", "chip", () => { const copy = JSON.parse(JSON.stringify(G2.g.state)); fmGuide2X.catchUp(G2X.baseMake, G2.route, G2.opts, copy, c.events); G2.g.adopt(copy); G2X.cmu = null; G2.last = "?"; g2Changed(); }), g2Button("Cancel", "chip", () => { G2X.cmu = null; drawGuide(); }));
  }
  box.insertBefore(row, now);
}
function g2xHistory(m) {
  if (typeof G3 === "object" && G3.sync && G3.sync.wait && G2.g && m.name === G3.sync.who && typeof g3SyncGot === "function") { g3SyncGot(m); return; }
  if (G2X.cmu && G2X.cmu.wait && G2.g && m.name === G2.who) { G2X.needCatch = null; g2CatchMeGot(m); return; }
  if (G2X.auto && G2.g && G2.route && m.name === G2.who && G2X.auto === G2.who) { g3AutoCatch(m); return; }
  if (!G2.g || m.name !== G2.who || !G2.route) return;
  const st = G2.g.state;
  if (st.cx) return;
  if (!Array.isArray(m.events) || !m.events.length || Object.keys(st.done).some((id) => st.done[id] === "you")) { st.cx = { n: 0, at: Date.now() }; g2Keep(); return; }
  const r = fmGuide2X.catchUp(G2X.baseMake, G2.route, G2.opts, st, m.events);
  try {
    const bx = g2bBx(), p = g2bUnspent();
    Object.keys(r.pas).forEach((id) => { bx.pas[id] = 1; });
    if (r.level && !p.sure) { p.lvl = r.level; p.n = Math.max(0, r.level - 1 + r.points - r.spent); p.sure = r.firstLevel === 2; }
  } catch (e) {  }
  st.cx = { n: r.filled, level: r.level, spent: Math.max(0, r.spent), at: Date.now() };
  g2Keep(); G2.last = "?"; G2X.cache = null;
  g2Changed();
}

if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || !m.type) return;
    try {
      if (m.type === "fmlog2" && m.kind === "speech" && G2.g && g2Poe2()) {
        const was = G2.g.state.gx && G2.g.state.gx.boss;
        const b = G2.g.bossHeard(m.who);
        if (b && b.id !== was) { G2.last = "?"; g2Changed(); }
      } else if (m.type === "g2history") g2xHistory(m);
      else if (m.type === "fmchar2") setTimeout(() => { if (m.fresh && G2.g && !G2.g.state.cx) { G2.g.state.cx = { fresh: 1, n: 0 }; g2Keep(); } else g2xAskSoon(); }, 0);
      else if ((m.type === "area" && m.game === "poe2") || m.type === "g2state") { if (m.type === "area" && m.area) { if (m.area !== G2X.lastArea && G2X.needCatch && G2X.needCatch === G2.who) delete G2X.asked[G2.who]; G2X.lastArea = m.area; } g2xAskSoon(); }
    } catch (err) {  }
  });
}

const G3 = { lastGroup: null, optBoxes: [] };
function g3JumpTo(id, by) {
  if (!G2.g || !G2.g.jumpTo || !G2.g.jumpTo(id)) return false;
  g2TraceClick("jump " + id);
  post({ type: "g2log", text: "Guide 3: jumped to " + id + " by " + (by || "click") });
  G2.last = "?"; g2Changed();
  return true;
}

function g3SyncAsk() {
  if (!G2.g) return;
  if (!G2.who || G2.who.charAt(0) === "_") { G3.sync = { line: "First Mate learns your character's name at your next level up. Sync works from then on" }; drawGuide(); return; }
  G3.sync = { wait: true, at: Date.now(), who: G2.who };
  post({ type: "g2log", text: "Guide3 Sync Guide pressed for " + G2.who });
  post({ type: "g2history", name: G2.who, who: typeof g2xSpeakers === "function" ? g2xSpeakers() : [] });
  drawGuide();
  setTimeout(() => { if (G3.sync && G3.sync.wait && Date.now() - G3.sync.at >= 29000) { G3.sync = { line: "The game's log could not be read just now. Try again in a moment" }; drawGuide(); } }, 30000);
}
function g3SyncGot(m) {
  const hist = Array.isArray(m.events) ? m.events : [], here = (typeof G2X === "object" && G2X.lastArea) || "";
  const lv = typeof g3CharLevel === "function" ? g3CharLevel() : 0;
  const p = fmGuide2X.syncPlan(G2X.baseMake, G2.route, Object.assign({}, G2.opts, { dead: Object.assign({}, G2.g.state.done) }), hist, here, lv);
  const zone = here ? g2ZoneName(here) : "";
  if (p.a.none || !p.a.how) {
    G3.sync = { line: "Nothing in the game's log places " + G2.who + " yet" };
    post({ type: "g2log", text: "Guide3 Sync Guide: nothing places " + G2.who + " (" + hist.length + " log lines" + (here ? ", in " + here : "") + "): the guide is left as it is" });
    drawGuide(); return;
  }
  const before = G2.g.view(), was = before.cur ? before.cur.id : "";
  G2.g.syncTo(p.state);
  if (typeof G2X === "object") G2X.needCatch = null;
  const v = G2.g.view(), now = v.cur ? v.cur.id : "";
  const lastWords = p.last ? g3Words(p.last).replace(/^(Kill|Defeat) /, "") : "";
  const line = (lastWords ? lastWords + " done, " : "") + (zone ? "you're in " + zone : "you're on " + (v.cur ? g3Words(v.cur) : "the route's end"));
  G3.sync = { line: line.charAt(0).toUpperCase() + line.slice(1), undo: true };
  post({ type: "g2log", text: "Guide3 Sync Guide: " + G2.who + " from " + hist.length + " log lines" + (here ? " and the zone " + here : "") + " (" + p.a.how + "): " + (was || "nothing") + " -> " + (now || "the end") + "; said \"" + G3.sync.line + "\"" });
  g2Keep(); G2.last = "?"; g2Changed();
}

function g3On() { return !!(G2.g && G2.g.g3); }
function g3Words(j) { const t = typeof g2Words === "function" ? g2Words(j) : j.text, to = g3Desert(j); return to ? "Use the Desert Map → " + to : t; }
function g3Desert(j) { const m = /^Desert Map to (?:the )?(.+)$/i.exec((j && j.text) || ""); return m ? m[1] : ""; }
setInterval(() => {
  let to = "", waypoint = false;
  try { const v = G2.g && g3On() ? G2.g.view() : null, w = v && !g2Hidden() ? (v.group || []).find((x, i) => (/^Take your Waypoint to /.test(x.text) || (x.miss && x.by === "waypoint")) && (!i || !x.trip)) : null, j = v && v.here === "G2_town" && !g2Hidden() ? (v.group || []).find((x) => g3Desert(x)) : null; to = j ? j.wheel || j.way || j.to : w ? w.way || w.to : ""; waypoint = !j && !!w; } catch (e) { to = ""; }
  if (to + waypoint !== (G3.desertTo || "false")) { G3.desertTo = to + waypoint; post({ type: "g3desert", to, waypoint }); }
}, 500);
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => {
  if (!e.data || e.data.type !== "g3wheel" || !G2.g || !g3On()) return;
  const to = e.data.clicked || e.data.at || "";
  if (to && G2.g.caravan(to)) { post({ type: "g2log", text: "Guide3 Desert Map: the caravan is at " + to + " (" + (e.data.clicked ? "his click" : "its green marker") + ")" }); G2.last = "?"; g2Changed(); }
  const id = G2.g.wheel(e.data.there || "", e.data.clicked || "");
  if (id) { post({ type: "g2log", text: "Guide3 Desert Map: " + id + " done (" + (e.data.there ? "the wheel of " + e.data.there + " is there" : "his click on " + e.data.clicked) + ")" }); G2.last = "?"; g2Changed(); }
});
function g3SayDesert(j) {
  if (j && /^(Take your Waypoint|Go Through the Door) to /.test(j.text) && state.voice) post({ type: "say", text: j.text });
  const m = /^Desert Map to (.+)$/.exec((j && j.text) || "");
  if (m && state.voice) post({ type: "say", text: "Use the Desert Map to go to " + m[1].replace(/^The /, "the ").replace(/^Mastodon/, "the Mastodon") });
}
const G3NP = { on: false, walk: "", map: "Tab", at: 0 }, G3_NOHELP = "Skip Help";
function g3Help(j) {
  if (!G3NP.on || !j) return [];
  const l = { "a1.riverbank.miller": [G3NP.walk ? G3NP.walk + ": Walk" : "Hold Left-click: Walk", "Space: Dodge", "1: Life Flask"], "a1.clearfell.go": ["Right-click the Uncut Skill Gem in Your Bag (I)", "Pick a Skill, Then Engrave"],
    "a1.clearfell.stash": [G3NP.map + ": Map On or Off"], "a1.grelwood.waypoint": ["Click It: Travel Between Waypoints"], "a1.redvale.go": ["Right-click the Uncut Support Gem in Your Bag (I)"] }[j.id];
  return l || [];
}
function g3HelpOff(why) { if (!G3NP.on) return; G3NP.on = false; post({ type: "g3played", why }); G2.last = "?"; g2Changed(); }
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => {
  const m = e.data; if (!m || m.type !== "g3newplayer") return;
  G3NP.on = !!m.on; G3NP.walk = String(m.walk || ""); G3NP.map = String(m.map || "Tab"); G2.last = "?"; if (G2.g) g2Changed();
});
setInterval(() => {
  const z = G3NP.on && G2.g && G2.g.state.here ? G2.g.state.here.area : "";
  if (z === "G1_1") G3NP.at = G3NP.at || Date.now(); else if (z === "G1_town" && G3NP.at) { const s = Math.round((Date.now() - G3NP.at) / 1000); G3NP.at = 0; if (s < 240) g3HelpOff("the beach in " + s + " seconds"); }
}, 1000);
function g3Subs(j) {
  const out = [];
  if (j.sub) [].concat(j.sub).forEach((x) => { if (x) out.push(x); });
  if (j.more) out.push(j.more);
  out.push(...g3Help(j));
  return out;
}
const G3_PERM = "#C8793A";
function g3SubParts(j, s) {
  const el = /^(Fire|Water|Lightning): /.exec(s);
  if (el) return [{ t: el[0], c: G3B[el[1] === "Water" ? "Cold" : el[1]] }, s.slice(el[0].length)];
  const at = j.perm ? s.indexOf(j.perm) : -1;
  const out = [];
  if (at < 0) return g3GemParts(s);
  if (at > 0) out.push(...g3GemParts(s.slice(0, at)));
  out.push({ t: j.perm, c: G3_PERM });
  if (at + j.perm.length < s.length) out.push(...g3GemParts(s.slice(at + j.perm.length)));
  return out;
}
const G3_GEM_RE = /((?:Level \d+ |Uncut |Lesser )?(Skill|Support|Spirit) Gem(?: \(Level \d+\))?)/;
function g3GemParts(s, dim) {
  const out = [];
  let rest = String(s);
  for (let m; (m = G3_GEM_RE.exec(rest)); ) {
    if (m.index > 0) out.push(rest.slice(0, m.index));
    const c = G2_GEMCOL[m[2].toLowerCase()] || G2F.muted;
    out.push({ t: m[1], c: dim ? c + "B3" : c });
    rest = rest.slice(m.index + m[1].length);
  }
  if (rest) out.push(rest);
  return out;
}
function g3ProofText(j) {
  const d = (j && j.done || [])[0];
  if (!d) return "nothing";
  if (d.on === "enter") return "enter " + g2ZoneName(d.area);
  if (d.on === "speech") return "speech " + d.who + (d.says ? " \"" + d.says + "\"" : "");
  if (d.on === "reward") return "reward " + d.has;
  if (d.on === "points") return "points " + (d.n || "");
  return d.on;
}
function g3Rest(v) { const grp = v.group || []; return (v.pieces || []).filter((p) => !grp.some((j) => (j.opt || j.id) === p.id)); }
const G3_GO = "Go", G3_SKIP = "Skip";
const g3Led = (j) => !!j && !!j.zone && G2.opts.mode === "speedrun" && G2.g.isOpt(j);
function g3OptDo(id, go, by) {
  g2TraceClick((go ? "go " : "skip ") + id);
  if (go) G2.g.goOpt(id, by); else { G2.g.skipOpt(id, by); if (typeof g2GoDrop === "function") g2GoDrop("Skip"); }
  G2.last = "?"; g2Changed();
  if (go) g2GoJob(id, by);
}
function g3Btn(g, text, x, y) {
  const B = G3S.btn, go = text === G3_GO;
  g2rr(g, x, y, B.w, B.h, 6, go ? G2F.now : "rgba(0,0,0,0.3)", go ? G2F.now : G3_OPT_COL, 1);
  g.save(); g.font = g2Font(G3S.btnFont.w, G3S.btnFont.s); g.textAlign = "center"; g.fillStyle = go ? "#1A140A" : G2F.text; if (g.measureText(text).width > B.w - 8) g.font = g2Font(G3S.btnFont.w, 10.5); g.fillText(text, x + B.w / 2, y + 19); g.restore();
}
const fmtT = (sec) => { sec = Math.round(Math.abs(sec)); const hh = Math.floor(sec / 3600), mm = Math.floor((sec % 3600) / 60), ss = sec % 60; return (hh ? hh + ":" + String(mm).padStart(2, "0") : mm) + ":" + String(ss).padStart(2, "0"); };
function g3Still(now) { return G3.pausedAt ? now - G3.pausedAt : G3.awayAt ? now - G3.awayAt : 0; }
function g3Away() {
  if (!g3On()) return;
  const st = G2.g.state, now = Date.now();
  if (G3.awaySt !== st) { G3.awaySt = st; G3.awayAt = 0; }
  if (!G3.awayAt && st.liveAt && now - st.liveAt > 20000) G3.awayAt = st.liveAt;
  if ((G3.front === true && !G2.afterSelect) || G3.pausedAt) {
    if (G3.awayAt) {
      const ms = now - G3.awayAt;
      st.pauseMs = (st.pauseMs || 0) + ms; G3.awayAt = 0;
      if (ms > 30000) post({ type: "g2log", text: "Clock: " + fmtT(ms / 1000) + " away from the game left out" });
    }
    st.liveAt = now;
    if (now - (G3.liveKept || 0) > 30000) { G3.liveKept = now; g2Keep(); }
  } else if (!G3.awayAt) G3.awayAt = now;
  if (!st.clk && !st.wait && fmSplits.m2) {
    const r = st.race && st.race.v === 2 ? st.race : null, a = fmSplits.m2.active, sp = st.raceSpent || {};
    if (!st.t0 && !r) return;
    const n = a && a.character === G2.who ? fmSplitNow() : null;
    const el = r ? Math.max(0, (typeof r.leftAt === "number" ? r.leftAt : g3RaceClock(st, now)) - r.at) : 0;
    const sum = n ? n.total / 1000 : el + Object.keys(sp).reduce((t, k) => t + (r && k === r.area ? 0 : sp[k] || 0), 0);
    const was = st.t0 ? g3Run(st, now) : null;
    st.clk = 1;
    if (was === null || was - sum > 1800) {
      st.t0 = now - (st.pauseMs || 0) - g3Still(now) - sum * 1000;
      if (st.paceLast) { if (was === null) delete st.paceLast; else st.paceLast.run -= was - sum; }
      const run0 = g3RaceClock(st, now) - sum;
      if (typeof st.raceAct0 === "number" && st.raceAct0 < run0) st.raceAct0 = run0;
      post({ type: "g2log", text: "Clock: the run is " + fmtT(sum) + " from " + (n ? "the game's log" : "the zones raced so far") + (was === null ? "" : " (it said " + fmtT(was) + ", time away counted in)") });
    }
    g2Keep();
  }
}
function g3ClockNow() {
  if (!g3On() || !fmSplits.onGame) return null;
  const st = G2.g.state;
  if (!st.t0) return null;
  let n = null; try { n = fmSplitNow(); } catch (e) {  }
  const s = Math.floor(st.wait ? 0 : g3Run(st, Date.now())), hh = Math.floor(s / 3600), mm = Math.floor((s % 3600) / 60);
  return { text: (hh ? hh + ":" + String(mm).padStart(2, "0") : String(mm)) + ":" + String(s % 60).padStart(2, "0"), delta: n && n.a && n.a.character === G2.who ? n.delta : null };
}
function g3Run(st, now) { const p = (st.pauseMs || 0) + g3Still(now); return Math.max(0, (now - st.t0 - p) / 1000); }
function g3Mine() { return (typeof fmChar2 === "object" && fmChar2 && fmChar2.level) || 0; }
function g3Track() {
  if (!g3On()) return;
  const st = G2.g.state, P = G2.route && G2.route.pace, here = st.here && st.here.area, who = G2.who + "";
  const now = Date.now(), v = G2.g.view(), first = (v.group || [])[0] || v.first, act = first ? first.act : 0;
  if (here === "G1_1" && !st.t0) { st.t0 = now; st.wait = 1; g3RaceFresh(st, "a new character's first step into the Riverbank"); }
  if (st.wait && here === "G1_1") { st.t0 = now; st.pauseMs = 0; }
  if (G3.who !== who) { G3.who = who; G3.here = here; G3.act = act; return; }
  if (here && here !== G3.here) {
    G3.here = here;
    if (here === "G1_1" && !st.t0) { st.t0 = now; st.wait = 1; g3RaceFresh(st, "a new character's first step into the Riverbank"); }
    if (st.wait && here !== "G1_1") g3Begin("the next zone");
    const z = P && (P.zones || []).find((x) => x.area === here);
    st.paced = st.paced || {};
    if (z && st.t0 && !st.paced[here]) {
      st.paced[here] = 1;
      const mine = g3Mine();
      const run = g3Run(st, now), back = st.paceLast && st.paceLast.t >= z.t, last = st.paceLast && !back ? st.paceLast : null;
      if (!back) st.paceLast = { area: here, run, t: z.t };
      st.pace = back ? null : { area: here, d: Math.round(last ? (run - last.run) - (z.t - last.t) : run - z.t), lv: mine && z.level ? mine - z.level : null, at: now, from: last ? last.area : null };
      if (st.pace && ((last && run < last.run) || run < 0 || Math.abs(st.pace.d) > 7200)) { post({ type: "g2log", text: "Guide3 pace: " + fmtT(st.pace.d) + " can't be right, not shown" }); st.pace = null; }
      setTimeout(() => { G2.last = "?"; try { g2SendCard(); drawGuide(); } catch (err) {  } }, 120200);
      if (st.pace) post({ type: "g2log", text: "Guide3 pace: " + (st.pace.from ? g2ZoneName(st.pace.from) + " to " : "") + g2ZoneName(here) + " " + (st.pace.d > 0 ? "+" : st.pace.d < 0 ? "-" : "") + fmtT(st.pace.d) + (st.pace.lv === null ? "" : " level " + (st.pace.lv >= 0 ? "+" : "") + st.pace.lv) });
    }
  }
  if (act && G3.act && act > G3.act) {
    const done = G3.act, e = P && (P.actEnd || []).find((x) => x.act === done);
    st.ends = st.ends || {};
    if (!st.ends[done]) {
      st.ends[done] = 1;
      const mine = g3Mine();
      const text = "Act " + done + " done: " + (st.t0 ? fmtT(g3Run(st, now)) + (e ? " · Pro " + fmtT(e.t) : "") + " · " : e ? "Pro " + fmtT(e.t) + " · " : "") + "Level " + (mine || "?") + (e && e.level ? " (Pro " + e.level + ")" : "");
      G3.split = { text, until: now + 10000 };
      post({ type: "g2log", text: "Guide3 act-end: " + text });
      setTimeout(() => { G2.last = "?"; try { g2SendCard(); drawGuide(); } catch (err) {  } }, 10100);
    }
  }
  if (act) G3.act = act;
}
function g3NoBuildLine(v) {
  if (!fmGems.m || fmGemNow() || g2bPob() || window.fmPack) return "";
  const gem = (v.group || []).some((j) => !j.way && j.zone === v.here && /\b(Skill|Support|Spirit) Gem|Gem(bloom|rot) Skull/.test([j.text].concat(j.sub || []).join(" ")));
  return !gem ? "" : (fmGems.m.builds || []).length ? "Pick a Build to See Gem Names" : "Import a Build to See Gem Names";
}
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => { if (e.data && e.data.type === "fmmapask") { if ((e.data.key || "") && !G3.mapAsk) G3W.mapN = (G3W.mapN || 0) + 1; G3.mapAsk = e.data.key || ""; G3W.last = "?"; try { g3SendWarn(); } catch (err) {  } } });
function g3Notes(v) {
  const out = [], st = G2.g.state, here = v.here || (st.here && st.here.area);
  if (G3.split && Date.now() < G3.split.until) out.push({ text: G3.split.text, strong: true });
  if (G2.opts.mode === "speedrun" && st.pace && st.pace.area === here && st.pace.at && Date.now() - st.pace.at < 120000 && g3RaceKind((v.first || {}).act || 1) === "pro") {
    const p = st.pace, lv = p.lv === null ? "" : p.lv === 0 ? " · Same level" : " · " + Math.abs(p.lv) + (Math.abs(p.lv) === 1 ? " level " : " levels ") + (p.lv > 0 ? "over" : "under");
    out.push({ text: "Pace: " + fmtT(p.d) + (p.d > 0 ? " behind Pro" : " ahead of Pro") + lv });
  }
  try { const f = g2FlaskLine(); if (f) out.push({ text: f, strong: true }); } catch (e) {  }
  try { const b = g3NoBuildLine(v); if (b) out.push({ text: b }); } catch (e) {  }
  const help = out.filter((n) => /Life Flask$|See Gem Names$/.test(n.text)).map((n) => n.text).join(" | ");
  if (help !== G3.helpSaid) { if (help) post({ type: "g2log", text: "Guide 3: help line " + help }); G3.helpSaid = help; }
  try { g3ActLines().forEach((n) => out.push(n)); } catch (e) {  }
  return out;
}
function g3Head(v) {
  const z = v.here || v.zone, hz = z ? G2.g.jobs.find((j) => j.zone === z) : null, act = hz ? hz.act : v.first ? v.first.act : 1;
  const name = g2ZoneName(z);
  const a = /^P[0-9]_/i.test(z || "") ? "Interludes" : "Act " + ((/^G([0-9])_/.exec(z || "") || [])[1] || act);
  return a + (name ? " · " + name : "");
}

function g3NoteGroup() {
  if (!g3On()) return;
  const v = G2.g.view(), grp = v.group || [];
  const sig = grp.map((j) => j.id + (j.trip || "")).join(",") + "|" + G2.opts.mode;
  if (sig === G3.lastGroup) return;
  const first = G3.lastGroup === null;
  G3.lastGroup = sig;
  if (first) return;
  const last = grp[grp.length - 1];
  const text = "Guide 3: " + (grp.length ? grp.map((j) => g3Words(j)).join(" | ") + "; waits for " + g3ProofText(last) : "route done") + "; in " + (g2ZoneName(v.here) || "?") + "; " + (G2.opts.mode === "speedrun" ? "Speedrun" : "Normal");
  post({ type: "g2log", text: text.slice(0, 400) });
  const tell = grp[0] ? grp[0].id + (grp[0].trip || "") + (/^Go Through the Door/.test(grp[0].text) ? "door" : "") : "";
  if (G3.desertSaid !== tell) { G3.desertSaid = tell; g3SayDesert(grp[0]); }
}

const G3_OPT_COL = "#9AAAC0", G3_OPT_SAID = new Set();
function g3Tag(g, text, xr, y, gold, xl) {
  g.save(); g.font = g2Font(800, 9.5); g.letterSpacing = "1.2px";
  const pw = Math.max(g.measureText("OPTIONAL").width, g.measureText("SKIP").width) + 16, px = xl != null ? xl : xr - pw;
  g2rr(g, px, y, pw, 17, 8.5, gold ? "rgba(232,184,74,0.10)" : "rgba(168,153,127,0.10)", gold ? G2F.now : "rgba(168,153,127,0.7)", 1);
  g.fillStyle = gold ? G2F.now : "rgba(168,153,127,0.9)"; g.textAlign = "center"; g.fillText(text, px + pw / 2, y + 12.5);
  g.restore(); return pw;
}
function g3SkipParts(p) {
  const out = [{ t: p.name || p.text, c: "rgba(200,188,166,0.85)" }];
  if (p.why) out.push({ t: " · " + p.why, c: "rgba(168,153,127,0.75)" });
  if (p.reward) g3GemParts(" · " + p.reward, true).forEach((x) => out.push(typeof x === "string" ? { t: x, c: "rgba(168,153,127,0.85)" } : x));
  return out;
}
const G3_SPOKEN = { N: "North", NE: "North-east", E: "East", SE: "South-east", S: "South", SW: "South-west", W: "West", NW: "North-west" };
const G3_POINTS = ["E", "NE", "N", "NW", "W", "SW", "S", "SE"];
function g3AtCamp(cur) {
  const p = fmMapSpot(), d = state.zone && state.zone.data;
  return !!p && !!d && (d.exits || []).some((e) => e.to === cur.to && Math.hypot(e.x - p[0], e.y - p[1]) < 500);
}
function g3Portal() {
  try {
    const cur = G2.g.view().cur, here = G2.g.state.here;
    return g2On() && cur && cur.portal && here && here.area === cur.portal && !g2OldPlan() && !(cur.camp && g3AtCamp(cur)) ? g3Words(cur) : "";
  } catch (e) { return ""; }
}
const G3_BESIDE = { across: 90, up: 65, walk: 150 };
function g3PlainStep(path, goal, d, exit) {
  try {
    const cur = G2.g.view().cur, here = G2.g.state.here;
    if (!g2On() || !cur || !here || path.length < 2) return "";
    if (cur.type === "go") { const al = (a) => (G2.route.alias && G2.route.alias[a]) || a; if (!exit || !exit.to || al(exit.to) !== al(cur.to)) return ""; }
    else if (!cur.mark || cur.zone !== here.area || !g2Named((G2.planMarks || {}).marks || [], cur.mark).some((m) => Math.hypot(m.x - goal[0], m.y - goal[1]) <= 60)) return "";
    const words = g3Words(cur).replace(/ at the .*$/, "").replace(/ [(][0-9]+[)]$/, "");
    if (cur.plain) return words;
    let p = path[0], walk = 0;
    for (let i = 1; i < path.length; i++) { walk += Math.hypot(path[i][0] - path[i - 1][0], path[i][1] - path[i - 1][1]); if (Math.hypot(path[i][0] - goal[0], path[i][1] - goal[1]) < 12) break; }
    const door = (d.exits || []).find((e) => Math.hypot(e.x - p[0], e.y - p[1]) < 12), land = door && (d.starts || []).find((s) => s.n === door.n);
    if (land) { walk = Math.max(0, walk - Math.hypot(land.x - p[0], land.y - p[1])); p = [land.x, land.y]; }
    const dx = goal[0] - p[0], dy = goal[1] - p[1], across = Math.abs(dx - dy) / Math.SQRT2, up = Math.abs(dx + dy) / Math.SQRT2;
    if (across > G3_BESIDE.across || up > G3_BESIDE.up || walk > G3_BESIDE.walk) return "";
    const why = cur.id + ": " + Math.round(across) + " across, " + Math.round(up) + " up, walk " + Math.round(walk) + (land ? ", from the landing spot" : "");
    if (G3.besideSaid !== why) { G3.besideSaid = why; post({ type: "g2log", text: "Right beside him, no direction: \"" + words + "\" (" + why + ")" }); }
    return words;
  } catch (e) { return ""; }
}
const G3WAY = "fmWaySaid";
function g3SayWay(words, goal, d, fresh, again) {
  if (!g3On() || !G2.g.state.here) return fresh || again ? words : "";
  if (state.zgo && state.zgo.key === zoneKey()) return fresh ? words : "";
  if (!fresh || !(d.matched || d.partial || d.fixedNote)) return "";
  const h0 = G2.g.state.here, at = h0.area + "|" + h0.seed, visit = at + "|" + ((G2.g.state.zones[at] || {}).n || 0);
  let s = null;
  try { s = JSON.parse(localStorage.getItem(G3WAY) || "null"); } catch (e) { s = null; }
  if (s && s.at === at && performance.now() < 20000) s.visit = visit;
  if (!s || s.visit !== visit || !Array.isArray(s.stops)) s = { at, visit, stops: [] };
  if (s.stops.some((p) => Math.hypot(p[0] - goal[0], p[1] - goal[1]) < 40)) { post({ type: "g2log", text: "Voice: \"" + words + "\" not said, that stop was named on this visit" }); return ""; }
  const two = g3ThenWay(goal, d);
  s.stops.push([goal[0], goal[1]]); if (two) s.stops.push([two.x, two.y]);
  try { localStorage.setItem(G3WAY, JSON.stringify(s)); } catch (e) {  }
  return words + (two ? two.say : "");
}
function g3ThenWay(goal, d) {
  try {
    const far = (p) => Math.hypot(p.x - goal[0], p.y - goal[1]), v = G2.g.view(), al = (a) => (G2.route.alias && G2.route.alias[a]) || a;
    if (G2.g.many(v.cur)) return null;
    const port = (v.group || []).some((j) => j.type === "go" && /Portal/.test(j.text));
    const line = state.zchainAt || [], i = line.findIndex((k) => far(k) < 40);
    let b = i >= 0 && line[i + 1] && !/^the /.test(line[i + 1].name) && !(line[i + 1].n === "exit" && port) ? { x: line[i + 1].x, y: line[i + 1].y, name: line[i + 1].name } : null;
    const rows = v.group || [], pm = G2.planMarks, ok = pm && pm.key === v.here + "|" + G2.g.state.here.seed;
    for (let k = rows.indexOf(v.cur) + 1; !b && k > 0 && k < rows.length; k++) {
      const j = rows[k];
      if (j.type === "go") {
        if (port || (j.by && j.by !== "walk")) break;
        const e = (d.exits || []).find((x) => x.kind === "Entrance" && x.to && al(x.to) === al(j.to));
        if (e) b = { x: e.x, y: e.y, name: g2SpeakName(e.toName || g2ZoneName(j.to)) };
        break;
      }
      const m = ok && j.mark && !j.nomark ? g2Named(pm.marks, j.mark).slice().sort((p, q) => far(p) - far(q))[0] : null;
      if (m && far(m) >= 40) b = { x: m.x, y: m.y, name: g2SpeakName(m.toName) };
    }
    if (!b || !b.name || far(b) < 40) return null;
    const U = (x, y) => [x - y, -(x + y) * 0.75], p = U(goal[0], goal[1]), q = U(b.x, b.y);
    const deg = ((Math.atan2(-(q[1] - p[1]), q[0] - p[0]) * 180 / Math.PI) + 360) % 360;
    b.say = ", then " + (far(b) < 100 ? "" : G3_SPOKEN[G3_POINTS[Math.floor((deg + 22.5) / 45) % 8]].toLowerCase() + " to ") + b.name;
    return b;
  } catch (e) { return null; }
}
function g3InHand(grp) {
  let n = grp.length ? 1 : 0; if (n && grp[0].choose) return grp.filter((j) => j.choose).length;
  while (n < grp.length && grp[n].opt && !(grp[n].done || []).some((d) => d.on !== "waypoint")) n++;
  if (n > 1 && G3.riderSaid !== grp[0].id + n) { G3.riderSaid = grp[0].id + n; try { post({ type: "g2log", text: "Guide3 step in hand: " + grp[0].id + " with optional " + grp.slice(1, n).map((j) => j.id).join(", ") + " under it" }); } catch (e) {  } }
  return n;
}
function g3SeeButtons(g, xl, xr, cy) {
  if (g2Bare()) return;
  const lvl = g2SeeLevel();
  g.save(); g.lineWidth = 2; g.lineCap = "round";
  g.strokeStyle = lvl < G2SEE.length - 1 ? G2F.muted : "rgba(168,153,127,0.3)";
  g.beginPath(); g.moveTo(xl - 5, cy); g.lineTo(xl + 5, cy); g.stroke();
  g.strokeStyle = lvl > 0 ? G2F.muted : "rgba(168,153,127,0.3)";
  g.beginPath(); g.moveTo(xr - 5, cy); g.lineTo(xr + 5, cy); g.moveTo(xr, cy - 5); g.lineTo(xr, cy + 5); g.stroke();
  g.restore();
}
function g3See(d, by) {
  const was = g2SeeLevel(), now = Math.max(0, Math.min(G2SEE.length - 1, was + d));
  if (now === was) return;
  G2.opts.see = now;
  try { g2KeepOpts(); } catch (e) {  }
  post({ type: "g2log", text: "See-through: boxes at " + Math.round(G2SEE[now] * 100) + "% (" + by + ")" });
  G2.last = "?"; G3W.last = "?"; G3RACE.sent = "?";
  try { g2Redraw(); g3SendWarn(); g3SendRace(); } catch (e) {  }
  try { drawGuide(); } catch (e) {  }
}
function g3Pin(g, cx, cy, on) {
  if (g2Bare()) return;
  g.save(); g.translate(cx, cy); g.rotate(Math.PI / 4);
  g.strokeStyle = on ? G2F.now : G2F.muted; g.fillStyle = on ? G2F.now : "transparent"; g.lineWidth = 1.5; g.lineJoin = "round";
  g.beginPath(); g.moveTo(-3, -7); g.lineTo(3, -7); g.lineTo(2.2, -2); g.lineTo(5, 1); g.lineTo(-5, 1); g.lineTo(-2.2, -2); g.closePath();
  if (on) g.fill(); g.stroke();
  g.beginPath(); g.moveTo(0, 1); g.lineTo(0, 7.5); g.stroke();
  g.restore();
}
function g3StayUp(on, by) {
  G2.opts.stayUp = !!on;
  try { g2KeepOpts(); } catch (e) {  }
  post({ type: "g2keepup", on: !!on });
  post({ type: "g2log", text: "Stay Up: " + (on ? "on" : "off") + " (" + by + ")" });
  G2.last = "?"; try { g2Redraw(); } catch (e) {  }
}
(function g3PinHook() {
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => { const m = e.data; if (m && m.type === "g2pin") g3StayUp(G2.opts.stayUp === false, "the pin"); if (m && m.type === "g2see") g3See(m.d > 0 ? -1 : 1, m.d > 0 ? "the +" : "the −"); });
})();

function g3Draw() {
  g2DropPictureKey();
  const box = $("guide-card");
  if (!box) return;
  box.textContent = "";
  box.classList.toggle("hidden", !guide.on);
  if (guideSwitch) guideSwitch();
  if ($("g3-ov-panel")) $("g3-ov-panel").classList.toggle("hidden", !guide.on);
  if (!guide.on) return;
  const v = G2.g.view(), grp = v.group || [];
  const head = h("div", "panel-title");
  head.append(h("span", "", "Leveling Guide"), h("span", "sm-sub", g3Head(v)));
  const modes = h("span", "g2-modes");
  G2_MODES.forEach(([m, label, title]) => {
    const on = G2.opts.mode === m;
    const b = g2Button(label, "btn fm-small-btn g2-tips g2-level" + (on ? " on" : "") + (g2Off(m) ? " g2-off" : ""), () => { if (!on) { g2TraceClick("mode"); g2SetOpt("mode", m); } });
    if (g2Off(m)) b.disabled = true;
    b.setAttribute("aria-pressed", on ? "true" : "false");
    b.title = title;
    modes.append(b);
  });
  head.append(modes);
  box.append(head);
  const act = ((grp[0] || v.first) || {}).act || 1, kind = g3RaceKind(act), hasBest = !!g3RaceBest(act);
  const race = h("div", "g2-modes g3-race");
  race.append(h("span", "sm-sub", "Race"));
  [["best", "My Best"], ["pro", "Pro"]].forEach(([m, label]) => {
    const on = kind === m;
    const b = g2Button(label, "btn fm-small-btn g2-tips g2-level" + (on ? " on" : ""), () => { if (!on) g3RaceSet(m); });
    b.setAttribute("aria-pressed", on ? "true" : "false");
    b.title = m === "best" ? (hasBest ? "Race your own fastest earlier run of this act" : "No earlier run of this act yet: Pro until there is one") : "Race the pro's run";
    race.append(b);
  });
  box.append(race);
  const now = h("div", "g2-now");
  g3Notes(v).forEach((n) => now.append(h("div", n.warn ? "g2-warn" : n.strong ? "g3-split" : "g2-then", n.text)));
  if (v.mode === "end" || v.mode === "new") now.append(h("div", "g2-step", v.mode === "new" ? "This part of the guide is being built" : "The campaign route is done"));
  g3DrawSteps(now, v, grp);
  const lv = g2LevelLine(v);
  if (lv.text && !lv.warn) now.append(h("div", "g2-then", lv.text));
  const keys = h("div", "g2-buttons");
  keys.append(g2KeyButton("back", "Back", "btn", () => {
    g2TraceClick("back");
    const u = G2.g.undo();
    post({ type: "g2log", text: "Guide3 Back pressed: " + (u ? "took back " + ((u.ids || []).join(", ") || (u.sync ? "a Sync Guide" : u.adopt ? "a catch-up" : "a jump")) : "nothing to take back") });
    G3.sync = u ? (G3.sync && G3.sync.back ? null : G3.sync) : { line: "Nothing to take back", back: true };
    G2.last = "?"; g2Changed();
  }));
  keys.append(g2KeyButton("next", "Next", "btn", () => {
    g2TraceClick("next");
    const ids = (grp[0] && grp[0].way ? grp.slice(1, 2) : grp.slice(0, 1)).filter((j) => !j.way).map((j) => j.id);
    ids.forEach((id) => G2.g.tick(id, true));
    post({ type: "g2log", text: "Guide3 Next pressed: " + (ids.length ? ids.join(", ") + " marked done by hand" : grp[0] ? "no step here, " + grp[0].text : "nothing on show") });
    G2.last = "?"; g2Changed();
  }));
  keys.append(g2KeyButton("sync", "Sync Guide", "btn", () => { g2TraceClick("sync"); g3SyncAsk(); }));
  now.append(keys);
  if (G3.sync) {
    const c = G3.sync, row = h("div", "g2-tip g2x-catch");
    row.append(h("span", "", c.wait ? "Reading the game's log..." : c.line));
    if (c.undo) row.append(g2Button("Undo", "chip", () => { const u = G2.g.undo(); post({ type: "g2log", text: "Guide3 Sync Guide undone" + (u && u.sync ? "" : ": nothing to undo") }); G3.sync = null; G2.last = "?"; g2Changed(); }));
    if (!c.wait) row.append(g2Button("Got It", "chip", () => { G3.sync = null; drawGuide(); }));
    now.append(row);
  }
  box.append(now);
  box.append(g3DoneBox());
  const ovp = $("g3-ov-panel");
  if (ovp) { ovp.textContent = ""; ovp.classList.remove("hidden"); ovp.append(g3OverlayCard(v)); }
  else box.append(g3OverlayCard(v));
}
function g3DoneBox() {
  const st = G2.g.state, seen = new Set(), list = [];
  const how = { log: "Log", far: "Log", passed: "Passed", you: "You", bossbar: "Boss Bar", jump: "Jump" };
  for (let i = (st.undo || []).length - 1; i >= 0 && list.length < 10; i--) {
    const ids = (st.undo[i].ids || []).slice().reverse();
    for (const id of ids) {
      if (list.length >= 10) break;
      const j = G2.g.byId[id];
      if (!j || seen.has(id) || !st.done[id]) continue;
      seen.add(id); list.push(j);
    }
  }
  const card = h("div", "g3-ovcard g3-donebox" + (G3.doneOpen ? " open" : ""));
  const head = h("div", "g3-donehead");
  head.append(h("span", "g3-optlab", "Done"), h("span", "g3-donecount", list.length ? list.length + (list.length === 1 ? " step" : " steps") : "Nothing yet"));
  if (list.length) {
    const fold = h("button", "g3-donefold", G3.doneOpen ? "▾" : "▸");
    fold.title = G3.doneOpen ? "Close" : "Open";
    fold.addEventListener("click", () => { G3.doneOpen = !G3.doneOpen; g2TraceClick("done:" + (G3.doneOpen ? "open" : "close")); card.replaceWith(g3DoneBox()); });
    head.append(fold);
  }
  card.append(head);
  if (!list.length || !G3.doneOpen) return card;
  list.forEach((j) => {
    const row = h("div", "g3-donerow");
    row.title = "Go back to this step";
    row.append(h("span", "g3-donehow", how[st.done[j.id]] || "Done"), h("span", "g3-donetext", g3Words(j)));
    row.addEventListener("click", () => {
      g2TraceClick("done:" + j.id);
      if (typeof g3JumpTo === "function") g3JumpTo(j.id, "Done box click");
    });
    card.append(row);
  });
  return card;
}
function g3OverlayCard(v) {
  const card = h("div", "g3-ovcard");
  const pct = Math.round(G2SEE[g2SeeLevel()] * 100);
  card.append(h("div", "g3-optlab", "Overlay · Boxes " + pct + "%"));
  const off = v.hidden || g2AnyClosed();
  if (off) card.append(h("div", "g2-warn", v.hidden ? "Overlays hidden" : "An overlay is closed"));
  const row = h("div", "g2-buttons");
  row.append(g2KeyButton("hide", off ? "Show Overlays" : "Hide Overlays", "btn", () => {
    g2TraceClick("hide");
    g2HideKey("button");
    post({ type: "g2log", text: "Overlay card: " + (off ? "Show Overlays" : "Hide Overlays") + " pressed" });
  }));
  row.append(g2KeyButton("seeless", "Boxes −", "btn", () => g3See(1, "the window's −")));
  row.append(g2KeyButton("seemore", "Boxes +", "btn", () => g3See(-1, "the window's +")));
  const up = G2.opts.stayUp !== false;
  row.append(g2KeyButton("stayup", up ? "Stay Up: On" : "Stay Up: Off", "btn", () => g3StayUp(!up, "the Overlay card")));
  card.append(row);
  return card;
}

function g3Select(text, go) {
  const want = String(text).toLowerCase().replace(/[^a-z0-9_]/g, "");
  if (want.length < 2) return;
  let names = [];
  try { names = Object.keys(localStorage).filter((k) => k.indexOf("g2:") === 0).map((k) => k.slice(3)).filter((n) => n && n.charAt(0) !== "_" && n.slice(-1) !== "*"); } catch (e) { names = []; }
  const key = (n) => n.toLowerCase().replace(/[^a-z0-9_]/g, "");
  const hit = names.find((n) => key(n) === want) || names.filter((n) => want.indexOf(n.toLowerCase().replace(/[^a-z0-9_]/g, "")) >= 0).sort((a, b) => b.length - a.length)[0];
  if (!hit || hit === G2.who) return;
  let saved = null;
  try { saved = JSON.parse(localStorage.getItem("g2:" + hit) || "null"); } catch (e) { saved = null; }
  if (!saved) return;
  G2.who = hit; G2.g = fmGuide2Core.make(G2.route, saved, G2.opts);
  G2.heldFor = hit; G2.heldName = undefined; G2.afterSelect = false; G2.unsure = null;
  G3.who = null; G2.last = "?";
  post({ type: "g2log", text: "Guide3 select: " + hit + " (read on the character list" + (go ? ", Enter" : "") + ")" });
  g2Redraw();
}

(function g3Hook() {
  const baseSend = g2SendCard, baseDraw = g2Draw, baseRedraw = g2Redraw;
  g2SendCard = function () { if (g3On()) return g3SendCard(); return baseSend.apply(this, arguments); };
  g2Draw = function () { if (g3On() && G2.opts.asked) return g3Draw(); return baseDraw.apply(this, arguments); };
  g2Redraw = function () { try { g3Track(); } catch (e) {  } try { g3NoteGroup(); } catch (e) {  } return baseRedraw.apply(this, arguments); };
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (!m || !g3On()) return;
      if (m.type === "g3front") { G3.front = !!m.on; try { g3Away(); } catch (err) {  } }
      else if (m.type === "g3pause") {
        if (m.on) G3.pausedAt = Date.now();
        else { G3.pausedAt = 0; const st = G2.g.state; st.pauseMs = (st.pauseMs || 0) + Math.max(0, Number(m.ms) || 0); g2Keep(); }
      } else if (m.type === "g3select" && m.text) g3Select(String(m.text), !!m.go);
      else if (m.type === "g3reward" && Array.isArray(m.lines)) {
        let did = null;
        for (const t of m.lines) { did = G2.g.reward(String(t)); if (did) break; }
        post({ type: "g2log", text: "Guide3 reward read: " + m.lines.join(" | ").slice(0, 200) + (did ? " -> " + did.text : " (no step)") });
        if (did) g2Changed();
      } else if (m.type === "g3death") {
        const st = G2.g.state, a = String(m.area || (st.here && st.here.area) || "");
        if (a) { st.deaths = st.deaths || {}; st.deaths[a] = (st.deaths[a] || 0) + 1; g2Keep(); post({ type: "g2log", text: "Guide3 death: " + g2ZoneName(a) + " (" + st.deaths[a] + " here)" }); }
      }
      if (m.type === "g3bossback" && G2.g.bossAlive && G2.g.bossAlive(g2xArea(String(m.area || "")), "", m.re ? String(m.name || "") : "")) { G2.last = "?"; g2Changed(); }
      if (m.type === "g3bossfight" && m.on && G2.g.state.here && G2.g.state.here.area === g2xArea(String(m.area || ""))) G2.g.state.barIn = G2.g.state.here.area + "|" + G2.g.state.here.seed;
      if (m.type === "g3bossfight" && m.on && m.name && G2.g.barUp) { const j = G2.g.barUp(g2xArea(String(m.area || "")), String(m.name)); if (j) { post({ type: "g2log", text: "Boss bar: up, " + j.id + " done" }); G2.last = "?"; g2Changed(); } }
      if (m.type === "g3bosskill") {
        const r = G2.g.bossBar ? G2.g.bossBar(g2xArea(String(m.area || "")), String(m.name || ""), +m.health || 0) : { job: null, why: "no guide" }, j = r.job;
        post({ type: "g2log", text: "Boss bar: " + (j ? "counted " + j.id + " killed" : "a kill, nothing counted: " + r.why) + " (health last seen " + Math.round((+m.health || 0) * 100) + "%" + (m.name ? ", name read" : "") + ")" });
        if (j || /is optional/.test(r.why)) { G2.last = "?"; g2Changed(); }
      }
      else if (m.type === "g2opt" && typeof m.id === "string" && m.id.indexOf("guide:") === 0) { if (typeof g3GuideOpen === "function") g3GuideOpen(m.id.slice(6), "game card"); }
      else if (m.type === "g2opt" && m.id === "nohelp") g3HelpOff("Skip Help on the card");
      else if (m.type === "g2opt" && m.id === "bossx") { if (g3NearX()) return; G3F.shut = G3F.said; post({ type: "g2log", text: "Boss tips card: closed with its X, " + G3F.said }); G2.last = "?"; g3SendCard(); }
      else if (m.type === "g2opt" && typeof m.id === "string" && /^(go|skip):/.test(m.id)) { const go = m.id[0] === "g"; g3OptDo(m.id.slice(go ? 3 : 5), go, go ? "card's Go" : "card's Skip"); }
      else if (m.type === "g2opt" && typeof m.id === "string" && m.id.indexOf("step:") === 0) { const id = m.id.slice(5); if ((G2.g.view().pieces || []).some((p) => p.job.id === id)) g3OptDo(id, true, "game card"); else g2GoJob(id, "game card"); }
      else if (m.type === "g2opt" && typeof m.id === "string" && m.id.indexOf("tick:") === 0) {
        const id = m.id.slice(5), vw = G2.g.view(), grp = vw.group || [];
        if (id === "_g3catch") { post({ type: "g2log", text: "Guide3 card: New Character Here? Catch Me Up pressed" }); g2CatchMeAsk(); return; }
        if (grp.some((x) => x.id === id) || (vw.pieces || []).some((p) => p.job.id === id)) { G2.g.tick(id, true); post({ type: "g2log", text: "Guide3 card tick " + id }); G2.last = "?"; g2Changed(); }
      }
      else if (m.type === "g2opt" && m.id) { g2TraceClick("opt " + m.id); G2.g.togglePick(String(m.id), "overlay click"); G2.last = "?"; g2Changed(); }
    });
  }
})();

const G3W = { last: "", shown: {}, hidden: {}, since: {}, here: null, scale: 1 };
function g3Gap(mine) { return 3 + Math.floor(mine / 16); }
const G3_GONE = new Set(["G1_1"]);
function g3Reachable(zone) { return !G3_GONE.has(zone); }
function g3Behind(j) { const v = G2.g.view(), c = v.cur ? v.cur._i : Infinity; return j._i < c; }
function g3RewardStep(j) { return !!j && (j.done || []).some((d) => d.on === "points" || (d.on === "reward" && /spirit|passive|resist|life|mana|stun|charm slot|attribute|skill point/i.test(String(d.has || "")))); }
G3W.act = null;
function g3ActLeave() {
  const g = G2.g, here = g.state.here && g.state.here.area;
  if (G3W.act && G3W.act.zone !== here) { G3W.act = null; G2.last = "?"; try { g2Changed(); } catch (e) {  } }
  if (!g.leaving || !g.leaving() || !G3P.loaded || G3P.who !== G2.who) return;
  const r = g.takeLeave((j) => g3Proven(j));
  if (r && r.lines.length) { G3W.act = { act: r.act, zone: here, ids: r.lines.map((x) => x.id) }; G2.last = "?"; try { g2Changed(); } catch (e) {  } }
  try { g2Keep(); } catch (e) {  }
}
function g3ActLines() {
  const a = G3W.act;
  if (!a || !G2.g || !G2.g.missedRewards) return [];
  const open = G2.g.missedRewards(a.act, (j) => g3Proven(j)).filter((x) => a.ids.includes(x.id));
  const out = open.slice(0, 6).map((x) => ({ text: "Missed in Act " + a.act + ": " + x.text, warn: true }));
  if (open.length > 6) out.push({ text: "And " + (open.length - 6) + " More Missed in Act " + a.act, warn: true });
  return out;
}
function g3WarnZone() {
  try { g3ActLeave(); } catch (e) {  }
  const st = G2.g.state, here = st.here && st.here.area;
  if (!here || here === G3W.here) return;
  const from = G3W.here;
  G3W.here = here; G3W.hidden = {};
  if (!from) return;
  const list = st.redMiss || [], add = G2.g.jobs.filter((x) => x.zone === from && G2.g.isStep(x) && g3RewardStep(x) && !g3Proven(x) && !list.includes(x.id)).map((x) => x.id);
  if (add.length) { st.redMiss = list.concat(add); try { g2Keep(); } catch (e) {  } }
}
const G3P = { who: null, rewards: [], points: [], asked: 0, tries: 0, loaded: false };
function g3ProofsAsk() {
  const who = G2.who;
  if (!who || String(who).charAt(0) === "_" || (G3P.who === who && G3P.asked)) return;
  G3P.who = who; G3P.asked = Date.now(); G3P.rewards = []; G3P.loaded = false;
  post({ type: "g3proofs", name: who });
}
function g3RewardText(d) { return String((d && d.has) || "").toLowerCase().replace(/[^a-z0-9% ]/g, " ").replace(/\s+/g, " ").trim(); }
function g3Proven(j) {
  const hist = { loaded: G3P.loaded && G3P.who === G2.who, rewards: G3P.rewards, points: G3P.points || [] };
  return fmGuide3Core.rewardProven(j, G2.g.state.done[j.id], hist, G2.g.jobs, (x, d) => {
    const m = /(fire|cold|lightning) resistance/i.exec(d.has || "");
    return !!(m && x.act <= 1 && G3R.vals && typeof G3R.vals[m[1].toLowerCase()] === "number" && G3R.vals[m[1].toLowerCase()] >= 10);
  });
}
(function g3ProofsHook() {
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || m.type !== "g3proofs") return;
    if (m.busy && G3P.tries < 5) { G3P.tries++; G3P.asked = 0; setTimeout(g3ProofsAsk, 3000); return; }
    G3P.tries = 0;
    if (m.name !== G3P.who) return;
    G3P.loaded = true;
    G3P.rewards = (m.events || []).filter((x) => x.k !== "points").map((x) => String(x.text || "").toLowerCase().replace(/[^a-z0-9% ]/g, " ").replace(/\s+/g, " ").trim());
    G3P.points = (m.events || []).filter((x) => x.k === "points").map((x) => x.n);
    post({ type: "g2log", text: "Warn bar proofs: " + G3P.rewards.length + " rewards in the whole log for " + m.name });
    G3W.last = "?"; try { g3SendWarn(); } catch (err) {  }
  });
  setInterval(() => { try { if (g3On()) g3ProofsAsk(); } catch (err) {  } }, 2000);
})();
function g3Warnings() {
  const out = [];
  if (!g3On()) return out;
  const st = G2.g.state, v = G2.g.view(), here = st.here && st.here.area, mine = g3Mine(), zone = v.level || 0;
  try { g3SkillWarnings().forEach((w) => out.push(w)); } catch (e) {  }
  const grp = v.raw || v.group || [];
  if (here && !G2.g.isTown(here) && grp.length) {
    const zones = new Set(grp.map((j) => j.zone).concat(grp.map((j) => j.to).filter(Boolean)));
    const ci = G2.g.jobs.indexOf(grp[0]);
    const later = G2.g.jobs.findIndex((j, i) => i > ci && G2.g.isStep(j) && (j.zone === here || j.to === here));
    const before = G2.g.jobs.some((j, i) => i <= ci && (j.zone === here || j.to === here));
    if (!zones.has(here) && later > ci && !before) out.push({ key: "ahead:" + here, jump: later, text: "Ahead of the guide: still on " + g2ZoneName(grp[0].zone) + ". Click to jump here" });
  }
  if (mine && zone && here && !G2.g.isTown(here)) {
    const gap = g3Gap(mine);
    if (zone - mine > gap && !g3RedLow()) out.push({ key: "under:" + here, text: (zone - mine) + " Levels Under: XP Penalty. Farm This Zone" });
    else if (mine - zone > gap) out.push({ key: "over:" + here, text: (mine - zone) + " Levels Over: XP Penalty. Skip Mobs And Move On" });
  }
  if (G3.mapAsk && G2.opts.arrow !== false && G2.opts.mapWarn !== false) out.push({ key: "map:" + (G3W.mapN || 0), dont: true, text: "Arrow Needs The Overlay Map On (" + G3.mapAsk + ")" });
  const now = Date.now();
  out.forEach((w) => { if (!G3W.since[w.key]) G3W.since[w.key] = now; });
  Object.keys(G3W.since).forEach((k) => { if (!out.some((w) => w.key === k)) delete G3W.since[k]; });
  out.sort((a, b) => G3W.since[b.key] - G3W.since[a.key]);
  return out.filter((w) => !G3W.hidden[w.key]);
}
const G3R = { vals: null, at: 0, leftAt: 0, here: null };
function g3ResZone() {
  const here = G2.g.state.here && G2.g.state.here.area;
  if (G3R.vals && here && G3R.here && here !== G3R.here && !G3R.leftAt) G3R.leftAt = Date.now();
}
function g3Alt(on) { if (!!G3W.alt === !!on) return; G3W.alt = !!on; try { g3SendWarn(); } catch (e) {  } }
function g3SendWarn() {
  try { if (g3On()) g3ResZone(); } catch (e) {  }
  if (!g3On()) return;
  try { g3WarnZone(); } catch (e) {  }
  if (typeof g3SendRed === "function" && g3SendRed()) return;
  const list = g2On() && state.overlay && !g2Gone("warn") ? g3Warnings() : [];
  const keys = {};
  const pre = (k) => (/^res/.test(k) ? "Warn bar res: " : "Warn bar: ");
  list.forEach((w) => { keys[w.key] = w.text; if (!G3W.shown[w.key]) post({ type: "g2log", text: pre(w.key) + "show " + w.text }); });
  Object.keys(G3W.shown).forEach((k) => { if (!keys[k]) post({ type: "g2log", text: pre(k) + "hide " + G3W.shown[k] + (G3W.hidden[k] ? " (closed by its x)" : "") }); });
  G3W.shown = keys;
  const ghost = !list.length && G3W.alt && g2On() && state.overlay && !g2Gone("warn");
  if (!list.length && !ghost) { if (G3W.last !== "") { G3W.last = ""; post({ type: "g3warn", png: null }); } return; }
  const k = G3W.scale || 1, sig = JSON.stringify([list, k, ghost]);
  if (sig === G3W.last) return;
  G3W.last = sig;
  const M = 12, rowH = 30, W = 560, H = Math.max(1, list.length) * rowH;
  const c = document.createElement("canvas");
  c.width = Math.round((W + M * 2) * k); c.height = Math.round((H + M * 2) * k);
  const g = c.getContext("2d");
  g.scale(k, k); g.translate(M, M); g.textBaseline = "alphabetic"; g.textAlign = "left";
  g2Panel(g, 0, 0, W, H);
  g2Grip(g, 14, rowH / 2 - 6);
  const xs = [];
  if (ghost) { g.font = g2Font(600, 15); g.fillStyle = G2F.muted; g.fillText("Warning Bar", 46, rowH / 2 + 5); }
  list.forEach((w, i) => {
    const y = i * rowH;
    if (i) { g.fillStyle = G2F.frame; g.fillRect(14, y, W - 28, 1); }
    g.beginPath(); g.moveTo(46, y + 7); g.lineTo(55, y + 23); g.lineTo(37, y + 23); g.closePath(); g.fillStyle = "#FF9C7A"; g.fill();
    g.font = g2Font(800, 11); g.fillStyle = "#1A1208"; g.textAlign = "center"; g.fillText("!", 46, y + 21.5); g.textAlign = "left";
    let dw = 0;
    if (w.dont) {
      g.font = g2Font(600, 12); dw = Math.ceil(g.measureText("Don't Show Again").width) + 16;
      g.fillStyle = G2F.muted; g.textAlign = "right"; g.fillText("Don't Show Again", W - 40, y + 20); g.textAlign = "left";
      g.fillRect(W - 40 - dw + 16, y + 23, dw - 16, 1);
      xs.push({ key: "dont:" + w.key, box: [W - 40 - dw + 8 + M, y + 2 + M, dw, rowH - 4].map((n) => Math.round(n * k)) });
    }
    const f = g2FitFont(g, [w.text], 600, 16, false, W - 66 - 36 - dw);
    g2Rich(g, [w.text], 66, y + 21, f, G2F.text, W - 66 - 36 - dw);
    g2Close(g, W - 19, y + rowH / 2);
    if (typeof w.jump === "number") xs.push({ key: "jump:" + w.key, box: [66 + M, y + 2 + M, W - 66 - 40, rowH - 4].map((n) => Math.round(n * k)) });
    xs.push({ key: w.key, box: [W - 19 - 14 + M, y + rowH / 2 - 14 + M, 28, 28].map((n) => Math.round(n * k)) });
  });
  post({ type: "g3warn", png: c.toDataURL("image/png"), scale: k, xs,
    grip: [17 - 14 + M, rowH / 2 - 14 + M, 28, 28].map((n) => Math.round(n * k)) });
}
let g3GoneSaid = "";
function g3TellGone() {
  try {
    const hidden = g2Poe2() && g2Hidden(), closed = g2Poe2() ? Object.keys(G2.closed).filter((k) => G2.closed[k]) : [];
    const sig = (hidden ? "1" : "0") + closed.join(",");
    if (sig === g3GoneSaid) return;
    g3GoneSaid = sig;
    post({ type: "g2gone", hidden, closed });
  } catch (e) {  }
}
(function g3WarnHook() {
  const base = sendOverlay;
  sendOverlay = function () { base(); try { g3SendWarn(); } catch (e) {  } g3TellGone(); };
  setInterval(() => { try { g3SendWarn(); } catch (e) {  } g3TellGone(); }, 1000);
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (!m) return;
      if (m.type === "g3alt") { g3Alt(!!m.on); return; }
      if (m.type === "g2hover") {
        const on = !!m.on;
        if (on === !!G2.hover) return;
        G2.hover = on;
        if (!g2SeeF()) { G2.last = "?"; G3W.last = "?"; G3RACE.sent = "?"; try { g2Redraw(); g3SendWarn(); g3SendRace(); } catch (e) {  } }
        return;
      }
      if (m.type === "g3res" && m.vals && g3On()) {
        g3ResKeep(m.vals); G3R.vals = m.vals; G3R.at = Date.now(); G3R.leftAt = 0; G3R.here = G2.g.state.here && G2.g.state.here.area;
        post({ type: "g2log", text: "Warn bar res: read " + JSON.stringify(m.vals) });
        G3W.last = "?"; g3SendWarn();
      } else if (m.type === "g3inv" && g3On()) {
        g3InvRead(m);
      } else if (m.type === "g3vit" && m.vals && g3On()) {
        G3R.vit = m.vals; post({ type: "g2log", text: "Warn bar vitals: read " + JSON.stringify(m.vals) });
      } else if (m.type === "fmlog2" && m.kind === "reward" && G3R.vals) {
        G3R.vals = null; post({ type: "g2log", text: "Warn bar res: a reward came in, the read totals are dropped until the next C" });
        G3W.last = "?"; setTimeout(() => { try { g3SendWarn(); } catch (err) {  } }, 0);
      } else if (m.type === "g3warnx" && m.key && String(m.key).indexOf("jump:ahead:") === 0) {
        const here = String(m.key).slice(11), js = G2.g.jobs, ci = js.indexOf(G2.g.view().first);
        const t = js.find((j, i) => i > ci && G2.g.isStep(j) && j.zone === here && j.type !== "go") || js.find((j, i) => i > ci && G2.g.isStep(j) && j.to === here);
        post({ type: "g2log", text: "Warn bar: Ahead of the guide clicked in " + here + (t ? ", jump to " + t.id : ", no step of this zone ahead") });
        if (t) g3JumpTo(t.id, "warn bar");
        G3W.last = "?"; g3SendWarn();
      } else if (m.type === "g3warnx" && String(m.key || "").indexOf("dont:map:") === 0) {
        g2SetOpt("mapWarn", false); post({ type: "g2log", text: "Map warning: Don't Show Again clicked (Settings brings it back)" }); G3W.last = "?"; g3SendWarn();
      } else if (m.type === "g3warnx" && m.key) { if (String(m.key).indexOf("map:") === 0) post({ type: "g2log", text: "Map warning: closed by its x, back the next time" }); G3W.hidden[String(m.key)] = true; G3W.last = "?"; g3SendWarn(); }
      else if (m.type === "overlaysize" && typeof m.warn === "number") { G3W.scale = m.warn; G3W.last = "?"; g3SendWarn(); }
    });
  }
})();

const G3RACE = { last: null, scale: 1, actOf: null };
function g3RaceActOf(area) {
  if (!G3RACE.actOf || G3RACE.actOf.n !== G2.g.jobs.length) {
    const m = { n: G2.g.jobs.length };
    G2.g.jobs.forEach((j) => { if (j.zone && !(j.zone in m)) m[j.zone] = j.act; });
    G3RACE.actOf = m;
  }
  const a = G3RACE.actOf[area];
  if (a) return a;
  const x = /^G(\d+)_/.exec(area || "");
  return x ? +x[1] : 0;
}
function g3RaceIsTown(area) { return !area || /_town$|^Hideout/i.test(area) || (G2.g.isTown && G2.g.isTown(area)); }
function g3RaceList(zones, act) {
  const list = [], all = (zones || []).filter((z) => z && z[0] && !g3RaceIsTown(z[0]));
  let end = null;
  for (const [area, t] of all) {
    const a = g3RaceActOf(area);
    if (a === act && !list.some((x) => x.area === area)) list.push({ area, t });
    else if (a > act && list.length) { end = t; break; }
  }
  if (list.length < 2 || end === null) return null;
  const t0 = list[0].t;
  return { list: list.map((x) => ({ area: x.area, t: x.t - t0 })), end: end - t0 };
}
function g3RaceBest(act) {
  const m2 = typeof fmSplits === "object" && fmSplits && fmSplits.m2;
  let best = null;
  ((m2 && m2.race) || []).forEach((r) => {
    const l = g3RaceList(r.zones, act);
    if (l && l.list.concat({ t: l.end }).some((x, i, a) => i && !(x.t >= a[i - 1].t && x.t - a[i - 1].t < 10800))) return;
    if (l && (!best || l.end < best.end)) best = Object.assign(l, { who: r.character || "" });
  });
  return best;
}
function g3RacePro(act) {
  const P = G2.route && G2.route.pace;
  return P ? g3RaceList((P.zones || []).map((z) => [z.area, z.t]), act) : null;
}
function g3RaceKind(act) {
  const want = G2.opts.race;
  if (want === "pro") return "pro";
  if (want === "best") return "best";
  return g3RaceBest(act) ? "best" : "pro";
}
function g3RaceTarget(act, area) {
  const pick = g3RaceKind(act), one = (kind) => {
    const t = kind === "best" ? g3RaceBest(act) : g3RacePro(act);
    if (!t || (area && !t.list.some((x) => x.area === area))) return null;
    return Object.assign(t, { kind, name: kind === "best" ? "My Best" : "Pro" });
  };
  return one(pick) || one(pick === "best" ? "pro" : "best");
}
function g3RaceZoneT(tg, area) {
  const i = tg.list.findIndex((x) => x.area === area);
  if (i < 0) return null;
  return { at: tg.list[i].t, dur: (i + 1 < tg.list.length ? tg.list[i + 1].t : tg.end) - tg.list[i].t };
}
function g3RaceSet(m) {
  G2.opts.race = m;
  try { g2KeepOpts(); } catch (e) {  }
  const st = G2.g.state, r = st.race;
  if (r) { const tg = g3RaceTarget(r.act, r.area), zt = tg ? g3RaceZoneT(tg, r.area) : null; r.dur = zt ? zt.dur : null; r.name = tg ? tg.name : ""; r.actEnd = tg ? tg.end : null; }
  post({ type: "g2log", text: "Race: target " + (m === "best" ? "My Best" : "Pro") });
  G3RACE.sent = "?"; g3SendRace(); drawGuide();
}
function g3RaceClock(st, now) { return (now - (st.pauseMs || 0) - g3Still(now)) / 1000; }
function g3Sign(d) { return (d > 0 ? "+" : d < 0 ? "-" : "±") + fmtT(Math.abs(d)); }
function g3Begin(why) {
  const st = G2.g && G2.g.state;
  if (!st || !st.wait) return;
  st.wait = 0;
  const now = Date.now();
  st.t0 = now; st.pauseMs = 0; st.clk = 1;
  if (st.race && st.race.v === 2 && st.race.area === "G1_1") st.race.at = g3RaceClock(st, now);
  post({ type: "g2log", text: "Clock: the run started at " + why + " (not at the Riverbank's loading)" });
}
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m || !g3On()) return;
    if (m.type === "fmlog2" && m.kind === "speech" && m.who === "Wounded Man") g3Begin("the Wounded Man's first words");
    else if (m.type === "fmchar2" && m.live === true && m.level >= 2) g3Begin("the first level");
  });
}
function g3RaceFresh(st, why) {
  const had = st.race && st.race.v === 2 ? st.race.area : null;
  st.race = null; st.raceSeen = {}; st.raceSpent = {}; delete st.raceAct0; delete st.raceActTop;
  G3RACE.last = null; G3RACE.sent = "?";
  post({ type: "g2log", text: "Race: reset at " + why + (had ? " (an old race in " + g2ZoneName(had) + " dropped)" : "") });
}
function g3RaceRun0(st) { return st.t0 ? (st.t0 - (st.pauseMs || 0)) / 1000 : null; }
function g3RaceTrack() {
  if (!g3On()) return;
  const st = G2.g.state, here = st.here && st.here.area;
  const run0 = g3RaceRun0(st);
  if (run0 !== null && st.race && st.race.v === 2 && st.race.at < run0 - 2) g3RaceFresh(st, "a race older than this character's run (run " + fmtT(g3Run(st, Date.now())) + ")");
  if (st.wait && st.race && st.race.v === 2 && st.race.area === "G1_1" && here === "G1_1") st.race.at = g3RaceClock(st, Date.now());
  const rr = st.race, tnow = g3RaceClock(st, Date.now());
  if (rr && rr.v === 2 && here) {
    if (here !== rr.area && typeof rr.leftAt !== "number") rr.leftAt = tnow;
    else if (here === rr.area && typeof rr.leftAt === "number") { rr.at += tnow - rr.leftAt; rr.leftAt = null; }
  }
  if (!here || g3RaceIsTown(here)) return;
  if (st.race && st.race.v !== 2) { st.race = null; st.raceSeen = {}; }
  st.raceSeen = st.raceSeen || {};
  st.raceSpent = st.raceSpent || {};
  if (st.raceSeen[here]) {
    const r0 = st.race;
    if (r0 && r0.area !== here) {
      st.raceSpent[r0.area] = Math.max(0, (typeof r0.leftAt === "number" ? r0.leftAt : g3RaceClock(st, Date.now())) - r0.at);
      const mine0 = g3RaceClock(st, Date.now()), act0 = g3RaceActOf(here), tgb = act0 ? g3RaceTarget(act0, here) : null, ztb = tgb ? g3RaceZoneT(tgb, here) : null;
      const had = st.raceSpent[here] || 0;
      st.race = { v: 2, area: here, at: mine0 - had, act: act0, dur: ztb ? ztb.dur : null, name: tgb ? tgb.name : "", actEnd: tgb ? tgb.end : null };
      post({ type: "g2log", text: "Race: back in " + g2ZoneName(here) + ", its clock goes on from " + fmtT(had) + (ztb ? " (target " + fmtT(ztb.dur) + ", " + tgb.name + ")" : " (no target here)") });
      return;
    }
    if (r0 && r0.area === here && (r0.dur === null || r0.dur === undefined)) {
      const tg0 = g3RaceTarget(r0.act, here), zt0 = tg0 ? g3RaceZoneT(tg0, here) : null;
      if (zt0) { Object.assign(r0, { dur: zt0.dur, name: tg0.name, actEnd: tg0.end }); post({ type: "g2log", text: "Race: " + g2ZoneName(here) + " target " + fmtT(zt0.dur) + " (" + tg0.name + ")" }); }
    }
    return;
  }
  st.raceSeen[here] = 1;
  const now = Date.now(), mine = g3RaceClock(st, now), act = g3RaceActOf(here), tg = act ? g3RaceTarget(act, here) : null;
  const r = st.race;
  if (r && r.area !== here) {
    const spent = (typeof r.leftAt === "number" ? r.leftAt : mine) - r.at;
    st.raceSpent[r.area] = Math.max(0, spent);
    if (r.dur !== null && r.dur !== undefined && spent >= 0 && spent < 10800) {
      const d = Math.round(spent - r.dur);
      let total = null;
      const zt = tg && act === r.act ? g3RaceZoneT(tg, here) : null;
      if (zt && typeof st.raceAct0 === "number") total = Math.round((mine - st.raceAct0) - zt.at);
      else if (act !== r.act && typeof st.raceAct0 === "number" && typeof r.actEnd === "number") total = Math.round((mine - st.raceAct0) - r.actEnd);
      G3RACE.last = { d, total, until: now + 8000, kind: r.name };
      post({ type: "g2log", text: "Race: " + g2ZoneName(r.area) + " " + g3Sign(d) + " (" + fmtT(spent) + " vs " + r.name + " " + fmtT(r.dur) + ")" + (total === null ? "" : "; act total " + g3Sign(total)) });
    }
  }
  if (!r || act > (st.raceActTop || (r ? r.act : 0))) { st.raceAct0 = mine; st.raceActTop = act; }
  const zt = tg ? g3RaceZoneT(tg, here) : null;
  const at0 = here === "G1_1" && run0 !== null && !r ? Math.min(mine, Math.max(run0, mine - g3Run(st, now))) : mine;
  st.race = { v: 2, area: here, at: at0, act, dur: zt ? zt.dur : null, name: tg ? tg.name : "", actEnd: tg ? tg.end : null };
  post({ type: "g2log", text: "Race: " + g2ZoneName(here) + (zt ? " target " + fmtT(zt.dur) + " (" + tg.name + (tg.who ? ", " + tg.who : "") + ")" : " no target here") + (st.t0 ? ", run " + fmtT(g3Run(st, now)) : "") });
}
function g3SendRace() {
  if (!g3On()) return;
  const st = G2.g.state, now = Date.now(), r = st.race, k = G3RACE.scale || 1;
  const split = G3RACE.last && now < G3RACE.last.until ? G3RACE.last : null;
  const racing = r && r.v === 2 && r.dur && st.here && st.here.area === r.area;
  const paused = !racing && r && r.v === 2 && r.dur;
  const show = g2On() && state.overlay && !g2Gone("race");
  const why = !show ? "hidden (" + (!state.overlay ? "overlays off" : g2Gone("race") ? (!G2.opts.asked ? "first-start picker open" : g2Hidden() ? "Hide Overlays" : "switched off") : "guide off") + ")"
    : split ? "split" : racing ? "racing " + g2ZoneName(r.area) : paused ? "paused (away from " + g2ZoneName(r.area) + ")" : "no target here";
  if (why !== G3RACE.why) { G3RACE.why = why; post({ type: "g2log", text: "Race bar: " + why }); }
  if (!show) { if (G3RACE.sent !== "") { G3RACE.sent = ""; post({ type: "g3race", png: null }); } return; }
  const el = racing || paused ? Math.max(0, (typeof r.leftAt === "number" ? r.leftAt : g3RaceClock(st, now)) - r.at) : 0;
  const sig = JSON.stringify([racing || paused ? [r.area, Math.floor(el), r.dur, r.name, !!paused] : 0, split ? [split.d, split.total] : 0, k]);
  if (sig === G3RACE.sent) return;
  G3RACE.sent = sig;
  const M = 12, W = 560, H = 38;
  const c = document.createElement("canvas");
  c.width = Math.round((W + M * 2) * k); c.height = Math.round((H + M * 2) * k);
  const g = c.getContext("2d");
  g.scale(k, k); g.translate(M, M); g.textBaseline = "middle";
  g2Panel(g, 0, 0, W, H);
  g2Grip(g, 14, 13); g2Close(g, W - 19, 19);
  const red = "#FF7A6B", green = "#7BE08A";
  if (split) {
    g.font = g2Font(800, 16); g.textAlign = "center"; g.fillStyle = split.d > 0 ? red : green;
    const txt = g3Sign(split.d) + (split.total === null ? "" : "   ·   ");
    const tot = split.total === null ? "" : "Act " + g3Sign(split.total);
    const w1 = g.measureText(txt).width; g.font = g2Font(700, 14); const w2 = g.measureText(tot).width;
    let x = W / 2 - (w1 + w2) / 2;
    g.textAlign = "left"; g.font = g2Font(800, 16); g.fillStyle = split.d > 0 ? red : green; g.fillText(txt, x, H / 2 + 1);
    if (tot) { g.font = g2Font(700, 14); g.fillStyle = split.total > 0 ? red : green; g.fillText(tot, x + w1, H / 2 + 1); }
    g.font = g2Font(600, 11); g.fillStyle = G2F.muted; g.textAlign = "right"; g.fillText("vs " + split.kind, W - 38, H / 2 + 1);
  } else if (!racing && !paused) {
    g.font = g2Font(700, 13); g.fillStyle = G2F.muted; g.textAlign = "center"; g.fillText("No Target Here", W / 2, H / 2 + 1);
  } else {
    if (paused) g.globalAlpha = 0.55;
    const x0 = 98, x1 = W - 138, y = H / 2, f = Math.min(1, el / r.dur), over = el > r.dur;
    g.font = g2Font(700, 11); g.fillStyle = G2F.muted; g.textAlign = "left"; g.fillText(paused ? "Paused" : r.name, 34, y + 1);
    g.fillStyle = "rgba(255,255,255,0.14)"; g.fillRect(x0, y - 2, x1 - x0, 4);
    g.fillStyle = over ? red : "#E8C77A"; g.fillRect(x0, y - 2, (x1 - x0) * f, 4);
    g.beginPath(); g.arc(x0 + (x1 - x0) * f, y, 6, 0, Math.PI * 2); g.fill();
    g.fillStyle = "rgba(255,255,255,0.5)"; g.fillRect(x1 - 1, y - 7, 2, 14);
    g.font = g2Font(700, 13); g.textAlign = "right"; g.fillStyle = over ? red : G2F.text;
    g.fillText(over ? "+" + fmtT(el - r.dur) : fmtT(el) + " / " + fmtT(r.dur), W - 38, y + 1);
    const ok = r.area + "@" + Math.round(r.at);
    if (over && G3RACE.overAt !== ok) { G3RACE.overAt = ok; post({ type: "g2log", text: "Race bar: over in " + g2ZoneName(r.area) + ": run " + (st.t0 ? fmtT(g3Run(st, now)) : "?") + ", split " + r.name + " " + fmtT(r.dur) + " for " + g2ZoneName(r.area) + ", in the zone " + fmtT(el) + ", delta +" + fmtT(el - r.dur) }); }
    g.globalAlpha = 1;
  }
  post({ type: "g3race", png: c.toDataURL("image/png"), scale: k,
    grip: [17 - 14 + M, 19 - 14 + M, 28, 28].map((n) => Math.round(n * k)), close: [W - 19 - 14 + M, 19 - 14 + M, 28, 28].map((n) => Math.round(n * k)) });
}
(function g3RaceHook() {
  const base = g2Redraw;
  g2Redraw = function () { base.apply(this, arguments); try { g3RaceTrack(); g3SendRace(); } catch (e) {  } };
  setInterval(() => { try { g3Away(); } catch (e) {  } try { g3RaceTrack(); g3SendRace(); } catch (e) {  } }, 1000);
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (m && m.type === "overlaysize" && typeof m.race === "number") { G3RACE.scale = m.race; G3RACE.sent = "?"; g3SendRace(); }
    });
  }
})();

function g3SkillCheck(m) {
  const norm = (x) => String(x || "").toUpperCase().replace(/[^A-Z]/g, "");
  const read = (m.skills || []).map((x) => norm(x.name)).filter((x) => x.length >= 3);
  let want = null;
  try { want = typeof g2bSkills === "function" ? g2bSkills() : null; } catch (e) { want = null; }
  const out = [];
  const level = g3Mine(), cls = typeof g2bClass === "function" ? g2bClass() : "", bcls = typeof g2bBuildClass === "function" ? g2bBuildClass() : "";
  const st0 = G2.g.state, gemCame = typeof g2bChains === "function" && g2bChains().list.some((c) => c.kind === "skill" && c.jobs.some((id) => !/-(pick|use)$/.test(id) && c.cuts.indexOf(id) < 0 && g2bGot(st0.done[id], id)));
  const why = !want ? "" : !cls || !bcls ? "class not known yet" : cls !== bcls ? "the build is for " + bcls : !gemCame ? "no Skill gem yet" : "";
  if (why) want = [];
  (want || []).filter((k) => level > (k.from || 1)).forEach((k) => {
    const n = norm(k.name);
    if (n.length >= 3 && !read.some((r) => r === n || n.startsWith(r) || r.startsWith(n))) out.push("Missing " + k.name);
  });
  G3K.skills = m.skills || [];
  const sp = g3SpiritLine(m.spirit);
  if (sp.skip) post({ type: "g2log", text: "Build check: " + sp.left + " Spirit unused left off (" + sp.skip + ")" });
  if (sp.line) out.push(sp.line);
  post({ type: "g2log", text: "Build check" + (m.live ? "" : " (log only until tested)") + ": " + (want ? (why ? "skills not checked (" + why + "); " : "") : "no build imported; ") + (out.length ? out.join("; ") : "nothing to say") });
  if (!m.live) return;
  G3K.warn = out.map((t) => ({ key: "skill:" + t.replace(/^\d+ /, ""), text: t.replace(/^Missing /, "Build skill missing: ") }));
  G3K.here = G2.g.state.here && G2.g.state.here.area; G3K.leftAt = 0;
  G3W.last = "?"; try { g3SendWarn(); } catch (e) {  }
}
const G3K = { warn: [], here: null, leftAt: 0, spiritLeft: null, skills: [], hudSaid: "" };
function g3SpiritLine(spirit) {
  const norm = (x) => String(x || "").toUpperCase().replace(/[^A-Z]/g, "");
  const left = spirit ? spirit.total - spirit.used : 0, prevLeft = G3K.spiritLeft;
  G3K.spiritLeft = spirit ? left : null;
  if (!spirit || left < 30) return { left, line: "", skip: "" };
  const level = g3Mine(), st0 = G2.g.state;
  const spiritSkill = (G3K.skills || []).some((x) => [...G2B_SPIRIT].some((k) => norm(k) === norm(x.name)))
    || (typeof g2bSkills === "function" && (g2bSkills() || []).some((k) => G2B_SPIRIT.has(k.name) && (k.from || 1) <= level));
  const reward = G2.g.jobs.some((j) => /spirit/i.test([j.reward, j.sub, j.text].join(" ")) && !/gem/i.test([j.reward, j.sub, j.text].join(" ")) && st0.done[j.id]);
  const skip = prevLeft == null || prevLeft < 30 ? "one read so far" : !spiritSkill ? "no Spirit skill" : !reward ? "no Spirit reward yet" : "";
  return { left, line: skip ? "" : left + " Spirit unused", skip };
}
function g3SpiritSane(sp) {
  const L = (typeof fmGemsLevel === "function" && fmGemsLevel()) || 1;
  return !!sp && sp.total > 0 && sp.used >= 0 && sp.used <= sp.total && sp.total <= 40 + L * 6;
}
function g3SpiritHud(m) {
  const sp = g3SpiritLine(m.spirit);
  const said = sp.line || (sp.skip ? "off (" + sp.skip + ")" : "none");
  if (said !== G3K.hudSaid) { G3K.hudSaid = said; post({ type: "g2log", text: "Build check (HUD): " + sp.left + " Spirit left, " + (sp.line ? "warned" : sp.skip ? "left off (" + sp.skip + ")" : "nothing to say") }); }
  if (!m.live) return;
  const had = G3K.warn.some((w) => w.key === "skill:Spirit unused");
  G3K.warn = G3K.warn.filter((w) => w.key !== "skill:Spirit unused");
  if (sp.line) { G3K.warn.push({ key: "skill:Spirit unused", text: sp.line }); G3K.here = G2.g.state.here && G2.g.state.here.area; G3K.leftAt = 0; }
  if (had || sp.line) { G3W.last = "?"; try { g3SendWarn(); } catch (e) {  } }
}
const G3I = { n: 0 };
function g3InvRead(m) {
  const charm = (m.empty || []).some((k) => /^charm/.test(k));
  G3I.n = charm ? G3I.n + 1 : (m.charm ? 0 : G3I.n);
  post({ type: "g2log", text: "Inventory: " + (charm ? "empty Charm slot, look " + G3I.n : m.charm ? "Charm slot filled" : "Charm slot not clear") });
  G3W.last = "?"; try { g3SendWarn(); } catch (e) {  }
}
function g3SkillWarnings() {
  const here = G2.g.state.here && G2.g.state.here.area;
  if (G3K.warn.length && here && G3K.here && here !== G3K.here && !G3K.leftAt) G3K.leftAt = Date.now();
  if (G3K.leftAt && Date.now() - G3K.leftAt > 600000) G3K.warn = [];
  return G3K.warn;
}
(function g3SkillHook() {
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => { const m = e.data; if (m && m.type === "g3skills" && m.why !== "start" && g3On()) setTimeout(() => { try { g3SkillCheck(m); } catch (err) {  } }, 0);
    if (m && m.type === "g3spirit" && g3On() && g3SpiritSane(m.spirit)) { try { g3SpiritHud(m); } catch (err) {  } } });
})();

const G3S = {
  step: { w: 700, s: 22, lh: 28 }, sub: { w: 400, s: 12.5, lh: 20 }, opt: { w: 400, s: 14, lh: 19 }, lab: { w: 700, s: 11, lh: 20 }, tip: { w: 500, s: 18, lh: 24 }, note: { w: 400, s: 14, lh: 20 },
  text: "#F1E7D6", muted: "#A8997F", optText: "#D8CBB2", gold: "#E8B84A", bar: "#D9A94A", warn: "#FFC45C",
  words: 38, optSub: 22, optX: 32, gap: 4, box: 20, btn: { w: 62, h: 28, gap: 8 }, btnFont: { w: 500, s: 13 }, optW: 300, later: 0.82,
};
(function g3Styles() {
  const r = document.documentElement.style;
  ["step", "sub", "opt", "lab", "tip", "note"].forEach((k) => r.setProperty("--g3-" + k, G3S[k].w + " " + G3S[k].s + "px/" + G3S[k].lh + "px var(--font-sans, 'Segoe UI')"));
  ["text", "muted", "optText", "gold", "bar"].forEach((k) => r.setProperty("--g3-c-" + k.toLowerCase(), G3S[k]));
  r.setProperty("--g3-subx", G3S.words + "px"); r.setProperty("--g3-optsub", G3S.optSub + "px"); r.setProperty("--g3-btnw", G3S.btn.w + "px"); r.setProperty("--g3-btnh", G3S.btn.h + "px");
})();
function g3Dim(c) {
  const m = /^#([0-9a-f]{2})([0-9a-f]{2})([0-9a-f]{2})/i.exec(c || "");
  if (!m) return c;
  return "#" + [16, 12, 8].map((b, i) => Math.round(parseInt(m[i + 1], 16) * G3S.later + b * (1 - G3S.later)).toString(16).padStart(2, "0")).join("");
}
function g3Rows(v, grp) {
  const hand = g3InHand(grp), own = (p) => (typeof p === "string" ? { t: p } : p);
  const steps = grp.map((j, i) => {
    const later = i >= hand, col = (c) => (later ? g3Dim(c) : c), to = g3Desert(j);
    const words = (j.opt && !j.trip ? [{ t: "Optional: ", c: G3_OPT_COL, w: 500 }] : []).concat([{ t: to ? "Use the Desert Map" : g3Words(j), c: G3S.text }]).map((p) => Object.assign({}, p, { c: col(p.c) }));
    return { j, to: to ? [{ t: "→ " + to, c: col(G3S.text) }] : null, box: !j.way && (!!j.opt || i === 0 || j.type !== "go"), gold: col(G3S.gold), words, skip: i === 0 && g3Led(j), guide: typeof g3GuideOf === "function" && g3GuideOf(j),
      subs: g3Subs(j).map((s) => g3SubParts(j, s).map(own).map((p) => Object.assign({}, p, { c: p.c || G3S.muted }))) };
  });
  const help = steps.find((r) => g3Help(r.j).length); if (help) help.subs.push([{ t: G3_NOHELP, c: G3S.gold }]);
  const opts = g3Rest(v).filter((p) => !p.on && g3OptShow(p)).map((p) => ({ p, one: g3OptOne(p), words: [{ t: p.name || p.text, c: G3S.optText }],
    subs: [p.why ? [{ t: p.why, c: G3S.muted }] : null, p.reward ? g3GemParts("Reward: " + p.reward).map(own).map((x) => ({ t: x.t, c: x.c || G3S.muted })) : null].filter(Boolean) }));
  return { steps, opts };
}

const G3O = { near: {} }, G3O_UP = 200, G3O_GONE = 320;
const g3OptHead = (l) => (l.every((o) => /^_miss:/.test(o.p.id)) ? "Missed Rewards" : "Optional");
function g3OptOne(p) { return !p.inside && p.job.type !== "go" && p.job.zone === p.job.oz; }
function g3OptMarks(p, z) { return z && p.job.mark && !p.job.nomark ? g2Named(g2xMarks(z.data), p.job.mark).filter((m) => !(z.data.marks.find((q) => q.n === m.n && q.x === m.x && q.y === m.y) || {}).unsure) : []; }
function g3OptShow(p) {
  if (!g3OptOne(p)) return true;
  if ((G2.g.state.optGone || {})[p.id]) return false;
  let z = null; try { z = g2xPlan(); } catch (e) { z = null; }
  const h = G2.g.state.here;
  if (!h || /_town$/i.test(p.job.zone)) return true;
  if (!z) return false;
  return !g3OptMarks(p, z).length || G3O.near[p.id] === h.area + "|" + h.seed;
}
function g3OptSpot(area, seed, x, y) {
  const z = g2xPlan(), h = G2.g.state.here;
  if (!g3On() || !z || !h || h.area !== area || String(h.seed) !== String(seed)) return;
  let walk = null, moved = false; const key = h.area + "|" + h.seed, st = G2.g.state;
  (G2.g.view().pieces || []).forEach((p) => {
    if (!g3OptOne(p) || (st.optGone || {})[p.id]) return;
    const ms = g3OptMarks(p, z); if (!ms.length) return;
    const was = G3O.near[p.id] === key, far = was ? G3O_GONE : G3O_UP;
    walk = walk || g2xDist(z, area + "|" + seed);
    const d = Math.round(Math.min(...ms.map((m) => (Math.hypot(m.x - x, m.y - y) > far ? Infinity : walk([x, y], [m.x, m.y])))));
    if (!was && d <= G3O_UP) { G3O.near[p.id] = key; moved = true; post({ type: "g2log", text: "Guide3 optional " + p.id + ": shown, " + d + " away" }); }
    else if (was && d > G3O_GONE) {
      G3O.off = G3O.off === p.id ? "" : p.id; if (G3O.off) return;
      delete G3O.near[p.id]; st.optGone = st.optGone || {}; st.optGone[p.id] = 1; moved = true; g2Keep();
      post({ type: "g2log", text: "Guide3 optional " + p.id + ": walked off, gone for good" });
    } else if (G3O.off === p.id) G3O.off = "";
  });
  if (moved) { G2.last = "?"; g3SendCard(); drawGuide(); }
}

const G3F = { on: false, area: "", name: "", at: 0, said: "" };
const G3N = { id: "", visit: "", at: 0, d: 0, hits: 0, next: "", down: 260, x: "" }, G3N_UP = 160, G3N_DOWN = 260, G3N_CP = 300, G3N_BY = 60;
function g3NearX() {
  if (!G3N.id || G3F.on) return false;
  G3N.x = G3N.visit + "|" + G3N.id; g3nDown("his X, until the boss's bar shows"); g3FightCheck(); return true;
}
function g3Before(fight, grp) {
  const a = grp && grp[0], j = fight && fight.j;
  return !G3F.on && a && j && a.id !== j.id && a.zone === j.zone && a.type !== "go" && !a.opt && a._i < j._i ? a : null;
}
function g3nVisit(area) { const h = G2.g.state.here; return h && h.area === area ? area + "|" + h.seed + "|" + ((G2.g.state.zones[area + "|" + h.seed] || {}).n || 0) : ""; }
function g3nDown(why) {
  const j = G2.g.byId[G3N.id];
  post({ type: "g2log", text: "Boss card early: closed, " + (j ? fmShortName(j.boss) : G3N.id) + ", " + why });
  G3N.id = ""; G3N.hits = 0; G3N.next = "";
}
function g3Near() {
  if (!G3N.id || !g3On()) return null;
  const j = G2.g.byId[G3N.id], gone = !j || G2.g.state.done[G3N.id] ? "the step is done" : g3nVisit(j.zone) !== G3N.visit ? "a new zone-in" : Date.now() - G3N.at > 60000 && !G3F.on && !G3F.shut ? "no sure place for a minute (last " + G3N.d + " away)" : "";
  if (gone) { g3nDown(gone); return null; }
  return j;
}
function g3NearSpot(area, seed, x, y) {
  if (!g3On()) return;
  const z = g2xPlan(), visit = g3nVisit(area);
  if (!z || !visit || String(G2.g.state.here.seed) !== String(seed)) return;
  const marks = g2xMarks(z.data), walk = g2xDist(z, area + "|" + seed); let best = null, own = Infinity, cp = null;
  const by = z.data.marks.filter((m) => fmIsCheckpoint(m.name) && !m.unsure && Math.hypot(m.x - x, m.y - y) <= G3N_BY).sort((a, b) => Math.hypot(a.x - x, a.y - y) - Math.hypot(b.x - x, b.y - y))[0];
  G2.g.jobs.forEach((j) => {
    if (j.zone !== area || j.type !== "kill" || !j.boss || !j.mark || j.nomark || !G2.g.isStep(j) || G2.g.state.done[j.id] || G3N.x === visit + "|" + j.id) return;
    g2Named(marks, j.mark).forEach((m) => {
      if ((z.data.marks.find((q) => q.n === m.n && q.x === m.x && q.y === m.y) || {}).unsure || Math.hypot(m.x - x, m.y - y) > G3N_CP + 120) return;
      const d = Math.round(walk([x, y], [m.x, m.y]));
      if (j.id === G3N.id) own = Math.min(own, d);
      if (!best || d < best.d) best = { j, d };
      const c = by ? Math.round(walk([by.x, by.y], [m.x, m.y])) : Infinity;
      if (c <= G3N_CP && (!cp || c < cp.c)) cp = { j, d, c };
    });
  });
  if (g3Near()) {
    G3N.at = Date.now();
    if (own <= G3N.down) { G3N.d = own; return; }
    g3nDown((own === Infinity ? "over " + G3N.down : own) + " away"); g3FightCheck(); return;
  }
  if (cp) {
    Object.assign(G3N, { id: cp.j.id, visit, at: Date.now(), d: Math.min(cp.d, 9999), down: Math.max(G3N_DOWN, cp.c + 120) });
    post({ type: "g2log", text: "Boss card early: open, " + fmShortName(cp.j.boss) + ", at " + by.name + " (" + Math.round(by.x) + "," + Math.round(by.y) + "), the walk from it to the boss is " + cp.c + " (" + G3N_CP + " or less), his dot " + Math.round(Math.hypot(by.x - x, by.y - y)) + " from it" });
    g3FightCheck(); return;
  }
  if (!best || best.d > G3N_UP) { G3N.hits = 0; G3N.next = ""; return; }
  G3N.hits = G3N.next === best.j.id ? G3N.hits + 1 : 1; G3N.next = best.j.id;
  if (G3N.hits < 2) return;
  Object.assign(G3N, { id: best.j.id, visit, at: Date.now(), d: best.d, down: G3N_DOWN });
  post({ type: "g2log", text: "Boss card early: open, " + fmShortName(best.j.boss) + ", " + best.d + " away (at " + Math.round(x) + "," + Math.round(y) + ")" });
  g3FightCheck();
}
function g3Fight() {
  const f = g3BarFight(), j = f ? null : g3Near();
  return f || (j ? g3FightOf(j, null) : null);
}
function g3BarFight() {
  if (!G3F.on || !g3On()) return null;
  const st = G2.g.state, area = G3F.area;
  if (!st.here || st.here.area !== area) return null;
  const all = G2.g.jobs.filter((j) => j.type === "kill" && j.zone === area), bosses = all.filter((j) => j.boss);
  const best = (list, of, least) => {
    const l = list.map((x) => ({ x, s: Math.max(...of(x).map((n) => G2.g.nameScore(G3F.name, n))) })).sort((a, b) => b.s - a.s);
    return l.length && l[0].s >= least && !(l[1] && l[0].s - l[1].s < 0.15) ? l[0].x : null;
  };
  let j = null, b = null;
  if (G3F.name) {
    j = best(bosses, (x) => [x.boss].concat(x.voices || []), 0.55);
    if (!j) b = best(window.bosses2 || [], (x) => [x.name], 0.7);
  } else if (Date.now() - G3F.at > 2500) {
    const left = all.filter((x) => !st.done[x.id]);
    if (left.length === 1 && left[0].boss) j = left[0];
  }
  return j || b ? g3FightOf(j, b) : null;
}
function g3FightOf(j, b) {
  const norm = (s) => String(s || "").toLowerCase().replace(/[^a-z0-9]+/g, " ").trim();
  if (!b) { const names = [j.boss].concat(j.voices || []).map(norm); b = (window.bosses2 || []).find((x) => names.includes(norm(x.name)) || names.includes(norm(x.guide))); }
  const own = b && (window.fmBossCard || {})[b.name];
  const tips = (own || ((b && b.tips) || String((j && j.tip) || "").split(" · ")).filter(Boolean).map((t) => ["", t])).slice(0, 3);
  return tips.length ? { j, name: b ? b.name : j.boss, tips } : null;
}
function g3FightCheck() {
  let f = null; try { f = g3Fight(); } catch (e) { f = null; }
  const fj = G3F.on && f && f.j;
  if (fj) {
    const how = G2.g.state.done[fj.id];
    if (!how) G3F.open = fj.id;
    else if (G3F.open === fj.id && how !== "bossbar") post({ type: "g3bossover", why: String(how === true ? "done" : how) });
  } else if (!G3F.on) G3F.open = "";
  const key = f ? f.name : "";
  if (key === G3F.said) return;
  post({ type: "g2log", text: "Boss tips card: " + (f ? "up, " + f.name + ", " + f.tips.length + " tips (" + (G3F.on ? "bar read" : "on the way in") + ")" : "gone (" + G3F.said + "), the leveling card is back") });
  if (!f && !G3F.on) G3F.shut = "";
  G3F.said = key; G2.last = "?"; g3SendCard(); drawGuide();
}
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => {
  const m = e.data;
  if (!m || m.type !== "g3bossfight") return;
  if (m.on && !G3F.on) G3F.at = Date.now();
  Object.assign(G3F, { on: !!m.on, area: g2xArea(String(m.area || "")), name: m.on ? String(m.name || "") : "" });
  try { g3FightCheck(); } catch (err) {  }
});
setInterval(() => { if (G3F.on || G3F.said || G3N.id) try { g3FightCheck(); } catch (e) {  } }, 500);

function g3Wrap(g, parts, font, maxW) {
  const lines = [[]]; let w = 0;
  parts.forEach((p) => {
    g.font = p.w ? font.replace(/\b[1-9]00\b/, String(p.w)) : font;
    p.t.split(/(?<= )/).forEach((t) => {
      const tw = g.measureText(t.trimEnd()).width;
      if (w && w + tw > maxW) { lines.push([]); w = 0; }
      const l = lines[lines.length - 1], last = l[l.length - 1];
      if (last && last.p === p) last.t += t; else l.push({ p, t, c: p.c, w: p.w });
      w += g.measureText(t).width;
    });
  });
  return lines;
}
const g3FlagTick = () => Date.now() < (G3.flagTill || 0), G3_REPORT = { w: 115, h: 22 };
function g3ReportBtn(g, x, mid) {
  if (!window.fmDev) return;
  const { w, h } = G3_REPORT, y = mid - h / 2, tick = g3FlagTick();
  g.save(); g.shadowColor = "transparent"; g.shadowBlur = 0; g.letterSpacing = "0px"; g.lineWidth = 1;
  g.beginPath(); g.roundRect(x - 0.5, y - 0.5, w + 1, h + 1, 4.5); g.strokeStyle = "rgba(0,0,0,.6)"; g.stroke();
  g.beginPath(); g.roundRect(x + 0.5, y + 0.5, w - 1, h - 1, 3.5); g.fillStyle = "rgba(18,14,9,.94)"; g.fill(); g.strokeStyle = "#D9A94A"; g.stroke();
  g.font = g2Font(700, 11.5); g.textAlign = "center"; g.fillStyle = tick ? "#46D26E" : "#F1E7D6"; g.fillText(tick ? "Got It" : "Report A Problem", x + w / 2, mid + 4.2);
  g.restore();
}
const g3ReportBox = (x, mid) => [x - 4, mid - G3_REPORT.h / 2 - 5, G3_REPORT.w + 8, G3_REPORT.h + 10];
function g3HeadFit(g, head, max) {
  const full = head.toUpperCase(), bare = full.replace(/^ACT \d+ · /, ""), was = g.letterSpacing; g.letterSpacing = "1.5px";
  const fit = [[full, 13], [full, 12], [bare, 13], [bare, 12], [bare, 11], [bare, 10]].find(([t, s]) => { g.font = g2Font(700, s); return g.measureText(t).width <= max; }) || [bare, 10];
  g.letterSpacing = was; return { t: fit[0], s: fit[1] };
}
const G3B = { Physical: "#E2D6C2", Cold: "#86CFFF", Fire: "#FF8E52", Lightning: "#FFE95C", Chaos: "#DD9BFF" };
function g3ResMine() { try { return JSON.parse(localStorage.getItem("g3res:" + ((typeof fmChar2 === "object" && fmChar2 && fmChar2.name) || "")) || "null") || {}; } catch (e) { return {}; } }
function g3ResKeep(vals) { const n = typeof fmChar2 === "object" && fmChar2 && fmChar2.name; if (n) localStorage.setItem("g3res:" + n, JSON.stringify(Object.assign(g3ResMine(), vals))); }
function g3BossData(name, tips) {
  const x = (window.fmBossFacts || {})[name], level = (typeof fmChar2 === "object" && fmChar2 && fmChar2.level) || 0, res = g3ResMine();
  const d = ((x && x.d) || []).map((t) => { const n = res[t.toLowerCase()]; return { t, n: t === "Physical" ? "" : typeof n === "number" ? "You Have " + n + "%" : n === "<0" ? "You Have Below 0%" : "" }; });
  const f = ((x && x.f) || []).filter((q) => !q[2] || level >= q[2]).map((q) => ({ l: q[0], v: Array.isArray(q[1]) ? q[1].map((t) => ({ t, c: G3B[t] })) : [{ t: q[1], c: G3S.text }] }));
  return { label: "Watch Out", box: x ? x.b : tips[0], d, f, t: x ? x.t : tips.slice(1) };
}
function g3BossCard(head, name, b, k, pre) {
  const W = 520, M = 14, X = 32, S = G3S, m = document.createElement("canvas").getContext("2d");
  const two = (p) => (p[0] ? [{ t: p[0] + " ", c: S.text, w: 800 }] : []).concat([{ t: p[1], c: S.text }]);
  const even = (parts, font, max) => { const n = g3Wrap(m, parts, font, max).length; let w = max; while (n > 1 && w > 120 && g3Wrap(m, parts, font, w - 8).length === n) w -= 8; return g3Wrap(m, parts, font, w); };
  const box = even(two(b.box), g2Font(600, 23), 440), tips = b.t.map((t) => g3Wrap(m, two(t), g2Font(500, 18), 438));
  const dl = [[]]; let dw = 0;
  b.d.forEach((q) => {
    const parts = [{ t: q.t + (q.n ? ": " : ""), c: G3B[q.t], w: 800 }].concat(q.n ? [{ t: q.n, c: S.text, w: 700 }] : []);
    const w = parts.reduce((n, p) => { m.font = g2Font(p.w, 18); return n + m.measureText(p.t).width; }, 0);
    if (dw && dw + 22 + w > 472) { dl.push([]); dw = 0; }
    if (dw) { dl[dl.length - 1].push({ t: "  ·  ", c: S.text, w: 700 }); dw += 22; }
    dl[dl.length - 1].push(...parts); dw += w;
  });
  if (!b.d.length) dl.length = 0;
  const boxH = 36 + box.length * 29, dy = 79 + boxH + 9;
  let y = dy + dl.length * 24, ruleY = 0, factY = 0;
  if (b.f.length) { ruleY = y + 11; factY = ruleY + 11; y = factY + Math.ceil(b.f.length / 2) * 48 - 6; }
  const tipY = []; tips.forEach((l, i) => { y += i || !b.f.length ? 7 : 12; tipY.push(y); y += l.length * 24; });
  const P = pre ? S.step.lh + pre.subs.length * (S.sub.lh + 2) + 12 : 0, end = y, H = end + 14 + P, c = document.createElement("canvas");
  c.width = Math.round((W + M * 2) * k); c.height = Math.round((H + M * 2) * k);
  const g = c.getContext("2d"); g.scale(k, k); g.translate(M, M); g.textBaseline = "alphabetic"; g.textAlign = "left";
  const edge = (list, draw) => { g.shadowColor = "#000"; list.forEach((r) => { g.shadowBlur = r * k; draw(); }); g.shadowBlur = 0; g.shadowColor = "transparent"; };
  const words = (parts, x, top, w, s, lh, plain, max) => {
    const put = () => { let cx = x; parts.forEach((p) => { g.font = g2Font(p.w || w, s); g.fillStyle = p.c; g.fillText(p.t, cx, by); cx += g.measureText(p.t).width; }); return cx - x; };
    const by = top + Math.round((lh + s * 0.72) / 2);
    if (max) { const sum = (z) => parts.reduce((n, p) => { m.font = g2Font(p.w || w, z); return n + m.measureText(p.t).width; }, 0); while (s > 11 && sum(s) > max) s -= 0.5; }
    if (!plain) edge([2, 3, 4, 9, 12], put);
    return put();
  };
  const bar = (x, t, w, h, col) => { edge([3], () => { g.fillStyle = col; g.fillRect(x, t, w, h); }); };
  const title = g3HeadFit(g, head, window.fmDev ? 314 : 430); g.letterSpacing = "1.5px"; const flagX = 34 + words([{ t: title.t, c: S.gold }], 34, 12, 700, title.s, 18) + 9; g.letterSpacing = "0px";
  g3ReportBtn(g, flagX, 21);
  g.beginPath(); g.roundRect(478.5, 7.5, 29, 29, 5); g.fillStyle = "rgba(16,12,8,.92)"; g.fill(); g.strokeStyle = "rgba(196,160,96,.75)"; g.lineWidth = 1; g.stroke();
  g.strokeStyle = S.text; g.lineWidth = 2.5; g.beginPath(); g.moveTo(487.3, 16.3); g.lineTo(498.7, 27.7); g.moveTo(498.7, 16.3); g.lineTo(487.3, 27.7); g.stroke();
  bar(14, 46, 4, end - 46 + P, S.bar);
  if (pre) {
    const by = 46 + (S.step.lh - S.box) / 2;
    g2rr(g, X + 1, by + 1, S.box - 2, S.box - 2, 4, "rgba(0,0,0,0.55)", S.gold, 2);
    words(pre.words, X + S.words, 46, S.step.w, S.step.s, S.step.lh, false, 472 - S.words);
    pre.subs.forEach((p, i) => words(p, X + S.words, 46 + S.step.lh + i * (S.sub.lh + 2), S.sub.w, S.sub.s, S.sub.lh, false, 472 - S.words));
    g.translate(0, P);
  }
  words([{ t: fmShortName(name), c: S.gold }], X, 46, 700, 22, 28, false, typeof G3_GUIDE === "string" ? 472 - S.btn.w - 12 : 472);
  if (typeof G3_GUIDE === "string") g3Btn(g, G3_GUIDE, X + 472 - S.btn.w, 46);
  g.save(); g.beginPath(); g.roundRect(X, 79, 472, boxH, 4); g.clip(); g.fillStyle = "rgba(58,12,10,.95)"; g.fillRect(X, 79, 472, boxH); g.fillStyle = "#FF5A50"; g.fillRect(X, 79, 6, boxH); g.restore();
  words([{ t: b.label, c: "#FF9A92" }], 52, 87, 800, 13, 18, true);
  box.forEach((l, i) => words(l, 52, 105 + i * 29, 600, 23, 29, true));
  dl.forEach((l, i) => words(l, X, dy + i * 24, 700, 18, 24));
  if (ruleY) bar(X, ruleY, 472, 2, "rgba(217,169,74,.65)");
  b.f.forEach((f, i) => {
    const x = i % 2 ? 275 : X, t = factY + (i >> 1) * 48;
    words([{ t: f.l, c: f.l === "Resists" ? "#FF8F85" : S.gold }], x, t, 700, 14, 18);
    words(f.v.flatMap((p, n) => (n ? [{ t: ", ", c: S.text }] : []).concat(p)), x, t + 18, 800, 18, 24, false, 229);
  });
  tips.forEach((l, i) => { bar(44, tipY[i] + 11, 13, 3, S.gold); l.forEach((p, n) => words(p, 66, tipY[i] + n * 24, 500, 18, 24)); });
  const r = (n) => Math.round(n * k);
  G3.optBoxes = [{ id: "bossx", box: [478 + M, 7 + M, 30, 30].map(r) }].concat(typeof G3_GUIDE === "string" ? [{ id: "guide:fight", box: [X + 472 - S.btn.w + M, 46 + P + M, S.btn.w, S.btn.h].map(r) }] : []).concat(pre ? [{ id: "tick:" + pre.j.id, box: [X - 6 + M, 42 + M, S.box + 12, S.step.lh + 4].map(r) }] : []).concat(window.fmDev ? [{ id: "report", box: g3ReportBox(flagX + M, 21 + M).map(r) }] : []);
  post({ type: "g2card", png: c.toDataURL("image/png"), scale: k, box: null, undo: null, opts: G3.optBoxes });
}
function g3SendCard() {
  if (!g2On() || !state.overlay || g2Gone("card")) { if (G2.last !== "") { G2.last = ""; post({ type: "g2card", png: null }); } return; }
  const v = G2.g.view(), grp = typeof g3NeedCatch === "function" && g3NeedCatch() ? [{ id: "_g3catch", type: "do", text: G2X.needLog === false ? "Guide Starts at Your Next Zone" : "New Character Here? Catch Me Up" }] : v.group || [], k = G2.cardScale || 1;
  const head = g3Head(v), fight = g3Fight(), notes = fight ? [] : g3Notes(v).concat(grp[0] && grp[0].trip ? [{ text: "OPTIONAL", strong: true }] : []), pre = g3Before(fight, grp), rows = fight ? { steps: pre ? g3Rows(v, [pre]).steps : [], opts: [] } : g3Rows(v, grp);
  const boss = fight && g3BossData(fight.name, fight.tips);
  if (fight && G3F.shut === fight.name) { if (G2.last !== "") { G2.last = ""; G3.optBoxes = []; post({ type: "g2card", png: null }); } return; }
  const sig = JSON.stringify([head, fight && [fight.name, boss], rows.steps.map((r) => [r.j.id, r.words, r.to, r.subs, r.skip, r.guide]), rows.opts.map((o) => [o.p.id, o.words, o.subs]), v.here, k, v.mode, notes, G2.opts.stayUp !== false, g2SeeLevel(), g3FlagTick()]);
  if (sig === G2.last) return;
  G2.last = sig;
  if (fight) { g3BossCard(head, fight.name, boss, k, rows.steps[0]); return; }
  const S = G3S, W = 520, M = 14, top = 38 + 8, X = 32, R = W - 16, F = (f) => g2Font(f.w, f.s), base = (f) => Math.round((f.lh + f.s * 0.72) / 2);
  const subH = S.sub.lh + 2, optH = (o) => 6 + Math.max(S.btn.h, S.opt.lh + o.subs.length * subH);
  const body = notes.length * (S.note.lh + 4) + (v.mode === "end" || v.mode === "new" ? S.step.lh : rows.steps.reduce((n, r) => n + S.gap + S.step.lh * (r.to ? 2 : 1) + (r.subs.length ? S.gap - 2 + r.subs.length * subH : 0), 0))
      + (rows.opts.length ? 8 + S.lab.lh + 4 + rows.opts.reduce((n, o) => n + optH(o), 0) : 0);
  const H = top + body + 4 + 10;
  const c = document.createElement("canvas");
  c.width = Math.round((W + M * 2) * k); c.height = Math.round((H + M * 2) * k);
  const g = c.getContext("2d");
  g.scale(k, k); g.translate(M, M); g.textBaseline = "alphabetic"; g.textAlign = "left";
  g2Panel(g, 0, 0, W, H);
  g.save(); g.beginPath(); g.roundRect(0, 0, W, 38, [G2F.r, G2F.r, 0, 0]); g.fillStyle = G2F.head; g.fill(); g.restore();
  g.fillStyle = G2F.frame; g.fillRect(1, 38, W - 2, 1);
  g2Grip(g, 14, 13); g2Close(g, W - 19, 19); g3Pin(g, W - 45, 19, G2.opts.stayUp !== false);
  g3SeeButtons(g, W - 95, W - 71, 19);
  const headW = window.fmDev ? 254 : W - 34 - 116 - 8, title = g3HeadFit(g, head, headW);
  g.letterSpacing = "1.5px";
  const flagX = 34 + 9 + g2Rich(g, [{ t: title.t, c: G2F.zone }], 34, 25, g2Font(700, title.s), G2F.zone, headW);
  g.letterSpacing = "0px";
  g3ReportBtn(g, flagX, 20);
  g.fillStyle = S.bar; g.fillRect(14, top, 4, body + 4);
  let cy = top;
  G3.optBoxes = [];
  const put = (id, box) => G3.optBoxes.push({ id, box: [box[0] + M, box[1] + M, box[2], box[3]].map((n) => Math.round(n * k)) });
  if (window.fmDev) put("report", g3ReportBox(flagX, 20));
  const line = (parts, x, y, f, maxW) => g2Rich(g, parts, x, y + base(f), g2FitFont(g, parts, f.w, f.s, false, maxW), S.text, maxW);
  {
    notes.forEach((n) => { line([{ t: n.text, c: n.warn ? S.warn : n.strong ? S.gold : S.muted }], X, cy, n.strong ? Object.assign({}, S.note, { w: 700 }) : S.note, R - X); cy += S.note.lh + 4; });
    if (v.mode === "end" || v.mode === "new") { line([{ t: v.mode === "new" ? "This part of the guide is being built" : "The campaign route is done", c: S.text }], X, cy, S.step, R - X); cy += S.step.lh; }
    else rows.steps.forEach((r) => {
      const j = r.j, y0 = cy, tx = X + S.words, btns = (r.skip ? 1 : 0) + (r.guide ? 1 : 0), maxW = R - tx - (btns ? btns * (S.btn.w + S.btn.gap) + 6 : 0);
      cy += S.gap;
      if (r.box) {
        const by = cy + (S.step.lh - S.box) / 2;
        g2rr(g, X + 1, by + 1, S.box - 2, S.box - 2, 4, "rgba(0,0,0,0.3)", r.gold, 2);
        put("tick:" + j.id, [X - 6, by - 4, S.box + 12, S.box + 8]);
      } else g2Rich(g, [{ t: "➜", c: r.gold }], X + 2, cy + 20, g2Font(800, 16), r.gold, 0);
      const ww = line(r.words, tx, cy, S.step, maxW);
      if (r.skip) { const bx = tx + ww + 14; g3Btn(g, G3_SKIP, bx, cy); put("skip:" + j.id, [bx, cy, S.btn.w, S.btn.h]); }
      if (r.guide) { const bx = tx + ww + 14 + (r.skip ? S.btn.w + S.btn.gap : 0); g3Btn(g, G3_GUIDE, bx, cy); put("guide:" + j.id, [bx, cy, S.btn.w, S.btn.h]); }
      cy += S.step.lh;
      if (r.to) { line(r.to, tx, cy, S.step, R - tx); cy += S.step.lh; }
      if (r.subs.length) cy += S.gap - 2;
      const y1 = cy;
      r.subs.forEach((p) => { const no = p[0].t === G3_NOHELP, lw = line(no ? [{ t: G3_NOHELP, c: S.gold }] : p, tx, cy + 2, S.sub, R - tx); if (no) put("nohelp", [tx - 4, cy - 1, lw + 12, subH + 2]); cy += subH; });
      put("step:" + j.id, [tx - 4, y0 + 1, btns ? ww + 10 : R - tx + 4, (btns || r.subs.some((p) => p[0].t === G3_NOHELP) ? y1 : cy) - y0 - 1]);
    });
    if (rows.opts.length) {
      cy += 8; g.letterSpacing = "1.2px"; line([{ t: g3OptHead(rows.opts).toUpperCase(), c: S.gold }], X, cy, S.lab, R - X); g.letterSpacing = "0px"; cy += S.lab.lh + 4;
      rows.opts.forEach((o) => {
        const id = o.p.job.id, sx = R - S.btn.w, gx = sx - S.btn.gap - S.btn.w, tx = X + S.optX, y = cy + 3, nameW = gx - 8 - tx;
        if (!G3_OPT_SAID.has("opt:" + o.p.id)) { G3_OPT_SAID.add("opt:" + o.p.id); post({ type: "g2log", text: "Guide3 card: optional " + o.p.id + " listed as \"" + (o.p.name || o.p.text) + "\"" }); }
        if (o.one) {
          const by = y + (S.opt.lh - S.box) / 2, wx = tx + S.box + 8;
          g2rr(g, tx + 1, by + 1, S.box - 2, S.box - 2, 4, "rgba(0,0,0,0.3)", G3_OPT_COL, 2);
          line(o.words, wx, y, S.opt, R - wx);
          o.subs.forEach((p, i) => line(p, wx, y + S.opt.lh + 2 + i * subH, S.sub, R - wx));
          put("tick:" + id, [tx - 6, cy, R - tx + 6, optH(o)]);
          cy += optH(o);
          return;
        }
        g3Btn(g, G3_GO, gx, y); put("go:" + id, [gx, y, S.btn.w, S.btn.h]);
        g3Btn(g, G3_SKIP, sx, y); put("skip:" + id, [sx, y, S.btn.w, S.btn.h]);
        line(o.words, tx, y, S.opt, nameW);
        o.subs.forEach((p, i) => line(p, tx + S.optSub, y + S.opt.lh + 2 + i * subH, S.sub, (i ? R - tx : nameW) - S.optSub));
        put("step:" + id, [tx - 4, cy, nameW + 4, optH(o)]);
        cy += optH(o);
      });
    }
  }
  const ga = (G2.gripAt && G2.gripAt.card) || {};
  g2SizeGrip(g, ga.left ? 4 : W - 4, ga.top ? 4 : H - 4, ga.left, ga.top);
  post({ type: "g2card", png: c.toDataURL("image/png"), scale: k, box: null, undo: null, opts: G3.optBoxes, resize: [(ga.left ? 0 : W - 26) + M, (ga.top ? 0 : H - 26) + M, 26, 26].map((n) => Math.round(n * k)),
    grip: [17 - 14 + M, 19 - 14 + M, 28, 28].map((n) => Math.round(n * k)), close: [W - 19 - 14 + M, 19 - 14 + M, 28, 28].map((n) => Math.round(n * k)),
    pin: [W - 45 - 13 + M, 19 - 14 + M, 26, 28].map((n) => Math.round(n * k)), pinTip: "Stay Up",
    seeLess: [W - 95 - 12 + M, 19 - 14 + M, 24, 28].map((n) => Math.round(n * k)), seeMore: [W - 71 - 12 + M, 19 - 14 + M, 24, 28].map((n) => Math.round(n * k)) });
}

function g3DrawSteps(now, v, grp) {
  const fill = (el, parts) => { parts.forEach((p) => { const s = h("span", "", p.t); s.style.color = p.c; if (p.w) s.style.fontWeight = p.w; el.append(s); }); return el; };
  const fight = g3Fight(), pre = g3Before(fight, grp);
  if (fight) {
    if (pre) g3Rows(v, [pre]).steps.forEach((r) => {
      const row = h("div", "g2-step g3-step"), tick = h("input", "g2-box gold");
      tick.type = "checkbox"; tick.title = "Done: move on"; tick.addEventListener("change", () => { g2TraceClick("tick " + pre.id); G2.g.tick(pre.id, true); post({ type: "g2log", text: "Guide3 page tick " + pre.id }); G2.last = "?"; g2Changed(); });
      row.append(tick, fill(h("span", ""), r.words)); now.append(row); r.subs.forEach((p) => now.append(fill(h("div", "g3-sub"), p)));
    });
    const top = fill(h("div", "g2-step"), [{ t: fmShortName(fight.name), c: G3S.gold }]);
    if (typeof G3_GUIDE === "string") { top.style.display = "flex"; top.style.justifyContent = "space-between"; top.append(g3GuideBtn("fight")); }
    now.append(top);
    const b = g3BossData(fight.name, fight.tips), two = ([a, t]) => (a ? [{ t: a + " ", c: G3S.text, w: 800 }] : []).concat([{ t, c: G3S.text }]), box = h("div", "g3-killer");
    box.append(h("div", "g3-killerlab", b.label), fill(h("div", ""), two(b.box))); now.append(box);
    if (b.d.length) now.append(fill(h("div", "g3-tip"), b.d.flatMap((q, i) => (i ? [{ t: "  ·  ", c: G3S.text }] : []).concat([{ t: q.t + (q.n ? ": " : ""), c: G3B[q.t], w: 800 }], q.n ? [{ t: q.n, c: G3S.text, w: 700 }] : []))));
    b.f.forEach((f) => now.append(fill(h("div", "g3-tip"), [{ t: f.l + ": ", c: f.l === "Resists" ? "#FF8F85" : G3S.gold, w: 700 }].concat(f.v.flatMap((p, n) => (n ? [{ t: ", ", c: G3S.text }] : []).concat(Object.assign({ w: 800 }, p)))))));
    b.t.forEach((t) => now.append(fill(h("div", "g3-tip"), two(t))));
    now.classList.add("g3-fight");
    return;
  }
  const rows = g3Rows(v, grp);
  if (grp[0] && grp[0].trip) now.append(h("div", "g3-optlab", "Optional"));
  rows.steps.forEach((r, i) => {
    const j = r.j, row = h("div", "g2-step g3-step" + (i ? " g3-later" : ""));
    let mark;
    if (r.box) { mark = h("input", "g2-box gold"); mark.type = "checkbox"; mark.checked = false; mark.title = "Done: move on"; mark.addEventListener("change", () => { g2TraceClick("tick " + j.id); G2.g.tick(j.id, true); post({ type: "g2log", text: "Guide3 page tick " + j.id }); G2.last = "?"; g2Changed(); }); mark.style.borderColor = r.gold; }
    else { mark = h("span", "g2-travel", "➜"); mark.style.color = r.gold; }
    const words = fill(h("span", ""), r.words);
    if (r.to) words.append(h("br"), fill(h("span", ""), r.to));
    words.style.cursor = "pointer"; words.title = "Show the Way"; words.addEventListener("click", () => g2GoJob(j.id, "guide list"));
    row.append(mark, words);
    if (r.skip) { words.style.flex = "0 1 auto"; words.style.marginRight = "6px"; row.append(g2Button(G3_SKIP, "btn fm-small-btn g3-optbtn", () => g3OptDo(j.id, false, "window's Skip"))); }
    if (r.guide) { words.style.flex = "0 1 auto"; words.style.marginRight = "6px"; row.append(g3GuideBtn(j.id)); }
    now.append(row);
    r.subs.forEach((p) => { const no = p[0].t === G3_NOHELP, el = fill(h("div", "g3-sub"), no ? [{ t: G3_NOHELP, c: G3S.gold }] : p); if (no) { el.style.cursor = "pointer"; el.addEventListener("click", () => g3HelpOff("Skip Help in the window")); } now.append(el); });
  });
  if (!rows.opts.length) return;
  const wrap = h("div", "g2-optlines");
  wrap.append(h("div", "g3-optlab", g3OptHead(rows.opts)));
  rows.opts.forEach((o) => {
    const id = o.p.job.id, el = h("div", "g2-optline g3-opt"), words = fill(h("span", "g2-opttext"), o.words);
    o.subs.forEach((p) => words.append(fill(h("div", "g3-sub"), p)));
    if (o.one) {
      const box = h("input", "g2-box gold"), tick = () => { g2TraceClick("tick " + id); G2.g.tick(id, true); post({ type: "g2log", text: "Guide3 page tick " + id }); G2.last = "?"; g2Changed(); };
      box.type = "checkbox"; box.title = words.title = "Tick It Off"; box.addEventListener("change", tick); words.addEventListener("click", tick);
      el.append(box, words); wrap.append(el); return;
    }
    words.title = "Show the Way"; words.addEventListener("click", () => g3OptDo(id, true, "guide list"));
    el.append(words, g2Button(G3_GO, "btn fm-small-btn g3-optbtn go", () => g3OptDo(id, true, "window's Go")), g2Button(G3_SKIP, "btn fm-small-btn g3-optbtn", () => g3OptDo(id, false, "window's Skip")));
    wrap.append(el);
  });
  now.append(wrap);
}

const G3Q = { g: null, done: {}, near: {}, looks: {}, here: "", seed: {}, saved: 0 };
const g3qKeep = () => { try { localStorage.setItem("g3q:" + G2.who, JSON.stringify({ near: G3Q.near, looks: G3Q.looks, seed: G3Q.seed })); } catch (e) {  } G3Q.saved = Date.now(); };
function g3qLoad() { let k = null; try { k = JSON.parse(localStorage.getItem("g3q:" + G2.who) || "null"); } catch (e) { k = null; } G3Q.near = (k && k.near) || {}; G3Q.looks = (k && k.looks) || {}; G3Q.seed = (k && k.seed) || {}; }
function g3qSpot(area, seed, x, y) {
  const marks = (G2.planMarks || {}).marks || (state.zone && state.zone.data && (state.zone.data.marks || []).map((m) => ({ x: m.x, y: m.y, toName: m.name }))) || [];
  if (G3Q.g !== G2.g.state) { G3Q.g = G2.g.state; G3Q.done = Object.assign({}, G2.g.state.done); g3qLoad(); }
  if (String(G3Q.seed[area]) !== String(seed)) { G3Q.seed[area] = String(seed); G3Q.looks[area] = 0; G2.g.jobs.forEach((j) => { if (j.zone === area) delete G3Q.near[j.id]; }); }
  if (Date.now() - G3Q.saved > 5000) setTimeout(g3qKeep, 0);
  G3Q.looks[area] = (G3Q.looks[area] || 0) + 1;
  G2.g.jobs.forEach((j) => {
    if (j.zone !== area || j.type === "go" || !j.mark) return;
    g2Named(marks, j.mark).forEach((m) => { const d = Math.round(Math.hypot(m.x - x, m.y - y)); if (!(G3Q.near[j.id] <= d)) G3Q.near[j.id] = d; });
  });
}
function g3qJudge(j, how) {
  const been = (a) => Object.keys(G2.g.state.zones || {}).some((k) => k.indexOf(a + "|") === 0) || (G2.g.state.here && G2.g.state.here.area === a);
  const at = j.type === "go" ? j.to : j.zone, near = G3Q.near[j.id], looks = G3Q.looks[j.zone] || 0;
  if (how === "dot") return ["done", "his dot on it (" + near + " away) and a click"];
  if (how === "log" || how === "far" || how === "bossbar") return at && !been(at) && j.type !== "go" ? ["not sure", "proof (" + how + "), but never seen in " + at] : ["done", "proof (" + how + ")"];
  if (at && !been(at)) return ["not done", "never in " + at];
  if (j.type === "go") return ["done", "was in " + at];
  if (near === undefined) return ["not sure", "his place there not known"];
  if (near <= 150) return ["not sure", "was there (" + near + " away), nothing shows he did it"];
  return looks >= 30 ? ["not done", "never nearer than " + near + " in " + looks + " looks"] : ["not sure", "nearest " + near + " in only " + looks + " looks"];
}
function g3qCheck() {
  if (!g3On() || !G2.g) return;
  const st = G2.g.state, now = st.done || {}, log = (t) => post({ type: "g2log", text: "Sanity: " + t });
  const fresh = Object.keys(now).filter((id) => G3Q.done[id] !== now[id]), first = G3Q.g !== st;
  if (first) { G3Q.g = st; g3qLoad(); }
  else if (fresh.length <= 15) fresh.forEach((id) => {
    const j = G2.g.byId[id], how = now[id];
    if (!j || how === "you") return;
    const [v, why] = g3qJudge(j, how);
    log((v === "done" ? "agrees " : "would have held ") + id + " (" + how + "): " + v + ", " + why);
  });
  const here = (st.here && st.here.area) || "";
  if (G3Q.here && here !== G3Q.here && !first) G2.g.jobs.forEach((j) => { if (j.zone === G3Q.here && j.type !== "go" && j.type !== "kill" && !now[j.id] && !(j.done || []).length && G3Q.near[j.id] <= 60) log("would have ticked " + j.id + ": was " + G3Q.near[j.id] + " away, then left"); });
  G3Q.here = here; G3Q.done = Object.assign({}, now);
}
setInterval(() => { try { g3qCheck(); } catch (e) {  } }, 500);

const G3D = { click: 0, at: "", arm: {}, looks: 0, last: null }, G3D_ON = 60, G3D_OFF = 40, G3D_AT = 25;
const g3dLog = (t) => post({ type: "g2log", text: "Dot: " + t });
function g3dKey() { const h = G2.g && G2.g.state.here; return h ? h.area + "|" + h.seed : ""; }
function g3dDone(id, why) {
  const a = G3D.arm[id], j = G2.g.byId[id]; delete G3D.arm[id];
  if (G2.g.many(j)) { if (!g3dPlace(j, a.n, a.of, why) || !j.dot) return; }
  if (G2.g.dotTick(id, !a.clicks)) { g3dLog("ticked " + id + ": " + a.d + " away, " + a.looks + " looks, " + a.clicks + " clicks, " + why); g2Changed(); }
}
function g3dPlace(j, n, of, why) {
  const need = (j.been || {}).all ? of : Math.max(j.dot || j.spots, of), had = G2.g.placesOf(j.id).includes(n), k = G2.g.placeDone(j.id, n, need);
  if (!had) g3dLog(j.id + ", place " + k + " of " + need + " done (" + why + ")");
  if (state.zgo && state.zgo.n === n && typeof g2GoDrop === "function") g2GoDrop("that place is done");
  if (!had) setTimeout(() => { G2.last = "?"; g2Changed(); drawZone(); sendOverlay(); drawGuide(); }, 0);
  return k >= need;
}
const g3dOwner = (m) => (G2.g && G2.g.many ? G2.g.jobs.find((j) => G2.g.many(j) && G2.g.state.here && j.zone === G2.g.state.here.area && g2Named([m], j.mark).length) : null);
function g3dGrey(m) { try { const j = g3On() && g3dOwner(m); return !!j && (G2.g.placesOf(j.id).includes(m.n) || ["log", "dot"].includes(G2.g.state.done[j.id])); } catch (e) { return false; } }
function g3dNext(j, list, from) {
  const left = list.filter((m) => !G2.g.placesOf(j.id).includes(m.n));
  if (!from || left.length < 2 || left.length > 6) return left;
  const z = g2xPlan(), h = G2.g.state.here, far = {}; let walk = null;
  try { walk = z && g2xDist(z, h.area + "|" + h.seed); } catch (e) { walk = null; }
  const D = (a, b) => { const k = [a.n || 0, b.n].sort().join("|"); if (!(k in far)) { const s = Math.hypot(a.x - b.x, a.y - b.y); let w = NaN; try { w = walk ? walk([a.x, a.y], [b.x, b.y]) : NaN; } catch (e) { w = NaN; } far[k] = isFinite(w) ? Math.max(w, s) : s * 1.5; } return far[k]; };
  let best = null;
  const go = (at, rest, len, out) => { if (best && len >= best.len) return; if (!rest.length) { best = { len, out }; return; } rest.forEach((m) => go(m, rest.filter((x) => x !== m), len + D(at, m), out.concat(m))); };
  go({ n: 0, x: from.x, y: from.y }, left, 0, []);
  return best ? best.out : left;
}
function g3dQuest(area, text) {
  const t = String(text || "").toUpperCase().replace(/[^A-Z]/g, ""), said = G2.g.quest(area, text), h = G2.g.state.here;
  if (said) { g3dLog("the quest line: " + said); g2Changed(); drawZone(); sendOverlay(); drawGuide(); return; }
  const j = h && h.area === area && G2.g.jobs.find((x) => x.questOne && x.zone === area && !G2.g.state.done[x.id] && t.indexOf(x.questOne) >= 0), z = j && g2xPlan(), s = j && fmMapSpot();
  if (!z || !s) return;
  const l = g2Named(g2xMarks(z.data), j.mark), m = l.slice().sort((a, b) => Math.hypot(a.x - s[0], a.y - s[1]) - Math.hypot(b.x - s[0], b.y - s[1]))[0];
  if (m && Math.hypot(m.x - s[0], m.y - s[1]) <= 120 && g3dPlace(j, m.n, l.length, "the quest line") && j.dot && G2.g.dotTick(j.id)) g2Changed();
}
function g3dGoEnd(d, x, y) {
  const z = state.zgo; if (!z || z.key !== zoneKey()) { G3D.hop = null; return false; }
  const far = Math.hypot(z.x - x, z.y - y); let h = -1; try { h = fmHops(d, [x, y], [z.x, z.y]); } catch (e) { h = -1; }
  const was = G3D.hop; G3D.hop = { n: h, id: z.n + "|" + z.x + "|" + z.y };
  const over = was && was.id === G3D.hop.id && was.n >= 0 && h >= 0 && was.n !== h;
  if (far > 60 && !(over && (h > was.n || far < 250))) return false;
  g2GoDrop(far <= 60 ? "he is there" : "over the stairs"); return true;
}
function g3dStairs(d, x, y) {
  let n = null, hit = false;
  (G2.g.view().group || []).filter((j) => j.hops >= 0 && j.zone === d.area).forEach((j) => {
    if (n === null) { const m = g2Named(g2xMarks(d), j.mark)[0]; n = -1; try { if (m) n = fmHops(d, [x, y], [m.x, m.y]); } catch (e) { n = -1; } }
    if (n >= 0 && n <= j.hops && G2.g.dotTick(j.id)) { g3dLog("ticked " + j.id + ": " + n + " stairs left"); hit = true; }
  });
  return hit;
}
function g3dSpot(area, seed, x, y, soft) {
  if (!g3On() || g3dKey() !== area + "|" + seed) return;
  G3D.pos = [x, y, g3dKey()];
  const z = g2xPlan(); if (!z) return;
  { const a = g3dGoEnd(z.data, x, y), b = !soft && g3dStairs(z.data, x, y); if (a || b) { G2.last = "?"; g2Changed(); drawZone(); sendOverlay(); } }
  if (G3D.at !== g3dKey()) g3dLeft();
  const marks = g2xMarks(z.data), now = Date.now(), fresh = G3D.click && now - G3D.click < 2500;
  let hands = new Set(); try { hands = new Set((G2.g.view().group || []).map((j) => j.id)); } catch (e) {  }
  const rows = G2.g.dotSteps(fresh && G3D.click).map((j) => {
    const l = g2Named(marks, j.at || j.mark), of = l.length;
    if (!of) return null;
    const b = j.been || {}, hand = j.optional || hands.has(j.id); if (b.near && !hand) return null;
    const open = G2.g.many(j) ? l.filter((m) => !G2.g.placesOf(j.id).includes(m.n)) : l; if (!open.length) return null;
    return { j, of, b, hand, open, near: open.map((m) => ({ n: m.n, d: Math.round(Math.hypot(m.x - x, m.y - y)) })).sort((p, q) => p.d - q.d)[0] };
  }).filter(Boolean).sort((p, q) => p.near.d - q.near.d);
  const all = rows, top = rows.filter((r) => !r.b.leave)[0], used = G3D.used === G3D.click;
  const other = top && G2.g.jobs.some((j) => j.dot && !j.been && j.zone === area && !rows.some((r) => r.j === j) && g2Named(marks, j.mark).some((m) => Math.hypot(m.x - x, m.y - y) < top.near.d));
  if (top && !other && top.near.d <= (G2.g.dotBack(top.j.id) ? G3D_AT : G3D_ON) && fresh && !used) {
    const id = top.j.id, a = G3D.arm[id], same = a && a.n === top.near.n;
    if (a && !same) g3dDone(id, "on to the next place");
    if (!same) g3dLog("ready " + id + ": " + top.near.d + " away, clicked");
    G3D.arm[id] = { n: top.near.n, of: top.of, d: top.near.d, x, y, clicks: same ? a.clicks + 1 : 1, looks: same ? a.looks + 1 : 1 };
    G3D.used = G3D.click;
    if (top.b.any && !a) { const m = G3D.arm[id]; delete G3D.arm[id]; if (G2.g.dotTick(id)) { g3dLog("ticked " + id + ": " + m.d + " away, a click at one of its " + top.of + " places"); g2Changed(); } }
    else if (top.near.d <= G3D_AT || top.hand) g3dDone(id, top.near.d <= G3D_AT ? "right on it" : "in the area and clicked");
  }
  g3dTalk(marks, x, y, fresh);
  const trip = (() => { try { return (G2.g.view().group || []).find((j) => j.miss && j.mark && j.type !== "kill" && !/relic/.test(j.miss)); } catch (e) { return null; } })();
  if (trip && g2Named(marks, trip.mark).some((m) => Math.hypot(m.x - x, m.y - y) <= (fresh ? G3D_ON : G3D_AT))) { g3dLog("ticked the side trip " + trip.miss + ": there"); G2.g.tick(trip.id, true); g2Changed(); }
  if (!soft) all.filter((r) => r.b.step && r.hand && r.near.d <= G3D_STEP && !G2.g.state.done[r.j.id]).forEach((r) => { G3D.arm[r.j.id] = { n: r.near.n, of: r.of, d: r.near.d, x, y, clicks: 0, looks: 1 }; g3dDone(r.j.id, "stepped on it"); });
  if (!soft) g3dBeen(all, z, x, y);
  Object.keys(G3D.arm).forEach((id) => {
    const a = G3D.arm[id];
    if (!rows.some((r) => r.j.id === id)) { delete G3D.arm[id]; return; }
    a.looks++; if (Math.hypot(a.x - x, a.y - y) >= G3D_OFF) g3dDone(id, "walked on");
  });
}
const G3D_TALK = 28, G3D_T = { id: "", at: 0, mark: "", done: 0 };
function g3dTalk(marks, x, y, fresh) {
  let j = null; try { j = (G2.g.view().group || [])[0]; } catch (e) { j = null; }
  if (!j || !G2.g.byId[j.id] || !G2.g.talkNear(j) || !G2.g.state.here || j.zone !== G2.g.state.here.area || G2.g.state.done[j.id] || G2.g.dotBack(j.id)) { G3D_T.id = ""; return; }
  const d = Math.min(...g2Named(marks, j.mark).map((m) => Math.hypot(m.x - x, m.y - y)), 1e9), now = Date.now();
  if (d > (/^NPC/.test(j.mark) ? G3D_TALK : 45)) { G3D_T.id = ""; if (d > 60 && G3D_T.mark === j.mark) G3D_T.mark = ""; return; }
  const again = G3D_T.mark === j.mark, click = fresh && G3D.click > G3D_T.done + 1000, two = G3D_T.id === j.id && now - G3D_T.at >= 400;
  if (G3D_T.id !== j.id) { G3D_T.id = j.id; G3D_T.at = now; }
  if (!(click || (two && !again))) return;
  G3D_T.mark = j.mark; G3D_T.done = now; G3D_T.id = "";
  if (G2.g.dotTick(j.id)) { g3dLog("ticked " + j.id + ": beside them, " + Math.round(d) + " away" + (click ? ", clicked" : "")); g2Changed(); }
}
const G3D_BEEN = 90, G3D_GONE = 170, G3D_FIGHT = 3, G3D_STEP = 35;
function g3dSkill() { const p = G3D.pos; if (p && p[2] === g3dKey()) Object.values(G3D.been || {}).forEach((b) => { if (Math.hypot(b.x - p[0], b.y - p[1]) <= 130) b.fight = (b.fight || 0) + 1; }); }
function g3dBeen(rows, z, x, y) {
  const been = G3D.been = G3D.been || {}; let walk = null;
  rows.forEach((r) => {
    if (!r.hand || G2.g.dotBack(r.j.id) || G2.g.state.done[r.j.id]) return;
    r.open.forEach((m) => {
      const key = r.j.id + "|" + m.n, d = Math.hypot(m.x - x, m.y - y), b = been[key];
      if (!b && d <= (r.j.optional ? 60 : G3D_BEEN)) {
        let w = d; try { walk = walk || g2xDist(z, g3dKey()); w = walk([x, y], [m.x, m.y]); } catch (e) { w = d; }
        if (!isFinite(w) && d > 40) return;
        if (isFinite(w) && w > 140) return;
        been[key] = { id: r.j.id, n: m.n, of: r.of, d: Math.round(d), looks: 1, x: m.x, y: m.y }; g3dLog("been at " + r.j.id + ": " + Math.round(d) + " away");
      } else if (b) b.looks++;
    });
  });
  Object.keys(been).forEach((key) => { const b = been[key]; if (Math.hypot(b.x - x, b.y - y) >= G3D_GONE) g3dGone(key, "been there, walked away"); });
}
function g3dGone(key, why) {
  const b = G3D.been[key]; delete G3D.been[key];
  const j = b && G2.g.byId[b.id];
  if (j && (j.been || {}).fight && !G2.g.state.done[b.id]) { const n = b.fight || 0; g3dLog((n >= G3D_FIGHT ? "no boss bar, ticking on the fight: " : "not ticked, no fight there: ") + b.id + ", " + n + " skill presses there, " + why); if (n < G3D_FIGHT) return; }
  if (!j || G2.g.state.done[b.id] || G2.g.dotBack(b.id) || (G2.g.many(j) && G2.g.placesOf(b.id).includes(b.n))) return;
  G3D.arm[b.id] = { n: b.n, of: b.of, d: b.d, x: b.x, y: b.y, clicks: 0, looks: b.looks }; g3dDone(b.id, why);
}
function g3dLeft() {
  const key = g3dKey(); if (!key || key === G3D.at) return;
  if (G3D.at && G3D.g === G2.g) Object.keys(G3D.arm).forEach((id) => g3dDone(id, "left the zone"));
  if (G3D.at && G3D.g === G2.g) Object.keys(G3D.been || {}).forEach((k) => { const b = G3D.been[k], j = G2.g.byId[b.id]; if (j && !G2.g.many(j)) g3dGone(k, "been there, left the zone"); });
  G3D.at = key; G3D.g = G2.g; G3D.arm = {}; G3D.been = {}; G3D.click = 0;
}
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => { if (e.data && e.data.type === "g3click") G3D.click = Date.now(); else if (e.data && e.data.type === "g3skill") g3dSkill(); else if (e.data && e.data.type === "g3death") G3D.been = {}; else if (e.data && e.data.type === "g3quest") { try { if (G2.g && g3On()) g3dQuest(e.data.area, e.data.text); } catch (err) { g3dLog("the quest line failed, " + err); } } });
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => {
  if (!e.data || e.data.type !== "g3facts") return;
  let facts = {};
  try { const g = G2.g, v = g && g.view(), j = v && (v.group && v.group[0] || v.cur); facts = { step: (j && j.id) || "", card: v && v.group ? v.group.map((x) => x.text) : [], mode: (v && v.mode) || "", who: G2.who || "", here: (g && g.state.here) || null, place: typeof fmMapSpot === "function" ? fmMapSpot() || null : null, last: G3D.pos || null }; } catch (err) { facts = { failed: String(err) }; }
  post({ type: "g3facts", id: e.data.id, facts }); G3.flagTill = Date.now() + 3000; g3SendCard(); setTimeout(g3SendCard, 3100);
});
function g3dLook() {
  const on = G2.g && g3On(), click = !!on && G2.g.bannerOpen(); let any = false;
  if (click && G3D.pos && G3D.pos[2] === g3dKey()) {
    const z = g2xPlan(), marks = z ? g2xMarks(z.data) : [], a = G2.g.state.here.area;
    any = G2.g.jobs.some((j) => j.zone === a && j.mark && (j.banner || j.questAll || j.questOne) && !G2.g.state.done[j.id] && g2Named(marks, j.mark).some((m) => Math.hypot(m.x - G3D.pos[0], m.y - G3D.pos[1]) <= 120));
  }
  const key = click + "|" + any;
  if (key !== G3D.look) { G3D.look = key; post({ type: "g3look", click, any }); g3dLog("quest line looks: " + (any ? "after any press (at the place)" : click ? "after a click" : "off")); }
}
setInterval(() => { try { g3dLook(); } catch (e) {  } }, 500);
setInterval(() => { try { if (G2.g && g3On()) g3dLeft(); } catch (e) {  } }, 500);

function g2GoLog(text) { try { post({ type: "g2log", text: "Click to route: " + text }); } catch (e) {  } }
function g2GoName(s) { return g2Plain(String(s || "").replace(/^In from /, "").replace(/^(Quest|Side|Boss|NPC): */i, "")); }
function g2GoDrop(why) { if (!state.zgo) return; g2GoLog("the route to " + g2GoName(state.zgo.name) + " let go (" + why + ")"); state.zgo = null; }
function g2GoTarget(marks, exits) {
  const z = state.zgo;
  if (!z || !g2Poe2()) return null;
  if (z.key !== zoneKey()) { g2GoDrop("another zone"); return null; }
  if (g2OldPlan()) return null;
  const at = (l) => l.find((m) => m.n === z.n && Math.abs(m.x - z.x) < 2 && Math.abs(m.y - z.y) < 2);
  return (z.kind === "mark" && at(marks)) || (z.kind === "exit" && at(exits)) || { n: "go" + z.kind + z.n, x: z.x, y: z.y, toName: g2GoName(z.name) };
}
function g2GoFrom(d, exits, marks, goal) {
  const was = (state.zgo || {}).was, wp = marks.find((m) => m.toName === "Waypoint");
  const l = [was, state.zstart, wp && [wp.x, wp.y]].concat(exits.map((e) => [e.x, e.y]), marks.map((m) => [m.x, m.y]));
  return l.find((p) => p && Math.hypot(p[0] - goal.x, p[1] - goal.y) > 120) || null;
}
function g2GoOpt(p) {
  if (typeof g3On !== "function" || !g3On() || !G2.g.goOpt) return null;
  const v = G2.g.view(), al = (a) => (G2.route.alias && G2.route.alias[a]) || a, d = state.zone.data || {};
  const e = p.kind === "exit" ? (d.exits || []).find((x) => x.n === p.n && Math.abs(x.x - p.x) < 2 && Math.abs(x.y - p.y) < 2) : null;
  const m = p.kind === "mark" ? [{ toName: markName(String(p.name || ""), d.area) }, { toName: p.name }] : [];
  const is = (j) => (j.type === "go" ? !!e && !!e.to && al(e.to) === al(j.to) : !!j.mark && al(j.zone) === al(d.area) && m.some((x) => x.toName && g2Named([x], j.mark).length > 0));
  if ((v.group || []).some((j) => !G2.g.isOpt(j) && is(j))) return null;
  const hit = (v.pieces || []).find((x) => !x.inside && is(x.job));
  return hit ? hit.job : null;
}
function g2Go(p, place, how) {
  const opt = g2GoOpt(p);
  if (opt) { G2.g.goOpt(opt.id, place + ", its mark"); try { g2Changed(); } catch (e) {  } }
  const path = state.zpath || [];
  state.zgo = { key: zoneKey(), kind: p.kind, n: p.n, x: p.x, y: p.y, name: p.name, was: path.length > 1 ? path[path.length - 1] : null };
  state.zmark = null; state.zpickKey = null; state.zspokenGoal = null; state.zspokenWords = null;
  if (!p.group) state.fmLit = null;
  if (state.zone) state.zone.quiet = false;
  G2.last = "?";
  drawZone(); drawGuide(); sendOverlay();
  const n = (state.zpath || []).length, s = (state.zsteps || [])[0];
  g2GoLog(place + (how ? ", " + how : "") + " -> " + (n > 1 ? "routed to " + g2GoName(p.name) + " (" + n + " points" + (s ? ", \"" + s.text + "\"" : "") + ")" : "NO LINE to " + g2GoName(p.name)));
  return n > 1;
}
function g2GoAt(x, y, dots, boxes, t, place) {
  const got = "received at " + Math.round(x) + "," + Math.round(y);
  if (!g2Poe2() || !state.zone) { g2GoLog(place + ", " + got + " -> no plan"); return false; }
  let best = null, bd = 1e9;
  dots.forEach((d) => { if (!d.o.go) return; const dd = Math.hypot(d.x - x, d.y - y); if (dd < bd) { bd = dd; best = d; } });
  const box = boxes.find((b) => b.o && b.o.go && x >= b.x - 3 * t && x <= b.x + b.w + 3 * t && y >= b.y - 3 * t && y <= b.y + b.h + 3 * t);
  const near = best ? "nearest " + g2GoName(best.o.go.name) + " " + Math.round(bd / t) + " px" : "no marks";
  const hit = best && bd <= 15 * t ? best : box || (best && bd <= 34 * t ? best : null);
  if (!hit) { g2GoLog(place + ", " + got + ", " + near + " -> nothing there"); return false; }
  if (g2OldPlan()) { g2GoLog(place + ", " + got + ", " + near + " -> this zone's layout is not in yet"); return false; }
  return g2Go(hit.o.go, place, got + ", " + near + (hit === box ? ", on its name" : ""));
}
function g2GoExit(to, exits) {
  const al = (a) => (G2.route.alias && G2.route.alias[a]) || a, next = {};
  const link = (a, b) => { (next[a] = next[a] || new Set()).add(b); };
  G2.g.jobs.forEach((j) => { if (j.type === "go" && j.zone && j.to) { link(al(j.zone), al(j.to)); link(al(j.to), al(j.zone)); } });
  const here = al((state.zone.data || {}).area), seen = new Set([here, al(to)]);
  let ring = [al(to)];
  while (ring.length) {
    const e = exits.find((x) => x.to && ring.includes(al(x.to)));
    if (e) return e;
    const out = [];
    ring.forEach((a) => (next[a] || []).forEach((b) => { if (!seen.has(b)) { seen.add(b); out.push(b); } }));
    ring = out;
  }
  return null;
}
function g2GoJob(id, place) {
  if (/^_choose:/.test(id) && G2.g) { G2.g.tick(id, true); G2.last = "?"; g2Changed(); return false; }
  const j = G2.g && (G2.g.byId[id] || (G2.g.view().group || []).find((x) => x.id === id)), here = G2.g && G2.g.state.here;
  if (!j || !here) { g2GoLog(place + ", " + id + " -> " + (j ? "no zone yet" : "not a step")); return false; }
  g2TraceClick("route " + id);
  if (!state.zone || g2OldPlan()) {
    if (G2.g.isTown(here.area)) { g2GoLog(place + ", " + id + " -> towns have no plan"); return false; }
    G2.goWant = { id, place, here: here.area + "|" + here.seed };
    g2GoLog(place + ", " + id + " -> waits for this zone's layout"); return false;
  }
  const d = state.zone.data || {}, al = (a) => (G2.route.alias && G2.route.alias[a]) || a;
  const exits = (d.exits || []).filter((e) => e.kind === "Entrance"), marks = (d.marks || []).map((m) => ({ n: m.n, x: m.x, y: m.y, toName: markName(m.name, d.area) }));
  const there = al(j.zone) === al(d.area), from = state.zstart || [0, 0];
  const nearest = (l) => l.slice().sort((a, b) => Math.hypot(a.x - from[0], a.y - from[1]) - Math.hypot(b.x - from[0], b.y - from[1]))[0];
  let p = null;
  if (there && j.type !== "go" && j.mark) { const m = nearest(g2Named(marks, j.mark)); if (m) p = { kind: "mark", n: m.n, x: m.x, y: m.y, name: m.toName }; }
  if (!p && (j.type === "go" || !there)) {
    const to = j.type === "go" && al(j.to) !== al(d.area) ? j.to : j.zone, e = al(to) === al(d.area) ? null : g2GoExit(to, exits);
    if (e) p = { kind: "exit", n: e.n, x: e.x, y: e.y, name: e.toName || e.label || "Exit " + e.n };
  }
  if (p) return g2Go(p, place, id);
  g2GoLog(place + ", " + id + " -> " + (there ? "no mark for it on this plan" : "no way there from this zone"));
  if (state.voice) post({ type: "say", text: "Not on this plan" });
  return false;
}
(function g2GoHook() {
  const base = drawZone;
  drawZone = function () {
    const w = G2.goWant, h = G2.g && G2.g.state.here;
    if (w && h && w.here !== h.area + "|" + h.seed) G2.goWant = null;
    else if (w && state.zone && !g2OldPlan()) { G2.goWant = null; setTimeout(() => g2GoJob(w.id, w.place + " (kept)"), 0); }
    if (!state.zone) g2GoDrop("left the zone");
    return base.apply(this, arguments);
  };
  document.addEventListener("click", (e) => {
    const c = e.target;
    if (!c || c.id !== "zone-plan" || !g2Poe2()) return;
    const r = c.getBoundingClientRect(), k = Math.min(r.width / c.width, r.height / c.height) || 1;
    const x = (e.clientX - r.left - (r.width - c.width * k) / 2) / k, y = (e.clientY - r.top - (r.height - c.height * k) / 2) / k;
    g2GoAt(x, y, fmOv.dots.map((o) => ({ x: o.x, y: o.y, o })), fmOv.boxes || [], Math.max(1, c.width / (c.offsetWidth || c.width)), "window's plan");
  });
})();

const G2C = { last: "", scale: 1 };
const g2SplitHBase = fmSplitH;
fmSplitH = function (t) { return g2Poe2() ? 0 : g2SplitHBase(t); };
const g2SplitDrawBase = fmSplitDraw;
fmSplitDraw = function (g, x, w, t) { if (g2Poe2()) return; g2SplitDrawBase(g, x, w, t); };
function g2SendClock() {
  const o = g2Poe2() && state.overlay && !g2Gone("clock") ? (typeof g3ClockNow === "function" && g3ClockNow()) || fmSplitOverlay() : null;
  if (g2Poe2()) {
    const why = o ? "shown" : "hidden (" + (!state.overlay ? "overlays off" : !fmSplits.onGame ? "switched off on the Splits page" : !G2.opts.asked ? "first-start picker open" : g2Hidden() ? "Hide Overlays" : G2.closed.clock ? "closed by its X until the next zone" : "no active run") + ")";
    if (why !== G2C.why) { G2C.why = why; post({ type: "g2log", text: "Run timer: " + why + (o ? ", " + o.text : "") }); }
  }
  if (!o) { if (G2C.last !== "") { G2C.last = ""; post({ type: "g2clock", png: null }); } return; }
  const k = G2C.scale || 1, d = o.delta === null || o.delta === undefined ? "" : fmSplitDelta(o.delta);
  const sig = [o.text, d, k, G2F.frame, G2F.bg].join("|");
  if (sig === G2C.last) return;
  G2C.last = sig;
  const m = document.createElement("canvas").getContext("2d");
  m.font = g2Font(700, 17, true); const tw = m.measureText(o.text).width;
  m.font = g2Font(700, 15); const dw = d ? m.measureText(d).width + 12 : 0;
  const M = 12, W = Math.ceil(34 + tw + dw + 16 + 22), H = 38;
  const c = document.createElement("canvas");
  c.width = Math.round((W + M * 2) * k); c.height = Math.round((H + M * 2) * k);
  const g = c.getContext("2d");
  g.scale(k, k); g.translate(M, M); g.textBaseline = "alphabetic"; g.textAlign = "left";
  g2Panel(g, 0, 0, W, H); g2Grip(g, 14, 13); g2Close(g, W - 19, 19);
  g.font = g2Font(700, 17, true); g.fillStyle = G2F.text; g.fillText(o.text, 34, 25);
  if (d) { g.font = g2Font(700, 15); g.fillStyle = o.delta <= 0 ? G2F.done : "#FF8A80"; g.fillText(d, 34 + tw + 12, 25); }
  post({ type: "g2clock", png: c.toDataURL("image/png"), scale: k, grip: [17 - 14 + M, 19 - 14 + M, 28, 28].map((n) => Math.round(n * k)),
    close: [W - 19 - 14 + M, 19 - 14 + M, 28, 28].map((n) => Math.round(n * k)) });
}
const g2ClockOverlayBase = sendOverlay;
sendOverlay = function () { g2ClockOverlayBase(); try { g2SendClock(); } catch (e) {  } };
setInterval(() => { try { g2SendClock(); } catch (e) {  } }, 1000);
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (m && m.type === "overlaysize" && typeof m.clock === "number") { G2C.scale = m.clock; G2C.last = "?"; g2SendClock(); }
  });
}

const G2P = { last: "", scale: 1 };
function g2BadgeInfo() {
  if (!g2On() || !state.overlay || g2Gone("badge")) return null;
  const v = G2.g.view();
  return typeof g2PassiveInfo === "function" ? g2PassiveInfo(v) : null;
}
function g2SendBadge() {
  let p = g2BadgeInfo();
  if (p && G3RED.points) p = null;
  if (!p && !G3RED.points && G2TOP.gone.badge && g2On() && state.overlay && !g2Gone("badge")) G2TOP.gone.badge = 0;
  if (p && G2TOP.gone.badge != null) {
    if (p.n <= G2TOP.gone.badge) { if (p.n < G2TOP.gone.badge) G2TOP.gone.badge = p.n; p = null; }
    else p = Object.assign({}, p, { n: p.n - G2TOP.gone.badge });
  }
  if (!p) { if (G2P.last !== "") { G2P.last = ""; g2TopChipGone("badge"); post({ type: "g2badge", png: null }); } return; }
  const next = String(p.pick || "").replace(/^Take (an )?(Attribute: )?/, "").replace(/^the one your gems need$/, "Attribute");
  const k = G2P.scale || 1, lab = "Passive", node = p.n + " Point" + (p.n > 1 ? "s" : "") + (next ? ": " + next : "");
  if (G2P.why !== node) { G2P.why = node; post({ type: "g2log", text: "Skill point line: " + node + (next ? "" : " (no name: " + g2bPassiveWhy() + ")") }); }
  const sig = [lab, node, k, G2F.frame, G2F.bg, JSON.stringify(G2TOP.need)].join("|");
  if (sig === G2P.last) return;
  G2P.last = sig;
  G2TOP.text.badge = lab + " " + node;
  const ch = g2TopChip("badge", lab, node, k);
  post({ type: "g2badge", png: ch.png, scale: k, close: ch.tick });
}
const G2TOP = { need: {}, said: "", gone: {}, text: {} };
function g2TopChipReset(mine) { if (mine !== "badge") G2P.last = "?"; if (mine !== "gem" && typeof fmGemOv === "object") fmGemOv.chipLast = "?"; }
function g2TopChipGone(mine) { if (G2TOP.need[mine]) { delete G2TOP.need[mine]; g2TopChipReset(mine); } }
function g2TopChipTicked(mine) {
  post({ type: "g2log", text: "Top note dismissed: " + (G2TOP.text[mine] || mine) });
  if (mine === "badge") { const p = g2BadgeInfo(); G2TOP.gone.badge = (G2TOP.gone.badge || 0) + (p ? p.n - (G2TOP.gone.badge || 0) : 0); G2P.last = "?"; g2SendBadge(); }
  else if (mine === "gem" && typeof fmGemChipDismiss === "function") fmGemChipDismiss();
}
function g2TopChip(mine, lab, name, k, colour) {
  const m = document.createElement("canvas").getContext("2d");
  const B = 22, tx = 14 + B + 12;
  m.font = g2Font(700, 18, true); const lw = Math.ceil(m.measureText(lab).width), nw = name ? Math.ceil(m.measureText(name).width) + 10 : 0;
  const need = Math.min(1100, tx + lw + nw + 20);
  if (G2TOP.need[mine] !== need) { G2TOP.need[mine] = need; g2TopChipReset(mine); }
  const M = 12, W = Math.max(...Object.values(G2TOP.need)), H = 46;
  const said = Object.keys(G2TOP.need).sort().join("+") + " " + W;
  if (said !== G2TOP.said) { G2TOP.said = said; post({ type: "g2log", text: "Top chips: " + Object.keys(G2TOP.need).sort().join(" and ") + " drawn alike with a tick box, " + W + " wide" }); }
  const c = document.createElement("canvas");
  c.width = Math.round((W + M * 2) * k); c.height = Math.round((H + M * 2) * k);
  const g = c.getContext("2d");
  g.scale(k, k); g.translate(M, M); g.textBaseline = "alphabetic"; g.textAlign = "left";
  g2Panel(g, 0, 0, W, H);
  if (mine === "red") g2rr(g, 1, 1, W - 2, H - 2, G2F.r, null, colour, 2.5);
  g2rr(g, 14, (H - B) / 2, B, B, 5, "rgba(0,0,0,0.3)", mine === "red" ? colour : G2F.now, 1.8);
  const parts = [{ t: lab, c: colour || G2F.now }].concat(name ? [{ t: " " + name, c: G2F.text }] : []);
  g2Rich(g, parts, tx, 30, g2Font(700, 18, true), G2F.text, W - tx - 14);
  return { png: c.toDataURL("image/png"), W, M, tick: [14 - 6 + M, (H - B) / 2 - 6 + M, B + 12, B + 12].map((n) => Math.round(n * k)) };
}
const g2BadgeOverlayBase = sendOverlay;
sendOverlay = function () { g2BadgeOverlayBase(); try { g2SendBadge(); } catch (e) {  } };
setInterval(() => { try { g2SendBadge(); } catch (e) {  } }, 1000);
if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (m && m.type === "overlaysize" && typeof m.badge === "number") { G2P.scale = m.badge; G2P.last = "?"; g2SendBadge(); }
    if (m && m.type === "g2close" && (m.which === "badge" || m.which === "gemchip")) g2TopChipTicked(m.which === "badge" ? "badge" : "gem");
  });
}

var fmGems = { m: null, cls: "", pick: { build: "auto", stage: "auto" }, pickWho: null, pickBy: {} };
try { fmGems.pickBy = JSON.parse(localStorage.getItem("fmGemsPickByChar") || "{}") || {}; } catch (e) {  }
function fmGemsWho() { return (typeof fmChar2 === "object" && fmChar2 && fmChar2.name) || ""; }
function fmGemsPickFor() {
  const who = fmGemsWho();
  if (who === fmGems.pickWho) return;
  fmGems.pickWho = who;
  fmGems.pick = Object.assign({ build: "none", stage: "auto" }, (who && fmGems.pickBy[who]) || {});
  if (fmGems.pick.build === "auto") fmGems.pick.build = "none";
  post({ type: "g2log", text: "Skills page: " + (who || "no character yet") + " uses " + (fmGems.pick.build === "none" ? "None" : "a build picked by hand") + " (" + (who && fmGems.pickBy[who] ? "kept for this character" : "a new character starts on None") + ")" });
}
function fmGemsRenamed(map) {
  let moved = false;
  Object.keys(map).forEach((from) => {
    const to = map[from];
    if (!to || to === from) return;
    if (fmGems.pickBy[from]) {
      fmGems.pickBy[to] = fmGems.pickBy[from]; delete fmGems.pickBy[from]; moved = true;
      post({ type: "g2log", text: "Skills page: " + from + "'s build pick moved to " + to + " (one character, the log's spelling)" });
    }
    try {
      ["g2:", "g2Last:", "g2lvl:"].forEach((pre) => {
        const old = localStorage.getItem(pre + from);
        if (old === null) return;
        const cur = localStorage.getItem(pre + to);
        if (cur === null || (pre === "g2:" && old.length > cur.length)) localStorage.setItem(pre + to, old);
        localStorage.removeItem(pre + from);
        post({ type: "g2log", text: "Guide: " + from + "'s " + pre.replace(":", "") + " moved to " + to + (cur === null || (pre === "g2:" && old.length > cur.length) ? "" : " (" + to + "'s own was kept)") });
      });
    } catch (e) {  }
    if (fmGems.pickWho === from) fmGems.pickWho = null;
  });
  if (moved) { try { localStorage.setItem("fmGemsPickByChar", JSON.stringify(fmGems.pickBy)); } catch (e) {  } }
}
const FM_GEM_COL = { str: "#E5695B", dex: "#6CCB6C", int: "#6E9BF2", none: "#C9BFA8" };
function fmGemsSave() { const who = fmGemsWho(); if (who) fmGems.pickBy[who] = fmGems.pick; try { localStorage.setItem("fmGemsPickByChar", JSON.stringify(fmGems.pickBy)); } catch (e) {  } }
function fmGemsLevel() { return (typeof fmChar2 === "object" && fmChar2 && fmChar2.level) || 0; }
function fmGemsClass(b) {
  const a = fmGemsBase((b && b.ascendancy) || "");
  if (a) return a;
  const m = /(witch|sorceress|ranger|huntress|warrior|mercenary|monk|druid)/i.exec(String((b && b.name) || "") + " " + String((b && b.link) || ""));
  return m ? m[1].charAt(0).toUpperCase() + m[1].slice(1).toLowerCase() : "";
}
const FM_GEMS_ACT_LV = [1, 1, 14, 25, 36, 52, 58, 64], FM_GEMS_INTERLUDE = 46, FM_GEMS_ENDGAME = 65;
function fmGemsInfo(s) {
  const n = String((s && s.name) || "");
  let lo = null, hi = null, act = null;
  const lv = /(?:level|lvl)\s*(\d+)(?:\s*(?:-|to)\s*(\d+))?\s*(\+)?/i.exec(n) || /^~?\s*(\d+)()\s*(\+)/.exec(n);
  if (lv) { lo = +lv[1]; hi = lv[2] ? +lv[2] : lv[3] ? 100 : null; }
  const a = /\bact\s*(\d+)(?:\s*(?:-|\/|to|&|and)\s*(\d+|endgame))?/i.exec(n);
  if (a) {
    let x = a[1], y = a[2];
    if (!y && x.length === 2 && +x[0] < +x[1]) { y = x[1]; x = x[0]; }
    act = [+x, y ? (/endgame/i.test(y) ? 99 : +y) : +x];
  }
  const inter = /interlude/i.test(n);
  const from = lo != null ? lo : act ? FM_GEMS_ACT_LV[Math.min(act[0], 7)] : inter ? FM_GEMS_INTERLUDE : FM_GEMS_ENDGAME;
  const to = hi != null ? hi : act && act[1] < 99 && act[1] + 1 <= 7 ? FM_GEMS_ACT_LV[act[1] + 1] - 1 : null;
  let label = n.replace(/\s*\(.*?\)\s*/g, " ").replace(/\s+/g, " ").trim() || n;
  label = label.replace(/ to Endgame$/i, "+").replace(/ \/ /g, "/");
  if (a && !a[2] && act[0] !== act[1] && act[1] < 99) label = label.replace(a[0], "Act " + act[0] + "-" + act[1]);
  label = label.replace(/\b([A-Z])([A-Z]{2,})\b/g, (m, f, r) => (/^T\d/.test(m) ? m : f + r.toLowerCase())).replace(/^\w/, (c) => c.toUpperCase());
  return { s, name: n, label, act, from, to, endgame: lo == null && !act && !inter, fixed: lo != null };
}
function fmGemsBuildName(x) {
  const full = String((x && x.name) || ""), test = /\s*\(Test\)$/.test(full) ? " (Test)" : "", n = fmGemsBuildTitle(x);
  const asc = x && x.ascendancy && !new RegExp("\\b" + x.ascendancy + "\\b", "i").test(n) ? x.ascendancy : "";
  return [n + test, asc, x && x.author].filter(Boolean).join(" · ");
}
function fmGemsBuildTitle(x) {
  const raw = String((x && x.name) || "").replace(/\s*\(Test\)$/, "");
  let n = raw.replace(/^\s*\[[^\]]*\]\s*/, "").replace(/\s+/g, " ").trim() || raw;
  n = n.replace(/\b([A-Z])([A-Z]{2,})\b/g, (m, f, r) => (/^T\d/.test(m) || !/[AEIOUY]/.test(m) ? m : f + r.toLowerCase()));
  if (x && x.cut !== undefined ? x.cut : raw.length >= 28) {
    const link = String((x && x.link) || "").toLowerCase().replace(/[?#].*$/, "").replace(/\/+$/, "");
    const last = /([A-Za-z]{2,})$/.exec(n), words = link.split("/").pop().split(/[^a-z]+/).concat(link.split(/[^a-z]+/));
    const whole = last && words.find((w) => w.length > last[1].length && w.startsWith(last[1].toLowerCase()));
    n = whole ? n.slice(0, -last[1].length) + last[1] + whole.slice(last[1].length) : n + "…";
  }
  return n;
}
function fmGemsStages(b) {
  const withGems = ((b && b.stages) || []).filter((s) => (s.skills || []).length);
  const all = (withGems.length ? withGems : (b && b.stages) || []).map(fmGemsInfo);
  all.forEach((x, i) => { x.i = i; });
  all.sort((x, y) => x.from - y.from || (x.act ? x.act[0] : 0) - (y.act ? y.act[0] : 0) || x.i - y.i);
  all.forEach((x, i) => {
    if (x.to != null) return;
    const next = all.slice(i + 1).find((y) => y.from > x.from);
    x.to = next ? next.from - 1 : 100;
  });
  all.forEach((x) => { x.to = Math.max(x.to, x.from); });
  all.forEach((x) => { if (x.fixed) return; const next = all.find((y) => y.from > x.to); if (next && next.from - 1 > x.to) x.to = next.from - 1; });
  const keep = all.filter((x) => x.from < FM_GEMS_ENDGAME || x.fixed);
  if (!keep.length) return all;
  const end = all.find((x) => x.from >= FM_GEMS_ENDGAME && !x.fixed);
  return end ? keep.concat([end]) : keep;
}
function fmGemsArea() { try { return String(G2.g.state.here.area || ""); } catch (e) { return ""; } }
function fmGemsAct() {
  const a = fmGemsArea(), m = /^(?:C_)?G(\d+)_/.exec(a);
  if (m) return +m[1];
  if (a) return 0;
  const c = typeof fmChar2 === "object" && fmChar2;
  if (c && c.level >= FM_GEMS_ENDGAME) return 0;
  return (c && (c.areaAct || c.act)) || 0;
}
const fmGemsInInterlude = () => /^(?:C_)?P\d_/.test(fmGemsArea());
function fmGemsPickStage(list, lv) {
  const act = fmGemsAct();
  const inter = fmGemsInInterlude() ? list.filter((x) => /interlude/i.test(x.name) && !x.fixed && x.from <= lv) : [];
  if (inter.length) return inter[inter.length - 1];
  const inAct = act ? list.filter((x) => x.act && x.act[0] <= act && act <= x.act[1] && x.from <= Math.max(lv, x.from)) : [];
  const byLv = list.filter((x) => x.from <= lv);
  const cover = byLv.filter((x) => lv <= x.to);
  return (inAct.length && !inAct.some((x) => x.fixed) ? inAct[inAct.length - 1] : null) || cover[cover.length - 1] || byLv[byLv.length - 1] || list[0] || null;
}
function fmGemsAuto(builds) {
  const cls = fmGemsBase(fmGems.cls), lv = fmGemsLevel() || 1, picked = fmGems.m && fmGems.m.picked;
  const same = (b) => !cls ? b.key === picked : (fmGemsClass(b) ? fmGemsClass(b).toLowerCase() === cls.toLowerCase() : b.key === picked && !!(fmGems.m && fmGems.m.fromGame));
  const own = (x) => !/\(Test\)$/.test(String(x.name || ""));
  const mine = builds.filter(same).sort((x, y) => own(y) - own(x));
  const covers = (b) => fmGemsStages(b).some((s) => s.from <= lv && lv <= s.to);
  const b = mine.find((x) => x.key === picked) || mine.find(covers) || mine[0] || null;
  const why = !b ? "no build of the class, so None" : b.key === picked ? (fmGems.m.fromGame ? "the game's loaded build" : "the followed build") : "the class's build";
  const said = [b && b.name, cls, lv, why].join("|");
  if (said !== fmGems.autoSaid) { fmGems.autoSaid = said; post({ type: "g2log", text: "Skills page: " + (fmGemsWho() || "the character") + " on Auto shows " + (b ? b.name : "None") + " (" + why + "; class " + (cls || "not known") + ", level " + (fmGemsLevel() || "not known") + ")" }); }
  return b;
}
const FM_GEM_ASC = { infernalist: "Witch", "blood mage": "Witch", lich: "Witch", "abyssal lich": "Witch", stormweaver: "Sorceress", chronomancer: "Sorceress", "disciple of varashta": "Sorceress",
  deadeye: "Ranger", pathfinder: "Ranger", amazon: "Huntress", ritualist: "Huntress", titan: "Warrior", warbringer: "Warrior", "smith of kitava": "Warrior",
  witchhunter: "Mercenary", "gemling legionnaire": "Mercenary", tactician: "Mercenary", invoker: "Monk", "acolyte of chayula": "Monk", oracle: "Druid", shaman: "Druid" };
function fmGemsBase(c) { const t = String(c || "").replace(/\s*\d+$/, "").trim(); return FM_GEM_ASC[t.toLowerCase()] || t; }
function fmGemsBuild() {
  fmGemsPickFor();
  const builds = (fmGems.m && fmGems.m.builds) || [];
  if (fmGems.pick.build !== "none" && fmGems.pick.build !== "auto") { const b = builds.find((x) => x.key === fmGems.pick.build); if (b) return { b, auto: false }; }
  return { b: null, auto: false, none: true };
}
function fmGemsStage(b, list) {
  if (!b || !list.length) return null;
  if (fmGems.pick.stage !== "auto") { const s = list.find((x) => x.name === fmGems.pick.stage); if (s) return s; }
  return fmGemsPickStage(list, fmGemsLevel() || 1);
}
const fmGemsName = (k) => String(k.name || "").replace(" (ascendancy skill)", "");
function fmGemsDot(colour) {
  const d = h("span", "gm-dot"), c = String(colour || "").split("+").map((x) => FM_GEM_COL[x]).filter(Boolean);
  d.style.background = c.length > 1 ? "linear-gradient(90deg, " + c[0] + " 50%, " + c[1] + " 50%)" : c[0] || "#6B6458";
  return d;
}
const fmGemsCol = (colour) => FM_GEM_COL[String(colour || "").split("+")[0]] || FM_GEM_COL.none;
function fmGemsSkillName(k, cls) { const s = h("span", cls || "gm-skill", fmGemsName(k)); s.style.color = fmGemsCol(k.colour); return s; }

(function addGemsPage() {
  const page = document.createElement("section");
  page.className = "page gm-host"; page.id = "page-gems";
  const guidePage = $("page-guide");
  if (guidePage) guidePage.after(page); else { const z = $("page-zone"); if (z) z.after(page); }
  const button = h("button", "nav fm-poe2-only");
  button.dataset.page = "gems"; button.title = "Skills";
  button.innerHTML = '<svg viewBox="0 0 16 16" aria-hidden="true"><path d="M8 2l5 4-5 8-5-8z M3 6h10"/></svg>';
  button.append(h("span", "", "Skills"));
  button.addEventListener("click", () => { showPage("gems", "Play", "Skills"); post({ type: "fmplannerget" }); fmGemsDraw(); });
  const near = document.querySelector('#nav .nav[data-page="guide"]');
  if (near) near.after(button);
  const card = $("guide-card");
  if (card) {
    const panel = h("section", "panel fm-poe2-only gm-zonepanel");
    panel.id = "gm-zone-panel";
    panel.append(h("div", "panel-title gm-zonetitle", "Skills"), h("div", "gm-host gm-zonehost"));
    const ov = h("section", "panel fm-poe2-only g3-ovpanel hidden");
    ov.id = "g3-ov-panel";
    card.after(panel);
    panel.after(ov);
    post({ type: "fmplannerget" });
  }
  if (!(window.chrome && window.chrome.webview)) return;
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "fmchar2" && m.renamed && typeof m.renamed === "object") fmGemsRenamed(m.renamed);
    if (m.type === "fmchar2") { if (typeof m.cls === "string" && m.cls) fmGems.cls = m.cls; setTimeout(fmGemsDraw, 0); return; }
    if (m.type === "fmplanner") { fmGems.m = m; fmGemsDraw(); }
  });
})();

function fmGemsDraw() {
  const cur = typeof currentPage !== "undefined" ? currentPage : "gems";
  if (cur === "gems" && $("page-gems")) fmGemsDrawInto($("page-gems"));
  const zone = document.querySelector("#gm-zone-panel .gm-zonehost");
  if (cur === "zone" && zone) fmGemsDrawInto(zone);
}
let fmGemsLabelSaid = false;
function fmGemsDrawInto(page) {
  page.textContent = "";
  const builds = (fmGems.m && fmGems.m.builds) || [];
  const { b, auto } = fmGemsBuild();
  const level = fmGemsLevel(), L = level || 1;
  const head = h("div", "gm-head");
  const who = h("span", "gm-who");
  if (fmGems.cls || level) { who.append(document.createTextNode((fmGems.cls ? fmGems.cls + " · " : "") + "Level ")); who.append(h("b", "", level ? String(level) : "?")); }
  const pick = document.createElement("select");
  pick.className = "fm-planner-pick gm-pick";
  const list = fmGemsStages(b), stage = fmGemsStage(b, list);
  const opt = (v, t) => { const o = document.createElement("option"); o.value = v; o.textContent = t; pick.append(o); };
  opt("none", builds.length ? "None" : "No Builds Found");
  builds.filter((x) => fmStarterShow(x) || x === b).forEach((x) => opt(x.key, fmGemsBuildName(x)));
  pick.value = b ? fmGems.pick.build : "none";
  pick.addEventListener("change", () => {
    if (/^starter:/.test(pick.value)) { fmGemsUse(pick.value); return; }
    fmGems.pick = { build: pick.value, stage: "auto" }; fmGemsSave();
    const bx = builds.find((x) => x.key === pick.value);
    fmGems.view = ""; post({ type: "g2log", text: "Skills page: " + (fmGemsWho() || "the character") + " set to " + (pick.value === "none" ? "None" : bx ? bx.name : pick.value) + " (picked by the player)" });
    fmGemsDraw(); if (typeof fmGemOverlaySend === "function") fmGemOverlaySend(true);
  });
  head.append(who, pick);
  page.append(head);
  if (!b) { fmGemsNoneInto(page, builds, pick); return; }
  if (fmGems.pick.stage !== "auto") { fmGems.pick.stage = "auto"; fmGemsSave(); }
  const styleRow = h("div", "gm-view");
  const styleBtns = h("div", "gm-viewrow");
  [["plain", "Plain"], ["game", "Game"]].forEach(([v, label]) => {
    const btn = h("button", "gm-act" + ((typeof fmGemStyle === "string" ? fmGemStyle : "game") === v ? " on" : ""), label);
    btn.type = "button";
    btn.addEventListener("click", () => { if (typeof fmGemStyleSet === "function") fmGemStyleSet(v); fmGemsDraw(); });
    styleBtns.append(btn);
  });
  styleRow.append(h("span", "gm-viewlab", "Overlay Style"), styleBtns);
  page.append(styleRow);
  const markRow = h("div", "gm-view"), markBtns = h("div", "gm-viewrow");
  [[true, "On"], [false, "Off"]].forEach(([v, label]) => {
    const btn = h("button", "gm-act" + (fmGemsMarksOn() === v ? " on" : ""), label);
    btn.type = "button";
    btn.addEventListener("click", () => { try { localStorage.setItem("fmGemsMarks", v ? "1" : "0"); } catch (e) {  } fmGemsMarksTell(); fmGemsDraw(); });
    markBtns.append(btn);
  });
  markRow.append(h("span", "gm-viewlab", "Marks on the Skills Window"), markBtns);
  page.append(markRow);
  const skills = (stage && stage.s.skills) || [];
  const here = skills.filter((k) => k.from <= L && L <= k.to), have = typeof fmGemStarters === "function" ? fmGemStarters(b, fmGemsStages(b), stage, L, here) : here;
  const hasOf = (k) => (typeof fmGemHas === "function" ? fmGemHas(k) : null);
  const listed = typeof fmGemRowList === "function" ? fmGemRowList({ have }).filter((r) => !r.extra) : have.map((k) => ({ k, has: hasOf(k) }));
  const rowsData = listed.map(({ k, has, socks }) => ({ k, has, circles: typeof fmGemRowCircles === "function" ? fmGemRowCircles(k, has, have, socks) : [] }));
  const nHave = rowsData.filter((r) => r.has === true).length, nSup = rowsData.reduce((x, r) => x + (r.k.supports || []).length, 0);
  const nSupHave = rowsData.reduce((x, r) => x + r.circles.filter((c) => c.st === "have").length, 0);
  const icon = (name, cls) => {
    const url = typeof fmIconUrl === "function" ? fmIconUrl(name) : "";
    if (url) { const im = document.createElement("img"); im.className = cls || "gm-ic"; im.src = url; im.alt = ""; return im; }
    const gem = h("span", "gm-gem"); gem.append(h("i")); return gem;
  };
  const card = h("div", "panel gm-panel gm-card");
  const chd = h("div", "gm-phead");
  const buildName = fmGemsBuildTitle(b);
  chd.append(h("span", "gm-title", "Your Skills"), h("span", "gm-note", [buildName, stage ? stage.label : "", "Level " + (level || "?")].filter(Boolean).join(" · ")));
  const counts = h("span", "gm-note gm-counts");
  counts.append(h("b", "", nHave + " of " + rowsData.length), document.createTextNode(" Skills · "), h("b", "", nSupHave + " of " + nSup), document.createTextNode(" Supports"));
  if (hasOf(have[0] || {}) !== null) chd.append(counts);
  card.append(chd);
  if (!rowsData.length) card.append(h("div", "gm-none", "No Skills Yet"));
  const tipFor = (name, goes, nowhere) => {
    const f = typeof fmGemFact === "function" ? fmGemFact(name) : null;
    const t = h("span", "gm-tip");
    t.append(h("b", "", name));
    if (goes) t.append(h("span", "", name + " goes in " + goes));
    else if (nowhere) t.append(h("span", "", "Not in this build"));
    else if (f && f.desc) t.append(h("span", "", f.desc));
    return t;
  };
  rowsData.forEach((r) => {
    const row = h("div", "gm-g");
    const top = h("div", "gm-top");
    if (r.has !== null) top.append(h("span", "gm-tag " + (r.has ? "h" : "n"), r.has ? "✓ Have" : "+ Need"));
    const ic = icon(fmGemsName(r.k));
    if (r.has === false) ic.classList.add("dim");
    top.append(ic, fmGemsSkillName(r.k, "gm-nm"));
    const wpn = typeof fmGemWeapon === "function" ? fmGemWeapon(r.k, { stage }) : "";
    if (wpn) top.append(h("span", "gm-from", "From " + wpn));
    row.append(top);
    const socks = h("div", "gm-socks" + (r.has === null ? "" : " tagged"));
    r.circles.filter((c) => c.st !== "notyet").forEach((c) => {
      const cls = { need: "n", have: "h", extra: "x", wrong: "w" }[c.st] || "";
      const so = h("span", "gm-so " + cls);
      if (c.name) {
        const url = typeof fmIconUrl === "function" ? fmIconUrl(c.name) : "";
        if (url) { const im = document.createElement("img"); im.src = url; im.alt = ""; so.append(im); }
        so.append(tipFor(c.name, c.goes, c.nowhere));
        const sl = h("span", "gm-sl");
        const word = { have: "Keep", need: "Add", wrong: r.circles.some((o) => o.st === "need") ? "Swap" : "Remove", extra: "Extra" }[c.st] || "";
        const lbw = h("span", "gm-lbw");
        lbw.append(h("span", "gm-lb " + cls, c.name));
        if (word) lbw.append(h("span", "gm-pill " + cls, word));
        sl.append(so, lbw);
        socks.append(sl);
      } else {
        if (c.st === "unknown") so.append(h("span", "gm-q", "?"));
        socks.append(so);
      }
    });
    row.append(socks);
    card.append(row);
  });
  page.append(card);
  const extra = typeof fmGemOv === "object" && fmGemOv.have ? fmGemOv.have.filter((n) => { const g = fmGemLetters(n); return !fmGemFromGear(n) && !have.some((k) => fmGemLetters(fmGemsName(k)) === g); }) : [];
  if (extra.length) {
    const nib = h("div", "panel gm-panel");
    const nh = h("div", "gm-phead");
    nh.append(h("span", "gm-title gm-muted", "Not In This Build"), h("span", "gm-note", "Fine to keep until you have the skills above"));
    const list2 = h("div", "gm-nib");
    extra.forEach((n) => { const s = h("span"); s.append(icon(n), document.createTextNode(n)); list2.append(s); });
    nib.append(nh, list2);
    page.append(nib);
  }
  const fold = h("div", "panel gm-panel gm-fold" + (fmGems.coming ? " open" : ""));
  const fh = h("div", "gm-fh");
  fh.append(h("span", "gm-ar", fmGems.coming ? "▾" : "▸"), h("span", "gm-ft", "What's Coming"), h("span", "gm-note", fmGems.coming ? "The skills and supports this build adds as you level" : "The skills and supports this build adds as you level. Click to open."));
  fh.addEventListener("click", () => { fmGems.coming = !fmGems.coming; post({ type: "g2log", text: "Skills page: What's Coming " + (fmGems.coming ? "opened" : "closed") }); fmGemsDraw(); });
  fold.append(fh);
  if (fmGems.coming) {
    const fb = h("div", "gm-fb");
    const sk = (n) => h("span", "gm-sk", n), sp = (n) => h("span", "gm-sp", n);
    const andList = (el, names, make) => names.forEach((n, i) => { if (i) el.append(document.createTextNode(i === names.length - 1 ? " and " : ", ")); el.append(make(n)); });
    const lvr = (label, lines) => { const r = h("div", "gm-lvr"); const w = h("span", "gm-w"); lines.forEach((ln, i) => { if (i) w.append(h("br")); w.append(...ln); }); r.append(h("span", "gm-l", label), w); fb.append(r); };
    const later = skills.filter((k) => k.from > L && k.from < 100).sort((x, y) => x.from - y.from);
    [...new Set(later.map((k) => k.from))].forEach((lv) => {
      lvr("Level " + lv, later.filter((k) => k.from === lv).map((k) => {
        const bits = [sk(fmGemsName(k))];
        if ((k.supports || []).length) { const w = document.createDocumentFragment(); w.append(document.createTextNode(", with ")); andList(w, k.supports, sp); bits.push(w); }
        return bits;
      }));
    });
    const next = list[list.indexOf(stage) + 1];
    if (next) {
      const lines = [];
      next.s.skills.forEach((k) => {
        const was = skills.find((x) => x.name === k.name);
        if (!was) { const ln = [sk(fmGemsName(k))]; if ((k.supports || []).length) { const w = document.createDocumentFragment(); w.append(document.createTextNode(", with ")); andList(w, k.supports, sp); ln.push(w); } lines.push(ln); return; }
        (k.supports || []).filter((s) => !(was.supports || []).includes(s)).forEach((s) => lines.push([sp(s), document.createTextNode(" goes in " + fmGemsName(k))]));
      });
      const gone = skills.filter((k) => k.to >= L && !next.s.skills.some((x) => x.name === k.name)).map(fmGemsName);
      if (gone.length) { const w = document.createDocumentFragment(); andList(w, gone, (n) => document.createTextNode(n)); lines.push([w, document.createTextNode(gone.length > 1 ? " leave the build" : " leaves the build")]); }
      if (lines.length) lvr(next.label, lines);
    }
    if (!fb.childNodes.length) fb.append(h("div", "gm-none", "Nothing more in this build"));
    fold.append(fb);
  }
  page.append(fold);
  if (!fmGemsLabelSaid) { fmGemsLabelSaid = true; post({ type: "g2log", text: "Skills page: round 4 drawn (" + rowsData.length + " rows, " + extra.length + " not in build)" }); }
}
function fmGemsSpread(track) {
  if (!track.isConnected || !track.offsetWidth) return;
  const place = (cls) => {
    const done = [];
    let most = 0;
    [...track.querySelectorAll(".gm-at." + cls)].map((g) => ({ g, r: g.getBoundingClientRect() })).sort((x, y) => x.r.left - y.r.left).forEach((x) => {
      let off = 0, moved = true;
      while (moved) {
        moved = false;
        for (const d of done) {
          const across = x.r.left < d.r.right + 10 && d.r.left < x.r.right + 10;
          const along = off < d.off + d.r.height + 4 && d.off < off + x.r.height + 4;
          if (across && along) { off = d.off + d.r.height + 6; moved = true; }
        }
      }
      x.off = off;
      if (off) x.g.style[cls === "up" ? "marginBottom" : "marginTop"] = off + "px";
      done.push(x);
      most = Math.max(most, off + x.r.height);
    });
    return most;
  };
  const up = place("up"), down = place("down");
  if (up) track.style.setProperty("--up", Math.round(up + 44) + "px");
  if (down) track.style.height = "calc(var(--up) + " + Math.round(Math.max(76, down + 40)) + "px)";
}
new MutationObserver(() => { if (typeof currentPage !== "undefined" && (currentPage === "gems" || currentPage === "zone")) fmGemsDraw(); }).observe(document.body, { attributes: true, attributeFilter: ["class"] });

(function addCharTag() {
  const top = document.querySelector("header.top");
  if (!top) return;
  const tag = h("div", "fm-char-tag fm-poe2-only hidden");
  tag.id = "fm-char-tag";
  const l1 = h("div", "fm-char-name"), l2 = h("div", "fm-char-sub");
  tag.append(l1, l2);
  top.append(tag);
  const st = { name: "", cls: "", level: 0, act: 0, sure: true, areaAct: 0 };
  const place = () => {
    if (tag.classList.contains("hidden")) return;
    const tb = top.getBoundingClientRect();
    const crumbs = top.querySelector(".crumbs"), chips = top.querySelector(".chips");
    let left = tb.left + 8;
    if (crumbs) for (const c of crumbs.children) { if (c === tag || !c.offsetWidth) continue; const r = c.getBoundingClientRect(); if (r.width) left = Math.max(left, r.right); }
    const right = chips && chips.offsetWidth ? chips.getBoundingClientRect().left : tb.right - 8;
    const gap = 24, room = Math.max(0, right - left - 2 * gap);
    tag.style.maxWidth = room + "px";
    const w = Math.min(tag.scrollWidth, room);
    let x = tb.left + tb.width / 2 - w / 2;
    x = Math.max(left + gap, Math.min(x, right - gap - w));
    tag.style.left = Math.round(x - tb.left) + "px";
  };
  const draw = () => {
    l1.textContent = ""; l2.textContent = "";
    if (!st.name && !st.level) { tag.classList.add("hidden"); return; }
    tag.classList.remove("hidden");
    tag.classList.toggle("checking", !st.sure);
    if (!st.sure) {
      l1.textContent = "Checking…";
      l2.append("Press ", h("kbd", "fm-char-key", "C"), " to Confirm");
    } else {
      let act = st.areaAct || st.act;
      if (!act && typeof fmGemsAct === "function") act = fmGemsAct();
      l1.textContent = st.name || "New Character";
      l2.textContent = [st.cls, st.level ? "Level " + st.level : "", act ? "Act " + act : ""].filter(Boolean).join("  ·  ");
    }
    tag.title = l1.textContent + (l2.textContent ? "\n" + l2.textContent : "");
    place();
  };
  window.addEventListener("resize", place);
  if (window.ResizeObserver) new ResizeObserver(place).observe(top);
  if (!(window.chrome && window.chrome.webview)) { window.fmCharTagTest = (m) => { Object.assign(st, m); draw(); }; return; }
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "fmchar2") {
      if (m.name !== st.name) st.areaAct = 0;
      Object.assign(st, { name: m.name || "", cls: m.cls || "", level: m.level || 0, act: m.act || 0, sure: m.sure !== false });
      draw();
    } else if (m.type === "area" && m.game === "poe2") {
      const a = /^(?:C_)?G(\d)_/.exec(String(m.area || ""));
      if (a) { st.areaAct = +a[1]; draw(); }
    }
  });
})();

const FM_STARTERS = [
  ["Warrior", "Boneshatter Titan Leveling", "Cptn Garbage", "https://maxroll.gg/poe2/build-guides/boneshatter-titan-leveling-guide"],
  ["Ranger", "Lightning Arrow Deadeye Leveling", "havoc616", "https://maxroll.gg/poe2/build-guides/lightning-arrow-deadeye-leveling-build-guide"],
  ["Witch", "Essence Drain Lich Leveling", "havoc616", "https://maxroll.gg/poe2/build-guides/essence-drain-lich-leveling-build-guide"],
  ["Sorceress", "Cold Snap Frostbolt Stormweaver Leveling", "Zen_M", "https://maxroll.gg/poe2/build-guides/cold-snap-frostbolt-stormweaver-leveling-guide"],
  ["Mercenary", "Grenade Mercenary Leveling", "ZiggyD", "https://maxroll.gg/poe2/build-guides/grenade-mercenary-leveling-guide"],
  ["Monk", "Storm Wave Monk Leveling", "havoc616", "https://maxroll.gg/poe2/build-guides/storm-wave-monk-leveling-build-guide"],
  ["Huntress", "Spear Huntress Leveling", "ZiggyD", "https://maxroll.gg/poe2/build-guides/spear-huntress-leveling-guide"],
  ["Druid", "Shapeshift Druid Leveling", "ZiggyD", "https://maxroll.gg/poe2/build-guides/the-shapeshift-druid-leveling-guide"],
].map(([cls, name, author, url]) => ({ cls, name, author, url }));
const FM_STARTER_HOW = [
  "On the guide, click Export to Build Planner (or Subscribe). In the game, open the Passive Tree and pick it from the Build Planner list.",
  "Or save the .build file to Documents\\My Games\\Path of Exile 2\\BuildPlanner",
  "First Mate finds it by itself. Pick it above.",
];
const FM_MORE_BUILDS = [
  { name: "Maxroll", url: "https://maxroll.gg/poe2/build-guides" },
  { name: "Mobalytics", url: "https://mobalytics.gg/poe-2/builds" },
  { name: "poe.ninja", url: "https://poe.ninja/poe2/builds" },
];
function fmGemsClassNow() { const c = typeof fmChar2 === "object" && fmChar2 && fmChar2.cls; return fmGemsBase(c || fmGems.cls || ""); }
let fmGemsOffered = {};
try { fmGemsOffered = JSON.parse(localStorage.getItem("fmGemsStarterOffered") || "{}") || {}; } catch (e) {  }
function fmGemsOfferDone(who) { fmGemsOffered[who] = 1; try { localStorage.setItem("fmGemsStarterOffered", JSON.stringify(fmGemsOffered)); } catch (e) {  } }
function fmGemsStarterRow(x, rec) {
  const row = h("div", "gm-starter" + (rec ? " rec" : ""));
  const t = h("div", "gm-starter-t");
  t.append(h("b", "", x.name), h("span", "gm-starter-by", x.cls + " · By " + x.author + " (Maxroll)"));
  const open = h("button", "gm-act gm-starter-open", "Open Guide");
  open.type = "button";
  open.addEventListener("click", () => { post({ type: "fmatlasopen", url: x.url }); post({ type: "g2log", text: "Skills page: opened the starter guide " + x.name + " by " + x.author }); });
  row.append(t, open);
  return row;
}
function fmGemsUse(key) {
  fmGems.pick = { build: key, stage: "auto" }; fmGemsSave(); fmGems.view = "";
  post({ type: "fmplannerpick", build: key }); post({ type: "g2log", text: "Skills page: " + (fmGemsWho() || "the character") + " uses our starter build " + key.slice(8) + " (picked by the player)" });
  fmGemsDraw(); if (typeof fmGemOverlaySend === "function") fmGemOverlaySend(true);
}
function fmGemsOwnRow(x, who) {
  const row = h("div", "gm-starter rec"), t = h("div", "gm-starter-t"), use = h("button", "gm-act gm-starter-open", "Use It");
  t.append(h("b", "", fmGemsBuildTitle(x)), h("span", "gm-starter-by", x.ascendancy + " · First Mate")); use.type = "button";
  use.addEventListener("click", () => { if (who) fmGemsOfferDone(who); fmGemsUse(x.key); });
  row.append(t, use);
  return row;
}
function fmGemsNoneInto(page, builds, pick) {
  const mine = builds.find((x) => fmStarter(x) && x.ascendancy === fmGemsClassNow());
  const who = fmGemsWho(), cls = fmGemsClassNow(), lv = fmGemsLevel();
  const box = h("div", "panel gm-empty gm-none");
  const rec = FM_STARTERS.find((x) => x.cls === cls);
  if (who && lv === 1 && rec && !fmGemsOffered[who] && fmGems.view !== "get") {
    const o = h("div", "gm-offer");
    o.append(h("b", "", "New " + cls + "? A Build to Start With"));
    if (mine) o.append(fmGemsOwnRow(mine, who));
    o.append(fmGemsStarterRow(rec, true));
    const row = h("div", "gm-twin");
    const other = h("button", "gm-act", "Pick Another"), no = h("button", "gm-act", "No Thanks");
    other.type = no.type = "button";
    other.addEventListener("click", () => { fmGemsOfferDone(who); fmGems.view = "get"; post({ type: "g2log", text: "Skills page: new character " + who + ": Pick Another" }); fmGemsDraw(); });
    no.addEventListener("click", () => { fmGemsOfferDone(who); post({ type: "g2log", text: "Skills page: new character " + who + ": No Thanks" }); fmGemsDraw(); });
    row.append(other, no);
    o.append(row);
    box.append(o);
    if (fmGems.offerSaid !== who) { fmGems.offerSaid = who; post({ type: "g2log", text: "Skills page: offered " + rec.name + " to the new " + cls + " " + who + " (never picked for it)" }); }
    page.append(box);
    return;
  }
  box.append(h("b", "", "No Build Selected"));
  const row = h("div", "gm-twin");
  const pb = h("button", "gm-act" + (fmGems.view === "pick" ? " on" : ""), "Pick A Build"), gb = h("button", "gm-act" + (fmGems.view === "get" ? " on" : ""), "Get A Build");
  pb.type = gb.type = "button";
  pb.addEventListener("click", () => { fmGems.view = "pick"; fmGemsDraw(); if (pick) { pick.focus(); try { pick.showPicker(); } catch (e) {  } } });
  gb.addEventListener("click", () => { fmGems.view = "get"; fmGemsDraw(); });
  row.append(pb, gb);
  box.append(row);
  if (fmGems.view === "pick") {
    box.append(h("div", "gm-note", builds.length ? "Pick it in the list above" : "No Build Planner builds on this PC yet: Get A Build shows how to add one"));
  } else if (fmGems.view === "get") {
    const list = FM_STARTERS.slice().sort((a, b2) => (a.cls === cls ? -1 : b2.cls === cls ? 1 : 0));
    if (mine) box.append(fmGemsOwnRow(mine, ""));
    list.forEach((x) => box.append(fmGemsStarterRow(x, x.cls === cls)));
    box.append(h("b", "gm-sub", "More Builds"));
    const more = h("div", "gm-twin gm-more");
    FM_MORE_BUILDS.forEach((x) => {
      const b = h("button", "gm-act", x.name);
      b.type = "button";
      b.addEventListener("click", () => { post({ type: "fmatlasopen", url: x.url }); post({ type: "g2log", text: "Skills page: opened More Builds on " + x.name }); });
      more.append(b);
    });
    box.append(more);
    box.append(h("b", "gm-sub", "How to Load It"));
    FM_STARTER_HOW.forEach((t) => box.append(h("div", "gm-note", t)));
  }
  page.append(box);
}

function fmGemsMarksOn() { try { return localStorage.getItem("fmGemsMarks") !== "0"; } catch (e) { return true; } }
function fmGemsMarksTell() { post({ type: "g3marks", on: fmGemsMarksOn() }); }
fmGemsMarksTell();

var fmGemView = { look: "next", cmp: true };
try { Object.assign(fmGemView, JSON.parse(localStorage.getItem("fmGemView") || "{}")); } catch (e) {  }
const fmGemOv = { win: "", tip: "", have: null, haveAt: 0, spirit: null, attr: null, facts: null, last: "", chipLast: "", chipSeen: {}, chipGone: (() => { try { return JSON.parse(localStorage.getItem("fmGemChipGone") || "{}") || {}; } catch (e) { return {}; } })() };
const fmGemAttrKey = () => "fmGemAttr:" + ((typeof fmChar2 === "object" && fmChar2 && fmChar2.name) || "");
function fmGemAttrLoad() { try { fmGemOv.attr = JSON.parse(localStorage.getItem(fmGemAttrKey()) || "null"); } catch (e) { fmGemOv.attr = null; } }
fmGemAttrLoad();
function fmGemViewSet(k, v) {
  if (fmGemView[k] === v) return;
  fmGemView[k] = v;
  try { localStorage.setItem("fmGemView", JSON.stringify(fmGemView)); } catch (e) {  }
  post({ type: "g2log", text: "Skills overlay: " + (k === "look" ? "look ahead " + v : v ? "compare on" : "compare off") });
  fmGemOverlaySend(true);
  if (typeof fmGemsDraw === "function") fmGemsDraw();
}
const FM_GEM_LOOK = [["next", "Next Change"], ["five", "Next 5 Levels"], ["act", "Rest Of Act"]];
const FM_GEM_CMP = [[false, "Plan Only"], [true, "Compare"]];
const fmGemLetters = (s) => String(s || "").toLowerCase().replace(/[^a-z]/g, "");
function fmGemKind(name) { const f = fmGemFact(name); return (f && f.spirit) || (typeof G2B_SPIRIT !== "undefined" && G2B_SPIRIT.has(String(name || ""))) ? "Spirit Gem" : f && f.sup ? "Support Gem" : "Skill Gem"; }
function fmGemFact(name) { const f = fmGemOv.facts; return (f && f[String(name || "").replace(" (ascendancy skill)", "")]) || null; }
function fmGemNeed(k, L) {
  const f = fmGemFact(k.name), out = {};
  if (f && f.req && !f.sup) {
    let row = null;
    f.req.rows.forEach((r) => { if (r[0] <= L) row = r; });
    if (!row) row = f.req.rows[0];
    if (row) f.req.cols.forEach((c, i) => { if (row[i + 1]) out[c] = row[i + 1]; });
  }
  (k.supports || []).forEach((s) => { const sf = fmGemFact(s); if (sf && sf.sup) Object.keys(sf.sup).forEach((a) => { out[a] = (out[a] || 0) + sf.sup[a]; }); });
  return out;
}
const FM_ATTR = { str: "Str", dex: "Dex", int: "Int" };
function fmGemNeedText(k, L) {
  const need = fmGemNeed(k, L), a = fmGemOv.attr, parts = [];
  let short = false;
  Object.keys(need).forEach((at) => {
    if (a && typeof a[at] === "number") { if (a[at] < need[at]) { short = true; parts.push("Needs " + need[at] + " " + FM_ATTR[at] + ": you have " + a[at]); } }
    else parts.push("Needs " + need[at] + " " + FM_ATTR[at]);
  });
  return { text: parts.join(", "), short };
}
function fmGemAhead(skills, L, stage) {
  const later = skills.filter((k) => k.from > L && k.from < 100).sort((x, y) => x.from - y.from);
  if (fmGemView.look === "next") { const n = later.length ? later[0].from : 0; return later.filter((k) => k.from === n); }
  if (fmGemView.look === "five") return later.filter((k) => k.from <= L + 5);
  return later.filter((k) => !stage || k.from <= stage.to);
}
function fmGemHas(k) {
  if (!fmGemOv.have) return null;
  const want = fmGemLetters(fmGemsName(k));
  return fmGemOv.have.some((n) => fmGemLetters(n) === want);
}
function fmGemStageAt(list, stage) { return stage ? list.findIndex((x) => x.s === stage.s) : -1; }
function fmGemStarters(b, list, stage, L, have) {
  const i = fmGemStageAt(list, stage), next = i >= 0 ? list[i + 1] : null, prev = i > 0 ? list[i - 1] : null;
  if (!b || !next) return have;
  const id = (k) => fmGemLetters(fmGemsName(k)), inStage = (x, k) => !!x && (x.s.skills || []).some((o) => id(o) === id(k));
  const stays = have.filter((k) => k.from > 1 && inStage(next, k) && !inStage(prev, k));
  if (!stays.length) return have;
  const key = fmGemsWho() + "|" + b.key;
  let all = {};
  try { all = JSON.parse(localStorage.getItem("fmStartersGone") || "{}") || {}; } catch (e) { all = {}; }
  const gone = all[key] || [];
  return have.filter((k) => {
    if (inStage(next, k) || fmGemHas(k) === true) return true;
    const by = stays.filter((s) => s.from > k.from);
    if (!by.length) return true;
    if (gone.includes(id(k))) return false;
    const got = fmGemOv.order && fmGemsWho() ? by.find((s) => fmGemHas(s) === true) : null;
    if (!got) return true;
    gone.push(id(k)); all[key] = gone;
    try { localStorage.setItem("fmStartersGone", JSON.stringify(all)); } catch (e) {  }
    post({ type: "g2log", text: "Skills: " + fmGemsName(k) + " no longer asked for (a starter skill, not socketed; he has " + fmGemsName(got) + " and the next part doesn't use it)" });
    return false;
  });
}
function fmGemGone(name) {
  const now = fmGemNow(), want = fmGemLetters(fmGemsName({ name }));
  const is = (k) => fmGemLetters(fmGemsName(k)) === want;
  return !!now && now.skills.some((k) => is(k) && k.from <= now.L && now.L <= k.to) && !now.have.some(is);
}
function fmGemNow() {
  const { b } = fmGemsBuild();
  if (!b) return null;
  const list = fmGemsStages(b), stage = fmGemsStage(b, list);
  const L = fmGemsLevel() || 1;
  const skills = (stage && stage.s.skills) || [];
  return { b, stage, L, skills, have: fmGemStarters(b, list, stage, L, skills.filter((k) => k.from <= L && L <= k.to)), ahead: fmGemAhead(skills, L, stage) };
}
function fmGemSteps(now) {
  const out = [];
  const lastLv = Math.max(0, ...now.have.map((k) => k.from).filter((n) => n <= now.L && n < 100));
  now.have.forEach((k) => {
    const has = fmGemHas(k);
    const todo = fmGemView.cmp && has !== null ? !has : k.from === lastLv && lastLv > 1;
    if (!todo) return;
    const nm = { t: fmGemsName(k), c: fmGemsCol(k.colour) };
    const wpn = fmGemWeapon(k, now);
    if (wpn) {
      const an = /^[AEIOU]/i.test(wpn) ? "an " : "a ";
      out.push({ k, text: "Equip " + an + wpn + " (gives " + nm.t + ")", parts: [{ t: "Equip " + an }, { t: wpn, c: G2F.now }, { t: " (gives " }, nm, { t: ")" }] });
    } else { const u = " into an Uncut " + fmGemKind(k.name); out.push({ k, text: "Engrave " + nm.t + u, parts: [{ t: "Engrave " }, nm, { t: u }] }); }
    (k.supports || []).forEach((s, i) => out.push({ k, text: "Add " + s + " to " + nm.t + "'s empty socket",
      parts: [{ t: "Add " }, { t: s, c: FM_GEM_COL[String((k.supportColours || [])[i] || "").split("+")[0]] || G2F.text }, { t: " to " + nm.t + "'s empty socket" }] }));
  });
  return out.slice(0, 5);
}
const fmGemWeaponSaid = new Set();
function fmGemWeapon(k, now) {
  const f = fmGemFact(k.name);
  if (!f || !f.weapon || !f.weapon.length) return "";
  const gear = JSON.stringify((now && now.stage && now.stage.s && now.stage.s.gear) || []);
  const base = f.weapon.find((b) => gear.indexOf(b) >= 0) || f.weapon[0];
  if (!fmGemWeaponSaid.has(k.name)) { fmGemWeaponSaid.add(k.name); post({ type: "g2log", text: "Skills overlay: " + fmGemsName(k) + " comes from a weapon (" + base + "): Equip, not Engrave" }); }
  return base;
}
function fmGemSpirit(now) {
  const sp = fmGemOv.spirit;
  if (!sp || !sp.total) return null;
  const free = Math.max(0, sp.total - sp.used);
  const want = now.have.concat(now.ahead).filter((k) => { const f = fmGemFact(k.name); return f && f.spirit && fmGemHas(k) !== true; });
  if (!want.length) return { text: "Spirit " + sp.used + "/" + sp.total, short: "", cost: 0, warn: false };
  const k = want[0], cost = fmGemFact(k.name).spirit;
  return cost <= free ? { text: "Spirit " + sp.used + "/" + sp.total + ": room for " + fmGemsName(k), short: "Room for " + fmGemsName(k), cost, warn: false }
    : { text: fmGemsName(k) + " needs " + cost + " Spirit: " + free + " free", short: fmGemsName(k) + " needs " + cost + ": " + free + " free", cost, warn: true };
}

const fmGemInitials = (n) => { const w = String(n).replace(/[^A-Za-z' ]/g, " ").split(/\s+/).filter((x) => x && !/^(of|the|and)$/i.test(x)); return (w.length > 1 ? w[0][0] + w[1][0] : (w[0] || "?").slice(0, 2)).toUpperCase(); };
function fmGemAttrLine(now) {
  const a = fmGemOv.attr;
  const list = now.have.filter((k) => fmGemHas(k) !== true).concat(now.have);
  for (const k of list) {
    const need = fmGemNeed(k, now.L);
    for (const at of Object.keys(need)) {
      if (a && typeof a[at] === "number") {
        if (a[at] < need[at]) return { text: fmGemsName(k) + " needs " + need[at] + " " + FM_ATTR[at] + ". You have " + a[at] + " " + FM_ATTR[at] + ": " + (need[at] - a[at]) + " short", warn: true };
      }
    }
  }
  if (!a) {
    const k = now.have.find((x) => x.from === now.L) || null;
    if (k) { const need = fmGemNeed(k, now.L), at = Object.keys(need)[0]; if (at) return { text: fmGemsName(k) + " needs " + need[at] + " " + FM_ATTR[at], warn: false }; }
  }
  return null;
}
var fmGemStyle = (() => { try { return localStorage.getItem("fmGemStyle") || "game"; } catch (e) { return "game"; } })();
function fmGemStyleSet(v) {
  if (v === fmGemStyle) return;
  fmGemStyle = v;
  try { localStorage.setItem("fmGemStyle", v); } catch (e) {  }
  post({ type: "g2log", text: "Skills overlay: style " + (v === "game" ? "Game" : "Plain") });
  fmGemOverlaySend(true);
  if (typeof fmGemsDraw === "function") fmGemsDraw();
}
const fmIcon = { idx: null, img: {}, asked: false, base: ((typeof location === "object" && location.origin && location.origin !== "null") ? location.origin : "https://labmate.app") + "/extra/icons/" };
function fmIconLoad() {
  if (fmIcon.asked) return;
  fmIcon.asked = true;
  fetch(fmIcon.base + "index.json").then((r) => r.json()).then((j) => {
    fmIcon.idx = j.icons || {};
    post({ type: "g2log", text: "Skills overlay: " + Object.keys(fmIcon.idx).length + " skill and support icons known" });
    fmGemOverlaySend(true);
    if (typeof fmGemsDraw === "function") fmGemsDraw();
  }).catch(() => { fmIcon.idx = {}; post({ type: "g2log", text: "Skills overlay: no icon list, icons left out" }); });
}
function fmIconFile(name) {
  const i = fmIcon.idx;
  if (!i) { fmIconLoad(); return ""; }
  const n = String(name || "").replace(" (ascendancy skill)", "").trim();
  return i[n] || i[n.replace(/\s+(I|II|III|IV|V)$/, "")] || i[n + " I"] || "";
}
function fmIconUrl(name) { const f = fmIconFile(name); return f ? fmIcon.base + f : ""; }
function fmIconImg(name) {
  const f = fmIconFile(name);
  if (!f) return null;
  let im = fmIcon.img[f];
  if (!im) { im = new Image(); im.onload = () => fmGemOverlaySend(true); im.src = fmIcon.base + f; fmIcon.img[f] = im; }
  return im.complete && im.naturalWidth ? im : null;
}
const fmSupKey = (n) => fmGemLetters(String(n || "").replace(/\s+(I|II|III|IV|V)$/, ""));
function fmGemSockets(k) {
  const s = fmGemOv.sockets;
  if (!s) return null;
  const want = fmGemLetters(fmGemsName(k));
  const key = Object.keys(s).find((n) => fmGemLetters(n) === want);
  return key ? s[key] : null;
}
function fmGemMissing(plan, read) {
  const left = plan.filter((p) => !read.some((s) => fmSupKey(s) === fmSupKey(p)));
  read.slice(0, 5).forEach((s, j) => {
    if (s !== "unknown" || !left.length) return;
    const i = left.indexOf(plan[j]);
    left.splice(i < 0 ? 0 : i, 1);
  });
  return left;
}
function fmGemRowCircles(k, has, all, socks, extraRow) {
  const plan = (k.supports || []).slice(0, 5);
  const read = has === true ? socks || fmGemSockets(k) : null;
  const out = [];
  if (read) {
    const left = fmGemMissing(plan, read);
    read.slice(0, 5).forEach((s) => {
      if (s === "locked") out.push({ st: "notyet" });
      else if (s === "empty") { const p = left.shift(); out.push(p ? { st: "need", name: p } : { st: "open" }); }
      else if (s === "unknown") out.push({ st: "unknown" });
      else if (plan.some((p) => fmSupKey(p) === fmSupKey(s))) out.push({ st: "have", name: s });
      else {
        const home = (all || []).find((o) => o !== k && (o.supports || []).some((p) => fmSupKey(p) === fmSupKey(s)));
        out.push(extraRow ? { st: "extra", name: s } : { st: "wrong", name: s, goes: home ? fmGemsName(home) : "", nowhere: !home });
      }
    });
  } else {
    plan.forEach((p) => out.push({ st: "need", name: p }));
    while (out.length < 2) out.push({ st: "open" });
  }
  while (out.length < 5) out.push({ st: "notyet" });
  return out.slice(0, 5);
}
const FM_ROWS = {
  plain: { font: "'Segoe UI', system-ui, sans-serif", name: (s) => "700 " + s + "px 'Segoe UI', system-ui, sans-serif", nameSize: 18 },
  game: { font: "'Palatino Linotype','Book Antiqua',Georgia,serif", name: (s) => "small-caps 400 " + s + "px 'Palatino Linotype','Book Antiqua',Georgia,serif", nameSize: 20 },
};
const FM_RING = { need: "#F5C542", have: "#46D26E", wrong: "#E5484D", extra: { plain: "#8a8170", game: "#9a917f" } };
function fmGemFromGear(n) { const f = fmGemFact(n); return !!f && !f.uncut && !f.sup; }
function fmGemRowList(now) {
  const plan = now.have;
  if (!fmGemOv.order) return plan.map((k) => ({ k, has: fmGemHas(k) }));
  const out = [];
  fmGemOv.order.forEach((n, i) => {
    const k = plan.find((p) => fmGemLetters(fmGemsName(p)) === fmGemLetters(n) && !out.some((r) => r.k === p));
    const socks = fmGemOv.rowSocks ? fmGemOv.rowSocks[i] : undefined;
    if (!k && fmGemFromGear(n)) return;
    out.push(k ? { k, has: true, socks } : { k: { name: n, supports: [] }, has: true, extra: true, socks });
  });
  plan.forEach((k) => { if (!out.some((r) => r.k === k)) out.push({ k, has: false }); });
  return out;
}
function fmGemRowsSend(now) {
  const st = fmGemStyle === "plain" ? "plain" : "game", S = FM_ROWS[st], game = st === "game";
  const cutWin = fmGemOv.win === "gemcutting", R = cutWin && fmGemOv.cutRoom > 0 ? fmGemOv.cutRoom : Infinity, cut = false;
  let H = 1142, HEAD = cut ? 56 : 208;
  const F = game ? 9 : 0;
  const c0 = document.createElement("canvas"), g = c0.getContext("2d");
  const fit = (t, w) => { if (g.measureText(t).width <= w) return t; let s = t; while (s.length > 3 && g.measureText(s + "…").width > w) s = s.slice(0, -1); return s + "…"; };
  g.font = S.name(S.nameSize);
  const allNames = [].concat(...fmGemsStages(now.b).map((x) => (x.s.skills || []).map(fmGemsName)), fmGemOv.order || []);
  const widest = (font) => { g.font = font; return Math.max(...allNames.map((n) => g.measureText(n).width)); };
  const nameW0 = Math.ceil(Math.max(120, widest(FM_ROWS.plain.name(FM_ROWS.plain.nameSize)), widest(FM_ROWS.game.name(FM_ROWS.game.nameSize)))) + 6;
  const PAD = 16, GAP = 12;
  const STRIP = 0, SG = 8;
  let IC = 40, C = 50, CG = 8, nameW = nameW0, look = "full";
  const wide = () => PAD + STRIP + SG + (IC ? IC + GAP : 0) + nameW + 14 + 5 * C + 4 * CG + PAD;
  if (cutWin && wide() > R) { IC = 0; look = "slim, no icons"; }
  if (cutWin && wide() > R) { nameW = Math.max(110, nameW - (wide() - R)); look = "slim, names cut"; }
  if (cutWin && wide() > R) { C = 40; CG = 4; look = "slimmest, small sockets"; }
  if (cutWin && wide() > R) { nameW = Math.max(90, nameW - (wide() - R)); look = "slimmest, small sockets, names cut"; }
  const xIcon = PAD + STRIP + SG, xName = xIcon + (IC ? IC + GAP : 0), xC = xName + nameW + 14;
  const full = Math.max(600, xC + 5 * C + 4 * CG + PAD), W = cutWin && full > R ? Math.max(wide(), Math.floor(R)) : full;
  const TIPW = 430;
  let list = fmGemRowList(now).slice(0, 9), ys = null;
  if (cut) {
    const names = (fmGemOv.cut && fmGemOv.cut.names) || [], at = (fmGemOv.cut && fmGemOv.cut.ys) || [];
    const all = fmGemRowList(now), used = new Set(), out = [];
    ys = [];
    names.forEach((n, i) => {
      const j = all.findIndex((r, x) => !used.has(x) && fmGemLetters(fmGemsName(r.k)) === fmGemLetters(n));
      if (j >= 0) { used.add(j); out.push(all[j].has === false ? { ...all[j], has: true } : all[j]); }
      ys.push(at[i]);
    });
    all.forEach((r, x) => { if (!used.has(x)) { out.push(r); ys.push(ys.length ? ys[ys.length - 1] + 72 : 88 + 72 * ys.length); } });
    list = out.slice(0, 14); ys = ys.slice(0, 14);
    H = Math.max(420, (ys.length ? ys[ys.length - 1] : 88) + 36 + 64);
  }
  const uiTip = fmGemOv.uiTip, tipSize = !cut && !!fmGemOv.uiCover && !fmGemTipSizeOff();
  const TSH = tipSize ? 70 : 0;
  c0.width = W + TIPW + 40; c0.height = H + TSH;
  const rows = list.map((r) => ({ ...r, circles: fmGemRowCircles(r.k, r.has, now.have, r.socks, r.extra), drop: r.extra ? fmGemDrop(now, fmGemsName(r.k)) : null }));
  const planRows = rows.filter((r) => !r.extra);
  g.font = S.name(S.nameSize);
  const longest = Math.min(nameW, Math.ceil(Math.max(60, ...rows.map((r) => g.measureText(fmGemsName(r.k)).width))));
  const boxW = Math.min((IC ? IC + GAP : 0) + longest + 12 + 6, xC - 10 - (xIcon - 6));
  const nHave = planRows.filter((r) => r.has === true).length, nSup = planRows.reduce((a, r) => a + (r.k.supports || []).length, 0);
  const nSupHave = planRows.reduce((a, r) => a + r.circles.filter((c) => c.st === "have").length, 0);
  const tips = [], copies = [];
  const ringCol = (s) => (s === "extra" ? FM_RING.extra[st] : FM_RING[s]);
  if (game) {
    const bg = g.createLinearGradient(0, 0, 0, H); bg.addColorStop(0, "#1b1915"); bg.addColorStop(1, "#121110");
    g.fillStyle = bg; g.fillRect(0, 0, W, H);
    const hg = g.createRadialGradient(W / 2, 0, 0, W / 2, 0, W * 0.7); hg.addColorStop(0, "#2c271f"); hg.addColorStop(1, "#16140f");
    g.fillStyle = hg; g.fillRect(F, F, W - 2 * F, HEAD - F);
    g.fillStyle = "#6b5634"; g.fillRect(F, HEAD - 3, W - 2 * F, 1); g.fillRect(F, HEAD - 1, W - 2 * F, 1);
    [[0, 3, "#0a0908"], [3, 2, "#5a4a30"], [5, 3, "#1a1712"], [8, 1, "#7a6440"]].forEach(([at, lw, col]) => { g.strokeStyle = col; g.lineWidth = lw; g.strokeRect(at + lw / 2, at + lw / 2, W - 2 * at - lw, H - 2 * at - lw); });
  } else {
    g.fillStyle = "#120E0A"; g.fillRect(0, 0, W, H);
    g.fillStyle = "#1a140d"; g.fillRect(0, 0, W, HEAD - 1);
    g.fillStyle = "rgba(196,160,96,0.35)"; g.fillRect(0, HEAD - 1, W, 1);
    g.fillStyle = "rgba(196,160,96,0.55)"; g.fillRect(0, 0, 2, H); g.fillRect(W - 2, 0, 2, H); g.fillRect(0, H - 2, W, 2); g.fillRect(0, 0, W, 2);
  }
  const build = typeof fmGemsBuildTitle === "function" ? fmGemsBuildTitle(now.b) : now.b.name.replace(/\s*\(Test\)$/, "").replace(/^\s*\[[^\]]*\]\s*/, "");
  const actNow = typeof fmGemsAct === "function" ? fmGemsAct() : 0;
  const actLine = [actNow ? "Act " + actNow : "", "Level " + now.L].filter(Boolean).join(" · ");
  const upA = fmGemUpgradeAdvice(now, fmGemRowList(now)) || {};
  let upLine = cutWin ? upA.line || "" : "";
  if (upLine) { g.font = "700 18px " + S.font; upLine = fit(upLine, W - 40); }
  const counts = upLine ? [[upLine, 1]] : [["You Have ", 0], [nHave + " of " + planRows.length, 1], [" Skills · ", 0], [nSupHave + " of " + nSup, 1], [" Supports", 0]];
  const key = [["You Have It", FM_RING.have], ["Get It", FM_RING.need], ["Wrong Skill", FM_RING.wrong], ["Not In Build", FM_RING.extra[st]]];
  const rich = (parts, x, y, size, centre, dim, bright, fam) => {
    const font = (b) => (b ? "700 " : "400 ") + size + "px " + fam;
    let w = 0; parts.forEach(([t, b]) => { g.font = font(b); w += g.measureText(t).width; });
    let xx = centre ? x - w / 2 : x;
    parts.forEach(([t, b]) => { g.font = font(b); g.fillStyle = b ? bright : dim; g.fillText(t, xx, y); xx += g.measureText(t).width; });
  };
  const keyRow = (x, y, size, centre) => {
    g.font = "400 " + size + "px " + (game ? S.font : FM_ROWS.plain.font);
    const parts = key.map(([t]) => 16 + 7 + g.measureText(t).width);
    const total = parts.reduce((a, b) => a + b, 0) + 18 * (parts.length - 1);
    let xx = centre ? x - total / 2 : x;
    key.forEach(([t, col], i) => {
      g2rr(g, xx + 1, y - size * 0.33 - 7, 14, 14, 3, null, col, 2.5);
      g.fillStyle = game ? "#a9997a" : "#A8997F"; g.fillText(t, xx + 23, y); xx += parts[i] + 18;
    });
  };
  let close;
  if (cut) {
    g.font = "800 22px " + S.font; g.fillStyle = "#E8B84A";
    let xx = PAD + 4; "SKILLS".split("").forEach((ch) => { g.fillText(ch, xx, 36); xx += g.measureText(ch).width + 22 * 0.16; });
    const cx = W - PAD - 12, cy = 28, room = cx - 18 - xx - 14;
    const longC = counts, shortC = [[nHave + "/" + planRows.length, 1], [" Skills · ", 0], [nSupHave + "/" + nSup, 1], [" Supports", 0]], tinyC = [[nHave + "/" + planRows.length, 1], [" · ", 0], [nSupHave + "/" + nSup, 1]];
    const widthOf = (parts) => parts.reduce((a, [t, b]) => { g.font = (b ? "700 " : "400 ") + "15px " + S.font; return a + g.measureText(t).width; }, 0);
    const pick = [longC, shortC, tinyC].find((c) => widthOf(c) <= room) || tinyC;
    rich(pick, xx + 14, 34, 15, false, game ? "#a9997a" : "#A8997F", game ? "#e4d4ae" : "#F1E7D6", S.font);
    g.strokeStyle = "#cdbb93"; g.lineWidth = 2; g.lineCap = "round"; g.beginPath(); g.moveTo(cx - 7, cy - 7); g.lineTo(cx + 7, cy + 7); g.moveTo(cx + 7, cy - 7); g.lineTo(cx - 7, cy + 7); g.stroke();
    close = [cx - 14, cy - 14, 28, 28];
    g.font = "400 13px " + (game ? S.font : FM_ROWS.plain.font);
    const ky0 = H - 40;
    let kx = PAD + 4, ky = ky0 + 14;
    key.forEach(([t, col]) => {
      const kw = 14 + 6 + g.measureText(t).width;
      if (kx + kw > W - PAD && kx > PAD + 4) { kx = PAD + 4; ky += 20; }
      g2rr(g, kx + 1, ky - 10, 12, 12, 3, null, col, 2);
      g.fillStyle = game ? "#a9997a" : "#A8997F"; g.fillText(t, kx + 20, ky); kx += kw + 14;
    });
  } else if (game) {
    g.font = "small-caps 400 34px " + S.font; const pw = g.measureText("Skills").width + 92, px = W / 2 - pw / 2;
    const pg = g.createLinearGradient(0, 10, 0, 60); pg.addColorStop(0, "#f3e2a8"); pg.addColorStop(0.55, "#c9a45a"); pg.addColorStop(1, "#a8823c");
    g2rr(g, px, 10, pw, 50, 4, pg, "#6b5228", 2);
    g.fillStyle = "#2a1d0c"; g.textAlign = "center"; g.fillText("Skills", W / 2, 47);
    g.font = "small-caps 400 24px " + S.font; g.fillStyle = "#d6c39a"; g.fillText(fit(build, W - 120), W / 2, 86);
    g.font = "400 17px " + S.font; g.fillStyle = "#a9997a"; g.fillText(actLine, W / 2, 118);
    g.textAlign = "left";
    rich(counts, W / 2, 150, 17, true, "#a9997a", "#e4d4ae", S.font);
    keyRow(W / 2, 184, 14, true);
    const cx = W - F - 34, cy = 36;
    const rg = g.createRadialGradient(cx - 4, cy - 4, 2, cx, cy, 15); rg.addColorStop(0, "#d9573e"); rg.addColorStop(1, "#7a1d10");
    g.beginPath(); g.arc(cx, cy, 15, 0, 7); g.fillStyle = rg; g.fill(); g.strokeStyle = "#c9a45a"; g.lineWidth = 2; g.stroke();
    g.strokeStyle = "#f3e2a8"; g.lineWidth = 2; g.lineCap = "round"; g.beginPath(); g.moveTo(cx - 5, cy - 5); g.lineTo(cx + 5, cy + 5); g.moveTo(cx + 5, cy - 5); g.lineTo(cx - 5, cy + 5); g.stroke();
    close = [cx - 17, cy - 17, 34, 34];
  } else {
    const L = 26;
    g.font = "800 26px " + S.font; g.fillStyle = "#E8B84A";
    let xx = L; "SKILLS".split("").forEach((ch) => { g.fillText(ch, xx, 44); xx += g.measureText(ch).width + 26 * 0.16; });
    g.font = "700 24px " + S.font; g.fillStyle = "#F1E7D6"; g.fillText(fit(build, W - L - 70), L, 86);
    g.font = "400 18px " + S.font; g.fillStyle = "#A8997F"; g.fillText(actLine, L, 118);
    rich(counts, L, 150, 18, false, "#A8997F", "#F1E7D6", S.font);
    keyRow(L, 184, 15, false);
    const cx = W - 34, cy = 38;
    g.strokeStyle = "#cdbb93"; g.lineWidth = 2; g.lineCap = "round"; g.beginPath(); g.moveTo(cx - 9, cy - 9); g.lineTo(cx + 9, cy + 9); g.moveTo(cx + 9, cy - 9); g.lineTo(cx - 9, cy + 9); g.stroke();
    close = [cx - 16, cy - 16, 32, 32];
  }
  const top0 = HEAD, bottom = H;
  const gapR = 0, rh = cut ? 62 : (bottom - top0 - gapR * 8) / 9;
  const circle = (cx, cy, c, at) => {
    const r = C / 2;
    g.save();
    if (c.st === "notyet") {
      g.globalAlpha = game ? 0.5 : 0.45;
      g.beginPath(); g.arc(cx, cy, r - 1.5, 0, 7); g.fillStyle = "#0c0906"; g.fill();
      g.strokeStyle = game ? "#3b3427" : "#3a3126"; g.lineWidth = game ? 3 : 2; g.stroke();
      g.restore(); return;
    }
    const sg = g.createRadialGradient(cx, cy, 0, cx, cy, r);
    if (game) { sg.addColorStop(0.52, "#0b0a08"); sg.addColorStop(0.7, "#1d1913"); sg.addColorStop(1, "#3c3325"); }
    else { sg.addColorStop(0.55, "#0d0a07"); sg.addColorStop(1, "#241b12"); }
    if (game) { g.beginPath(); g.arc(cx, cy, r + 1, 0, 7); g.strokeStyle = "#1a1610"; g.lineWidth = 2; g.stroke(); }
    g.beginPath(); g.arc(cx, cy, r - 2, 0, 7); g.fillStyle = sg; g.fill();
    const im = c.name ? fmIconImg(c.name) : null;
    if (im) {
      g.save(); g.beginPath(); g.arc(cx, cy, r - 4, 0, 7); g.clip();
      if (c.st === "need") { g.globalAlpha = 0.5; g.filter = "grayscale(55%)"; }
      g.drawImage(im, cx - r + 4, cy - r + 4, 2 * r - 8, 2 * r - 8);
      g.restore();
    } else if (c.name) {
      g.font = "700 16px " + FM_ROWS.plain.font; g.fillStyle = c.st === "need" ? "rgba(242,163,58,0.7)" : "#F1E7D6"; g.textAlign = "center"; g.fillText(fmGemInitials(c.name), cx, cy + 6); g.textAlign = "left";
    }
    if (c.st === "unknown") { g.font = "700 20px " + FM_ROWS.plain.font; g.fillStyle = "#A8997F"; g.textAlign = "center"; g.fillText("?", cx, cy + 7); g.textAlign = "left"; }
    const ring = c.st === "need" || c.st === "have" || c.st === "extra" || c.st === "wrong" ? ringCol(c.st) : game ? "#8a7550" : "#6b5a3e";
    g.beginPath(); g.arc(cx, cy, r - 2, 0, 7); g.strokeStyle = ring; g.lineWidth = game ? 4 : 3; g.stroke();
    g.restore();
    const lvN = c.st === "need" ? fmGemUncut(c.name) : 0;
    if (lvN > 1) { g.font = "800 13px " + FM_ROWS.plain.font; const lw = g.measureText("Lv " + lvN).width + 8; g2rr(g, cx - lw / 2, cy + r - 14, lw, 16, 4, "#0b0907", FM_RING.need, 1); g.fillStyle = "#F1E7D6"; g.textAlign = "center"; g.fillText("Lv " + lvN, cx, cy + r - 2); g.textAlign = "left"; }
    if (c.name) copies.push({ id: "copy:support:" + fmGemBase(c.name) + "@" + at, box: [Math.round(cx - r), Math.round(cy - r), C, C] });
    if (c.name) tips.push({ id: c.name + "@" + at, name: c.name, box: [Math.round(cx - r), Math.round(cy - r), C, C], cx, cy, goes: c.goes, nowhere: c.nowhere });
    else if (c.st === "unknown") tips.push({ id: "?@" + at, name: "Not Recognised Yet", unknown: true, box: [Math.round(cx - r), Math.round(cy - r), C, C], cx, cy });
  };
  for (let i = 0; i < (cut ? rows.length : 9); i++) {
    const y0 = cut ? ys[i] - rh / 2 : top0 + i * (rh + gapR), cy = y0 + rh / 2, row = rows[i];
    if (game) {
      const rg = g.createLinearGradient(0, y0, 0, y0 + rh); rg.addColorStop(0, "#3a352c"); rg.addColorStop(0.45, "#2b2721"); rg.addColorStop(1, "#221f1a");
      g2rr(g, F + 3, y0 + 4, W - 2 * F - 6, rh - 8, 2, rg, "#4a3f2c", 1);
      g.fillStyle = "rgba(255,240,200,0.08)"; g.fillRect(F + 4, y0 + 5, W - 2 * F - 8, 1);
      g.fillStyle = "rgba(0,0,0,0.35)"; g.fillRect(F + 4, y0 + rh - 6, W - 2 * F - 8, 1);
    } else if (i && !cut) { g.fillStyle = "rgba(196,160,96,0.13)"; g.fillRect(2, y0, W - 4, 1); }
    const off = 0;
    if (!row) {
      g.save(); g.setLineDash([4, 4]); g.strokeStyle = "rgba(196,160,96,0.35)"; g.lineWidth = 1.5; g2rr(g, xIcon + off + 0.5, cy - IC / 2 + 0.5, IC - 1, IC - 1, 3, null, "rgba(196,160,96,0.35)", 1.5); g.restore();
      for (let j = 0; j < 5; j++) circle(xC + off + C / 2 + j * (C + CG), cy, { st: "notyet" });
      continue;
    }
    const need = row.has === false;
    if (row.has !== null || row.extra) {
      const sc = row.drop ? FM_RING.wrong : row.extra ? FM_RING.extra[st] : need ? FM_RING.need : FM_RING.have;
      const bh = Math.min(rh - 8, (IC || 30) + 12);
      g2rr(g, xIcon + off - 6, cy - bh / 2, boxW, bh, 6, null, sc, 2);
    }
    g.save();
    if (need) g.globalAlpha = 0.5;
    const im = IC ? fmIconImg(fmGemsName(row.k)) : null;
    if (!IC) {  } else if (im) { g.save(); g.beginPath(); g.roundRect(xIcon + off, cy - IC / 2, IC, IC, 3); g.clip(); g.drawImage(im, xIcon + off, cy - IC / 2, IC, IC); g.restore(); g2rr(g, xIcon + off, cy - IC / 2, IC, IC, 3, null, "rgba(196,160,96,0.45)", 1); }
    else { g.save(); g.translate(xIcon + off + IC / 2, cy); g.rotate(Math.PI / 4); g.fillStyle = "#5b8fb0"; g.fillRect(-10, -10, 20, 20); g.restore(); }
    g.restore();
    g.font = S.name(S.nameSize); g.fillStyle = row.drop ? "#E5484D" : row.extra ? "#9a917f" : game ? (need ? "#8d8370" : "#cfc2a4") : need ? "rgba(241,231,214,0.5)" : "#F1E7D6";
    g.fillText(fit(fmGemsName(row.k), nameW), xName + off, cy + 6);
    { const bh = Math.min(rh - 8, (IC || 30) + 12); copies.push({ id: "copy:skill:" + fmGemBase(fmGemsName(row.k)) + "@" + i, box: [Math.round(xIcon + off - 6), Math.round(cy - bh / 2), Math.round(boxW), Math.round(bh)] }); }
    row.circles.forEach((c, j) => circle(xC + off + C / 2 + j * (C + CG), cy, c, i + "." + j));
  }
  const tip = fmGemOv.tip && tips.find((t) => t.id === fmGemOv.tip);
  if (tip) {
    const f = fmGemFact(tip.name), desc = tip.unknown ? "Click it in the game" : tip.goes ? tip.name + " goes in " + tip.goes : tip.nowhere ? "Not in this build" : (f && f.desc) || "";
    g.font = "400 17px " + FM_ROWS.plain.font;
    const words = desc.split(" "), lines = []; let line = "";
    words.forEach((w) => { const t = line ? line + " " + w : w; if (g.measureText(t).width > TIPW - 28 && line) { lines.push(line); line = w; } else line = t; });
    if (line) lines.push(line);
    const shown = lines.slice(0, 4), th = 20 + 24 + shown.length * 22 + 10;
    const roomR = Math.min(c0.width, fmGemOv.roomR > 0 ? fmGemOv.roomR : Infinity) - 4;
    let tx = tip.cx + C / 2 + 8, ty = Math.max(4, Math.min(H - th - 4, tip.cy - th / 2)), way = "right";
    if (tx + TIPW > roomR) {
      if (tip.cx - C / 2 - 8 - TIPW >= 4) { tx = tip.cx - C / 2 - 8 - TIPW; way = "left"; }
      else { tx = Math.max(4, Math.min(roomR - TIPW, tip.cx - TIPW / 2)); way = tip.cy + C / 2 + 8 + th <= H - 4 ? "under" : "over"; ty = way === "under" ? tip.cy + C / 2 + 8 : Math.max(4, tip.cy - C / 2 - 8 - th); }
      if (fmGemOv.tipWay !== tip.id + way) { fmGemOv.tipWay = tip.id + way; post({ type: "g2log", text: "Skills overlay: " + tip.name + "'s tooltip opens " + way + " of its ring (no room right: " + Math.round(roomR) + " of 1440)" }); }
    }
    g2rr(g, tx, ty, TIPW, th, 8, "#0b0907", "#E8B84A", 1.5);
    g.font = "700 19px " + FM_ROWS.plain.font; g.fillStyle = "#E8B84A"; g.fillText(fit(tip.name, TIPW - 28), tx + 14, ty + 30);
    g.font = "400 17px " + FM_ROWS.plain.font; g.fillStyle = "#F1E7D6"; shown.forEach((ln, i) => g.fillText(ln, tx + 14, ty + 56 + i * 22));
  }
  const cp = fmGemOv.copied && fmGemOv.copied.until > Date.now() && copies.find((b) => b.id === fmGemOv.copied.id);
  if (cp) {
    g.font = "700 15px " + FM_ROWS.plain.font; const tw = g.measureText("Copied").width + 20, th2 = 24;
    const px = Math.round(cp.box[0] + cp.box[2] / 2 - tw / 2), py = Math.round(cp.box[1] + cp.box[3] / 2 - th2 / 2);
    g2rr(g, px, py, tw, th2, 6, "#0b0907", "#E8B84A", 1.5);
    g.fillStyle = "#F1E7D6"; g.textAlign = "center"; g.fillText("Copied", px + tw / 2, py + 17); g.textAlign = "left";
  }
  const btns = [...copies];
  if (tipSize) {
    const ty = H + 8, th = 58;
    g2rr(g, 0, ty, W, th, 6, "#0b0907", "#E8B84A", 1.5);
    g.font = "700 18px " + FM_ROWS.plain.font; g.fillStyle = "#F1E7D6"; g.textAlign = "left";
    ["Game Popup Covering This?", "In the Game: Esc > Options > UI > Popup Size > Lowest"].forEach((t, i) => {
      let px = i ? 16 : 18; do { g.font = (i ? "500 " : "700 ") + px + "px " + FM_ROWS.plain.font; } while (g.measureText(t).width > W - 76 && --px > 8);
      g.fillText(t, 16, ty + 24 + i * 22);
    });
    const bx = W - 30, by = ty + th / 2;
    g.strokeStyle = "#cdbb93"; g.lineWidth = 2; g.lineCap = "round"; g.beginPath(); g.moveTo(bx - 7, by - 7); g.lineTo(bx + 7, by + 7); g.moveTo(bx + 7, by - 7); g.lineTo(bx - 7, by + 7); g.stroke();
    btns.push({ id: "tipsize:off", box: [bx - 18, by - 18, 36, 36] });
    if (!fmGemOv.tipSizeSaid) { fmGemOv.tipSizeSaid = true; post({ type: "g2log", text: "Skills overlay: Popup Size warning shown (Popup Size " + (uiTip ? uiTip.scale : "?") + ", the lowest " + (uiTip ? uiTip.lowest : 0.8) + ")" }); }
  }
  const sig = [st, W, cut, ys && ys.join(), cp ? cp.id : "", rows.map((r) => r.k.name + r.has + r.circles.map((c) => c.st + c.name).join()).join("|"), fmGemOv.tip].join("#");
  if (sig !== fmGemOv.rowsSaid) { fmGemOv.rowsSaid = sig; post({ type: "g2log", text: "Skills overlay: drawn " + (game ? "Game" : "Plain") + " style, " + rows.length + (cut ? " rows (" : " of 9 rows (") + rows.map((r) => fmGemsName(r.k) + (r.drop ? " DROP: " + r.drop : r.extra ? " extra" : r.has === true ? " have" : r.has === false ? " need" : "") + " [" + r.circles.map((c) => c.st + (c.name ? " " + c.name : "")).join(", ") + "]").join("; ") + "), " + W + "x" + H + " box for 1440 high, the same in both styles" + (cutWin ? ", left of Gemcutting, the Skills window's 9 rows, " + look + (R < Infinity ? " for a room of " + R : "") : "") + (now.have.length > 9 ? "; " + (now.have.length - 9) + " more skills than rows" : "") }); }
  post({ type: "g2gems", png: c0.toDataURL("image/png"), scale: 1, rows: true, panelW: W, btns, tips: tips.map((t) => ({ id: t.id, box: t.box })), close });
}

function fmGemBase(n) { return String(n || "").replace(/\s+(?:I|II|III|IV|V|VI|VII|VIII|IX|X)$/, ""); }
function fmGemNoneSend() {
  const st = fmGemStyle === "plain" ? "plain" : "game", S = FM_ROWS[st], game = st === "game";
  const W = 600, H = 84, c0 = document.createElement("canvas"), g = c0.getContext("2d");
  c0.width = W; c0.height = H;
  g.fillStyle = game ? "#16140f" : "#120E0A"; g.fillRect(0, 0, W, H);
  if (game) { [[0, 3, "#0a0908"], [3, 2, "#5a4a30"], [5, 3, "#1a1712"], [8, 1, "#7a6440"]].forEach(([at, lw, col]) => { g.strokeStyle = col; g.lineWidth = lw; g.strokeRect(at + lw / 2, at + lw / 2, W - 2 * at - lw, H - 2 * at - lw); }); }
  else { g.fillStyle = "rgba(196,160,96,0.55)"; g.fillRect(0, 0, 2, H); g.fillRect(W - 2, 0, 2, H); g.fillRect(0, H - 2, W, 2); g.fillRect(0, 0, W, 2); }
  g.font = "700 24px " + S.font; g.fillStyle = "#F1E7D6"; g.fillText("No Build Selected", 26, 51);
  const BW = 190, bx = W - 26 - BW, by = 18;
  g2rr(g, bx, by, BW, 48, 6, "rgba(0,0,0,0.25)", "#E8B84A", 1.5);
  g.font = "700 19px " + S.font; g.fillStyle = "#F1E7D6"; g.textAlign = "center"; g.fillText("Pick A Build", bx + BW / 2, by + 31); g.textAlign = "left";
  const btns = [{ id: "none:open", box: [bx, by, BW, 48] }];
  post({ type: "g2log", text: "Skills overlay: drawn " + (game ? "Game" : "Plain") + " style, no build selected, one line and Pick a Build (" + W + "x" + H + ")" });
  post({ type: "g2gems", png: c0.toDataURL("image/png"), scale: 1, rows: true, panelW: W, btns, tips: [], close: null });
}
function fmGemOverlaySend(force) {
  const on = fmGemOv.win && !fmGemOv.closed && typeof g2On === "function" && g2On() && state.overlay;
  const now = on ? fmGemNow() : null;
  if (!now) {
    if (on && (fmGemOv.win === "skills" || fmGemOv.win === "gemcutting")) { const sigN = "none|" + fmGemStyle + "|" + fmGemOv.win; if (force || sigN !== fmGemOv.last) { fmGemOv.last = sigN; post({ type: "g3gemtags", tags: [] }); fmGemNoneSend(); } return; }
    if (fmGemOv.last !== "") { fmGemOv.last = ""; post({ type: "g2gems", png: null }); }
    return;
  }
  const k = 1;
  const cmp = fmGemView.cmp && !!fmGemOv.have;
  const steps = fmGemSteps(now), sp = fmGemSpirit(now), attrLine = fmGemAttrLine(now);
  const sig = JSON.stringify([fmGemOv.win, fmGemView, now.L, now.stage && now.stage.name, now.b.key, fmGemOv.have, fmGemOv.levels, fmGemOv.sockets, fmGemOv.rowSocks, fmGemOv.order, fmGemOv.cut, fmGemOv.cutRoom, fmGemOv.roomR, fmGemStyle, (typeof fmGemsAct === "function" ? fmGemsAct() : 0), fmGemOv.spirit, fmGemOv.attr, fmGemOv.tip, fmGemOv.uiTip, fmGemOv.uiCover, fmGemTipSizeOff(), !!fmGemOv.facts, !!fmIcon.idx, G2F.frame, G2F.bg, G2.hover]);
  if (!force && sig === fmGemOv.last) return;
  fmGemOv.last = sig;
  if (fmGemOv.win === "skills" || fmGemOv.win === "gemcutting") { post({ type: "g3gemtags", tags: fmGemTodo(now).tags }); fmGemRowsSend(now); return; }
  const W = 860, M = 12, P = 22;
  const c0 = document.createElement("canvas");
  c0.width = Math.round((W + M * 2) * k); c0.height = Math.round(2000 * k);
  const g = c0.getContext("2d");
  g.scale(k, k); g.translate(M, M); g.textBaseline = "alphabetic"; g.textAlign = "left";
  const btns = [], tips = [];
  const box = (x, y, w, h) => [x + M, y + M, w, h].map((q) => Math.round(q * k));
  const rule = (y) => { g.fillStyle = "rgba(196,160,96,0.22)"; g.fillRect(1, y, W - 2, 1); };
  const label = (t, x, y) => { g.font = g2Font(800, 13, true); g.fillStyle = G2F.muted; g.fillText(t.toUpperCase(), x, y); return g.measureText(t.toUpperCase()).width; };
  const button = (id, text, on, x, y, w) => {
    g2rr(g, x, y, w, 32, 5, on ? G2F.now : "rgba(0,0,0,0.25)", G2F.now, 1.2);
    g.font = g2Font(700, 15); g.fillStyle = on ? "#1A1208" : G2F.text; g.textAlign = "center"; g.fillText(text, x + w / 2, y + 21); g.textAlign = "left";
    btns.push({ id, box: box(x, y, w, 32) });
  };
  const rich = (parts, x, y, size, weight) => { g.font = g2Font(weight || 500, size); let w = 0; parts.forEach((p) => { g.fillStyle = p.c || G2F.text; g.fillText(p.t, x + w, y); w += g.measureText(p.t).width; }); return w; };
  const gemPart = (name, colour) => ({ t: name, c: fmGemsCol(colour) });
  let y = 0;
  const H0 = 50;
  y = 18;
  g.font = g2Font(800, 16, true); g.fillStyle = G2F.now; g.fillText("SKILLS", 42, y + 14);
  const gw = g.measureText("SKILLS").width;
  g.font = g2Font(500, 15); g.fillStyle = G2F.muted;
  g.fillText([now.stage ? now.stage.label : "", now.b.name.replace(/\s*\(Test\)$/, ""), "Level " + now.L].filter(Boolean).join(" · "), 42 + gw + 14, y + 14, W - 42 - gw - 14 - 50);
  y = H0; rule(y);
  if (steps.length) {
    y += 34; label("Do These Now", P, y);
    y += 14;
    steps.forEach((s, i) => {
      y += 40;
      g.strokeStyle = G2F.now; g.lineWidth = 1.6; g.beginPath(); g.arc(P + 13, y - 7, 13, 0, 7); g.stroke();
      g.font = g2Font(700, 15); g.fillStyle = G2F.now; g.textAlign = "center"; g.fillText(String(i + 1), P + 13, y - 2); g.textAlign = "left";
      rich(s.parts, P + 40, y, 20, 500);
    });
    y += 22; rule(y);
  }
  y += 16;
  const lw = label("Show", P, y + 21) + 18;
  FM_GEM_CMP.forEach(([v, t], i) => button("cmp:" + v, t === "Compare" ? "Compare Mine" : t, fmGemView.cmp === v, P + lw + i * 150, y, 140));
  y += 32 + 16; rule(y);
  const lastLv = Math.max(0, ...now.have.map((x) => x.from).filter((n) => n <= now.L && n < 100));
  const colW = (W - 2 * P) / 3;
  let rowTop = y + 18, rowH = 0;
  now.have.forEach((s, i) => {
    const col = i % 3;
    if (col === 0 && i) { rowTop += rowH + 14; rowH = 0; }
    const cx = P + col * colW + colW / 2;
    const has = fmGemHas(s);
    const status = cmp && has === true ? "done" : cmp && has === false && s.from === lastLv && lastLv > 1 ? "new" : cmp && has === false ? "miss" : !cmp && s.from === lastLv && lastLv > 1 ? "new" : "";
    const ic = 64, ix = cx - ic / 2, iy = rowTop;
    const edge = status === "miss" ? "#E5695B" : status === "new" ? G2F.now : "rgba(196,160,96,0.45)";
    g2rr(g, ix, iy, ic, ic, 7, "rgba(255,255,255,0.05)", edge, status === "miss" || status === "new" ? 2.4 : 1.2);
    g.font = g2Font(800, 22); g.fillStyle = fmGemsCol(s.colour); g.textAlign = "center"; g.fillText(fmGemInitials(fmGemsName(s)), cx, iy + ic / 2 + 8);
    let ty = iy + ic + 24;
    g.font = g2Font(700, 17); g.fillStyle = fmGemsCol(s.colour); g.fillText(fmGemsName(s), cx, ty, colW - 10);
    if (status) {
      const t = status === "miss" ? "MISSING" : status === "done" ? "✓ Done" : "NEW AT " + s.from;
      g.font = g2Font(800, 12); const tw = g.measureText(t).width + 16;
      const fill = status === "miss" ? "rgba(229,105,91,0.18)" : status === "done" ? "rgba(70,210,110,0.15)" : "rgba(232,184,74,0.15)";
      const st = status === "miss" ? "#E5695B" : status === "done" ? "#46D26E" : G2F.now;
      g2rr(g, cx - tw / 2, ty + 8, tw, 22, 4, fill, st, 1); g.fillStyle = st; g.fillText(t, cx, ty + 24);
      ty += 30;
    }
    const wpn = fmGemWeapon(s, now);
    if (wpn) { g.save(); g.textAlign = "center"; g.font = g2Font(600, 13); g.fillStyle = G2F.muted; g.fillText("From " + wpn, cx, ty + 22); g.restore(); ty += 26; }
    g.textAlign = "left";
    const sups = s.supports || [];
    let x = 0, lines = [], cur = [];
    g.font = g2Font(600, 13);
    const chipW = (t) => g.measureText(t).width + 26;
    (sups.length ? sups : [null]).forEach((t) => { const w = t ? chipW(t) : chipW("No Supports Yet"); if (x + w > colW - 12 && cur.length) { lines.push(cur); cur = []; x = 0; } cur.push({ t, w }); x += w + 6; });
    if (cur.length) lines.push(cur);
    lines.forEach((ln) => {
      ty += 8;
      const total = ln.reduce((a, b) => a + b.w, 0) + 6 * (ln.length - 1);
      let xx = cx - total / 2;
      ln.forEach(({ t, w }) => {
        if (!t) { g2rr(g, xx, ty, w, 24, 12, null, "rgba(168,153,127,0.5)", 1); g.fillStyle = G2F.muted; g.fillText("No Supports Yet", xx + 13, ty + 17); xx += w + 6; return; }
        const hover = fmGemOv.tip === t;
        g2rr(g, xx, ty, w, 24, 12, hover ? "rgba(232,184,74,0.2)" : "rgba(255,255,255,0.06)", "rgba(196,160,96,0.4)", 1);
        const sc = FM_GEM_COL[String((s.supportColours || [])[sups.indexOf(t)] || "").split("+")[0]] || "#6B6458";
        g.save(); g.translate(xx + 11, ty + 12); g.rotate(Math.PI / 4); g.fillStyle = sc; g.fillRect(-3.5, -3.5, 7, 7); g.restore();
        g.fillStyle = G2F.text; g.fillText(t, xx + 20, ty + 17);
        tips.push({ id: t, box: box(xx, ty, w, 24) });
        xx += w + 6;
      });
      ty += 24;
    });
    rowH = Math.max(rowH, ty - rowTop);
  });
  if (!now.have.length) { g.font = g2Font(500, 16); g.fillStyle = G2F.muted; g.fillText("No skills in this stage yet", P, rowTop + 20); rowH = 30; }
  y = rowTop + rowH + 18;
  const tipDesc = fmGemOv.tip && fmGemFact(fmGemOv.tip) && fmGemFact(fmGemOv.tip).desc;
  if (tipDesc) {
    g.font = g2Font(500, 15);
    const words = (fmGemOv.tip + ": " + tipDesc).split(" "); let line = "";
    const out = [];
    words.forEach((w) => { const t = line ? line + " " + w : w; if (g.measureText(t).width > W - 2 * P && line) { out.push(line); line = w; } else line = t; });
    if (line) out.push(line);
    out.slice(0, 3).forEach((ln, i) => { g.fillStyle = i ? G2F.text : G2F.text; g.fillText(ln, P, y + 4 + i * 21); });
    y += out.slice(0, 3).length * 21 + 8;
  }
  rule(y);
  if (sp || attrLine) {
    y += 14;
    if (sp) {
      const s0 = fmGemOv.spirit, used = s0.used, total = Math.max(1, s0.total);
      g.font = g2Font(600, 15); g.fillStyle = G2F.text; g.fillText("Spirit " + used + "/" + s0.total, P, y + 16);
      const bx = P + 130, bw = W - 2 * P - 130 - 240, by = y + 6;
      g2rr(g, bx, by, bw, 12, 6, "rgba(255,255,255,0.08)");
      g2rr(g, bx, by, Math.max(0, bw * Math.min(1, used / total)), 12, 6, "#3CC8B4");
      if (sp.cost && !sp.warn) { g.save(); g.globalAlpha = 0.55; g2rr(g, bx + bw * Math.min(1, used / total), by, bw * Math.min(1, sp.cost / total), 12, 3, "#3CC8B4"); g.restore(); }
      g.font = g2Font(600, 15); g.fillStyle = sp.warn ? "#E5695B" : "#3CC8B4"; g.textAlign = "right"; g.fillText(sp.short, W - P, y + 16); g.textAlign = "left";
      y += 28;
    }
    if (attrLine) {
      g.font = g2Font(600, 15); g.fillStyle = attrLine.warn ? "#F0A04B" : G2F.muted;
      g.fillText((attrLine.warn ? "!  " : "") + attrLine.text, P, y + 16, W - 2 * P); y += 28;
    }
    y += 4; rule(y);
  }
  y += 16;
  const aw = label("Ahead", P, y + 21) + 18;
  FM_GEM_LOOK.forEach(([v, t], i) => button("look:" + v, t, fmGemView.look === v, P + aw + i * 160, y, 150));
  y += 32 + 20;
  const ahead = now.ahead;
  const from = now.L, to = Math.max(from + 5, ...ahead.map((x) => x.from)) + 1;
  const lx0 = P + 10, lx1 = W - P - 10, at = (lv) => lx0 + (lx1 - lx0) * ((lv - from) / Math.max(1, to - from));
  g.font = g2Font(800, 13); const yw = g.measureText("You · " + now.L).width + 16;
  g2rr(g, lx0 - 4, y, yw, 20, 10, G2F.now); g.fillStyle = "#1A1208"; g.fillText("You · " + now.L, lx0 + 4, y + 15);
  y += 34;
  g.fillStyle = "rgba(255,255,255,0.14)"; g.fillRect(lx0, y, lx1 - lx0, 3);
  const ticks = [...new Set([from, ...ahead.map((x) => x.from), to])].sort((a, b) => a - b);
  g.font = g2Font(500, 13);
  ticks.forEach((t) => { g.fillStyle = "rgba(255,255,255,0.35)"; g.fillRect(at(t), y - 5, 1, 13); g.fillStyle = G2F.muted; g.textAlign = "center"; g.fillText(String(t), at(t), y + 24); });
  const byLv = {}; ahead.forEach((s) => (byLv[s.from] = byLv[s.from] || []).push(s));
  let lowest = y + 24;
  Object.keys(byLv).forEach((lv) => {
    byLv[lv].forEach((s, j) => { g.font = g2Font(700, 14); g.fillStyle = fmGemsCol(s.colour); const t = "+ " + fmGemsName(s); const tw = g.measureText(t).width; const x = Math.min(lx1 - tw / 2, Math.max(lx0 + tw / 2, at(+lv))); g.fillText(t, x, y + 44 + j * 19); lowest = Math.max(lowest, y + 44 + j * 19); });
  });
  if (!ahead.length) { g.textAlign = "left"; g.font = g2Font(500, 14); g.fillStyle = G2F.muted; g.fillText("Nothing new in this stage", lx0, y + 46); lowest = y + 46; }
  g.textAlign = "left";
  const H = lowest + 20;
  const c = document.createElement("canvas");
  c.width = Math.round((W + M * 2) * k); c.height = Math.round((H + M * 2) * k);
  const f = c.getContext("2d");
  f.save(); f.scale(k, k); f.translate(M, M); fmGemPanel(f, 0, 0, W, H); fmGemGrip(f, 22, 24); fmGemClose(f, W - 22, 25); f.restore();
  f.drawImage(c0, 0, 0);
  post({ type: "g2gems", png: c.toDataURL("image/png"), scale: k, btns, tips,
    grip: [22 - 14 + M, 24 - 14 + M, 28, 28].map((n) => Math.round(n * k)), close: [W - 22 - 14 + M, 25 - 14 + M, 28, 28].map((n) => Math.round(n * k)) });
}
const fmGemUncut = (n) => (fmGemFact(n) || {}).uncut || 0;
function fmGemLineFor(text, sup, now) {
  const need = fmGemUncut(text), low = fmGemOv.low, kind = sup ? "Support Gem" : fmGemKind(text);
  if (!low || low.kind !== kind || !(need >= low.n)) return { name: text, show: sup && need > 1 ? text + " (Level " + need + ")" : text };
  if (sup) {
    const count = {}; (fmGemOv.rowSocks || []).forEach((l) => (l || []).forEach((s) => { const q = fmGemLetters(s); count[q] = (count[q] || 0) + 1; }));
    for (const k of fmGemOv.rowSocks ? now.have : []) for (const s of k.supports || []) {
      const q = fmGemLetters(s);
      if (count[q] > 0) { count[q]--; continue; }
      const u = fmGemUncut(s);
      const row = (fmGemOv.rowSocks[(fmGemOv.order || []).findIndex((n) => fmGemLetters(n) === fmGemLetters(fmGemsName(k)))]) || [];
      if (row.includes("empty") && !row.some((x) => x === "unknown" || x === "filled") && u > 0 && u < low.n && !fmGemOv.chipGone[s]) return { name: s, show: "Cut " + s + " for " + fmGemsName(k) };
    }
  }
  return { name: text, show: "Need Level " + need + ": " + text };
}
function fmGemChipSend() {
  const on = typeof g2On === "function" && g2On() && state.overlay && !fmGemOv.win;
  const now = on ? fmGemNow() : null;
  let text = "", sup = false;
  if (now) {
    const inSock = (n) => (fmGemOv.rowSocks || []).some((l) => (l || []).some((s) => fmGemLetters(s) === fmGemLetters(n)));
    const add = now.skills.filter((s) => s.from === now.L && now.L > 1);
    const one = add.filter((s) => !fmGemWeapon(s, now) && fmGemHas(s) !== true && !g3SpiritOn(fmGemsName(s))).map((s) => fmGemsName(s)).find((n) => !fmGemOv.chipGone[n]);
    if (one) text = one;
    else {
      const st = now.stage, list = fmGemsStages(now.b), prev = st ? list[fmGemStageAt(list, st) - 1] : null;
      if (prev && st.from === now.L) {
        const sups = [];
        now.have.forEach((s) => { const was = prev.s.skills.find((x) => x.name === s.name); (s.supports || []).filter((x) => !was || !was.supports.includes(x)).forEach((x) => sups.push(x)); });
        text = sups.find((n) => !fmGemOv.chipGone[n] && !inSock(n)) || ""; sup = !!text;
      }
      if (!text && fmGemOv.order) {
        const kept = now.have.filter((s) => s.from > 1 && s.from < now.L && fmGemHas(s) === false && !fmGemWeapon(s, now) && !/\(ascendancy skill\)$/.test(String(s.name || "")) && fmGemKind(s.name) === "Skill Gem" && !fmGemOv.chipGone[fmGemsName(s)]);
        if (kept.length) text = fmGemsName(kept[0]);
      }
    }
  }
  let show = text;
  if (text) { const l = fmGemLineFor(text, sup, now); text = l.name; show = l.show; }
  const k = (typeof G2P === "object" && G2P.scale) || 1;
  const sig = show + "|" + k + "|" + (typeof G2TOP === "object" ? JSON.stringify(G2TOP.need) : "");
  if (sig === fmGemOv.chipLast) return;
  if (!text) { fmGemOv.chipLast = sig; if (fmGemOv.chipText) { post({ type: "g2log", text: "Skills: top line gone (" + fmGemOv.chipText + (fmGemOv.have ? ", his skills: " + fmGemOv.have.join(", ") : "") + ")" }); fmGemOv.chipText = ""; } if (typeof g2TopChipGone === "function") g2TopChipGone("gem"); post({ type: "g2gemchip", png: null }); return; }
  if (fmGemOv.chipText !== show) { fmGemOv.chipText = show; post({ type: "g2log", text: "Skills: top line " + (sup ? "Support Gem" : fmGemKind(text)) + " " + show + " at level " + now.L }); }
  const lab = sup ? "Support Gem" : fmGemKind(text);
  G2TOP.text.gem = lab + " " + show; fmGemOv.chipNames = [text];
  const ch = g2TopChip("gem", lab, show, k, G2_GEMCOL[lab.split(" ")[0].toLowerCase()]);
  fmGemOv.chipLast = show + "|" + k + "|" + JSON.stringify(G2TOP.need);
  post({ type: "g2gemchip", png: ch.png, scale: k, close: ch.tick });
}
function fmGemChipDismiss() {
  (fmGemOv.chipNames || []).forEach((n) => { fmGemOv.chipGone[n] = true; });
  try { localStorage.setItem("fmGemChipGone", JSON.stringify(fmGemOv.chipGone)); } catch (e) {  }
  fmGemOv.chipLast = "?"; fmGemChipSend();
}

(function gemOverlayListen() {
  if (!(window.chrome && window.chrome.webview)) return;
  post({ type: "fmgemfactsget" });
  setTimeout(() => { if (!fmGemsLevel() || !fmGems.cls) post({ type: "fmchar2get" }); }, 4000);
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data;
    if (!m) return;
    if (m.type === "fmgemfacts") { fmGemOv.facts = m.gems || null; fmGemOverlaySend(true); return; }
    if (m.type === "g2close" && m.which === "gems") { fmGemOv.closed = true; post({ type: "g2log", text: "Skills overlay: overlay closed by its X until the window opens again" }); fmGemOverlaySend(true); return; }
    if (m.type === "g2gemwin") {
      if (fmGemOv.win === "gemcutting" && (m.window || "") !== "gemcutting") { post({ type: "fmplannerget" }); post({ type: "g2log", text: "Skills overlay: Gemcutting closed (now " + (m.window || "none") + "): plan read again" }); }
      if ((m.window || "") === "gemcutting" && fmGemOv.win !== "gemcutting") fmGemOv.low = null;
      fmGemOv.win = m.window || "";
      fmGemOv.closed = false;
      if (fmGemOv.win) { fmGemOv.chipSeen[fmGemsLevel() || 1] = true; post({ type: "fmplannerget" }); if (!fmGemsLevel() || !fmGems.cls) post({ type: "fmchar2get" }); }
      fmGemOverlaySend(true); fmGemChipSend(); return;
    }
    if (m.type === "g2gembtn" && String(m.id || "").startsWith("copy:")) { fmGemOv.copied = { id: m.id, until: Date.now() + 1200 }; fmGemOverlaySend(true); setTimeout(() => { fmGemOv.copied = null; fmGemOverlaySend(true); }, 1250); return; }
    if (m.type === "g2gembtn") { const [set, v] = String(m.id || "").split(":"); if (set === "none") { fmGems.view = v === "open" ? "" : v; post({ type: "g2log", text: "Skills overlay: " + (v === "get" ? "Get a Build" : "Pick a Build") + " pressed: First Mate opens on its Skills page" }); if (typeof showPage === "function") showPage("gems", "Play", "Skills"); fmGemsDraw(); post({ type: "fmraise" }); return; } if (set === "tipsize") { fmGemOv.coverOff = true; try { localStorage.setItem("fmPopupWarnOff", "1"); } catch (e) {  } post({ type: "g2log", text: "Skills overlay: Popup Size warning closed for good" }); fmGemOverlaySend(true); return; } if (set === "look") fmGemViewSet("look", v); else if (set === "cmp") fmGemViewSet("cmp", v === "true"); return; }
    if (m.type === "g2gemtip") { fmGemOv.tip = m.id || ""; fmGemOverlaySend(); return; }
    if (m.type === "g3skills" && m.live) {
      if (m.order) { fmGemOv.order = m.order; fmGemOv.have = m.order.slice(); fmGemOv.sockets = m.sockets || {}; fmGemOv.rowSocks = m.rowSocks || null; fmGemOv.lift = m.lift || {}; fmGemOv.levels = {}; (m.skills || []).forEach((x) => { fmGemOv.levels[x.name] = x.level; }); }
      else if (!fmGemOv.order) fmGemOv.have = (m.skills || []).map((x) => x.name);
      fmGemOv.haveAt = Date.now(); if (m.spirit) fmGemOv.spirit = m.spirit;
      fmGemOverlaySend(); if (typeof fmGemsDraw === "function") fmGemsDraw(); return;
    }
    if (m.type === "g3uicover") { if (!fmGemOv.uiCover) { fmGemOv.uiCover = true; fmGemOverlaySend(true); } return; }
    if (m.type === "g3uitip") { fmGemOv.uiTip = { scale: m.scale, lowest: m.lowest }; fmGemOverlaySend(); return; }
    if (m.type === "g3gemroomr") { fmGemOv.roomR = m.room || 0; fmGemOverlaySend(); return; }
    if (m.type === "g3gemlow" && m.n > 1) { fmGemOv.low = { kind: String(m.kind || ""), n: m.n }; fmGemChipSend(); return; }
    if (m.type === "g3gemcut") {
      fmGemOv.cutRoom = m.room || 0;
      if (m.names && m.names.length) fmGemOv.cut = { names: m.names, ys: m.ys || [] }; else if (!m.names || !m.names.length) { if (!fmGemOv.cut || fmGemOv.cutFor !== fmGemOv.who) fmGemOv.cut = null; }
      fmGemOv.cutFor = fmGemOv.who;
      fmGemOverlaySend(); return;
    }
    if (m.type === "g3spirit" && m.live && m.spirit) { if (g3SpiritSane(m.spirit)) { fmGemOv.spirit = m.spirit; fmGemOverlaySend(); } return; }
    if (m.type === "g3attr" && m.vals) {
      fmGemOv.attr = Object.assign({}, fmGemOv.attr || {}, m.vals);
      try { localStorage.setItem(fmGemAttrKey(), JSON.stringify(fmGemOv.attr)); } catch (err) {  }
      fmGemOverlaySend(); return;
    }
    if (m.type === "fmchar2") {
      fmGemAttrLoad();
      const who = m.name || (m.char && m.char.name) || "";
      if (who && fmGemOv.who && who !== fmGemOv.who) { fmGemOv.order = null; fmGemOv.have = null; fmGemOv.sockets = null; fmGemOv.rowSocks = null; post({ type: "g2log", text: "Skills overlay: another character (" + who + "), the last one's skills set aside" }); }
      if (who) fmGemOv.who = who;
    }
    if (m.type === "fmplanner" || m.type === "fmchar2") setTimeout(() => { fmGemOverlaySend(); fmGemChipSend(); }, 0);
  });
  setInterval(() => { try { fmGemOverlaySend(); fmGemChipSend(); } catch (err) {  } }, 1000);
})();

function fmGemPanel(g, x, y, w, hh) {
  g.save(); g.shadowColor = "rgba(0,0,0,0.55)"; g.shadowBlur = 14; g.shadowOffsetY = 4; g2rr(g, x, y, w, hh, 6, "rgb(16,12,8)"); g.restore();
  g2rr(g, x + 0.5, y + 0.5, w - 1, hh - 1, 6, null, "rgba(196,160,96,0.55)", 1);
}
function fmGemGrip(g, x, y) { g2rr(g, x - 6, y - 6, 18, 24, 4, "rgba(14,16,20,0.95)", "rgba(232,184,74,0.55)", 1); g.fillStyle = "#D8CFBC"; for (let r = 0; r < 3; r++) for (let c = 0; c < 2; c++) { g.beginPath(); g.arc(x + c * 6, y + r * 6, 1.6, 0, 7); g.fill(); } }
function fmGemClose(g, cx, cy) { g.save(); g.strokeStyle = "#A8997F"; g.lineWidth = 1.7; g.lineCap = "round"; g.beginPath(); g.moveTo(cx - 4.5, cy - 4.5); g.lineTo(cx + 4.5, cy + 4.5); g.moveTo(cx + 4.5, cy - 4.5); g.lineTo(cx - 4.5, cy + 4.5); g.stroke(); g.restore(); }

const FM_CARD = { blue: "#7EB6FF", swap: "#F0555A", put: "#F5C542", get: "#F5C542", remove: "#F0555A", ok: "#46D26E", text: "#F1E7D6", muted: "#A8997F", gold: "#E8B84A" };
function fmGemDrop(now, name) {
  const want = fmGemLetters(name), L = now.L;
  const own = (now.skills || []).find((k) => fmGemLetters(fmGemsName(k)) === want);
  if (own && own.to < 100 && L > own.to) return "Remove " + name + " (Build Drops It at Level " + (own.to + 1) + ")";
  if (own) return null;
  const list = fmGemsStages(now.b), i = fmGemStageAt(list, now.stage);
  const prev = i > 0 ? list[i - 1] : null;
  if (!prev || !(prev.s.skills || []).some((k) => fmGemLetters(fmGemsName(k)) === want)) return null;
  const where = now.stage.act ? "Act " + now.stage.act[0] : now.stage.label || now.stage.name || "This";
  return "Remove " + name + " (" + where + " Setup Drops It)";
}
const fmGemTipSizeOff = () => { try { return !!fmGemOv.coverOff || localStorage.getItem("fmPopupWarnOff") === "1"; } catch (e) { return !!fmGemOv.coverOff; } };
const FM_LADDER = [0, 3, 6, 10, 14, 18, 22, 26, 31, 36, 41, 46, 52, 58, 64, 66, 72, 78, 84, 90];
const FM_TIERS = ["I", "II", "III", "IV", "V"];
function fmGemTopLevel(name, L) {
  const f = fmGemFact(name), rows = f && f.req && f.req.rows;
  if (!rows || !(L > 0)) return 0;
  return rows[0][0] <= L ? FM_LADDER.filter((x) => x <= L).length : 0;
}
function fmGemOwnLevel(name) {
  const lv = fmGemLevelOf(name), l = fmGemOv.lift || {}, k = Object.keys(l).find((n) => fmGemLetters(n) === fmGemLetters(name));
  return { shown: lv, own: lv - ((k && l[k]) || 0), sure: !!(k && l[k] > 0) };
}
function fmGemNextTier(s) {
  const m = /^(.*) (I|II|III|IV)$/.exec(String(s || "").trim());
  if (!m) return null;
  const t = FM_TIERS.indexOf(m[2]) + 1, next = m[1] + " " + FM_TIERS[t];
  const a = fmGemFact(s), b = fmGemFact(next);
  if (!b || (a && a.desc !== b.desc)) return null;
  return { name: next, tier: (b && b.uncut) || 0 };
}
function fmGemLevelOf(name) {
  const lv = fmGemOv.levels || {}, want = fmGemLetters(name);
  const k = Object.keys(lv).find((n) => fmGemLetters(n) === want);
  return k ? lv[k] || 0 : 0;
}
function fmGemDropped(k, now) {
  if (k.to < 100) return true;
  try {
    const list = fmGemsStages(now.b), i = fmGemStageAt(list, now.stage), next = i >= 0 ? list[i + 1] : null;
    return !!next && !(next.s.skills || []).some((x) => fmGemLetters(fmGemsName(x)) === fmGemLetters(fmGemsName(k)));
  } catch (e) { return false; }
}
function fmGemUpgradeAdvice(now, rows) {
  if (!fmGemOv.order) return null;
  const mine = rows.filter((r) => r.has === true && !r.extra).sort((a, b) => now.have.indexOf(a.k) - now.have.indexOf(b.k));
  if (!mine.length) return null;
  const seen = mine.filter((r) => fmGemLevelOf(fmGemsName(r.k)) > 0);
  if (!seen.length) return { skill: fmGemsName(mine[0].k), kind: "upgrade", text: "Upgrade: Skill Levels Not Seen Yet", line: "Skill Levels Not Seen Yet: Open Skills Once" };
  const mineCut = seen.filter((r) => !fmGemWeapon(r.k, now) && fmGemKind(fmGemsName(r.k)) === "Skill Gem" && !fmGemDropped(r.k, now)).map((r) => { const n = fmGemsName(r.k), o = fmGemOwnLevel(n); return { n, lv: o.own, sure: o.sure, top: fmGemTopLevel(n, now.L) }; });
  const gain = mineCut.filter((x) => x.top > x.lv);
  if (!gain.length) return null;
  const first = gain[0], then = gain[1];
  return { skill: first.n, kind: "upgrade", line: "Upgrade " + first.n + " First (Level " + first.lv + " of " + first.top + ")",
    text: "Upgrade First: Level " + first.lv + " of " + first.top + (then ? ", Then " + then.n : "") + ". Uncut Gem's Level Not Seen: Use Level " + (first.lv + 1) + "+" };
}
function fmGemUpgradeTags(now, rows, tags) {
  const a = fmGemUpgradeAdvice(now, rows);
  if (a && a.kind === "upgrade") tags.push({ skill: a.skill, slot: -1, text: a.text, kind: a.kind });
}
function fmGemSource(k, now) {
  const wpn = fmGemWeapon(k, now);
  if (wpn) return "Equip " + (/^[AEIOU]/i.test(wpn) ? "an " : "a ") + wpn;
  if (/\(ascendancy skill\)$/.test(String(k.name || ""))) return "It Comes With Your Ascendancy";
  const f = fmGemFact(k.name);
  if (f && !f.req) return "";
  return "Engrave it on an Uncut " + (f && f.spirit ? "Spirit" : "Skill") + " Gem";
}
function fmGemTodo(now) {
  const rows = fmGemRowList(now), todo = [], tags = [];
  const read = !!fmGemOv.order;
  const order = { swap: 0, put: 1, remove: 2, get: 3 };
  rows.forEach((r) => {
    const skill = fmGemsName(r.k);
    if (r.extra) {
      const drop = fmGemDrop(now, skill);
      if (drop) {
        for (let j = -1; j < 5; j++) tags.push({ skill, slot: j, text: drop, kind: "remove" });
        todo.push({ kind: "remove", gem: skill, parts: [[drop, FM_CARD.remove]], icon: skill });
      }
      return;
    }
    if (r.has === false) {
      const wpn = fmGemWeapon(r.k, now);
      todo.push({ kind: "get", gem: skill, parts: [["Get ", FM_CARD.get], [skill, FM_CARD.blue]], sub: fmGemSource(r.k, now), icon: skill });
      return;
    }
    if (!read) return;
    const c = fmGemRowCircles(r.k, r.has, now.have, r.socks, false);
    const socks = r.socks || fmGemSockets(r.k) || [];
    const plan = (r.k.supports || []).slice(0, 5);
    const missing = fmGemMissing(plan, socks);
    const empties = socks.filter((s) => s === "empty").length;
    const noRoom = missing.slice(empties);
    c.forEach((x, j) => {
      const up = x.st === "have" ? fmGemNextTier(x.name) : null;
      if (up) tags.push({ skill, slot: j, text: "Cut " + up.name + (up.tier ? " (Uncut Support Gem Level " + up.tier + ")" : ""), kind: "tier" });
      else if (x.st === "have") tags.push({ skill, slot: j, text: "Keep", kind: "keep" });
      else if (x.st === "need") {
        tags.push({ skill, slot: j, text: "Add " + x.name + " Here", kind: "put" });
        todo.push({ kind: "put", gem: x.name, parts: [["Add ", FM_CARD.put], [x.name, FM_CARD.blue], [" to ", FM_CARD.text], [skill, FM_CARD.blue]], icon: x.name });
      } else if (x.st === "wrong") {
        const inst = noRoom.shift();
        if (inst) {
          tags.push({ skill, slot: j, text: "Swap for " + inst, kind: "swap" });
          todo.push({ kind: "swap", gem: inst, out: x.name, parts: [["Swap ", FM_CARD.swap], [x.name, FM_CARD.blue], [" for ", FM_CARD.text], [inst, FM_CARD.blue], [" in ", FM_CARD.text], [skill, FM_CARD.blue]], icon: inst });
        } else {
          tags.push({ skill, slot: j, text: x.goes ? "Remove: It Goes in " + x.goes : "Remove", kind: "remove" });
          todo.push({ kind: "remove", gem: x.name, parts: [["Remove ", FM_CARD.remove], [x.name, FM_CARD.blue], [" from ", FM_CARD.text], [skill, FM_CARD.blue]], icon: x.name });
        }
      } else if (x.st === "unknown") tags.push({ skill, slot: j, text: "Not Recognised Yet: Click It", kind: "unknown" });
    });
  });
  fmGemUpgradeTags(now, rows, tags);
  todo.sort((a, b) => order[a.kind] - order[b.kind]);
  return { todo, tags, read };
}
const fmPlainText = (parts) => parts.map((p) => p[0]).join("");
function fmGemCardSend(now) {
  const st = fmGemStyle === "plain" ? "plain" : "game", game = st === "game";
  const font = game ? "'Palatino Linotype','Book Antiqua',Georgia,serif" : "'Segoe UI', system-ui, sans-serif";
  const t = now ? fmGemTodo(now) : { todo: [], tags: [], read: false };
  const act = (typeof fmGemsAct === "function" && fmGemsAct()) || (typeof fmChar2 === "object" && fmChar2 && fmChar2.act) || 0;
  let state = !now ? "none" : t.todo.length ? "todo" : t.read ? "allset" : "reading";
  if (state === "allset") {
    if (!fmGemOv.allSetAt) { fmGemOv.allSetAt = Date.now(); setTimeout(() => fmGemOverlaySend(true), 5200); }
    if (Date.now() - fmGemOv.allSetAt > 5000) { post({ type: "g3gemtags", tags: t.tags }); post({ type: "g2gems", png: null }); return; }
  } else fmGemOv.allSetAt = 0;
  const first = t.todo[0], next = t.todo[1];
  const c0 = document.createElement("canvas"), g = c0.getContext("2d");
  const ICX = 26, IR = 31, TX = ICX + 2 * IR + 22, H = 120;
  const head = ["Act " + (act || "?"), now ? "Level " + now.L : ""].filter(Boolean).concat(state === "todo" ? [t.todo.length > 1 ? "1 of " + t.todo.length : "1 of 1"] : []).join("  ·  ");
  const main = state === "todo" ? first.parts : state === "allset" ? [["Skills All Set", FM_CARD.text]] : state === "none" ? [["No Build Selected", "#D8C9A8"]] : [["Reading Your Skills…", FM_CARD.muted]];
  const sub = state === "todo" ? (next ? "Next: " + fmPlainText(next.parts) : first.sub || "") : state === "allset" ? "Every skill and support matches the build" : state === "none" ? "Pick a build in First Mate to see what to do" : "";
  const sub2 = state === "todo" && next && first.sub ? first.sub : "";
  g.font = "700 26px " + font; const mainW = main.reduce((w, p) => w + g.measureText(p[0]).width, 0);
  g.font = "400 16px " + font; const subW = Math.max(g.measureText(sub).width, g.measureText(sub2).width);
  const W = Math.round(Math.max(420, TX + Math.max(mainW, subW, 300) + 30));
  const HH = sub2 ? H + 20 : H;
  c0.width = W; c0.height = HH;
  if (game) {
    const bg = g.createLinearGradient(0, 0, 0, HH); bg.addColorStop(0, "#1f1c17"); bg.addColorStop(1, "#13110e");
    g.fillStyle = bg; g.fillRect(0, 0, W, HH);
    [[0, 3, "#0a0908"], [3, 2, "#5a4a30"], [5, 3, "#1a1712"], [8, 1, "#7a6440"]].forEach(([at, lw, col]) => { g.strokeStyle = col; g.lineWidth = lw; g.strokeRect(at + lw / 2, at + lw / 2, W - 2 * at - lw, HH - 2 * at - lw); });
  } else {
    g2rr(g, 1, 1, W - 2, HH - 2, 10, "rgba(18,14,10,0.96)", "rgba(196,160,96,0.6)", 2);
  }
  const icy = HH / 2, icx = ICX + IR;
  const ring = state === "todo" ? (first.kind === "swap" || first.kind === "remove" ? FM_CARD.swap : FM_CARD.put) : state === "allset" ? FM_CARD.ok : "#7a6a4c";
  const disc = (name, x, y, r, col) => {
    g.save(); g.beginPath(); g.arc(x, y, r, 0, 7); g.fillStyle = "#0b0907"; g.fill();
    const im = name ? fmIconImg(name) : null;
    if (im) { g.beginPath(); g.arc(x, y, r - 3, 0, 7); g.clip(); g.drawImage(im, x - r + 3, y - r + 3, 2 * r - 6, 2 * r - 6); }
    else if (name) { g.font = "700 " + Math.round(r * 0.7) + "px " + font; g.fillStyle = FM_CARD.blue; g.textAlign = "center"; g.fillText(fmGemInitials(name), x, y + r * 0.25); g.textAlign = "left"; }
    g.restore();
    g.beginPath(); g.arc(x, y, r - 1.5, 0, 7); g.strokeStyle = col; g.lineWidth = 3; g.stroke();
  };
  if (state === "todo") {
    disc(first.icon, icx, icy, IR, ring);
    if (first.kind === "swap") disc(first.out, icx - IR * 0.62, icy + IR * 0.62, IR * 0.45, FM_CARD.swap);
  } else if (state === "allset") {
    g.beginPath(); g.arc(icx, icy, IR - 2, 0, 7); g.strokeStyle = FM_CARD.ok; g.lineWidth = 3.5; g.stroke();
    g.beginPath(); g.moveTo(icx - 12, icy + 1); g.lineTo(icx - 3, icy + 10); g.lineTo(icx + 13, icy - 9); g.lineWidth = 4; g.lineCap = "round"; g.stroke();
  } else {
    g.save(); g.setLineDash([6, 5]); g.beginPath(); g.arc(icx, icy, IR - 2, 0, 7); g.strokeStyle = "#7a6a4c"; g.lineWidth = 2.5; g.stroke(); g.restore();
  }
  const top = sub2 ? 20 : 22;
  g.font = "800 13px " + font; g.fillStyle = FM_CARD.gold;
  let xx = TX; "SKILLS".split("").forEach((ch) => { g.fillText(ch, xx, top + 14); xx += g.measureText(ch).width + 2.2; });
  g.font = "600 13px " + font; g.fillStyle = FM_CARD.muted; g.fillText(head, xx + 10, top + 14);
  g.font = "700 26px " + font; xx = TX;
  main.forEach(([s, col]) => { g.fillStyle = col; g.fillText(s, xx, top + 50); xx += g.measureText(s).width; });
  g.font = "400 16px " + font; g.fillStyle = FM_CARD.muted;
  if (sub2) { g.fillText(sub2, TX, top + 76); g.fillText(sub, TX, top + 98); } else if (sub) g.fillText(sub, TX, top + 78);
  const said = state === "todo" ? fmPlainText(first.parts) + (next ? " | Next: " + fmPlainText(next.parts) : "") + " (" + t.todo.length + " to do)" : state;
  if (said !== fmGemOv.cardSaid) { fmGemOv.cardSaid = said; post({ type: "g2log", text: "Skills card: " + said + ", " + (game ? "Game" : "Plain") + " style, " + W + "x" + HH + " at 1440, Act " + (act || "?") + " Level " + (now ? now.L : "?") }); }
  post({ type: "g3gemtags", tags: t.tags });
  post({ type: "g2gems", png: c0.toDataURL("image/png"), scale: 1, rows: true, card: true, panelW: W, btns: [], tips: [] });
}

const G3RED = { col: "#FF5A52", read: null, n: 0, said: {}, shown: "", why: "", ask: "" };
function g3RedSpiritRead(sp) {
  if (!g3SpiritSane(sp)) return;
  const r = G3RED.read;
  G3RED.n = r && r.used === sp.used && r.total === sp.total ? G3RED.n + 1 : 1;
  G3RED.read = { used: sp.used, total: sp.total };
}
function g3SpiritOn(name) {
  const r = G3RED.read, f = fmGemFact(name), me = fmGemLetters(name);
  if (!r || G3RED.n < 2 || !f || !(f.spirit > 0)) return false;
  const rest = (fmGemOv.have || []).filter((n) => fmGemLetters(n) !== me).reduce((s, n) => s + ((fmGemFact(n) || {}).spirit || 0), 0);
  return r.used >= rest + f.spirit;
}
function g3RedSpirit() {
  const r = G3RED.read, have = fmGemOv.order, now = fmGemNow();
  if (!r || G3RED.n < 2) return { why: "Spirit not read twice yet" };
  if (!have || !now) return { why: "Skills window not seen yet" };
  const mine = have.map((n) => ({ n, f: fmGemFact(n) })).filter((x) => x.f && x.f.spirit > 0);
  if (!mine.length) return { why: "no Spirit gem in his Skills" };
  if (mine.length > 8) return { why: "too many Spirit gems to tell" };
  const sets = [];
  for (let b = 0; b < 1 << mine.length; b++) if (mine.reduce((s, x, i) => s + (b >> i & 1 ? x.f.spirit : 0), 0) === r.used) sets.push(b);
  if (sets.length !== 1) return { why: r.used + " Spirit in use fits " + (sets.length ? sets.length + " ways" : "no set of his gems") };
  const free = r.total - r.used, short = (n) => fmGemNeedText({ name: n, supports: [] }, now.L).short;
  const inBuild = (n) => now.have.some((k) => fmGemLetters(fmGemsName(k)) === fmGemLetters(n));
  const off = mine.filter((x, i) => !(sets[0] >> i & 1) && x.f.spirit <= free && !short(x.n) && inBuild(x.n));
  return off.length ? { name: off[0].n, why: r.used + " of " + r.total + " Spirit in use, it needs " + off[0].f.spirit } : { why: "on, or no room for it (" + r.used + " of " + r.total + " in use)" };
}
function g3RedMissed() {
  const g = G2.g, st = g.state, v = g.view(), cur = v.cur ? v.cur._i : Infinity;
  const cap = (s) => String(s).replace(/(^|[ (]|t-(?=c))([a-z])/g, (m, a, b) => a + b.toUpperCase());
  for (const id of st.redMiss || []) {
    const j = g.byId[id];
    if (!j || j._i >= cur || g3Proven(j) || !g3Reachable(j.zone)) continue;
    if (g.jobs.some((x) => x._i >= cur && g.isStep(x) && !st.done[x.id] && (x.zone === j.zone || x.to === j.zone)) && !g.isTown(j.zone)) continue;
    const src = j.perm ? j : [g.jobs[j._i - 1], g.jobs[j._i - 2]].find((x) => x && x.zone === j.zone && x.perm) || j;
    const got = src !== j && ["log", "linked", "you", "bossbar"].includes(st.done[src.id]);
    const what = cap(src.perm || ((j.done || []).some((d) => d.on === "points") ? "+2 Passive" : "Reward")).replace(/ \(Permanent\)/, "");
    const text = got ? what + ": " + cap(j.text) : what + ": " + cap(src.text.replace(/^Kill /, "")) + ", " + g2ZoneName(j.zone);
    return { key: "red:miss:" + id, label: "Missed", text, why: id + " left open in " + g2ZoneName(j.zone) + (got ? ", " + src.id + " done" : "") + ", not in his log" };
  }
  return null;
}
function g3LastZone(area) {
  const js = G2.g.jobs, at = js.findIndex((j) => j.zone === area);
  return at > 0 && js.some((j, i) => i < at && j.act === js[at].act && j.zone && j.zone !== area && !G2.g.isTown(j.zone) && g3Reachable(j.zone));
}
function g3RedLow() {
  const here = G2.g.state.here, mine = g3Mine(), zone = here && here.level;
  if (!here || !mine || !zone || G2.g.isTown(here.area)) return null;
  const under = zone - mine;
  return under >= g3Gap(mine) + 2 ? { key: "red:low:" + here.area, label: "Low Level", text: under + " Under: XP Penalty. Farm " + (g3LastZone(here.area) ? "The Last Zone" : "This Zone"), why: "level " + mine + " in a level " + zone + " zone" } : null;
}
function g3Red() {
  const out = [], s = g3RedSpirit();
  G3RED.why = s.why;
  if (s.name) out.push({ key: "red:spirit:" + s.name, label: "Spirit Gem Off", text: "Turn On " + s.name, say: "Turn on " + s.name, why: s.why });
  else Object.keys(G3RED.said).forEach((k) => { if (k.startsWith("red:spirit:")) delete G3RED.said[k]; });
  let m = null; try { m = g3RedMissed(); } catch (e) { m = null; }
  if (m) out.push(m);
  if (G3I.n >= 2) out.push({ key: "red:slot:charm", label: "Empty Slot", text: "Charm", why: G3I.n + " inventory looks" });
  const p = G2PLUS.digit === 3 ? g2BadgeInfo() : null, many = !!p && p.n >= 3;
  G3RED.points = many;
  if (many) out.push({ key: "red:points", label: "Passive", text: (G2PLUS.loose ? "" : p.n + " ") + "Points Not Spent", why: "the log says " + p.n + ", the + button is there" });
  const low = g3RedLow();
  if (low) out.push(low);
  return out;
}
function g3SendRed() {
  let red = null;
  try { red = g2On() && state.overlay && !g2Gone("warn") ? g3Red() : []; } catch (e) { red = []; }
  const open = red.filter((r) => !G3W.hidden[r.key]);
  if (red.length && !open.length) G3RED.why = "ticked away until the next zone";
  else if (!red.length && G3RED.shown.startsWith("red:miss:")) G3RED.why = "got, or the route goes back there";
  else if (!red.length && G3RED.shown.startsWith("red:slot:")) G3RED.why = "filled";
  else if (!red.length && G3RED.shown === "red:points") G3RED.why = "spent";
  else if (!red.length && G3RED.shown.startsWith("red:low:")) G3RED.why = "level up, or out of that zone";
  red = open[0] || null;
  const key = red ? red.key : "";
  if (key !== G3RED.shown) {
    post({ type: "g2log", text: "Red line: " + (red ? "show \"" + red.label + " " + red.text + "\" (" + red.why + ")" : "hide " + G3RED.shown + " (" + G3RED.why + ")") });
    G3RED.shown = key; G3RED.text = red ? red.label + " " + red.text : ""; G3W.last = "?";
    if (red && !G3RED.said[key]) { G3RED.said[key] = true; if (state.voice && red.say) post({ type: "say", text: red.say }); }
    if (!red) g2TopChipGone("red");
  }
  if (!red) return false;
  const k = G2P.scale || 1, sig = "red|" + red.label + red.text + k + JSON.stringify(G2TOP.need);
  if (sig === G3W.last) return true;
  const ch = g2TopChip("red", red.label, red.text, k, G3RED.col);
  G3W.last = "red|" + red.label + red.text + k + JSON.stringify(G2TOP.need);
  post({ type: "g3warn", png: ch.png, scale: k, xs: [{ key: red.key, box: ch.tick }], grip: null });
  return true;
}
if (window.chrome && window.chrome.webview) window.chrome.webview.addEventListener("message", (e) => {
  const m = e.data;
  if (m && m.type === "g3spirit" && m.live) { try { g3RedSpiritRead(m.spirit); g3SendWarn(); } catch (err) {  } }
});

window.fmDev = true;

const FW = {
  key: "fmWhere",
  st: (() => { try { return Object.assign({ where: "both", view: false, chosen: false }, JSON.parse(localStorage.getItem("fmWhere") || "{}")); } catch (e) { return { where: "both", view: false, chosen: false }; } })(),
  own: 0,
  asks: [],
  CHOICES: [["game", "On The Game"], ["window", "In This Window Only"], ["both", "Both"]],
};
function fwKeep() { try { localStorage.setItem(FW.key, JSON.stringify(FW.st)); } catch (e) {  } }
function fmWhereNow() { return FW.st.where; }
function fmWhereChosen() { return !!FW.st.chosen; }
function fwPaint() {
  FW.asks = FW.asks.filter((a) => a.isConnected);
  FW.asks.forEach((a) => a.querySelectorAll("button[data-where]").forEach((b) => b.classList.toggle("on", b.dataset.where === FW.st.where)));
  const on = FW.st.where === "window" && FW.st.view;
  document.body.classList.toggle("fm-guide-view", on);
  document.body.classList.toggle("fm-where-window", FW.st.where === "window");
  document.body.classList.toggle("fm-where-game", FW.st.where === "game");
}
function fmWhereSet(where, fromSwitch) {
  if (where !== "game" && where !== "window" && where !== "both") return;
  if (fromSwitch && where === "game" && FW.st.where === "both") where = "both";
  FW.st.where = where; FW.st.chosen = true;
  if (where !== "window") FW.st.view = false;
  fwKeep();
  if (!fromSwitch) {
    FW.own = Date.now();
    const sw = $("set-overlay");
    if (sw) sw.checked = where !== "window";
    if (typeof state === "object" && state) state.overlay = where !== "window";
    post({ type: "setting", name: "overlay", value: where !== "window" });
    try { if (typeof g2Redraw === "function") { if (typeof G2 === "object") G2.last = "?"; g2Redraw(); } } catch (e) {  }
  }
  fwPaint();
}
function fmGuideView(on) {
  FW.st.view = !!on && FW.st.where === "window";
  fwKeep(); fwPaint();
  if (FW.st.view) {
    const nav = document.querySelector('.nav[data-page="zone"]');
    if (nav && !nav.classList.contains("on")) nav.click();
  }
  window.dispatchEvent(new Event("resize"));
}
function fmWhereAsk(container) {
  const box = h("div", "fw-ask");
  box.append(h("div", "fw-ask-label", "Where the guide shows"), h("div", "fw-ask-note", "Both shows the guide on the game and here. On the Game puts the step card and the zone plan over Path of Exile. In This Window Only puts nothing on the game: good for streaming or a second monitor"));
  const sw = h("div", "mode-switch fw-switch");
  sw.setAttribute("role", "group"); sw.setAttribute("aria-label", "Where the guide shows");
  FW.CHOICES.forEach(([k, name]) => { const b = h("button", "mode", name); b.type = "button"; b.dataset.where = k; b.onclick = () => fmWhereSet(k); sw.append(b); });
  box.append(sw);
  FW.asks.push(box);
  if (container) container.append(box);
  fwPaint();
  return box;
}
window.fmWhereAsk = fmWhereAsk; window.fmWhereSet = fmWhereSet; window.fmWhereNow = fmWhereNow; window.fmWhereChosen = fmWhereChosen; window.fmGuideView = fmGuideView;

(function fwStart() {
  const sw = $("set-overlay");
  const first = sw && sw.closest(".row");
  if (first) {
    const row = h("div", "row fw-row");
    const text = h("span", "row-text");
    text.append(h("span", "row-label", "Where the guide shows"), h("span", "row-note", "In this window only puts nothing on the game: good for streaming or a second monitor"));
    const pick = h("div", "mode-switch row-switch fw-switch");
    pick.setAttribute("role", "group"); pick.setAttribute("aria-label", "Where the guide shows");
    FW.CHOICES.forEach(([k, name]) => { const b = h("button", "mode", name); b.type = "button"; b.dataset.where = k; b.onclick = () => fmWhereSet(k); pick.append(b); });
    row.append(text, pick);
    FW.asks.push(row);
    const view = h("div", "row fw-row fw-view-row");
    const vt = h("span", "row-text");
    vt.append(h("span", "row-label", "Guide view"), h("span", "row-note", "The step card and the zone plan fill this window, with the menu and the header folded away"));
    const open = h("button", "btn", "Open Guide view"); open.type = "button"; open.onclick = () => fmGuideView(true);
    view.append(vt, open);
    first.before(row, view);
    sw.addEventListener("change", () => fmWhereSet(sw.checked ? "game" : "window", true));
  }
  const leave = h("button", "btn fw-leave", "Leave Guide view"); leave.type = "button"; leave.id = "fw-leave"; leave.onclick = () => fmGuideView(false);
  const enter = h("button", "btn fw-enter", "Guide view"); enter.type = "button"; enter.id = "fw-enter"; enter.title = "Fold the menu and the header away"; enter.onclick = () => fmGuideView(true);
  document.body.append(leave);
  const zoneHead = $("page-zone") && $("page-zone").querySelector(".page-head");
  if (zoneHead) zoneHead.append(enter);
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (!m || m.type !== "state" || typeof m.overlay !== "boolean") return;
      if (Date.now() - FW.own < 3000) return;
      const where = !m.overlay ? "window" : FW.st.where === "window" ? "both" : FW.st.where;
      if (where !== FW.st.where) { FW.st.where = where; if (where !== "window") FW.st.view = false; fwKeep(); fwPaint(); }
    });
  }
  fwPaint();
})();

const AP = {
  key: "fmLook",
  BASE: "extra/themes/",
  THEMES: [["gilded", "Gilded"], ["clear-game", "Clear game"], ["game", "Game window"], ["classic", "Classic"]],
  HEADS: [["", "Theme's own"], ["serif", "Game serif"], ["modern", "Modern"], ["book", "Book"], ["clean", "Clean"]],
  BODIES: [["", "Theme's own"], ["modern", "Modern"], ["system", "System"], ["book", "Book"], ["serif", "Game serif"]],
  HEAD_FONT: { serif: '"Palatino Linotype", "Book Antiqua", Palatino, Georgia, serif', modern: '"Inter Tight", "Inter", "Segoe UI", sans-serif', book: 'Georgia, "Times New Roman", serif', clean: '"Segoe UI", system-ui, sans-serif' },
  BODY_FONT: { modern: '"Inter", "Segoe UI", sans-serif', system: '"Segoe UI", system-ui, sans-serif', book: 'Georgia, "Times New Roman", serif', serif: '"Palatino Linotype", "Book Antiqua", Georgia, serif' },
  ACCENTS: [["gold", "Game gold", "#E0C880"], ["blue", "Blue", "#5B9BFF"], ["teal", "Teal", "#3FC7B8"], ["green", "Green", "#5BD67A"], ["ember", "Ember", "#E4875A"]],
  START: { theme: "gilded", head: "", body: "", size: 100, accent: "" },
  st: null, sheet: null, card: null,
};
AP.CARDS = {
  "gilded": null,
  "clear-game": { bg: "rgba(10,10,10,0.90)", frame: "rgba(224,200,128,0.55)", hi: "rgba(255,236,180,0.08)", head: "rgba(224,200,128,0.10)", text: "#F6F2EA", muted: "#9A9384", now: "#E0C880", nowFill: "rgba(224,200,128,0.10)" },
  "game": { bg: "rgba(15,13,11,0.92)", frame: "rgba(160,136,80,0.75)", hi: "rgba(238,216,152,0.10)", head: "rgba(224,200,128,0.13)", text: "#EDE6D6", muted: "#948A72", now: "#E8D088", nowFill: "rgba(224,200,128,0.10)" },
  "classic": { bg: "rgba(14,17,22,0.90)", frame: "#3FC7B88C", hi: "rgba(255,255,255,0.06)", head: "#3FC7B81A", text: "#F2F4F7", muted: "#8A93A0", now: "#3FC7B8", nowFill: "#3FC7B81A" },
};
function apLoad() {
  let s = {};
  try { s = JSON.parse(localStorage.getItem(AP.key) || "{}") || {}; } catch (e) { s = {}; }
  const st = Object.assign({}, AP.START);
  if (AP.THEMES.some((t) => t[0] === s.theme)) st.theme = s.theme;
  if (AP.HEAD_FONT[s.head]) st.head = s.head;
  if (AP.BODY_FONT[s.body]) st.body = s.body;
  if (typeof s.size === "number" && s.size >= 90 && s.size <= 130) st.size = Math.round(s.size / 5) * 5;
  if (AP.ACCENTS.some((a) => a[0] === s.accent)) st.accent = s.accent;
  return st;
}
function apKeep() { try { localStorage.setItem(AP.key, JSON.stringify(AP.st)); } catch (e) {  } }
function apCss() {
  const st = AP.st, a = (AP.ACCENTS.find((x) => x[0] === st.accent) || [])[2];
  let css = "";
  const vars = [];
  if (st.head) vars.push("--font-display: " + AP.HEAD_FONT[st.head] + " !important;");
  if (st.body) vars.push("--font-sans: " + AP.BODY_FONT[st.body] + " !important;");
  if (a) vars.push("--c-accent: " + a + " !important; --c-accent-hover: " + a + " !important; --c-accent-line: " + a + "88 !important; --c-accent-soft: " + a + "22 !important; --c-on-accent: #111111 !important; --focus: 0 0 0 2px " + a + "66 !important;");
  if (vars.length) css += ":root, body.fm-poe2 { " + vars.join(" ") + " }\n";
  if (st.body) css += "body { font-family: var(--font-sans); }\n";
  if (st.head) css += ".panel-title, h1, .page-head h1, #crumb-page, #crumb-section, .brand .word, .group-label, .lab-tab-name, .meter-label { font-family: var(--font-display) !important; }\n";
  if (st.size !== 100) css += "html { zoom: " + (st.size / 100) + "; }\n";
  if (a) {
    css += ".toggle:checked { background: " + a + " !important; } .toggle:checked::after { background: #111111 !important; }\n" +
      "button.nav.on, .nav.on { box-shadow: inset 3px 0 0 " + a + " !important; }\n" +
      ".btn.primary, .side-discord, .tune-open, .welcome-go, .seg button.on, .mode.on, .lab-tab.on { border-color: " + a + " !important; }\n" +
      ".btn.primary, .side-discord, .tune-open, .welcome-go, .seg button.on, .mode.on { background: " + a + " !important; color: #111111 !important; }\n" +
      ".panel-title, h1, .page-head h1, #crumb-page, .brand .word { color: " + a + " !important; }\n" +
      ".panel-title button:not(.primary), .panel-title .chip { color: inherit; }\n" +
      ".brand svg.mark rect, .brand svg.mark path:not(.mark-mid) { stroke: " + a + " !important; }\n" +
      ".panel { box-shadow: inset 0 1px 0 " + a + "55, 0 4px 18px rgba(0,0,0,0.5) !important; }\n" +
      "header.top { border-bottom: 1px solid " + a + " !important; box-shadow: none !important; }\n" +
      "select:focus, input:focus, textarea:focus { border-color: " + a + " !important; }\n";
  }
  return css;
}
function apCard() {
  if (typeof G2F !== "object" || !G2F) return;
  const FIELDS = ["bg", "frame", "hi", "head", "text", "muted", "now", "nowFill"];
  if (!AP.card) { AP.card = {}; FIELDS.forEach((k) => { AP.card[k] = G2F[k]; }); }
  const st = AP.st, want = Object.assign({}, AP.card, AP.CARDS[st.theme] || {});
  let a = (AP.ACCENTS.find((x) => x[0] === st.accent) || [])[2];
  if (!a && st.theme === "classic") {
    const own = getComputedStyle(document.body).getPropertyValue("--c-accent").trim();
    if (/^#[0-9a-f]{6}$/i.test(own)) a = own;
  }
  if (a) { want.now = a; want.nowFill = a + "1A"; want.frame = a + "8C"; want.head = a + "1A"; }
  FIELDS.forEach((k) => { G2F[k] = want[k]; });
  try { if (typeof G2 === "object" && G2) G2.last = "?"; if (AP.shown && typeof g2Redraw === "function") g2Redraw(); } catch (e) {  }
}
function apApply() {
  const st = AP.st;
  document.querySelectorAll("link[data-fm-theme]").forEach((l) => { if (l.dataset.fmTheme !== st.theme) l.remove(); });
  if (st.theme !== "classic" && !document.querySelector("link[data-fm-theme]")) {
    const l = document.createElement("link"); l.rel = "stylesheet"; l.id = "fm-theme"; l.dataset.fmTheme = st.theme; l.href = AP.BASE + st.theme + ".css";
    document.head.append(l);
  }
  AP.THEMES.forEach(([k]) => document.body.classList.toggle("ap-theme-" + k, k === st.theme));
  if (!AP.sheet) AP.sheet = new CSSStyleSheet();
  AP.sheet.replaceSync(apCss());
  document.adoptedStyleSheets = [...document.adoptedStyleSheets.filter((x) => x !== AP.sheet), AP.sheet];
  apCard();
}
function apSet(k, v) { AP.st[k] = v; apKeep(); apApply(); apPaint(); window.dispatchEvent(new Event("resize")); }
function apPaint() {
  const p = $("appearance-panel"); if (!p) return;
  const st = AP.st;
  $("ap-theme").value = st.theme; $("ap-head").value = st.head; $("ap-body").value = st.body;
  $("ap-size").value = String(st.size); $("ap-size-value").textContent = st.size + "%";
  p.querySelectorAll("[data-acc]").forEach((b) => { const on = b.dataset.acc === st.accent; b.classList.toggle("on", on); b.setAttribute("aria-pressed", on ? "true" : "false"); });
  $("ap-reset").disabled = st.theme === AP.START.theme && !st.head && !st.body && st.size === 100 && !st.accent;
}
function apBuild() {
  const page = $("page-settings"); if (!page || $("appearance-panel")) return;
  const p = h("div", "panel ap-panel"); p.id = "appearance-panel";
  const reset = h("button", "link-button ap-reset", "Reset"); reset.type = "button"; reset.id = "ap-reset"; reset.title = "Back to Gilded with its own fonts, size and colour";
  reset.onclick = () => { AP.st = Object.assign({}, AP.START); apKeep(); apApply(); apPaint(); window.dispatchEvent(new Event("resize")); };
  const title = h("div", "panel-title"); title.append(h("span", "", "Appearance"), reset);
  p.append(title);
  const row = (label, note, ctl) => { const r = h("div", "row"), t = h("span", "row-text"); t.append(h("span", "row-label", label)); if (note) t.append(h("span", "row-note", note)); r.append(t, ctl); p.append(r); return r; };
  const sel = (id, list, key) => {
    const s = h("select", "fate-key ap-select"); s.id = id; s.setAttribute("aria-label", key);
    list.forEach(([v, name]) => { const o = h("option", "", name); o.value = v; s.append(o); });
    return s;
  };
  const theme = sel("ap-theme", AP.THEMES, "Theme"); theme.onchange = () => apSet("theme", theme.value);
  row("Theme", "The look of the app and the overlays", theme);
  const sizeBox = h("span", "ap-size"), size = h("input", "ap-range"), shown = h("b", "ap-size-value");
  size.type = "range"; size.min = "90"; size.max = "130"; size.step = "5"; size.id = "ap-size"; size.setAttribute("aria-label", "Text size"); shown.id = "ap-size-value";
  size.oninput = () => { shown.textContent = size.value + "%"; };
  size.onchange = () => apSet("size", +size.value);
  sizeBox.append(size, shown);
  row("Text size", "", sizeBox);
  const sw = h("span", "ap-swatches");
  AP.ACCENTS.forEach(([k, name]) => {
    const b = h("button", "ap-swatch ap-swatch-" + k); b.type = "button"; b.title = name; b.setAttribute("aria-label", name); b.dataset.acc = k;
    b.onclick = () => apSet("accent", AP.st.accent === k ? "" : k);
    sw.append(b);
  });
  row("Accent colour", "The theme's own colour unless you pick one", sw);
  const head = sel("ap-head", AP.HEADS, "Headings"); head.onchange = () => apSet("head", head.value);
  const body = sel("ap-body", AP.BODIES, "Text"); body.onchange = () => apSet("body", body.value);
  const fonts = h("span", "ap-fonts");
  [["Headings", head], ["Text", body]].forEach(([words, pick]) => { const l = h("label", "ap-font"); l.append(h("span", "ap-font-label", words), pick); fonts.append(l); });
  row("Fonts", "", fonts);
  const first = page.querySelector(".page-head");
  if (first) first.after(p); else page.prepend(p);
  apPaint();
}
(function apStart() {
  if (!window.fmDev) return;
  AP.st = apLoad();
  apApply();
  AP.shown = true;
  apBuild();
  document.querySelectorAll(".brand .word").forEach((e) => { e.textContent = "First Mate"; });
})();

(function fmDevCopy() {
  if (!window.fmDev) return;
  document.body.classList.add("fm-devcopy");
  const DC = { game: null, off: false, state: null, sync: [], laid: false };
  const POE1_PAGES = ["map", "loot", "fates"];
  const one = () => { try { return fmGame === "poe1"; } catch (e) { return false; } };
  const KEEP_PAGES = ["zone", "guide", "gems", "build", "splits", "settings", "check", "about", "does", "support", "ideas", "feedback"];
  const LAB_IDS = ["set-overlay", "set-overlay-guide", "set-hidden-doors", "set-font-skip", "set-lab-timer"];
  const HIDE_IDS = ["set-exact-rooms", "set-start-windows", "set-zoneplan"];
  const rowOf = (id) => { const e = $(id); return e ? (e.classList.contains("row") ? e : e.closest(".row")) : null; };
  const sync = () => { DC.sync.forEach((f) => { try { f(); } catch (e) {  } }); };
  window.fmDevSync = sync;

  function rowBase(id, label, note, tag) {
    const r = h(tag || "div", "row"), t = h("span", "row-text");
    r.id = id;
    t.append(h("span", "row-label", label));
    if (note) t.append(h("span", "row-note", note));
    r.append(t);
    return r;
  }
  function choiceRow(id, label, note, options, get, set) {
    const r = rowBase(id, label, note);
    r.append(choiceSwitch(label === "Route" ? "Guide route" : label, options, get, set));
    return r;
  }
  function choiceSwitch(name, options, get, set) {
    const sw = h("div", "mode-switch row-switch dc-switch");
    sw.setAttribute("role", "group"); sw.setAttribute("aria-label", name);
    const buttons = options.map(([v, text]) => { const b = h("button", "mode", text); b.type = "button"; b.addEventListener("click", () => { set(v); sync(); }); sw.append(b); return [v, b]; });
    DC.sync.push(() => { const now = get(); buttons.forEach(([v, b]) => b.classList.toggle("on", v === now)); });
    return sw;
  }
  function switchRow(id, label, note, get, set) {
    const r = rowBase(id, label, note, "label"), box = h("input", "toggle");
    box.type = "checkbox";
    box.addEventListener("change", () => { set(box.checked); sync(); });
    r.append(box);
    DC.sync.push(() => { box.checked = !!get(); });
    return r;
  }
  function keyRow(id, which, label) {
    const r = rowBase(id, label, ""), right = h("span", "dc-key"), caps = g2Keycaps(which);
    right.append(caps); r.append(right);
    DC.sync.push(() => { if (caps._fill) caps._fill(); });
    return r;
  }
  const alphaNow = () => { try { const n = parseInt(localStorage.getItem("fmOverlaySeeThrough") || "0", 10); return Math.max(0, Math.min(70, isNaN(n) ? 0 : n)); } catch (e) { return 0; } };
  function alphaRow(id) {
    const r = rowBase(id, "Overlay transparency", "How see-through the step card, zone plan and run clock are"), right = h("span", "dc-inline"), val = h("span", "dc-keyname dc-alpha-val", ""), s = h("input", "ap-range");
    s.type = "range"; s.min = "0"; s.max = "70"; s.step = "5"; s.id = id + "-range"; s.setAttribute("aria-label", "Overlay transparency");
    const show = () => { val.textContent = s.value + "%"; };
    s.addEventListener("input", () => { try { localStorage.setItem("fmOverlaySeeThrough", s.value); } catch (e) {  } show(); post({ type: "g2alpha", value: +s.value }); });
    right.append(val, s); r.append(right);
    s.value = String(alphaNow()); show();
    return r;
  }
  post({ type: "g2alpha", value: alphaNow() });
  const setOpt = (k, v) => { g2SetOpt(k, v); };
  const guideOnRow = (id) => switchRow(id, "Show the leveling guide", "", () => guide.on, (on) => { const g = $("guide-on"); if (g && g.checked !== on) { g.checked = on; g.dispatchEvent(new Event("change")); } });
  const keysPanel = (id) => {
    const p = h("div", "panel"), title = h("div", "panel-title");
    p.id = id;
    title.append(h("span", "", "Keys"), h("span", "dc-title-note", "Work while the guide is on"));
    p.append(title, keyRow(id + "-done", "done", "Done key"), keyRow(id + "-undo", "undo", "Undo key"), keyRow(id + "-hide", "hide", "Hide key"));
    return p;
  };
  const planNow = () => (!zonePlanOnScreen ? "off" : G2.opts.planSize === "fit" ? "fit" : "fixed");
  function planSet(v) {
    const want = v !== "off", box = $("set-zoneplan");
    if (box) { if (box.checked !== want) { box.checked = want; box.dispatchEvent(new Event("change")); } }
    else if (zonePlanOnScreen !== want) {
      zonePlanOnScreen = want;
      try { localStorage.setItem("fm-zoneplan", want ? "on" : "off"); } catch (e) {  }
      sendOverlay();
    }
    if (want) setOpt("planSize", v);
  }
  const planSwitch = (name, words) => choiceSwitch(name, [["off", words[0]], ["fixed", words[1]], ["fit", words[2]]], planNow, planSet);
  function zoneTools() {
    const title = $("zone-title") && $("zone-title").closest(".panel-title");
    if (!title || $("dc-zone-tools")) return;
    const box = h("span", "dc-zone-tools");
    box.id = "dc-zone-tools";
    const btn = (id, words, tip, act) => { const b = h("button", "btn fm-small-btn", words); b.type = "button"; b.id = id; b.title = tip; b.setAttribute("aria-label", tip); b.addEventListener("click", act); return b; };
    const line = (words, ...parts) => { const r = h("span", "dc-zone-line"); r.append(h("span", "dc-zone-where", words), ...parts); return r; };
    const gameStep = (d) => { post({ type: "g2planscale", step: d }); post({ type: "g2log", text: "Zone plan on the game: " + (d > 0 ? "bigger" : "smaller") + " (the " + (d > 0 ? "+" : "−") + ")" }); };
    const winSwitch = choiceSwitch("Zone plan in this window", [["fixed", "Fixed"], ["fit", "Fits"]], () => fmPlanWin, (v) => fmPlanWinSet(v));
    box.append(
      line("Overlay", planSwitch("Zone plan on the game", ["Off", "Fixed", "Fits"]),
        btn("dc-zone-smaller", "−", "Smaller plan on the game", () => gameStep(-1)),
        btn("dc-zone-bigger", "+", "Bigger plan on the game", () => gameStep(1))),
      line("Zone Plan", winSwitch,
        btn("dc-zone-reset", "Reset", "Back to the usual size", () => { fmPlanWheelReset(); fmPlanBoxStep(0); }),
        btn("dc-zone-max", "Maximize", "The zone plan fills the window", () => fmPlanMax(!fmPlanMaxed))),
      line("Arrow", choiceSwitch("Arrow round your character", [["off", "Off"], ["on", "On"]], () => (G2.opts.arrow === false ? "off" : "on"), (v) => { setOpt("arrow", v === "on"); post({ type: "g2log", text: "Arrow: switched " + v }); if (typeof fmArrowSend === "function") fmArrowSend(); })),
      line("Map Warning", choiceSwitch("Warns when the arrow needs the overlay map on", [["off", "Off"], ["on", "On"]], () => (G2.opts.mapWarn === false ? "off" : "on"), (v) => { setOpt("mapWarn", v === "on"); post({ type: "g2log", text: "Map warning: switched " + v + " in Settings" }); if (typeof g3SendWarn === "function") { G3W.last = "?"; g3SendWarn(); } })));
    title.append(box);
    DC.sync.push(() => { box.classList.toggle("fm-dev-off", !(typeof g2Poe2 === "function" && g2Poe2())); });
  }

  function layout() {
    const page = $("page-settings");
    if (!page || DC.laid) return;
    DC.laid = true;
    const panel = (id, title) => { const p = h("div", "panel"); p.id = id; p.append(h("div", "panel-title", title)); return p; };
    const put = (p, ...rows) => rows.filter(Boolean).forEach((r) => p.append(r));
    let kept = page.querySelector(":scope > div.hidden");
    if (!kept) { kept = h("div", "hidden"); page.append(kept); }
    HIDE_IDS.map(rowOf).filter(Boolean).forEach((r) => { r.classList.add("fm-dev-off"); kept.append(r); });

    const game = panel("dc-game", "On the game screen");
    const where = page.querySelector(".fw-row:not(.fw-view-row)"), view = page.querySelector(".fw-view-row");
    const side = page.querySelector(".side-left"), rec = rowOf("rec-hide"), move = rowOf("move-overlays");
    if (side && side.closest(".row")) { side.closest(".row").classList.add("fm-dev-off"); kept.append(side.closest(".row")); }
    if (rec) fmWords(rec.querySelector(".row-label"), "Show in recordings");
    put(game, where, view,
      choiceRow("dc-set-card", "Step card", "", [["detailed", "Detailed"], ["compact", "Compact"]], () => (G2.opts.size === "compact" ? "compact" : "detailed"), (v) => setOpt("size", v)),
      (() => { const r = rowBase("dc-set-plan", "Zone plan", "Size applies while the guide is on"); r.append(planSwitch("Zone plan", ["Off", "Fixed Size", "Fits the Zone"])); return r; })(),
      switchRow("dc-set-unsure", "Hide Unsure Marks", "Marks the plan isn't sure of are drawn faded. On leaves them off the plan", () => G2.opts.hideUnsure === true, (on) => { setOpt("hideUnsure", on); if (typeof drawZone === "function" && state.zone) drawZone(); if (typeof sendOverlay === "function") sendOverlay(); }),
      switchRow("dc-set-clock", "Run clock", "The act and run time, in its own small overlay", () => fmSplits.onGame, (on) => { const sp = $("sp-ongame"); if (sp && sp.checked !== on) { sp.checked = on; sp.dispatchEvent(new Event("change")); } }),
      switchRow("dc-set-race", "Race bar", "Your time in each zone against the target", () => g2RaceOn(), (on) => g2RaceSet(on)),
      move,
      switchRow("dc-set-aside", "Hide for game panels", "The step card and zone plan hide while your bag, skills, passive tree or world map is open", () => G2.opts.stepAside !== false, (on) => { setOpt("stepAside", on); post({ type: "g2stepaside", on: on !== false }); }),
      choiceRow("dc-set-stayup", "Stay Up", "The overlays stay on the game when you click another window. They hide when the game is minimised or a window covers them", [["on", "On"], ["off", "Off"]], () => (G2.opts.stayUp === false ? "off" : "on"), (v) => g3StayUp(v === "on", "Settings")),
      alphaRow("dc-set-alpha"),
      rec);

    const lev = panel("dc-guide", "Leveling Guide");
    const gear = rowOf("set-levelling"), voice = rowOf("set-voice");
    if (gear) {
      const l = gear.querySelector(".row-label"), n = gear.querySelector(".row-note");
      if (l) l.textContent = "Gear advice";
      if (n) n.textContent = "Copy a weapon, Flask or Charm (Ctrl+C) to see how it fits your level";
    }
    if (voice) fmWords(voice.querySelector(".row-note"), "Says the way to the exit as you enter a zone");
    put(lev, guideOnRow("dc-set-guide"), gear, voice);
    if (typeof voicePanel !== "undefined" && voicePanel) put(lev, voicePanel.pick.closest(".row"), voicePanel.vol.closest(".row"));

    const alerts = panel("dc-alerts", "Alerts");
    const whisper = rowOf("set-whisper"), sw = $("set-whisper"), vol = $("set-whisper-vol");
    const volRow = vol && vol.closest(".row"), sound = page.querySelector(".fm-whisper-pick"), list = page.querySelector(".fm-whisper-row");
    if (whisper) {
      const n = whisper.querySelector(".row-note");
      if (n) n.textContent = "A chime when someone whispers you. Reads only the game's log";
      if (sw && vol) { const inline = h("span", "dc-inline"); sw.before(inline); vol.setAttribute("aria-label", "Whisper volume"); inline.append(vol, sw); }
    }
    if (volRow) { volRow.classList.add("fm-dev-off"); kept.append(volRow); }
    put(alerts, whisper, sound && sound.closest(".row"), list);

    const lab = panel("dc-lab", "Labyrinth");
    put(lab, ...LAB_IDS.map(rowOf));

    const general = panel("dc-general", "General");
    const folder = rowOf("set-game-state"), choose = $("set-choose-folder"), discord = $("row-discord");
    if (choose) choose.classList.add("dc-poe1");
    put(general, rowOf("set-language"), folder);
    const mine = [game, lev, lab, alerts, general], ap = $("appearance-panel");
    [...page.querySelectorAll(":scope > .panel")].forEach((p) => {
      if (p === ap || mine.includes(p)) return;
      [...p.querySelectorAll(".row")].forEach((r) => { if (r !== discord) general.append(r); });
      p.remove();
    });
    if (discord) general.append(discord);
    const first = ap || page.querySelector(".page-head");
    if (first) first.after(game, lev, lab, alerts, general); else page.append(game, lev, lab, alerts, general);
    page.append(kept);

    const back = $("fm-overlay-back");
    if (back) {
      const words = () => { if (back.textContent === "Put the map back on the game") back.textContent = "Put the Overlays Back"; };
      new MutationObserver(words).observe(back, { childList: true, characterData: true, subtree: true });
      words();
      back.addEventListener("click", () => setTimeout(() => { DC.off = false; after(); }, 2100));
    }
    ["sp-ongame", "set-levelling", "set-voice"].forEach((id) => { const e = $(id); if (e) e.addEventListener("change", sync); });
  }

  function guidePage() {
    const page = $("page-guide"), on = $("guide-on");
    if (!page || !on || $("dc-g-start-over")) return;
    const first = on.closest(".panel");
    const gear = switchRow("dc-g-gear", "Gear advice", "Copy a weapon, Flask or Charm (Ctrl+C) to see how it fits your level", () => { const e = $("set-levelling"); return !!e && e.checked; },
      (v) => { const e = $("set-levelling"); if (e && e.checked !== v) { e.checked = v; e.dispatchEvent(new Event("change")); } });
    const spoken = switchRow("dc-g-voice", "Spoken directions", "Says the way to the exit as you enter a zone", () => { const e = $("set-voice"); return !!e && e.checked; },
      (v) => { const e = $("set-voice"); if (e && e.checked !== v) { e.checked = v; e.dispatchEvent(new Event("change")); } });
    first.append(gear, spoken);
    const more = h("button", "fm-does-link dc-more", "Step card, zone plan and overlay settings: Settings › On the game screen");
    more.type = "button";
    more.addEventListener("click", () => goTo("settings", "dc-game"));
    const over = h("div", "panel dc-over"), row = rowBase("dc-g-over", "Start over", "Clears every tick of this character's route"), b = h("button", "btn fm-small-btn", "Start Over");
    over.id = "dc-g-start-over";
    b.type = "button";
    b.addEventListener("click", () => {
      if (!G2.g) return;
      if (!G2.overArmed) { G2.overArmed = true; setTimeout(() => { G2.overArmed = false; sync(); }, 4000); sync(); return; }
      G2.overArmed = false; G2.at = null; g2Use(true);
      state.zone = null; state.zoneMiss = null; state.zsteps = []; state.zoneIdle = "Waiting for a zone";
      g2Keep(); G2.last = "?"; g2Redraw(); drawZone(); sendOverlay(); sync();
    });
    DC.sync.push(() => { b.textContent = G2.overArmed ? "Click Again to Clear Every Tick" : "Start Over"; });
    row.append(b); over.append(row);
    first.after(more, over);
  }
  g2DrawSettings = function () { const old = $("g2-settings"); if (old) old.remove(); guidePage(); };
  const drawGuideBase = drawGuide;
  drawGuide = function () { const out = drawGuideBase.apply(this, arguments); sync(); return out; };

  function goTo(pageId, id) {
    const nav = document.querySelector('.nav[data-page="' + pageId + '"]');
    if (nav) nav.click(); else showPage(pageId, "", "");
    const e = $(id), at = e && (e.closest(".row") || e);
    if (!at) return;
    at.scrollIntoView({ block: at === e && e.classList.contains("panel") ? "start" : "center" });
    at.classList.add("fm-flash");
    setTimeout(() => at.classList.remove("fm-flash"), 1600);
  }

  function menu() {
    const nav = $("nav");
    if (!nav || $("dc-nav-help")) return;
    const btn = (id) => document.querySelector('.nav[data-page="' + id + '"]');
    const make = (id, label, ids) => {
      const g = h("div", "group");
      g.id = id;
      g.append(h("div", "group-label", label));
      ids.map(btn).filter(Boolean).forEach((b) => { b.classList.remove("fm-tool"); g.append(b); });
      return g;
    };
    nav.append(make("dc-nav-help", "Help", ["support"]), make("dc-nav-system", "System", ["settings", "check", "about"]));
    const tools = $("fm-tools");
    if (tools) tools.classList.add("fm-dev-off");
  }
  (function reportButton() {
    const at = $("zone-title");
    if (!at || $("dc-report")) return;
    const b = h("button", "");
    b.id = "dc-report"; b.type = "button"; b.textContent = "Report A Problem";
    b.addEventListener("click", () => post({ type: "reportopen" }));
    at.after(b);
  })();
  function tabs() {
    if (typeof FM_TOOL_CRUMBS !== "object" || $("dc-tab-feedback")) return;
    FM_TOOL_CRUMBS.feedback = ["Help", "Support"];
    FM_TOOL_CRUMBS.ideas = ["Help", "Support"];
    FM_TOOL_OF.feedback = "support";
    const tab = (id, words, on) => { const b = h("button", "fm-help-tab" + (on ? " on" : ""), words); b.type = "button"; b.addEventListener("click", () => showPage(id, "Help", "Support")); return b; };
    ["support", "ideas"].forEach((id) => { const t = document.querySelector("#page-" + id + " > .fm-help-tabs"); if (t) t.append(tab("feedback", "Feedback", false)); });
    const fb = $("page-feedback");
    if (fb) {
      const t = h("div", "fm-help-tabs");
      t.id = "dc-tab-feedback";
      t.append(tab("support", "Problem", false), tab("ideas", "Idea", false), tab("feedback", "Feedback", true));
      fb.prepend(t);
      new MutationObserver(() => { if (fb.firstElementChild !== t) fb.prepend(t); }).observe(fb, { childList: true });
    }
  }
  const showPageBase = showPage;
  showPage = function (id) {
    const out = showPageBase.apply(this, arguments);
    const tool = typeof FM_TOOL_OF === "object" ? FM_TOOL_OF[id] : null;
    if (tool) { const b = document.querySelector('#nav .nav[data-page="' + tool + '"]'); if (b) b.classList.add("on"); }
    return out;
  };

  (function gameButtons() {
    const tag = $("fm-game-tag");
    if (!tag || $("dc-games")) return;
    const box = h("span", "mode-switch"), b = [["poe1", "PoE 1"], ["poe2", "PoE 2"]].map(([id, words]) => { const x = h("button", "mode", words); x.type = "button"; x.title = id === "poe1" ? "Path of Exile 1" : "Path of Exile 2"; x.addEventListener("click", () => { fmSetGame(id); post({ type: "fmzoneget", game: id }); }); box.append(x); return [id, x]; });
    box.id = "dc-games"; (document.querySelector("header.top .chips") || tag.parentNode).append(box);    tag.classList.add("fm-dev-off");
    const base = fmSetGame; let told = null;
    const show = () => { b.forEach(([id, x]) => x.classList.toggle("on", id === fmGame)); if (told !== fmGame) { told = fmGame; post({ type: "fmgameview", game: fmGame }); } };
    fmSetGame = function (game) { const was = fmGame, out = base.apply(this, arguments); show(); if (was !== fmGame) setTimeout(() => { try { after(); fmFirstRun(); if (fmGame === "poe1" && !state.zone) showPage("map", "Lab", "Today's Lab"); } catch (e) {  } }, 0); return out; };
    show();
  })();

  function tidy() {
    document.querySelectorAll("#nav .nav[data-page]").forEach((b) => { b.classList.toggle("fm-dev-off", !KEEP_PAGES.includes(b.dataset.page) && !(one() && POE1_PAGES.includes(b.dataset.page)) || one() && b.dataset.page === "gems"); });
    document.querySelectorAll("#nav .group").forEach((g) => {
      const items = [...g.querySelectorAll(".nav")];
      g.classList.toggle("fm-dev-off", items.length > 0 && items.every((b) => b.classList.contains("fm-dev-off")));
    });
    document.querySelectorAll("#page-guide .row").forEach((r) => {
      const l = r.querySelector(".row-label");
      if (l && l.textContent.trim() === "Start a new character") r.classList.add("fm-dev-off");
    });
    document.querySelectorAll("#page-settings > .panel").forEach((p) => {
      const rows = [...p.querySelectorAll(".row")];
      if (rows.length) p.classList.toggle("fm-dev-off", rows.every((r) => r.classList.contains("fm-dev-off") || r.classList.contains("hidden")));
    });
    const cur = typeof currentPage === "string" ? currentPage : "";
    const nav = cur && document.querySelector('#nav .nav[data-page="' + cur + '"]');
    if (nav && nav.classList.contains("fm-dev-off")) showPage("zone", "Lab", "Zones");
  }

  const DROP_CHECKS = ["game", "log", "lab", "fates", "stale", "options", "game2", "log2"];
  function checks2(list) {
    if (one()) return (list || []).filter((c) => c.id !== "game2" && c.id !== "log2");
    const out = [];
    if (DC.game) {
      out.push(DC.game.folder ? { id: "game2", name: "Path of Exile 2", state: "ok", text: "Found in " + DC.game.folder }
        : { id: "game2", name: "Path of Exile 2", state: "fail", text: "Not found yet. Start Path of Exile 2 once, then press Check again" });
      out.push(DC.game.log ? { id: "log2", name: "Game log", state: "ok", text: "Client.txt found" }
        : { id: "log2", name: "Game log", state: "fail", text: "Client.txt not found yet. The game makes it the first time it starts" });
    }
    (list || []).forEach((c) => { if (!DROP_CHECKS.includes(c.id)) out.push(c); });
    return out;
  }
  const checkBits = (list) => list.map((c) => (c.id === "game2" ? "game found" : c.id === "log2" ? "log found" : c.id === "window" ? String(c.pageText || c.text || "").split(",")[0].toLowerCase() : "")).filter(Boolean);
  const drawChecksBase = drawChecks;
  drawChecks = function (box, list) {
    const mine = checks2(list), bad = mine.filter((c) => c.state !== "ok"), page = !!box && box.id === "check-list";
    drawChecksBase(box, page ? bad : mine);
    if (!page || bad.length || !mine.length) return;
    const ok = h("div", "dc-all-set");
    ok.append(h("span", "check-mark", "✓"), h("span", "", "All set"), h("span", "m", checkBits(mine).map((b) => "· " + b).join(" ")));
    box.append(ok);
  };
  if (typeof fmStateWords === "function") {
    const wordsBase = fmStateWords;
    fmStateWords = function (m) {
      const mine = checks2(m.checks).map((c) => (c.id === "game2" ? Object.assign({}, c, { id: "game" }) : c.id === "log2" ? Object.assign({}, c, { id: "log" }) : c));
      return wordsBase(Object.assign({}, m, { checks: mine }));
    };
  }
  function after() {
    const m = DC.state;
    const label = $("set-game-state"), note = $("set-game-folder");
    if (label && !one()) label.textContent = "Game folder";
    if (note && !one()) note.textContent = !DC.game ? "" : DC.game.folder || "Not found yet. Start Path of Exile 2 once";
    const back = $("fm-overlay-back");
    if (back) back.classList.toggle("fm-dev-off", !DC.off);
    if (m) chips(m);
    tidy(); sync();
  }
  function chips(m) {
    const live = $("chip-live"), game = $("chip-game"), log = $("chip-log");
    const logOk = one() ? m.log !== false : DC.game ? !!DC.game.log : m.log !== false;
    if (game) game.classList.add("fm-dev-off");
    if (live) { live.classList.toggle("fm-dev-off", m.online !== false); if (m.online === false) { const s = live.querySelector(".fm-chip-short"); if (s) s.textContent = "Can't reach our server"; } }
    if (log) { log.classList.toggle("fm-dev-off", logOk); if (!logOk) { const s = log.querySelector(".fm-chip-short"); if (s) s.textContent = "Game log not found"; } }
  }

  if (typeof fmFirstRun === "function") {
    const firstBase = fmFirstRun;
    fmFirstRun = function () {
      const out = firstBase.apply(this, arguments), box = $("fm-first");
      if (box) {
        const walk = document.createTreeWalker(box, NodeFilter.SHOW_TEXT);
        for (let n = walk.nextNode(); n; n = walk.nextNode()) { if (!one() && /[Ss]tart Path of Exile$/.test(n.nodeValue)) n.nodeValue += " 2"; }
      }
      return out;
    };
    try { fmFirstRun(); } catch (e) {  }
  }

  function welcome() {
    const box = $("welcome");
    if (!box) return;
    const l = box.querySelector(".welcome-lead");
    if (l && l.textContent.includes("Labyrinth")) l.textContent = "The layout of every campaign zone, the moment you enter it, and the next step of the route, right on your game screen";
    box.querySelectorAll(".wl-step").forEach((s) => {
      const b = s.querySelector("b"), n = s.querySelector("span");
      if (b && b.textContent === "Start Path of Exile") b.textContent = "Start Path of Exile 2";
      if (n && n.textContent === "Its plan shows top right") n.textContent = "Its plan shows on your game screen";
    });
    const card = box.querySelector(".md-overlay .md-card"), plan = box.querySelector(".md-plan");
    if (card) card.classList.add("fm-dev-off");
    if (plan && !plan.dataset.dc) { plan.dataset.dc = "1"; plan.addEventListener("error", () => plan.classList.add("hidden")); plan.src = "extra/welcome-plan-dev.png"; }
  }

  function pages() {
    const race = document.querySelector("#page-splits .fm-pace-row");
    if (race) {
      const n = race.querySelector(".row-note"), o = race.querySelector('option[value=""]');
      if (n) n.textContent = "Race your act times against a real run instead of your own best";
      if (o) o.textContent = "Your best run";
    }
    const clock = rowOf("sp-ongame");
    if (clock) { const l = clock.querySelector(".row-label"), n = clock.querySelector(".row-note"); if (l) l.textContent = "Run clock"; if (n) n.textContent = "The act and run time, in its own small overlay"; }
    const acts = $("sp-acts"), runs = $("sp-runs");
    if (acts && runs && runs.closest(".panel") !== acts.closest(".panel")) {
      const from = runs.closest(".panel"), to = acts.closest(".panel"), t = to.querySelector(".panel-title");
      if (t) t.textContent = "Acts and runs";
      to.append(runs);
      if (from) from.remove();
    }
    const build = document.querySelector("#page-build .lead");
    if (build) build.textContent = "Paste your Path of Building code. Your build is kept on this PC";
    const fate = document.querySelector('#page-check [data-i18n="page.check.fate_cards.label"]');
    if (fate && fate.closest(".point")) fate.closest(".point").classList.add("dc-poe1");
    const about = $("page-about");
    if (about && !$("dc-about-welcome")) {
      const by = (key) => about.querySelector('[data-i18n="' + key + '"]');
      const why = by("page.about.sends.note");
      if (why && !why.parentElement.querySelector(".row-label")) why.before(h("span", "row-label", "Why"));
      const loot = by("page.about.loot_from_fate_bosses.label");
      if (loot && loot.closest(".point")) loot.closest(".point").classList.add("dc-poe1");
      fmWords(by("page.about.problems_it_runs_into.note"), "What went wrong, the version, your screen size and Windows version. Never chat or names");
      fmWords(by("page.about.how_much_its_used.note"), "How many zones and runs you play. Just the numbers");
      about.querySelectorAll(".point .row-note").forEach((n) => { if (n.textContent.includes(" (like Alva or Niko)")) n.textContent = n.textContent.replace(" (like Alva or Niko)", ""); });
      const link = about.querySelector(".fm-about-does");
      if (link) {
        link.textContent = "What it reads and sends";
        const again = h("button", "fm-does-link fm-about-does", "Show the Welcome Again");
        again.type = "button"; again.id = "dc-about-welcome";
        again.addEventListener("click", () => post({ type: "rewelcome" }));
        const pair = h("div", "dc-about-links");
        link.before(pair);
        pair.append(link, again);
      }
    }
  }

  function does() {
    const page = $("page-does");
    if (!page || $("dc-does-reads")) return;
    const point = (yes, label, note) => {
      const p = h("div", "point" + (yes ? " yes" : " no")), t = h("span", "row-text");
      t.append(h("span", "row-label", label), h("span", "row-note", note));
      p.append(h("span", "point-mark", yes ? "✓" : "✕"), t);
      return p;
    };
    const link = (text, act) => { const a = h("button", "fm-does-link", text); a.type = "button"; a.addEventListener("click", act); return a; };
    const item = (label, short, details, switches) => {
      const p = point(true, label, short), n = p.querySelector(".row-note"), more = h("span", "fm-does-more hidden", details || ""), links = h("span", "fm-does-links");
      if (details) { const d = link("Details", () => { const shut = more.classList.toggle("hidden"); d.textContent = shut ? "Details" : "Hide details"; }); links.append(d); }
      (switches || []).forEach(([words, pageId, id]) => links.append(link(words, () => goTo(pageId, id))));
      if (links.children.length) n.after(links);
      (links.isConnected ? links : n).after(more);
      return p;
    };
    const group = (id, title, ...items) => { const p = h("div", "panel"); p.id = id; p.append(h("div", "panel-title", title), ...items); return p; };
    const lead = page.querySelector(".lead");
    if (lead) { lead.removeAttribute("data-i18n"); lead.textContent = "The plan of every zone and map you enter, and a leveling guide. It follows your game from its log and never touches the game"; }
    const reads = group("dc-does-reads", "Reads",
      item("The game's log file", "Which zone you're in, its seed and layout fingerprint, and what the guide ticks its steps from",
        "Only the lines the game writes as you play: zones, level ups, quest rewards, a boss speaking, a death. Chat lines are skipped, except whispers to you while the Whisper alert is on: they chime and go on a list in Settings for this session only, never saved or sent",
        [["Whisper alert setting", "settings", "set-whisper"]]),
      item("The game's screen, when you press a key, click or turn the wheel", "Your place on the map, your level and skills, the boss bar, which windows are open, and the characters on your login list",
        "At most one look for each press, click or wheel turn, and never without one. To know when you press, First Mate hears key presses, mouse clicks and wheel turns while it runs: which key, never what you type, and nothing of it is kept or sent except the names of the last game keys in its own log. In Path of Exile 1, the Fate Cards key reads the Fate cards, a Fate boss's loot or Alva's temple. Pictures stay on this PC unless you send a problem report"),
      item("The game's settings file", "Your keys and how big the game's menus are. It's only read, never changed", ""),
      item("Items you copy (Ctrl+C), only the text", "While the game is in front: what your build can cut an uncut gem into, and what a rune or soul core gives",
        "Nothing about the item is sent"),
      item("Gear advice: your level and the gear you copy", "From the log's level ups and your Ctrl+C copies, kept on this PC",
        "A weapon you copy twice (or the first one) is saved as yours to compare others with, and the Life Flask you copy last is saved, so the guide can say when they fall behind your level. The character's name from its level ups keeps each character's own place in the guide. None of it is sent, but a problem report's picture can show the name",
        [["Gear advice setting", "settings", "set-levelling"]]),
      item("The build code you paste", "On the Build page. It's opened and kept on this PC, nothing about the build is sent", "A pobb.in link is fetched from pobb.in to get its code. No other link is opened"),
      item("Your Path of Exile 2 Build Planner files", "To list your builds on the Build page. Only read, kept on this PC",
        "The .build files in Documents\My Games\Path of Exile 2, read when First Mate starts. That folder is watched for new .build files so the list stays current. Nothing else in it is opened, and nothing about them is sent"));
    const sendsTo = group("dc-does-sends", "Sends to us",
      item("Each zone's layout details, to build its plan", "And gets the plan back",
        "The zone's area, level, seed, layout fingerprint, the map's size and the game build, the league NPCs heard in it and your map ticks. With it, the app's version and install number. Also usage counts, and once after installing, that it's a new install and which download it came from"),
      item("How you play, tied to your Discord account", "Your zones and the path you walk, your guide steps, who you meet, boss fights, deaths, level-ups, gems and passives",
        "Also how long steps and fights took, how steps were ticked, quest rewards, when the arrow was hidden and why, when the game marks you as away, your class, the game's language, your game window's size and the app's version. Never your chat, your character's name or a picture. We use it to build and fix the guide"),
      item("In Path of Exile 1: Fate boss loot, Fate card counts and lab runs", "The loot you record, how many cards it framed, and each lab run's difficulty, length and whether you finished it", ""),
      item("A wrong plan or guide step you report", "The zone or step, and what you type", "Only when you press one of the report buttons"),
      item("What you ask in Support chat", "Your questions, with the end of First Mate's log and your setup, so it can answer",
        "The log names the game keys you pressed last. If you use the microphone, your words are turned into text on this PC, with a speech tool First Mate downloads once from us. The sound itself is sent only with a problem report you talk into"),
      item("What went wrong, when First Mate breaks", "By itself: the error, the app's version and a few facts about it", ""),
      item("A line for the voice to say", "When there's no recording of it yet. The words and the app's install number", ""),
      item("Problem reports you send", "A picture of the game, First Mate's log, what you type, and your voice if you press Talk",
        "Only when you press Report a Problem or send one from Support. Another player's name can be in the picture"),
      item("Your Discord id, name and roles in our server, from signing in", "So we know whose copy it is. Signing in adds you to our Discord. Never your password"));
    const also = group("dc-does-also", "Also",
      item("Shows overlays on top of the game", "The zone plan and the step card, in their own windows over the game", "", [["Overlay settings", "settings", "dc-game"]]));
    const no = group("dc-does-never", "What it never does",
      point(false, "Touch the game", "It never reads the game's memory or changes its files"),
      point(false, "Press keys or click for you", ""),
      point(false, "Send the game's log, your chat or your game account", ""),
      point(false, "Sell your data", ""));
    const head = page.querySelector(".page-head");
    [...page.children].forEach((c) => { if (c !== head) c.remove(); });
    page.append(reads, sendsTo, also, no);
    setTimeout(() => {
      const why = document.querySelector('#page-about [data-i18n="page.about.sends.note"]'), panel = why && why.closest(".panel");
      if (!panel) return;
      panel.id = "dc-about-sends";
      panel.querySelectorAll(".point").forEach((p) => p.remove());
      sendsTo.querySelectorAll(".point").forEach((p) => {
        const c = p.cloneNode(true);
        c.querySelectorAll(".fm-does-links").forEach((e) => e.remove());
        c.querySelectorAll(".fm-does-more").forEach((e) => { if (e.textContent) e.classList.remove("hidden"); else e.remove(); });
        panel.append(c);
      });
    }, 0);
  }

  const TITLE = {
    "Move overlays": "Move Overlays", "Wrong exit": "Wrong Exit", "Wrong layout": "Wrong Layout",
    "Look again": "Look Again", "Use this build": "Use This Build",
    "Make run card": "Make Run Card", "Check now": "Check Now", "Check again": "Check Again", "Show the welcome again": "Show the Welcome Again",
    "Start over": "Start Over", "In this window only": "In This Window Only", "On the game": "On the Game", "Fixed size": "Fixed Size", "Fits the zone": "Fits the Zone",
    "Click again to clear every tick": "Click Again to Clear Every Tick", "Put the overlays back": "Put the Overlays Back", "Put the map back on the game": "Put the Overlays Back",
  };
  let titleQueued = false;
  function titleCase() {
    titleQueued = false;
    document.querySelectorAll("button").forEach((b) => {
      if (b.childElementCount) return;
      const to = TITLE[b.textContent];
      if (to) b.textContent = to;
      if (b.dataset.label && TITLE[b.dataset.label]) b.dataset.label = TITLE[b.dataset.label];
    });
  }
  new MutationObserver(() => { if (!titleQueued) { titleQueued = true; requestAnimationFrame(titleCase); } })
    .observe(document.body, { childList: true, subtree: true, characterData: true });
  titleCase();

  welcome(); setTimeout(welcome, 800); setTimeout(welcome, 3000);
  ["chip-live", "chip-game", "chip-log"].forEach((id) => { const c = $(id); if (c) c.classList.add("fm-dev-off"); });
  const safe = (f) => { try { f(); } catch (e) { console.error(e); } };
  [menu, tabs, layout, zoneTools, guidePage, pages, does, after].forEach(safe);
  setTimeout(() => { [guidePage, pages, after].forEach(safe); }, 800);
  setTimeout(() => { [guidePage, pages, after].forEach(safe); }, 3000);
  if (window.chrome && window.chrome.webview) {
    window.chrome.webview.addEventListener("message", (e) => {
      const m = e.data;
      if (!m) return;
      if (m.type === "fmdevgame") {
        DC.game = { folder: typeof m.folder === "string" && m.folder ? m.folder : "", log: m.log === true };
        if (DC.state) { safe(() => drawChecks($("check-list"), DC.state.checks || [])); safe(() => drawChecks($("welcome-checks"), DC.state.checks || [])); if (typeof fmStateWords === "function") safe(() => fmStateWords(DC.state)); }
        safe(after);
      } else if (m.type === "fmdevoff") { DC.off = m.off === true; safe(after); }
      else if (m.type === "state") { DC.state = m; setTimeout(() => safe(after), 0); }
      else if (m.type === "area" || m.type === "fmlevelling" || m.type === "fmsplits2" || m.type === "g2keys") setTimeout(() => { safe(tidy); sync(); }, 0);
      if (m.type === "area" && m.game === "poe2" && fmGame === "poe2" && typeof currentPage === "string" && currentPage !== "zone") {
        const nav = document.querySelector('#nav .nav[data-page="zone"]');
        if (nav) nav.click(); else showPage("zone", "Lab", "Zones");
      }
    });
  }
})();

var fmPlanBox = (function () { try { const v = parseFloat(localStorage.getItem("fmPlanBox")); return v >= 0.4 && v <= 1.4 ? v : 0.7; } catch (e) { return 0.7; } })();
let fmPlanZoom = { k: 1, x: 0, y: 0 }, fmPlanPan = { x: 0, y: 0 };
function fmPlanWheelApply(c) {
  c.style.transformOrigin = fmPlanZoom.x + "px " + fmPlanZoom.y + "px";
  const pan = fmPlanPan.x || fmPlanPan.y ? "translate(" + fmPlanPan.x + "px, " + fmPlanPan.y + "px) " : "";
  c.style.transform = pan + (fmPlanZoom.k > 1.001 ? "scale(" + fmPlanZoom.k + ")" : "");
}
function fmPlanWheelReset() { fmPlanZoom = { k: 1, x: 0, y: 0 }; fmPlanPan = { x: 0, y: 0 }; const c = $("zone-plan"); if (c) fmPlanWheelApply(c); }
(function fmPlanWheel() {
  const hook = () => {
    const c = $("zone-plan");
    if (!c || c.dataset.wheel) return;
    c.dataset.wheel = "1";
    if (c.parentElement && !c.parentElement.classList.contains("dc-plan-frame")) { const f = document.createElement("div"); f.className = "dc-plan-frame"; c.before(f); f.append(c); }
    c.addEventListener("wheel", (e) => {
      e.preventDefault();
      const r = c.getBoundingClientRect(), k0 = fmPlanZoom.k;
      const k = Math.max(1, Math.min(4, k0 * (e.deltaY < 0 ? 1.15 : 1 / 1.15)));
      if (k === k0) return;
      const px = (e.clientX - r.left) / k0, py = (e.clientY - r.top) / k0;
      const o = fmPlanZoom, nx = (o.x * (1 - k0) + px * (k0 - k)) / (1 - k), ny = (o.y * (1 - k0) + py * (k0 - k)) / (1 - k);
      fmPlanZoom = k <= 1.001 ? { k: 1, x: 0, y: 0 } : { k, x: nx, y: ny };
      if (k <= 1.001) fmPlanPan = { x: 0, y: 0 };
      fmPlanWheelApply(c);
    }, { passive: false });
    let drag = null;
    c.addEventListener("mousedown", (e) => { if (e.button === 0) drag = { x: e.clientX, y: e.clientY, px: fmPlanPan.x, py: fmPlanPan.y, moved: false }; });
    window.addEventListener("mousemove", (e) => {
      if (!drag) return;
      const dx = e.clientX - drag.x, dy = e.clientY - drag.y;
      if (!drag.moved && Math.hypot(dx, dy) < 5) return;
      if (fmPlanZoom.k <= 1.001) return;
      drag.moved = true; c.style.cursor = "grabbing";
      const fw = c.offsetWidth * fmPlanZoom.k / 2, fh = c.offsetHeight * fmPlanZoom.k / 2;
      fmPlanPan = { x: Math.max(-fw, Math.min(fw, drag.px + dx)), y: Math.max(-fh, Math.min(fh, drag.py + dy)) }; fmPlanWheelApply(c);
    });
    window.addEventListener("mouseup", () => { if (drag && drag.moved) { post({ type: "g2log", text: "Zones page: plan moved " + Math.round(fmPlanPan.x) + "," + Math.round(fmPlanPan.y) + " px in its frame" }); c.dataset.dragged = "1"; setTimeout(() => { delete c.dataset.dragged; }, 80); } drag = null; c.style.cursor = ""; });
    c.addEventListener("click", (e) => { if (c.dataset.dragged) { e.stopImmediatePropagation(); e.preventDefault(); } }, true);
  };
  hook();
  let zoneWas = "";
  setInterval(() => { hook(); const k = typeof state === "object" && state && state.zone ? (state.zone.seed || "") + "|" + ((state.zone.data || {}).area || "") : ""; if (k !== zoneWas) { zoneWas = k; fmPlanWheelReset(); } }, 1000);
})();
var fmPlanWin = (function () { try { return localStorage.getItem("fmPlanWin") === "fit" ? "fit" : "fixed"; } catch (e) { return "fixed"; } })();
function fmPlanWinSet(v) {
  fmPlanWin = v === "fit" ? "fit" : "fixed";
  try { localStorage.setItem("fmPlanWin", fmPlanWin); } catch (e) {  }
  post({ type: "g2log", text: "Zones page: plan box " + (fmPlanWin === "fit" ? "fits the zone" : "fixed") });
  fmPlanWheelReset();
  if (typeof state === "object" && state && state.zone && typeof drawZone === "function") drawZone();
  fmPlanTownBox();
}
var fmPlanLastH = 0;
function fmPlanTownBox() {
  const idle = $("zone-idle"), c = $("zone-plan");
  document.body.classList.toggle("dc-plan-fits", fmPlanWin === "fit");
  if (!idle) return;
  if (c && !c.classList.contains("hidden") && c.offsetHeight > 0) fmPlanLastH = c.offsetHeight;
  const keep = fmPlanWin === "fixed" && !fmPlanMaxed && fmPlanLastH > 0 && !(typeof state === "object" && state && state.zone);
  idle.classList.toggle("dc-zone-idle-box", keep);
  idle.style.height = keep ? fmPlanLastH + "px" : "";
}
(function fmPlanCorner() {
  let drag = null;
  const hook = () => {
    const c = $("zone-plan"), f = c && c.parentElement;
    if (!f || !f.classList.contains("dc-plan-frame") || f.querySelector(".dc-plan-corner")) return;
    const k = document.createElement("div"); k.className = "dc-plan-corner"; k.title = "Drag to resize"; f.append(k);
    k.addEventListener("mousedown", (e) => { if (e.button !== 0) return; e.preventDefault(); e.stopPropagation(); drag = { y: e.clientY, box: fmPlanBox, w: c.getBoundingClientRect().width || 1 }; });
  };
  let t = 0;
  window.addEventListener("mousemove", (e) => {
    if (!drag) return;
    fmPlanBox = Math.max(0.4, Math.min(1.4, drag.box + (e.clientY - drag.y) / drag.w));
    if (!t) t = setTimeout(() => { t = 0; if (typeof state === "object" && state && state.zone) drawZone(); }, 60);
  });
  window.addEventListener("mouseup", () => {
    if (!drag) return;
    drag = null;
    try { localStorage.setItem("fmPlanBox", String(fmPlanBox)); } catch (e) {  }
    post({ type: "g2log", text: "Zones page: plan box resized by its corner to " + Math.round(fmPlanBox * 100) + "% of its width" });
    if (typeof state === "object" && state && state.zone) drawZone();
    fmPlanTownBox();
  });
  setInterval(() => { hook(); fmPlanTownBox(); }, 1000);
})();
function fmPlanBoxStep(dir) {
  fmPlanBox = dir === 0 ? 0.7 : Math.max(0.4, Math.min(1.4, Math.round((fmPlanBox + dir * 0.06) * 100) / 100));
  try { localStorage.setItem("fmPlanBox", String(fmPlanBox)); } catch (e) {  }
  if (typeof state === "object" && state && state.zone) { drawZone(); sendOverlay(); }
}
var fmPlanMaxed = false;
function fmPlanMax(on) {
  fmPlanMaxed = !!on;
  const c = $("zone-plan"), panel = c && c.closest(".panel"), b = $("dc-zone-max");
  if (panel) panel.classList.toggle("dc-plan-max", fmPlanMaxed);
  document.body.classList.toggle("dc-plan-maxed", fmPlanMaxed);
  if (b) { b.textContent = fmPlanMaxed ? "Restore" : "Maximize"; b.title = fmPlanMaxed ? "Back to the usual size" : "The zone plan fills the window"; b.setAttribute("aria-label", b.title); }
  fmPlanWheelReset();
  if (typeof state === "object" && state && state.zone && typeof drawZone === "function") { drawZone(); setTimeout(() => { if (fmPlanMaxed && state.zone) drawZone(); }, 120); }
  post({ type: "g2log", text: "Zones page: plan " + (fmPlanMaxed ? "maximized in a " + window.innerWidth + "x" + window.innerHeight + " window, " + (fmPlanWin === "fit" ? "Fits" : "Fixed") : "restored") });
}
window.addEventListener("keydown", (e) => { if (e.key === "Escape" && fmPlanMaxed) { e.preventDefault(); fmPlanMax(false); } });
window.addEventListener("resize", () => { if (fmPlanMaxed && typeof state === "object" && state && state.zone && typeof drawZone === "function") drawZone(); });
function fmPlanMaxShape() {
  const c = $("zone-plan"), panel = c && c.closest(".panel"), title = panel && panel.querySelector(".panel-title");
  const f = c && c.parentElement;
  if (f && f.classList.contains("dc-plan-frame") && f.clientWidth > 100 && f.clientHeight > 100) return f.clientHeight / f.clientWidth;
  const w = Math.max(200, window.innerWidth - 32), h = Math.max(200, window.innerHeight - 32 - (title ? title.offsetHeight + 12 : 48));
  return h / w;
}
if (window.fmDev && typeof fmPlanHeight === "function") {
  const fmPlanHeightFits = fmPlanHeight;
  fmPlanHeight = function (c, bw, bh) {
    if (fmPlanMaxed) return Math.max(300, Math.round(c.width * fmPlanMaxShape()));
    if (fmPlanWin === "fit") return fmPlanHeightFits(c, bw, bh);
    const want = Math.round(c.width * fmPlanBox), box = c.getBoundingClientRect(), content = c.closest(".content");
    if (!(box.width > 0)) return Math.max(300, want);
    const top = box.top + (content ? content.scrollTop : 0) + window.scrollY;
    const room = window.innerHeight - top - 110;
    return Math.max(300, Math.min(want, Math.round(Math.max(260, room) * c.width / box.width)));
  };
  let fmPlanResize = 0, fmPlanWinWas = "";
  window.addEventListener("resize", () => {
    clearTimeout(fmPlanResize);
    fmPlanResize = setTimeout(() => {
      const now = window.innerWidth + "x" + window.innerHeight;
      if (now === fmPlanWinWas || fmPlanMaxed) return;
      fmPlanWinWas = now;
      if (typeof state === "object" && state && state.zone && typeof drawZone === "function") { drawZone(); post({ type: "g2log", text: "Zones page: plan refitted for a " + now + " window" }); }
    }, 200);
  });
}

if (typeof drawZone === "function") {
  const fmDrawZoneBase = drawZone;
  drawZone = function () {
    const r = fmDrawZoneBase.apply(this, arguments);
    const sub = $("zone-sub");
    const words = sub ? sub.textContent.replace(/^ · /, "").replace(/(^| · )([a-z])/g, (_, a, b) => a + b.toUpperCase()) : "";
    if (sub && sub.textContent !== words) sub.textContent = words;
    return r;
  };
}
(function fmStill() {
  const root = document.documentElement;
  let t = 0;
  const still = () => root.classList.add("fm-still");
  const wake = () => { if (!document.hasFocus()) return; root.classList.remove("fm-still"); clearTimeout(t); t = setTimeout(still, 20000); };
  addEventListener("blur", still);
  for (const e of ["focus", "pointermove", "pointerdown", "keydown", "wheel"]) addEventListener(e, wake, { passive: true });
  if (document.hasFocus()) wake(); else still();
})();

const fmEntryFrom = {};
function fmEntryName(id) {
  try {
    const r = (typeof G2 !== "undefined" && G2.route) || window.fmRoute2;
    const j = r && (r.jobs || []).find((x) => x.zone === id && x.zoneName);
    return j ? j.zoneName : "";
  } catch (e) { return ""; }
}
function fmEntryNorm(s) { return String(s || "").toLowerCase().replace(/^the\s+/, "").replace(/[^a-z0-9]+/g, " ").trim(); }
function fmEntryAlias(a) {
  try { return (typeof G2 !== "undefined" && G2.route && G2.route.alias && G2.route.alias[a]) || a; } catch (e) { return a; }
}
function fmEntryPoe2(d) { return typeof g2Poe2 === "function" ? g2Poe2() : /^(G|P)\d/.test((d && d.area) || ""); }
function fmEntryDoor(d, z, exits) {
  if (!fmEntryPoe2(d)) return exits.find((e) => e.to && e.to === z.from) || null;
  const area = d.area || "";
  let from = (z && z.from) || "";
  if (from && from !== area && typeof G2 !== "undefined" && G2.zoneBy === "waypoint") { fmEntryFrom[area] = ""; return null; }
  if (from && from !== area) fmEntryFrom[area] = from;
  else from = fmEntryFrom[area] || "";
  if (!from) return null;
  return fmDoorTo(d, from);
}
function fmDoorTo(d, from) {
  const doors = (d.exits || []).filter((e) => e.kind === "Entrance");
  const byId = doors.find((e) => e.to && (e.to === from || fmEntryAlias(e.to) === fmEntryAlias(from)));
  if (byId) return byId;
  const name = fmEntryNorm(fmEntryName(from) || fmEntryName(fmEntryAlias(from)));
  if (!name) return null;
  return doors.find((e) => fmEntryNorm(e.toName) === name || fmEntryNorm(e.words) === name) || null;
}
function fmEntryAgain(d) {
  try {
    if (!fmEntryPoe2(d) || typeof g2StartAt !== "function") return null;
    const k = g2StartAt((d.marks || []).map((m) => ({ n: m.n, x: m.x, y: m.y, toName: m.name })));
    fmStart.why = k ? k.why : "";
    return k ? [k.x, k.y] : null;
  } catch (e) { return null; }
}
const fmStart = { why: "", said: "" };
function fmStartSay(d, s) {
  try {
    if (!fmEntryPoe2(d) || !G2.g || !G2.g.state.here) return;
    const here = G2.g.state.here, key = here.area + "|" + here.seed, sig = key + "|" + ((G2.g.state.zones[key] || {}).n || 0);
    if (sig === fmStart.said || fmEntryAlias(d.area) !== here.area) return;
    fmStart.said = sig;
    const way = s.again ? fmStart.why : s.entry ? "the door from " + (s.entry.toName || s.entry.to || "the zone before") : s.back ? "his last known place" : s.beach ? "the beach" : s.wayIn ? "the Waypoint" : s.startPoint ? "the zone's entrance, nothing known in this copy" : "none";
    post({ type: "g2log", text: "Zone plan start: " + way + " (in by " + (G2.inBy || "not known") + ", " + key + ")" });
    fmDoorStart(d, s, way);
  } catch (e) {  }
}
const fmCp = {};
function fmDoorStart(d, s, way) {
  const key = d.area + "|" + state.zone.seed, n = fmMapVisit(d), by = G2.inBy || "", again = state.zone.from && state.zone.from === d.area, kept = fmMapSpot();
  let at = null, why = "";
  if (again) { at = fmCp[key]; why = "the last checkpoint"; }
  else if (kept) { if (by === "portal") { at = kept; why = "his Portal"; } }
  else if (by === "waypoint") { const w = (d.marks || []).concat(d.ways || []).find((k) => /^waypoint/i.test(k.name || "")); if (w) { at = [w.x, w.y]; why = "the Waypoint"; } }
  else if (by === "door" ? s.entry : by && n <= 1 && (s.entry || s.startPoint)) { const k = s.entry || s.startPoint; at = [k.x, k.y]; why = way; }
  if (!at) return;
  if (!kept) fmSpots[key] = { x: at[0], y: at[1], n, been: {}, t: Date.now(), deep: 0 };
  post({ type: "mapstart", area: d.area, seed: +state.zone.seed, x: Math.round(at[0]), y: Math.round(d.fmUp ? d.bh * d.step - at[1] : at[1]), why });
}
function fmFloorLinks(d, fl) {
  if (d.fmLinks) return d.fmLinks;
  const parts = zoneParts(d, fl), w = {};
  (d.exits || []).forEach((e) => { if (e.kind === "Teleport" && !e.leads && e.n > 0 && !w[e.n]) w[e.n] = e; });
  const out = [];
  Object.keys(w).map(Number).filter((n) => n % 2 && w[n + 1]).forEach((n) => {
    const a = w[n], b = w[n + 1], pa = fmPartAt(fl, parts, [a.x, a.y]), pb = fmPartAt(fl, parts, [b.x, b.y]);
    if (pa && pb && pa !== pb) out.push({ a: [a.x, a.y], b: [b.x, b.y], pa, pb, n }, { a: [b.x, b.y], b: [a.x, a.y], pa: pb, pb: pa, n: -n });
  });
  return (d.fmLinks = out);
}
function fmSameName(a, b) { const n = (s) => String(s || "").toLowerCase().replace(/^the /, "").trim(); return !!n(a) && n(a) === n(b); }
function fmPartAt(fl, parts, p) {
  const fx = Math.round(p[0] / fl.step), fy = Math.round(p[1] / fl.step);
  for (let r = 0; r < 25; r++) for (let y = fy - r; y <= fy + r; y++) for (let x = fx - r; x <= fx + r; x++) if (fl.at(x, y)) return parts.lab[y * fl.w + x];
  return 0;
}
function fmDoorGap(d, fl, parts, links, at, to) {
  const key = at + "|" + to, all = d.fmDoors = d.fmDoors || {};
  if (key in all) return all[key];
  all[key] = null;
  if (parts.sizes[at] < 700 || parts.sizes[to] < 700 || links.some((k) => k.pb === to)) return null;
  const w = fl.w, lab = parts.lab; let best = 101;
  for (let y = 0; y < fl.h; y++) for (let x = 0; x < w; x++) {
    const c = y * w + x;
    if (lab[c] !== to || (lab[c - 1] === to && lab[c + 1] === to && lab[c - w] === to && lab[c + w] === to)) continue;
    for (let j = Math.max(0, y - 10); j <= Math.min(fl.h - 1, y + 10); j++) for (let i = Math.max(0, x - 10); i <= Math.min(w - 1, x + 10); i++) {
      const dd = (i - x) * (i - x) + (j - y) * (j - y);
      if (dd < best && lab[j * w + i] === at) { best = dd; all[key] = { a: [i * fl.step, j * fl.step], b: [x * fl.step, y * fl.step] }; }
    }
  }
  return all[key];
}
const fmZonePathBase = zonePath;
function fmHops(d, a, b) {
  const fl = zoneFloor(d), parts = zoneParts(d, fl), links = fmFloorLinks(d, fl), at = fmPartAt(fl, parts, a), to = fmPartAt(fl, parts, b), n = { [at]: 0 }, q = [at];
  if (!at || !to) return -1;
  while (q.length) { const p = q.shift(); links.forEach((k) => { if (k.pa === p && !(k.pb in n)) { n[k.pb] = n[p] + 1; q.push(k.pb); } }); }
  return to in n ? n[to] : -1;
}
function fmAtStairs() {
  try {
    const d = state.zone && state.zone.data, p = state.zpath || [], l = p[p.length - 1], e = (state.zchainAt || [])[0];
    if (!d || !/^G(3_12|1_15)$/.test(d.area) || !l || !e || !fmMapSpot() || Math.hypot(e.x - l[0], e.y - l[1]) < 150) return null;
    return (d.fmLinks || []).some((k) => Math.hypot(k.a[0] - l[0], k.a[1] - l[1]) < 60) ? l : null;
  } catch (e) { return null; }
}
function fmFloorPiece(path) { const i = fmMapSpot() ? path.findIndex((p) => p.gap) : -1; return i > 1 ? path.slice(0, i) : path; }
zonePath = function (fl, field, from) {
  try {
    const d = state.zone && state.zone.data, s = field.snap(from);
    if (fl.real && d && d.fl === fl && s && field.next[s[1] * fl.w + s[0]] === -2) {
      const links = fmFloorLinks(d, fl), parts = zoneParts(d, fl), at = fmPartAt(fl, parts, from), goal = field.next.indexOf(-1), to = goal >= 0 ? parts.lab[goal] : 0;
      const via = { [at]: null }, q = [at];
      while (q.length && !(to in via)) { const p = q.shift(); links.forEach((k) => { if (k.pa === p && !(k.pb in via)) { via[k.pb] = k; q.push(k.pb); } }); }
      if (at && to && at !== to && via[to]) {
        const hops = [];
        for (let p = to; via[p]; p = via[p].pa) hops.unshift(via[p]);
        let out = [], cur = from;
        hops.forEach((k) => { const leg = fmZonePathBase(fl, zoneField(fl, k.a, zoneKey() + "|stairs" + k.n), cur); if (out.length && leg.length) leg[0].gap = 1; out = out.concat(leg); cur = k.b; });
        const last = fmZonePathBase(fl, field, cur);
        if (last.length) { last[0].gap = 1; return out.concat(last); }
      }
      const door = fmEntryPoe2(d) && at && to && at !== to ? fmDoorGap(d, fl, parts, links, at, to) : null;
      if (door) {
        const a = fmZonePathBase(fl, zoneField(fl, door.a, zoneKey() + "|door" + at + "|" + to), from), b = fmZonePathBase(fl, field, door.b);
        if (a.length && b.length) { b[0].gap = 1; return a.concat(b); }
      }
      if (fmEntryPoe2(d) && at && to && at !== to) { const p = fmZonePathBase(fl, field, from); let n = 0; for (const v of parts.lab) if (v === at) n++; return p.length && ((n < 700 && !links.some((k) => k.pa === at)) || Math.hypot(p[0][0] - from[0], p[0][1] - from[1]) <= 200) ? p : []; }
    }
  } catch (e) {  }
  return fmZonePathBase(fl, field, from);
};
fmOvPath = function (pts) {
  const out = [];
  pts.forEach((p, i) => { const l = out[out.length - 1], n = pts[i + 1]; if (!l || p.gap || (n && n.gap) || i === pts.length - 1 || Math.hypot(p[0] - l[0], p[1] - l[1]) > 3) out.push(p); });
  return out;
};
function fmWayInOk(d, z) {
  if (!fmEntryPoe2(d)) return !(/^MapWorlds/.test(d.area || "") && (d.starts || []).some((s) => s.on !== false));
  if (z && z.from && z.from === d.area) return false;
  try { return typeof G2 !== "undefined" && G2.zoneBy === "waypoint"; } catch (e) { return false; }
}
const fmSpots = (() => { try { return JSON.parse(localStorage.getItem("fmSpots") || "{}") || {}; } catch (e) { return {}; } })();
function fmMapVisit(d) { try { const a = fmEntryAlias(d.area), z = G2.g.state.zones[a + "|" + state.zone.seed]; return (z && z.n) || 0; } catch (e) { return 0; } }
function fmMapSpot() {
  const d = state.zone && state.zone.data;
  if (!d || !fmEntryPoe2(d)) return null;
  const key = d.area + "|" + state.zone.seed, s = fmSpots[key];
  if (!s) return null;
  const n = fmMapVisit(d);
  if (s.n !== n) {
    const by = typeof G2 !== "undefined" ? G2.inBy : "", same = state.zone.from && state.zone.from === d.area;
    if (by !== "portal" || same) { delete fmSpots[key]; post({ type: "g2log", text: "Map spot: the old place in " + key + " is dropped (in by " + (same ? "a respawn" : by || "not known") + ")" }); return null; }
    s.n = n;
  }
  return [s.x, s.y];
}
function fmMapPassed(k) {
  try { const s = fmSpots[state.zone.data.area + "|" + state.zone.seed]; return !!(s && s.been && s.been[k.n]); } catch (e) { return false; }
}
try {
  window.chrome.webview.addEventListener("message", (e) => {
    const m = e.data, d = state.zone && state.zone.data;
    if (m && m.type === "mapguess") { const s = d && d.area === m.area && +state.zone.seed === +m.seed && fmMapSpot() && fmSpots[m.area + "|" + m.seed]; if (s) { s.x = m.x; s.y = d.fmUp ? d.bh * d.step - m.y : m.y; drawZone(); sendOverlay(); try { g3NearSpot(m.area, m.seed, s.x, s.y); } catch (err) {  } } return; }
    if (!m || m.type !== "mapspot" || !d || d.area !== m.area || +state.zone.seed !== +m.seed) return;
    const y = d.fmUp ? d.bh * d.step - m.y : m.y, key = m.area + "|" + m.seed, was = fmMapSpot(), old = fmSpots[key] || {};
    const been = old.been || {}; let fresh = !was;
    (d.marks || []).forEach((k) => { if (/^(checkpoint|waypoint)/i.test(k.name || "") && Math.hypot(k.x - m.x, k.y - y) < 60) { if (/^checkpoint/i.test(k.name)) fmCp[key] = [k.x, k.y]; if (been[k.n]) return; been[k.n] = 1; fresh = true; } });
    delete fmSpots[key];
    const outs = (d.exits || []).concat(d.starts || [], (d.marks || []).filter((k) => /^(waypoint|npc: (matiki|makoru|tujen|the hooded one))/i.test(k.name || "")), d.ways ? d.ways.filter((k) => /^waypoint/i.test(k.name || "")) : []);
    const far = outs.length ? Math.round(Math.min(...outs.map((k) => Math.hypot(k.x - m.x, k.y - y)))) : 0;
    fmSpots[key] = { x: m.x, y, n: fmMapVisit(d), been, t: Date.now(), deep: far > 400 ? far : 0 };
    try { g3qSpot(m.area, m.seed, m.x, y); } catch (err) {  }
    try { g3dSpot(m.area, m.seed, m.x, y, m.soft); } catch (err) {  }
    try { g3OptSpot(m.area, m.seed, m.x, y); } catch (err) {  }
    try { g3NearSpot(m.area, m.seed, m.x, y); } catch (err) {  }
    const all = Object.keys(fmSpots);
    if (all.length > 40) delete fmSpots[all[0]];
    if (!fresh && Math.hypot(was[0] - m.x, was[1] - y) < 12) { try { fmArrowSend(); } catch (err) {  } return; }
    try { localStorage.setItem("fmSpots", JSON.stringify(fmSpots)); } catch (err) {  }
    drawZone(); sendOverlay();
  });
} catch (e) {  }

const FMA = { far: 130, near: 22, name: 90, gone: 40, said: null };
function fmArrowAt(fl, path, at, up) {
  if (!path || path.length < 2) return { why: "no line" };
  let i0 = 0, bd = Infinity;
  for (let i = 0; i < path.length && !path[i].gap; i++) { const d = Math.hypot(path[i][0] - at[0], path[i][1] - at[1]); if (d < bd) { bd = d; i0 = i; } if (i > 80 && bd < 20) break; }
  if (bd > 60) return { why: "off the line" };
  let left = 0; for (let i = i0 + 1; i < path.length && !path[i].gap; i++) left += Math.hypot(path[i][0] - path[i - 1][0], path[i][1] - path[i - 1][1]);
  const clear = (b) => {
    const n = Math.ceil(Math.hypot(b[0] - at[0], b[1] - at[1]) / (fl.step * 0.7)); let miss = 0;
    for (let k = 1; k <= n; k++) {
      const f = k / n, x = Math.round((at[0] + (b[0] - at[0]) * f) / fl.step), y = Math.round((at[1] + (b[1] - at[1]) * f) / fl.step);
      if (fl.at(x, y) || k * fl.step * 0.7 < 12) miss = 0; else if (++miss > 1) return false;
    }
    return true;
  };
  let run = 0, to = null;
  for (let i = i0 + 1; i < path.length && !path[i].gap && run < FMA.far; i++) {
    run += Math.hypot(path[i][0] - path[i - 1][0], path[i][1] - path[i - 1][1]);
    if (run < FMA.near || !to) { to = path[i]; continue; }
    if (clear(path[i])) to = path[i];
  }
  if (!to || Math.hypot(to[0] - at[0], to[1] - at[1]) < 6) return { why: "there", left };
  const dx = to[0] - at[0], dy = (to[1] - at[1]) * (up ? -1 : 1);
  return { deg: Math.atan2(-(dx + dy) * 0.798, dx - dy) * 180 / Math.PI, to, left };
}
function fmArrowSend() {
  const d = state.zone && state.zone.data, on = G2.opts.arrow !== false, key = d ? d.area + "|" + state.zone.seed : "";
  let m = { type: "g3arrow", on: false, want: on, why: on ? "" : "switched off" };
  if (on && d && d.matched && fmEntryPoe2(d) && d.floor) {
    const p = state.zpath || [], gap = p.findIndex((q) => q.gap), line = gap > 0 ? p.slice(0, gap) : gap ? p : [], raw = (y) => Math.round(d.fmUp ? d.bh * d.step - y : y);
    if (line.length < 2) m.why = "no line";
    else {
      const l = line[line.length - 1], st = fmAtStairs(), e = st ? { x: st[0], y: st[1], name: "Stairs" } : (state.zchainAt || [])[0] || { x: l[0], y: l[1], name: "" }, n = e.name ? fmShortName(String(e.name).replace(/^the way /i, "")) : "";
      m = { type: "g3arrow", on: true, want: true, why: "", name: n && n[0].toUpperCase() + n.slice(1), ex: Math.round(e.x), ey: raw(e.y), path: line.map((q) => [Math.round(q[0]), raw(q[1])]) };
    }
  }
  m.key = key;
  const sig = JSON.stringify(m);
  if (sig !== FMA.said) { FMA.said = sig; post(m); }
}
(() => {
  const before = drawZone;
  drawZone = function () { const r = before.apply(this, arguments); try { fmArrowSend(); } catch (e) {  } return r; };
})();
