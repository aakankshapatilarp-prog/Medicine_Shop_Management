




using System;
using System.Data.SqlClient;
using System.Collections;
using System.Web.UI;

namespace MedicineProject.Search
{
    public partial class SearchDetails : System.Web.UI.Page
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader dr;

        ArrayList nmlist = new ArrayList();
        ArrayList idlist = new ArrayList();
        ArrayList ratelist = new ArrayList();
        ArrayList qtylist = new ArrayList();
        ArrayList desclist = new ArrayList();

        static int stock;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtqty.Text = "1";

            }

             
            LoadProduct();
        }


        public void LoadProduct()
        {
            string prod_id = Request.QueryString["id"];

            cn = new SqlConnection(
                "Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True");
            cn.Open();

            cmd = new SqlCommand(
                @"SELECT p.*, c.cat_nm 
                  FROM Product p
                  INNER JOIN category c ON p.cat_id = c.cat_id
                  WHERE p.prod_id = @pid", cn);

            cmd.Parameters.AddWithValue("@pid", prod_id);
            dr = cmd.ExecuteReader();

            PlaceHolder1.Controls.Clear();

            PlaceHolder1.Controls.Add(new LiteralControl(
                "<div class='container' style='display:flex; flex-wrap:wrap; gap:40px; align-items:flex-start; margin:40px 0;margin-left:250px;'>"
            ));

            while (dr.Read())
            {
                stock = Convert.ToInt32(dr["stock"]);
             

               
                ViewState["stock"] = stock;

                PlaceHolder1.Controls.Add(new LiteralControl(
                    "<div style='flex:1 1 320px; max-width:360px; background:#262626; border-radius:24px;" +
                    "box-shadow:0 18px 40px rgba(0,0,0,0.14); overflow:hidden; border:1px solid #eef2ff;'>" +

                        "<div style=' padding:34px;'>" +
                            "<img src='../Uploads/" + dr["prod_img"] + "' " +
                            "style='width:100%; max-height:310px; object-fit:contain;' />" +
                        "</div>" +
                    "</div>"
                ));

                PlaceHolder1.Controls.Add(new LiteralControl(
                    "<div style='flex:2 1 380px; background:#262626; padding:36px; border-radius:28px;color:white;" +
                    "box-shadow:0 16px 40px rgba(0,0,0,0.15);'>" +

                        "<h1>" + dr["prod_nm"] + "</h1>" +
                        "<p>" + dr["prod_des"] + "</p>" +

                       "<div style='display:flex; flex-wrap:wrap; gap:18px; margin-bottom:26px;'>" +

         "<div style='background:#ffffff; padding:14px 18px; border-radius:14px; box-shadow:0 4px 14px rgba(0,0,0,0.08);color:black;'>" +
                                 "<b>Category:</b> " + dr["cat_nm"] +
                             "</div>" +

        

     "</div>" +

                        "<p style='font-size:26px;color:blue'><b>₹" + dr["rate"] + "</b></p>" +

                        "<p><b>Mandatory Date:</b> " + Convert.ToDateTime(dr["man_date"]).ToString("dd-MM-yyyy") + "</p>" +
                        "<p><b>Expiry Date:</b> " + Convert.ToDateTime(dr["exp_date"]).ToString("dd-MM-yyyy") + "</p>" +
                    "</div>"
                ));
            }

            PlaceHolder1.Controls.Add(new LiteralControl("</div>"));

            dr.Close();
            cn.Close();
        }


        protected void btnPlus_Click(object sender, EventArgs e)
        {
            int q = Convert.ToInt32(txtqty.Text);

            if (q < stock)
            {
                q++;
                txtqty.Text = q.ToString();

            }
            else
            {

                stock = Convert.ToInt32(ViewState["stock"]);
                lblMessage.Text = "Only " + stock + " items are available in stock.";
            }
        }


       


        protected void btnMinus_Click(object sender, EventArgs e)
        {
            int q = Convert.ToInt32(txtqty.Text);

            if (q > 1)
            {
                q--;
                txtqty.Text = q.ToString();
            }
        }


        protected void BtnAddtocart_Click(object sender, EventArgs e)
        {
            int enteredQty;

            if (int.TryParse(txtqty.Text, out enteredQty))
            {
                // Add product details to session lists
                ArrayList idlist = Session["idarray"] as ArrayList ?? new ArrayList();
                ArrayList nmlist = Session["nmarray"] as ArrayList ?? new ArrayList();
                ArrayList catlist = Session["catarray"] as ArrayList ?? new ArrayList();
                ArrayList desclist = Session["descarray"] as ArrayList ?? new ArrayList();
                ArrayList imglist = Session["imgarray"] as ArrayList ?? new ArrayList();
                ArrayList qtylist = Session["qtyarray"] as ArrayList ?? new ArrayList();
                ArrayList ratelist = Session["ratearray"] as ArrayList ?? new ArrayList();

                string prod_id = Request.QueryString["id"];

                // Load product details from database
                using (SqlConnection cn = new SqlConnection("Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True"))
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT p.*, c.cat_nm 
                  FROM Product p
                  INNER JOIN category c ON p.cat_id = c.cat_id
                  WHERE p.prod_id=@pid", cn))
                    {
                        cmd.Parameters.AddWithValue("@pid", prod_id);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                idlist.Add(dr["prod_id"].ToString());
                                nmlist.Add(dr["prod_nm"].ToString());
                                catlist.Add(dr["cat_nm"].ToString());
                                desclist.Add(dr["prod_des"].ToString());
                                imglist.Add(dr["prod_img"].ToString());
                                qtylist.Add(enteredQty);
                                ratelist.Add(Convert.ToInt32(dr["rate"]));
                            }
                        }
                    }
                }

                // Save lists to session
                Session["idarray"] = idlist;
                Session["nmarray"] = nmlist;
                Session["catarray"] = catlist;
                Session["descarray"] = desclist;
                Session["imgarray"] = imglist;
                Session["qtyarray"] = qtylist;
                Session["ratearray"] = ratelist;

                Response.Redirect("~/Search/ShowCart.aspx");
            }
        }

    }
}



