using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace MedicineProject.Search
{
    public partial class Receipt1 : System.Web.UI.Page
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


            txtrdate.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtcid.Text = Convert.ToString(Session["salesid"]);
            txtPA.Text = Convert.ToString(Session["grand"]);
            
        }
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(rec_Id) from Receipt";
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
            cmd.CommandText = "Insert into Receipt values(@rec_Id,@rec_date,@cust_id,@pay_Amount,@pay_method)";
            cmd.Parameters.AddWithValue("@rec_Id", txtid.Text);
            cmd.Parameters.AddWithValue("@rec_date", Convert.ToDateTime(txtrdate.Text));
            cmd.Parameters.AddWithValue("@cust_id", txtcid.Text);
            cmd.Parameters.AddWithValue("@pay_Amount", Convert.ToInt32(Math.Round(Convert.ToDecimal(txtPA.Text))));

            cmd.Parameters.AddWithValue("@pay_method", txtPM.Text);
            Response.Write("Button Clicked");
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox.Show("Payment  Succesfully");
                Response.Redirect("Invoice.aspx");
            }

            else
                MessageBox.Show("Payment Not  Succesfully");
        }
        
        }
    }
