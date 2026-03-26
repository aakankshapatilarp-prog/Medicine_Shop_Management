using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MedicineProject.Reports.ListReport
{
    public partial class frmsuperstockerlist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            rptsuperstockerlist r = new rptsuperstockerlist();
            CrystalReportViewer1.ReportSource = r;
        }

      
    }
}