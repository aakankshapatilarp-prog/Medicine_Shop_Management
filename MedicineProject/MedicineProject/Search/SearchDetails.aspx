<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SearchDetails.aspx.cs" Inherits="MedicineProject.Search.SearchDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <style type="text/css">
         
        .style1
        {
            width: 100%;
        }
     

        .qty-btn {
            width:36px;
            height:36px;
            font-size:20px;
            font-weight:bold;
            border-radius:8px;
            border:none;
            background:#2563eb;
            color:white;
            cursor:pointer;
        }

        .add-cart-btn {
            padding:12px 26px;
            font-size:16px;
            border:none;
            border-radius:12px;
            background:blue;
            color:white;
            cursor:pointer;
        }

    </style>

    <link rel="stylesheet" type="text/css"
    href="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.1.3/assets/owl.carousel.min.css" />

  <!-- font awesome style -->
  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">


  <!-- bootstrap core css -->
  <link rel="stylesheet" type="text/css" href="../../medion/css/bootstrap.css" />

  <!-- fonts style -->
  <link href="https://fonts.googleapis.com/css?family=Poppins:400,600,700|Roboto:400,700&display=swap" rel="stylesheet">

  <!-- Custom styles for this template -->
  <link href="../../medion/css/style.css" rel="stylesheet" />
  <!-- responsive style -->
  <link href="../../medion/css/responsive.css" rel="stylesheet" />
 
</head>
<body>
<div>
    <!-- header section strats -->
  <header class="header_section">
  <div class="container-fluid">
    <nav class="navbar navbar-expand-lg custom_nav-container pt-3">

      <!-- Logo (LEFT) -->
      <a class="navbar-brand" href="../../medion/index.html">
        <img src="../../medion/images/logo.png" alt="">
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
            <a class="nav-link" href="../../medion/index.html">Home</a>
          </li>

         <li class="nav-item">
            <a class="nav-link d-flex align-items-center" href="../../AdminLogin.aspx">
              <img src="../../medion/images/user.png" alt="" style="width:18px; margin-right:5px;">
              AdminLogin
            </a>
          </li>

          <li class="nav-item">
            <a class="nav-link d-flex align-items-center" href="../../UserLogin.aspx">
              <img src="../../medion/images/user.png" alt="" style="width:18px; margin-right:5px;">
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
    <form id="form1" runat="server">

        <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>

        <!-- Quantity Section -->
        <div style="margin-left:650px; margin-top:30px;">

            <div style="display:flex; align-items:center; gap:12px;">
           

                <asp:Button ID="btnMinus" runat="server"
                    Text="−"
                    CssClass="qty-btn"
                    OnClick="btnMinus_Click" />

                <asp:TextBox ID="txtqty" runat="server"
                    Text="1"
                    Width="50"
                    Style="text-align:center; font-size:16px;" readonly />

                <asp:Button ID="btnPlus" runat="server"
                    Text="+"
                    CssClass="qty-btn"
                    OnClick="btnPlus_Click" />
                 
  <asp:Button ID="BtnAddtocart" runat="server"
                Text="Add To Cart"
                CssClass="add-cart-btn"
                OnClick="BtnAddtocart_Click" />

                    <asp:Label ID="lblMessage"
        runat="server"
        ForeColor="Red"
        Font-Bold="true"
        Font-Size="Medium">
    </asp:Label>
            </div>

            <br />

          

        </div>

    </form>

    <script type="text/javascript" src="../../medion/js/jquery-3.4.1.min.js"></script>
  <script type="text/javascript" src="../../medion/js/bootstrap.js"></script>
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
