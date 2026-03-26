using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Windows.Forms;
namespace MedicineProject.Reports.ListReport
{
    public partial class salesdetails1 : System.Web.UI.Page
    {
        SqlConnection cn;
        SqlCommand cmd;
    SqlDataReader dr;

        private SqlConnection openConn()
{
    SqlConnection cn = new SqlConnection(
        "Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True");
    cn.Open();
    return cn;
}

        protected void Page_Load(object sender, EventArgs e)
{
    if (!IsPostBack)
    {
        if (Session["id"] != null)
        {
            int custId = Convert.ToInt32(Session["id"]);

            string query = @"
                SELECT sm.salesId, sm.salesDate, sm.salesAmt, sm.salesGSTAmt, sm.salesGrandTot,
                       sd.prod_id, sd.prod_Rate, sd.prod_Qty, sd.prod_Amt,sd.salesDetId
                FROM salesMaster sm
                INNER JOIN salesDetails sd ON sm.salesId = sd.salesId
                WHERE sm.cust_id = @cust_id";

            using (SqlConnection con = openConn())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@cust_id", custId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds, "salesDetails");

                    rptsalesdetailslist report = new rptsalesdetailslist();

                    report.SetDataSource(ds);

                    CrystalReportViewer1.ReportSource = report;
                }
            }
        }
        else
        {
            Response.Redirect("~/UserLogin.aspx");
        }
    }
}
        }
    }

