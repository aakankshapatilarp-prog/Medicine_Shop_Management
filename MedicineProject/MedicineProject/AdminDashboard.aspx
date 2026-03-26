<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="MedicineProject.AdminDashboard" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            width: 100%;
            text-decoration:none;
        }
        .style2
        {
            width: 315px;
        }
        .style3
        {
            width: 290px;
        }
        .style4
        {
            width: 293px;
        }
        .style5
        {
            width: 315px;
            height: 26px;
        }
        .style6
        {
            width: 290px;
            height: 26px;
        }
        .style7
        {
            width: 293px;
            height: 26px;
        }
        .style8
        {
            height: 26px;
        }
    </style>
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

<h1 style='text-align:center'>Admin Dashboard</h1>
    <form id="form1" runat="server">
    <table  class="table table-bordered" style="text-align:center">
        <tr>
            <td class="style2">
                Manage</td>
            <td class="style3">
                List Report</td>
            <td class="style4">
                Dynamic Report</td>
            <td>
                Date Wise Report</td>
        </tr>
        <tr>
            <td class="style2">
                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/category.aspx">Category</asp:HyperLink>
            </td>
            <td class="style3">
                <asp:HyperLink ID="HyperLink12" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmcategorylist.aspx">Category List</asp:HyperLink>
            </td>
            <td class="style4">
                <asp:HyperLink ID="HyperLink13" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmcategorywiseproduct.aspx">Category Wise Product</asp:HyperLink>
            </td>
            <td>
                <asp:HyperLink ID="HyperLink34" runat="server" 
                    NavigateUrl="~/Reports/DateReport/frmdatewisereceipt.aspx">Date Wise Receipt</asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td class="style5">
                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/Company.aspx">Company</asp:HyperLink>
            </td>
            <td class="style6">
                <asp:HyperLink ID="HyperLink15" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmcompanylist.aspx">Company List</asp:HyperLink>
            </td>
            <td class="style7">
                <asp:HyperLink ID="HyperLink25" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmcompanywiseproductlist.aspx">Company Wise Product</asp:HyperLink>
            </td>
            <td class="style8">
                <asp:HyperLink ID="HyperLink35" runat="server" 
                    NavigateUrl="~/Reports/DateReport/frmdatewwisepayment.aspx">Date Wise Payment</asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td class="style5">
                
                <asp:HyperLink ID="HyperLink11" runat="server" 
                    NavigateUrl="~/super_stocker.aspx">Supplier</asp:HyperLink>
                
            </td>
            <td class="style6">
                <asp:HyperLink ID="HyperLink16" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmcustomerList1.aspx">Customer List</asp:HyperLink>
            </td>
            <td class="style7">
                <asp:HyperLink ID="HyperLink26" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmcustomerwisereceipt.aspx">Customer Wise Receipt </asp:HyperLink>
            </td>
            <td class="style8">
                <asp:HyperLink ID="HyperLink36" runat="server" 
                    NavigateUrl="~/Reports/DateReport/frmexpirydatewiseproduct.aspx">Expiry Date Wise Product</asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td class="style2">
                
                <asp:HyperLink ID="HyperLink10" runat="server" NavigateUrl="~/salesMaster.aspx">SalesMaster</asp:HyperLink>
                
            </td>
            <td class="style3">
                <asp:HyperLink ID="HyperLink17" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmpaymentlist.aspx">Payment List</asp:HyperLink>
            </td>
            <td class="style4">
                <asp:HyperLink ID="HyperLink27" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmcustomerwisesalesmaster.aspx">Customer Wise Sales Master</asp:HyperLink>
            </td>
            <td>
                <asp:HyperLink ID="HyperLink37" runat="server" 
                    NavigateUrl="~/Reports/DateReport/frmmandatewiseproduct.aspx">Man Date Wise Product</asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td class="style2">
                <asp:HyperLink ID="HyperLink5" runat="server" NavigateUrl="~/Product.aspx">Product</asp:HyperLink>
            </td>
            <td class="style3">
                <asp:HyperLink ID="HyperLink18" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmproductlist.aspx">Product List</asp:HyperLink>
            </td>
            <td class="style4">
                <asp:HyperLink ID="HyperLink28" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmproductwisepurchasedetails.aspx">Product Wise Purchase Details</asp:HyperLink>
            </td>
            <td>
                <asp:HyperLink ID="HyperLink39" runat="server" 
                    NavigateUrl="~/Reports/DateReport/frmsalesdatewisesalesmaster.aspx">Sales Date Wise Sales Master</asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td class="style2">
                <asp:HyperLink ID="HyperLink9" runat="server" NavigateUrl="~/salesDetails.aspx">SalesDetails</asp:HyperLink>
            </td>
            <td class="style3">
                <asp:HyperLink ID="HyperLink19" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmpurchasedetailslist.aspx">Purchase Details List</asp:HyperLink>
            </td>
            <td class="style4">
                <asp:HyperLink ID="HyperLink29" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmproductwisesalesdetails.aspx">Product Wise Sales Details</asp:HyperLink>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                <asp:HyperLink ID="HyperLink7" runat="server" 
                    NavigateUrl="~/PurchaseMaster1.aspx">PurchaseMaster</asp:HyperLink>
            </td>
            <td class="style3">
                <asp:HyperLink ID="HyperLink20" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmpurchasemasterlist.aspx">Purchase Master List</asp:HyperLink>
            </td>
            <td class="style4">
                <asp:HyperLink ID="HyperLink30" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmpurchasewisepurchasedetails.aspx">Purchase Master Wise Purchase Details</asp:HyperLink>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td class="style3">
                <asp:HyperLink ID="HyperLink21" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmReceiptList1.aspx">Receipt List</asp:HyperLink>
            </td>
            <td class="style4">
                <asp:HyperLink ID="HyperLink31" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmsalesmasterwisesalesdetails.aspx">Sales Master Wise Sales Details</asp:HyperLink>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td class="style3">
                <asp:HyperLink ID="HyperLink22" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmsalesdetaillist.aspx">Sales Details List</asp:HyperLink>
            </td>
            <td class="style4">
                <asp:HyperLink ID="HyperLink32" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmstockerwisepayment.aspx">Stocker Wise Payment </asp:HyperLink>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td class="style3">
                <asp:HyperLink ID="HyperLink23" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmsalesMasterList1.aspx">Sales Master List</asp:HyperLink>
            </td>
            <td class="style4">
                <asp:HyperLink ID="HyperLink33" runat="server" 
                    NavigateUrl="~/Reports/DynamicReport/frmstockerwisepurchasemaster.aspx"> Stocker Wise Purchase Master</asp:HyperLink>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td class="style3">
                <asp:HyperLink ID="HyperLink24" runat="server" 
                    NavigateUrl="~/Reports/ListReport/frmsuperstockerlist.aspx">Super Stocker List</asp:HyperLink>
            </td>
            <td class="style4">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td class="style3">
                &nbsp;</td>
            <td class="style4">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td class="style3">
                &nbsp;</td>
            <td class="style4">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
    <div>
    
    </div>
    </form>
    <p>
        &nbsp;</p>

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
