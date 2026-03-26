using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MedicineProject.Reports.ListReport
{
    public partial class frmcustomerlist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["id"] != null)
                {
                    int custId = Convert.ToInt32(Session["id"]);

                    rptcustomerlist r = new rptcustomerlist();
                    r.RecordSelectionFormula = "{Customer.cust_id} = " + custId;

                    r.VerifyDatabase();

                    CrystalReportViewer1.ReportSource = r;
                }
                else
                {
                    Response.Redirect("../../UserLogin.aspx");
                }
            }


        }
    }
}