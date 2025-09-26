(function () {
    var form = document.getElementById('resetForm');
    var pwd = document.getElementById('password');
    var confirm = document.getElementById('confirmPassword');
    var error = document.getElementById('confirmPasswordError');

    form.addEventListener('submit', function (e) {
        if (pwd.value !== confirm.value) {
            e.preventDefault();
            error.textContent = 'Passwords do not match.';
        } else {
            error.textContent = '';
        }
    });
})();