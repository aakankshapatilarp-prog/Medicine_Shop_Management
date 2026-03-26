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
    public partial class frmdatewwisepayment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        

        protected void btnshow_Click1(object sender, EventArgs e)
        {
            rptpaymentlist r = new rptpaymentlist();
            r.RecordSelectionFormula = "{Payment.pay_Date}>=('" + txtFdate.Text + "') and {Payment.pay_Date}<=('" + txtTdate.Text + "')";
            CrystalReportViewer1.ReportSource = r;
        }

        
    }
}