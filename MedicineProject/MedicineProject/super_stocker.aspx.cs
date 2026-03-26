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
    public partial class super_stocker : System.Web.UI.Page
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader dr;

        public void openConn()
        {
            cn = new SqlConnection();
            cn.ConnectionString = "Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True ";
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
            txtaddress.Enabled = true;
            txtcontact.Enabled = true;
            txtemail.Enabled = true;
            txtpass.Enabled = true;
            txtbalence.Enabled = true;
        }
        public void DisabledText()
        {
            txtid.Enabled = false;
            txtnm.Enabled =false;
            txtaddress.Enabled = false;
            txtcontact.Enabled =false;
            txtemail.Enabled = false;
            txtpass.Enabled =false;
            txtbalence.Enabled = false;
        }
        public void ClearText()
        {
            txtid.Text = "";
            txtnm.Text= "";
            txtaddress.Text = "";
            txtcontact.Text = "";
            txtemail.Text ="";
            txtpass.Text="";
            txtbalence.Text = "";
        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * From super_stocker order by stoc_id";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
        }
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(stoc_id) from super_stocker";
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
                openConn();
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandText = "Insert into super_stocker values(@stoc_id,@stoc_nm,@address,@contact,@email,@stoc_pass,@stoc_balence)";
                cmd.Parameters.AddWithValue("@stoc_id", txtid.Text);
                cmd.Parameters.AddWithValue("@stoc_nm", txtnm.Text);
                cmd.Parameters.AddWithValue("@address", txtaddress.Text);
                cmd.Parameters.AddWithValue("@contact", txtcontact.Text);
                cmd.Parameters.AddWithValue("@email", txtemail.Text);
                cmd.Parameters.AddWithValue("@stoc_pass", txtpass.Text);
                cmd.Parameters.AddWithValue("@stoc_balence", txtbalence.Text);
                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                    MessageBox.Show("Record Inserted Succesfully");
                else
                    MessageBox.Show("Record Not Inserted Succesfully");
            }
            else
                if (flag == 2)
                {
                    
                    cmd = new SqlCommand();
                    cmd.Connection = cn;
                    cmd.CommandText = "Update super_stocker set stoc_nm=@stoc_nm,address=@address,contact=@contact,email=@email,stoc_pass=@stoc_pass,stoc_balence=@stoc_balence where stoc_id=@stoc_id";
                    cmd.Parameters.AddWithValue("@stoc_id", txtid.Text);
                    cmd.Parameters.AddWithValue("@stoc_nm", txtnm.Text);
                    cmd.Parameters.AddWithValue("@address", txtaddress.Text);
                    cmd.Parameters.AddWithValue("@contact", txtcontact.Text);
                    cmd.Parameters.AddWithValue("@email", txtemail.Text);
                    cmd.Parameters.AddWithValue("@stoc_pass", txtpass.Text);
                    cmd.Parameters.AddWithValue("@stoc_balence", txtbalence.Text);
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            openConn();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Delete from super_stocker where stoc_id=@stoc_id";
            cmd.Parameters.AddWithValue("@stoc_id", txtid.Text);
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
            txtaddress.Text = GridView1.SelectedRow.Cells[3].Text;
            txtcontact.Text = GridView1.SelectedRow.Cells[4].Text;
            txtemail.Text = GridView1.SelectedRow.Cells[5].Text;
            txtpass.Text = GridView1.SelectedRow.Cells[6].Text;
            txtbalence.Text = GridView1.SelectedRow.Cells[7].Text;
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }
    }
}