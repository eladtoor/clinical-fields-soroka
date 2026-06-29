function InitStudentReport() {
    let studentChoices;

    // ===== Initialize Choices.js on Student Dropdown =====

    let selectEl = document.getElementById("ddlStudent");
    if (selectEl) {
        studentChoices = new Choices(selectEl, {
            shouldSort: false,
            searchEnabled: true,
            searchResultLimit: 15,
            renderChoiceLimit: 30,
            removeItemButton: false,
            duplicateItemsAllowed: false,
            fuseOptions: {
                threshold: 0.2,
                keys: ['label']
            },
            placeholderValue: '-- בחר סטודנט --',
            searchPlaceholderValue: 'חפש סטודנט...'
        });
    }

    // ===== Student Selection Change =====

    $(document).on("change", "#ddlStudent", function () {
        let studentID = $(this).val();
        if (!studentID) {
            $("#reportContent").html("");
            return;
        }

        $("#frmGetReport_StudentID").val(studentID);
        $("#frmGetReport").submit();
    });

    // ===== AJAX Callbacks =====

    window.StudentReportGetReportSuccess = function () {
        // Report loaded
    };

    window.StudentReportGetReportFailure = function (xhr) {
        Swal.fire({
            title: 'שגיאה!',
            text: xhr.responseText || 'אירעה שגיאה בטעינת הדוח',
            icon: 'error',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 4000
        });
    };
}
