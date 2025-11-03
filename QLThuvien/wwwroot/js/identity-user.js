// client behavior for IdentityUsers Index
(function () {
    function init() {
        const search = document.getElementById('userSearch');
        const table = document.getElementById('userTable');
        if (!table) return;

        const rows = Array.from(table.querySelectorAll('tbody tr'));

        // client-side search (name or email)
        if (search) {
            search.addEventListener('input', function () {
                const q = (this.value || '').trim().toLowerCase();
                rows.forEach(r => {
                    const name = (r.children[0].textContent || '').toLowerCase();
                    const email = (r.children[1].textContent || '').toLowerCase();
                    r.style.display = (name.includes(q) || email.includes(q) || q === '') ? '' : 'none';
                });
            });
        }

        // delete confirmation
        table.addEventListener('click', function (e) {
            const target = e.target.closest('.btn-delete');
            if (!target) return;
            e.preventDefault();
            const href = target.getAttribute('href');
            const name = target.getAttribute('data-name') || 'người dùng';
            if (confirm(`Bạn có chắc muốn xóa tài khoản "${name}"?`)) {
                // perform navigation to delete action (server handles)
                window.location.href = href;
            }
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();