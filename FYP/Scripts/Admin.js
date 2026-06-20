$(document).ready(function () {
    // Check if we are on the eduDetails page
    if ($('#eduDetailsPage').length > 0) {
        loadStudentNames();  // Call the function to populate the dropdown only on eduDetails page
    }
});
function registerStudent() {
    console.log('registerStudent function called'); // Debug statement

    var student = {
        Std_Cnic: $('#Std_Cnic').val(),
        Std_Name: $('#Std_Name').val(),
        Std_Surname: $('#Std_Surname').val(),
        Std_Guardian: $('#Std_Guardian').val(),
        Std_Phone: $('#Std_Phone').val(),
        Std_Email: $('#Std_Email').val(),
        Std_Address: $('#Std_Address').val(),
        City: $('#City').val(),
        Std_DOB: $('#Std_DOB').val(),
        Gender: $('#Gender').val(),
        Degree: $('#Degree').val(),
        Batch: $('#Batch').val(),
        Semester: $('#Semester').val(),
        Std_Status: $('#Std_Status').val()  // Ensure this matches the form element's ID
    };

    $.ajax({
        url: '/Admin/RegisterStudent',  // Adjust to match your backend route if necessary
        data: JSON.stringify(student),
        type: "POST",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
            if (result.Success) {
                window.location.href = '/Admin/studentRegistration'; // Redirect on success
            } else {
                alert(result.Message);  // Display error message returned from server
            }
        },
        error: function (errormessage) {
            alert("AJAX Error: " + errormessage.responseText);  // Log AJAX error
        }
    });
}

function registerTeacher() {
    console.log('registerTeacher function called'); // Debug statement

    var teacher = {
        Teacher_Name: $('#Teacher_Name').val(),
        Teacher_Cnic: $('#Teacher_Cnic').val(),
        Teacher_Surname: $('#Teacher_Surname').val(),
        Teacher_Phone: $('#Teacher_Phone').val(),
        Teacher_Email: $('#Teacher_Email').val(),
        Teacher_Address: $('#Teacher_Address').val(),
        City: $('#City').val(),
        Gender: $('#Gender').val(),
        Teacher_Qualification: $('#Teacher_Qualification').val(),
        Teacher_Major: $('#Teacher_Major').val(),
        Hire_Date: $('#Hire_Date').val(),
        Experience: $('#Experience').val()
    };

    $.ajax({
        url: '/Admin/RegisterTeacher',  // Backend route for teacher registration
        data: JSON.stringify(teacher),
        type: "POST",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
            if (result.Success) {
                window.location.href = '/Admin/teacherRegistration';  // Redirect on success
            } else {
                alert(result.Message);  // Display error message returned from server
            }
        },
        error: function (errormessage) {
            alert("AJAX Error: " + errormessage.responseText);  // Log AJAX error
        }
    });
}
function addEduDetails() {
    console.log('registerEduDetails function called'); // Debug statement

    var eduDetails = {
        std_ID: $('#std_ID').val(),
        Qualification: $('#Qualification').val(),
        Group: $('#Group').val(),
        Year_ID: $('#Year_ID').val(),
        Institute: $('#Institute').val(),
        Percentage: $('#Percentage').val()
    };

    $.ajax({
        url: '/Admin/RegisterEduDetails',  // Backend route for educational details registration
        data: JSON.stringify(eduDetails),
        type: "POST",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
            if (result.Success) {
                window.location.href = '/Admin/eduDetails';  // Redirect on success
            } else {
                alert(result.Message);  // Display error message returned from server
            }
        },
        error: function (errormessage) {
            alert("AJAX Error: " + errormessage.responseText);  // Log AJAX error
        }
    });
}
//function GetStudent() {
//    console.log('GetStudent function called'); // Debug statement

//    var std_ID = $('#Std_ID').val();
//    console.log('Student ID:', Std_ID);  // Check what value is being sent

