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
    public partial class frmsalesmasterwisesalesdetails : System.Web.UI.Page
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
            cmd.CommandText = "Select * from salesMaster";
            dr = cmd.ExecuteReader();
            txtnm.DataSource = dr;
            txtnm.DataValueField = "salesId";
            txtnm.DataTextField = "salesid";
            txtnm.DataBind();
            dr.Close();
        }
        protected void btnshow_Click(object sender, EventArgs e)
        {
            rptsalesdetailslist  r = new rptsalesdetailslist();
            r.RecordSelectionFormula = "{salesDetails.salesId}=" + txtnm.SelectedValue;
            CrystalReportViewer1.ReportSource = r;
        }
    }
}