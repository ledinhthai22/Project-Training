var abp = abp || {};
(function () {

    abp.swagger = abp.swagger || {};

    // ── Helpers ────────────────────────────────────────────────────

    function addAntiForgeryTokenToXhr(xhr) {
        var antiForgeryToken = abp.security.antiForgery.getToken();
        if (antiForgeryToken) {
            xhr.setRequestHeader(abp.security.antiForgery.tokenHeaderName, antiForgeryToken);
        }
    }

    function getSelectedAuthType() {
        var authType = document.querySelector('input[name="authType"]:checked');
        return authType ? authType.value : 'jwt';
    }

    function createInput(container, id, title, type) {
        var wrapper = document.createElement('div');
        wrapper.className = 'wrapper';
        container.appendChild(wrapper);

        var label = document.createElement('label');
        label.innerText = title;
        wrapper.appendChild(label);

        var section = document.createElement('section');
        section.className = 'block-tablet col-10-tablet block-desktop col-10-desktop';
        wrapper.appendChild(section);

        var input = document.createElement('input');
        input.id = id;
        input.type = type ? type : 'text';
        input.style.width = '100%';
        section.appendChild(input);
    }

    function createRadioGroup(container) {
        var wrapper = document.createElement('div');
        wrapper.className = 'wrapper';
        wrapper.style.marginBottom = '12px';
        container.appendChild(wrapper);

        var label = document.createElement('label');
        label.innerText = 'Chọn kiểu xác thực:';
        label.style.fontWeight = 'bold';
        wrapper.appendChild(label);

        var radioWrapper = document.createElement('div');
        radioWrapper.style.marginTop = '6px';
        wrapper.appendChild(radioWrapper);

        // JWT option
        var jwtLabel = document.createElement('label');
        jwtLabel.style.marginRight = '16px';
        var jwtRadio = document.createElement('input');
        jwtRadio.type = 'radio';
        jwtRadio.name = 'authType';
        jwtRadio.value = 'jwt';
        jwtRadio.checked = true;
        jwtLabel.appendChild(jwtRadio);
        jwtLabel.appendChild(document.createTextNode(' JWT Bearer'));
        radioWrapper.appendChild(jwtLabel);

        // Basic option
        var basicLabel = document.createElement('label');
        var basicRadio = document.createElement('input');
        basicRadio.type = 'radio';
        basicRadio.name = 'authType';
        basicRadio.value = 'basic';
        basicLabel.appendChild(basicRadio);
        basicLabel.appendChild(document.createTextNode(' Basic Auth'));
        radioWrapper.appendChild(basicLabel);
    }


    function loginBasicAuth(callback) {
        var username = document.getElementById('userName').value;
        var password = document.getElementById('password').value;

        if (!username) {
            alert('Vui lòng nhập Username hoặc Email!');
            return;
        }
        if (!password) {
            alert('Vui lòng nhập Password!');
            return;
        }

        // Lưu dạng "Basic base64string" để addAuthToken nhận biết đúng loại
        var encoded = btoa(unescape(encodeURIComponent(username + ':' + password)));
        abp.auth.setToken('Basic ' + encoded);
        callback();
    }

   

    function loginJwt(callback) {
        var username = document.getElementById('userName').value;
        var password = document.getElementById('password').value;

        if (!username) {
            alert('Vui lòng nhập Username hoặc Email!');
            return;
        }
        if (!password) {
            alert('Vui lòng nhập Password!');
            return;
        }

        var xhr = new XMLHttpRequest();
        xhr.onreadystatechange = function () {
            if (xhr.readyState === XMLHttpRequest.DONE) {
                if (xhr.status === 200) {
                    var responseJSON = JSON.parse(xhr.responseText);
                    var result = responseJSON.result;
                    var expireDate = new Date(Date.now() + (result.expireInSeconds * 1000));
                    abp.auth.setToken(result.accessToken, expireDate);
                    callback();
                } else {
                    alert('Đăng nhập thất bại! Vui lòng kiểm tra lại thông tin.');
                }
            }
        };

        xhr.open('POST', '/api/TokenAuth/Authenticate', true);
        xhr.setRequestHeader('Content-type', 'application/json');
        addAntiForgeryTokenToXhr(xhr);
        xhr.send(JSON.stringify({
            usernameOrEmailAddress: username,
            password: password
        }));
    }

    // ── Public API ─────────────────────────────────────────────────

    abp.swagger.login = function (callback) {
        var authType = getSelectedAuthType();
        if (authType === 'basic') {
            loginBasicAuth(callback);
        } else {
            loginJwt(callback);
        }
    };

    abp.swagger.logout = function () {
        abp.auth.clearToken();
    };

    abp.swagger.closeAuthDialog = function () {
        var dialog = document.getElementById('abp-auth-dialog');
        if (dialog) {
            document.getElementsByClassName("swagger-ui")[1].removeChild(dialog);
        }
    };

    abp.swagger.openAuthDialog = function (loginCallback) {
        abp.swagger.closeAuthDialog();

        // Root dialog
        var abpAuthDialog = document.createElement('div');
        abpAuthDialog.className = 'dialog-ux';
        abpAuthDialog.id = 'abp-auth-dialog';
        document.getElementsByClassName("swagger-ui")[1].appendChild(abpAuthDialog);

        // Backdrop
        var backdrop = document.createElement('div');
        backdrop.className = 'backdrop-ux';
        abpAuthDialog.appendChild(backdrop);

        // Modal
        var modalUx = document.createElement('div');
        modalUx.className = 'modal-ux';
        abpAuthDialog.appendChild(modalUx);

        var modalDialogUx = document.createElement('div');
        modalDialogUx.className = 'modal-dialog-ux';
        modalUx.appendChild(modalDialogUx);

        var modalUxInner = document.createElement('div');
        modalUxInner.className = 'modal-ux-inner';
        modalDialogUx.appendChild(modalUxInner);

        // Header
        var modalUxHeader = document.createElement('div');
        modalUxHeader.className = 'modal-ux-header';
        modalUxInner.appendChild(modalUxHeader);

        var modalHeader = document.createElement('h3');
        modalHeader.innerText = 'Đăng nhập';
        modalUxHeader.appendChild(modalHeader);

        // Content
        var modalUxContent = document.createElement('div');
        modalUxContent.className = 'modal-ux-content';
        modalUxInner.appendChild(modalUxContent);

        modalUxContent.onkeydown = function (e) {
            if (e.keyCode === 13) {
                abp.swagger.login(loginCallback);
            }
        };

        // Radio chọn kiểu auth
        createRadioGroup(modalUxContent);

        // Chỉ có username và password, không có tenancy
        createInput(modalUxContent, 'userName', 'Username hoặc Email');
        createInput(modalUxContent, 'password', 'Password', 'password');

        // Buttons
        var authBtnWrapper = document.createElement('div');
        authBtnWrapper.className = 'auth-btn-wrapper';
        modalUxContent.appendChild(authBtnWrapper);

        var closeButton = document.createElement('button');
        closeButton.className = 'btn modal-btn auth btn-done button';
        closeButton.innerText = 'Đóng';
        closeButton.style.marginRight = '5px';
        closeButton.onclick = abp.swagger.closeAuthDialog;
        authBtnWrapper.appendChild(closeButton);

        var authorizeButton = document.createElement('button');
        authorizeButton.className = 'btn modal-btn auth authorize button';
        authorizeButton.innerText = 'Đăng nhập';
        authorizeButton.onclick = function () {
            abp.swagger.login(loginCallback);
        };
        authBtnWrapper.appendChild(authorizeButton);
    };

    abp.swagger.addAuthToken = function () {
        var authToken = abp.auth.getToken();
        if (!authToken) {
            return false;
        }

        // Nếu là Basic Auth thì giữ nguyên, không thêm "Bearer"
        var tokenValue = authToken.startsWith('Basic ')
            ? authToken
            : 'Bearer ' + authToken;

        var cookieAuth = new SwaggerClient.ApiKeyAuthorization(
            abp.auth.tokenHeaderName,
            tokenValue,
            'header'
        );
        swaggerUi.api.clientAuthorizations.add('bearerAuth', cookieAuth);
        return true;
    };

    abp.swagger.addCsrfToken = function () {
        var csrfToken = abp.security.antiForgery.getToken();
        if (!csrfToken) {
            return false;
        }
        var csrfCookieAuth = new SwaggerClient.ApiKeyAuthorization(
            abp.security.antiForgery.tokenHeaderName,
            csrfToken,
            'header'
        );
        swaggerUi.api.clientAuthorizations.add(
            abp.security.antiForgery.tokenHeaderName,
            csrfCookieAuth
        );
        return true;
    };

})();