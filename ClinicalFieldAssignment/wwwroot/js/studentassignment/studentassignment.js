function InitStudentAssignment() {

    // ===== State Variables =====

    let selectedStudentIDs = [];
    let currentWeekID = null;
    let currentScheduleID = null;
    let studentScheduleMap = {}; // scheduleID → array of studentIDs
    let pendingPreselectIDs = []; // students removed via "העבר מסומנים", to be pre-selected after grid refresh

    // ===== Helper: Submit Grid Form =====

    function submitGetGrid() {
        let divisionID = $("#ddlDivision").val();
        let year = $("#ddlYear").val();
        let month = $("#ddlMonth").val();
        if (!divisionID || !year) return;

        $("#frmGetGrid_DivisionID").val(divisionID);
        $("#frmGetGrid_Year").val(year);
        $("#frmGetGrid_Month").val(month);
        $("#frmGetGrid").submit();
    }

    function fillGridParams(prefix) {
        $(prefix + "_DivisionID").val($("#ddlDivision").val());
        $(prefix + "_Year").val($("#ddlYear").val());
        $(prefix + "_Month").val($("#ddlMonth").val());
    }

    // ===== Helper: Live cell preview colors =====

    function updateCellPreviewColors() {
        let count = selectedStudentIDs.length;

        $(".assignment-cell:not(.cell-locked):not(.cell-empty)").each(function () {
            let $cell = $(this);
            let isWeekLocked = $cell.data("is-week-locked") === true || $cell.data("is-week-locked") === "true";
            if (isWeekLocked) return;
            if ($cell.hasClass("week-conflict")) return;

            let maxStudents = parseInt($cell.data("max-students"));
            let allocatedCount = parseInt($cell.data("allocated-count"));
            let availableSlots = maxStudents - allocatedCount;

            if (count === 0) {
                // Restore original colors
                let bg = allocatedCount === 0 ? "#E44D7B"
                    : allocatedCount >= maxStudents ? "#22A76A"
                    : "#E8913A";
                $cell.attr("style", "background-color:" + bg + ";color:#fff;");
            } else if (availableSlots <= 0) {
                $cell.attr("style", "background-color:#94A3B8;color:#fff;");
            } else if (count === availableSlots) {
                $cell.attr("style", "background-color:#8469F9;color:#fff;");
            } else if (count < availableSlots) {
                $cell.attr("style", "background-color:#0EA5E9;color:#fff;");
            } else {
                $cell.attr("style", "background-color:#94A3B8;color:#fff;");
            }
        });
    }

    // ===== Conflict Detection Helpers =====

    let studentScheduleRaw = []; // raw array of parsed entries

    function parseStudentScheduleData() {
        studentScheduleMap = {};
        studentScheduleRaw = [];
        let el = document.getElementById("studentScheduleData");
        if (!el) return;
        try {
            let data = JSON.parse(el.textContent);
            for (let i = 0; i < data.length; i++) {
                let item = data[i];
                let sid = item.studentID || item.StudentID || 0;
                let schid = item.scheduleID || item.ScheduleID || 0;
                let wid = item.weekID || item.WeekID || item.weekId || 0;
                studentScheduleRaw.push({ studentID: sid, scheduleID: schid, weekID: wid });

                if (!studentScheduleMap[schid]) {
                    studentScheduleMap[schid] = [];
                }
                studentScheduleMap[schid].push(sid);
            }
        } catch (e) {
            studentScheduleMap = {};
            studentScheduleRaw = [];
        }
    }

    function updateConflictIndicators() {
        // Clear all conflict indicators
        $(".chk-student").closest(".form-check").removeClass("student-conflict");
        $(".week-conflict-badge").remove();
        $(".week-header").removeClass("week-conflict");
        $(".assignment-cell.week-conflict").removeClass("week-conflict");
        $(".assignment-cell.column-disabled").removeClass("column-disabled");

        // Restore cell colors via preview function (handles both selected/unselected states)
        updateCellPreviewColors();

        if (selectedStudentIDs.length === 0) return;

        // Find conflicting scheduleIDs and studentIDs
        let conflictScheduleIDs = {};
        let conflictStudentIDs = {};

        $(".week-header[data-schedule-id]").each(function () {
            let scheduleID = parseInt($(this).data("schedule-id"));
            let assigned = studentScheduleMap[scheduleID];
            if (!assigned) return;

            for (let i = 0; i < selectedStudentIDs.length; i++) {
                if (assigned.indexOf(selectedStudentIDs[i]) > -1) {
                    conflictScheduleIDs[scheduleID] = true;
                    conflictStudentIDs[selectedStudentIDs[i]] = true;
                }
            }
        });

        // Mark conflicting students yellow in pre-selection panel
        for (let studentID in conflictStudentIDs) {
            $("#chk_" + studentID).closest(".form-check").addClass("student-conflict");
        }

        // Mark conflicting week headers with "!" badge and yellow class
        $(".week-header[data-schedule-id]").each(function () {
            let scheduleID = parseInt($(this).data("schedule-id"));
            if (conflictScheduleIDs[scheduleID]) {
                $(this).addClass("week-conflict");
                $(this).prepend('<span class="week-conflict-badge"><i class="fas fa-exclamation"></i></span>');
            }
        });

        // Disable ALL cells in conflicting schedule columns and color them gray
        for (let scheduleID in conflictScheduleIDs) {
            $(".assignment-cell[data-schedule-id='" + scheduleID + "']")
                .addClass("column-disabled")
                .attr("style", "background-color:#CBD5E1;color:#64748B;");
        }

        // Mark only the specific cell where a selected student is assigned
        $(".assignment-cell:not(.cell-empty)").each(function () {
            let cellWeekID = $(this).data("week-id");
            let found = false;

            for (let i = 0; i < studentScheduleRaw.length; i++) {
                let entry = studentScheduleRaw[i];
                if (entry.weekID == cellWeekID && selectedStudentIDs.indexOf(entry.studentID) > -1) {
                    found = true;
                    break;
                }
            }

            if (found) {
                $(this).addClass("week-conflict");
                $(this).attr("style", "background-color:#FDE68A;color:#92400E;");
            }
        });
    }

    function onGridRefreshed() {
        parseStudentScheduleData();
        updateCellPreviewColors();
        updateConflictIndicators();
    }

    function markCurrentCell() {
        $(".assignment-cell[data-week-id='" + currentWeekID + "']").addClass("cell-updating");
    }

    function updateMarkedCell(data) {
        $(".cell-updating, .cell-updating-target").each(function () {
            let $cell = $(this);
            let cellWeekID = $cell.data("week-id");
            let cellData = null;
            for (let i = 0; i < data.cells.length; i++) {
                if (data.cells[i].weekID == cellWeekID) {
                    cellData = data.cells[i];
                    break;
                }
            }
            if (!cellData) return;

            let maxStudents = cellData.maxStudents;
            let allocatedCount = cellData.allocatedCount;
            let isWeekLocked = cellData.isWeekLocked;

            $cell.attr("data-max-students", maxStudents);
            $cell.attr("data-allocated-count", allocatedCount);
            $cell.attr("data-is-week-locked", isWeekLocked.toString().toLowerCase());
            $cell.data("max-students", maxStudents);
            $cell.data("allocated-count", allocatedCount);
            $cell.data("is-week-locked", isWeekLocked);

            $cell.removeClass("cell-empty-week cell-partial cell-full");
            let colorClass = allocatedCount === 0 ? "cell-empty-week"
                : allocatedCount >= maxStudents ? "cell-full"
                : "cell-partial";
            $cell.addClass(colorClass);

            if (isWeekLocked) {
                $cell.html('<i class="fas fa-lock cell-week-lock-icon"></i>');
                $cell.attr("style", "");
            } else {
                $cell.html('<span class="cell-count">' + maxStudents + ' / ' + allocatedCount + '</span>');
                let bg = allocatedCount === 0 ? "#E44D7B"
                    : allocatedCount >= maxStudents ? "#22A76A"
                    : "#E8913A";
                $cell.attr("style", "background-color:" + bg + ";color:#fff;");
            }

            $cell.removeClass("cell-updating cell-updating-target");
        });

        $("#studentScheduleData").text(JSON.stringify(data.studentSchedules));
        onGridRefreshed();
        refreshCellDetail();
    }

    function refreshCellDetail() {
        let modalEl = document.getElementById("cellDetailModal");
        if (!modalEl.classList.contains("show")) return;

        // Sync hidden form fields with fresh grid cell data (MaxStudents, IsWeekLocked may have changed)
        let $cell = $(".assignment-cell[data-week-id='" + currentWeekID + "']");
        if ($cell.length > 0) {
            $("#frmGetCellDetail_MaxStudents").val($cell.data("max-students"));
            let isWeekLocked = $cell.data("is-week-locked") === true || $cell.data("is-week-locked") === "true";
            $("#frmGetCellDetail_IsWeekLocked").val(isWeekLocked);
        }
        $("#frmGetCellDetail").submit();
    }

    // ===== Filter Handlers =====

    // Year change → refresh grid
    $(document).on("change", "#ddlYear", function () {
        submitGetGrid();
    });

    // Division change → refresh grid
    $(document).on("change", "#ddlDivision", function () {
        submitGetGrid();
    });

    // Month change → refresh grid
    $(document).on("change", "#ddlMonth", function () {
        submitGetGrid();
    });

    // Display button → refresh grid
    $(document).on("click", "#btnDisplay", function () {
        submitGetGrid();
    });

    // ===== Student Pre-Selection Panel =====

    $(document).on("click", "#btnToggleStudents", function () {
        $("#studentSelectionPanel").slideToggle();
    });

    // Checkbox change → update selected count
    $(document).on("change", ".chk-student", function () {
        selectedStudentIDs = [];
        $(".chk-student:checked").each(function () {
            selectedStudentIDs.push(parseInt($(this).val()));
        });

        if (selectedStudentIDs.length > 0) {
            $("#selectedCount").text(selectedStudentIDs.length);
            $("#selectedStudentsCount").show();
            $("#btnClearSelection").show();
        } else {
            $("#selectedStudentsCount").hide();
            $("#btnClearSelection").hide();
        }
        updateCellPreviewColors();
        updateConflictIndicators();
    });

    // Student search filter
    $(document).on("input", "#txtStudentSearch", function () {
        let query = $(this).val().toLowerCase();
        $(".student-checkbox-list .form-check").each(function () {
            let text = $(this).text().toLowerCase();
            $(this).toggle(text.indexOf(query) > -1);
        });
    });

    // Clear student selection
    $(document).on("click", "#btnClearSelection", function () {
        $(".chk-student").prop("checked", false);
        selectedStudentIDs = [];
        $("#selectedStudentsCount").hide();
        $("#btnClearSelection").hide();
        updateCellPreviewColors();
        updateConflictIndicators();
    });

    // ===== Grid Cell Click =====

    $(document).on("click", ".assignment-cell:not(.cell-locked):not(.cell-empty):not(.column-disabled)", function () {
        let $clickedCell = $(this);
        let weekID = $clickedCell.data("week-id");
        let scheduleID = $clickedCell.data("schedule-id");
        let unitName = $clickedCell.data("unit-name");
        let weekNo = $clickedCell.data("week-no");
        let maxStudents = $clickedCell.data("max-students");

        // If students are pre-selected, allocate them directly
        if (selectedStudentIDs.length > 0) {
            // Check for conflicts — if ANY selected student is already assigned in this week, block entirely
            let assigned = studentScheduleMap[scheduleID];
            if (assigned) {
                let hasConflict = false;
                for (let i = 0; i < selectedStudentIDs.length; i++) {
                    if (assigned.indexOf(selectedStudentIDs[i]) > -1) {
                        hasConflict = true;
                        break;
                    }
                }
                if (hasConflict) {
                    Swal.fire({
                        title: "לא ניתן לשבץ",
                        text: "אחד או יותר מהסטודנטים שנבחרו כבר משובצים בשבוע זה ביחידה אחרת",
                        icon: "error",
                        showConfirmButton: false,
                        toast: true,
                        position: "top",
                        timer: 4000
                    });
                    return;
                }
            }

            let allocatedCount = parseInt($(this).data("allocated-count"));
            let availableSlots = maxStudents - allocatedCount;

            if (availableSlots <= 0) {
                Swal.fire({
                    title: "לא ניתן לשבץ",
                    text: "התא מלא (" + allocatedCount + "/" + maxStudents + ") - אין מקומות פנויים",
                    icon: "error",
                    showConfirmButton: false,
                    toast: true,
                    position: "top",
                    timer: 4000
                });
                return;
            }

            if (selectedStudentIDs.length > availableSlots) {
                Swal.fire({
                    title: "לא ניתן לשבץ",
                    text: "נבחרו " + selectedStudentIDs.length + " סטודנטים אך נותרו רק " + availableSlots + " מקומות פנויים (" + allocatedCount + "/" + maxStudents + ")",
                    icon: "error",
                    showConfirmButton: false,
                    toast: true,
                    position: "top",
                    timer: 4000
                });
                return;
            }

            Swal.fire({
                title: "שיבוץ סטודנטים",
                text: "לשבץ " + selectedStudentIDs.length + " סטודנטים ב" + unitName + " שבוע " + weekNo + "?",
                icon: "question",
                showCancelButton: true,
                confirmButtonText: "כן, שבץ",
                cancelButtonText: "ביטול"
            }).then(function (result) {
                if (result.isConfirmed) {
                    let frm = $("#frmAllocate");
                    frm.find(".dynamic-student-id").remove();
                    for (let i = 0; i < selectedStudentIDs.length; i++) {
                        frm.append('<input type="hidden" name="StudentIDs[' + i + ']" value="' +
                            selectedStudentIDs[i] + '" class="dynamic-student-id" />');
                    }
                    $("#frmAllocate_WeekID").val(weekID);
                    $("#frmAllocate_ScheduleID").val(scheduleID);
                    fillGridParams("#frmAllocate");
                    $clickedCell.addClass("cell-updating");
                    frm.submit();
                }
            });
            return;
        }

        // Otherwise, open cell detail modal
        currentWeekID = weekID;
        currentScheduleID = scheduleID;
        let isWeekLocked = $(this).data("is-week-locked") === true || $(this).data("is-week-locked") === "true";
        $("#cellDetailTitle").text(unitName + " - שבוע " + weekNo);
        $("#frmGetCellDetail_WeekID").val(weekID);
        $("#frmGetCellDetail_ScheduleID").val(scheduleID);
        $("#frmGetCellDetail_UnitName").val(unitName);
        $("#frmGetCellDetail_WeekNo").val(weekNo);
        $("#frmGetCellDetail_MaxStudents").val(maxStudents);
        $("#frmGetCellDetail_IsWeekLocked").val(isWeekLocked);
        $("#frmGetCellDetail_DivisionID").val($("#ddlDivision").val());
        $("#frmGetCellDetail").submit();
    });

    // ===== Modal Interactions =====

    // Allocate checked available students
    $(document).on("click", "#btnAllocateChecked", function () {
        let ids = [];
        $(".chk-available:checked").each(function () {
            ids.push(parseInt($(this).val()));
        });
        if (ids.length === 0) {
            Swal.fire({ title: "שגיאה", text: "יש לסמן סטודנטים לשיבוץ", icon: "error", showConfirmButton: false, toast: true, position: "top", timer: 4000 });
            return;
        }
        let frm = $("#frmAllocate");
        frm.find(".dynamic-student-id").remove();
        for (let i = 0; i < ids.length; i++) {
            frm.append('<input type="hidden" name="StudentIDs[' + i + ']" value="' + ids[i] + '" class="dynamic-student-id" />');
        }
        $("#frmAllocate_WeekID").val(currentWeekID);
        $("#frmAllocate_ScheduleID").val(currentScheduleID);
        fillGridParams("#frmAllocate");
        markCurrentCell();
        frm.submit();
    });

    // Remove checked allocated students
    $(document).on("click", "#btnRemoveChecked", function () {
        let ids = [];
        $(".chk-allocated:checked").each(function () {
            ids.push(parseInt($(this).val()));
        });
        if (ids.length === 0) {
            Swal.fire({ title: "שגיאה", text: "יש לסמן סטודנטים להסרה", icon: "error", showConfirmButton: false, toast: true, position: "top", timer: 4000 });
            return;
        }
        let frm = $("#frmDeallocateMultiple");
        frm.find(".dynamic-student-id").remove();
        for (let i = 0; i < ids.length; i++) {
            frm.append('<input type="hidden" name="StudentIDs[' + i + ']" value="' + ids[i] + '" class="dynamic-student-id" />');
        }
        $("#frmDeallocateMultiple_WeekID").val(currentWeekID);
        fillGridParams("#frmDeallocateMultiple");
        markCurrentCell();
        frm.submit();
    });

    // Save max count from modal
    $(document).on("click", "#btnSaveMax", function () {
        let maxVal = $("#txtMaxStudents").val();
        if (maxVal === "" || isNaN(maxVal) || parseInt(maxVal) < 0 || parseInt(maxVal) > 255) {
            Swal.fire({
                title: "שגיאה",
                text: "מספר סטודנטים חייב להיות בין 0 ל-255",
                icon: "error",
                showConfirmButton: false,
                toast: true,
                position: "top",
                timer: 4000
            });
            return;
        }
        $("#frmUpdateMax_WeekID").val(currentWeekID);
        $("#frmUpdateMax_StudentCount").val(maxVal);
        fillGridParams("#frmUpdateMax");
        markCurrentCell();
        $("#frmUpdateMax").submit();
    });

    // Toggle week lock from modal
    $(document).on("click", "#btnToggleWeekLock", function () {
        $("#frmToggleLock_WeekID").val(currentWeekID);
        fillGridParams("#frmToggleLock");
        markCurrentCell();
        $("#frmToggleLock").submit();
    });

    // "העבר מסומנים" — remove checked students from this cell and pre-select them for placing anywhere
    $(document).on("click", "#btnTransferChecked", function () {
        let ids = [];
        $(".chk-allocated:checked").each(function () {
            ids.push(parseInt($(this).val()));
        });
        if (ids.length === 0) {
            Swal.fire({ title: "שגיאה", text: "יש לסמן סטודנטים להעברה", icon: "error", showConfirmButton: false, toast: true, position: "top", timer: 4000 });
            return;
        }
        pendingPreselectIDs = ids;
        let frm = $("#frmDeallocateMultiple");
        frm.find(".dynamic-student-id").remove();
        for (let i = 0; i < ids.length; i++) {
            frm.append('<input type="hidden" name="StudentIDs[' + i + ']" value="' + ids[i] + '" class="dynamic-student-id" />');
        }
        $("#frmDeallocateMultiple_WeekID").val(currentWeekID);
        fillGridParams("#frmDeallocateMultiple");
        markCurrentCell();
        let instance = bootstrap.Modal.getInstance(document.getElementById("cellDetailModal"));
        if (instance) instance.hide();
        frm.submit();
    });

    // Remove all students from modal
    $(document).on("click", "#btnRemoveAll", function () {
        Swal.fire({
            title: "הסרת כל הסטודנטים",
            text: "להסיר את כל הסטודנטים המשובצים?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "כן, הסר הכל",
            cancelButtonText: "ביטול"
        }).then(function (result) {
            if (result.isConfirmed) {
                $("#frmDeallocateAll_WeekID").val(currentWeekID);
                fillGridParams("#frmDeallocateAll");
                markCurrentCell();
                $("#frmDeallocateAll").submit();
            }
        });
    });

    // Available student search in modal
    $(document).on("input", "#txtAvailableSearch", function () {
        let query = $(this).val().toLowerCase();
        $(".available-student-row").each(function () {
            let text = $(this).text().toLowerCase();
            if (text.indexOf(query) > -1) {
                $(this).removeClass("d-none");
            } else {
                $(this).addClass("d-none");
            }
        });
    });

    // ===== AJAX Success Callbacks =====

    window.StudentAssignmentGetGridSuccess = function () {
        onGridRefreshed();
    };

    window.StudentAssignmentGetCellDetailSuccess = function () {
        let modalEl = document.getElementById("cellDetailModal");
        let existingModal = bootstrap.Modal.getInstance(modalEl);
        if (existingModal) return; // Modal already open (refresh) — content was replaced by data-ajax-update
        new bootstrap.Modal(modalEl).show();
    };

    window.StudentAssignmentAllocateSuccess = function (data, status, xhr) {
        let skippedCount = xhr.getResponseHeader("X-Skipped-Count");
        if (skippedCount && parseInt(skippedCount) > 0) {
            Swal.fire({
                title: "שובצו בהצלחה",
                text: skippedCount + " סטודנטים לא שובצו כי הם כבר משובצים בשבוע זה ביחידה אחרת",
                icon: "info",
                showConfirmButton: false,
                toast: true,
                position: "top",
                timer: 5000
            });
        } else {
            Swal.fire({
                title: "הצלחה!",
                text: "הסטודנטים שובצו בהצלחה",
                icon: "success",
                showConfirmButton: false,
                toast: true,
                position: "top",
                timer: 3000
            });
        }
        updateMarkedCell(data);
    };

    window.StudentAssignmentDeallocateSuccess = function (data) {
        Swal.fire({
            title: "הצלחה!",
            text: "הסטודנט הוסר בהצלחה",
            icon: "success",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 3000
        });
        updateMarkedCell(data);
    };

    window.StudentAssignmentUpdateMaxSuccess = function (data) {
        Swal.fire({
            title: "הצלחה!",
            text: "מקסימום סטודנטים עודכן בהצלחה",
            icon: "success",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 3000
        });
        updateMarkedCell(data);
    };

    window.StudentAssignmentToggleLockSuccess = function (data) {
        Swal.fire({
            title: "הצלחה!",
            text: "מצב הנעילה עודכן בהצלחה",
            icon: "success",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 3000
        });
        updateMarkedCell(data);
    };

    window.StudentAssignmentDeallocateAllSuccess = function (data) {
        Swal.fire({
            title: "הצלחה!",
            text: "כל הסטודנטים הוסרו בהצלחה",
            icon: "success",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 3000
        });
        updateMarkedCell(data);
    };

    window.StudentAssignmentTransferSuccess = function (data) {
        Swal.fire({
            title: "הצלחה!",
            text: "הסטודנטים הועברו בהצלחה",
            icon: "success",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 3000
        });
        updateMarkedCell(data);
    };

    window.StudentAssignmentDeallocateMultipleSuccess = function (data) {
        updateMarkedCell(data);

        if (pendingPreselectIDs.length > 0) {
            // "העבר מסומנים" flow — pre-select the removed students for placing in any cell
            for (let i = 0; i < pendingPreselectIDs.length; i++) {
                $("#chk_" + pendingPreselectIDs[i]).prop("checked", true);
            }
            selectedStudentIDs = [];
            $(".chk-student:checked").each(function () {
                selectedStudentIDs.push(parseInt($(this).val()));
            });
            $("#selectedCount").text(selectedStudentIDs.length);
            $("#selectedStudentsCount").show();
            $("#btnClearSelection").show();
            $("#studentSelectionPanel").slideDown();
            updateCellPreviewColors();
            updateConflictIndicators();
            pendingPreselectIDs = [];

            Swal.fire({
                title: "מוכן לשיבוץ",
                text: "הסטודנטים סומנו - בחר תא בכל שבוע/יחידה לשיבוצם",
                icon: "success",
                showConfirmButton: false,
                toast: true,
                position: "top",
                timer: 3500
            });
            return;
        }

        Swal.fire({
            title: "הצלחה!",
            text: "הסטודנטים הוסרו בהצלחה",
            icon: "success",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 3000
        });
    };

    // ===== AJAX Failure Callbacks =====

    window.StudentAssignmentGetGridFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בטעינת טבלה",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.StudentAssignmentGetCellDetailFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בטעינת פרטי תא",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.StudentAssignmentAllocateFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בשיבוץ",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.StudentAssignmentDeallocateFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בהסרת שיבוץ",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.StudentAssignmentUpdateMaxFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בעדכון מקסימום",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.StudentAssignmentToggleLockFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בעדכון נעילה",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.StudentAssignmentDeallocateAllFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בהסרת סטודנטים",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.StudentAssignmentDeallocateMultipleFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בהסרת סטודנטים",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.StudentAssignmentTransferFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בהעברת סטודנטים",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    // Dispose modal instance on close so next cell click creates a fresh one
    document.getElementById("cellDetailModal").addEventListener("hidden.bs.modal", function () {
        let instance = bootstrap.Modal.getInstance(this);
        if (instance) instance.dispose();
    });

    // ===== Initial Load =====
    parseStudentScheduleData();
}
