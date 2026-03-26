<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserLogin.aspx.cs" Inherits="MedicineProject.UserLogin" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>User Login - Medion</title>

    <style>
      * {
        box-sizing: border-box;
        margin: 0;
        padding: 0;
      }

      body {
        font-family: 'Poppins', Arial, sans-serif;
        background: linear-gradient(135deg, #c3f0ff, #f0f8ff);
      }

      /* Navbar full width */
      .navbar {
        width: 100%;
        padding: 15px 50px;
        background: black;;
      }

      .navbar-brand {
        color: #fff;
        font-weight: 600;
        font-size: 24px;
      }

      .navbar-brand img {
        height: 40px;
        margin-right: 10px;
      }

      .navbar-nav .nav-link {
        color: #fff !important;
        margin-left: 15px;
        font-weight: 500;
      }

      .navbar-nav .nav-link:hover {
        color: #ffd60a !important;
      }

      /* Login section */
      .login-container {
        display: flex;
        max-width: 900px;
        margin: 80px auto;
        background: #fff;
        border-radius: 20px;
        overflow: hidden;
        box-shadow: 0 20px 40px rgba(0,0,0,0.15);
        height: 500px;
      }

      .login-form {
        flex: 1;
        padding: 50px 40px;
      }

      .login-form h2 {
        color: #0077b6;
        font-size: 28px;
        margin-bottom: 15px;
        font-weight: 600;
      }

      .login-form input, .login-form .form-control {
        width: 100%;
        padding: 14px 15px;
        margin: 12px 0;
        border-radius: 10px;
        border: 1px solid #ddd;
        outline: none;
        font-size: 14px;
        transition: 0.3s;
      }

      .login-form input:focus, .login-form .form-control:focus {
        border-color: #00b4d8;
        box-shadow: 0 0 5px rgba(0,180,216,0.3);
      }

      .login-form button, .login-form .btn {
        width: 100%;
        padding: 15px;
        margin-top: 20px;
        border: none;
        border-radius: 10px;
        background: #00b4d8;
        color: white;
        font-size: 16px;
        font-weight: 600;
        cursor: pointer;
        transition: 0.3s;
      }

      .login-form button:hover, .login-form .btn:hover {
        background: #0077b6;
      }

      .signup {
        display: block;
        text-align: center;
        margin-top: 15px;
        font-size: 13px;
        color: #555;
        text-decoration: none;
      }

      .signup a {
        color: #00b4d8;
      }

      .signup a:hover {
        color: #0077b6;
      }

      .login-visual {
        flex: 1;
        background: linear-gradient(135deg, #00b4d8, #90e0ef);
        display: flex;
        justify-content: center; 
        align-items: center;     
        overflow: hidden;        
      }

      .login-visual img {
        width: 100%;     
        height: 100%;    
        object-fit: cover; 
      }

      /* Responsive */
      @media(max-width: 768px) {
        .login-container {
          flex-direction: column;
          height: auto;
        }
        .login-visual {
          height: 200px;
        }
      }
    </style>

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
    <link rel="stylesheet" type="text/css" href="../../medion/css/bootstrap.css" />
    <link href="https://fonts.googleapis.com/css?family=Poppins:400,600,700|Roboto:400,700&display=swap" rel="stylesheet" />
</head>

<body>
    <!-- Navbar -->
    <header>
        <nav class="navbar navbar-expand-lg">
            <a class="navbar-brand" href="../../medion/index.html">
                <img src="../../medion/images/logo.png" alt="Logo" />
                Medion
            </a>

            <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#navbarSupportedContent">
                <span class="navbar-toggler-icon"></span>
            </button>

            <div class="collapse navbar-collapse" id="navbarSupportedContent">
                <ul class="navbar-nav ml-auto d-flex align-items-center">
                    <li class="nav-item active">
                        <a class="nav-link" href="../../medion/index.html">Home</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link d-flex align-items-center" href="AdminLogin.aspx">
                            <img src="./medion/images/user.png" alt="" style="width:18px; margin-right:5px;" />
                            AdminLogin
                        </a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link d-flex align-items-center" href="UserLogin.aspx">
                            <img src="./medion/images/user.png" alt="" style="width:18px; margin-right:5px;" />
                            UserLogin
                        </a>
                    </li>
                </ul>
            </div>
        </nav>
    </header>

    <!-- Login Container -->
    <div class="login-container">
        <div class="login-form">
            <h2>User Login!</h2>

            <form id="form1" runat="server">
                <asp:TextBox ID="txtemail" runat="server" CssClass="form-control" placeholder="Email" />
                <asp:TextBox ID="txtpass" runat="server" CssClass="form-control" placeholder="Password" TextMode="Password" />

                <asp:Button ID="Button1" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" />
                <asp:Label ID="txterror" runat="server" ForeColor="red" />
            </form>

            <p class="signup">Don't have an account? <a href="CustomerSignUp.aspx">Sign Up</a></p>
        </div>

        <div class="login-visual">
            <img src="Uploads/med1.jpg" alt="Medical Products" />
        </div>
    </div>

    <script type="text/javascript" src="../../medion/js/jquery-3.4.1.min.js"></script>
    <script type="text/javascript" src="../../medion/js/bootstrap.js"></script>
</body>
</html>
