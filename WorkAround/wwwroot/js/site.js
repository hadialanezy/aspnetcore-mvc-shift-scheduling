// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
var toastTakeShift = document.getElementById('take-shift-btn')
var toastShiftTaken = document.getElementById('shift-taken-toast')
if (toastTakeShift) {
    toastTakeShift.addEventListener('click', function () {
        var toast = new bootstrap.Toast(toastShiftTaken)

        toast.show()
    })
}
