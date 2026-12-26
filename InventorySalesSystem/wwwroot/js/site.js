// Sidebar toggle (desktop collapse + mobile drawer)
(function () {
  var layout = document.querySelector('.app-layout');
  if (!layout) return;

  var desktopToggle = document.getElementById('sidebarToggle');
  var mobileToggle = document.getElementById('sidebarMobileToggle');
  var overlay = document.getElementById('sidebarOverlay');
  var key = 'iss.sidebar.collapsed';

  function isDesktop() { return window.matchMedia('(min-width: 992px)').matches; }

  function applySaved() {
    if (!isDesktop()) {
      layout.classList.remove('sidebar-collapsed');
      layout.classList.remove('sidebar-open');
      return;
    }
    var saved = localStorage.getItem(key);
    if (saved === '1') layout.classList.add('sidebar-collapsed');
    else layout.classList.remove('sidebar-collapsed');
  }

  applySaved();

  if (desktopToggle) {
    desktopToggle.addEventListener('click', function () {
      if (!isDesktop()) {
        layout.classList.toggle('sidebar-open');
        return;
      }
      layout.classList.toggle('sidebar-collapsed');
      localStorage.setItem(key, layout.classList.contains('sidebar-collapsed') ? '1' : '0');
    });
  }

  if (mobileToggle) {
    mobileToggle.addEventListener('click', function () {
      layout.classList.toggle('sidebar-open');
    });
  }

  if (overlay) {
    overlay.addEventListener('click', function () {
      layout.classList.remove('sidebar-open');
    });
  }

  window.addEventListener('resize', function () {
    if (isDesktop()) {
      layout.classList.remove('sidebar-open');
      applySaved();
    } else {
      layout.classList.remove('sidebar-collapsed');
    }
  });
  document.querySelectorAll("[data-auto-dismiss]").forEach(function (alertEl) {
    var ms = parseInt(alertEl.getAttribute("data-auto-dismiss"), 10) || 4000;
    setTimeout(function () {
      if (!alertEl.isConnected) return;
      if (window.bootstrap && window.bootstrap.Alert) {
        window.bootstrap.Alert.getOrCreateInstance(alertEl).close();
      } else {
        alertEl.classList.remove("show");
        setTimeout(function () { alertEl.remove(); }, 150);
      }
    }, ms);
  });
})();