//        $.ajax({
//            url: '/Admin/GetStudentDetails',  // Backend route to get student details
//            data: JSON.stringify({ Std_ID: std_ID }),
//            type: "POST",
//            contentType: "application/json; charset=utf-8",
//            dataType: "json",
//            success: function (result) {
//                console.log('AJAX Result:', result); // Log the result for debugging
//                if (result.Success) {
//                    populateStudentTable(result.Data); // Pass the student data to the function
//                } else {
//                    alert(result.Message);
//                }
//            }

//        });
//    }

function GetStudent() {
    var std_ID = $('#Std_ID').val();

    if (!std_ID) {
        alert("Please enter a Student ID.");
        return; // Exit if no ID is provided
    }

    $.ajax({
        url: '/Admin/GetStudentDetails',
        data: JSON.stringify({ Std_ID: std_ID }),
        type: "POST",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
            console.log("AJAX result:", result); // Log the result

            // Check if the response indicates success and has data
            if (result.Success && Array.isArray(result.Data)) {
                // Clear existing rows in the table
                $('#studentDetails tbody').empty();

                // Iterate over the data array
                result.Data.forEach(function (GetDetails) {
                    var row = '<tr>' +
                        '<td>' + GetDetails.Std_ID + '</td>' +
                        '<td>' + GetDetails.Std_Cnic + '</td>' +
                        '<td>' + GetDetails.Std_Name + '</td>' +
                        '<td>' + GetDetails.Std_Surname + '</td>' +
                        '<td>' + GetDetails.Std_Guardian + '</td>' +
                        '<td>' + GetDetails.Std_Phone + '</td>' +
                        '<td>' + GetDetails.Std_Email + '</td>' +
                        '<td>' + GetDetails.Std_Address + '</td>' +
                        '<td>' + GetDetails.City + '</td>' +
                        '<td>' + GetDetails.Std_DOB + '</td>' +
                        '<td>' + GetDetails.Gender + '</td>' +
                        '<td>' + GetDetails.Degree + '</td>' +
                        '<td>' + GetDetails.Batch + '</td>' +
                        '<td>' + GetDetails.Semester + '</td>' +
                        '<td>' + GetDetails.Std_Status + '</td>' +
                        '</tr>';

                    // Append the new row to the table
                    $('#studentDetails tbody').append(row);
                });
            } else {
                // Optionally handle case where no data is found
                $('#studentDetails tbody').empty(); // Clear existing rows
                var noDataRow = '<tr><td colspan="15" class="text-center">No student data found.</td></tr>';
                $('#studentDetails tbody').append(noDataRow);
            }
        },
        error: function (errormessage) {
            alert("AJAX Error: " + errormessage.responseText);
        }
    });
}

function populateStudentTable(studentData) {
    $('#studentDetails tbody').empty();
   
    // Create a new row for the returned student data
   }

function loadStudentNames() {
    $.ajax({
        url: '/Admin/GetStudentList',  // URL to fetch the student list
        type: "GET",
        dataType: "json",
        success: function (data) {
            if (data && data.length > 0) {
                var dropdown = $('#std_ID'); // Get the dropdown element
                dropdown.empty(); // Clear existing options

                // Add a default option
                dropdown.append('<option value="">Select Student</option>');

                // Loop through the student list and add options to the dropdown
                $.each(data, function (index, student) {
                    dropdown.append('<option value="' + student.Std_ID + '">' + student.Std_Name + '</option>');
                });
            } else {
                alert("No students found.");
            }
        },
        error: function (err) {
            alert("Error fetching student list: " + err.responseText);
        }
    });
}
function loadPrograms() {
    $.ajax({
        url: '/Admin/GetProgramList',  // URL to fetch the program list
        type: "GET",
        dataType: "json",
        success: function (data) {
            if (data && data.length > 0) {
                var dropdown = $('#programId'); // Correct selector for the dropdown
                dropdown.empty(); // Clear existing options

                // Add a default option
                dropdown.append('<option value="">Select Program</option>');

                // Loop through the program list and add options to the dropdown
                $.each(data, function (index, program) {
                    dropdown.append('<option value="' + program.ProgramID + '">' + program.ProgramName + '</option>');
                });
            } else {
                alert("No programs found.");
            }
        },
        error: function (err) {
            alert("Error fetching program list: " + err.responseText);
        }
    });
}

    // admin.js
