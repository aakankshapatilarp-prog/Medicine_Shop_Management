using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace MedicineProject
{
    public partial class UserLogin : System.Web.UI.Page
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
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            openConn();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = " Select * from Customer where email=@email and cust_pass=@cust_pass";
            cmd.Parameters.AddWithValue("@email",txtemail.Text);
            cmd.Parameters.AddWithValue("@cust_pass", txtpass.Text);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                MessageBox.Show("Login Sucessful");
                Session["id"] = Convert.ToInt32(dr[0]);
                Response.Redirect("UserDashboard.aspx");
            }
            else
            {
                txterror.Text = "UserName and password is not correct";
                txtemail.Text = "";
                txtpass.Text = "";
            }
        }
    }
}