function InitUnit() {
    let unitTable;
    let editingRowNode = null;
    let expandedUnitIds = [];
    let coordinatorEditingRow = null;
    let coordAddChoices = null;

    // ===== Status Filter =====

    $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
        if (settings.nTable.id !== "dtUnits") return true;
        let filterVal = $("#unitStatusFilter").val();
        let row = settings.aoData[dataIndex].nTr;
        let isDeleted = $(row).attr("data-is-deleted") === "true";
        if (filterVal === "active") return !isDeleted;
        if (filterVal === "deleted") return isDeleted;
        return true;
    });

    $("#unitStatusFilter").on("change", function () {
        if (unitTable) {
            unitTable.draw();
        }
    });

    // ===== Division Filter =====

    $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
        if (settings.nTable.id !== "dtUnits") return true;
        let divVal = $("#unitDivisionFilter").val();
        if (!divVal) return true; // "all"
        let row = settings.aoData[dataIndex].nTr;
        return $(row).attr("data-division-id") === divVal;
    });

    $("#unitDivisionFilter").on("change", function () {
        if (unitTable) {
            unitTable.draw();
        }
    });

    // ===== DataTable =====

    function initUnitDataTable() {
        if (unitTable) {
            try { unitTable.destroy(); } catch (e) { }
            unitTable = null;
        }

        unitTable = $("#dtUnits").DataTable({
            language: datatables_HE,
            columnDefs: [
                { targets: 0, orderable: false, className: "dt-control" },
                { targets: -1, orderable: false }
            ]
        });

        // ===== Parent Row Event Handlers =====

        $("#dtUnits").off("click", "td.dt-control").on("click", "td.dt-control", function () {
            let tr = $(this).closest("tr");
            if (!tr.find("td.dt-control i").length) return;
            toggleChildRow(tr);
        });

        $("#dtUnits").off("click", ".btn-edit").on("click", ".btn-edit", function () {
            let tr = $(this).closest("tr");
            startUnitInlineEdit(tr);
        });

        $("#dtUnits").off("click", ".btn-inline-save").on("click", ".btn-inline-save", function () {
            let tr = $(this).closest("tr");
            saveUnitInlineEdit(tr);
        });

        $("#dtUnits").off("click", ".btn-inline-cancel").on("click", ".btn-inline-cancel", function () {
            let tr = $(this).closest("tr");
            cancelUnitInlineEdit(tr);
        });

        $("#dtUnits").off("click", ".btn-delete").on("click", ".btn-delete", function () {
            let id = $(this).data("id");
            deleteUnit(id);
        });

        $("#dtUnits").off("click", ".btn-undelete").on("click", ".btn-undelete", function () {
            let id = $(this).data("id");
            undeleteUnit(id);
        });

        $("#dtUnits").off("keydown", ".cell-edit").on("keydown", ".cell-edit", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
                let tr = $(this).closest("tr");
                saveUnitInlineEdit(tr);
            } else if (e.key === "Escape") {
                e.preventDefault();
                let tr = $(this).closest("tr");
                cancelUnitInlineEdit(tr);
            }
        });

        // ===== Child Row Event Handlers =====

        $("#dtUnits").off("click", ".child-coord-add-btn").on("click", ".child-coord-add-btn", function () {
            let childRow = $(this).closest(".un-coord-child");
            let addForm = childRow.find(".un-coord-add-form");
            addForm.slideDown();
            $(this).hide();
            initCoordAddDatePickers(addForm);

            let selectEl = addForm.find(".coord-add-pernr")[0];
            if (selectEl) {
                coordAddChoices = new Choices(selectEl, {
                    searchEnabled: true,
                    searchResultLimit: 10,
                    renderChoiceLimit: 20,
                    shouldSort: false,
                    removeItemButton: false,
                    duplicateItemsAllowed: false,
                    fuseOptions: {
                        threshold: 0.2,
                        keys: ['label']
                    },
                    placeholderValue: '-- בחר --',
                    searchPlaceholderValue: 'חפש...'
                });
            }
        });

        $("#dtUnits").off("click", ".child-coord-add-cancel").on("click", ".child-coord-add-cancel", function () {
            let childRow = $(this).closest(".un-coord-child");
            let addForm = childRow.find(".un-coord-add-form");
            if (coordAddChoices) {
                coordAddChoices.destroy();
                coordAddChoices = null;
            }
            disposeCoordDatePickers(addForm);
            addForm.slideUp(function () {
                childRow.find(".child-coord-add-btn").show();
            });
            clearCoordAddForm(addForm);
        });

        $("#dtUnits").off("click", ".child-coord-add-save").on("click", ".child-coord-add-save", function () {
            let childRow = $(this).closest(".un-coord-child");
            saveCoordinatorAdd(childRow);
        });

        $("#dtUnits").off("click", ".child-coord-edit").on("click", ".child-coord-edit", function () {
            let rangeRow = $(this).closest(".un-coord-range-row");
            startCoordinatorInlineEdit(rangeRow);
        });

        $("#dtUnits").off("click", ".child-coord-save").on("click", ".child-coord-save", function () {
            let rangeRow = $(this).closest(".un-coord-range-row");
            saveCoordinatorInlineEdit(rangeRow);
        });

        $("#dtUnits").off("click", ".child-coord-cancel").on("click", ".child-coord-cancel", function () {
            let rangeRow = $(this).closest(".un-coord-range-row");
            cancelCoordinatorInlineEdit(rangeRow);
        });

        $("#dtUnits").off("click", ".child-coord-delete").on("click", ".child-coord-delete", function () {
            let rangeRow = $(this).closest(".un-coord-range-row");
            let card = rangeRow.closest(".un-coord-card");
            let unitId = card.data("unit-id");
            let pernr = card.data("pernr");
            let fromDate = rangeRow.data("from-date");
            deleteCoordinator(unitId, pernr, fromDate);
        });

        $("#dtUnits").off("keydown", ".child-coord-cell-edit").on("keydown", ".child-coord-cell-edit", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
                let rangeRow = $(this).closest(".un-coord-range-row");
                saveCoordinatorInlineEdit(rangeRow);
            } else if (e.key === "Escape") {
                e.preventDefault();
                let rangeRow = $(this).closest(".un-coord-range-row");
                cancelCoordinatorInlineEdit(rangeRow);
            }
        });

        // Re-expand previously expanded rows
        reExpandRows();
    }

    // ===== Child Row Toggle =====

    function toggleChildRow(tr) {
        let row = unitTable.row(tr);
        let unitId = tr.data("unit-id");

        if (row.child.isShown()) {
            disposeAllCoordPickers(row.child());
            row.child.hide();
            tr.removeClass("shown");
            expandedUnitIds = expandedUnitIds.filter(function (id) { return id !== unitId; });
        } else {
            let childHtml = buildCoordinatorChildHtml(unitId);
            row.child(childHtml).show();
            tr.addClass("shown");
            if (expandedUnitIds.indexOf(unitId) === -1) {
                expandedUnitIds.push(unitId);
            }
        }
    }

    function reExpandRows() {
        expandedUnitIds.forEach(function (unitId) {
            let tr = $('#dtUnits tr[data-unit-id="' + unitId + '"]');
            if (tr.length && tr.find("td.dt-control i").length) {
                let row = unitTable.row(tr);
                let childHtml = buildCoordinatorChildHtml(unitId);
                row.child(childHtml).show();
                tr.addClass("shown");
            }
        });
    }

    // ===== Build Child Row HTML =====

    function buildCoordinatorChildHtml(unitId) {
        let coordItems = $('#unitCoordinatorData .unit-coords[data-unit-id="' + unitId + '"] .coord-item');
        let employeeOptions = $("#unitEmployeeTemplate").html();

        let html = '<div class="un-coord-child" data-unit-id="' + unitId + '">';
        html += '<div class="un-coord-child-header">';
        html += '<span class="un-coord-child-title"><i class="fas fa-chalkboard-teacher me-1"></i> מנחי הוראה</span>';
        html += '<button class="btn btn-sm child-coord-add-btn"><i class="fas fa-plus me-1"></i> הוספה</button>';
        html += '</div>';

        // Add form (hidden by default)
        html += '<div class="un-coord-add-form" style="display:none">';
        html += '<div class="un-coord-add-form-row">';
        html += '<div class="un-coord-add-field">';
        html += '<label class="form-label">מנחה הוראה</label>';
        html += '<select class="form-select form-select-sm coord-add-pernr" dir="rtl">' + employeeOptions + '</select>';
        html += '</div>';
        html += '<div class="un-coord-add-field">';
        html += '<label class="form-label">מתאריך</label>';
        html += '<div dir="ltr" class="td-date-time-picker">';
        html += '<div class="input-group input-group-sm" data-td-target-input="nearest" data-td-target-toggle="nearest">';
        html += '<input type="text" readonly class="form-control coord-add-from-date" data-td-toggle="datetimepicker">';
        html += '<span class="input-group-text" data-td-toggle="datetimepicker"><i class="fas fa-calendar"></i></span>';
        html += '</div></div></div>';
        html += '<div class="un-coord-add-field">';
        html += '<label class="form-label">עד תאריך</label>';
        html += '<div dir="ltr" class="td-date-time-picker">';
        html += '<div class="input-group input-group-sm" data-td-target-input="nearest" data-td-target-toggle="nearest">';
        html += '<input type="text" readonly class="form-control coord-add-to-date" data-td-toggle="datetimepicker">';
        html += '<span class="input-group-text" data-td-toggle="datetimepicker"><i class="fas fa-calendar"></i></span>';
        html += '</div></div></div>';
        html += '<div class="un-coord-add-actions">';
        html += '<button class="btn btn-sm btn-primary child-coord-add-save">שמירה</button>';
        html += '<button class="btn btn-sm btn-secondary child-coord-add-cancel">ביטול</button>';
        html += '</div>';
        html += '</div></div>';

        // Group coordinator items by PERNR
        let grouped = {};
        coordItems.each(function () {
            let pernr = $(this).data("pernr");
            if (!grouped[pernr]) {
                grouped[pernr] = {
                    pernr: pernr,
                    firstName: $(this).data("first-name") || "",
                    lastName: $(this).data("last-name") || "",
                    ranges: []
                };
            }
            grouped[pernr].ranges.push({
                fromDate: $(this).data("from-date") || "",
                toDate: $(this).data("to-date") || ""
            });
        });

        let coordinators = Object.values(grouped);

        // Coordinator cards (grouped by PERNR)
        if (coordinators.length > 0) {
            html += '<div class="un-coord-cards-grid">';

            coordinators.forEach(function (coord, index) {
                let displayName = coord.pernr;
                if (coord.firstName || coord.lastName) {
                    displayName = coord.pernr + " - " + coord.firstName + " " + coord.lastName;
                }

                html += '<div class="un-coord-card" data-unit-id="' + unitId + '" data-pernr="' + coord.pernr + '" style="--card-index:' + index + '">';

                // Card header (coordinator name)
                html += '<div class="un-coord-card-header">';
                html += '<div class="un-coord-card-name">' + displayName + '</div>';
                html += '</div>';

                // Date range rows
                html += '<div class="un-coord-card-ranges">';
                coord.ranges.forEach(function (range) {
                    html += '<div class="un-coord-range-row" data-from-date="' + range.fromDate + '" data-to-date="' + range.toDate + '">';

                    // Display mode
                    html += '<div class="un-coord-range-display child-coord-cell-display">';
                    html += '<div class="un-coord-range-dates">';
                    html += '<i class="fas fa-calendar-alt"></i>';
                    html += '<span class="un-coord-range-from">' + range.fromDate + '</span>';
                    html += '<span class="un-coord-card-separator">—</span>';
                    html += '<span class="un-coord-range-to">' + range.toDate + '</span>';
                    html += '</div>';
                    html += '<div class="un-coord-range-actions">';
                    html += '<button class="btn btn-action child-coord-edit" title="עריכה"><i class="fas fa-pen"></i></button>';
                    html += '<button class="btn btn-action child-coord-delete" title="מחיקה"><i class="fas fa-trash"></i></button>';
                    html += '</div>';
                    html += '</div>';

                    // Edit mode (hidden by default)
                    html += '<div class="un-coord-range-edit child-coord-cell-edit" style="display:none">';
                    html += '<div class="un-coord-card-edit-fields">';
                    html += '<div class="un-coord-card-field">';
                    html += '<div dir="ltr" class="td-date-time-picker">';
                    html += '<div class="input-group input-group-sm" data-td-target-input="nearest" data-td-target-toggle="nearest">';
                    html += '<input type="text" readonly class="form-control" data-field="fromDate" value="' + range.fromDate + '" placeholder="מתאריך" data-td-toggle="datetimepicker">';
                    html += '<span class="input-group-text" data-td-toggle="datetimepicker"><i class="fas fa-calendar"></i></span>';
                    html += '</div></div></div>';
                    html += '<div class="un-coord-card-field">';
                    html += '<div dir="ltr" class="td-date-time-picker">';
                    html += '<div class="input-group input-group-sm" data-td-target-input="nearest" data-td-target-toggle="nearest">';
                    html += '<input type="text" readonly class="form-control" data-field="toDate" value="' + range.toDate + '" placeholder="עד תאריך" data-td-toggle="datetimepicker">';
                    html += '<span class="input-group-text" data-td-toggle="datetimepicker"><i class="fas fa-calendar"></i></span>';
                    html += '</div></div></div>';
                    html += '</div>';
                    html += '<div class="un-coord-card-edit-actions">';
                    html += '<button class="btn btn-sm btn-primary child-coord-save">שמירה</button>';
                    html += '<button class="btn btn-sm btn-secondary child-coord-cancel">ביטול</button>';
                    html += '</div>';
                    html += '</div>';

                    html += '</div>'; // close .un-coord-range-row
                });
                html += '</div>'; // close .un-coord-card-ranges

                html += '</div>'; // close .un-coord-card
            });

            html += '</div>'; // close .un-coord-cards-grid
        } else {
            html += '<div class="un-coord-empty"><i class="fas fa-user-slash me-2"></i> אין מנחי הוראה משויכים למחלקה זו</div>';
        }

        html += '</div>';
        return html;
    }

    // ===== Refresh Coordinator Child Row =====

    function refreshCoordinatorChildRow(data) {
        let parsed = $(data);
        let newUnitCoords = parsed.filter(".unit-coords");
        if (!newUnitCoords.length) {
            newUnitCoords = parsed.find(".unit-coords");
        }
        if (!newUnitCoords.length) return;

        let unitId = newUnitCoords.data("unit-id");

        // Replace the old .unit-coords in the hidden data store
        let oldUnitCoords = $('#unitCoordinatorData .unit-coords[data-unit-id="' + unitId + '"]');
        if (oldUnitCoords.length) {
            oldUnitCoords.replaceWith(newUnitCoords);
        } else {
            $("#unitCoordinatorData").append(newUnitCoords);
        }

        // If child row is currently open, rebuild it
        let tr = $('#dtUnits tr[data-unit-id="' + unitId + '"]');
        if (tr.length && tr.hasClass("shown")) {
            let row = unitTable.row(tr);
            disposeAllCoordPickers(row.child());
            let childHtml = buildCoordinatorChildHtml(unitId);
            row.child(childHtml).show();
        }

        updateCoordinatorCount(unitId);
    }

    function updateCoordinatorCount(unitId) {
        let coordItems = $('#unitCoordinatorData .unit-coords[data-unit-id="' + unitId + '"] .coord-item');
        let pernrs = {};
        coordItems.each(function () {
            pernrs[$(this).data("pernr")] = true;
        });
        let count = Object.keys(pernrs).length;
        let tr = $('#dtUnits tr[data-unit-id="' + unitId + '"]');
        tr.find(".coord-count").text(count).toggle(count > 0);
    }

    // ===== Coordinator Add =====

    function initCoordAddDatePickers(addForm) {
        addForm.find(".td-date-time-picker .input-group").each(function () {
            $(this).tempusDominus({
                localization: tempusDominus_He_Date,
                display: {
                    components: { clock: false }
                }
            });
        });
    }

    function disposeCoordDatePickers(container) {
        container.find(".td-date-time-picker .input-group").each(function () {
            let picker = $(this).data('td');
            if (picker) {
                picker.dispose();
                $(this).removeData('td');
            }
        });
    }

    function disposeAllCoordPickers(childElement) {
        if (childElement && childElement.length) {
            disposeCoordDatePickers(childElement);
        }
    }

    function clearCoordAddForm(addForm) {
        if (coordAddChoices) {
            coordAddChoices.setChoiceByValue("");
        } else {
            addForm.find(".coord-add-pernr").val("");
        }
        addForm.find(".coord-add-from-date").val("");
        addForm.find(".coord-add-to-date").val("");
    }

    function saveCoordinatorAdd(childRow) {
        let unitId = childRow.data("unit-id");
        let pernr = childRow.find(".coord-add-pernr").val();
        let fromDateStr = childRow.find(".coord-add-from-date").val().trim();
        let toDateStr = childRow.find(".coord-add-to-date").val().trim();

        if (!pernr) {
            Swal.fire({
                title: 'שגיאה',
                text: 'יש לבחור מנחה הוראה',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        // Check if coordinator has an open date range (no ToDate)
        let hasOpenRange = false;
        $('#unitCoordinatorData .unit-coords[data-unit-id="' + unitId + '"] .coord-item[data-pernr="' + pernr + '"]').each(function () {
            if (!$(this).data("to-date")) {
                hasOpenRange = true;
            }
        });
        if (hasOpenRange) {
            Swal.fire({
                title: 'שגיאה',
                text: 'לא ניתן להוסיף טווח תאריכים חדש כאשר קיים טווח פתוח (ללא תאריך סיום)',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        let fromDate = parseDate(fromDateStr);
        let toDate = parseDate(toDateStr);

        if (!fromDate) {
            Swal.fire({
                title: 'שגיאה',
                text: 'יש לבחור מתאריך',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        $("#frmUnitCoordInsert_UnitID").val(unitId);
        $("#frmUnitCoordInsert_CoordinatorPERNR").val(pernr);
        $("#frmUnitCoordInsert_FromDate").val(fromDate);
        $("#frmUnitCoordInsert_ToDate").val(toDate || "");
        $("#frmUnitCoordInsert").submit();
    }

    // ===== Coordinator Inline Edit =====

    function startCoordinatorInlineEdit(rangeRow) {
        if (coordinatorEditingRow) {
            cancelCoordinatorInlineEdit($(coordinatorEditingRow));
        }

        rangeRow.find(".child-coord-cell-display").hide();
        rangeRow.find(".child-coord-cell-edit").show();

        // Init date pickers
        rangeRow.find(".td-date-time-picker .input-group").each(function () {
            $(this).tempusDominus({
                localization: tempusDominus_He_Date,
                display: {
                    components: { clock: false }
                }
            });
        });

        rangeRow.addClass("inline-editing");
        coordinatorEditingRow = rangeRow[0];
    }

    function saveCoordinatorInlineEdit(rangeRow) {
        let card = rangeRow.closest(".un-coord-card");
        let unitId = card.data("unit-id");
        let pernr = card.data("pernr");
        let oldFromDateStr = rangeRow.data("from-date");
        let oldFromDate = parseDate(oldFromDateStr);

        let fromDateStr = rangeRow.find('[data-field="fromDate"]').val().trim();
        let toDateStr = rangeRow.find('[data-field="toDate"]').val().trim();

        let fromDate = parseDate(fromDateStr);
        let toDate = parseDate(toDateStr);

        if (!fromDate) {
            Swal.fire({
                title: 'שגיאה',
                text: 'יש לבחור מתאריך',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        $("#frmUnitCoordUpdate_UnitID").val(unitId);
        $("#frmUnitCoordUpdate_OldCoordinatorPERNR").val(pernr);
        $("#frmUnitCoordUpdate_CoordinatorPERNR").val(pernr);
        $("#frmUnitCoordUpdate_OldFromDate").val(oldFromDate);
        $("#frmUnitCoordUpdate_FromDate").val(fromDate);
        $("#frmUnitCoordUpdate_ToDate").val(toDate || "");
        $("#frmUnitCoordUpdate").submit();
    }

    function cancelCoordinatorInlineEdit(rangeRow) {
        disposeCoordDatePickers(rangeRow);

        // Reset edit inputs to their original display values
        let fromDateDisplay = rangeRow.find(".un-coord-range-from").text().trim();
        let toDateDisplay = rangeRow.find(".un-coord-range-to").text().trim();
        rangeRow.find('[data-field="fromDate"]').val(fromDateDisplay);
        rangeRow.find('[data-field="toDate"]').val(toDateDisplay);

        rangeRow.find(".child-coord-cell-edit").hide();
        rangeRow.find(".child-coord-cell-display").show();

        rangeRow.removeClass("inline-editing");
        coordinatorEditingRow = null;
    }

    // ===== Coordinator Delete =====

    function deleteCoordinator(unitId, pernr, fromDateStr) {
        Swal.fire({
            title: 'מחיקת טווח תאריכים',
            text: 'האם אתה בטוח שברצונך למחוק טווח תאריכים זה?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#dc3545',
            confirmButtonText: 'מחק',
            cancelButtonText: 'ביטול'
        }).then(function (result) {
            if (result.isConfirmed) {
                let fromDate = parseDate(fromDateStr);
                $("#frmUnitCoordDelete_UnitID").val(unitId);
                $("#frmUnitCoordDelete_CoordinatorPERNR").val(pernr);
                $("#frmUnitCoordDelete_FromDate").val(fromDate);
                $("#frmUnitCoordDelete").submit();
            }
        });
    }

    // ===== Unit Inline Edit =====

    function startUnitInlineEdit(tr) {
        if (editingRowNode) {
            cancelUnitInlineEdit($(editingRowNode));
        }

        tr.find(".cell-display").hide();
        tr.find(".cell-edit").show();

        tr.addClass("inline-editing");
        editingRowNode = tr[0];
    }

    function saveUnitInlineEdit(tr) {
        let defaultStudentCount = tr.find('[data-field="defaultStudentCount"]').val().trim();

        if (defaultStudentCount !== "" && (isNaN(defaultStudentCount) || parseInt(defaultStudentCount) < 0 || parseInt(defaultStudentCount) > 255)) {
            Swal.fire({
                title: 'שגיאה',
                text: 'מספר סטודנטים חייב להיות בין 0 ל-255',
                icon: 'error',
                showConfirmButton: false,
                toast: true,
                position: 'top',
                timer: 4000
            });
            return;
        }

        $("#frmUpdate_UnitID").val(tr.data("unit-id"));
        $("#frmUpdate_DefaultStudentCount").val(defaultStudentCount);
        $("#frmUpdate").submit();
    }

    function cancelUnitInlineEdit(tr) {
        tr.find("td").each(function () {
            let displayText = $(this).find(".cell-display").first().text().trim();
            let input = $(this).find("input.cell-edit");
            if (input.length) {
                input.val(displayText);
            }
        });
        tr.find(".cell-edit").hide();
        tr.find(".cell-display").show();

        tr.removeClass("inline-editing");
        editingRowNode = null;
    }

    // ===== Unit Delete =====

    function deleteUnit(unitID) {
        Swal.fire({
            title: 'מחיקת מחלקה',
            text: 'האם אתה בטוח שברצונך למחוק מחלקה זו?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#dc3545',
            confirmButtonText: 'מחק',
            cancelButtonText: 'ביטול'
        }).then(function (result) {
            if (result.isConfirmed) {
                $("#frmDelete_UnitID").val(unitID);
                $("#frmDelete").submit();
            }
        });
    }

    // ===== Undelete =====

    function undeleteUnit(unitID) {
        Swal.fire({
            title: 'שחזור מחלקה',
            text: 'האם אתה בטוח שברצונך לשחזר מחלקה זו?',
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#28a745',
            confirmButtonText: 'שחזר',
            cancelButtonText: 'ביטול'
        }).then(function (result) {
            if (result.isConfirmed) {
                $("#frmUndelete_UnitID").val(unitID);
                $("#frmUndelete").submit();
            }
        });
    }

    // ===== AJAX Callbacks — Unit =====

    window.UnitUpdateSuccess = function () {
        Swal.fire({
            title: 'הצלחה!',
            text: 'המחלקה עודכנה בהצלחה',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        editingRowNode = null;
        initUnitDataTable();
    };

    window.UnitDeleteSuccess = function () {
        Swal.fire({
            title: 'הצלחה!',
            text: 'המחלקה נמחקה בהצלחה',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        editingRowNode = null;
        initUnitDataTable();
    };

    window.UnitUpdateFailure = function (xhr) {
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

    window.UnitDeleteFailure = function (xhr) {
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

    window.UnitUndeleteSuccess = function () {
        Swal.fire({
            title: 'הצלחה!',
            text: 'המחלקה שוחזרה בהצלחה',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        editingRowNode = null;
        initUnitDataTable();
    };

    window.UnitUndeleteFailure = function (xhr) {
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

    // ===== AJAX Callbacks — Coordinator =====

    window.UnitCoordinatorInsertSuccess = function (data) {
        Swal.fire({
            title: 'הצלחה!',
            text: 'המנחה נוסף בהצלחה',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        coordinatorEditingRow = null;
        if (coordAddChoices) {
            coordAddChoices.destroy();
            coordAddChoices = null;
        }
        refreshCoordinatorChildRow(data);
    };

    window.UnitCoordinatorUpdateSuccess = function (data) {
        Swal.fire({
            title: 'הצלחה!',
            text: 'המנחה עודכן בהצלחה',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        coordinatorEditingRow = null;
        refreshCoordinatorChildRow(data);
    };

    window.UnitCoordinatorDeleteSuccess = function (data) {
        Swal.fire({
            title: 'הצלחה!',
            text: 'המנחה נמחק בהצלחה',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 3000
        });
        coordinatorEditingRow = null;
        refreshCoordinatorChildRow(data);
    };

    window.UnitCoordinatorInsertFailure = function (xhr) {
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

    window.UnitCoordinatorUpdateFailure = function (xhr) {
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

    window.UnitCoordinatorDeleteFailure = function (xhr) {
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

    initUnitDataTable();
}
