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
    public partial class PurchaseDetails : System.Web.UI.Page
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
        public void EnableText()
        {
            txtid.Enabled = true;
            txtpid.Enabled = true;
            txtprate.Enabled = true;
            txtqty.Enabled = true;
            txtAmt.Enabled = true;
        }
        public void DisabledText()
        {
            txtDetld.Enabled = false;
            txtid.Enabled = false;
            txtpid.Enabled = false;
            txtprate.Enabled = false;
            txtqty.Enabled = false;
            txtAmt.Enabled = false;
        }
        public void ClearText()
        {
            txtDetld.Text = "";
            txtprate.Text = "";
            txtqty.Text= "";
            txtAmt.Text = "";
        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * From PurchaseDetails order by purDetId";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
        }
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(purDetId) from PurchaseDetails";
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
            cmd.CommandText = "Select * from PurchaseMaster";
            dr = cmd.ExecuteReader();
            txtid.DataSource = dr;
            txtid.DataValueField = "pur_id";
            txtid.DataTextField = "pur_id";
            txtid.DataBind();
            dr.Close();
        }
        public void SetDropdown2()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from Product";
            dr = cmd.ExecuteReader();
            txtpid .DataSource = dr;
            txtpid.DataValueField = "prod_id";
            txtpid.DataTextField = "prod_Nm";
            txtpid.DataBind();
            dr.Close();
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            txtDetld.Text = Convert.ToString(GetNewId());
            EnableText();
            btnSave.Enabled = true;
            btnNew.Enabled = false;
            flag = 1;
           
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (flag == 1)
            {
                openConn();
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandText = "Insert into PurchaseDetails values(@purDetId,@pur_id,@prod_id,@prod_Rate,@prod_Qty,@prod_Amt)";
                cmd.Parameters.AddWithValue("@purDetId",txtDetld.Text);
                cmd.Parameters.AddWithValue("@pur_id", txtid.SelectedValue);
                cmd.Parameters.AddWithValue("@prod_id",txtpid.SelectedValue);
                cmd.Parameters.AddWithValue("@prod_Rate",txtprate.Text);
                cmd.Parameters.AddWithValue("@prod_Qty",txtqty.Text);
                cmd.Parameters.AddWithValue("@prod_Amt",txtAmt.Text);
                int x=cmd.ExecuteNonQuery();
                if(x>0)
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
                    cmd.CommandText = "Update PurchaseDetails set pur_id=@pur_id,prod_id=@prod_id,prod_Rate=@prod_Rate,prod_Qty=@prod_Qty,prod_Amt=@prod_Amt where purDetId=@purDetId";
                    cmd.Parameters.AddWithValue("@purDetId",txtDetld.Text);
                    cmd.Parameters.AddWithValue("@pur_id", txtid.SelectedValue);
                    cmd.Parameters.AddWithValue("@prod_id",txtpid.SelectedValue);
                    cmd.Parameters.AddWithValue("@prod_Rate",txtprate.Text);
                    cmd.Parameters.AddWithValue("prod_Qty",txtqty.Text);
                    cmd.Parameters.AddWithValue("@prod_Amt",txtAmt.Text);
                    int x=cmd.ExecuteNonQuery();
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
            cmd.CommandText = "Delete from PurchaseDetails where purDetId=@purDetId";
            cmd.Parameters.AddWithValue("@purDetId", txtDetld.Text);
            int x=cmd.ExecuteNonQuery();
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
            txtDetld.Text = GridView1.SelectedRow.Cells[1].Text;
            txtid.SelectedValue = GridView1.SelectedRow.Cells[2].Text;
            txtpid.SelectedValue = GridView1.SelectedRow.Cells[3].Text;
            txtprate.Text = GridView1.SelectedRow.Cells[4].Text;
            txtqty.Text = GridView1.SelectedRow.Cells[5].Text;
            txtAmt.Text = GridView1.SelectedRow.Cells[6].Text;
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }

        }
    }
