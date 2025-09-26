document.addEventListener('DOMContentLoaded', function () {
    const loginTab = document.getElementById('loginTab');
    const signupTab = document.getElementById('signupTab');
    const loginForm = document.getElementById('loginForm');
    const signupForm = document.getElementById('signupForm');
    const toSignup = document.getElementById('toSignup');
    const toLogin = document.getElementById('toLogin');

    function showLogin() {
        if (loginTab) loginTab.classList.add('active');
        if (signupTab) signupTab.classList.remove('active');
        if (loginForm) loginForm.classList.remove('d-none');
        if (signupForm) signupForm.classList.add('d-none');
    }

    function showSignup() {
        if (signupTab) signupTab.classList.add('active');
        if (loginTab) loginTab.classList.remove('active');
        if (signupForm) signupForm.classList.remove('d-none');
        if (loginForm) loginForm.classList.add('d-none');
    }

    if (loginTab) loginTab.addEventListener('click', function (e) {
        e.preventDefault();
        showLogin();
    });
    if (signupTab) signupTab.addEventListener('click', function (e) {
        e.preventDefault();
        showSignup();
    });
    if (toSignup) toSignup.addEventListener('click', function (e) {
        e.preventDefault();
        showSignup();
    });
    if (toLogin) toLogin.addEventListener('click', function (e) {
        e.preventDefault();
        showLogin();
    });
});

