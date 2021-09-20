// Toast when taking new shift:
var takeShift = document.getElementById('take-shift-btn')
var toastShiftTaken = document.getElementById('shift-taken-toast')
if (takeShift) {
    takeShift.addEventListener('click',
        () => {
            var toast = new bootstrap.Toast(toastShiftTaken)

            toast.show();
        });
}

// Alert when trying to swap shift:
var swapAlertPlaceholder = document.getElementById('SwapShiftAlertPlaceholder')
var swapAlertTrigger = document.getElementById('swap-shift-btn')

function alert(message, type) {
    var wrapper = document.createElement('div')
    wrapper.innerHTML = '<div class="alert alert-' + type + ' alert-dismissible" role="alert">' + message + '<button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button></div>'

    swapAlertPlaceholder.append(wrapper)
}

if (swapAlertTrigger) {
    swapAlertTrigger.addEventListener('click', function () {
        alert('Vakten er din helt til noen andre har tatt den', 'Vakt lagt til i ledige vakter')
    })
}


//
const adminApiShiftUrl = "https://localhost:44384/adminApi/shift/";
let shiftId

if (takeShift) {
    takeShift.addEventListener('click', async () => {
        await fetch(adminApiShiftUrl, {
            method: 'PUT',
            body: JSON.stringify(
            {
                "id": "",
                "type": 0,
                "startDate": "",
                "endDate": "",
                "workspaceId": 1,
                "workspace": null,
                "employeeId": null,
                "employee": null,
                "previouslyTaken": false
            }),
            headers: {
                'Content-Type': 'application/json'
            }
        });

    });
}

