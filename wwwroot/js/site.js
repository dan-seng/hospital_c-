// HospitalMS UI interactions
(function () {
  const toggle = document.getElementById('hmsMenuToggle');
  const sidebar = document.getElementById('hmsSidebar');
  const overlay = document.getElementById('hmsSidebarOverlay');

  if (!toggle || !sidebar || !overlay) return;

  function openMenu() {
    sidebar.classList.add('open');
    overlay.classList.add('open');
    toggle.setAttribute('aria-expanded', 'true');
    document.body.style.overflow = 'hidden';
  }

  function closeMenu() {
    sidebar.classList.remove('open');
    overlay.classList.remove('open');
    toggle.setAttribute('aria-expanded', 'false');
    document.body.style.overflow = '';
  }

  toggle.addEventListener('click', function () {
    if (sidebar.classList.contains('open')) closeMenu();
    else openMenu();
  });

  overlay.addEventListener('click', closeMenu);

  window.addEventListener('resize', function () {
    if (window.innerWidth >= 992) closeMenu();
  });

  sidebar.querySelectorAll('a').forEach(function (link) {
    link.addEventListener('click', function () {
      if (window.innerWidth < 992) closeMenu();
    });
  });

  // Modern confirmation modal for delete/action forms
  const modalEl = document.getElementById('hmsConfirmModal');
  const messageEl = document.getElementById('hmsConfirmMessage');
  const submitBtn = document.getElementById('hmsConfirmSubmit');

  if (modalEl && messageEl && submitBtn && typeof bootstrap !== 'undefined') {
    const confirmModal = new bootstrap.Modal(modalEl);
    let pendingForm = null;

    document.querySelectorAll('form[onsubmit*="confirm("]').forEach(function (form) {
      const raw = form.getAttribute('onsubmit') || '';
      const match = raw.match(/confirm\(['"](.+?)['"]\)/);
      const text = match ? match[1] : 'Are you sure you want to proceed?';
      form.removeAttribute('onsubmit');
      form.dataset.confirmText = text;

      form.addEventListener('submit', function (e) {
        if (form.dataset.confirmed === 'true') {
          form.dataset.confirmed = '';
          return;
        }
        e.preventDefault();
        pendingForm = form;
        messageEl.textContent = form.dataset.confirmText;
        confirmModal.show();
      });
    });

    submitBtn.addEventListener('click', function () {
      if (!pendingForm) return;
      const target = pendingForm;
      pendingForm = null;
      confirmModal.hide();
      target.dataset.confirmed = 'true';
      target.submit();
    });
  }
})();
