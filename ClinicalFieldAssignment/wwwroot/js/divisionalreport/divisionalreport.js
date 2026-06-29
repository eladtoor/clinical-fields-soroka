function InitDivisionalReport() {

    let ddlDivision = $("#ddlDivision");
    let ddlYear = $("#ddlYear");
    let ddlStudentInstitute = $("#ddlStudentInstitute");

    function loadReport() {
        let divisionID = ddlDivision.val();
        let year = ddlYear.val();
        if (!divisionID || !year) {
            $("#reportContent").html("");
            return;
        }
        $("#frmGetReport_DivisionID").val(divisionID);
        $("#frmGetReport_Year").val(year);
        $("#frmGetReport_StudentInstituteID").val(ddlStudentInstitute.val());
        $("#frmGetReport").submit();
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

    window.DivisionalReportGetReportSuccess = function () {
    };

    window.DivisionalReportGetReportFailure = function () {
        Swal.fire({ icon: "error", title: "שגיאה", text: "אירעה שגיאה בטעינת הדוח" });
    };

    $(document).on("click", "#btnExportExcel", function () {
        let divisionId = $(this).data("division-id");
        let year = $(this).data("year");
        let originId = $(this).data("institute-id");
        let url = "/DivisionalReport/ExportExcel?divisionID=" + divisionId + "&year=" + year;
        if (originId) {
            url += "&studentInstituteID=" + originId;
        }
        window.location.href = url;
    });
}
