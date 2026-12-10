// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
(function () {
  const svg = (paths, cls) => { const s = document.createElementNS("http://www.w3.org/2000/svg", "svg"); s.setAttribute("viewBox", "0 0 24 24"); if (cls) s.setAttribute("class", cls); s.innerHTML = paths; return s; };
  const MIC = '<rect x="9" y="3" width="6" height="11" rx="3"/><path d="M5.5 11a6.5 6.5 0 0 0 13 0M12 17.5V21M8.5 21h7"/>';
  const SEND = '<path d="M4 12l16-8-6 16-2.5-6.5z"/>';
  const TICK = '<path d="M5 12.5l4.5 4.5L19 7"/>';
  const STAR = '<path d="M12 3.5l2.6 5.4 5.9.8-4.3 4.1 1 5.8L12 16.9l-5.2 2.7 1-5.8-4.3-4.1 5.9-.8z"/>';
  const DISCORD = '<path d="M20.3 4.4A19.6 19.6 0 0 0 15.5 3l-.6 1.3a18 18 0 0 0-5.8 0L8.5 3a19.6 19.6 0 0 0-4.8 1.4C.6 9 0 13.5.3 18a19.8 19.8 0 0 0 6 3l1.3-2a12.8 12.8 0 0 1-2-1l.5-.4a14 14 0 0 0 11.8 0l.5.4c-.6.4-1.3.7-2 1l1.3 2a19.7 19.7 0 0 0 6-3c.4-5.2-.7-9.6-3.4-13.6zM8.5 15.3c-1.2 0-2.1-1.1-2.1-2.4s.9-2.4 2.1-2.4 2.1 1.1 2.1 2.4-.9 2.4-2.1 2.4zm7 0c-1.2 0-2.1-1.1-2.1-2.4s.9-2.4 2.1-2.4 2.1 1.1 2.1 2.4-.9 2.4-2.1 2.4z"/>';

  const live = [];
  const tl = (fn) => { fn(); live.push(fn); };
  if (window.I18N) I18N.onChange(() => live.forEach((f) => { try { f(); } catch (e) {  } }));

  const mic = { target: null, listening: false, busy: false };
  const mics = [];
  function useMic(spot) {
    mics.push(spot);

    spot.buttons.forEach((b) => {
      b.onpointerdown = (e) => {
        if (e.button !== 0 || mic.busy) return;
        if (mic.listening) { mic.target = spot; spot.pressing = false; post({ type: "helpmic", on: false }); return; }
        mic.target = spot; spot.downAt = Date.now(); spot.pressing = true; mic.starting = true;
        try { b.setPointerCapture(e.pointerId); } catch (x) {  }
        post({ type: "helpmic", on: true });
      };
      const up = () => {
        if (!spot.pressing) return;
        spot.pressing = false;
        if (Date.now() - spot.downAt > 450 && mic.target === spot) { post({ type: "helpmic", on: false }); return; }

        if (spot.status && mic.target === spot && (mic.listening || mic.starting)) spot.status.textContent = t("feedback.mic.listening_tap");
      };
      b.onpointerup = up; b.onpointercancel = up;
      b.onclick = null;
    });
    return spot;
  }

  let ctx = null;
  function chime(up) {
    try {
      ctx = ctx || new (window.AudioContext || window.webkitAudioContext)();
      const t = ctx.currentTime;
      (up ? [740, 988] : [988, 740]).forEach((f, i) => {
        const o = ctx.createOscillator(), g = ctx.createGain();
        o.type = "sine"; o.frequency.value = f;
        const at = t + i * 0.09;
        g.gain.setValueAtTime(0.0001, at);
        g.gain.exponentialRampToValueAtTime(0.18, at + 0.015);
        g.gain.exponentialRampToValueAtTime(0.0001, at + 0.16);
        o.connect(g); g.connect(ctx.destination);
        o.start(at); o.stop(at + 0.18);
      });
    } catch (e) {  }
  }
  function micMessage(m) {
    const spot = mic.target;
    if (m.type === "helpmic" && typeof m.level === "number") {

      if (spot) {
        spot.buttons.forEach((b) => b.style.setProperty("--lvl", m.level));
        if (spot.bars) {

          const kids = [...spot.bars.children], mid = (kids.length - 1) / 2;
          kids.forEach((bar, i) => {
            const shape = 1 - Math.abs(i - mid) / (mid + 1) * 0.7;
            const v = Math.min(1, m.level * shape * (0.75 + Math.random() * 0.5));
            bar.style.height = (4 + Math.round(v * 40)) + "px"; bar.style.opacity = 0.45 + v * 0.55;
          });
        }
      }
      return;
    }
    if (m.type === "helpmic") {
      const was = mic.listening;
      mic.listening = !!m.on; mic.busy = !!m.busy; mic.starting = false;
      if (!was && mic.listening) chime(true);
      else if (was && !mic.listening) chime(false);
      mics.forEach((s) => {
        if (s.bars) s.bars.classList.toggle("on", s === spot && mic.listening);
        if (!(s === spot && mic.listening)) { s.levels = []; s.buttons.forEach((b) => b.style.setProperty("--lvl", 0)); if (s.bars) [...s.bars.children].forEach((bar) => { bar.style.height = "4px"; }); }
      });
      mics.forEach((s) => s.buttons.forEach((b) => { b.classList.toggle("on", s === spot && mic.listening); b.classList.toggle("busy", s === spot && mic.busy); }));
      if (!spot) return;
      const say = m.error || (mic.busy ? t("feedback.mic.writing") : mic.listening ? (spot && spot.pressing ? t("feedback.mic.listening_hold") : t("feedback.mic.listening_tap")) : "");
      if (spot.status) spot.status.textContent = say || spot.idle;
      if (spot.status) spot.status.classList.toggle("live", mic.listening || mic.busy);
      if (m.error && spot.status) setTimeout(() => { if (!mic.listening && !mic.busy) spot.status.textContent = spot.idle; }, 6000);
    } else if (m.type === "helpheard" && spot && m.final) {
      spot.onWords(String(m.text || "").trim());
    }
  }

  function hero(title, sub, idle) {
    const el = h("div", "hp-hero");
    const big = h("button", "hp-bigmic"); big.type = "button"; tl(() => { big.title = t("feedback.mic.press_and_talk"); }); big.append(h("span", "ring"), svg(MIC));
    const status = h("div", "hp-status", idle);
    const bars = h("div", "hp-bars");
    for (let i = 0; i < 9; i++) bars.append(h("span", ""));
    const h2 = h("h2", ""), p = h("p", "");
    tl(() => { h2.textContent = t(title); p.textContent = t(sub); });
    el.append(big, bars, h2, p, status);
    return { el, big, status, bars };
  }

  function bar(placeholder, sendTitle, bigShown) {
    const el = h("div", "hc-bar");
    const box = h("textarea", "hc-input"); box.rows = 1; box.maxLength = 2000;
    const small = h("button", "hc-mic"); small.type = "button"; small.append(svg(MIC));
    const send = h("button", "hc-send"); send.type = "button"; send.append(svg(SEND));
    tl(() => { box.placeholder = t(placeholder); small.title = t("feedback.mic.speak"); send.title = t(sendTitle); });
    el.append(box, small, send);
    const sync = () => {
      const typed = box.value.trim().length > 0;
      send.classList.toggle("hidden", !typed);
      small.classList.toggle("hidden", typed || (bigShown ? bigShown() : true));
    };
    const grow = () => { box.style.height = "auto"; box.style.height = Math.min(160, box.scrollHeight) + "px"; sync(); };
    box.addEventListener("input", grow);
    sync();
    return { el, box, small, send, grow, sync };
  }
  function addWords(box, words, grow) {
    box.value = (box.value.trim() ? box.value.trimEnd() + " " : "") + words;
    grow(); box.focus();
  }

  function head(page, title, lead) {
    const hd = h("div", "page-head"), d = h("div");
    const eb = h("div", "eyebrow"), h1 = h("h1", ""), ld = h("p", "lead");
    tl(() => { eb.textContent = t("feedback.help"); h1.textContent = t(title); ld.textContent = t(lead); });
    d.append(eb, h1, ld);
    hd.append(d); page.append(hd);
  }
  function thanks(text) {
    const d = h("div", "hp-thanks"), t = h("span", "tick"); t.append(svg(TICK));
    d.append(t, h("span", "", text));
    return d;
  }

  const waiting = new Map(); let nextReq = 1;
  function sendReport(report, done) {
    const req = nextReq++; waiting.set(req, done);
    post({ type: "fbsend", report: Object.assign({ how: "", name: "", log: false, setup: false, area: "other", req }, report) });
  }

  function stopMic(spot) { if (mic.listening && mic.target === spot) { post({ type: "helpmic", on: false }); return true; } return mic.busy && mic.target === spot; }
  window.LMH = { svg, MIC, SEND, hero, bar, addWords, head, thanks, useMic, micMessage, sendReport, stopMic, tl };

  const ideasPage = $("page-ideas");
  if (ideasPage) {
    head(ideasPage, "feedback.ideas.title", "feedback.ideas.lead");
    const card = h("section", "hp-card");
    const top = hero("feedback.ideas.hero", "feedback.hero_sub", "");
    const b = bar("feedback.ideas.placeholder", "feedback.ideas.send");
    const note = h("div", "hp-note");
    card.append(top.el, b.el, note);
    ideasPage.append(card);
    const send = () => {
      const text = b.box.value.trim();
      if (text.length < 3) { b.box.focus(); return; }
      b.send.disabled = true; note.textContent = t("feedback.sending");
      sendReport({ kind: "idea", text }, (m) => {
        b.send.disabled = false;
        if (!m.ok) { note.textContent = m.error || t("feedback.send_failed"); return; }
        b.box.value = ""; b.grow(); note.textContent = ""; note.append(thanks(t("feedback.ideas.thanks")));
        post({ type: "requests" });
      });
    };
    const ideaSpot = { buttons: [top.big, b.small], box: b.box, status: top.status, bars: top.bars, idle: "", onWords: (w) => { note.textContent = ""; addWords(b.box, w, b.grow); send(); } };
    b.send.onclick = () => { if (!stopMic(ideaSpot)) send(); };
    b.box.addEventListener("keydown", (e) => { if (e.key === "Enter" && !e.shiftKey) { e.preventDefault(); send(); } });
    useMic(ideaSpot);
  }

  const fbPage = $("page-feedback");
  if (fbPage) {
    head(fbPage, "feedback.page.title", "feedback.page.lead");
    const wrap = h("div", "fb-wrap"), main = h("div"), side = h("aside");
    wrap.append(main, side); fbPage.append(wrap);
    const card = h("section", "hp-card");
    const q = h("h2", "hp-q"); tl(() => { q.textContent = t("feedback.page.question"); }); card.append(q);
    const stars = h("div", "hp-stars"); let rating = 0;
    const WORDS = ["", "Not good", "Could be better", "It's OK", "Good", "Love it"];
    const SHOWN = (n) => (n ? t("feedback.stars." + n) : "");
    const word = h("div", "hp-starword", "");
    for (let i = 1; i <= 5; i++) {
      const s = h("button", "hp-star"); s.type = "button"; tl(() => { s.title = SHOWN(i); }); s.append(svg(STAR));
      s.onclick = () => { rating = i; paint(); more.classList.remove("hidden"); b.box.focus(); };
      s.onmouseenter = () => paint(i); s.onmouseleave = () => paint();
      stars.append(s);
    }
    const paint = (hover) => { const n = hover || rating; [...stars.children].forEach((s, k) => s.classList.toggle("on", k < n)); word.textContent = SHOWN(n); };
    const more = h("div", "hp-more hidden");
    const top = hero("feedback.page.hero", "feedback.hero_sub", "");
    top.el.classList.add("small");
    const b = bar("feedback.page.placeholder", "feedback.page.send");
    const note = h("div", "hp-note");
    more.append(top.el, b.el, note);
    card.append(stars, word, more);
    main.append(card);
    const send = () => {
      if (!rating) return;
      b.send.disabled = true; note.textContent = t("feedback.sending");
      sendReport({ kind: "idea", area: "feedback", text: "Rating: " + rating + " of 5 (" + WORDS[rating] + ")" + (b.box.value.trim() ? "\n\n" + b.box.value.trim() : "") }, (m) => {
        b.send.disabled = false;
        if (!m.ok) { note.textContent = m.error || t("feedback.send_failed"); return; }
        rating = 0; paint(); b.box.value = ""; b.grow(); more.classList.add("hidden");
        card.querySelectorAll(".hp-thanks").forEach((x) => x.remove());
        card.append(thanks(t("feedback.page.thanks")));
        post({ type: "requests" });
      });
    };
    const fbSpot = { buttons: [top.big, b.small], box: b.box, status: top.status, bars: top.bars, idle: "", onWords: (w) => { addWords(b.box, w, b.grow); if (rating) send(); } };
    b.send.onclick = () => { if (!stopMic(fbSpot)) send(); };
    b.box.addEventListener("keydown", (e) => { if (e.key === "Enter" && !e.shiftKey) { e.preventDefault(); send(); } });
    useMic(fbSpot);

    const dc = h("div", "fb-discord");
    const dh = h("h3", ""), dp = h("p", ""), ul = h("ul"), join = h("button", "fb-join"), mail = h("p", "fb-mail");
    tl(() => {
      dh.textContent = t("feedback.discord.title"); dp.textContent = t("feedback.discord.text");
      ul.textContent = "";
      ["feedback.discord.point1", "feedback.discord.point2", "feedback.discord.point3"].forEach((k) => ul.append(h("li", "", t(k))));
      join.textContent = t("feedback.discord.join"); mail.textContent = t("feedback.discord.mail");
    });
    dc.append(svg(DISCORD, "logo"), dh, dp);
    join.onclick = () => post({ type: "discord" });
    dc.append(ul, join, mail);
    side.append(dc);
  }

  window.feedbackMessage = (m) => {
    if (m.type === "fbsent") { const w = waiting.get(m.req); if (w) { waiting.delete(m.req); w(m); } }
  };
  window.feedbackOpened = () => {};

  window.askRun = () => {
    document.querySelectorAll(".hp-toast").forEach((x) => x.remove());
    const t = h("div", "hp-toast");
    const close = h("button", "hp-x", "×"); close.type = "button"; close.title = window.t("feedback.not_now"); close.onclick = () => t.remove();
    const row = h("div", "hp-stars small");
    const WORDS = ["", "Not good", "Could be better", "It's OK", "Good", "Loved it"];
    for (let i = 1; i <= 5; i++) {
      const s = h("button", "hp-star"); s.type = "button"; s.title = i === 5 ? window.t("feedback.run.loved") : window.t("feedback.stars." + i); s.append(svg(STAR));
      s.onmouseenter = () => [...row.children].forEach((x, k) => x.classList.toggle("on", k < i));
      s.onclick = () => {
        row.onmouseleave = null;
        sendReport({ kind: "idea", area: "feedback", text: "After a lab run: " + i + " of 5 (" + WORDS[i] + ")" }, () => {});
        t.textContent = "";
        const more = h("button", "link-button", window.t("feedback.run.more"));
        more.onclick = () => { t.remove(); showPage("ideas", window.t("feedback.help"), window.t("feedback.ideas.title")); };
        t.append(thanks(window.t("feedback.run.thanks")), more);
        setTimeout(() => t.remove(), 12000);
      };
      row.append(s);
    }
    row.onmouseleave = () => [...row.children].forEach((x) => x.classList.remove("on"));
    t.append(close, h("b", "", window.t("feedback.run.question")), row);
    document.body.append(t);
    setTimeout(() => { if (t.isConnected && t.querySelector(".hp-stars")) t.remove(); }, 120000);
  };
})();
