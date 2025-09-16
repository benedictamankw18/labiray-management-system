<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Owen.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login | Victory International School</title>
    <style>
        :root {
            --primary-color: #1abc9c;       
            --primary-dark: #159c86;
            --dark-blue: #2a3f54;
            --error-red: #e74c3c;
        }
        
        body {
            margin: 0;
            font-family: 'Segoe UI', Arial, sans-serif;
            background-image: url('../../image/2.jpg');
            background-size: cover;
            background-repeat: no-repeat;
            background-position: center center;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        
        .login-container {
            background: #fff;
            padding: 2.5rem;
            border-radius: 16px;
            box-shadow: 0 8px 32px rgba(44, 62, 80, 0.2);
            width: 100%;
            max-width: 350px;
            text-align: center;
        }
        
        .login-title {
            margin-bottom: 1.5rem;
            color: var(--dark-blue);
            letter-spacing: 1px;
        }
        
        .form-group {
            margin-bottom: 1rem;
            text-align: left;
        }
        
        .form-control {
            width: 100%;
            padding: 0.7rem;
            border: 1px solid #ddd;
            border-radius: 6px;
            font-size: 1rem;
            transition: all 0.3s;
        }
        
        .form-control:focus {
            border-color: var(--primary-color);
            box-shadow: 0 0 0 3px rgba(26, 188, 156, 0.2);
            outline: none;
        }
        
        .btn-login {
            width: 100%;
            padding: 0.8rem;
            background: var(--primary-color);
            color: #fff;
            border: none;
            border-radius: 6px;
            font-size: 1.1rem;
            font-weight: bold;
            cursor: pointer;
            transition: background 0.3s;
        }
        
        .btn-login:hover {
            background: var(--primary-dark);
        }
        
        .show-password {
            display: flex;
            align-items: center;
            margin: 0.5rem 0;
            font-size: 0.9rem;
            color: #555;
        }
        
        .error-message {
            color: var(--error-red);
            margin-bottom: 1rem;
            font-size: 0.9rem;
        }
        
        .form-footer {
            margin-top: 1.2rem;
            display: flex;
            justify-content: space-between;
            font-size: 0.9rem;
        }
        
        .form-footer a {
            color: var(--primary-color);
            text-decoration: none;
            transition: color 0.3s;
        }
        
        .form-footer a:hover {
            text-decoration: underline;
        }
        
        @media (max-width: 500px) {
            .login-container {
                padding: 1.5rem;
            }
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div class="login-container">
        <img src="../../image/Twipass.png" alt="Victory International School Logo" style="width: 100px; margin-bottom: 15px;" />
            <h2 class="login-title">Login into your account</h2>
            
            <asp:Label ID="lblError" runat="server" CssClass="error-message"></asp:Label>
            
            <div class="form-group">

                        <label for="txtUsername">Username:</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="txtPassword">Password:</label>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                        <input type="checkbox" id="chkShowPassword" onclick="togglePassword()" />
                    <label for="chkShowPassword">Show Password</label>
                    </div>
                    <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" CssClass="btn btn-primary btn-block btn-login"/>
                </div>
            </div>
        </div>
    </form>
    <script type="text/javascript">
        function togglePassword() {
            var passwordField = document.getElementById('<%= txtPassword.ClientID %>');
            var checkbox = document.getElementById('chkShowPassword');
            passwordField.type = checkbox.checked ? 'text' : 'password';
        }
</script>
</body>
</html>
