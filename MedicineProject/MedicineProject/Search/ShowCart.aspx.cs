using System;
using System.Collections;
using System.Web.UI;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MedicineProject.Search
{
    public partial class ShowCart : System.Web.UI.Page
    {
       
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader dr;

     
        ArrayList nmlist = new ArrayList();
        ArrayList idlist = new ArrayList();
        ArrayList ratelist = new ArrayList();
        ArrayList qtylist = new ArrayList();
        ArrayList imglist = new ArrayList();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCart();
            }
            openConn();
        }

        public void openConn()
        {
            cn = new SqlConnection();
            cn.ConnectionString = "Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True";
            cn.Open();
        }

        private void LoadCart()
        {
           
            idlist = Session["idarray"] as ArrayList;
            nmlist = Session["nmarray"] as ArrayList;
            qtylist = Session["qtyarray"] as ArrayList;
            ratelist = Session["ratearray"] as ArrayList;
            imglist = Session["imgarray"] as ArrayList;

            if (idlist != null && idlist.Count > 0)
            {
               
                btnBack.Visible = true;
                btnCheckout.Visible = true;

                PlaceHolder1.Controls.Clear();

               
                PlaceHolder1.Controls.Add(new LiteralControl(
                    "<table style='width:95%; margin:auto; border-collapse:collapse; " +
                    "background:#0f172a; color:white; border-radius:12px; overflow:hidden;'>" +

                    "<tr style='background:linear-gradient(90deg,#2563eb,#1e40af); font-size:18px;text-align:center;'>" +
                    "<th style='padding:12px;'>#</th>" +
                    "<th style='padding:12px;'>Image</th>" +
                    "<th style='padding:12px;'>Item Name</th>" +
                    "<th style='padding:12px;'>Qty</th>" +
                    "<th style='padding:12px;'>Rate</th>" +
                    "<th style='padding:12px;'>Amount</th>" +
                    "<th style='padding:12px;'>Action</th>" +
                    "</tr>"
                ));

                float total = 0;

                for (int i = 0; i < idlist.Count; i++)
                {
                    int amt = Convert.ToInt32(qtylist[i]) * Convert.ToInt32(ratelist[i]);
                    total += amt;

                    PlaceHolder1.Controls.Add(new LiteralControl(
                        "<tr style='border-bottom:1px solid #334155; text-align:center;'>" +

                        "<td style='padding:12px;'>" + (i + 1) + "</td>" +

                        "<td style='padding:12px;'>" +
                        "<img src='../Uploads/" + imglist[i] + "' " +
                        "style='width:70px; height:90px; object-fit:contain; " +
                        "background:white; padding:6px; border-radius:8px;' />" +
                        "</td>" +

                        "<td style='padding:12px; font-weight:600;'>" + nmlist[i] + "</td>" +

                        "<td style='padding:12px;'>" + qtylist[i] + "</td>" +

                        "<td style='padding:12px;'>₹" + ratelist[i] + "</td>" +

                        "<td style='padding:12px; color:#22c55e; font-weight:bold;'>₹" + amt + "</td>" +

                        "<td style='padding:12px;'>" +
                        "<a href='CancelItem.aspx?ID=" + i + "' " +
                        "style='background:#dc2626; color:white; padding:6px 12px; " +
                        "border-radius:6px; text-decoration:none;'>Remove</a>" +
                        "</td>" +

                        "</tr>"
                    ));
                }

             
                float gst = total * 0.05f;
                float grand = total + gst;

                PlaceHolder1.Controls.Add(new LiteralControl(
                    "<tr style='background:#020617;'>" +
                    "<td colspan='5' align='right' style='padding:12px;'><b>GST (5%)</b></td>" +
                    "<td colspan='2' style='padding:12px; color:#38bdf8;'>₹" + gst + "</td>" +
                    "</tr>"
                ));

              
                PlaceHolder1.Controls.Add(new LiteralControl(
                    "<tr style='background:#020617; font-size:20px;'>" +
                    "<td colspan='5' align='right' style='padding:14px;'><b>Grand Total</b></td>" +
                    "<td colspan='2' style='padding:14px; color:#22c55e;'><b>₹" + grand + "</b></td>" +
                    "</tr>" +

                    "</table>"
                ));

                Session["total"] = total;
                Session["gstamt"] = gst;
                Session["grand"] = grand;
            }
            else
            {
               
                btnBack.Visible = false;
                btnCheckout.Visible = false;

              
                PlaceHolder1.Controls.Add(new LiteralControl(
     "<div style='display:flex; flex-direction:column; align-items:center; justify-content:center; margin-top:80px; font-family:Arial, sans-serif;'>" +

         "<div style='background:linear-gradient(135deg, #1e3a8a, #2563eb); color:white;width:500px; padding:25px 35px; border-radius:12px; text-align:center; box-shadow:0 5px 15px rgba(0,0,0,0.3); transition: transform 0.3s ease, box-shadow 0.3s ease;' " +
         "onmouseover=\"this.style.transform='scale(1.05)'; this.style.boxShadow='0 10px 25px rgba(0,0,0,0.5)';\" " +
         "onmouseout=\"this.style.transform='scale(1)'; this.style.boxShadow='0 5px 15px rgba(0,0,0,0.3)';\">" +

             "<div style='font-size:60px; margin-bottom:15px;'>🛒</div>" +
             "<h2 style='font-size:28px; margin-bottom:10px;'>Your Cart is Empty!</h2>" +
             "<p style='font-size:18px; color:#cbd5e1; margin-bottom:15px;'>Add some products to get started.</p>" +
             "<a href='SearchAll.aspx' style='display:inline-block; padding:10px 25px; background:#22c55e; color:white; font-weight:bold; text-decoration:none; border-radius:8px; transition:background 0.3s ease;' " +
             "onmouseover=\"this.style.background='#16a34a';\" onmouseout=\"this.style.background='#22c55e';\">Shop Now</a>" +

         "</div>" +

     "</div>"
 ));

            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("SearchAll.aspx");
        }

        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(salesId) from salesMaster";
            object x = cmd.ExecuteScalar();
            if (Convert.ToString(x) == "")
                return 1;
            else
                return Convert.ToInt32(x) + 1;
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            openConn();

            idlist = Session["idarray"] as ArrayList;
            qtylist = Session["qtyarray"] as ArrayList;
            ratelist = Session["ratearray"] as ArrayList;

            if (idlist == null || idlist.Count == 0)
            {
                MessageBox.Show("Your cart is empty!");
                return;
            }

            int salesid = GetNewId();
            Session["salesid"] = salesid;

            cmd = new SqlCommand(@"
    INSERT INTO salesMaster
    (salesId, salesDate, cust_id, salesAmt, salesGSTAmt, salesGrandTot)
    VALUES
    (@sid, @date, @cid, @amt, @gst, @grand)", cn);

            cmd.Parameters.AddWithValue("@sid", salesid);
            cmd.Parameters.AddWithValue("@date", DateTime.Now);
            cmd.Parameters.AddWithValue("@cid", Session["id"]);
            cmd.Parameters.AddWithValue("@amt", Session["total"]);
            cmd.Parameters.AddWithValue("@gst", Session["gstamt"]);
            cmd.Parameters.AddWithValue("@grand", Session["grand"]);

            int x = cmd.ExecuteNonQuery();
            MessageBox.Show("Order Placed Successfully");

            for (int i = 0; i < idlist.Count; i++)
            {
                int amt = Convert.ToInt32(ratelist[i]) * Convert.ToInt32(qtylist[i]);

                cmd = new SqlCommand(@"
        INSERT INTO salesDetails
        (salesDetId, salesId, prod_id, prod_rate, prod_Qty, prod_Amt)
        VALUES
        (@did, @sid, @pid, @rate, @qty, @amt)", cn);

                cmd.Parameters.AddWithValue("@did", i + 1);
                cmd.Parameters.AddWithValue("@sid", salesid);
                cmd.Parameters.AddWithValue("@pid", idlist[i]);
                cmd.Parameters.AddWithValue("@rate", ratelist[i]);
                cmd.Parameters.AddWithValue("@qty", qtylist[i]);
                cmd.Parameters.AddWithValue("@amt", amt);

                cmd.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand(
                    "UPDATE Product SET stock = stock - @qty WHERE prod_id = @pid", cn);
                cmd2.Parameters.AddWithValue("@qty", qtylist[i]);
                cmd2.Parameters.AddWithValue("@pid", idlist[i]);
                cmd2.ExecuteNonQuery();
            }

            Response.Redirect("Receipt1.aspx");
        }
    }
}
