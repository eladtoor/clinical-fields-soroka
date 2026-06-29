$(function () {

    let root;

    if (location.hostname == "localhost") {
        if (location.pathname == "") {
            root = "";
        }
        else {
            root = "/" + location.pathname.split("/")[0];
        }
    }
    else {
        if (location.pathname == "") {
            root = "";
        }
        else {
            root = "/" + location.pathname.split("/")[1];
        }
    }



    $("#exitBtnContainer i").click(function () {
        if (location.hostname == "localhost") {
            window.location.replace(window.origin + "/" + "Login");
        }
        else {
            window.location.replace(location.origin += "/" + location.pathname.split('/')[1] + "/Login");
        }
    });

    $("#navHomePage, #appHeader").click(function () {
        window.location.href = root;
    });

    startTime();
    function startTime() {
        const now = new Date();

        let time = now.toLocaleString("he-IL", { hour: "numeric", minute: "numeric" });
        let date = now.toLocaleString("he-IL", { day: "numeric", month: "short", year: "numeric" })
        let splitDate = date.split(' ');

        //remove 'ב' before month name
        splitDate[1] = splitDate[1].slice(1);
        date = splitDate.join(' ');

        $("#clockTime").text(time);
        $("#clockDate").text(date);


        setTimeout(startTime, 1000);
    }
});
