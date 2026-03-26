using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace MedicineProject
{
    public partial class PurchaseMaster1 : Page
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader dr;
        DataTable dt;

        void openConn()
        {
            cn = new SqlConnection(
              "Data Source=DESKTOP-CGQJKD7;Initial Catalog=MedicineProject;Integrated Security=True");
            cn.Open();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            openConn();

            if (!IsPostBack)
            {
                txtpid.Text = GetNewPurId().ToString();
                Session["pur_id"] = txtpid.Text;

                bindSupplier();
                bindProduct();
                createTable();
                Session["stoc_id"] = txtsid.SelectedValue;
                Session["netamount"] = txtNetTotal.Text;
            }
        }

        int GetNewPurId()
        {
            cmd = new SqlCommand("SELECT ISNULL(MAX(pur_id),0)+1 FROM PurchaseMaster", cn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        int GetNewPurDetId()
        {
            cmd = new SqlCommand("SELECT ISNULL(MAX(purDetId),0)+1 FROM PurchaseDetails", cn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        void bindSupplier()
        {
            cmd = new SqlCommand("SELECT stoc_id, stoc_nm FROM super_stocker", cn);
            dr = cmd.ExecuteReader();
            txtsid.DataSource = dr;
            txtsid.DataTextField = "stoc_nm";
            txtsid.DataValueField = "stoc_id";
            txtsid.DataBind();
            dr.Close();
        }

        void bindProduct()
        {
            cmd = new SqlCommand("SELECT prod_id, prod_nm FROM Product", cn);
            dr = cmd.ExecuteReader();
            ddlProduct.DataSource = dr;
            ddlProduct.DataTextField = "prod_nm";
            ddlProduct.DataValueField = "prod_id";
            ddlProduct.DataBind();
            dr.Close();
        }

        void createTable()
        {
            dt = new DataTable();
            dt.Columns.Add("prod_id");
            dt.Columns.Add("prod_name");
            dt.Columns.Add("prod_Rate");
            dt.Columns.Add("prod_Qty");
            dt.Columns.Add("prod_Amt");
            ViewState["dt"] = dt;
        }

        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmd = new SqlCommand(
              "SELECT rate FROM Product WHERE prod_id=@id", cn);
            cmd.Parameters.AddWithValue("@id", ddlProduct.SelectedValue);
            object rateObj = cmd.ExecuteScalar();
            txtRate.Text = rateObj != null ? rateObj.ToString() : "0";
        }

        protected void txtQty_TextChanged(object sender, EventArgs e)
        {
            double rate = 0;
            double qty = 0;

            double.TryParse(txtRate.Text, out rate);
            double.TryParse(txtQty.Text, out qty);

            txtProdAmt.Text = (rate * qty).ToString("0.00");
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            dt = ViewState["dt"] as DataTable;
            if (dt == null) createTable();

            DataRow r = dt.NewRow();
            r["prod_id"] = ddlProduct.SelectedValue;
            r["prod_name"] = ddlProduct.SelectedItem.Text;
            r["prod_Rate"] = txtRate.Text;
            r["prod_Qty"] = txtQty.Text;
            r["prod_Amt"] = txtProdAmt.Text;

            dt.Rows.Add(r);
            ViewState["dt"] = dt;

            gvDetails.DataSource = dt;
            gvDetails.DataBind();

            CalculateTotal();
        }

        void CalculateTotal()
        {
            dt = ViewState["dt"] as DataTable;
            if (dt == null) return;

            double total = 0;
            foreach (DataRow r in dt.Rows)
            {
                double amt = 0;
                double.TryParse(r["prod_Amt"].ToString(), out amt);
                total += amt;
            }

            double gst = total * 5 / 100;
            double grandTotal = total + gst;

           
            double discount = grandTotal * 10 / 100;
            double netTotal = grandTotal - discount;

            txtpAmount.Text = total.ToString("0.00");
            txtamt.Text = gst.ToString("0.00");
            txtGT.Text = grandTotal.ToString("0.00");
            txtDiscount.Text = discount.ToString("0.00");
            txtNetTotal.Text = netTotal.ToString("0.00");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            dt = ViewState["dt"] as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                Response.Write("<script>alert('No products added.');</script>");
                return;
            }

            if (Session["pur_id"] == null)
            {
                Response.Write("<script>alert('Purchase ID not found.');</script>");
                return;
            }

           
            cmd = new SqlCommand(
              "INSERT INTO PurchaseMaster VALUES(@pur_id,@stoc_id,@pur_Amount,@purGSTAmt,@purGrandTot)", cn);

            cmd.Parameters.AddWithValue("@pur_id", Session["pur_id"]);
            cmd.Parameters.AddWithValue("@stoc_id", txtsid.SelectedValue ?? "0");
            cmd.Parameters.AddWithValue("@pur_Amount", Convert.ToInt32(Math.Round(Convert.ToDouble(txtpAmount.Text))));
            cmd.Parameters.AddWithValue("@purGSTAmt", Convert.ToInt32(Math.Round(Convert.ToDouble(txtamt.Text))));
            cmd.Parameters.AddWithValue("@purGrandTot", Convert.ToInt32(Math.Round(Convert.ToDouble(txtNetTotal.Text))));

            cmd.ExecuteNonQuery();
            Session["stoc_id"] = txtsid.SelectedValue;
            Session["netamount"] = txtNetTotal.Text;
            int newPurDetId = GetNewPurDetId();

           
            foreach (DataRow r in dt.Rows)
            {
                cmd = new SqlCommand(
                  "INSERT INTO PurchaseDetails VALUES(@purDetId,@pur_id,@prod_id,@prod_rate,@prod_Qty,@prod_Amt)", cn);

                cmd.Parameters.AddWithValue("@purDetId", newPurDetId++);
                cmd.Parameters.AddWithValue("@pur_id", Session["pur_id"]);
                cmd.Parameters.AddWithValue("@prod_id", r["prod_id"]);
                cmd.Parameters.AddWithValue("@prod_rate", Convert.ToInt32(Math.Round(Convert.ToDouble(r["prod_Rate"]))));
                cmd.Parameters.AddWithValue("@prod_Qty", Convert.ToInt32(Math.Round(Convert.ToDouble(r["prod_Qty"]))));
                cmd.Parameters.AddWithValue("@prod_Amt", Convert.ToInt32(Math.Round(Convert.ToDouble(r["prod_Amt"]))));
                cmd.ExecuteNonQuery();


                SqlCommand cmd2 = new SqlCommand(
        "UPDATE Product SET stock = stock + @qty WHERE prod_id = @prod_id", cn);

                cmd2.Parameters.AddWithValue("@qty",
                    Convert.ToInt32(r["prod_Qty"]));

                cmd2.Parameters.AddWithValue("@prod_id",
                    r["prod_id"]);

                cmd2.ExecuteNonQuery();
            }
            // Update supplier balance
            cmd = new SqlCommand(
                "UPDATE super_stocker SET stoc_balence = stoc_balence - @purGrandTot WHERE stoc_id = @stoc_id", cn);

            cmd.Parameters.AddWithValue("@purGrandTot",
                Convert.ToDouble(txtNetTotal.Text));

            cmd.Parameters.AddWithValue("@stoc_id",
                txtsid.SelectedValue);

            cmd.ExecuteNonQuery();

           


            dt.Clear();
            ViewState["dt"] = dt;
            gvDetails.DataSource = dt;
            gvDetails.DataBind();

            txtpAmount.Text = txtamt.Text = txtGT.Text = "0.00";
            Response.Redirect("Payment1.aspx");
        }
    }
}
