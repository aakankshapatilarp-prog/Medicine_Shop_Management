<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Invoice.aspx.cs" Inherits="MedicineProject.Search.Invoice" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
<link href="https://fonts.googleapis.com/css2?family=Manrope:wght@300;400;500;600;700&display=swap" rel="stylesheet">

<!-- ASPX page -->

<style>
* {
    box-sizing: border-box;
}

body {
    margin: 0;
    min-height: 100vh;
    background: linear-gradient(135deg, #0f2027, #203a43, #2c5364);
    display: flex;
    align-items: center;
    justify-content: center;
    font-family: 'Manrope', sans-serif;
}

.invoice {
    width: 680px;
    padding: 40px 55px;
    border-radius: 22px;
    background: rgba(255, 255, 255, 0.12);
    backdrop-filter: blur(22px);
    -webkit-backdrop-filter: blur(22px);
    box-shadow:
        0 30px 60px rgba(0,0,0,0.35),
        inset 0 1px 0 rgba(255,255,255,0.25);
    transform: perspective(1200px) rotateX(2deg);
    color: #fff;
    position: relative;
    overflow: hidden;
}

.invoice::before {
    content: "";
    position: absolute;
    inset: 0;
    background: linear-gradient(
        120deg,
        rgba(255,255,255,0.18),
        rgba(255,255,255,0.02)
    );
    pointer-events: none;
}

h1 {
   margin: 6px 0 4px; 
    font-size: 52px;
    letter-spacing: 4px;
}
 .header-row {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            margin-bottom: 40px;
            gap: 30px;
        }


.invoice-no {
    margin-bottom: 10px;
    padding: 6px 14px;
    border-radius: 10px;
    background: rgba(255,255,255,0.18);
    font-size: 14px;
    letter-spacing: 0.5px;
    font-weight: 700;
    color: #5ee7df;
}

.date {
    opacity: 0.85;
    font-size: 14px;
}

/* Container for invoice no/date and billed to side-by-side */
.invoice-header-info {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    gap: 40px;
    margin-bottom: 40px;
}

.invoice-meta {
    min-width: 180px;
}

.billed-to {
    font-size: 14px;
    line-height: 1.6;
    max-width: 320px;
}

.billed-to strong {
    display: block;
    margin-bottom: 6px;
    font-weight: 600;
}

table {
    width: 100%;
    border-collapse: collapse;
    overflow: hidden;
    border-radius: 14px;
}

thead {
    background: rgba(255,255,255,0.18);
}

th, td {
    padding: 16px;
    font-size: 14px;
}

th {
    text-align: left;
    font-weight: 600;
    letter-spacing: 0.5px;
}

td {
    background: rgba(255,255,255,0.06);
    border-bottom: 1px solid rgba(255,255,255,0.08);
}

td:nth-child(2),
td:nth-child(3) {
    text-align: center;
}

td:last-child,
th:last-child {
    text-align: right;
}

.total-row td {
    font-size: 18px;
    font-weight: 700;
    background: rgba(255,255,255,0.18);
    border-bottom: none;
}

/* Totals block aligned right below the table */
.totals {
    margin-top: 20px;
    max-width: 320px;
    margin-left: auto;
    font-size: 15px;
}

.totals div {
    display: flex;
    justify-content: space-between;
    padding: 6px 0;
    font-weight: 600;
}

.totals .grandtotal {
    font-size: 18px;
    font-weight: 700;
}

.footer {
    margin-top: 34px;
    font-size: 14px;
    opacity: 0.9;
}

.footer strong {
    width: 160px;
    display: inline-block;
}

.glow {
    position: absolute;
    width: 260px;
    height: 260px;
    background: radial-gradient(circle, #5ee7df, transparent 60%);
    top: -100px;
    right: -100px;
    filter: blur(40px);
    opacity: 0.6;
}
        .btn-back {
    display: inline-block;
    padding: 10px 22px;
    background: #5ee7df;
    color: #0f2027;
    font-weight: 600;
    border-radius: 8px;
    text-decoration: none;
    transition: 0.3s;
    box-shadow: 0 5px 15px rgba(0,0,0,0.2);
}

.btn-back:hover {
    background: #34d9d2;
    transform: translateY(-2px);
    box-shadow: 0 8px 20px rgba(0,0,0,0.3);
}
</style>



<script>
    function printInvoice() {
        window.print();
    }
</script>


</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
    <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
    </form>
</body>
</html>
