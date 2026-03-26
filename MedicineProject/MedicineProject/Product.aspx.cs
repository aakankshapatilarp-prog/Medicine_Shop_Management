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
    public partial class Product : System.Web.UI.Page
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
            FileUpload1.Enabled = true;
            btnupload.Enabled = true;

            txtnm.Enabled = true;
            txtcid.Enabled = true;
            txtcompid.Enabled = true;
            txtrate.Enabled = true;
            txtstock.Enabled = true;
            txtdes.Enabled = true;
          
            txtdate.Enabled = true;
            txtedate.Enabled = true;
            txtption.Enabled = true;
         }
        public void DisabledText()
        {
            txtid.Enabled = false;
            txtnm.Enabled = false;
            txtcid.Enabled = false;
            txtcompid.Enabled = false;
            txtrate.Enabled = false;
            txtstock.Enabled = false;
            txtdes.Enabled = false;
          
            txtdate.Enabled = false;
            txtedate.Enabled = false;
            txtption.Enabled = false;

            FileUpload1.Enabled = false;
            btnupload.Enabled = false;

        }
        public void ClearText()
        {
            txtid.Text = "";
            txtnm.Text = "";
           
            txtrate.Text = "";
            txtstock.Text= "";
            txtdes.Text = "";
            
            txtdate.Text = "";
            txtedate.Text = "";
            txtption.Text = "";

            Image1.ImageUrl = "";

        }
        public void SetGrid()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from Product order by prod_id";
            dr = cmd.ExecuteReader();
            GridView1.DataSource = dr;
            GridView1.DataBind();
            dr.Close();
        }
        public int GetNewId()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select max(prod_id) from Product";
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
            cmd.CommandText = "Select * from category";
            dr = cmd.ExecuteReader();
            txtcid.DataSource = dr;
            txtcid.DataValueField = "cat_id";
            txtcid.DataTextField = "cat_Nm";
            txtcid.DataBind();
            dr.Close();
           }
        public void SetDropdown2()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from Company";
            dr = cmd.ExecuteReader();
            txtcompid.DataSource = dr;
            txtcompid.DataValueField = "comp_id";
            txtcompid.DataTextField = "comp_nm";
            txtcompid.DataBind();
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


        static string filenm = "";

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (flag == 1)
            {
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandText = "Insert into Product values(@prod_id,@prod_Nm,@cat_id,@comp_id,@rate,@stock,@prod_des,@prod_img,@man_date,@exp_date,@isPrescription)";
                cmd.Parameters.AddWithValue("@prod_id", txtid.Text);
                cmd.Parameters.AddWithValue("@prod_Nm", txtnm.Text);
                cmd.Parameters.AddWithValue("@cat_id", txtcid.SelectedValue);
                cmd.Parameters.AddWithValue("@comp_id", txtcompid.SelectedValue);
                cmd.Parameters.AddWithValue("@rate",txtrate.Text);
                cmd.Parameters.AddWithValue("@stock",txtstock.Text);
                cmd.Parameters.AddWithValue("@prod_des",txtdes.Text);
                cmd.Parameters.AddWithValue("@prod_img", filenm);
                cmd.Parameters.AddWithValue("@man_date", txtdate.Text);
                cmd.Parameters.AddWithValue("@exp_date", txtedate.Text);
                cmd.Parameters.AddWithValue("@isPrescription", txtption.Text);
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
                cmd.CommandText = "Update Product set prod_Nm=@prod_Nm,cat_id=@cat_id,comp_id=@comp_id,rate=@rate,stock=@stock,prod_des=@prod_des,prod_img=@prod_img,man_date=@man_date,exp_date=@exp_date,isPrescription=@isPrescription where prod_id=@prod_id";
                cmd.Parameters.AddWithValue("@prod_id", txtid.Text);
                cmd.Parameters.AddWithValue("@prod_Nm", txtnm.Text);
                cmd.Parameters.AddWithValue("@cat_id", txtcid.SelectedValue);
                cmd.Parameters.AddWithValue("@comp_id", txtcompid.SelectedValue);
                cmd.Parameters.AddWithValue("@rate",txtrate.Text);
                cmd.Parameters.AddWithValue("@stock", txtstock.Text);
                cmd.Parameters.AddWithValue("@prod_des",txtdes.Text);
                cmd.Parameters.AddWithValue("@prod_img", filenm);
                cmd.Parameters.AddWithValue("@man_date", txtdate.Text);
                cmd.Parameters.AddWithValue("@exp_date", txtedate.Text);
                cmd.Parameters.AddWithValue("@isPrescription", txtption.Text);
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
            cmd.CommandText = "Delete from Product where prod_id=@prod_id";
            cmd.Parameters.AddWithValue("@prod_id", txtid.Text);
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
            txtid.Text = GridView1.SelectedRow.Cells[1].Text;
            txtnm.Text = GridView1.SelectedRow.Cells[2].Text;
            txtcid.SelectedValue = GridView1.SelectedRow.Cells[3].Text;
            txtcompid.SelectedValue = GridView1.SelectedRow.Cells[4].Text;
            txtrate.Text = GridView1.SelectedRow.Cells[5].Text;
            txtstock.Text = GridView1.SelectedRow.Cells[6].Text;
            txtdes.Text = GridView1.SelectedRow.Cells[7].Text;
            filenm = GridView1.SelectedRow.Cells[8].Text;
            txtdate.Text = GridView1.SelectedRow.Cells[9].Text;
            txtedate.Text = GridView1.SelectedRow.Cells[10].Text;
            txtption.Text = GridView1.SelectedRow.Cells[11].Text;
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            DisabledText();
        }

        protected void btnupload_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile == true)
            {
                string basedir = Server.MapPath("~/Uploads/");
                filenm = FileUpload1.FileName;
                FileUpload1.SaveAs(basedir + FileUpload1.FileName);
                Image1.ImageUrl = "~/Uploads//" + FileUpload1.FileName;

            }
            else
            {
                MessageBox.Show("You must select photos");
            }
        }
        }
    }           