<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Receipt1.aspx.cs" Inherits="MedicineProject.Search.Receipt1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" 
"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Payment Receipt</title>


    <style type="text/css">
        .style1 {
            width: 100%;
        }
        .style2 {
            width: 150px;
            font-weight: 600;
            color: #333;
        }

  
        .form-container {
            max-width: 750px;
            margin: auto;
          <%--  background:#BDE8F5 ;--%>
         background: linear-gradient(90deg, #BDE8F5, #AEE5D8, #5FB3B3);
      


            padding: 35px;
            border-radius: 12px;
            box-shadow: 0 12px 30px rgba(0,0,0,0.15);
        }

        .style1 tr td {
            padding: 10px;
            vertical-align: middle;
        }

        .form-control {
            border-radius: 8px;
            padding: 10px;
        }

        .btn-outline-dark {
            padding: 10px 35px;
            border-radius: 25px;
            font-weight: 600;
            transition: all 0.3s ease;
        }

        .btn-outline-dark:hover {
            background-color: #000;
            color: #fff;
        }
    </style>

    <script src="ValidationLibrary.js" type="text/javascript"></script>


    <script type="text/javascript">
        function formValidation() {

            var txtrdate = document.getElementById('txtrdate');
            var txtPA = document.getElementById('txtPA');
            var txtPM = document.getElementById('txtPM');

            if (notEmpty(txtrdate, "Enter the Date ")) {
                if (notEmpty(txtPA, "Enter the Pay Amount") && isNumeric(txtPA, "Enter only Numbers")) {
                    if (notEmpty(txtPM, "Enter the Payment Method")) {
                        return true;
                    }
                }
            }
            return false;
        }

        function togglePaymentFields() {

            var pm = document.getElementById('<%= txtPM.ClientID %>').value;

            var cardRow = document.getElementById('trCardNo');
            var cvvRow = document.getElementById('trCVV');
            var btn = document.getElementById('<%= btnSave.ClientID %>');

            // Hide card fields by default
            cardRow.style.display = "none";
            cvvRow.style.display = "none";

            if (pm === "Credit Card" || pm === "Debit Card") {
                cardRow.style.display = "";
                cvvRow.style.display = "";
                btn.value = "Pay Now";
            }
            else if (pm === "Cash") {
                btn.value = "Submit";
            }
            else {
                btn.value = "Pay Now";
            }
        }

    </script>

  <script type="text/javascript">

      function validatePayment() {

          var pm = document.getElementById('<%= txtPM.ClientID %>').value;
          var cardNo = document.getElementById('<%= txtCardNo.ClientID %>');
          var cvv = document.getElementById('<%= txtCVV.ClientID %>');

          // Credit / Debit Card selected asel tar validation
          if (pm === "Credit Card" || pm === "Debit Card") {

              if (cardNo.value.trim() === "") {
                  alert("Please Enter Card Number");
                  cardNo.focus();
                  return false;
              }

              if (cardNo.value.length != 16 || isNaN(cardNo.value)) {
                  alert("Card Number must be 16 digits");
                  cardNo.focus();
                  return false;
              }

              if (cvv.value.trim() === "") {
                  alert("Please Enter CVV");
                  cvv.focus();
                  return false;
              }

              if (cvv.value.length != 3 || isNaN(cvv.value)) {
                  alert("CVV must be 3 digits");
                  cvv.focus();
                  return false;
              }
          }

          return true; // submit allow
      }

</script>
    <link rel="stylesheet" type="text/css" href="../../medion/css/bootstrap.css" />
    <link href="../../medion/css/style.css" rel="stylesheet" />
    <link href="../../medion/css/responsive.css" rel="stylesheet" />
</head>

<body onload="togglePaymentFields()">



<header class="header_section">
    <div class="container-fluid">
        <nav class="navbar navbar-expand-lg custom_nav-container pt-3">

            <a class="navbar-brand" href="../../medion/index.html">
                <img src="../../medion/images/logo.png" alt="">
                <span>Medion</span>
            </a>

            <button class="navbar-toggler" type="button" data-toggle="collapse"
                data-target="#navbarSupportedContent">
                <span class="navbar-toggler-icon"></span>
            </button>

            <div class="collapse navbar-collapse" id="navbarSupportedContent">
                <ul class="navbar-nav ml-auto d-flex align-items-center">

                    <li class="nav-item active">
                        <a class="nav-link" href="../../medion/index.html">Home</a>
                    </li>

                    <li class="nav-item">
                        <a class="nav-link d-flex align-items-center" href="../AdminLogin.aspx">
                            <img src="../../medion/images/user.png" style="width:18px; margin-right:5px;">
                            AdminLogin
                        </a>
                    </li>

                    <li class="nav-item">
                        <a class="nav-link d-flex align-items-center" href="../UserLogin.aspx">
                            <img src="../../medion/images/user.png" style="width:18px; margin-right:5px;">
                            UserLogin
                        </a>
                    </li>

                </ul>
            </div>
        </nav>
    </div>
</header>

<br /><br />


<form id="form1" runat="server" >

    <div class="form-container">

        <h3 class="text-center mb-4">Payment Receipt</h3>

        <table class="style1">

            <tr>
                <td class="style2">Receipt ID</td>
                <td>
                    <asp:TextBox ID="txtid" runat="server" Enabled="false"
                        CssClass="form-control w-50" />
                </td>
            </tr>

            <tr>
                <td class="style2">Receipt Date</td>
                <td>
                    <asp:TextBox ID="txtrdate" runat="server" ReadOnly="true"
                        CssClass="form-control w-50" />
                </td>
            </tr>

            <tr>
                <td class="style2">Customer ID</td>
                <td>
                    <asp:TextBox ID="txtcid" runat="server" ReadOnly="true"
                        CssClass="form-control w-50" />
                </td>
            </tr>

            <tr>
                <td class="style2">Pay Amount</td>
                <td>
                    <asp:TextBox ID="txtPA" runat="server" ReadOnly="true"
                        CssClass="form-control w-50" />
                </td>
            </tr>

            <tr>
                <td class="style2">Payment Method</td>
                <td>
                    <asp:DropDownList ID="txtPM" runat="server"
                        CssClass="form-control w-50"   onchange="togglePaymentFields()"
                       >
                        <asp:ListItem>Cash On Delivery</asp:ListItem>
                        <asp:ListItem>Credit Card</asp:ListItem>
                        <asp:ListItem>Debit Card</asp:ListItem>
                        <asp:ListItem>UPI</asp:ListItem>
                       
                    </asp:DropDownList>
                </td>
            </tr>

            <tr id="trCardNo" style="display:none;">
                <td class="style2">Card Number</td>
                <td>
                    <asp:TextBox ID="txtCardNo" runat="server"
                        CssClass="form-control w-50" MaxLength="16" />
                </td>
            </tr>

            <tr id="trCVV" style="display:none;">
                <td class="style2">CVV</td>
                <td>
                    <asp:TextBox ID="txtCVV" runat="server"
                        CssClass="form-control w-25"
                        TextMode="Password" MaxLength="3"  />
                </td>
            </tr>

            <tr>
                <td></td>
                <td>
                <asp:Button ID="btnSave" runat="server"
    Text="Pay Now"
    CssClass="btn btn-outline-dark mt-4"
    OnClientClick="return validatePayment()"
    OnClick="btnSave_Click" />
                   
                </td>
            </tr>

        </table>
    </div>
</form>

<script src="../../medion/js/jquery-3.4.1.min.js"></script>
<script src="../../medion/js/bootstrap.js"></script>

</body>
</html>
