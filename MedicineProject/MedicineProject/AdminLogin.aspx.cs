using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MedicineProject
{
    public partial class AdminLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string Unm, pass;
            Unm = txtnm.Text;
            pass = txtpass.Text;
            if (Unm == "Admin" && pass == "123")
            {
                Response.Redirect("AdminDashboard.aspx");
            }
            else
            {
                txterror.Text = "UserName and password is not correct";
                txtnm.Text = "";
                txtpass.Text = "";
            }
        }
    }
}