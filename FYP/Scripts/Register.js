
$(document).ready(function () {
    let timeout;
    const inactivityLimit = 1 * 60 * 1000; // 20 minutes in milliseconds

    function resetTimer() {
        clearTimeout(timeout);
        timeout = setTimeout(logoutUser, inactivityLimit); // Set timeout to logout after inactivity limit
    }

    function logoutUser() {
        console.log('logoutUser function called'); 

        $.ajax({
            url: '/StdDashboard/LogoutUser', // The backend endpoint to log out the user
            type: 'POST',
            success: function () {
                window.location.href = '/Accounts/Login'; // Redirect to login page after logout
            },
            error: function () {
                console.error("Error logging out due to inactivity.");
            }
        });
    }

    // Reset the timer on any of these events
    $(document).on('mousemove keypress click scroll', resetTimer);

    // Initialize the timer when the page loads
    resetTimer();
});

function registerUser() {
    console.log('registerUser function called'); // Debug statement

    var user = {
        Email: $('#floatingEmail').val(),
        Password: $('#floatingPassword').val(),
        Role: $('#floatingRole').val() // Capture the selected role
    };
    console.log('User data:', user);

    // Make the AJAX call
    $.ajax({
        url: '/Accounts/RegisterUser', // Adjust the URL based on your server setup
        data: JSON.stringify(user),
        type: "POST",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
            if (result.Success) {
                window.location.href = '/Accounts/Login';
            } else {
                alert(result.Message);
            }
        },
        error: function (errormessage) {
            // Handle AJAX error
            alert("AJAX Error: " + errormessage.responseText);
        }
    });
}

function loginUser() {
    console.log('loginUser function called'); 
    var User = {
        Email: $('#floatingEmail').val(),
        Password: $('#floatingPassword').val()
    };

    console.log('User data:', User); // Verify data format

    // Make the AJAX call
    $.ajax({
        url: '/Accounts/Verify', // Adjust the URL based on your server setup
        data: JSON.stringify(User),
        type: "POST",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
            if (result.Success) {
                // Trim the role to remove any extra spaces
                const role = result.Role.trim();
                console.log('Login successful. Role:', role);

                // Determine redirection based on the role returned from the server
                if (role === "Admin") {
                    window.location.href = '/Accounts/Dashboard';
                } else if (role === "Student") {
                    window.location.href = '/StdDashboard/StdHome';
                } else if (role === "Teacher") {
                    window.location.href = '/Teacher/Dashboard';
                }
            } else {
                // Show an alert if login failed
                alert(result.Message);
            }
        },
        error: function (errormessage) {
            // Handle AJAX error
            alert("AJAX Error: " + errormessage.responseText);
        }
    });
}
