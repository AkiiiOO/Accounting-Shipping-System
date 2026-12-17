function login() 
{
    var username = document.getElementById("username").value;
    var password = document.getElementById("password").value;
    
    if (username == "" || password = "")
    {
        alert("Please enter your username and password.");
        return;
    }
    var xhr = new XMLHttpRequest();
    xhr.open("POST", "Login.aspx/ValidateLogin", true);

    xhr.setRequestHeader( "Content-Type", "application/json; charset=utf-8");

        xhr.onreadystatechange = function () {

            if (xhr.readyState == 4) 
            {
                if (xhr.status == 200) 
                {
                    var response = JSON.parse(xhr.responseText);

                    if (response.d == true) 
                    {
                        alert("Login successful!");
                    }
                    else 
                    {
                        alert("Invalid username or password.");
                    }
                }
                else 
                {
                    alert("Something went wrong. Please try again.");
                }
            }
        };

        xhr.send(JSON.stringify({
            username: username,
            password: password
        }));
        
}
