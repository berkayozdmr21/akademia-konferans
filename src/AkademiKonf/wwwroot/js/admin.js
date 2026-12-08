/* Yönetim paneli etkileşimleri */
(() => {
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => Array.from(r.querySelectorAll(s));

  // Toplu seçim
  const all = $("[data-check-all]");
  const bulk = $(".bulkbar");
  const boxes = $$("[data-row-check]");
  const sync = () => {
    const n = boxes.filter(b => b.checked).length;
    if (bulk) { bulk.classList.toggle("show", n > 0); $("[data-count-sel]", bulk).textContent = n; }
    if (all) { all.checked = n > 0 && n === boxes.length; all.indeterminate = n > 0 && n < boxes.length; }
  };
  all?.addEventListener("change", () => { boxes.forEach(b => (b.checked = all.checked)); sync(); });
  boxes.forEach(b => b.addEventListener("change", sync));

  // Onay isteyen formlar
  $$("form[data-confirm]").forEach(f => f.addEventListener("submit", e => {
    if (!confirm(f.dataset.confirm)) e.preventDefault();
  }));

  // Filtre değişince formu gönder
  $$("[data-autosubmit]").forEach(el => el.addEventListener("change", () => el.form.submit()));
})();
