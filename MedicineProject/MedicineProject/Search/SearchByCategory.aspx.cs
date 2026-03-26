using System;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.UI;

namespace MedicineProject.Search
{
    public partial class SearchByCategory : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAllProducts();
            }
        }

        public void LoadAllProducts()
        {
            using (SqlConnection cn = new SqlConnection(
                "Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True"))
            {
                cn.Open();

                string sql = @"SELECT prod_id, prod_Nm, rate, prod_img FROM Product";

                SqlCommand cmd = new SqlCommand(sql, cn);
                SqlDataReader dr = cmd.ExecuteReader();

                pnlProducts.Controls.Clear();
                pnlProducts.Controls.Add(new LiteralControl("<div class='container'><div class='product-grid'>"));

                while (dr.Read())
                {
                    pnlProducts.Controls.Add(new LiteralControl(string.Format(
                        @"<div class='product-card'>
                            <a href='SearchDetails.aspx?id={0}'>
                                <img src='../Uploads/{1}' alt='{2}' />
                                <div class='product-name'>{2}</div>
                                <div class='product-price'>₹{3}/-</div>
                            </a>
                          </div>",
                        dr["prod_id"], dr["prod_img"], dr["prod_Nm"], dr["rate"]
                    )));
                }

                pnlProducts.Controls.Add(new LiteralControl("</div></div>"));
            }
        }

        [WebMethod]
        public static string SearchProducts(string keyword)
        {
            string html = "<div class='container'><div class='product-grid'>";

            using (SqlConnection cn = new SqlConnection(
                "Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True"))
            {
                cn.Open();

                string sql = @"
                    SELECT p.prod_id, p.prod_Nm, p.rate, p.prod_img
                    FROM Product p
                    INNER JOIN category c ON p.cat_id = c.cat_id
                    WHERE p.prod_Nm LIKE @search OR c.cat_Nm LIKE @search";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@search", "%" + keyword + "%");

                SqlDataReader dr = cmd.ExecuteReader();

                bool found = false;

                while (dr.Read())
                {
                    found = true;
                    html += string.Format(
                        @"<div class='product-card'>
                            <a href='SearchDetails.aspx?id={0}'>
                                <img src='../Uploads/{1}' alt='{2}' />
                                <div class='product-name'>{2}</div>
                                <div class='product-price'>₹{3}/-</div>
                            </a>
                          </div>",
                        dr["prod_id"], dr["prod_img"], dr["prod_Nm"], dr["rate"]
                    );
                }

                if (!found)
                {
                    html += "<h4 style='text-align:center;width:100%'>No products found</h4>";
                }
            }

            html += "</div></div>";
            return html;
        }
    }
}