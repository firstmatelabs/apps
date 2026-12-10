// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
(function (root) {
  "use strict";
  const START = "29045";
  const B64 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_";
  const B58 = "123456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz";
  const ALTARS = { 1: "Searing Exarch", 2: "Eater of Worlds", 3: "The Maven" };

  function b64(s) {
    const t = String(s).replace(/=+$/, "").replace(/\+/g, "-").replace(/\//g, "_"), out = [];
    let acc = 0, bits = 0;
    for (const ch of t) {
      const i = B64.indexOf(ch); if (i < 0) throw new Error("Not a tree code");
      acc = ((acc << 6) | i) & 0xFFFFFF; bits += 6;
      if (bits >= 8) { bits -= 8; out.push((acc >> bits) & 255); }
    }
    return out;
  }
  function b58(s) {
    let zeros = 0; while (zeros < s.length && s[zeros] === "1") zeros++;
    const a = [];
    for (let r = zeros; r < s.length; r++) {
      let n = B58.indexOf(s[r]); if (n < 0) throw new Error("Not a tree code");
      for (let l = 0; l < a.length; l++) { n += a[l] * 58; a[l] = n & 255; n >>= 8; }
      while (n > 0) { a.push(n & 255); n >>= 8; }
    }
    return new Array(zeros).fill(0).concat(a.reverse());
  }

  function official(code) {
    const b = b64(code); if (b.length < 7) throw new Error("That tree link is cut short");
    const ver = b[0] * 16777216 + (b[1] << 16) + (b[2] << 8) + b[3];
    if (ver < 4 || ver > 6) throw new Error("Not an atlas tree link");
    const count = ver === 4 ? Math.floor((b.length - 7) / 2) : b[6];
    if (7 + count * 2 > b.length) throw new Error("That tree link is cut short");
    const nodes = [];
    for (let i = 0; i < count; i++) nodes.push(String((b[7 + i * 2] << 8) | b[8 + i * 2]));
    return { nodes };
  }

  function poeplanner(code) {
    const b = b64(code); let o = 0;
    const u16 = () => { if (o + 2 > b.length) throw new Error("That tree link is cut short"); const v = b[o] | (b[o + 1] << 8); o += 2; return v; };
    const format = u16(), version = u16();
    if (format < 1 || format > 9) throw new Error("Not a poeplanner atlas tree");
    const poe2 = format >= 5 ? b[o++] === 1 : false;
    if (poe2) throw new Error("That is a Path of Exile 2 tree");
    const count = u16(); if (count > 400 || o + count * 2 > b.length) throw new Error("Not a poeplanner atlas tree");
    const nodes = []; for (let i = 0; i < count; i++) nodes.push(String(u16()));
    let notesGz = null;
    if (format >= 4 && o + 2 <= b.length) { const len = u16(); if (len && o + len <= b.length) notesGz = b.slice(o, o + len); }
    return { nodes, version, notesGz };
  }

  function maxrollCode(code) {
    const t = b58(code); let a = 0;
    const varint = () => { let u = 0, g = 1, p; do { if (a >= t.length) throw new Error("That tree link is cut short"); p = t[a++]; u += (p & 127) * g; g *= 128; } while (p & 128); return u; };
    let kind, name = ""; const allocated = [], desired = [];
    while (a < t.length) {
      const u = varint(), field = Math.floor(u / 8), wire = u & 7;
      if (wire === 0) { const v = varint(); if (field === 1) kind = v; else if (field === 4) allocated.push(v); else if (field === 5) desired.push(v); }
      else if (wire === 2) {
        const len = varint(), end = a + len; if (end > t.length) throw new Error("That tree link is cut short");
        if (field === 4 || field === 5) { const list = field === 4 ? allocated : desired; while (a < end) list.push(varint()); }
        else if (field === 8) name = String.fromCharCode.apply(null, t.slice(a, end));
        a = end;
      } else if (wire === 1) a += 8; else if (wire === 5) a += 4; else throw new Error("Not a tree code");
    }
    if (kind !== 2) throw new Error("Not an atlas tree");
    return { nodes: (allocated.length ? allocated : desired).map(String), name };
  }

  function plainText(doc) {
    const out = [];
    const walk = (n, line) => {
      if (!n) return;
      if (n.type === "text" || (!n.children && typeof n.text === "string")) { line.push(n.text || ""); return; }
      if (n.type === "linebreak") { line.push("\n"); return; }
      const kids = n.children || [];
      if (n.type === "root") { kids.forEach((k) => walk(k, line)); return; }
      const block = /paragraph|heading|listitem|quote/.test(n.type || "");
      if (block) { const own = []; kids.forEach((k) => walk(k, own)); const s = own.join("").trim(); if (s) out.push((n.type === "listitem" ? "• " : "") + s); }
      else kids.forEach((k) => walk(k, line));
    };
    const loose = []; walk(doc && doc.root ? doc.root : doc, loose);
    if (loose.join("").trim()) out.push(loose.join("").trim());
    return out.join("\n");
  }
  function mapName(base) {
    const last = String(base || "").split("/").pop().replace(/^MapWorlds/, "");
    return last.replace(/([a-z])([A-Z])/g, "$1 $2");
  }
  const cap = (s) => String(s || "").replace(/(^|[\s_-])([a-z])/g, (m, a, b) => (a ? " " : "") + b.toUpperCase());

  function maxrollProfile(j, tree) {
    const d = typeof j.data === "string" ? JSON.parse(j.data) : (j.data || {});
    const profiles = d.profiles && d.profiles.length ? d.profiles : (d.passive_tree ? [{ name: "", atlas: d.passive_tree, widgetNotes: {} }] : []);
    const variants = [];
    profiles.forEach((p) => {
      const at = p.atlas; if (!at || !at.variants) return;
      const st = at.strategy || {}, wn = p.widgetNotes || {};
      const maps = [].concat(st.device || [], st.extraMaps || []).filter((it) => it && /\/Maps\//.test(it.base || "")).map((it) => ({ name: mapName(it.base) + " Map", tier: it.map_tier || 0 }));
      const threads = (st.threads || []).map((t) => ({ name: cap(t.mechanic), count: t.count || 0 }));
      at.variants.forEach((v) => {
        const on = [];
        (v.history || []).forEach((hst) => {
          if (hst && typeof hst === "object") {
            (hst.remove || []).forEach((r) => { const i = on.indexOf(String(r)); if (i >= 0) on.splice(i, 1); });
            (hst.add || []).forEach((r) => { if (!on.includes(String(r))) on.push(String(r)); });
          } else if (!on.includes(String(hst))) on.push(String(hst));
        });
        if (!on.length) return;
        const sections = [];
        const treeNote = plainText(wn.atlas); if (treeNote) sections.push({ title: "Tree notes", text: treeNote });
        (v.notes || []).forEach((n) => { if (n && n.text) sections.push({ title: "Note", text: String(n.text) }); });
        const setNote = plainText(wn.setup);
        Object.keys(wn).filter((k) => k !== "atlas" && k !== "setup").forEach((k) => { const s = plainText(wn[k]); if (s) sections.push({ title: cap(k), text: s }); });
        const choices = {}; Object.entries(v.masteries || {}).forEach(([n, e]) => { if (on.includes(String(n))) choices[n] = String(e); });
        variants.push({
          name: [profiles.length > 1 ? p.name : "", at.variants.length > 1 ? v.name : ""].filter(Boolean).join(" · "),
          nodes: on, ordered: true, choices, sections, maps, threads, altar: ALTARS[st.altar] || "", setup: setNote, version: v.version || 0,
        });
      });
    });
    if (!variants.length) throw new Error("That Maxroll page has no atlas tree");
    const intro = [];
    const gn = d.globalNotes || {};
    ["intro"].concat(Object.keys(gn).filter((k) => k !== "intro")).forEach((k) => { const s = plainText(gn[k]); if (s) intro.push({ title: k === "intro" ? "Introduction" : cap(k), text: s }); });
    const strategy = j.type === "farming-strategy";
    const t = {
      id: "mx-" + j.id, name: j.name || "Maxroll tree", source: "Maxroll", author: (j.user && j.user.username) || "",
      date: String(j.date || "").slice(0, 10), kind: strategy ? "strategy" : "saved",
      url: "https://maxroll.gg/poe/" + (strategy ? "farming-strategy-planner" : "poe-atlas-tree") + "/" + j.id,
      intro, variants, v: 0,
    };
    return finish(t, tree);
  }

  function graph(tree) {
    if (tree._adj) return tree._adj;
    const adj = {};
    for (const k in tree.nodes) {
      const n = tree.nodes[k]; if (n.k === "m") continue;
      for (const o of n.o) { const m = tree.nodes[o]; if (!m || m.k === "m") continue; (adj[k] = adj[k] || []).push(o); (adj[o] = adj[o] || []).push(k); }
    }
    return (tree._adj = adj);
  }
  const real = (tree, k) => { const n = tree.nodes[k]; return !!n && n.k !== "m" && k !== START; };

  function walkTo(tree, from, ok, hit) {
    const adj = graph(tree), prev = {}, q = [];
    from.forEach((k) => { prev[k] = null; q.push(k); });
    for (let i = 0; i < q.length; i++) {
      const k = q[i];
      if (prev[k] !== null && hit(k)) { const path = []; for (let c = k; prev[c] !== null; c = prev[c]) path.unshift(c); return path; }
      for (const o of adj[k] || []) if (!(o in prev) && ok(o)) { prev[o] = k; q.push(o); }
    }
    return null;
  }

  function finish(t, tree) {
    let worst = 1;
    t.variants.forEach((v) => {
      const all = v.nodes.length, kept = v.nodes.filter((k) => real(tree, k));
      const known = v.nodes.filter((k) => tree.nodes[k]).length;
      if (all) worst = Math.min(worst, known / all);
      v.nodes = kept;
    });
    t.variants = t.variants.filter((v) => v.nodes.length);
    if (!t.variants.length) throw new Error("None of those passives are on the " + tree.v.replace(/\.0$/, "") + " atlas tree");
    t.warn = worst < 0.9 ? "Made for an older atlas tree: " + Math.round((1 - worst) * 100) + "% of its passives no longer exist" : "";
    if (!(t.v >= 0 && t.v < t.variants.length)) t.v = 0;
    return t;
  }
  function simple(tree, nodes, name, source, url, extra) {
    return finish(Object.assign({ id: "t-" + Date.now().toString(36) + Math.floor(Math.random() * 46656).toString(36), name, source, url: url || "", author: "", date: "", kind: "saved", intro: [],
      variants: [{ name: "", nodes: nodes.slice(), ordered: false, choices: {}, sections: [], maps: [], threads: [], altar: "", setup: "", version: 0 }], v: 0 }, extra || {}), tree);
  }

  function fromList(text, tree) {
    const tokens = String(text).split(/[\n,;]+/).map((s) => s.replace(/^[\s•*+\-–]+/, "").replace(/\s*[×x]\s*\d+\s*$/i, "").trim()).filter(Boolean);
    const byName = {};
    for (const k in tree.nodes) { const n = tree.nodes[k]; if (n.t && n.k !== "m") (byName[n.t.toLowerCase()] = byName[n.t.toLowerCase()] || []).push(k); }
    const picked = [], wanted = []; let missed = 0;
    tokens.forEach((tok) => {
      if (/^\d+$/.test(tok)) { if (real(tree, tok)) picked.push(tok); else missed++; return; }
      if (tree.ids[tok]) { if (real(tree, tree.ids[tok])) picked.push(tree.ids[tok]); return; }
      const hit = byName[tok.toLowerCase()];
      if (!hit) { missed++; return; }
      const big = hit.filter((k) => tree.nodes[k].k !== "p");
      if (big.length) big.forEach((k) => wanted.push(k)); else missed++;
    });
    const set = new Set(picked);
    if (wanted.length) {
      const have = new Set(picked.concat([START])), left = new Set(wanted.filter((k) => !have.has(k)));
      while (left.size) {
        const path = walkTo(tree, [...have], () => true, (k) => left.has(k)); if (!path) break;
        path.forEach((k) => { have.add(k); set.add(k); left.delete(k); });
      }
    }
    if (!set.size) throw new Error("No atlas passives found in that text");
    const t = simple(tree, [...set], "Pasted list", "List");
    if (missed) t.warn = missed + (missed === 1 ? " line was" : " lines were") + " not recognised";
    return t;
  }

  function classify(text) {
    const s = String(text || "").trim();
    let m;
    if (!s) return { kind: "empty" };
    if (/mobalytics\.gg\/poe-2|poe2planner|\/poe2\/|atlas-tree2\//i.test(s)) return { kind: "error", error: "That is a Path of Exile 2 tree" };
    if ((m = s.match(/pathofexile\.com\/(?:fullscreen-)?atlas-skill-tree\/(?:[\w.-]+\/)*([A-Za-z0-9_+-]+={0,2})\/?(?:[?#].*)?$/i))) return { kind: "official", code: m[1], url: s };
    if ((m = s.match(/poeplanner\.com\/a\/([A-Za-z0-9_-]+)/i))) return { kind: "fetch", site: "poeplanner", id: m[1], url: "https://poeplanner.com/a/" + m[1] };
    if ((m = s.match(/poeplanner\.com\/atlas-tree\/([A-Za-z0-9_=-]{12,})/i))) return { kind: "poeplanner", code: m[1], url: s };
    if ((m = s.match(/maxroll\.gg\/poe\/(?:farming-strategy-planner|poe-atlas-tree|planner)\/([a-z0-9]{6,12})(?:[/?#]|$)/i))) return { kind: "fetch", site: "maxroll", id: m[1].toLowerCase(), url: s };
    if ((m = s.match(/maxroll\.gg\/.*atlas-(?:skill-)?tree\/([1-9A-HJ-NP-Za-km-z]{16,})\/?(?:[?#].*)?$/i))) return { kind: "maxrollcode", code: m[1], url: s };
    if ((m = s.match(/^https?:\/\/(?:www\.)?mobalytics\.gg\/poe\/\S+$/i))) return { kind: "fetch", site: "mobalytics", id: s, url: s };
    if (/^https?:\/\//i.test(s) && !/\s/.test(s)) return { kind: "error", error: "That site is not one First Mate reads: paste a pathofexile.com, poeplanner or Maxroll tree link" };
    if (/^[A-Za-z0-9_+/=-]{20,}$/.test(s)) return { kind: "code", code: s };
    return { kind: "list" };
  }

  function decode(c, text, tree) {
    if (c.kind === "official") return simple(tree, official(c.code).nodes, "pathofexile.com tree", "pathofexile.com", c.url);
    if (c.kind === "poeplanner") { const p = poeplanner(c.code); return simple(tree, p.nodes, "poeplanner tree", "poeplanner", c.url, { notesGz: p.notesGz }); }
    if (c.kind === "maxrollcode") { const p = maxrollCode(c.code); return simple(tree, p.nodes, p.name && !/^AtlasTree-/.test(p.name) ? p.name : "Maxroll tree", "Maxroll", c.url); }
    if (c.kind === "code") {
      const tries = [() => simple(tree, official(c.code).nodes, "pathofexile.com tree", "pathofexile.com"),
        () => { const p = poeplanner(c.code); return simple(tree, p.nodes, "poeplanner tree", "poeplanner", "", { notesGz: p.notesGz }); },
        () => simple(tree, maxrollCode(c.code).nodes, "Maxroll tree", "Maxroll")];
      for (const f of tries) { try { return f(); } catch (e) {  } }
      throw new Error("That code is not an atlas tree First Mate can read");
    }
    if (c.kind === "list") return fromList(text, tree);
    throw new Error(c.error || "Paste an atlas tree link first");
  }

  function linksIn(html) {
    const out = [], seen = new Set();
    const re = /https?:\/\/(?:www\.)?(?:poeplanner\.com\/(?:a|atlas-tree)\/[A-Za-z0-9_=-]+|pathofexile\.com\/(?:fullscreen-)?atlas-skill-tree\/[\w./=-]+|maxroll\.gg\/poe\/(?:farming-strategy-planner|poe-atlas-tree)\/[a-z0-9]+)/gi;
    let m; while ((m = re.exec(String(html)))) if (!seen.has(m[0])) { seen.add(m[0]); out.push(m[0]); }
    return out;
  }

  function plan(tree, haveKeys, variant) {
    const T = new Set(variant.nodes.filter((k) => real(tree, k)));
    const H = new Set([...haveKeys].filter((k) => real(tree, k)));
    const taken = [...T].filter((k) => H.has(k)), todo = variant.nodes.filter((k) => T.has(k) && !H.has(k)), refund = [...H].filter((k) => !T.has(k));
    let next = null;
    if (todo.length) {
      const from = [...H, START], todoSet = new Set(todo), inTarget = (k) => T.has(k) || H.has(k);
      let path = null;
      if (variant.ordered) {
        const goal = todo[0];
        path = walkTo(tree, from, inTarget, (k) => k === goal) || walkTo(tree, from, () => true, (k) => k === goal);
      } else {
        const big = (k) => todoSet.has(k) && tree.nodes[k].k !== "p";
        path = walkTo(tree, from, inTarget, big) || walkTo(tree, from, inTarget, (k) => todoSet.has(k)) || walkTo(tree, from, () => true, (k) => todoSet.has(k));
      }
      if (path && path.length) next = { node: path[0], toward: path[path.length - 1], steps: path.length, offTarget: !T.has(path[0]) };
    }
    return { taken, todo, refund, next, total: T.size };
  }

  const api = { START, official, poeplanner, maxrollCode, maxrollProfile, plainText, classify, decode, fromList, linksIn, plan, finish, simple };
  if (typeof module !== "undefined" && module.exports) module.exports = api; else root.AtlasImport = api;
})(typeof window !== "undefined" ? window : globalThis);
