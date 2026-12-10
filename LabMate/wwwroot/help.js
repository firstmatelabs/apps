// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
(function () {
  const page = $("page-support");
  if (!page || !window.LMH) return;
  const L = window.LMH;
  const SPARK = '<path d="M12 3l1.8 5.2L19 10l-5.2 1.8L12 17l-1.8-5.2L5 10l5.2-1.8z"/><path d="M19 15l.8 2.2L22 18l-2.2.8L19 21l-.8-2.2L16 18l2.2-.8z"/>';
  const st = { ready: false, messages: [], waiting: false, rated: false, requestId: 0 };

  L.head(page, "help.title", "help.lead");
  const card = h("section", "hp-card hc");
  const top = L.hero("help.hero", "help.hero_sub", "");
  const feed = h("div", "hc-feed");

  const chatTop = h("div", "hc-chattop");
  const newChat = h("button", "link-button hc-new"); newChat.type = "button"; L.tl(() => { newChat.textContent = t("help.new_chat"); });
  chatTop.append(newChat);
  const earlier = h("div", "hc-earlier");
  const b = L.bar("help.placeholder", "help.send", () => !card.classList.contains("open"));
  const foot = h("div", "hc-foot", "");
  card.append(chatTop, top.el, feed, b.el, foot, earlier);
  page.append(card);

  const KINDS = {
    problem: { page: "support", name: "help.case.problem.name", heading: "help.case.problem.heading", none: "help.case.problem.none",
      steps: [["received", "help.case.status.received"], ["working", "help.case.status.looking_into_it"], ["fixed", "help.case.status.fixed"], ["solved", "help.case.status.solved"]],
      word: { received: "help.case.status.received", working: "help.case.status.were_on_it", asked: "help.case.status.your_answer_needed", fixed: "help.case.status.fixed", reopened: "help.case.status.back_with_the_team", solved: "help.case.status.solved", planned: "help.case.status.on_our_list", declined: "help.case.status.not_for_now" },
      line: { received: "help.case.problem.line.received", working: "help.case.problem.line.working", asked: "help.case.problem.line.asked", reopened: "help.case.problem.line.reopened" } },
    idea: { page: "ideas", name: "help.case.idea.name", heading: "help.case.idea.heading", none: "",
      steps: [["received", "help.case.status.received"], ["working", "help.case.status.talking_it_over"], ["fixed", "help.case.status.added"]],
      word: { received: "help.case.status.received", working: "help.case.status.team_replied", asked: "help.case.status.your_answer_needed", fixed: "help.case.status.added", solved: "help.case.status.closed", reopened: "help.case.status.team_replied", planned: "help.case.status.on_our_list", declined: "help.case.status.not_for_now" },
      line: { received: "help.case.idea.line.received", asked: "help.case.idea.line.asked" } },
    feedback: { page: "ideas", name: "help.case.feedback.name", heading: "help.case.feedback.heading", none: "",
      steps: [["received", "help.case.status.received"], ["working", "help.case.status.team_replied"]],
      word: { received: "help.case.status.received", working: "help.case.status.team_replied", asked: "help.case.status.your_answer_needed", fixed: "help.case.status.team_replied", solved: "help.case.status.closed", reopened: "help.case.status.team_replied", planned: "help.case.status.team_replied", declined: "help.case.status.team_replied" },
      line: { received: "help.case.feedback.line.received", asked: "help.case.feedback.line.asked" } },
  };
  const when = (ms) => new Date(ms).toLocaleDateString(undefined, { day: "numeric", month: "short" });
  const ago = (ms) => { const m = Math.round((Date.now() - ms) / 60000); return m < 1 ? t("help.ago.now") : m < 60 ? t("help.ago.min", { n: m }) : m < 1440 ? t("help.ago.hours", { n: Math.round(m / 60) }) : when(ms); };
  const atLeast = (a, b) => { const x = String(a || "0").split(".").map(Number), y = String(b || "0").split(".").map(Number); for (let i = 0; i < 3; i++) { if ((x[i] || 0) !== (y[i] || 0)) return (x[i] || 0) > (y[i] || 0); } return true; };
  const caseName = (r) => t("help.case.name", { kind: t((KINDS[r.kind] || KINDS.problem).name), n: r.id + 100 });

  const SEEN = "labmate-cases-seen";
  const seen = () => { try { return JSON.parse(localStorage.getItem(SEEN) || "{}"); } catch (e) { return {}; } };
  function markSeen(kind, list) {
    const s = seen(); list.filter((r) => (r.kind || "problem") === kind && r.repliedAt).forEach((r) => { s[r.id] = r.repliedAt; });
    try { localStorage.setItem(SEEN, JSON.stringify(s)); } catch (e) {  }
  }
  const boxes = {};
  function caseBox(kind, where) {
    const box = h("section", "hp-card sr hidden");
    where.append(box);
    boxes[kind] = { box, archivedOpen: false };
    return box;
  }
  function drawCases(kind, all) {
    const k = KINDS[kind], state = boxes[kind];
    if (!state) return;
    const box = state.box, list = all.filter((r) => (r.kind || "problem") === kind);

    const active = box.contains(document.activeElement) ? document.activeElement : null;
    const caret = active && typeof active.selectionStart === "number" ? [active.selectionStart, active.selectionEnd] : null;
    setTimeout(() => { if (active && document.contains(active) && document.activeElement !== active) { active.focus(); if (caret) active.setSelectionRange(caret[0], caret[1]); } }, 0);
    box.textContent = "";
    box.classList.toggle("hidden", !list.length);
    if (!list.length) return;
    const head0 = h("div", "sr-heading"); head0.append(h("h2", "", t(k.heading)));

    const finalIdea = (r) => kind === "idea" && ["fixed", "planned", "declined"].includes(r.status) && Date.now() - (r.repliedAt || r.last || r.at) > 3 * 86400000;
    const doneNow = (r) => r.status === "solved" || finalIdea(r);
    const open = list.filter((r) => !doneNow(r)), done = list.filter(doneNow);
    if (kind === "problem" && open.length) head0.append(h("span", "sr-count", t("help.case.open_count", { n: open.length })));
    box.append(head0);
    open.forEach((r) => box.append(caseItem(r)));
    if (!open.length && k.none) box.append(h("div", "sr-empty", t(k.none)));
    if (done.length) {
      const tg = h("button", "link-button sr-archive", t("help.case." + (state.archivedOpen ? "hide" : "show") + "_" + (kind === "problem" ? "solved" : "closed"), { n: done.length })); tg.type = "button";
      tg.onclick = () => { state.archivedOpen = !state.archivedOpen; drawCases(kind, all); };
      box.append(tg);
      if (state.archivedOpen) done.forEach((r) => box.append(caseItem(r)));
    }
  }

  const drafts = {};

  const replyBoxes = {};
  function replyBox(r) {
    const known = replyBoxes[r.id];
    if (known) { known.update(r); return known; }
    const made = makeReplyBox(r);
    replyBoxes[r.id] = made;
    return made;
  }
  function makeReplyBox(r) {
    const wrap = h("div", "sr-replybox");
    const open = h("button", "link-button sr-replyopen", t(r.status === "asked" ? "help.case.reply_team" : "help.case.reply")); open.type = "button";

    const bar = L.bar("help.case.reply_placeholder", "help.send", () => false);
    const status = h("div", "sr-replystatus", "");
    const row = h("div", "sr-replyrow hidden"); row.append(bar.el, status);
    let sending = false, sentCount = 0, mineCount = (r.messages || []).filter((m) => m.who === "player").length;
    const go = () => {
      if (sending) return;
      const text = bar.box.value.trim();
      if (text.length < 2) { bar.box.focus(); return; }
      sending = true; sentCount = mineCount; bar.send.disabled = true; status.textContent = t("help.sending");
      delete drafts[r.id];
      post({ type: "casemessage", id: r.id, text });
    };
    wrap.resetSend = () => { sending = false; bar.send.disabled = false; status.textContent = ""; if (bar.box.value.trim()) drafts[r.id] = bar.box.value; };
    bar.send.onclick = () => { if (!L.stopMic(spot)) go(); };
    bar.box.addEventListener("keydown", (e) => { if (e.key === "Enter" && !e.shiftKey) { e.preventDefault(); go(); } });
    const spot = { buttons: [bar.small], box: bar.box, status, idle: "", onWords: (w) => { L.addWords(bar.box, w, bar.grow); go(); } };
    L.useMic(spot);
    open.onclick = () => { open.classList.add("hidden"); row.classList.remove("hidden"); bar.box.focus(); };
    bar.box.addEventListener("input", () => { drafts[r.id] = bar.box.value; });
    wrap.append(open, row);
    wrap.update = (now) => {
      open.textContent = t(now.status === "asked" ? "help.case.reply_team" : "help.case.reply");
      if (now.status === "asked") { open.classList.add("hidden"); row.classList.remove("hidden"); }

      mineCount = (now.messages || []).filter((m) => m.who === "player").length;
      if (sending && mineCount > sentCount) { sending = false; bar.send.disabled = false; status.textContent = ""; bar.box.value = ""; bar.grow(); }
    };
    wrap.update(r);
    return wrap;
  }
  function caseItem(r) {
    const kind = r.kind || "problem", k = KINDS[kind] || KINDS.problem;
    const el = h("div", "sr-item " + r.status);
    const head = h("div", "sr-head");
    const tt = h("div", "sr-title"); tt.append(h("b", "", r.title), h("span", "", caseName(r) + " · " + when(r.at) + (r.byLabMate ? " · " + t("help.case.by_lab_mate") : "")));

    const have = !r.fixedIn || !window.appVersion || atLeast(window.appVersion, r.fixedIn);
    let chip = k.word[r.status] ? t(k.word[r.status]) : r.status;
    if (kind === "problem" && r.status === "fixed") chip = have ? (r.fixedIn ? t("help.case.fixed_in", { v: r.fixedIn }) : t("help.case.status.fixed")) : t("help.case.fix_coming", { v: r.fixedIn });
    if (kind === "idea" && r.status === "fixed") chip = have ? (r.fixedIn ? t("help.case.added_in", { v: r.fixedIn }) : t("help.case.status.added")) : t("help.case.coming_in", { v: r.fixedIn });
    head.append(tt, h("span", "sr-chip " + r.status + (r.status === "fixed" && !have ? " coming" : ""), chip));
    el.append(head);

    const at = kind === "feedback" ? (r.status === "received" || (r.status === "solved" && !r.repliedAt) ? 0 : 1) : kind === "problem" && (r.status === "planned" || r.status === "declined") ? 1 : ({ received: 0, working: 1, asked: 1, fixed: 2, planned: 2, declined: 2, reopened: 1, solved: kind === "idea" ? 2 : 3 }[r.status] ?? 0);
    const track = h("div", "sr-track");
    k.steps.forEach(([, label], i) => {
      const step = h("div", "sr-step" + (i < at ? " done" : i === at ? " now" : ""));
      step.append(h("span", "dot"), h("span", "lbl", t(kind === "idea" && i === 2 && r.status === "planned" ? "help.case.status.on_our_list" : kind === "idea" && i === 2 && r.status === "declined" ? "help.case.status.not_for_now" : kind === "idea" && i === 2 && r.status === "solved" ? "help.case.status.closed" : i === 1 && r.status === "asked" ? "help.case.waiting_answer" : kind === "problem" && i === 1 && r.status === "reopened" ? "help.case.status.back_with_the_team" : label)));
      track.append(step);
      if (i < k.steps.length - 1) track.append(h("span", "sr-line" + (i < at ? " done" : "")));
    });
    el.append(track);
    const line = k.line[r.status];
    if (line) el.append(h("div", "sr-status " + r.status, t(line) + (r.repliedAt && r.status !== "received" ? " · " + t("help.case.updated", { ago: ago(r.repliedAt) }) : "")));

    const talk = Array.isArray(r.messages) ? r.messages.slice() : [];

    if (r.reply && !talk.some((m) => m.who === "team")) talk.unshift({ who: "team", text: r.reply, at: r.repliedAt || r.at });
    talk.forEach((m) => {
      const rp = h("div", "sr-reply" + (m.who === "player" ? " mine" : ""));
      rp.append(h("span", "who", t(m.who === "player" ? "help.case.you" : "help.case.from_team") + " · " + ago(m.at)), h("p", "", m.text));
      el.append(rp);
    });
    if (r.status !== "solved") el.append(replyBox(r));

    if (kind === "problem" && r.status !== "solved") {
      const handled = h("button", "link-button sr-close", t("help.case.close")); handled.type = "button";
      handled.onclick = () => { handled.disabled = true; post({ type: "requestanswer", id: r.id, solved: true }); };
      el.append(handled);
    }
    if (kind !== "problem") {

      if (r.status !== "solved") {
        const close = h("button", "link-button sr-close", t("help.case.close")); close.type = "button";
        close.onclick = () => { close.disabled = true; post({ type: "requestanswer", id: r.id, solved: true }); };
        el.append(close);
      }
      return el;
    }
    if (r.status === "fixed" && have && r.fixedIn && window.appVersion && r.fixedIn !== window.appVersion) tt.append(h("span", "sr-have", t("help.case.have_fix", { v: window.appVersion })));

    if (r.status === "fixed" && !have) el.append(h("div", "sr-note", t("help.case.updates_soon", { v: r.fixedIn })));
    else if (r.status === "fixed" && !r.answered) {
      const q = h("div", "sr-ask"); q.append(h("b", "", t("help.case.solved_q")));
      const yes = h("button", "sr-yes", t("help.case.solved_yes")), no = h("button", "sr-no", t("help.case.solved_no"));
      yes.type = no.type = "button";
      yes.onclick = () => { yes.disabled = no.disabled = true; post({ type: "requestanswer", id: r.id, solved: true }); };
      no.onclick = () => {
        yes.disabled = no.disabled = true;
        post({ type: "requestanswer", id: r.id, solved: false });

        if (!st.ready) return;
        if (st.waiting) { L.addWords(b.box, "My support request #" + (r.id + 100) + " still isn't solved.", b.grow); return; }
        ask("My support request #" + (r.id + 100) + " (\"" + r.title + "\") still isn't solved" + (r.fixedIn ? " after the fix in " + r.fixedIn : "") + ".");
        card.scrollIntoView({ behavior: "smooth" });
      };
      const btns = h("div", "sr-btns"); btns.append(yes, no); q.append(btns); el.append(q);
    }
    return el;
  }
  caseBox("problem", page);
  const ideasPage = $("page-ideas"), fbPage = $("page-feedback");
  if (ideasPage) caseBox("idea", ideasPage);

  if (ideasPage) caseBox("feedback", ideasPage); else if (fbPage) caseBox("feedback", fbPage.querySelector(".fb-wrap > div") || fbPage);
  let lastCases = [];
  function drawAll(list) {
    lastCases = list;
    Object.keys(boxes).forEach((kind) => drawCases(kind, list));
    const s = seen();
    Object.entries(KINDS).forEach(([kind, k]) => {
      const fresh = list.some((r) => (r.kind || "problem") === kind && r.repliedAt && r.repliedAt > (s[r.id] || 0));
      const nav = document.querySelector('.nav[data-page="' + k.page + '"]');
      if (!nav) return;
      if (fresh && currentPage === k.page) markSeen(kind, list);
      else if (fresh) nav.classList.add("news");
    });
  }
  function toastText(text) {
    const ts = h("div", "hp-toast sr-toast"); ts.append(h("span", "sr-toast-text", text)); document.body.append(ts);
    setTimeout(() => ts.remove(), 5000);
  }
  function toast(m) {
    document.querySelectorAll(".hp-toast.sr-toast").forEach((x) => x.remove());
    const ts = h("div", "hp-toast sr-toast");
    const close = h("button", "hp-x", "×"); close.type = "button"; close.onclick = () => ts.remove();
    const go = h("button", "fb-join", t("help.toast.look")); go.type = "button";
    const idea = m.kind === "idea", flag = !idea && window.fmDev && / at: (.+)$/.exec(m.title || "");
    go.onclick = () => { ts.remove(); showPage(idea ? "ideas" : "support", t("feedback.help"), t(idea ? "feedback.ideas.title" : "help.title")); };
    ts.append(close, h("b", "", flag ? "Fixed" : t(idea ? "help.toast.idea_in" : "help.toast.fixed")),
      h("span", "sr-toast-text", flag ? "Thanks, the problem you reported at " + flag[1] + " is fixed." : t(idea ? "help.toast.idea_in_text" : "help.toast.fixed_text", { name: caseName(m), title: m.title })), go);
    document.body.append(ts);
    const nav = document.querySelector('.nav[data-page="' + (idea ? "ideas" : "support") + '"]'); if (nav) nav.classList.add("news");
  }

  const CHATS = "labmate-chats";
  const loadChats = () => { try { const v = JSON.parse(localStorage.getItem(CHATS) || "[]"); return Array.isArray(v) ? v.filter((c) => c && Array.isArray(c.messages)) : []; } catch (e) { return []; } };
  function saveChat() {
    if (!st.messages.length) return;
    try { const list = loadChats(); list.unshift({ at: Date.now(), messages: st.messages.slice(), request: st.requestId || 0 }); localStorage.setItem(CHATS, JSON.stringify(list.slice(0, 10))); } catch (e) {  }
  }
  function drawEarlier() {
    earlier.textContent = "";
    const list = loadChats();
    if (!list.length || card.classList.contains("open")) return;
    const tg = h("button", "link-button hc-earlier-toggle", t("help.earlier", { n: list.length })); tg.type = "button";
    const box = h("div", "hc-earlier-list hidden");
    tg.onclick = () => box.classList.toggle("hidden");
    list.forEach((c) => {
      const first = (c.messages.find((x) => x.role === "user") || {}).content || "";
      const row = h("div", "hc-earlier-row");
      row.append(h("span", "when", new Date(c.at).toLocaleDateString(undefined, { day: "numeric", month: "short" })), h("span", "what", first.length > 90 ? first.slice(0, 90) + "…" : first));
      if (c.request) row.append(h("span", "req", "#" + (c.request + 100)));
      const full = h("div", "hc-earlier-full hidden");
      c.messages.forEach((x) => full.append(h("p", x.role === "user" ? "you" : "helper", t(x.role === "user" ? "help.earlier.you" : "help.earlier.helper", { text: x.content }))));
      row.onclick = () => full.classList.toggle("hidden");
      box.append(row, full);
    });
    earlier.append(tg, box);
  }
  function resetChat() {
    saveChat();
    feed.textContent = ""; st.messages = []; st.rated = false; st.requestId = 0;
    card.classList.remove("open");
    b.sync();
    drawEarlier();
  }
  newChat.onclick = () => { if (!st.waiting) resetChat(); };
  window.requestsMessage = (m) => {
    if (m.type === "requests" && m.ok === false) {

      document.querySelectorAll(".sr-replybox").forEach((w) => w.resetSend && w.resetSend());
      return;
    }
    if (m.type === "casemessagefailed") {
      document.querySelectorAll(".sr-replybox").forEach((w) => w.resetSend && w.resetSend());
      toastText(m.error || t("feedback.send_failed"));
      return;
    }
    if (m.type === "requestfixed") { toast(m); return; }
    if (m.data && Array.isArray(m.data.requests)) {
      drawAll(m.data.requests);
      const mine = st.requestId && m.data.requests.find((x) => x.id === st.requestId);
      if (mine && mine.status === "solved" && !st.waiting) resetChat();
    }
  };
  const held = window.requestsHeld || []; window.requestsHeld = null;
  setTimeout(() => held.forEach((m) => window.requestsMessage(m)), 3000);
  const footFor = () => { foot.textContent = t(st.ready ? "help.foot.helper" : "help.foot.team"); };
  footFor();

  b.box.addEventListener("keydown", (e) => { if (e.key === "Enter" && !e.shiftKey) { e.preventDefault(); ask(b.box.value); } });

  const helpSpot = { buttons: [top.big, b.small], box: b.box, status: top.status, bars: top.bars, idle: "", onWords: (w) => { if (st.waiting) L.addWords(b.box, w, b.grow); else ask((b.box.value.trim() ? b.box.value.trimEnd() + " " : "") + w); } };
  b.send.onclick = () => { if (!L.stopMic(helpSpot)) ask(b.box.value); };
  L.useMic(helpSpot);

  function bubble(role, text) {
    const row = h("div", "hc-row " + role);
    if (role === "assistant") { const a = h("div", "hc-avatar"); a.append(L.svg(SPARK)); row.append(a); }
    const bb = h("div", "hc-bubble");
    String(text).split(/\n{2,}/).forEach((p) => bb.append(h("p", "", p)));
    row.append(bb);
    feed.append(row);
    feed.scrollTop = feed.scrollHeight;
    return row;
  }
  function typing() {
    const dots = h("div", "hc-row assistant typing"), a = h("div", "hc-avatar"); a.append(L.svg(SPARK));
    const bb = h("div", "hc-bubble"); bb.append(h("span", "dot"), h("span", "dot"), h("span", "dot")); dots.append(a, bb);
    feed.append(dots); feed.scrollTop = feed.scrollHeight;
  }
  function ask(text) {
    text = (text || "").trim();
    if (!text || st.waiting) return;
    bubble("user", text);
    b.box.value = ""; b.grow();
    card.classList.add("open");
    b.sync();
    st.waiting = true; b.send.disabled = true;
    typing();
    if (!st.ready) {
      L.sendReport({ kind: "bug", text, log: true, setup: true }, (m) => {
        feed.querySelectorAll(".typing").forEach((x) => x.remove());
        st.waiting = false; b.send.disabled = false;
        bubble("assistant", m.ok ? t(m.id ? "help.sent_report_n" : "help.sent_report", { n: m.id }) : (m.error || t("feedback.send_failed")));
      });
      return;
    }
    st.messages.push({ role: "user", content: text });

    while (st.messages.length > 19 || (st.messages.length && st.messages[0].role !== "user")) st.messages.shift();
    post({ type: "helpask", messages: st.messages });
  }
  function answered(m) {
    feed.querySelectorAll(".typing").forEach((x) => x.remove());
    st.waiting = false; b.send.disabled = false;
    if (m.ok) st.messages.push({ role: "assistant", content: m.text });
    else st.messages.pop();
    const row = bubble("assistant", m.text);
    if (m.reported) {
      if (m.reportId) st.requestId = m.reportId;
      row.querySelector(".hc-bubble").append(h("div", "hc-note", t(m.reportId ? "help.sent_team_n" : "help.sent_team", { n: m.reportId + 100 })));
      post({ type: "requests" });
    }

    const firstAsk = (st.messages.find((x) => x.role === "user") || {}).content || "";
    const isIdea = /(idea|suggest|would be (cool|nice|great)|feature|could you add|can you add|wish)/i.test(firstAsk);
    const asksBack = /\?\s*$/.test(String(m.text || "").trim()) || m.reported;
    if (m.ok && !st.rated && st.messages.length >= 2 && !isIdea && !asksBack) {
      const ask2 = h("div", "hc-rate"); ask2.append(h("span", "", t("help.rate.q")));
      const yes = h("button", "hc-chip", t("help.rate.yes")), no = h("button", "hc-chip", t("help.rate.no"));
      yes.onclick = () => { st.rated = true; ask2.textContent = t("help.rate.glad"); };
      no.onclick = () => { st.rated = true; ask2.remove(); ask("No, that didn't fix it"); };
      ask2.append(yes, no); feed.append(ask2); feed.scrollTop = feed.scrollHeight;
    }
  }
  window.helpMessage = (m) => {
    if (m.type === "helpstatus") { st.ready = !!m.ready; footFor(); }
    else if (m.type === "helpanswer") answered(m);
    else L.micMessage(m);
  };

  setInterval(() => { if (typeof currentPage !== "undefined" && ["support", "ideas", "feedback"].includes(currentPage) && !document.hidden) post({ type: "requests" }); }, 20000);

  window.casesOpened = (id) => {
    const kind = id === "ideas" ? "idea" : id === "feedback" ? "feedback" : "problem";
    markSeen(kind, lastCases);
    if (kind === "idea") markSeen("feedback", lastCases);
    const nav = document.querySelector('.nav[data-page="' + id + '"]'); if (nav) nav.classList.remove("news");
    post({ type: "requests" });
  };
  setTimeout(drawEarlier, 0);

  if (window.I18N) I18N.onChange(() => { footFor(); drawEarlier(); if (lastCases.length) drawAll(lastCases); });
  window.supportOpened = () => {
    post({ type: "helpstatus" });
    post({ type: "requests" });
    window.casesOpened("support");
  };
})();
