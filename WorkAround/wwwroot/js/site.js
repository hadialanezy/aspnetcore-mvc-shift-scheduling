
// Alert when trying to swap shift:
var swapAlertPlaceholder = document.getElementById('SwapShiftAlertPlaceholder');
var swapAlertTrigger = document.getElementById('swap-shift-btn');

function alert(message, type) {
    var wrapper = document.createElement('div');
    wrapper.innerHTML = '<div class="alert alert-' + type + ' alert-dismissible" role="alert">' + message + '</div>';

    swapAlertPlaceholder.append(wrapper);
}

if (swapAlertTrigger) {
    swapAlertTrigger.addEventListener('click',
        function() {
            alert('Vakten er din helt til noen andre har tatt den', 'Vakt lagt til i ledige vakter');
        });
}




