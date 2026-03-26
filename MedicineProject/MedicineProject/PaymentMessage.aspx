<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="PaymentMessage.aspx.cs"
    Inherits="MedicineProject.PaymentMessage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Payment Successful</title>

    <!-- Bootstrap -->
    <link rel="stylesheet"
          href="https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/4.6.2/css/bootstrap.min.css" />

    <!-- Font Awesome -->
    <link rel="stylesheet"
          href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />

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
</head>

<body style="background:#f4f6f9;">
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
<form id="form1" runat="server">

    <div class="d-flex justify-content-center align-items-center"
         style="min-height:100vh;">

       <div class="card text-center shadow-lg border-0"
     style="width:600px; border-radius:18px;
     background: linear-gradient(135deg,#1e3c72,#2a5298);
     color:white;">

            <div class="card-body p-5">

                <!-- Icon -->
                <div class="mb-4">
                    <i class="fa fa-check-circle"
                       style="font-size:70px; color:#4cd964;"></i>
                </div>

                <!-- Text -->
                <h2 class="fw-bold">Payment Successful!</h2>

                <p class="mt-3" style="font-size:16px; opacity:0.9;">
                    Your payment has been completed successfully.
                </p>

                <!-- Button -->
                <a href="AdminLogin.aspx"
                   class="btn btn-success btn-lg mt-4 px-4"
                   style="border-radius:30px;">
                    Back
                </a>

            </div>
        </div>

    </div>

</form>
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
