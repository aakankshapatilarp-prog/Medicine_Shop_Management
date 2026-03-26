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
    public partial class CustomerSignUp : System.Web.UI.Page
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
            openConn();
            txtid.Text = Convert.ToString(GetNewId());
            
        }
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(cust_id) from Customer";
            object x = cmd.ExecuteScalar();
            if (Convert.ToString(x) == "")
                return 1;
            else
                return Convert.ToInt32(x) + 1;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Insert into Customer values(@cust_id,@cust_Nm,@phone,@email,@address,@pincode,@cust_pass,@cust_balence)";
            cmd.Parameters.AddWithValue("@cust_id", txtid.Text);
            cmd.Parameters.AddWithValue("@cust_nm", txtnm.Text);
            cmd.Parameters.AddWithValue("@phone", txtphone.Text);
            cmd.Parameters.AddWithValue("@email", txtemail.Text);
            cmd.Parameters.AddWithValue("@address", txtaddress.Text);
            cmd.Parameters.AddWithValue("@pincode", txtpincode.Text);
            cmd.Parameters.AddWithValue("@cust_pass", txtpassw.Text);
            cmd.Parameters.AddWithValue("@cust_balence", txtbalence.Text);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox.Show("Register  Succesfully");
                Response.Redirect("UserLogin.aspx");
            }
               
            else
                MessageBox.Show("Record Not Inserted Succesfully");
        }
    }
}