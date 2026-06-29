function InitStudentInstitute() {
    let table;
    let editingRowNode = null;
    let statusFilter = "active";

    // ===== Status filter (scoped to this table only) =====

    $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
        if (settings.nTable.id !== "dtStudentInstitutes") return true;
        let tr = settings.aoData[dataIndex].nTr;
        let isDeleted = $(tr).data("is-deleted") === true;
        if (statusFilter === "deleted") return isDeleted;
        return !isDeleted;
    });

    // ===== DataTable =====

    function initStudentInstituteDataTable() {
        if (table) {
            try { table.destroy(); } catch (e) { }
            table = null;
        }

        table = $("#dtStudentInstitutes").DataTable({
            language: datatables_HE,
            autoWidth: false,
            columnDefs: [
                { targets: -1, orderable: false }
            ]
        });

        $("#dtStudentInstitutes").off("click", ".btn-edit").on("click", ".btn-edit", function () {
            startInlineEdit($(this).closest("tr"));
        });

        $("#dtStudentInstitutes").off("click", ".btn-inline-save").on("click", ".btn-inline-save", function () {
            saveInlineEdit($(this).closest("tr"));
        });

        $("#dtStudentInstitutes").off("click", ".btn-inline-cancel").on("click", ".btn-inline-cancel", function () {
            cancelInlineEdit($(this).closest("tr"));
        });

        $("#dtStudentInstitutes").off("click", ".btn-delete").on("click", ".btn-delete", function () {
            deleteStudentInstitute($(this).data("id"));
        });

        $("#dtStudentInstitutes").off("click", ".btn-undelete").on("click", ".btn-undelete", function () {
            undeleteStudentInstitute($(this).data("id"));
        });

        $("#dtStudentInstitutes").off("keydown", ".cell-edit").on("keydown", ".cell-edit", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
                saveInlineEdit($(this).closest("tr"));
            } else if (e.key === "Escape") {
                e.preventDefault();
                cancelInlineEdit($(this).closest("tr"));
            }
        });

        table.draw();
    }

    // ===== Inline Edit =====

    function startInlineEdit(tr) {
        if (editingRowNode) {
            cancelInlineEdit($(editingRowNode));
        }

        $("#studentInstituteFormContainer").slideUp();

        tr.find(".cell-display").hide();
        tr.find(".cell-edit").show();
        tr.find('[data-field="studentInstituteDesc"]').trigger("focus");

        tr.addClass("inline-editing");
        editingRowNode = tr[0];
    }

    function saveInlineEdit(tr) {
        let desc = tr.find('[data-field="studentInstituteDesc"]').val().trim();

        if (!desc) {
            Swal.fire({
                title: 'שגיאה',
                text: 'יש למלא שם מוסד לימוד',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        $("#frmUpdate_StudentInstituteID").val(tr.data("institute-id"));
        $("#frmUpdate_StudentInstituteDesc").val(desc);
        $("#frmUpdate").submit();
    }

    function cancelInlineEdit(tr) {
        let displayText = tr.find(".cell-display").first().text().trim();
        tr.find('[data-field="studentInstituteDesc"]').val(displayText);
        tr.find(".cell-edit").hide();
        tr.find(".cell-display").show();

        tr.removeClass("inline-editing");
        editingRowNode = null;
    }

    // ===== Add =====

    function saveStudentInstitute() {
        let desc = $("#txtStudentInstituteDesc").val().trim();

        if (!desc) {
            Swal.fire({
                title: 'שגיאה',
                text: 'יש למלא שם מוסד לימוד',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        $("#frmInsert_StudentInstituteDesc").val(desc);
        $("#frmInsert").submit();
    }

    // ===== Delete / Undelete =====

    function deleteStudentInstitute(id) {
        Swal.fire({
            title: 'מחיקת מוסד לימוד',
            text: 'האם אתה בטוח שברצונך למחוק מוסד לימוד זה?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#dc3545',
            confirmButtonText: 'מחק',
            cancelButtonText: 'ביטול'
        }).then(function (result) {
            if (result.isConfirmed) {
                $("#frmDelete_StudentInstituteID").val(id);
                $("#frmDelete").submit();
            }
        });
    }

    function undeleteStudentInstitute(id) {
        $("#frmUndelete_StudentInstituteID").val(id);
        $("#frmUndelete").submit();
    }

    // ===== AJAX Callbacks =====

    function showSuccess(text) {
        Swal.fire({
            title: 'הצלחה!',
            text: text,
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        editingRowNode = null;
        initStudentInstituteDataTable();
    }

    function showFailure(xhr) {
        Swal.fire({
            title: 'שגיאה!',
            text: (xhr && xhr.responseText) || 'אירעה שגיאה בביצוע הפעולה',
            icon: 'error',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 4000
        });
    }

    window.StudentInstituteInsertSuccess = function () {
        $("#studentInstituteFormContainer").slideUp();
        $("#txtStudentInstituteDesc").val("");
        showSuccess('מוסד הלימוד נוסף בהצלחה');
    };

    window.StudentInstituteUpdateSuccess = function () {
        showSuccess('מוסד הלימוד עודכן בהצלחה');
    };

    window.StudentInstituteDeleteSuccess = function () {
        showSuccess('מוסד הלימוד נמחק בהצלחה');
    };

    window.StudentInstituteUndeleteSuccess = function () {
        showSuccess('מוסד הלימוד שוחזר בהצלחה');
    };

    window.StudentInstituteInsertFailure = showFailure;
    window.StudentInstituteUpdateFailure = showFailure;
    window.StudentInstituteDeleteFailure = showFailure;
    window.StudentInstituteUndeleteFailure = showFailure;

    // ===== Events =====

    $("#btnAddStudentInstitute").click(function () {
        if (editingRowNode) {
            cancelInlineEdit($(editingRowNode));
        }
        $("#txtStudentInstituteDesc").val("");
        $("#studentInstituteFormContainer").slideDown();
        $("#txtStudentInstituteDesc").trigger("focus");
    });

    $("#btnCancelStudentInstitute").click(function () {
        $("#studentInstituteFormContainer").slideUp();
    });

    $("#btnSaveStudentInstitute").click(function () {
        saveStudentInstitute();
    });

    $("#studentInstituteStatusFilter").on("change", function () {
        statusFilter = $(this).val();
        if (table) table.draw();
    });

    // ===== Init =====

    initStudentInstituteDataTable();
}
