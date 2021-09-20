// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
var takeShift = document.getElementById('take-shift-btn')
var toastShiftTaken = document.getElementById('shift-taken-toast')
if (takeShift) {
    takeShift.addEventListener('click',
        () => {
            var toast = new bootstrap.Toast(toastShiftTaken)

            toast.show();
        });
}

var adminApiShiftUrl = "https://localhost:5001/adminApi/shift"
if (takeShift) {
    takeShift.addEventListener('click', () => {
        

    });
}

