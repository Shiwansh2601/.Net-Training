// ==============================================================================
// JavaScript for Employee Management System
// Uses Vanilla JS for functioning, Bootstrap 5 components, and Fetch API
// ==============================================================================

document.addEventListener('DOMContentLoaded', function () {
    // 1. Auto-dismiss flash alerts (TempData alerts) after 4 seconds
    const alerts = document.querySelectorAll('.alert-dismissible');
    alerts.forEach(function (alertElement) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alertElement);
            if (bsAlert) {
                bsAlert.close();
            }
        }, 4000);
    });

    // 2. Client-side instant table search filter (as the user types)
    const searchInput = document.getElementById('searchInput');
    const employeeTable = document.getElementById('employeeTable');

    if (searchInput && employeeTable) {
        searchInput.addEventListener('keyup', function () {
            const filterValue = searchInput.value.toLowerCase().trim();
            const rows = employeeTable.querySelectorAll('tbody tr');

            rows.forEach(function (row) {
                // Ignore the empty message row if present
                if (row.cells.length < 5) return;

                const nameText = row.querySelector('.emp-name')?.textContent.toLowerCase() || '';
                const emailText = row.querySelector('.emp-email')?.textContent.toLowerCase() || '';
                const deptText = row.querySelector('.emp-dept')?.textContent.toLowerCase() || '';
                const desigText = row.querySelector('.emp-desig')?.textContent.toLowerCase() || '';

                if (nameText.includes(filterValue) ||
                    emailText.includes(filterValue) ||
                    deptText.includes(filterValue) ||
                    desigText.includes(filterValue)) {
                    row.style.display = '';
                } else {
                    row.style.display = 'none';
                }
            });
        });
    }

    // 3. Highlight current active nav item based on pathname
    const currentPath = window.location.pathname.toLowerCase();
    const navLinks = document.querySelectorAll('.navbar-nav .nav-link');
    navLinks.forEach(function (link) {
        const href = link.getAttribute('href')?.toLowerCase();
        if (href && (href === currentPath || (currentPath.startsWith('/employee') && href.includes('employee')))) {
            link.classList.add('active', 'fw-bold');
        }
    });
});
