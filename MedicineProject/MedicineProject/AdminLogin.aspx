<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminLogin.aspx.cs" Inherits="MedicineProject.AdminLogin" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Admin Login</title>

    <!-- Font & Icons -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />

    <!-- Bootstrap -->
    <link rel="stylesheet" type="text/css" href="../../medion/css/bootstrap.css" />

    <!-- Your existing styles -->
    <link href="../../medion/css/style.css" rel="stylesheet" />
    <link href="../../medion/css/responsive.css" rel="stylesheet" />

    <style>
        body {
            font-family: 'Poppins', sans-serif;
            background: linear-gradient(135deg, #141e30, #243b55);
            min-height: 100vh;
        }

        .login-wrapper {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: calc(100vh - 140px);
        }

        .login-box {
            width: 420px;
            padding: 35px;
            border-radius: 14px;
            background: rgba(255,255,255,0.15);
            backdrop-filter: blur(15px);
            box-shadow: 0 20px 40px rgba(0,0,0,0.35);
        }

        .login-box h2 {
            text-align: center;
            color: #fff;
            margin-bottom: 30px;
            font-weight: 600;
        }

        .input-group-custom {
            display: flex;
            align-items: center;
            background: rgba(255,255,255,0.25);
            border-radius: 8px;
            margin-bottom: 18px;
            overflow: hidden;
        }

        .input-group-custom i {
            padding: 14px;
            color: #fff;
        }

        .input-group-custom input {
            background: transparent !important;
            border: none !important;
            outline: none !important;
            padding: 14px;
            width: 100%;
            color: #fff;
        }

        .login-btn {
            width: 100%;
            padding: 14px;
            border-radius: 8px;
            border: none;
            background: linear-gradient(135deg, #00c6ff, #0072ff);
            color: #fff;
            font-weight: 500;
            margin-top: 10px;
        }

        .login-btn:hover {
            box-shadow: 0 10px 25px rgba(0,114,255,0.5);
        }

        .error-text {
            display: block;
            text-align: center;
            margin-top: 12px;
            color: #ffb3b3;
        }
    </style>
</head>

<body>

<!-- ===== NAVBAR (UNCHANGED) ===== -->
<header class="header_section">
    <div class="container-fluid">
        <nav class="navbar navbar-expand-lg custom_nav-container pt-3">

            <a class="navbar-brand" href="../../medion/index.html">
                <img src="../../medion/images/logo.png" alt="" />
                <span>Medion</span>
            </a>

            <button class="navbar-toggler" type="button" data-toggle="collapse"
                data-target="#navbarSupportedContent">
                <span class="navbar-toggler-icon"></span>
            </button>

            <div class="collapse navbar-collapse" id="navbarSupportedContent">
                <ul class="navbar-nav ml-auto d-flex align-items-center">

                    <li class="nav-item active">
                        <a class="nav-link" href="../../medion/index.html">Home</a>
                    </li>

                    <li class="nav-item">
                        <a class="nav-link d-flex align-items-center" href="AdminLogin.aspx">
                            <img src="../../medion/images/user.png" style="width:18px;margin-right:5px;" />
                            AdminLogin
                        </a>
                    </li>

                    <li class="nav-item">
                        <a class="nav-link d-flex align-items-center" href="UserLogin.aspx">
                            <img src="../../medion/images/user.png" style="width:18px;margin-right:5px;" />
                            UserLogin
                        </a>
                    </li>

                </ul>
            </div>

        </nav>
    </div>
</header>
<!-- ===== NAVBAR END ===== -->

<form id="form1" runat="server">
    <div class="login-wrapper">

        <div class="login-box">
            <h2>Admin Login</h2>

            <div class="input-group-custom">
                <i class="fa-solid fa-user"></i>
                <asp:TextBox ID="txtnm" runat="server"
                    CssClass="form-control"
                    Placeholder="Admin Username">
                </asp:TextBox>
            </div>

            <div class="input-group-custom">
                <i class="fa-solid fa-lock"></i>
                <asp:TextBox ID="txtpass" runat="server"
                    CssClass="form-control"
                    TextMode="Password"
                    Placeholder="Admin Password">
                </asp:TextBox>
            </div>

            <asp:Button ID="btnLogin" runat="server"
                Text="Login"
                CssClass="login-btn"
                OnClick="btnLogin_Click" />

            <asp:Label ID="txterror" runat="server"
                CssClass="error-text">
            </asp:Label>

        </div>

    </div>
</form>

<!-- Scripts -->
<script src="../../medion/js/jquery-3.4.1.min.js"></script>
<script src="../../medion/js/bootstrap.js"></script>

</body>
</html>
