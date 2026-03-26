using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using MedicineProject.Reports.ListReport;
namespace MedicineProject.Reports.DateReport
{
    public partial class frmsalesdatewisesalesmaster : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnshow_Click(object sender, EventArgs e)
        {
            rptsalesmasterlist r = new rptsalesmasterlist();
            r.RecordSelectionFormula = "{salesMaster.salesDate}>=('" + txtFdate.Text + "') and {salesMaster.salesDate}<=('" + txtTdate.Text + "')";
            CrystalReportViewer1.ReportSource = r;
        }

        
    }
}