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
    public partial class Company : System.Web.UI.Page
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
        }
        public void DisabledText()
        {
            txtid.Enabled = false;
            txtnm.Enabled = false;
        }
        public void ClearText()
        {
            txtid.Text = "";
            txtnm.Text = "";
        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * From Company order by comp_id";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
        }
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(comp_id) from Company";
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
                cmd.CommandText = "Insert into Company values(@comp_id,@comp_nm)";
                cmd.Parameters.AddWithValue("@comp_id", txtid.Text);
                cmd.Parameters.AddWithValue("@comp_nm", txtnm.Text);
                int x = cmd.ExecuteNonQuery();
                if (x>0)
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
                    cmd.CommandText = "Update Company set comp_nm=@comp_nm where comp_id=@comp_id";
                    cmd.Parameters.AddWithValue("@comp_id",txtid.Text);
                    cmd.Parameters.AddWithValue("@comp_nm", txtnm.Text);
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

        protected void btnDelate_Click(object sender, EventArgs e)
        {
            openConn();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Delete from Company where comp_id=@comp_id";
            cmd.Parameters.AddWithValue("@comp_id", txtid.Text);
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
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }

        protected void txtnm_TextChanged(object sender, EventArgs e)
        {

        }
    }
}