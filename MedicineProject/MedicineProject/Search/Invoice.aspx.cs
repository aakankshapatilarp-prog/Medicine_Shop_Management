using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Collections;
namespace MedicineProject.Search
{
    public partial class Invoice : System.Web.UI.Page
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader dr;

        public void openConn()
        {
            cn = new SqlConnection();
            cn.ConnectionString = "Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True";
            cn.Open();
        }

        ArrayList nmlist = new ArrayList();
        ArrayList idlist = new ArrayList();
        ArrayList ratelist = new ArrayList();
        ArrayList qtylist = new ArrayList();
        ArrayList amt = new ArrayList();
        ArrayList totamt = new ArrayList();
        int rec_id,salesId, totgramt,gstamt;
        string cust_nm, phone, address,saledate;
      


        protected void Page_Load(object sender, EventArgs e)
        {
            openConn();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select salesMaster.salesId,salesMaster.salesDate,salesMaster.salesAmt,salesMaster.salesGSTAmt,salesMaster.salesGrandTot,Customer.cust_Nm,Customer.phone,Customer.address,Product.prod_Nm,Product.rate,salesDetails.prod_Qty,salesDetails.prod_Amt from salesDetails,Customer,Product,salesMaster where salesMaster.salesId=salesDetails.salesId and Customer.cust_id=salesMaster.cust_id and salesDetails.prod_id=Product.prod_id and salesMaster.salesId= "+ Session["salesid"];
            dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                salesId = Convert.ToInt32(dr[0]);
                saledate = Convert.ToString(dr[1]);
                amt.Add(dr[2]);
                gstamt = Convert.ToInt32(dr[3]);
                totgramt = Convert.ToInt32(dr[4]);
                cust_nm = Convert.ToString(dr[5]);
                phone = Convert.ToString(dr[6]);
                address = Convert.ToString(dr[7]);
                nmlist.Add(dr[8]);
                ratelist.Add(dr[9]);
                qtylist.Add(dr[10]);
                totamt.Add(dr[11]);

            }

            PlaceHolder1.Controls.Add(new LiteralControl(" <div class='invoice'>" +
     "<div class='glow'></div>" +

     "<h1>INVOICE</h1>" +

    "<div class='header-row'>" +                     
        "<div class='invoice-meta'>" +
            "<div class='invoice-no'>Invoice No: <strong>" + salesId + "</strong></div>" +
            "<div class='date'><strong>Date:</strong> " + saledate + " </div>" +
        "</div>" +

        "<div class='info-box'>" +
            "<strong>Billed To</strong><br>" +
            cust_nm + "<br>" +
            address + "<br>" +
            phone +
        "</div>" +
    "</div>" + 

     "<table>" +
         "<thead>" +
             "<tr>" +
                 "<th>Item</th>" +
                 "<th>Qty</th>" +
                 "<th>Price</th>" +
                 "<th>Amount</th>" +
             "</tr>" +
         "</thead>" ));
            for(int i=0;i<nmlist.Count;i++)
            {
            PlaceHolder1.Controls.Add(new LiteralControl(
                 "<tbody>" +
             "<tr>" +
                 "<td>"+nmlist[i]+"</td>" +
                 "<td>" + qtylist[i] + "</td>" +
                 "<td>" + ratelist[i] + "</td>" +
                 "<td>" + totamt[i] + "</td>" +
             "</tr>" ));
            }



decimal grand = Convert.ToDecimal(Session["grand"]);
decimal discount = grand * 0.10m;
decimal discountedGrand = grand - discount;
decimal roundedGrand = Math.Round(discountedGrand, 0);

PlaceHolder1.Controls.Add(new LiteralControl("<tr class='total-row'>" +
      "<td colspan='3'></td>" +
      " <td>SubTotal:" + Session["total"] + "</td>" +
   "</tr>" +
   "<tr class='total-row'>" +
      "<td colspan='3'></td>" +
      " <td>GST(5%):" + Session["gstamt"] + "</td>" +
   "</tr>" +
   "<tr class='total-row'>" +
      "<td colspan='3'></td>" +
      " <td>GrandTotal (10% discount):" + discountedGrand + "</td>" +
   "</tr>" +
"</tbody>" +
"</table>"+


     "<div class='footer'>" +
        
         "<p><strong>Note:</strong> Thank you for Your Purchase!!</p>" +
          "<p>  Your Medicine Will Be Shipped Within 1 Day.!</p>" +

          "   <p><a href='../UserLogin.aspx' class='btn-back'>Back</a>&nbsp;&nbsp;<button type='submit' class='btn-back' onclick='printInvoice()'>Print</button></p>" +
         
     "</div>" +
 "</div>"));

        }
    }
}