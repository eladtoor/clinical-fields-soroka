function InitStudent() {
    let studentTable;
    let isEditMode = false;
    let editingRowNode = null;
    let remarkModalSourceTextarea = null;

    // ===== DataTable =====

    function initStudentDataTable() {
        if (studentTable) {
            try { studentTable.destroy(); } catch (e) { }
            studentTable = null;
        }

        studentTable = $("#dtStudents").DataTable({
            language: datatables_HE,
            autoWidth: false,
            columnDefs: [
                { targets: 9, width: "200px" },
                { targets: -1, orderable: false }
            ]
        });

        $("#dtStudents").off("click", ".btn-edit").on("click", ".btn-edit", function () {
            let tr = $(this).closest("tr");
            startStudentInlineEdit(tr);
        });

        $("#dtStudents").off("click", ".btn-inline-save").on("click", ".btn-inline-save", function () {
            let tr = $(this).closest("tr");
            saveStudentInlineEdit(tr);
        });

        $("#dtStudents").off("click", ".btn-inline-cancel").on("click", ".btn-inline-cancel", function () {
            let tr = $(this).closest("tr");
            cancelStudentInlineEdit(tr);
        });

        $("#dtStudents").off("click", ".btn-delete").on("click", ".btn-delete", function () {
            let id = $(this).data("id");
            deleteStudent(id);
        });

        $("#dtStudents").off("keydown", ".cell-edit").on("keydown", ".cell-edit", function (e) {
            if (e.key === "Enter" && !$(e.target).is("textarea")) {
                e.preventDefault();
                let tr = $(this).closest("tr");
                saveStudentInlineEdit(tr);
            } else if (e.key === "Escape") {
                if (document.querySelector('.modal.show')) return;
                e.preventDefault();
                let tr = $(this).closest("tr");
                cancelStudentInlineEdit(tr);
            }
        });

        // Remark expand — open modal
        $("#dtStudents").off("click", ".btn-remark-expand").on("click", ".btn-remark-expand", function () {
            let textarea = $(this).closest("tr").find('[data-field="remarks"]');
            remarkModalSourceTextarea = textarea;
            $("#remarkModalTextarea").val(textarea.val());
            $("#remarkModalCharCount").text(textarea.val().length);
            let modalEl = document.getElementById("remarkModal");
            new bootstrap.Modal(modalEl).show();
            modalEl.addEventListener("shown.bs.modal", function handler() {
                $("#remarkModalTextarea").trigger("focus");
                modalEl.removeEventListener("shown.bs.modal", handler);
            });
        });

        document.querySelectorAll('#dtStudents td.remarks-cell[data-bs-toggle="tooltip"]')
            .forEach(function (el) {
                new bootstrap.Tooltip(el, { container: 'body', trigger: 'hover', delay: { show: 200, hide: 0 }, customClass: 'remarks-tooltip' });
            });

        // Mark remarks cells that have truncated text with an info icon
        document.querySelectorAll('#dtStudents td.remarks-cell').forEach(function (td) {
            td.querySelectorAll('.remarks-overflow-icon').forEach(function (icon) { icon.remove(); });
            let span = td.querySelector('.cell-display');
            if (span && span.scrollWidth > span.clientWidth) {
                let icon = document.createElement('i');
                icon.className = 'fas fa-circle-info remarks-overflow-icon cell-display';
                span.after(icon);
            }
        });
    }

    // ===== Inline Edit =====

    function startStudentInlineEdit(tr) {
        if (editingRowNode) {
            cancelStudentInlineEdit($(editingRowNode));
        }

        $("#studentFormContainer").slideUp();

        let remarksTooltipEl = tr.find('td.remarks-cell')[0];
        if (remarksTooltipEl) {
            let tip = bootstrap.Tooltip.getInstance(remarksTooltipEl);
            if (tip) tip.hide();
        }

        tr.find(".cell-display").hide();
        tr.find(".cell-edit").show();

        tr.addClass("inline-editing");
        editingRowNode = tr[0];
    }

    function saveStudentInlineEdit(tr) {
        let idCard = tr.find('[data-field="idCard"]').val().trim();
        let firstName = tr.find('[data-field="firstName"]').val().trim();
        let lastName = tr.find('[data-field="lastName"]').val().trim();
        let email = tr.find('[data-field="email"]').val().trim();
        let phone = tr.find('[data-field="phone"]').val().trim();
        let studentInstituteID = tr.find('[data-field="studentInstituteID"]').val() || "";
        let schoolYear = tr.find('[data-field="schoolYear"]').val().trim();
        let gender = tr.find('[data-field="gender"]').val() || "";
        let originalCity = tr.find('[data-field="originalCity"]').val().trim();
        let remarks = tr.find('[data-field="remarks"]').val().trim();

        if (!firstName || !lastName || !idCard) {
            Swal.fire({
                title: 'שגיאה',
                text: 'יש למלא ת.ז, שם פרטי ושם משפחה',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        $("#frmUpdate_StudentID").val(tr.data("student-id"));
        $("#frmUpdate_IDCard").val(idCard);
        $("#frmUpdate_FirstName").val(firstName);
        $("#frmUpdate_LastName").val(lastName);
        $("#frmUpdate_Email").val(email);
        $("#frmUpdate_Phone").val(phone);
        $("#frmUpdate_SchoolYear").val(schoolYear);
        $("#frmUpdate_Remarks").val(remarks);
        $("#frmUpdate_StudentInstituteID").val(studentInstituteID);
        $("#frmUpdate_Gender").val(gender);
        $("#frmUpdate_OriginalCity").val(originalCity);

        isEditMode = true;
        $("#frmUpdate").submit();
    }

    function cancelStudentInlineEdit(tr) {
        tr.find("td").each(function () {
            let displayText = $(this).find(".cell-display").first().text().trim();
            let input = $(this).find("input.cell-edit, select.cell-edit, textarea.cell-edit");
            if (input.length) {
                input.val(displayText);
            }
        });
        tr.find('[data-field="studentInstituteID"]').val(tr.data("institute-id") || "");
        tr.find('[data-field="gender"]').val(tr.data("gender") || "");
        tr.find(".cell-edit").hide();
        tr.find(".cell-display").show();

        tr.removeClass("inline-editing");
        editingRowNode = null;
    }

    // ===== Save (Insert / Update) =====

    function saveStudent() {
        let firstName = $("#txtFirstName").val().trim();
        let lastName = $("#txtLastName").val().trim();
        let idCard = $("#txtIDCard").val().trim();

        if (!firstName || !lastName || !idCard) {
            Swal.fire({
                title: 'שגיאה',
                text: 'יש למלא ת.ז, שם פרטי ושם משפחה',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        let studentID = parseInt($("#txtStudentID").val());
        let isEdit = studentID > 0;

        if (!isEdit && !isValidIsraeliID(idCard)) {
            Swal.fire({
                title: 'שגיאה',
                text: 'מספר תעודת הזהות אינו תקין',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        let schoolYear = $("#txtSchoolYear").val().trim();
        let remarks = $("#txtRemarks").val().trim();
        let studentInstituteID = $("#ddlStudentInstitute").val() || "";
        let gender = $("#ddlGender").val() || "";
        let originalCity = $("#txtOriginalCity").val().trim();

        if (isEdit) {
            $("#frmUpdate_StudentID").val(studentID);
            $("#frmUpdate_IDCard").val(idCard);
            $("#frmUpdate_FirstName").val(firstName);
            $("#frmUpdate_LastName").val(lastName);
            $("#frmUpdate_Email").val($("#txtEmail").val().trim());
            $("#frmUpdate_Phone").val($("#txtPhone").val().trim());
            $("#frmUpdate_SchoolYear").val(schoolYear);
            $("#frmUpdate_Remarks").val(remarks);
            $("#frmUpdate_StudentInstituteID").val(studentInstituteID);
            $("#frmUpdate_Gender").val(gender);
            $("#frmUpdate_OriginalCity").val(originalCity);
            $("#frmUpdate").submit();
        } else {
            $("#frmInsert_IDCard").val(idCard);
            $("#frmInsert_FirstName").val(firstName);
            $("#frmInsert_LastName").val(lastName);
            $("#frmInsert_Email").val($("#txtEmail").val().trim());
            $("#frmInsert_Phone").val($("#txtPhone").val().trim());
            $("#frmInsert_SchoolYear").val(schoolYear);
            $("#frmInsert_Remarks").val(remarks);
            $("#frmInsert_StudentInstituteID").val(studentInstituteID);
            $("#frmInsert_Gender").val(gender);
            $("#frmInsert_OriginalCity").val(originalCity);
            $("#frmInsert").submit();
        }
    }

    // ===== Delete =====

    function deleteStudent(studentID) {
        Swal.fire({
            title: 'מחיקת סטודנט',
            text: 'האם אתה בטוח שברצונך למחוק סטודנט זה?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#dc3545',
            confirmButtonText: 'מחק',
            cancelButtonText: 'ביטול'
        }).then(function (result) {
            if (result.isConfirmed) {
                $("#frmDelete_StudentID").val(studentID);
                $("#frmDelete").submit();
            }
        });
    }

    // ===== Utilities =====

    function isValidIsraeliID(id) {
        if (!id || !/^\d{1,9}$/.test(id)) {
            return false;
        }
        let padded = id.padStart(9, '0');
        let sum = 0;
        for (let i = 0; i < 9; i++) {
            let digit = parseInt(padded[i]) * ((i % 2 === 0) ? 1 : 2);
            if (digit > 9) digit -= 9;
            sum += digit;
        }
        return sum % 10 === 0;
    }

    function clearStudentForm() {
        $("#txtStudentID").val("0");
        $("#txtIDCard").val("");
        $("#txtFirstName").val("");
        $("#txtLastName").val("");
        $("#txtEmail").val("");
        $("#txtPhone").val("");
        $("#ddlStudentInstitute").val("");
        $("#txtSchoolYear").val("");
        $("#ddlGender").val("");
        $("#txtOriginalCity").val("");
        $("#txtRemarks").val("");
    }

    // ===== AJAX Callbacks =====

    window.StudentInsertSuccess = function () {
        Swal.fire({
            title: 'הצלחה!',
            text: 'הסטודנט נוסף בהצלחה',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        $("#studentFormContainer").slideUp();
        editingRowNode = null;
        initStudentDataTable();
    };

    window.StudentUpdateSuccess = function () {
        Swal.fire({
            title: 'הצלחה!',
            text: 'הסטודנט עודכן בהצלחה',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        $("#studentFormContainer").slideUp();
        editingRowNode = null;
        initStudentDataTable();
    };

    window.StudentDeleteSuccess = function () {
        Swal.fire({
            title: 'הצלחה!',
            text: 'הסטודנט נמחק בהצלחה',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        editingRowNode = null;
        initStudentDataTable();
    };

    window.StudentInsertFailure = function (xhr) {
        Swal.fire({
            title: 'שגיאה!',
            text: xhr.responseText || 'אירעה שגיאה בביצוע הפעולה',
            icon: 'error',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 4000
        });
    };

    window.StudentUpdateFailure = function (xhr) {
        Swal.fire({
            title: 'שגיאה!',
            text: xhr.responseText || 'אירעה שגיאה בביצוע הפעולה',
            icon: 'error',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 4000
        });
    };

    window.StudentDeleteFailure = function (xhr) {
        Swal.fire({
            title: 'שגיאה!',
            text: xhr.responseText || 'אירעה שגיאה בביצוע הפעולה',
            icon: 'error',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 4000
        });
    };

    // ===== Init =====

    initStudentDataTable();

    // Remark modal confirm
    $("#btnRemarkModalConfirm").click(function () {
        if (remarkModalSourceTextarea) {
            remarkModalSourceTextarea.val($("#remarkModalTextarea").val());
        }
        bootstrap.Modal.getInstance(document.getElementById("remarkModal")).hide();
    });

    // Remark modal char counter
    $("#remarkModalTextarea").on("input", function () {
        $("#remarkModalCharCount").text($(this).val().length);
    });

    // Dispose modal on close
    document.getElementById("remarkModal").addEventListener("hidden.bs.modal", function () {
        let instance = bootstrap.Modal.getInstance(this);
        if (instance) instance.dispose();
        remarkModalSourceTextarea = null;
    });

    $("#btnAddStudent").click(function () {
        if (editingRowNode) {
            cancelStudentInlineEdit($(editingRowNode));
        }
        clearStudentForm();
        isEditMode = false;
        $("#studentFormContainer").slideDown();
    });

    $("#btnCancelStudent").click(function () {
        $("#studentFormContainer").slideUp();
    });

    $("#btnSaveStudent").click(function () {
        saveStudent();
    });
}
