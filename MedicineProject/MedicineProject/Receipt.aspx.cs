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
    public partial class Receipt : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                SetDropdown();
            }
        }
        public void EnabledText()
        {

           
            txtrdate.Enabled = true;
            txtcid.Enabled = true;
            txtPA.Enabled = true;
            txtPM.Enabled = true;
        }
        public void DisabledText()
        {
            txtid.Enabled = false;
            txtrdate.Enabled = false;
            txtcid.Enabled =false;
            txtPA.Enabled = false;
            txtPM.Enabled = false;
        }
        public void ClearText()
        {
            txtid.Text = "";
            txtrdate.Text = "";
            
            txtPA.Text = "";
            txtPM.Text = "";
        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from Receipt order by rec_Id";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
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
        public void SetDropdown()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from Customer";
            dr = cmd.ExecuteReader();
            txtcid.DataSource = dr;
            txtcid.DataValueField = "cust_id";
            txtcid.DataTextField = "cust_Nm";
            txtcid.DataBind();
            dr.Close();
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            EnabledText();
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
                cmd.CommandText = "Insert into Receipt values(@rec_Id,@rec_date,@cust_id,@pay_Amount,@pay_method)";
                cmd.Parameters.AddWithValue("@rec_Id", txtid.Text);
                cmd.Parameters.AddWithValue("@rec_date", Convert.ToDateTime(txtrdate.Text));
                cmd.Parameters.AddWithValue("@cust_id", txtcid.SelectedValue);
                cmd.Parameters.AddWithValue("@pay_Amount", txtPA.Text);
                cmd.Parameters.AddWithValue("@pay_method",txtPM.Text);
     
                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                    MessageBox.Show("Record Inserted Succesfully");
                else
                    MessageBox.Show("Record Not Inserted Succesfully");
            }

                else
                   if(flag==2)
                   {
                openConn();
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandText = "Update Receipt set rec_date=@rec_date,cust_id=@cust_id,pay_Amount=@pay_Amount,pay_method=@pay_method where rec_Id=@rec_Id";
                cmd.Parameters.AddWithValue("@rec_Id", txtid.Text);
                cmd.Parameters.AddWithValue("@rec_date", Convert.ToDateTime(txtrdate.Text));
                cmd.Parameters.AddWithValue("@cust_id", txtcid.SelectedValue);
                cmd.Parameters.AddWithValue("@pay_Amount", txtPA.Text);
                cmd.Parameters.AddWithValue("@pay_method",txtPM.Text);
     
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
            EnabledText();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            openConn();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Delete from Receipt where rec_Id=@rec_Id";
            cmd.Parameters.AddWithValue("@rec_Id", txtid.Text);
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
            txtrdate.Text = GridView1.SelectedRow.Cells[2].Text;
            txtcid.SelectedValue = GridView1.SelectedRow.Cells[3].Text;
            txtPA.Text = GridView1.SelectedRow.Cells[4].Text;
            txtPM.Text = GridView1.SelectedRow.Cells[5].Text;

            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }

        }
    }
