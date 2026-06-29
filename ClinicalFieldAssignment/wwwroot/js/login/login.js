// 02.12.2025
// Version 1.2

function InitLogin() {

    let loginModal = new bootstrap.Modal(document.getElementById("loginModal"), {
        backdrop: 'static',
        keyboard: false
    });

    $('#loginModal').on('shown.bs.modal', function () {
        setTimeout(function () {
            $("#LoginPassInput").focus();
        }, 200);
    })

    $("#loginCancelBtn").click(function () {
        location.href = 'http://portal.clalit.org.il/sites/Hospitals/Soroka/InternalApps/Pages/default.aspx';
    });

    loginModal.show();
}


function CheckLoginResults(response) {

    if (response.res === true) {
        if (location.href.indexOf("/Login") > 0) {
            try {
                let url;
                if (response.path == null) {
                    if (location.href.includes("localhost")) {
                        url = '../';
                    }
                    else {
                        url = location.origin += "/" + location.pathname.split('/')[1];
                    }
                }
                else {
                    url = '..' + response.path;
                }

                window.location.replace(url);
            }
            catch (err) {
            };
        }
        else {
            $("#loginModal").modal("hide");
        }
    }
    else if (response.res === false) {
        $("#loginErrorP").show();
        $("#loginPassInput").val("");
        $("#loginPassInput").focus();
    }
}

function AjaxError(xhr) {
    if (xhr.status === 401) {
        LoginAjax();
    }
}

function LoginAjax() {
    $("#loginAjax").click();
}

function LoginAjaxSuccess() {
    InitLogin();
}
