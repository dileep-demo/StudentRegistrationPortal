$(document).ready(function () {
    var table = $('#coursesTable').DataTable({
        paging: true,
        pageLength: 6,
        ordering: false,
        searching: true,
        lengthChange: false,
        info: false,
        dom: 't<"bottom d-flex justify-content-start"p>',
        language: {
            search: "",
            paginate: {
                previous: "<",
                next: ">"
            }
        }
    });

    $('#courseSearch').on('keyup', function () {
        table.search(this.value).draw();
    });

    $('#searchIcon').on('click', function (e) {
        e.preventDefault();
        var searchValue = $('#courseSearch').val();
        table.search(searchValue).draw();
    });
});