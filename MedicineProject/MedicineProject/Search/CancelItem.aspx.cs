using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
namespace MedicineProject.Search
{
    public partial class CancelItem : System.Web.UI.Page
    {
  

        protected void Page_Load(object sender, EventArgs e)
        {
           
            ArrayList idlist = Session["idarray"] as ArrayList ?? new ArrayList();
            ArrayList nmlist = Session["nmarray"] as ArrayList ?? new ArrayList();
            ArrayList ratelist = Session["ratearray"] as ArrayList ?? new ArrayList();
            ArrayList qtylist = Session["qtyarray"] as ArrayList ?? new ArrayList();
            ArrayList imglist = Session["imgarray"] as ArrayList ?? new ArrayList();

         
            if (Request.QueryString["ID"] != null)
            {
                int id = Convert.ToInt32(Request.QueryString["ID"]);

                if (id >= 0 && id < idlist.Count)
                {
                    idlist.RemoveAt(id);
                    nmlist.RemoveAt(id);
                    ratelist.RemoveAt(id);
                    qtylist.RemoveAt(id);
                    imglist.RemoveAt(id);

                 
                    Session["idarray"] = idlist;
                    Session["nmarray"] = nmlist;
                    Session["ratearray"] = ratelist;
                    Session["qtyarray"] = qtylist;
                    Session["imgarray"] = imglist;
                }
            }

            Response.Redirect("ShowCart.aspx");
        }

    }
}