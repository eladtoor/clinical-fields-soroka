/*
Date: 10/04/2025
*/


$(function () {

    //Home Page Name
    let HomePage = "StudentAssignment";

    //Login Page Name
    let LoginPage = "Login";

    //Url Parts
    let SplitUrl = location.pathname.split('/');

    //Page to Init
    let CurrentPage = "";


    //If 2 parts URL and not homepage (localhost)
    if (location.hostname === "localhost" && SplitUrl.length === 2 && SplitUrl[1] != HomePage && SplitUrl[1] != "") {
        CurrentPage = SplitUrl[1];
    }
    //If HomePage or Login
    else if ((SplitUrl.length === 2) || (SplitUrl.length === 3 && SplitUrl[2] === "" && location.hostname !== "localhost")) {
        if (SplitUrl[1] === LoginPage) {
            CurrentPage = LoginPage;
        }
        else {
            CurrentPage = HomePage;
        }
    }//Any other page
    else {
        if (SplitUrl[SplitUrl.length - 1] === "") {
            CurrentPage = SplitUrl[SplitUrl.length - 2];
        }
        else {
            CurrentPage = SplitUrl[SplitUrl.length - 1];
        }
    }

    //Invoke Function
    if (typeof window["Init" + CurrentPage] !== "undefined") {
        window["Init" + CurrentPage]();
    }
});
