function InitCalendar() {

    // ===== Dropdown Change Handlers =====

    // Year dropdown change → refresh Month dropdown
    $(document).on("change", "#ddlYear", function () {
        let year = $(this).val();
        if (!year) return;

        $("#frmGetMonths_Year").val(year);
        $("#frmGetMonths").submit();
    });

    // FromMonth dropdown change → refresh week cards
    $(document).on("change", "#ddlFromMonth", function () {
        let year = $("#ddlYear").val();
        let fromMonth = $(this).val();
        if (!year || !fromMonth) return;

        $("#frmGetWeeks_Year").val(year);
        $("#frmGetWeeks_FromMonth").val(fromMonth);
        $("#frmGetWeeks").submit();
    });

    // ===== Create Year Button =====

    $(document).on("click", "#btnCreateYear", function () {
        let year = $(this).data("year");

        Swal.fire({
            title: "יצירת שנה חדשה",
            text: "האם אתה בטוח שברצונך ליצור את שנת " + year + "?",
            icon: "question",
            showCancelButton: true,
            confirmButtonText: "כן, צור שנה",
            cancelButtonText: "ביטול"
        }).then(function (result) {
            if (result.isConfirmed) {
                $("#frmCreateYear_Year").val(year);
                $("#frmCreateYear").submit();
            }
        });
    });

    // ===== Week Card Click → Toggle Lock =====

    $(document).on("click", ".cal-card", function () {
        if ($(this).hasClass("cal-card-assigned")) {
            return;
        }

        let scheduleID = $(this).data("schedule-id");
        let year = $("#ddlYear").val();
        let fromMonth = $("#ddlFromMonth").val();

        let isLocked = $(this).hasClass("cal-card-locked");
        let actionText = isLocked ? "לפתוח" : "לנעול";

        Swal.fire({
            title: "שינוי סטטוס שבוע",
            text: "האם אתה בטוח שברצונך " + actionText + " שבוע זה?",
            icon: "question",
            showCancelButton: true,
            confirmButtonText: "כן",
            cancelButtonText: "ביטול"
        }).then(function (result) {
            if (result.isConfirmed) {
                $("#frmToggleLock_ScheduleID").val(scheduleID);
                $("#frmToggleLock_Year").val(year);
                $("#frmToggleLock_FromMonth").val(fromMonth);
                $("#frmToggleLock").submit();
            }
        });
    });

    // ===== AJAX Success Callbacks =====

    window.CalendarGetMonthsSuccess = function () {
        // After Month dropdown refreshes, auto-load the week cards
        let year = $("#ddlYear").val();
        let fromMonth = $("#ddlFromMonth").val();

        if (year && fromMonth) {
            $("#frmGetWeeks_Year").val(year);
            $("#frmGetWeeks_FromMonth").val(fromMonth);
            $("#frmGetWeeks").submit();
        } else {
            $("#weekCardsContainer").html('<div class="cal-cards-grid"><div class="cal-no-data"><i class="fas fa-calendar-xmark"></i> אין שבועות להצגה</div></div>');
        }
    };

    window.CalendarGetWeeksSuccess = function () {
        // Cards loaded — no additional action needed
    };

    window.CalendarCreateYearSuccess = function () {
        Swal.fire({
            title: "הצלחה!",
            text: "השנה נוצרה בהצלחה. הדף יטען מחדש...",
            icon: "success",
            showConfirmButton: false,
            timer: 2000
        });
        setTimeout(function () {
            window.location.reload();
        }, 2000);
    };

    window.CalendarCreateYearFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה ביצירת השנה",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.CalendarToggleLockSuccess = function () {
        Swal.fire({
            title: "הצלחה!",
            text: "סטטוס השבוע עודכן בהצלחה",
            icon: "success",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 3000
        });
    };

    // ===== AJAX Failure Callbacks =====

    window.CalendarGetMonthsFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בטעינת חודשים",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.CalendarGetWeeksFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בטעינת שבועות",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };

    window.CalendarToggleLockFailure = function (xhr) {
        Swal.fire({
            title: "שגיאה!",
            text: xhr.responseText || "אירעה שגיאה בעדכון סטטוס השבוע",
            icon: "error",
            showConfirmButton: false,
            toast: true,
            position: "top",
            timer: 4000
        });
    };
}
