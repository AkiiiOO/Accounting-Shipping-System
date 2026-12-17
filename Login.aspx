<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="new_project.Login" %>


<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Working title</title>
    <link href="Style/Loginstyle.css" rel="stylesheet" type="text/css"/>
</head>
<body>
    <form id="form1" runat="server">
    <div class="login-page">
        <div class="login-container">
            <div class="login-heading">
                <h1>Log In</h1>
            </div>
            
            <div class="login-form">
                
                <div class="form-group">
                    <label for="username">Username</label>
                    <input type="text" id="username" name="username" class="form-input" placeholder="Enter your username" />
                </div>
                <div class="form-group">
                    <label for="password">Password</label>
                    <input type="password" id="password" name="password" class="form-input" placeholder="Enter your password" />
                </div>
                
                <button type="submit" class="login-button" onclick="login()">Login</button>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
