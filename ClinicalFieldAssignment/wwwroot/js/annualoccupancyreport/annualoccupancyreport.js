function InitAnnualOccupancyReport() {

    let ddlDivision = $("#ddlAorDivision");
    let ddlYear = $("#ddlAorYear");
    let ddlStudentInstitute = $("#ddlAorStudentInstitute");

    function loadReport() {
        let divisionID = ddlDivision.val();
        let year = ddlYear.val();
        if (!divisionID || !year) {
            $("#aorReportContent").html("");
            return;
        }
        $("#frmAorGetReport_DivisionID").val(divisionID);
        $("#frmAorGetReport_Year").val(year);
        $("#frmAorGetReport_StudentInstituteID").val(ddlStudentInstitute.val());
        $("#frmAorGetReport").submit();
    }

    ddlDivision.on("change", function () {
        loadReport();
    });

    ddlYear.on("change", function () {
        loadReport();
    });

    ddlStudentInstitute.on("change", function () {
        loadReport();
    });

    window.AnnualOccupancyReportGetReportSuccess = function () {
    };

    window.AnnualOccupancyReportGetReportFailure = function () {
        Swal.fire({ icon: "error", title: "שגיאה", text: "אירעה שגיאה בטעינת הדוח" });
    };

    $(document).on("click", "#btnAorExportExcel", function () {
        let divisionId = $(this).data("division-id");
        let year = $(this).data("year");
        let originId = $(this).data("student-institute-id");
        let url = "/AnnualOccupancyReport/ExportExcel?divisionID=" + divisionId + "&year=" + year;
        if (originId) {
            url += "&studentInstituteID=" + originId;
        }
        window.location.href = url;
    });
}
