document.querySelector('form.course-form').addEventListener('submit', function (e) {

    document.getElementById('noOfDays-custom-error').textContent = '';

    var fromDateStr = document.querySelector('[name="FromDate"]').value;
    var toDateStr = document.querySelector('[name="ToDate"]').value;
    var noOfDays = parseInt(document.querySelector('[name="NoOfDays"]').value, 10);

    // Only validate if all fields are filled
    if (fromDateStr && toDateStr && !isNaN(noOfDays)) {
        var fromDate = new Date(fromDateStr);
        var toDate = new Date(toDateStr);


        var diffDays = Math.floor((toDate - fromDate) / (1000 * 60 * 60 * 24)) + 1;

        if (diffDays !== noOfDays) {
            document.getElementById('noOfDays-custom-error').textContent =
                'The number of days must match the difference between From Date and To Date (inclusive).';
            e.preventDefault();
            return false;
        }
    }

    // Existing time validation (optional: add similar inline messages if needed)
    var fromTime = document.querySelector('[name="FromTime"]').value;
    var toTime = document.querySelector('[name="ScheduledTime"]').value;
    if (fromDateStr && toDateStr) {
        if (toDateStr < fromDateStr) {
            // Optionally, show a message under ToDate field
            e.preventDefault();
            return false;
        }
        if (toDateStr === fromDateStr && fromTime && toTime && toTime <= fromTime) {
            // Optionally, show a message under ScheduledTime field
            e.preventDefault();
            return false;
        }
    }
});

// Reset date and time fields on delete icon click
document.querySelectorAll('.reset-row-btn').forEach(function (btn) {
    btn.addEventListener('click', function () {
        var row = btn.closest('.row');
        if (!row) return;
        row.querySelectorAll('input[type="date"], input[type="time"]').forEach(function (input) {
            input.value = '';
        });
    });
});