// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
window.fmBanner = () => {
  const D = "M285 513L410 433L455 443L518 405L540 448L605 493L675 493L720 448L715 413L800 353L865 358L930 353L978 306L850 206L920 153L1030 238";
  const still = matchMedia("(prefers-reduced-motion:reduce)").matches;
  document.querySelectorAll(".fmb-box").forEach((box) => {
    box.innerHTML = `<a class="fmb"><span class="fmb-z"><svg viewBox="0 128 1236 458" preserveAspectRatio="xMidYMid slice" aria-hidden="true"><image width="1236" height="676"/><path d="${D}" pathLength="100" fill="none" stroke="#fff" stroke-width="9" stroke-linecap="round" stroke-linejoin="round" stroke-dasharray="9 200"/><circle r="13" fill="#fff" stroke="#0B0906" stroke-width="5"/></svg></span>
<span class="fmb-t"><b>Playing Path of Exile 2?</b><strong>Know the way to maps</strong><span class="fmb-s">The ultimate leveling overlay for Acts 1 to 6</span><small><i>From the makers of Lab Mate.</i> <i>Acts 5 and 6 added 11 Dec</i></small><span class="fmb-go">Get First Mate</span></span></a>`;
    box.querySelector(".fmb").href = box.dataset.href;
    box.querySelector("image").setAttribute("href", box.dataset.img);
    if ("close" in box.dataset) {
      const x = document.createElement("button");
      x.className = "fmb-x"; x.type = "button"; x.textContent = "\u00D7"; x.setAttribute("aria-label", "Close");
      x.onclick = () => { box.hidden = true; box.dispatchEvent(new Event("fmb-close")); };
      box.append(x);
    }
    const path = box.querySelector(".fmb-z path"), dot = box.querySelector("circle"), len = path.getTotalLength();
    const set = (k) => { path.style.strokeDashoffset = 9 - 100 * k; path.style.opacity = k > 0 && k < 1 ? .85 : 0; const q = path.getPointAtLength(len * k); dot.setAttribute("transform", `translate(${q.x} ${q.y})`); };
    set(0);
    if (still) return;
    let on = false;
    const step = (t) => { if (!on) return; set(Math.min(1, Math.max(0, (t / 1000 % 7 - .6) / 4.8))); requestAnimationFrame(step); };
    new IntersectionObserver((es) => { const was = on; on = es[es.length - 1].isIntersecting; if (on && !was) requestAnimationFrame(step); }).observe(box);
  });
};
