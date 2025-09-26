document.getElementById('addScheduleBtn').addEventListener('click', function () {
    const courseName = document.getElementById('courseNameInput').value;
    const noOfDays = document.getElementById('noOfDaysInput').value;
    const description = document.getElementById('descriptionInput').value;
    const date = document.getElementById('scheduleDate').value;
    const time = document.getElementById('scheduleTime').value;

    if (!courseName || !noOfDays || !description || !date || !time) {
        alert('Please fill all fields before adding a schedule.');
        return;
    }

    const index = document.querySelectorAll('.schedule-entry').length;

    const scheduleHtml = `
        <div class="schedule-entry border rounded p-2 mb-2">
            <input type="hidden" name="Schedules[${index}].CourseName" value="${courseName}" />
            <input type="hidden" name="Schedules[${index}].NoOfDays" value="${noOfDays}" />
            <input type="hidden" name="Schedules[${index}].Description" value="${description}" />
            <input type="hidden" name="Schedules[${index}].Date" value="${date}" />
            <input type="hidden" name="Schedules[${index}].TimeSlot" value="${time}" />
            <div><strong>Course:</strong> ${courseName}</div>
            <div><strong>Days:</strong> ${noOfDays}</div>
            <div><strong>Description:</strong> ${description}</div>
            <div><strong>Date:</strong> ${date}</div>
            <div><strong>Time:</strong> ${time}</div>
            <button type="button" class="btn btn-sm btn-danger remove-schedule">Remove</button>
        </div>
    `;

    document.getElementById('scheduleFields').insertAdjacentHTML('beforeend', scheduleHtml);

    // Optionally clear fields after adding
    // document.getElementById('courseNameInput').value = '';
    // document.getElementById('noOfDaysInput').value = '';
    // document.getElementById('descriptionInput').value = '';
    // document.getElementById('scheduleDate').value = '';
    // document.getElementById('scheduleTime').value = '';
});

// Remove schedule entry
document.getElementById('scheduleFields').addEventListener('click', function (e) {
    if (e.target.classList.contains('remove-schedule')) 
    {
        e.target.closest('.schedule-entry').remove();
    }
});