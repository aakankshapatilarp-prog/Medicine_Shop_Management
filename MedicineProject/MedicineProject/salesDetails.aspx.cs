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
    public partial class salesDetails : System.Web.UI.Page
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
                SetDropdown2();
            }
        }
        public void EnabledText()
        {
            txtSid.Enabled = true;
            txtPid.Enabled = true;
            txtprate.Enabled = true;
            txtpqty.Enabled = true;
            txtPA.Enabled = true;
        }
        public void DisabledText()
        {
            txtDid.Enabled = false;
            txtSid.Enabled = false;
            txtPid.Enabled = false;
            txtprate.Enabled = false;
            txtpqty.Enabled = false;
            txtPA.Enabled = false;
        }
        public void ClearText()
        {
            txtDid.Text = "";
         
       
            txtprate.Text = "";
            txtpqty.Text = "";
            txtPA.Text = "";
        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from salesDetails order by salesDetId";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
        }
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(salesDetId) from salesDetails";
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
            cmd.CommandText = "Select * from salesMaster";
            dr = cmd.ExecuteReader();
            txtSid.DataSource = dr;
            txtSid.DataValueField = "salesId";
            txtSid.DataTextField = "salesId";
            txtSid.DataBind();
            dr.Close();
        }
        public void SetDropdown2()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from Product";
            dr = cmd.ExecuteReader();
            txtPid.DataSource = dr;
            txtPid.DataValueField = "prod_id";
            txtPid.DataTextField = "prod_Nm";
            txtPid.DataBind();
            dr.Close();
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            EnabledText();
            btnSave.Enabled = true;
            btnNew.Enabled = false;
            flag = 1;
            txtDid.Text = Convert.ToString(GetNewId());
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (flag == 1)
            {
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandText = "Insert into salesDetails values(@salesDetId,@salesId,@prod_id,@prod_Rate,@prod_Qty,@prod_Amt)";
                cmd.Parameters.AddWithValue("@salesDetId", txtDid.Text);
                cmd.Parameters.AddWithValue("@salesId", txtSid.SelectedValue);
                cmd.Parameters.AddWithValue("@prod_id", txtPid.SelectedValue);
                cmd.Parameters.AddWithValue("@prod_Rate",txtprate.Text);
                cmd.Parameters.AddWithValue("@prod_Qty", txtpqty.Text);
                cmd.Parameters.AddWithValue("@prod_Amt",txtPA.Text);
     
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
                cmd.CommandText = "Update salesDetails set salesId=@salesId,prod_id=@prod_id,prod_Rate=@prod_Rate,prod_Qty=@prod_Qty,prod_Amt=@prod_Amt where salesDetId=@salesDetId";
                cmd.Parameters.AddWithValue("@salesDetId", txtDid.Text);
                cmd.Parameters.AddWithValue("@salesId", txtSid.SelectedValue);
                cmd.Parameters.AddWithValue("@prod_id", txtPid.SelectedValue);
                cmd.Parameters.AddWithValue("@prod_Rate",txtprate.Text);
                cmd.Parameters.AddWithValue("@prod_Qty", txtpqty.Text);
                cmd.Parameters.AddWithValue("@prod_Amt",txtPA.Text);
     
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
            cmd.CommandText = "Delete from salesDetails where salesDetId=@salesDetId";
            cmd.Parameters.AddWithValue("@salesDetId", txtDid.Text);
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
            txtDid.Text = GridView1.SelectedRow.Cells[1].Text;
            txtSid.SelectedValue = GridView1.SelectedRow.Cells[2].Text;
            txtPid.SelectedValue = GridView1.SelectedRow.Cells[3].Text;
            txtprate.Text=GridView1.SelectedRow.Cells[4].Text;
            txtpqty.Text = GridView1.SelectedRow.Cells[5].Text;
            txtPA.Text = GridView1.SelectedRow.Cells[6].Text;
 
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }

       

        }
    }
