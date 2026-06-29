$(document).ready(function () {
    $('.done-checkbox').on('click', function (e) {
        e.preventDefault();

        if (confirm("¿Estás seguro de que deseas eliminar esta tarea?")) {
            markCompleted(e.target);
        }
    });
});

function markCompleted(checkbox) {
    checkbox.disabled = true;

    var row = checkbox.closest('tr');
    $(row).addClass('done');

    var form = checkbox.closest('form');
    form.submit();
}