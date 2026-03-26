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
    public partial class salesMaster : System.Web.UI.Page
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
            
            txtsdate.Enabled = true;
            txtcid.Enabled = true;
            txtSA.Enabled = true;
            txtSGTA.Enabled = true;
            txtSGT.Enabled = true;
        }
        public void DisabledText()
        {
            txtSid.Enabled = false;
            txtsdate.Enabled = false;
            txtcid.Enabled=false;
            txtSA.Enabled = false;
            txtSGTA.Enabled = false;
            txtSGT.Enabled = false;
        }
        public void ClearText()
        {
            txtSid.Text = "";
            txtsdate.Text = "";
           
            txtSA.Text = "";
            txtSGTA.Text = "";
            txtSGT.Text = "";
        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from salesMaster order by salesId";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
        }
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(salesId) from salesMaster";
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
            txtSid.Text = Convert.ToString(GetNewId());
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
             if (flag == 1)
            {
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandText = "Insert into salesMaster values(@salesId,@salesDate,@cust_id,@salesAmt,@salesGSTAmt,@salesGrandTot)";
                cmd.Parameters.AddWithValue("@salesId", txtSid.Text);
                cmd.Parameters.AddWithValue("@salesDate", txtsdate.Text);
                cmd.Parameters.AddWithValue("@cust_id", txtcid.SelectedValue);
                cmd.Parameters.AddWithValue("@salesAmt",txtSA.Text);
                cmd.Parameters.AddWithValue("@salesGSTAmt", txtSGTA.Text);
                cmd.Parameters.AddWithValue("@salesGrandTot",txtSGT.Text);
     
                int x = cmd.ExecuteNonQuery();
                if (x > 0)
                    MessageBox.Show("Record Inserted Succesfully");
                else
                    MessageBox.Show("Record Not Inserted Succesfully");
            }

                else
                   if(flag==2)
                   {
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandText = "Update salesMaster set salesId=@salesId,salesDate=@salesDate,cust_id=@cust_id,salesAmt=@salesAmt,salesGSTAmt=@salesGSTAmt,salesGrandTot=@salesGrandTot where salesId=@salesId";
                cmd.Parameters.AddWithValue("@salesId", txtSid.Text);
                cmd.Parameters.AddWithValue("@salesDate", txtsdate.Text);
                cmd.Parameters.AddWithValue("@cust_id", txtcid.SelectedValue);
                cmd.Parameters.AddWithValue("@salesAmt",txtSA.Text);
                cmd.Parameters.AddWithValue("@salesGSTAmt", txtSGTA.Text);
                cmd.Parameters.AddWithValue("@salesGrandTot",txtSGT.Text);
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
            cmd.CommandText = "Delete from salesMaster where salesId=@salesId";
            cmd.Parameters.AddWithValue("@salesId", txtSid.Text);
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
            txtSid.Text = GridView1.SelectedRow.Cells[1].Text;
            txtsdate.Text = GridView1.SelectedRow.Cells[2].Text;
            txtcid.SelectedValue = GridView1.SelectedRow.Cells[3].Text;
            txtSA.Text=GridView1.SelectedRow.Cells[4].Text;
            txtSGTA.Text = GridView1.SelectedRow.Cells[5].Text;
            txtSGT.Text = GridView1.SelectedRow.Cells[6].Text;
 
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }

        }
    }