function uploadExcelFile() {

    var excelFileInput = document.getElementById('excelFile');
    if (excelFileInput.files.length === 0) {
        alert("Please select an Excel file to upload.");
        return; // Early return if no file is selected
    }

    var formData = new FormData();
    formData.append("excelFile", excelFileInput.files[0]);

    // Make an AJAX request to upload the file
    $.ajax({
        url: '/Admin/UploadExcelFile', // Adjust this to your controller and action name
        type: 'POST',
        data: formData,
        contentType: false,
        processData: false,
        success: function (response) {
            alert(response.Message); // Use the response message
            // Optionally, refresh the student details table here
        },
        error: function (xhr, status, error) {
            alert("Error: " + xhr.responseText);
        }
    });
}
$(document).ready(function () {
    // Add Program AJAX Request
    $('#addProgramBtn').click(function () {
        var programName = $('#programName').val();
        if (programName) {
            $.ajax({
                type: "POST",
                url: '/Admin/AddProgram',
                data: { programName: programName },
                success: function (response) {
                    $('#programResult').html('<div class="alert alert-success">Program added successfully!</div>');
                    $('#programId').append('<option value="' + response.programId + '">' + programName + '</option>');
                    $('#programName').val('');
                },
                error: function () {
                    $('#programResult').html('<div class="alert alert-danger">Error adding program.</div>');
                }
            });
        }
    });

    // Add Course AJAX Request
    // Add Course AJAX Request
    $('#addCourseBtn').click(function () {
        var courseName = $('#courseName').val();
        var programId = $('#programId').val();
        var creditHours = $('#creditHours').val();
        var feesPerCreditHour = $('#feesPerCreditHour').val();

        // Log values to console
        console.log("Course Name: ", courseName);
        console.log("Program ID: ", programId);
        console.log("Credit Hours: ", creditHours);
        console.log("Fees Per Credit Hour: ", feesPerCreditHour);

        if (courseName && programId && creditHours && feesPerCreditHour) {
            $.ajax({
                type: "POST",
                url: '/Admin/AddCourse',
                data: {
                    courseName: courseName,
                    programId: programId,
                    creditHours: creditHours,
                    feesPerCreditHour: feesPerCreditHour
                },
                success: function (response) {
                    $('#courseResult').html('<div class="alert alert-success">Course added successfully!</div>');
                    clearForm();
                },
                error: function (xhr) {
                    // Log the error response to the console
                    $('#courseResult').html('<div class="alert alert-danger">Error adding course: ' + xhr.responseText + '</div>');
                }
            });
        } else {
            console.warn("All fields are required.");
        }
    });
});
$(document).ready(function () {
    loadCoursesAndPrograms();
});

function loadCoursesAndPrograms() {
    $.ajax({
        url: '/Admin/GetCourseProgramList',  // Update with your actual URL for fetching data
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            if (data && data.length > 0) {
                var tableBody = $('#courseProgramTable tbody');
                tableBody.empty();  // Clear existing rows

                $.each(data, function (index, item) {
                    var row = '<tr>' +
                        '<td>' + item.CourseID + '</td>' +
                        '<td>' + item.CourseName + '</td>' +
                        '<td>' + item.ProgramName + '</td>' +
                        '<td>' + item.CreditHours + '</td>' +
                        '<td>' + item.FeesPerCreditHour + '</td>' +
                        '<td>' + item.TotalFees + '</td>' +
                        '</tr>';
                    tableBody.append(row);  // Append each row to the table body
                });
            } else {
                alert("No courses or programs found.");
            }
        },
        error: function (err) {
            console.error("Error fetching courses and programs data: ", err);
            alert("Failed to load data.");
        }
    });
}

function clearForm() {
    // Clear all input fields
    $('#courseName').val('');   // Clear Course Name input

    // Reset dropdowns to default (first option)
    $('#programId').val('');  // Reset Program dropdown
    $('#creditHours').val('');  // Reset Credit Hours dropdown
    $('#feesPerCreditHour').val('');  // Reset Fees dropdown
}
