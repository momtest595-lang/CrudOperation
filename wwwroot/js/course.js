$(document).ready(function () {
    loadCourses();

    $("#searchBox").on("keyup", function () {
        loadCourses($(this).val());
    });
});

function loadCourses(search = "") {
    $.get("/Course/GetAll", { search: search }, function (data) {
        let rows = "";
        $.each(data, function (i, v) {
            rows += `<tr>
                        <td>${v.courseName}</td>
                        <td>${v.fees}</td>
                        <td>${v.duration}</td>
                        <td>
                            <a href="/Course/Edit/${v.id}" class="btn btn-sm btn-warning">Edit</a>
                            <button class="btn btn-sm btn-danger" onclick="deleteCourse(${v.id})">
                                Delete
                            </button>
                        </td>
                    </tr>`;
        });
        $("#courseTable").html(rows);
    });
}

/* ================= SAVE ================= */
function saveCourse() {
    let data = {
        CourseName: $("#CourseName").val(),
        Fees: $("#Fees").val(),
        Duration: $("#Duration").val()
    };

    $.ajax({
        url: "/Course/Create",
        type: "POST",
        data: data,
        success: function (res) {
            if (res === true) {
                Swal.fire({
                    icon: 'success',
                    title: 'Saved!',
                    text: 'Course saved successfully',
                    timer: 1500,
                    showConfirmButton: false
                }).then(() => {
                    window.location.href = "/Course/Index";
                });
            } else {
                Swal.fire({
                    icon: 'warning',
                    title: 'Validation Error',
                    text: 'Please fill all required fields'
                });
            }
        },
        error: function () {
            Swal.fire({
                icon: 'error',
                title: 'Server Error',
                text: 'Something went wrong!'
            });
        }
    });
}

/* ================= UPDATE ================= */
function updateCourse() {
    $.ajax({
        url: "/Course/Edit",
        type: "POST",
        data: {
            Id: $("#Id").val(),
            CourseName: $("#CourseName").val(),
            Fees: $("#Fees").val(),
            Duration: $("#Duration").val()
        },
        success: function () {
            Swal.fire({
                icon: 'success',
                title: 'Updated!',
                text: 'Course updated successfully',
                timer: 1500,
                showConfirmButton: false
            }).then(() => {
                window.location.href = "/Course/Index";
            });
        },
        error: function () {
            Swal.fire({
                icon: 'error',
                title: 'Update Failed',
                text: 'Could not update course'
            });
        }
    });
}

/* ================= DELETE ================= */
function deleteCourse(id) {
    Swal.fire({
        title: 'Are you sure?',
        text: "This record will be permanently deleted!",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#d33',
        cancelButtonColor: '#6c757d',
        confirmButtonText: 'Yes, delete it!'
    }).then((result) => {
        if (result.isConfirmed) {

            $.ajax({
                url: "/Course/DeleteConfirmed",
                type: "POST",
                data: { id: id },
                success: function () {
                    Swal.fire({
                        icon: 'success',
                        title: 'Deleted!',
                        text: 'Course has been deleted',
                        timer: 1200,
                        showConfirmButton: false
                    });

                    loadCourses(); // refresh table
                },
                error: function () {
                    Swal.fire({
                        icon: 'error',
                        title: 'Delete Failed',
                        text: 'Unable to delete course'
                    });
                }
            });
        }
    });
}
