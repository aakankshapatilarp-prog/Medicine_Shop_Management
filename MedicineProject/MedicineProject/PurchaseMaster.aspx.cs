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
    public partial class PurchaseMaster : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                SetDropdown();
           }
        }
        public void EnabledText()
        {

            
            txtsid.Enabled = true;
            txtpAmount.Enabled = true;
            txtamt.Enabled = true;
            txtGT.Enabled = true;
        }
        public void DisabledText()
        {
            txtpid.Enabled = false;
            txtsid.Enabled = false;
            txtpAmount.Enabled = false;
            txtamt.Enabled = false;
            txtGT.Enabled = false;
        }
        public void ClearText()
        {
            txtpid.Text = "";
        
            txtpAmount.Text = "";
            txtamt.Text = "";
            txtGT.Text = "";
        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from  PurchaseMaster order by pur_id";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
        }
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(pur_id) from PurchaseMaster";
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
            txtsid.DataSource = dr;
            txtsid.DataValueField = "stoc_id";
            txtsid.DataTextField = "stoc_nm";
            txtsid.DataBind();
            dr.Close();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            EnabledText();
            btnSave.Enabled = true;
            btnNew.Enabled = false;
            flag = 1;
            txtpid.Text = Convert.ToString(GetNewId());
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (flag == 1)
            {
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandText = "Insert into PurchaseMaster values(@pur_id,@stoc_id,@pur_Amount,@purGSTAmt,@purGrandTot)";
                cmd.Parameters.AddWithValue("@pur_id", txtpid.Text);
                cmd.Parameters.AddWithValue("@stoc_id", txtsid.SelectedValue);
                cmd.Parameters.AddWithValue("@pur_Amount", txtpAmount.Text);
                cmd.Parameters.AddWithValue("@purGSTAmt", txtamt.Text);
                cmd.Parameters.AddWithValue("@purGrandTot", txtGT.Text);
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
                    cmd.CommandText = "Update PurchaseMaster set stoc_id=@stoc_id,pur_Amount=@pur_Amount,purGSTAmt=@purGSTAmt,purGrandTot=@purGrandTot where pur_id=@pur_id";
                    cmd.Parameters.AddWithValue("@pur_id", txtpid.Text);
                    cmd.Parameters.AddWithValue("@stoc_id", txtsid.SelectedValue);
                    cmd.Parameters.AddWithValue("@pur_Amount", txtpAmount.Text);
                    cmd.Parameters.AddWithValue("@purGSTAmt", txtamt.Text);
                    cmd.Parameters.AddWithValue("@purGrandTot", txtGT.Text);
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
            cmd.CommandText = "Delete from PurchaseMaster where pur_id=@pur_id";
            cmd.Parameters.AddWithValue("@pur_id", txtpid.Text);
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
            txtpid.Text = GridView1.SelectedRow.Cells[1].Text;
            txtsid.SelectedValue = GridView1.SelectedRow.Cells[2].Text;
            txtpAmount.Text = GridView1.SelectedRow.Cells[3].Text;
            txtamt.Text = GridView1.SelectedRow.Cells[4].Text;
            txtGT.Text = GridView1.SelectedRow.Cells[5].Text;
 
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }
         
    }
}