<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SearchByCategory.aspx.cs" Inherits="MedicineProject.Search.SearchByCategory" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Search Products</title>

    <!-- Bootstrap -->
    <link rel="stylesheet"
          href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />

    <style>
        body { background:#f6f7fb; font-family:Segoe UI; }

        .all-products {
            text-align:center;
            font-size:50px;
            font-weight:800;
            margin:20px 0;
        }

        .container { max-width:1500px; }

        .product-grid {
            display:grid;
            grid-template-columns:repeat(4,1fr);
            gap:25px;
        }

        @media(max-width:1000px) {
            .product-grid { grid-template-columns:repeat(3,1fr); }
        }

        @media(max-width:700px) {
            .product-grid { grid-template-columns:repeat(2,1fr); }
        }

        @media(max-width:500px) {
            .product-grid { grid-template-columns:1fr; }
        }

        .product-card {
            padding:20px;
            border-radius:25px;
            background:linear-gradient(145deg,#f5f9ff,#e3edff);
            text-align:center;
            box-shadow:0 15px 35px rgba(0,0,0,.12);
            transition:.4s;
        }

        .product-card:hover { transform:translateY(-6px); }

        .product-card img {
            width:100%;
            height:180px;
            object-fit:contain;
        }

        .product-name {
            font-size:17px;
            font-weight:600;
            margin-top:10px;
        }

        .product-price {
            font-size:16px;
            font-weight:700;
            color:blue;
        }

        .product-card a {
            text-decoration:none;
            color:inherit;
        }
    </style>

    <script type="text/javascript">
        function searchProducts(val) {
            PageMethods.SearchProducts(val, onSuccess, onError);
        }

        function onSuccess(result) {
            document.getElementById('<%= pnlProducts.ClientID %>').innerHTML = result;
        }

        function onError(err) {
            console.log(err.get_message());
        }
    </script>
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
<form id="form1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />

    <h1 class="all-products">ALL PRODUCTS</h1>

    <div class="text-center mb-4">
        <asp:TextBox ID="txtSearch" runat="server"
            CssClass="form-control w-50 mx-auto"
            placeholder="Search by product or category"
            Style="border-radius:50px"
            onkeyup="searchProducts(this.value)">
        </asp:TextBox>
    </div>

    <!-- IMPORTANT: Panel instead of PlaceHolder -->
    <asp:Panel ID="pnlProducts" runat="server"></asp:Panel>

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