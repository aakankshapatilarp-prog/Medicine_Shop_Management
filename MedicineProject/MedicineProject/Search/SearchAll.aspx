<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SearchAll.aspx.cs" Inherits="MedicineProject.Search.SearchAll" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>





<style>
/* =======================
   GLOBAL STYLES
   ======================= */
body {
    background: #f6f7fb;
    font-family: 'Segoe UI', Tahoma, sans-serif;
    margin: 0;
    padding: 0;
}

/* =======================
   HEADER
   ======================= */
.all-products {
    text-align: center;
    font-family: 'Poppins', sans-serif;
    font-size: 60px;
    font-weight: 800;
    color: #000; /* black text */
  

    /* Glow + black shadow */
    text-shadow:
        2px 2px 4px rgba(0, 0, 0, 0.5),   
        0 0 10px rgba(106, 141, 255, 0.7), 
        0 0 20px rgba(79, 209, 255, 0.4),
        0 0 30px rgba(157, 107, 255, 0.3);

    /* Animated glow */
    animation: glowText 2s ease-in-out infinite alternate;
}

@keyframes glowText {
    0% {
        text-shadow:
            2px 2px 4px rgba(0, 0, 0, 0.5),
            0 0 10px rgba(106, 141, 255, 0.7),
            0 0 20px rgba(79, 209, 255, 0.4),
            0 0 30px rgba(157, 107, 255, 0.3);
    }
    100% {
        text-shadow:
            2px 2px 6px rgba(0, 0, 0, 0.6),
            0 0 20px rgba(106, 141, 255, 1),
            0 0 40px rgba(79, 209, 255, 0.6),
            0 0 60px rgba(157, 107, 255, 0.5);
    }
}

/* =======================
   CONTAINER & GRID
   ======================= */
.container {
    max-width: 1500px;
    margin: auto;
    padding: 30px 20px;
}

.product-grid {
    display: grid;
    grid-template-columns: repeat(4, 1fr);
    gap: 24px;
}

/* RESPONSIVE GRID */
@media (max-width: 1300px) {
    .product-grid { grid-template-columns: repeat(4, 1fr); }
}
@media (max-width: 1000px) {
    .product-grid { grid-template-columns: repeat(3, 1fr); }
}
@media (max-width: 700px) {
    .product-grid { grid-template-columns: repeat(2, 1fr); }
}
@media (max-width: 500px) {
    .product-grid { grid-template-columns: 1fr; }
}

/* =======================
   PRODUCT CARD
   ======================= */
.product-card {
    position: relative;
    padding: 24px;
    border-radius: 25px;
    background: linear-gradient(145deg, #f5f9ff, #e3edff);
    text-align: center;
    cursor: pointer;
    overflow: visible; /* allow hover transforms without blocking clicks */

    /* Depth & subtle glass effect */
    box-shadow:
        0 15px 35px rgba(0, 0, 0, 0.12),
        0 4px 10px rgba(0, 0, 0, 0.06),
        inset 0 1px 0 rgba(255, 255, 255, 0.7);

    transition: all 0.5s cubic-bezier(.25,.8,.25,1);
}

/* Gradient border glow */
.product-card::before {
    content: '';
    position: absolute;
    inset: 0;
    border-radius: 25px;
    padding: 2px;
    background: linear-gradient(120deg, #6a8dff, #9c6bff, #4fd1ff, #6affc1);
    -webkit-mask:
        linear-gradient(#fff 0 0) content-box,
        linear-gradient(#fff 0 0);
    -webkit-mask-composite: xor;
    mask-composite: exclude;
    pointer-events: none;
    opacity: 0.7;
}

/* Hover glow sweep */
.product-card::after {
    content: '';
    position: absolute;
    top: -100%;
    left: -50%;
    width: 200%;
    height: 300%;
    background: linear-gradient(60deg, transparent, rgba(255,255,255,0.25), transparent);
    transform: rotate(25deg);
    transition: all 0.6s ease;
    opacity: 0;
    pointer-events: none;
}

/* Hover effects */
.product-card:hover {
    transform: translateY(-10px) scale(1.04);
    box-shadow:
        0 25px 50px rgba(0, 0, 0, 1),
        0 10px 20px rgba(0, 0, 0, 0.08);
}

.product-card:hover::after {
    top: -10%;
    left: -10%;
    opacity: 1;
}

/* =======================
   IMAGE
   ======================= */
.product-card img {
    width: 100%;
    height: 190px;
    object-fit: contain;
    transition: transform 0.35s ease;
    pointer-events: none; /* allow clicks to pass to <a> */
}

.product-card:hover img {
    transform: scale(1.08);
}

/* =======================
   TEXT STYLES
   ======================= */
.product-name {
    font-size: 17px;
    font-weight: 600;
    color: #222;
    margin-top: 14px;
    line-height: 1.3;
}

.product-price {
    margin-top: 8px;
    font-size: 16px;
    font-weight: 700;
    color: blue;
}

/* =======================
   LINK STYLES
   ======================= */
.product-card a {
    display: block;
    width: 100%;
    height: 100%;
    position: relative;
    z-index: 2;
    color: inherit;
    text-decoration: none;
}

/* Optional heading styles inside cards */
.product-card h3 {
    font-family: 'Poppins', sans-serif;
    font-size: 1.4rem;
    font-weight: 600;
    color: #1a1a1a;
    margin-bottom: 8px;
}

.product-card p {
    font-family: 'Inter', sans-serif;
    font-size: 1rem;
    color: #555;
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
    <div>
   <h1 class="all-products">ALL PRODUCTS</h1>

        <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
    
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
