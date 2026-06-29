function InitStudentSummaryReport() {

    let ddlYear = $("#ddlYear");
    let ddlStudentInstitute = $("#ddlStudentInstitute");

    function loadReport() {
        let year = ddlYear.val();
        if (!year) {
            $("#reportContent").html("");
            return;
        }
        $("#frmGetReport_Year").val(year);
        $("#frmGetReport_StudentInstituteID").val(ddlStudentInstitute.val());
        $("#frmGetReport").submit();
    }

    ddlYear.on("change", function () {
        loadReport();
    });

    ddlStudentInstitute.on("change", function () {
        loadReport();
    });

    // Auto-load report for selected year on page load
    if (ddlYear.val()) {
        loadReport();
    }

    window.StudentSummaryReportGetReportSuccess = function () {
    };

    $(document).on("click", "#btnExportExcel", function () {
        let year = $(this).data("year");
        let originId = $(this).data("institute-id");
        let url = "/StudentSummaryReport/ExportExcel?year=" + year;
        if (originId) {
            url += "&studentInstituteID=" + originId;
        }
        window.location.href = url;
    });

    window.StudentSummaryReportGetReportFailure = function () {
        Swal.fire({ icon: "error", title: "שגיאה", text: "אירעה שגיאה בטעינת הדוח" });
    };
}
