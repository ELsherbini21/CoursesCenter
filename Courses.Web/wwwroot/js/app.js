'use strict';

// Shared behaviour for every page.
const App = {
    /** POSTs JSON or form data and always sends the anti-forgery token. */
    async post(url, body) {
        const isForm = body instanceof FormData;
        const headers = { RequestVerificationToken: document.querySelector('meta[name="csrf-token"]').content };
        if (!isForm) headers['Content-Type'] = 'application/json';
        return fetch(url, { method: 'POST', headers, body: isForm ? body : JSON.stringify(body ?? {}) });
    },

    toast(message, icon = 'success') {
        Swal.fire({ toast: true, position: 'top-end', icon, title: message, showConfirmButton: false, timer: 4000, timerProgressBar: true });
    }
};

// Light and dark theme, remembered in the browser.
document.querySelectorAll('[data-theme-toggle]').forEach(button => button.addEventListener('click', () => {
    const next = document.documentElement.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
    document.documentElement.setAttribute('data-bs-theme', next);
    localStorage.setItem('theme', next);
    document.dispatchEvent(new CustomEvent('themechange'));
}));

// Messages left by the server for this page.
const flash = document.getElementById('flash');
if (flash?.dataset.success) App.toast(flash.dataset.success);
if (flash?.dataset.error) App.toast(flash.dataset.error, 'error');

// <form data-confirm="Delete this?"> asks before sending.
document.addEventListener('submit', async event => {
    const form = event.target;
    if (!form.dataset.confirm) return;

    event.preventDefault();
    const answer = await Swal.fire({
        title: 'Are you sure?', text: form.dataset.confirm, icon: 'warning',
        showCancelButton: true, confirmButtonText: 'Yes', confirmButtonColor: '#dc3545'
    });
    if (answer.isConfirmed) form.submit();
});

// <input data-table-search="#table"> filters the rows while typing.
document.querySelectorAll('[data-table-search]').forEach(input => input.addEventListener('input', () => {
    const term = input.value.trim().toLowerCase();
    document.querySelectorAll(`${input.dataset.tableSearch} tbody tr`)
        .forEach(row => row.hidden = !row.textContent.toLowerCase().includes(term));
}));

// <select data-filtered-by="#course"> shows only the options whose data-parent equals the chosen course.
document.querySelectorAll('select[data-filtered-by]').forEach(select => {
    const parent = document.querySelector(select.dataset.filteredBy);
    const options = [...select.querySelectorAll('option[data-parent]')];
    const apply = () => {
        options.forEach(option => option.hidden = option.disabled = option.dataset.parent !== parent.value);
        select.value = '';
    };
    parent.addEventListener('change', apply);
    apply();
});

// <input type="checkbox" data-submit-on-change> sends its form as soon as it changes.
document.querySelectorAll('[data-submit-on-change]').forEach(input =>
    input.addEventListener('change', () => input.form.requestSubmit()));
