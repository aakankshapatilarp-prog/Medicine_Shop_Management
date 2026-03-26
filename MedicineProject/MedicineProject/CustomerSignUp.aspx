<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustomerSignUp.aspx.cs" Inherits="MedicineProject.CustomerSignUp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style2
        {
            width: 144px;
        }
    </style>
    <script src="ValidationLibrary.js" type="text/javascript"></script>
    <script>
        function formValidation() {
            var txtnm = document.getElementById('txtnm');
            var txtphone = document.getElementById('txtphone');
            var txtemail = document.getElementById('txtemail');
            var txtaddress = document.getElementById('txtaddress');
            var txtpincode = document.getElementById('txtpincode');
            var txtpassw = document.getElementById('txtpassw');
            var txtbalence = document.getElementById('txtbalence');

            if (notEmpty(txtnm, "Enter the Name") && isAlphabet(txtnm, "Enter only characters")) {
                if (notEmpty(txtphone, "Enter the Phone Number") && validmobile(txtphone, "Enter only Numbers")) {
                    if (notEmpty(txtemail, "Enter the Email") && emailValidator(txtemail, "Enter only valid email")) {
                        if (notEmpty(txtaddress, "Enter the Address") && isAlphanumeric(txtaddress, "Enter only Address")) {
                            if (notEmpty(txtpincode, "Enter the Pincode") && isNumeric(txtpincode, "Enter only Numbers") && validpincode(txtpincode)) {
                                if (notEmpty(txtpassw, "Enter the Password") && validPassword(txtpassw, "Enter only valid password")) {
                                    if (notEmpty(txtbalence, "Enter the Balence") && isNumeric(txtbalence, "Enter only current Balence")) {
                                        {
                                            return true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return false;
        }
    </script>

     <link rel="stylesheet" type="text/css"
    href="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.1.3/assets/owl.carousel.min.css" />

  <!-- font awesome style -->
  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">


  <!-- bootstrap core css -->
  <link rel="stylesheet" type="text/css" href="./medion/css/bootstrap.css" />

  <!-- fonts style -->
  <link href="https://fonts.googleapis.com/css?family=Poppins:400,600,700|Roboto:400,700&display=swap" rel="stylesheet">

  <!-- Custom styles for this template -->
  <link href="./medion/css/style.css" rel="stylesheet" />
  <!-- responsive style -->
  <link href="./medion/css/responsive.css" rel="stylesheet" />
  <style>
  
  body {
    background: linear-gradient(135deg, #e3f2fd, #f9fbff);
    font-family: 'Poppins', sans-serif;
}

.signup-wrapper {
    min-height: 85vh;
}

.signup-card {
    width: 530px;
    background: rgba(255, 255, 255, 0.95);
    border-radius: 20px;
    box-shadow: 0 20px 40px rgba(0,0,0,0.12);
    padding: 35px;
    animation: slideUp 0.6s ease;
}

@keyframes slideUp {
    from {
        opacity: 0;
        transform: translateY(30px);
    }
    to {
        opacity: 1;
        transform: translateY(0);
    }
}

.signup-title {
    font-weight: 700;
    color: #0d6efd;
    text-align: center;
    margin-bottom: 25px;
}

.input-group-text {
    background: #f1f5ff;
    border: none;
}

.form-control {
    border-radius: 12px;
    border: 1px solid #dee2e6;
}

.form-control:focus {
    border-color: #0d6efd;
    box-shadow: none;
}

.btn-register {
    border-radius: 30px;
    padding: 12px;
    font-size: 18px;
    background: linear-gradient(135deg, #0d6efd, #0a58ca);
    border: none;
    color: #fff;
}

.btn-register:hover {
    background: linear-gradient(135deg, #0a58ca, #084298);
}


  </style>
</head>
<body>

<div>

<!-- header section strats -->
  <header class="header_section">
  <div class="container-fluid">
    <nav class="navbar navbar-expand-lg custom_nav-container pt-3">

      <!-- Logo (LEFT) -->
      <a class="navbar-brand" href="./medion/index.html">
        <img src="./medion/images/logo.png" alt="">
        <span>Medion</span>
      </a>

      <!-- Toggle Button -->
      <button class="navbar-toggler" type="button" data-toggle="collapse"
        data-target="#navbarSupportedContent">
        <span class="navbar-toggler-icon"></span>
      </button>

      <!-- Navbar Content -->
      <div class="collapse navbar-collapse" id="navbarSupportedContent">

        <!-- RIGHT SIDE ITEMS -->
        <ul class="navbar-nav ml-auto d-flex align-items-center">

          <li class="nav-item active">
            <a class="nav-link" href="./medion/index.html">Home</a>
          </li>

          <li class="nav-item">
            <a class="nav-link d-flex align-items-center" href="AdminLogin.aspx">
              <img src="./medion/images/user.png" alt="" style="width:18px; margin-right:5px;">
              AdminLogin
            </a>
          </li>

          <li class="nav-item">
            <a class="nav-link d-flex align-items-center" href="UserLogin.aspx">
              <img src="./medion/images/user.png" alt="" style="width:18px; margin-right:5px;">
              UserLogin
            </a>
          </li>


        </ul>

      </div>
    </nav>
  </div>
</header>
    <!-- end header section -->

    <br /><br />

   <form id="form1" runat="server" class="signup-wrapper d-flex justify-content-center align-items-center">

    <div class="signup-card">

        <h3 class="signup-title">
            <i class="fa fa-user-plus"></i> Customer Registration
        </h3>

        <!-- Customer ID -->
        <div class="input-group mb-3">
            <span class="input-group-text"><i class="fa fa-id-card"></i></span>
            <asp:TextBox ID="txtid" runat="server" CssClass="form-control" Enabled="False"
                placeholder="Customer ID"></asp:TextBox>
        </div>

        <!-- Name -->
        <div class="input-group mb-3">
            <span class="input-group-text"><i class="fa fa-user"></i></span>
            <asp:TextBox ID="txtnm" runat="server" CssClass="form-control"
                placeholder="Full Name"></asp:TextBox>
        </div>

        <!-- Phone -->
        <div class="input-group mb-3">
            <span class="input-group-text"><i class="fa fa-phone"></i></span>
            <asp:TextBox ID="txtphone" runat="server" CssClass="form-control"
                placeholder="Phone Number"></asp:TextBox>
        </div>

        <!-- Email -->
        <div class="input-group mb-3">
            <span class="input-group-text"><i class="fa fa-envelope"></i></span>
            <asp:TextBox ID="txtemail" runat="server" CssClass="form-control"
                placeholder="Email Address"></asp:TextBox>
        </div>

        <!-- Address -->
        <div class="input-group mb-3">
            <span class="input-group-text"><i class="fa fa-map-marker"></i></span>
            <asp:TextBox ID="txtaddress" runat="server" CssClass="form-control"
                placeholder="Address"></asp:TextBox>
        </div>

        <!-- Pincode -->
        <div class="input-group mb-3">
            <span class="input-group-text"><i class="fa fa-location-arrow"></i></span>
            <asp:TextBox ID="txtpincode" runat="server" CssClass="form-control"
                placeholder="Pincode"></asp:TextBox>
        </div>

        <!-- Password -->
        <div class="input-group mb-3">
            <span class="input-group-text"><i class="fa fa-lock"></i></span>
            <asp:TextBox ID="txtpassw" runat="server" TextMode="Password"
                CssClass="form-control" placeholder="Password"></asp:TextBox>
        </div>

        <!-- Balance -->
        <div class="input-group mb-4">
            <span class="input-group-text"><i class="fa fa-inr"></i></span>
            <asp:TextBox ID="txtbalence" runat="server" CssClass="form-control"
                placeholder="Opening Balance"></asp:TextBox>
        </div>

        <!-- Button -->
        <asp:Button ID="btnSave" runat="server"
            Text="Register"
            CssClass="btn btn-register w-100"
            OnClick="btnSave_Click"
            OnClientClick="return formValidation();" />

    </div>
</form>

    </div>
    <script type="text/javascript" src="./medion/js/jquery-3.4.1.min.js"></script>
  <script type="text/javascript" src="./medion/js/bootstrap.js"></script>
  <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.2.1/owl.carousel.min.js">
  </script>
  <script type="text/javascript">
      $(".owl-carousel").owlCarousel({
          loop: true,
          margin: 10,
          nav: true,
          navText: [],
          autoplay: true,
          responsive: {
              0: {
                  items: 1
              },
              600: {
                  items: 2
              },
              1000: {
                  items: 4
              }
          }
      });
  </script>
  <script type="text/javascript">
      $(".owl-2").owlCarousel({
          loop: true,
          margin: 10,
          nav: true,
          navText: [],
          autoplay: true,

          responsive: {
              0: {
                  items: 1
              },
              600: {
                  items: 2
              },
              1000: {
                  items: 4
              }
          }
      });
  </script>

</body>
</html>
