
    document.addEventListener('DOMContentLoaded', function () {
                const loginTab = document.getElementById("loginTab");
    const signupTab = document.getElementById("signupTab");
    const loginForm = document.getElementById("loginForm");
    const signupForm = document.getElementById("signupForm");
    const toSignup = document.getElementById("toSignup");
    const toLogin = document.getElementById("toLogin");

    loginTab.addEventListener("click", function () {
        loginTab.classList.add("active");
    signupTab.classList.remove("active");
    loginForm.classList.remove("d-none");
    signupForm.classList.add("d-none");
                });

    signupTab.addEventListener("click", function () {
        signupTab.classList.add("active");
    loginTab.classList.remove("active");
    signupForm.classList.remove("d-none");
    loginForm.classList.add("d-none");
                });

    if (toSignup) {
        toSignup.addEventListener("click", function (e) {
            e.preventDefault();
            signupTab.click();
        });
                }

    if (toLogin) {
        toLogin.addEventListener("click", function (e) {
            e.preventDefault();
            loginTab.click();
        });
                }
            });
