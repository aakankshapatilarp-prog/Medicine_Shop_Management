using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MedicineProject.Reports.ListReport
{
    public partial class frmsalesMasterList1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            rptsalesmasterlist r = new rptsalesmasterlist();
            CrystalReportViewer1.ReportSource = r;
        }
    }
}