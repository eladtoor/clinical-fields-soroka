
function InitComponents() {


    //Date Picker
    $("#datetimepicker1").tempusDominus(
        {
            localization: tempusDominus_He_Date,
            display: {
                components: {
                    clock: false
                }
            },
        }
    );

    //DateTime Picker
    $("#datetimepicker2").tempusDominus(
        {
            localization: tempusDominus_He_DateTime,
        }
    );

    //Time Picker
    $("#datetimepicker3").tempusDominus(
        {
            localization: tempusDominus_He_Time,
            display: {
                components: {
                    calendar: false
                }
            },
        }
    );

    let choices = $('#aC1')[0];
    if (choices) {
        const choices2 = new Choices(choices, {
            searchEnabled: true,
            searchResultLimit: 10,
            renderChoiceLimit: 20,
            removeItemButton: false,
            duplicateItemsAllowed: false,
            fuseOptions: {
                threshold: 0.2,
                keys: ['label']
            }
        });
    }

    let aC2 = $('#aC2')[0];
    new Choices(aC2, {
        searchEnabled: true,
        searchResultLimit: 10,
        renderChoiceLimit: 20,
        removeItemButton: false,
        duplicateItemsAllowed: false,
        fuseOptions: {
            threshold: 0.2,
            keys: ['label']
        },
        choices: [
            { value: "1", label: "אפשרות 1", selected: false },
            { value: "2", label: "אפשרות 2", selected: false },
            { value: "3", label: "אפשרות 3", selected: false },
            { value: "4", label: "אפשרות 4", selected: false },
            { value: "5", label: "אפשרות 5", selected: false }
        ]
    });

    let aC3 = $('#aC3')[0];
    new Choices(aC3, {
        searchEnabled: true,
        searchResultLimit: 10,
        renderChoiceLimit: 20,
        removeItemButton: false,
        duplicateItemsAllowed: false,
        fuseOptions: {
            threshold: 0.2,
            keys: ['label']
        },
        removeItemButton: true
    });

    $("#ExampleDT").DataTable({
        language: datatables_HE
    });


    $("#btnSwalToast").click(function () {

        Swal.fire({
            title: 'שגיאה!',
            text: 'האפליקציה שלך לא עובדת!',
            icon: 'error',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 4000
        });
    });

    $("#btnSwalToast2").click(function () {

        Swal.fire({
            title: 'הצלחה!',
            text: 'האפליקציה שלך באמת עובדת!',
            icon: 'success',
            showConfirmButton: false,
            toast: true,
            position: 'top',
            timer: 4000
        });
    });
}