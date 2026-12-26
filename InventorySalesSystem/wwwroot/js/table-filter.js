(function () {
    document.querySelectorAll('[data-table-filter]').forEach(function (form) {
        var table = document.getElementById(form.getAttribute('data-table-filter'));
        if (!table) return;
        var input = form.querySelector('[data-filter-input]');
        var status = form.querySelector('[data-filter-status]');
        var rows = Array.prototype.slice.call(table.querySelectorAll('tbody tr[data-search]'));
        var emptyRow = table.querySelector('tbody tr[data-filter-empty]');

        function apply() {
            var query = input ? input.value.trim().toLowerCase() : '';
            var statusValue = status ? status.value : '';
            var anyVisible = false;
            rows.forEach(function (row) {
                var text = (row.getAttribute('data-search') || '').toLowerCase();
                var rowStatus = row.getAttribute('data-status') || '';
                var visible = (!query || text.indexOf(query) !== -1) && (!statusValue || rowStatus === statusValue);
                row.hidden = !visible;
                if (visible) anyVisible = true;
            });
            if (emptyRow) emptyRow.hidden = anyVisible;
        }

        if (input) input.addEventListener('input', apply);
        if (status) status.addEventListener('change', apply);
        form.addEventListener('reset', function () { window.setTimeout(apply, 0); });
        apply();
    });
})();
