// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Безопасное отображение пароля: нельзя показать пароль, который браузер
// или менеджер паролей подставил автоматически. Показывать можно только тот
// пароль, который пользователь ввёл вручную (набрал или вставил).
(function () {
    var typedPasswords = new WeakSet();
    var autofilledValues = new WeakMap();

    function isPasswordInput(element) {
        return element && element.matches && element.matches('input[type="password"]');
    }

    function isAutofilled(input) {
        try {
            return input.matches(":-webkit-autofill") || input.matches(":autofill");
        } catch (e) {
            return false;
        }
    }

    function wasTypedByUser(input) {
        return typedPasswords.has(input);
    }

    function rememberAutofilledValue(input) {
        autofilledValues.set(input, input.value);
    }

    function getToggleButton(input) {
        return input.parentElement ? input.parentElement.querySelector(".password-toggle") : null;
    }

    function revealToggleButton(input) {
        var button = getToggleButton(input);
        if (button) {
            button.hidden = false;
        }
    }

    // Кнопка «глаз» появляется только после того, как пользователь сам начал
    // вводить пароль. При автозаполнении она остаётся скрытой.
    function handleUserTyping(event) {
        var target = event.target;
        if (!isPasswordInput(target)) {
            return;
        }

        if (event.type === "keydown") {
            // Только обычные печатные символы. Enter/стрелки (выбор подсказки
            // браузера) не должны открывать «глаз» для автозаполненного пароля.
            if (!event.key || event.key.length !== 1) {
                return;
            }
        } else if (event.type === "beforeinput") {
            var inputType = event.inputType || "";
            if (inputType !== "insertText" &&
                inputType !== "insertCompositionText" &&
                inputType !== "insertFromPaste" &&
                inputType !== "insertFromDrop") {
                return;
            }
        }

        typedPasswords.add(target);
        revealToggleButton(target);
    }

    document.addEventListener("keydown", handleUserTyping, true);
    document.addEventListener("paste", handleUserTyping, true);
    document.addEventListener("beforeinput", handleUserTyping, true);

    // Если браузер подставил пароль в уже открытое поле — сразу скрываем его.
    document.addEventListener("animationstart", function (event) {
        if (event.animationName !== "password-autofill-detected") {
            return;
        }

        var input = event.target;
        if (!input || !input.parentElement ||
            !input.parentElement.querySelector(".password-toggle")) {
            return;
        }

        rememberAutofilledValue(input);

        if (input.type === "text" && !wasTypedByUser(input)) {
            input.type = "password";
            var icon = input.parentElement.querySelector(".password-toggle span");
            if (icon) {
                icon.textContent = "visibility_off";
            }
        }
    }, true);

    // Запоминаем пароли, которые браузер успел подставить до загрузки скрипта.
    document.querySelectorAll('input[type="password"]').forEach(function (input) {
        if (isAutofilled(input)) {
            rememberAutofilledValue(input);
        }
    });

    function showSecurityHint(input) {
        var wrapper = input.closest(".input-wrapper");
        if (!wrapper) {
            return;
        }

        var hint = wrapper.parentElement.querySelector(".password-security-hint");
        if (!hint) {
            hint = document.createElement("p");
            hint.className = "password-security-hint";
            hint.setAttribute("role", "status");
            hint.textContent = "В целях безопасности пароль, подставленный браузером, нельзя показать. Введите его вручную, чтобы отобразить.";
            wrapper.insertAdjacentElement("afterend", hint);
        }

        hint.classList.add("is-visible");
        if (hint._hideTimer) {
            clearTimeout(hint._hideTimer);
        }
        hint._hideTimer = setTimeout(function () {
            hint.classList.remove("is-visible");
        }, 6000);
    }

    function isAutomaticallyFilled(input) {
        // Значение совпадает с тем, что подставил браузер, — показывать нельзя,
        // даже если пользователь нажал Enter, выбирая подсказку.
        if (autofilledValues.has(input) && input.value === autofilledValues.get(input)) {
            return true;
        }

        if (isAutofilled(input) && !wasTypedByUser(input)) {
            return true;
        }

        // Если поле уже содержит пароль, а пользователь его не вводил,
        // значит его подставил браузер или менеджер паролей.
        return input.value.length > 0 && !wasTypedByUser(input);
    }

    window.togglePasswordField = function (fieldId) {
        var passwordInput = document.getElementById(fieldId);
        if (!passwordInput) {
            return;
        }

        var toggleButton = passwordInput.parentElement.querySelector(".password-toggle span");

        // Пустое поле показывать бессмысленно: это также защищает от случая,
        // когда пользователь открыл «глаз» до автозаполнения пароля.
        if (passwordInput.type === "password" && passwordInput.value.length === 0) {
            return;
        }

        if (passwordInput.type === "password" && isAutomaticallyFilled(passwordInput)) {
            showSecurityHint(passwordInput);
            return;
        }

        if (passwordInput.type === "password") {
            passwordInput.type = "text";
            if (toggleButton) {
                toggleButton.textContent = "visibility";
            }
        } else {
            passwordInput.type = "password";
            if (toggleButton) {
                toggleButton.textContent = "visibility_off";
            }
        }
    };
})();
