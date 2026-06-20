var studentId;
// Function to get studentId from the session
function fetchStudentId() {
    $.ajax({
        url: '/StdDashboard/GetStudentId',
        type: 'GET',
        success: function (response) {
            if (response.success) {
                studentId = response.studentId;
                LoadStudentCourses(); // Now that we have studentId, call LoadStudentCourses
            } else {
                console.error(response.message);
            }
        },
        error: function () {
            console.error("Error retrieving student ID.");
        }
    });
}
$(document).ready(function () {
    // Bind logout click event to #logoutButton
    $('#logoutButton').on('click', function (event) {
        event.preventDefault(); // Prevent default anchor behavior
        logout(); // Call the logout function
    });

    function logout() {
        $.ajax({
            url: '/StdDashboard/Logout', // Adjust to correct controller/action path
            type: 'POST',
            success: function (response) {
                if (response.success) {
                    // Redirect to the login page after a successful logout
                    window.location.href = '/Accounts/Login';
                } else {
                    console.error(response.message);
                    alert(response.message);
                }
            },
            error: function () {
                console.error("Unable to log out.");
                alert("An error occurred while trying to log out.");
            }
        });
    }
});


$(document).ready(function () {
        // Populate degree dropdown on page load
        $.ajax({
            url: '/StdDashboard/GetDegreeTypes', // Make sure you have this endpoint
            type: 'GET',
            success: function (data) {
                var degreeSelect = $('#degreeSelect');
                degreeSelect.empty(); // Clear existing options
                degreeSelect.append('<option value="">Select Degree Type</option>');
                $.each(data, function (index, degree) {
                    degreeSelect.append('<option value="' + degree.ProgramID + '">' + degree.ProgramName + '</option>');
                });
            }
        });

        // Handle degree selection and course fetching...
    });
$(document).ready(function () {
    // On degree change, fetch courses
    $('#degreeSelect').change(function () {
        var degreeId = $(this).val(); // Get the selected degree ID
        if (degreeId) {
            $.ajax({
                url: '/StdDashboard/GetCoursesByDegree', // Endpoint to fetch courses
                type: 'POST',
                data: { programId: degreeId }, // Send selected degree ID
                success: function (data) {
                    $('#coursesTable').show(); // Show the courses table
                    $('#coursesBody').empty(); // Clear any existing rows
                    if (data && data.length > 0) {
                        // Loop through the courses and append to table
                        $.each(data, function (index, course) {
                            $('#coursesBody').append('<tr><td><input type="checkbox" class="courseCheckbox" value="' + course.CourseID + '" /></td><td>' + course.CourseName + '</td><td>' + course.CreditHours + '</td></tr>');
                        });
                        $('#submitCourses').show(); // Show submit button
                    } else {
                        $('#coursesBody').append('<tr><td colspan="3">No courses found for this degree.</td></tr>');
                    }
                },
                error: function () {
                    alert('Error fetching courses.');
                }
            });
        } else {
            $('#coursesTable').hide();
            $('#submitCourses').hide();
        }
    });
});


function RegisterCourses() {
    console.log("Submit button clicked");

    var selectedCourses = [];
    $('.courseCheckbox:checked').each(function () {
        selectedCourses.push($(this).val()); // Collect selected course IDs
    });

    var degreeId = $('#degreeSelect').val(); // Get the selected degree ID

    if (selectedCourses.length > 0 && degreeId) {
        // Make the AJAX request to submit the selected courses
        $.ajax({
            url: '/StdDashboard/SubmitSelectedCourses', // The endpoint in your controller
            type: 'POST',
            data: {
                degreeId: degreeId,
                selectedCourses: selectedCourses.join(',') // Send course IDs as a comma-separated string
            },
            success: function (response) {
                // Handle the success response from the server
                alert(response.message);
            },
            error: function () {
                // Handle errors
                alert('Error submitting courses.');
            }
        });
    } else {
        // Notify the user if degree or courses are not selected
        alert('Please select at least one course and a degree.');
    }
}// Trigger the function when the page is ready
$(document).ready(function () {
    LoadStudentCourses();
});
$(document).ready(function () {
    // Make AJAX call to retrieve StudentID from session
    $.ajax({
        url: '/StdDashboard/GetStudentID',
        type: "GET",
        dataType: "json",
        success: function (result) {
            if (result.Success) {
                // Store StudentID in the global variable
                studentId = result.StudentID;

                // Display the StudentID on the dashboard
                $('#studentIdDisplay').text(studentId);

                // Now that we have the student ID, load student courses
                LoadStudentCourses(); // Call without passing studentId
            } else {
                // Handle case where StudentID is not found
                alert(result.Message);
            }
        },
        error: function (errormessage) {
            // Handle AJAX errors
            console.error("Error retrieving Student ID:", errormessage.responseText);
        }
    });
});
function LoadStudentCourses() {
    if (!studentId) {
        console.error("Student ID is not available.");
        return;
    }

    $.ajax({
        url: '/StdDashboard/GetStudentCourses',
        type: 'GET',
        data: { studentId: studentId }, // Use global studentId
        success: function (response) {
            if (response.success) {
                var courseInfo = response.coursesRegistered;
                $('#studentCoursesBody').empty();

                courseInfo.forEach(function (course) {
                    $('#studentCoursesBody').append(`
                        <tr>
                            <td>${course.ProgramName}</td>
                            <td>${course.CourseName}</td>
                            <td>${course.CreditHours}</td>
                        </tr>
                    `);
                });

                $('#studentCoursesTable').show();
            } else {
                alert(response.message);
                $('#studentCoursesTable').hide();
            }
        },
        error: function () {
            alert('Error retrieving student courses.');
        }
    });
}
$(document).ready(function () {
    // AJAX call to get student information
    $.ajax({
        url: '/StdDashboard/GetStudentInfo', // URL to the controller method
        type: 'GET',
        success: function (data) {
            if (data.error) {
                alert(data.error); // Display error if student not found
            } else {
                // Populate fields with the data
                $('#studentId').val(data.Std_ID);
                $('#studentName').val(data.Std_Name);
                $('#batch').val(data.Batch);
                $('#semester').val(data.Semester);
            }
        },
        error: function () {
            alert("Failed to retrieve student information.");
        }
    });
});

