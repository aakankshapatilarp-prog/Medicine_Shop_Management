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
    public partial class Customer : System.Web.UI.Page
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
        static int flag = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            openConn();
            SetGrid();
        }
        public void EnableText()
        {
           
            txtnm.Enabled = true;
            txtphone.Enabled = true;
            txtemail.Enabled = true;
            txtaddress.Enabled = true;
            txtpincode.Enabled = true;
            txtpassw.Enabled = true;
            txtbalence.Enabled = true;
        }
        public void DisabledText()
        {
            txtid.Enabled = false;
            txtnm.Enabled = false;
            txtphone.Enabled = false;
            txtemail.Enabled = false;
            txtaddress.Enabled = false;
            txtpincode.Enabled = false;
            txtpassw.Enabled = false;
            txtbalence.Enabled = false;
        
        }
        public void ClearText()
        {
            txtid.Text = "";
            txtnm.Text = "";
            txtphone.Text = "";
            txtemail.Text = "";
            txtaddress.Text = "";
            txtpincode.Text = "";
            txtpassw.Text = "";
            txtbalence.Text = "";
        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * From Customer";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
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
        protected void btnNew_Click(object sender, EventArgs e)
        {
            EnableText();
            btnSave.Enabled = true;
            btnNew.Enabled = false;
            flag = 1;
            txtid.Text = Convert.ToString(GetNewId());
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (flag == 1)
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
                    MessageBox.Show("Record Inserted Succesfully");
                else
                    MessageBox.Show("Record Not Inserted Succesfully");

            }
            else
                if (flag == 2)
                {
                    openConn();
                    cmd = new SqlCommand();
                    cmd.Connection = cn;
                    cmd.CommandText = "Update Customer set cust_nm=@cust_nm,phone=@phone,email=@email,address=@address,pincode=@pincode,cust_pass=@cust_pass,cust_balence=@cust_balence where cust_id=@cust_id";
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
                        MessageBox.Show("Record Updated Succesfully");
                    else
                        MessageBox.Show("Record Not Updated Succesfully");
                }
            SetGrid();
            ClearText();
            DisabledText();
            btnNew.Enabled = true;
            btnSave.Enabled = false;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            flag = 2;
            EnableText();
        }

        protected void tnDelete_Click(object sender, EventArgs e)
        {
            openConn();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Delete from Customer where cust_id=@cust_id";
            cmd.Parameters.AddWithValue("@cust_id", txtid.Text);

            int x = cmd.ExecuteNonQuery();
            if (x > 0)
                MessageBox.Show("Record Deleted Succesfully");
            else
                MessageBox.Show("Record Not Deleted Succesfully");

            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
            btnNew.Enabled = true;
            ClearText();
            SetGrid();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtid.Text = GridView1.SelectedRow.Cells[1].Text;
            txtnm.Text = GridView1.SelectedRow.Cells[2].Text;
            txtphone.Text = GridView1.SelectedRow.Cells[3].Text;
            txtemail.Text = GridView1.SelectedRow.Cells[4].Text;
            txtaddress.Text = GridView1.SelectedRow.Cells[5].Text;
            txtpincode.Text = GridView1.SelectedRow.Cells[6].Text;
            txtpassw.Text = GridView1.SelectedRow.Cells[7].Text;
            txtbalence.Text = GridView1.SelectedRow.Cells[8].Text;
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }
    }
}