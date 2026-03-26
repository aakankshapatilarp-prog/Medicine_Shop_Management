<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PurchaseDetails.aspx.cs" Inherits="MedicineProject.PurchaseDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style2
        {
            width: 101px;
        }
    </style>
    <script src="ValidationLibrary.js" type="text/javascript"></script>
    <script>
        function formValidation() {
       
        var txtprate=document.getElementById('txtprate');
        var txtqty=document.getElementById('txtqty');
        var txtAmt=document.getElementById('txtAmt');

        if (notEmpty(txtprate, "Enter the Rate") && isNumeric(txtprate, "Enter only Numbers")) {
            if (notEmpty(txtqty, "Enter The Quntity") && isNumeric(txtqty, "Enter The Number")) {
                if (notEmpty(txtAmt, "Enter the Amount") && isNumeric(txtAmt, "Enter The Number")) {
                    {
                        return true;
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
    <form id="form1" runat="server">
    <div>
    
    </div>
    <table class="style1">
        <tr>
            <td class="style2">
                purDetld :-</td>
            <td>
                <asp:TextBox ID="txtDetld" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style2">
                pur_id :-</td>
            <td>
                <asp:DropDownList ID="txtid" runat="server" Enabled="False" class="form-control w-25">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="style2">
                prod_id :-</td>
            <td>
                <asp:DropDownList ID="txtpid" runat="server" Enabled="False" class="form-control w-25">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="style2">
                prod_Rate :-</td>
            <td>
                <asp:TextBox ID="txtprate" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style2">
                prod_Qty :-</td>
            <td>
                <asp:TextBox ID="txtqty" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style2">
                prod_Amt :-</td>
            <td>
                <asp:TextBox ID="txtAmt" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td>
                <asp:Button ID="btnNew" runat="server" onclick="btnNew_Click" Text="New" class="btn btn-outline-dark"/>
&nbsp;
                <asp:Button ID="btnSave" runat="server" Enabled="False" onclick="btnSave_Click" 
                  OnClientClick=" return formValidation()"  Text="Save" class="btn btn-outline-dark" />
&nbsp;
                <asp:Button ID="btnUpdate" runat="server" Enabled="False" class="btn btn-outline-dark" 
                    onclick="btnUpdate_Click" Text="Update" />
&nbsp;
                <asp:Button ID="btnDelete" runat="server" Enabled="False" class="btn btn-outline-dark"
                    onclick="btnDelete_Click" Text="Delete" />
            </td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td>
                <asp:GridView ID="GridView1" runat="server" AutoGenerateSelectButton="True" 
                    onselectedindexchanged="GridView1_SelectedIndexChanged" class="table table-bordered w-25">
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
    <div>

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
