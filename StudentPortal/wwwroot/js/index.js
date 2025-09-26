<script>
    $(document).ready(function () {
            var table = $('#courseTable').DataTable({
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
    table.search($('#courseSearch').val()).draw();
            });
        });

    function showDeleteModal(courseId) {
        $('#deleteCourseId').val(courseId);
    var modalEl = document.getElementById('deleteCourseModal');
    var modal = new bootstrap.Modal(modalEl);
    modal.show();
        }
</script>