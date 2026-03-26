<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Payment1.aspx.cs" Inherits="MedicineProject.Payment1" %>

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
            width: 117px;
        }



    </style>

            <script type="text/javascript">
                function toggleCardFields() {
                    var method = document.getElementById('<%= ddlPaymentMethod.ClientID %>').value;

                    var cardDiv = document.getElementById('cardNumberDiv');
                    var cvvDiv = document.getElementById('cvvDiv');

                    if (method === "CreditCard" || method === "DebitCard") {
                        cardDiv.style.display = "block";
                        cvvDiv.style.display = "block";
                    } else {
                        cardDiv.style.display = "none";
                        cvvDiv.style.display = "none";
                    }
                }


                function validatePayment() {

                    var pm = document.getElementById('<%= ddlPaymentMethod.ClientID %>').value;
                    var cardNo = document.getElementById('<%= txtCardNumber.ClientID %>');
                    var cvv = document.getElementById('<%= txtCVV.ClientID %>');

                    if (pm === "CreditCard" || pm === "DebitCard") {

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

                    return true;
                }

                function formValidation() {

                    var method = document.getElementById('<%= ddlPaymentMethod.ClientID %>').value;

                    if (method === "") {
                        alert("Select Payment Method");
                        return false;
                    }

                    if (method === "CreditCard" || method === "DebitCard") {
                        var cardNo = document.getElementById('<%= txtCardNumber.ClientID %>');
                        var cvv = document.getElementById('<%= txtCVV.ClientID %>');

                        if (cardNo.value.length !== 16) {
                            alert("Enter valid 16-digit Card Number");
                            return false;
                        }

                        if (cvv.value.length !== 3) {
                            alert("Enter valid CVV");
                            return false;
                        }
                    }

                    return true;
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

 

    <form id="form1" runat="server">
<div class="container mt-5">
    <div class="row justify-content-center">
        <div class="col-md-6">

            <div class="card shadow-lg border-0 rounded-4">
                <div class="card-header bg-dark text-white text-center rounded-top-4">
                    <h4 class="mb-0">
                        <i class="fa fa-credit-card"></i> Payment Details
                    </h4>
                </div>

                <div class="card-body p-4">

                    <!-- Payment ID -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Payment ID</label>
                        <asp:TextBox ID="txtid" runat="server"
                            CssClass="form-control"
                            Enabled="False" />
                    </div>

                    <!-- Date -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Payment Date</label>
                        <asp:TextBox ID="txtDate" runat="server"
                            CssClass="form-control" ReadOnly
                            />
                    </div>

                    <!-- Supplier -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Supplier</label>
                        <asp:TextBox ID="txtsupid" runat="server"
                                CssClass="form-control" ReadOnly
                                />
                    </div>

                    <!-- Amount -->
                    <div class="mb-3">
                        <label class="form-label fw-bold">Payment Amount</label>
                        <div class="input-group">
                            <span class="input-group-text">₹</span>
                            <asp:TextBox ID="txtpAmount" runat="server"
                                CssClass="form-control" ReadOnly
                                placeholder="Enter Amount" />
                        </div>
                    </div>

<div class="mb-3">
    <label class="form-label fw-bold">Payment Method</label>
    <asp:DropDownList ID="ddlPaymentMethod" runat="server"  CssClass="form-control"
      
        onchange="toggleCardFields();">
        <asp:ListItem Text="-- Select Method --" Value=""></asp:ListItem>
        <asp:ListItem Text="Cash" Value="Cash"></asp:ListItem>
        <asp:ListItem Text="UPI" Value="UPI"></asp:ListItem>
        <asp:ListItem Text="Credit Card" Value="CreditCard"></asp:ListItem>
        <asp:ListItem Text="Debit Card" Value="DebitCard"></asp:ListItem>
    </asp:DropDownList>
</div>
<div class="mb-3" id="cardNumberDiv" style="display:none;">
    <label class="form-label fw-bold">Card Number</label>
    <asp:TextBox ID="txtCardNumber" runat="server"
        CssClass="form-control"
        MaxLength="16"
        placeholder="Enter 16-digit Card Number" />
</div>

<div class="mb-3" id="cvvDiv" style="display:none;">
    <label class="form-label fw-bold">CVV</label>
    <asp:TextBox ID="txtCVV" runat="server"
        CssClass="form-control"
        MaxLength="3"
        TextMode="Password"
        placeholder="CVV"  />
</div>


                    <!-- Button -->
                    <div class="d-grid">
                        <asp:Button ID="btnNew" runat="server"
                            Text="Pay Now"
                               OnClientClick="return validatePayment()"
                            CssClass="btn btn-dark btn-lg"
                          onclick="btnNew_Click" />




                   
                    </div>

                </div>

               
            </div>

        </div>
    </div>
</div>
</form>

    </div>

    <!-- Payment Success Card -->


    <script type="text/javascript">
        function toggleCardFields() {
            var method = document.getElementById('<%= ddlPaymentMethod.ClientID %>').value;

            var cardDiv = document.getElementById('cardNumberDiv');
            var cvvDiv = document.getElementById('cvvDiv');

            if (method === "CreditCard" || method === "DebitCard") {
                cardDiv.style.display = "block";
                cvvDiv.style.display = "block";
            } else {
                cardDiv.style.display = "none";
                cvvDiv.style.display = "none";
            }
        }
</script>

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
