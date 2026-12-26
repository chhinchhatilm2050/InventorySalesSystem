(function () {
    function resetButton(form) {
        form.dataset.submitting = 'false';
        var button = form.querySelector('[type="submit"]');
        if (!button) return;
        button.disabled = false;
        var label = button.getAttribute('data-submit-label');
        if (label) button.textContent = label;
    }

    document.querySelectorAll('form[data-submit-once]').forEach(function (form) {
        form.addEventListener('submit', function (event) {
            if (form.dataset.submitting === 'true') {
                event.preventDefault();
                return;
            }

            if (window.jQuery && jQuery.validator && jQuery(form).data('validator')) {
                if (!jQuery(form).valid()) {
                    resetButton(form);
                    return;
                }
            } else if (typeof form.checkValidity === 'function' && !form.checkValidity()) {
                resetButton(form);
                return;
            }

            var button = form.querySelector('[type="submit"]');
            if (!button) return;
            form.dataset.submitting = 'true';
            button.disabled = true;
            var label = button.getAttribute('data-submit-label') || button.textContent.trim();
            button.setAttribute('data-submit-label', label);
            button.innerHTML = '<span class="spinner-border spinner-border-sm me-1" aria-hidden="true"></span>Saving...';
        });

        form.addEventListener('invalid', function () {
            resetButton(form);
        }, true);
    });
})();
