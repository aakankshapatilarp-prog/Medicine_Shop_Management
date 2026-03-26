using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using MedicineProject.Reports.ListReport;
namespace MedicineProject.Reports.DynamicReport
{
    public partial class frmcustomerwisesalesmaster : System.Web.UI.Page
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
        protected void Page_Load(object sender, EventArgs e)
        {
            openConn();

            if (!IsPostBack)
            {
                SetDropdown();


            }
            
        }
        public void SetDropdown()
        {
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "Select * from Customer";
            dr = cmd.ExecuteReader();
            txtnm.DataSource = dr;
            txtnm.DataValueField = "cust_id";
            txtnm.DataTextField = "cust_Nm";
            txtnm.DataBind();
            dr.Close();
        }
        protected void btnshow_Click(object sender, EventArgs e)
        {
           rptsalesmasterlist r = new rptsalesmasterlist();
            r.RecordSelectionFormula = "{salesMaster.cust_id}=" + txtnm.SelectedValue;
            CrystalReportViewer1.ReportSource = r;
        }
    }
}