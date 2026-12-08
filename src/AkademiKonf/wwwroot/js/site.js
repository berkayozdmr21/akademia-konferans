/* AKADEMİA 2027 — etkileşimler ve animasyonlar */
(() => {
  "use strict";
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => Array.from(r.querySelectorAll(s));
  const reduce = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const fine = window.matchMedia("(pointer: fine)").matches;

  /* ---------- Navigasyon ---------- */
  const nav = $(".nav");
  let lastY = 0;
  const progress = $(".scroll-progress");
  const onScroll = () => {
    const y = window.scrollY;
    if (nav) {
      nav.classList.toggle("scrolled", y > 20);
      nav.classList.toggle("hide", y > lastY && y > 400 && !document.body.classList.contains("nav-open"));
    }
    lastY = y;
    if (progress) {
      const h = document.documentElement.scrollHeight - innerHeight;
      progress.style.transform = `scaleX(${h > 0 ? y / h : 0})`;
    }
  };
  addEventListener("scroll", onScroll, { passive: true });
  onScroll();

  $(".burger")?.addEventListener("click", () => {
    const open = document.body.classList.toggle("nav-open");
    nav.classList.toggle("open", open);
    $(".burger").setAttribute("aria-expanded", open);
  });
  $$(".mobile-menu a").forEach(a => a.addEventListener("click", () => {
    document.body.classList.remove("nav-open"); nav.classList.remove("open");
  }));

  /* ---------- Scroll reveal ---------- */
  const io = new IntersectionObserver(entries => {
    entries.forEach(e => {
      if (e.isIntersecting) { e.target.classList.add("in"); io.unobserve(e.target); }
    });
  }, { threshold: .12, rootMargin: "0px 0px -60px 0px" });
  $$(".reveal").forEach(el => io.observe(el));
  $$("[data-stagger]").forEach(group => {
    $$(".reveal", group).forEach((el, i) => el.style.setProperty("--d", `${i * 0.08}s`));
  });

  /* ---------- Sayaçlar ---------- */
  const countIO = new IntersectionObserver(entries => {
    entries.forEach(e => {
      if (!e.isIntersecting) return;
      const el = e.target, target = +el.dataset.count, dur = 1800, t0 = performance.now();
      const step = t => {
        const p = Math.min(1, (t - t0) / dur), eased = 1 - Math.pow(1 - p, 4);
        el.textContent = Math.round(target * eased).toLocaleString("tr-TR");
        if (p < 1) requestAnimationFrame(step);
      };
      reduce ? (el.textContent = target.toLocaleString("tr-TR")) : requestAnimationFrame(step);
      countIO.unobserve(el);
    });
  }, { threshold: .5 });
  $$("[data-count]").forEach(el => countIO.observe(el));

  /* ---------- Geri sayım ---------- */
  const cd = $("[data-countdown]");
  if (cd) {
    const target = new Date(cd.dataset.countdown).getTime();
    const parts = { d: $("[data-cd=d]", cd), h: $("[data-cd=h]", cd), m: $("[data-cd=m]", cd), s: $("[data-cd=s]", cd) };
    const pad = n => String(n).padStart(2, "0");
    const tick = () => {
      let diff = Math.max(0, target - Date.now());
      const d = Math.floor(diff / 864e5); diff -= d * 864e5;
      const h = Math.floor(diff / 36e5); diff -= h * 36e5;
      const m = Math.floor(diff / 6e4); diff -= m * 6e4;
      const s = Math.floor(diff / 1e3);
      parts.d.textContent = d; parts.h.textContent = pad(h); parts.m.textContent = pad(m); parts.s.textContent = pad(s);
    };
    tick(); setInterval(tick, 1000);
    const bar = $(".cd-progress .bar i");
    if (bar) setTimeout(() => (bar.style.width = bar.dataset.w + "%"), 600);
  }

  /* ---------- Spot ışığı kartlar ---------- */
  if (fine) {
    document.addEventListener("pointermove", e => {
      const card = e.target.closest?.(".spot");
      if (!card) return;
      const r = card.getBoundingClientRect();
      card.style.setProperty("--mx", `${e.clientX - r.left}px`);
      card.style.setProperty("--my", `${e.clientY - r.top}px`);
    });
  }

  /* ---------- 3B eğim (konuşmacı kartları) ---------- */
  if (fine && !reduce) {
    $$(".speaker").forEach(card => {
      const inner = $(".speaker-inner", card);
      card.addEventListener("mousemove", e => {
        const r = card.getBoundingClientRect();
        const x = (e.clientX - r.left) / r.width - .5, y = (e.clientY - r.top) / r.height - .5;
        inner.style.transform = `rotateY(${x * 12}deg) rotateX(${-y * 12}deg) translateZ(0)`;
      });
      card.addEventListener("mouseleave", () => (inner.style.transform = ""));
    });

    /* Manyetik butonlar */
    $$(".magnetic").forEach(btn => {
      btn.addEventListener("mousemove", e => {
        const r = btn.getBoundingClientRect();
        btn.style.transform = `translate(${(e.clientX - r.left - r.width / 2) * .25}px, ${(e.clientY - r.top - r.height / 2) * .35}px)`;
      });
      btn.addEventListener("mouseleave", () => (btn.style.transform = ""));
    });
  }

  /* ---------- Sekmeler (program) ---------- */
  $$("[data-tabs]").forEach(wrap => {
    const tabs = $$(".tab", wrap), ind = $(".tab-ind", wrap);
    const scope = wrap.closest("[data-tabs-scope]") || document;
    const move = t => { if (ind) { ind.style.left = t.offsetLeft + "px"; ind.style.width = t.offsetWidth + "px"; } };
    const activate = t => {
      tabs.forEach(x => { x.classList.toggle("active", x === t); x.setAttribute("aria-selected", x === t); });
      $$(".day-panel", scope).forEach(p => p.classList.toggle("active", p.id === t.dataset.target));
      move(t);
    };
    tabs.forEach(t => t.addEventListener("click", () => activate(t)));
    const initial = tabs.find(t => t.classList.contains("active")) || tabs[0];
    requestAnimationFrame(() => activate(initial));
    addEventListener("resize", () => move(tabs.find(t => t.classList.contains("active"))));
  });

  /* Program filtreleri */
  $$("[data-filter-group]").forEach(group => {
    const scope = group.closest("[data-tabs-scope]") || document;
    group.addEventListener("click", e => {
      const btn = e.target.closest(".filter-btn");
      if (!btn) return;
      $$(".filter-btn", group).forEach(b => b.classList.toggle("active", b === btn));
      const f = btn.dataset.filter;
      $$(".slot", scope).forEach(s => s.classList.toggle("hidden", f !== "all" && s.dataset.track !== f && s.dataset.format !== f));
      $$(".day-panel", scope).forEach(p => {
        const empty = $(".empty", p);
        if (empty) empty.hidden = $$(".slot:not(.hidden)", p).length > 0;
      });
    });
  });

  /* Konuşmacı filtreleri */
  const spFilter = $("[data-speaker-filter]");
  if (spFilter) {
    spFilter.addEventListener("click", e => {
      const btn = e.target.closest(".filter-btn");
      if (!btn) return;
      $$(".filter-btn", spFilter).forEach(b => b.classList.toggle("active", b === btn));
      const f = btn.dataset.filter;
      $$("[data-sp-track]").forEach(c => {
        const show = f === "all" || c.dataset.spTrack === f;
        c.style.display = show ? "" : "none";
        if (show) { c.classList.remove("in"); requestAnimationFrame(() => c.classList.add("in")); }
      });
    });
    const pre = spFilter.dataset.initial;
    if (pre) $(`.filter-btn[data-filter="${pre}"]`, spFilter)?.click();
  }

  /* ---------- Toast ---------- */
  window.toast = (msg, ms = 4200) => {
    let t = $(".toast");
    if (!t) { t = document.createElement("div"); t.className = "toast"; t.setAttribute("role", "status"); document.body.appendChild(t); }
    t.textContent = msg;
    requestAnimationFrame(() => t.classList.add("show"));
    clearTimeout(t._h); t._h = setTimeout(() => t.classList.remove("show"), ms);
  };
  const initialToast = document.body.dataset.toast;
  if (initialToast) setTimeout(() => toast(initialToast), 400);

  /* ---------- Bülten ---------- */
  $$("[data-newsletter]").forEach(form => form.addEventListener("submit", async e => {
    e.preventDefault();
    const input = $("input[type=email]", form), btn = $("button", form);
    if (!input.checkValidity()) { input.reportValidity(); return; }
    btn.disabled = true;
    try {
      const token = $("input[name=__RequestVerificationToken]")?.value;
      const res = await fetch("/api/bulten", {
        method: "POST",
        headers: { "Content-Type": "application/json", "RequestVerificationToken": token || "" },
        body: JSON.stringify({ email: input.value })
      });
      const data = await res.json().catch(() => ({}));
      toast(res.ok ? data.message : "Kayıt sırasında bir sorun oluştu. Lütfen e-postanızı kontrol edin.");
      if (res.ok) input.value = "";
    } catch { toast("Bağlantı hatası, lütfen tekrar deneyin."); }
    btn.disabled = false;
  }));

  /* ---------- Konfeti ---------- */
  window.confetti = () => {
    if (reduce) return;
    const c = document.createElement("canvas"); c.className = "confetti"; document.body.appendChild(c);
    const ctx = c.getContext("2d"); c.width = innerWidth; c.height = innerHeight;
    const cols = ["#7a1e2c", "#a8741a", "#2f5577", "#2f6b4f", "#d9c9a8", "#8c3b47"];
    const ps = Array.from({ length: 180 }, () => ({
      x: innerWidth / 2 + (Math.random() - .5) * 200, y: innerHeight * .35,
      vx: (Math.random() - .5) * 16, vy: Math.random() * -16 - 4, g: .35 + Math.random() * .15,
      s: 5 + Math.random() * 7, r: Math.random() * 6, vr: (Math.random() - .5) * .3, c: cols[Math.floor(Math.random() * cols.length)]
    }));
    let f = 0;
    const draw = () => {
      ctx.clearRect(0, 0, c.width, c.height);
      ps.forEach(p => {
        p.vy += p.g; p.vx *= .99; p.x += p.vx; p.y += p.vy; p.r += p.vr;
        ctx.save(); ctx.translate(p.x, p.y); ctx.rotate(p.r); ctx.fillStyle = p.c;
        ctx.fillRect(-p.s / 2, -p.s / 4, p.s, p.s / 2); ctx.restore();
      });
      if (++f < 220) requestAnimationFrame(draw); else c.remove();
    };
    draw();
  };

  /* ---------- Kopyala ---------- */
  $$("[data-copy]").forEach(b => b.addEventListener("click", async () => {
    try { await navigator.clipboard.writeText(b.dataset.copy); toast("Takip kodu kopyalandı."); } catch { }
  }));

  /* ---------- Karakter sayacı ---------- */
  $$("[data-counter]").forEach(el => {
    const [min, max] = el.dataset.counter.split(",").map(Number);
    const out = document.createElement("span"); out.className = "counter"; el.parentElement.appendChild(out);
    const upd = () => {
      const n = el.value.length;
      out.textContent = min ? `${n} / ${min}–${max}` : `${n} / ${max}`;
      out.className = "counter " + (n > max ? "warn" : n >= (min || 1) ? "ok" : "");
    };
    el.addEventListener("input", upd); upd();
  });

  /* ---------- Dosya bırakma alanı ---------- */
  $$(".dropzone").forEach(z => {
    const input = $("input[type=file]", z), name = $(".fname", z);
    ["dragenter", "dragover"].forEach(ev => z.addEventListener(ev, () => z.classList.add("drag")));
    ["dragleave", "drop"].forEach(ev => z.addEventListener(ev, () => z.classList.remove("drag")));
    input.addEventListener("change", () => {
      const f = input.files[0];
      if (!f) { name.textContent = ""; return; }
      if (f.size > 10 * 1024 * 1024) { toast("Dosya 10 MB'tan büyük olamaz."); input.value = ""; name.textContent = ""; return; }
      name.textContent = `${f.name} · ${(f.size / 1024 / 1024).toFixed(2)} MB`;
    });
  });

  /* ---------- Çok adımlı form (sihirbaz) ---------- */
  $$("[data-wizard]").forEach(form => {
    const steps = $$(".wz-step", form);
    const items = $$(".wz-item");
    const bar = $(".wz-progress i");
    const prev = $("[data-prev]", form), next = $("[data-next]", form), submit = $("[data-submit]", form);
    let cur = 0;

    // Sunucu doğrulama hatası varsa ilgili adımdan başla
    const errStep = steps.findIndex(s => s.querySelector(".input-validation-error, .field-validation-error:not(:empty)"));
    if (errStep > -1) cur = errStep;

    const fieldsOf = s => $$("input, select, textarea", s).filter(f => !f.closest(".hp") && f.type !== "hidden");
    const markField = f => {
      const wrap = f.closest(".field");
      const ok = f.checkValidity();
      if (!wrap) return ok;
      wrap.classList.toggle("invalid", !ok);
      let msg = wrap.querySelector(".field-error");
      if (!ok) {
        if (!msg) { msg = document.createElement("span"); msg.className = "field-error"; wrap.appendChild(msg); }
        msg.textContent = f.dataset.msg || f.validationMessage;
      } else if (msg) msg.remove();
      return ok;
    };
    const validate = i => {
      let ok = true, first = null;
      fieldsOf(steps[i]).forEach(f => { if (!markField(f)) { ok = false; first = first || f; } });
      const group = steps[i].querySelector("[data-require-one]");
      if (group && !$$("input:checked", group).length) {
        ok = false; toast(group.dataset.requireOne);
      }
      if (first) first.focus({ preventScroll: false });
      return ok;
    };
    fieldsOf(form).forEach(f => f.addEventListener("blur", () => f.closest(".field.invalid") && markField(f)));
    fieldsOf(form).forEach(f => f.addEventListener("input", () => f.closest(".field.invalid") && markField(f)));

    const buildReview = () => {
      const box = $("[data-review]", form);
      if (!box) return;
      box.innerHTML = "";
      $$("[data-review-label]", form).forEach(f => {
        let v;
        if (f.type === "checkbox") v = f.checked ? "Evet" : "Hayır";
        else if (f.tagName === "SELECT") v = f.options[f.selectedIndex]?.text;
        else if (f.type === "radio") { if (!f.checked) return; v = f.closest(".opt")?.querySelector("b")?.textContent || f.value; }
        else if (f.type === "file") v = f.files[0]?.name || "—";
        else v = f.value;
        if (f.dataset.reviewGroup) {
          const all = $$(`[data-review-group="${f.dataset.reviewGroup}"]:checked`, form).map(x => x.closest(".opt")?.querySelector("b")?.textContent);
          if (box.querySelector(`[data-g="${f.dataset.reviewGroup}"]`)) return;
          v = all.join(", ") || "—";
        }
        const row = document.createElement("div");
        if (f.dataset.reviewGroup) row.dataset.g = f.dataset.reviewGroup;
        const k = document.createElement("span"); k.className = "k"; k.textContent = f.dataset.reviewLabel;
        const val = document.createElement("span"); val.className = "v";
        const t = (v || "—").toString();
        val.textContent = t.length > 220 ? t.slice(0, 220) + "…" : t;
        row.append(k, val); box.appendChild(row);
      });
    };

    const show = i => {
      cur = i;
      steps.forEach((s, j) => s.classList.toggle("active", j === i));
      items.forEach((it, j) => { it.classList.toggle("active", j === i); it.classList.toggle("done", j < i); });
      if (bar) bar.style.width = `${((i + 1) / steps.length) * 100}%`;
      prev.style.visibility = i === 0 ? "hidden" : "visible";
      next.hidden = i === steps.length - 1;
      submit.hidden = i !== steps.length - 1;
      if (i === steps.length - 1) buildReview();
      const top = form.getBoundingClientRect().top + scrollY - 120;
      if (scrollY > top) scrollTo({ top, behavior: "smooth" });
    };
    next.addEventListener("click", () => { if (validate(cur)) show(cur + 1); });
    prev.addEventListener("click", () => show(cur - 1));
    items.forEach((it, j) => it.addEventListener("click", () => { if (j < cur) show(j); }));
    form.addEventListener("keydown", e => {
      if (e.key === "Enter" && e.target.tagName === "INPUT" && cur < steps.length - 1) { e.preventDefault(); next.click(); }
    });
    form.addEventListener("submit", e => {
      for (let i = 0; i < steps.length; i++) {
        if (!validate(i)) { e.preventDefault(); show(i); return; }
      }
      submit.disabled = true;
      submit.innerHTML = '<span class="spinner"></span> Gönderiliyor…';
    });
    show(cur);
  });
})();
