$(function () {

    $.fn.positiveNumericInput = function () {
        $(this).on("keypress", function (e) {
            if (e.which < 48 || e.which > 57) {
                return false;
            }
        });

        $(this).on("input", function () {

            let regex = /^\d+$/
            if (!regex.test($(this).val())) {
                $(this).val('');
            }
        });
    }
});

function parseDate(dateStr) {
    if (!dateStr) return null;
    let parts = dateStr.split("/");
    if (parts.length !== 3) return null;
    return parts[2] + "-" + parts[1] + "-" + parts[0] + "T00:00:00";
}