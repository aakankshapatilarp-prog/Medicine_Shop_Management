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
    public partial class Payment1 : System.Web.UI.Page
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
            txtDate.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtsupid.Text = Convert.ToString(Session["stoc_id"]);
            txtpAmount.Text = Convert.ToString(Session["netamount"]);
        }
        
       
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(payId) from Payment";
            object x = cmd.ExecuteScalar();
            if (Convert.ToString(x) == "")
                return 1;
            else
                return Convert.ToInt32(x) + 1;
        }
       
       

       

        protected void btnNew_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Insert into Payment values(@payId,@pay_Date,@stoc_id,@pay_Amount,@pay_method)";
            cmd.Parameters.AddWithValue("@payId", txtid.Text);
            cmd.Parameters.AddWithValue("@pay_Date", Convert.ToDateTime(txtDate.Text));
            cmd.Parameters.AddWithValue("@stoc_id", txtsupid.Text);
            cmd.Parameters.AddWithValue("@pay_Amount", Convert.ToInt32(Math.Round(Convert.ToDouble(txtpAmount.Text))));
            cmd.Parameters.AddWithValue("@pay_method", ddlPaymentMethod.Text);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox.Show("Payment Succesfully");
                Response.Redirect("PaymentMessage.aspx");
            }
              
            else
                MessageBox.Show("Payment Not  Succesfully");


           

        }

            
        

       

        

       

    }
}
