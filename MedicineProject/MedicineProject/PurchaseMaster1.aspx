<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="PurchaseMaster1.aspx.cs"
    Inherits="MedicineProject.PurchaseMaster1" %>

<!DOCTYPE html>
<html>
<head id="Head1" runat="server">
    <title>Purchase Entry</title>
    <link rel="stylesheet"
        href="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/css/bootstrap.min.css" />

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

<body>
<div >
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

<form id="form1" runat="server">
<div class="container mt-4">

<div class="card shadow p-4">
<h4 class="text-primary">Purchase Master</h4>

<div class="row">
    <div class="col-md-3">
        <label>Purchase ID</label>
        <asp:TextBox ID="txtpid" runat="server"
            CssClass="form-control" Enabled="false"/>
    </div>

    <div class="col-md-4">
        <label>Supplier</label>
        <asp:DropDownList ID="txtsid" runat="server"
            CssClass="form-control"/>
    </div>
</div>

<hr />

<h4 class="text-success">Purchase Details</h4>

<div class="row">
    <div class="col-md-3">
        <label>Product</label>
        <asp:DropDownList ID="ddlProduct" runat="server"
            CssClass="form-control"
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged"/>
    </div>

    <div class="col-md-2">
        <label>Rate</label>
        <asp:TextBox ID="txtRate" runat="server"
            CssClass="form-control" ReadOnly="true"/>
    </div>

    <div class="col-md-2">
        <label>Qty</label>
        <asp:TextBox ID="txtQty" runat="server"
            CssClass="form-control"
            AutoPostBack="true"
            OnTextChanged="txtQty_TextChanged"/>
    </div>

    <div class="col-md-2">
        <label>Amount</label>
        <asp:TextBox ID="txtProdAmt" runat="server"
            CssClass="form-control" ReadOnly="true"/>
    </div>

    <div class="col-md-3 d-flex align-items-end">
        <asp:Button ID="btnAdd" runat="server"
            Text="Add Product"
            CssClass="btn btn-success w-100"
            OnClick="btnAdd_Click"/>
    </div>
</div>

<br />

<asp:GridView ID="gvDetails" runat="server"
    AutoGenerateColumns="false"
    CssClass="table table-bordered">
    <Columns>
        <asp:BoundField DataField="prod_id" HeaderText="Prod ID"/>
        <asp:BoundField DataField="prod_name" HeaderText="Product"/>
        <asp:BoundField DataField="prod_Rate" HeaderText="Rate"/>
        <asp:BoundField DataField="prod_Qty" HeaderText="Qty"/>
        <asp:BoundField DataField="prod_Amt" HeaderText="Amount"/>
    </Columns>
</asp:GridView>

<hr />

<div class="row">
    <div class="col-md-3">
        <label>Purchase Amount</label>
        <asp:TextBox ID="txtpAmount" runat="server"
            CssClass="form-control" ReadOnly="true"/>
    </div>

    <div class="col-md-3">
        <label>GST (5%)</label>
        <asp:TextBox ID="txtamt" runat="server"
            CssClass="form-control" ReadOnly="true"/>
    </div>

    <div class="col-md-3">
        <label>Grand Total</label>
        <asp:TextBox ID="txtGT" runat="server"
            CssClass="form-control" ReadOnly="true"/>
    </div>
    <div class="col-md-3">
        <label>Discount(10%)</label>
        <asp:TextBox ID="txtDiscount" runat="server"
            CssClass="form-control" ReadOnly="true"/>
    </div>
    <div class="col-md-3">
        <label>NetTotal</label>
        <asp:TextBox ID="txtNetTotal" runat="server"
            CssClass="form-control" ReadOnly="true"/>
    </div>
</div>

<br />
<div class="text-right">
    <asp:Button ID="btnSave" runat="server"
        Text="Save Purchase"
        CssClass="btn btn-primary btn-lg"
        OnClick="btnSave_Click"/>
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