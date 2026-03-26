using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
namespace MedicineProject.Search
{
    public partial class SearchAll : System.Web.UI.Page
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader dr;
        public void openconn()
        {
            cn = new SqlConnection();
            cn.ConnectionString = "Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True";
            cn.Open();
        }

       protected void Page_Load(object sender, EventArgs e)
{
    openconn();

    cmd = new SqlCommand(
        "SELECT prod_id, prod_Nm, rate, prod_img FROM Product",
        cn
    );

    dr = cmd.ExecuteReader();

    
    PlaceHolder1.Controls.Add(
        new LiteralControl("<div class='container'><div class='product-grid'>")
    );
    int id;
    while (dr.Read())
    {
        id = Convert.ToInt32(dr[0]);
        Session["prodid"] = id;
        PlaceHolder1.Controls.Add(new LiteralControl(
            string.Format(
                "<div class='product-card'>" +
                "  <a href='SearchDetails.aspx?id={0}'>" +
                "    <img src='../Uploads/{1}' alt='{2}' />" +
                "    <div class='product-name'>{2}</div>" +
                "    <div class='product-price'>₹{3}/-</div>" +
                "  </a>" +
                "</div>",
                dr["prod_id"],
                dr["prod_img"],
                dr["prod_Nm"],
                dr["rate"]
            )
        ));
    }

  
    PlaceHolder1.Controls.Add(new LiteralControl("</div></div>"));

    dr.Close();
    cn.Close();
}



           

           
    }
}