(function () {
    document.querySelectorAll('form[data-line-items]').forEach(function (form) {
        var body = form.querySelector('#lineItemsBody');
        var addBtn = form.querySelector('#addLineBtn');
        var template = form.querySelector('#lineRowTemplate');
        if (!body || !addBtn || !template) return;

        var priceField = form.getAttribute('data-price-field') || 'UnitPrice';
        var prefix = form.getAttribute('data-currency-prefix') || '$';
        var subtotalEl = form.querySelector('#' + (form.getAttribute('data-subtotal-id') || ''));
        var grandTotalEl = form.querySelector('#' + (form.getAttribute('data-grand-total-id') || ''));
        var discountInput = form.querySelector(form.getAttribute('data-discount-input') || '');

        function format(value) {
            return prefix + (Number.isFinite(value) ? value : 0).toFixed(2);
        }

        function renumber() {
            body.querySelectorAll('.line-row').forEach(function (row, index) {
                row.querySelectorAll('select, input').forEach(function (el) {
                    var name = el.getAttribute('name');
                    if (!name) return;
                    el.setAttribute('name', name.replace(/Items\[\d+\]/, 'Items[' + index + ']').replace('__name__', 'Items[' + index + ']'));
                });
            });
        }

        function recalc() {
            var subtotal = 0;
            body.querySelectorAll('.line-row').forEach(function (row) {
                var qtyInput = row.querySelector('.qty-input');
                var priceInput = row.querySelector('.price-input');
                var qty = parseFloat(qtyInput ? qtyInput.value : '0') || 0;
                var price = parseFloat(priceInput ? priceInput.value : '0') || 0;
                var total = qty * price;
                var totalEl = row.querySelector('.line-total');
                if (totalEl) totalEl.textContent = format(total);
                subtotal += total;
            });
            var discount = discountInput ? (parseFloat(discountInput.value) || 0) : 0;
            if (subtotalEl) subtotalEl.textContent = format(subtotal);
            if (grandTotalEl) grandTotalEl.textContent = format(Math.max(0, subtotal - discount));
        }

        addBtn.addEventListener('click', function () {
            body.appendChild(template.content.firstElementChild.cloneNode(true));
            renumber();
            recalc();
        });

        body.addEventListener('click', function (event) {
            if (!event.target.closest('.remove-line')) return;
            var rows = body.querySelectorAll('.line-row');
            if (rows.length <= 1) {
                var row = rows[0];
                row.querySelectorAll('select').forEach(function (s) { s.value = ''; });
                row.querySelector('.qty-input').value = 1;
                row.querySelector('.price-input').value = '0.00';
                recalc();
                return;
            }
            event.target.closest('.line-row').remove();
            renumber();
            recalc();
        });

        body.addEventListener('input', function (event) {
            if (event.target.classList.contains('qty-input') || event.target.classList.contains('price-input')) {
                recalc();
            }
        });

        if (discountInput) discountInput.addEventListener('input', recalc);
        form.setAttribute('data-price-field', priceField);
        renumber();
        recalc();
    });
})();
