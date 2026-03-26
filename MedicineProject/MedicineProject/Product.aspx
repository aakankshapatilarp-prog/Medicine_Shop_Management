<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Product.aspx.cs" Inherits="MedicineProject.Product" %>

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
            width: 129px;
        }
    </style>
     <script src="ValidationLibrary.js"  type="text/javascript"></script>
    <script>
        function formValidation() {
             var txtnm=document.getElementById('txtnm');
             var txtrate=document.getElementById('txtrate');
             var txtstock=document.getElementById('txtstock');
             var txdes=document.getElementById('txtdes');
            
             var txtdate=document.getElementById('txtdate');
             var txtedate=document.getElementById('txtedate');
             var txtption=document.getElementById('txtption');

             if (notEmpty(txtnm, "Enter the Name") && isAlphabet(txtnm, "Enter only characters")) {
                 if (notEmpty(txtrate, "Enter The Rate") && isNumeric(txtrate, "Enter only Numbers")) {
                     if (notEmpty(txtstock, "Enter The Stock") && isNumeric(txtstock, "Enyter Only Number")) {
                         if (notEmpty(txtdes, "Enter the Description") && isAlphabet(txtdes, "Enter Only Alphabet")) {
                             if (notEmpty(txtdate, "Enter The date")) {
                                 if (notEmpty(txtedate, "Enter the Date")) {
                                     if (notEmpty(txtption, "Enter the Prescription ") && isAlphabet(txtption, "Enter only Alphabet")) {
                                         return true;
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
    
        <table class="style1">
            <tr>
                <td class="style2">
                    prod_id :-</td>
                <td>
                    <asp:TextBox ID="txtid" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="style2">
                    prod_Nm :-</td>
                <td>
                    <asp:TextBox ID="txtnm" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="style2">
                    cat_Name :-</td>
                <td>
                    <asp:DropDownList ID="txtcid" runat="server" Enabled="False" class="form-control w-25">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="style2">
                    comp_Name :-</td>
                <td>
                    <asp:DropDownList ID="txtcompid" runat="server" Enabled="False" class="form-control w-25">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="style2">
                    rate :-</td>
                <td>
                    <asp:TextBox ID="txtrate" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="style2">
                    stock :-</td>
                <td>
                    <asp:TextBox ID="txtstock" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="style2">
                    prod_des :-</td>
                <td>
                    <asp:TextBox ID="txtdes" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="style2">
                    prod_img :-</td>
                <td>
                    <asp:FileUpload ID="FileUpload1" runat="server" Enabled="False" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnupload" runat="server" Enabled="False" 
                        onclick="btnupload_Click" Text="Upload" class="btn btn-outline-dark"/>
                    <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Image ID="Image1" runat="server" Height="100px" />
                </td>
            </tr>
            <tr>
                <td class="style2">
                    man_date:-</td>
                <td>
                    <asp:TextBox ID="txtdate" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="style2">
                    exp_date :-</td>
                <td>
                    <asp:TextBox ID="txtedate" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="style2">
                    isPrescription :-</td>
                <td>
                    <asp:TextBox ID="txtption" runat="server" Enabled="False" class="form-control w-25"></asp:TextBox>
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
                    <asp:Button ID="btnNew" runat="server" onclick="btnNew_Click" Text="New" class="btn btn-outline-dark" />
&nbsp;&nbsp;
                    <asp:Button ID="btnSave" runat="server" Enabled="False" onclick="btnSave_Click" 
                         OnClientClick=" return formValidation()" Text="Save" class="btn btn-outline-dark" />
&nbsp;&nbsp;
                    <asp:Button ID="btnUpdate" runat="server" Enabled="False" Text="Update" class="btn btn-outline-dark"
                        onclick="btnUpdate_Click" />
&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnDelete" runat="server" Enabled="False" Text="Delete" class="btn btn-outline-dark"
                        onclick="btnDelete_Click" />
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
