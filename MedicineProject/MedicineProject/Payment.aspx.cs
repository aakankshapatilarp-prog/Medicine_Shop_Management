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
    public partial class Payment : System.Web.UI.Page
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
            
            txtDate.Enabled = true;
            txtstocid.Enabled = true;
            txtpAmount.Enabled = true;
            txtpMethod.Enabled = true;
        }
        public void DisabledText()
        {
            txtid.Enabled = false;
            txtDate.Enabled = false;
            txtstocid.Enabled = false;
            txtpAmount.Enabled = false;
            txtpMethod.Enabled = false;
        }
        public void ClearText()
        {
            txtid.Text = "";
            txtDate.Text = "";
          
            txtpAmount.Text = "";
            txtpMethod.Text = "";
        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from Payment order by payId";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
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
        public void SetDropdown()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from super_stocker";
            dr = cmd.ExecuteReader();
            txtstocid.DataSource = dr;
            txtstocid.DataValueField = "stoc_id";
            txtstocid.DataTextField = "stoc_nm";
            txtstocid.DataBind();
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
                cmd.CommandText = "Insert into Payment values(@payId,@pay_Date,@stoc_id,@pay_Amount,@pay_method)";
                cmd.Parameters.AddWithValue("@payId", txtid.Text);
                cmd.Parameters.AddWithValue("@pay_Date", Convert.ToDateTime(txtDate.Text));
                cmd.Parameters.AddWithValue("@stoc_id", txtstocid.SelectedValue);
                cmd.Parameters.AddWithValue("@pay_Amount",txtpAmount.Text);
                cmd.Parameters.AddWithValue("@pay_method",txtpMethod.Text);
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
                cmd.CommandText = "Update  Payment set pay_Date=@pay_Date,stoc_id=@stoc_id,pay_Amount=@pay_Amount,pay_method=@pay_method where payId=@payId";
                cmd.Parameters.AddWithValue("@payId", txtid.Text);
                cmd.Parameters.AddWithValue("@pay_Date", Convert.ToDateTime(txtDate.Text));
                cmd.Parameters.AddWithValue("@stoc_id", txtstocid.SelectedValue);
                cmd.Parameters.AddWithValue("@pay_Amount",txtpAmount.Text);
                cmd.Parameters.AddWithValue("@pay_method",txtpMethod.Text);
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
            cmd.CommandText = "Delete from Payment where payId=@payId";
            cmd.Parameters.AddWithValue("@payId", txtid.Text);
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
            txtDate.Text = GridView1.SelectedRow.Cells[2].Text;
            txtstocid.SelectedValue = GridView1.SelectedRow.Cells[3].Text;
            txtpAmount.Text = GridView1.SelectedRow.Cells[4].Text;
            txtpMethod.Text = GridView1.SelectedRow.Cells[5].Text;
      
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }

        }
    }
