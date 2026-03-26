using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MedicineProject.Reports.ListReport
{
    public partial class frmsalesmasterlist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
           

            if (!IsPostBack)
            {
                if (Session["id"] == null)
                {
                    Response.Redirect("../../UserLogin.aspx");
                    return;
                }

                int custId = Convert.ToInt32(Session["id"]);
             
                rptsalesmasterlist r = new rptsalesmasterlist();
              
                r.RecordSelectionFormula = "{salesMaster.cust_id} = " + custId;

                r.VerifyDatabase();

                CrystalReportViewer1.ReportSource = r;
            }
        }

        }
    }
