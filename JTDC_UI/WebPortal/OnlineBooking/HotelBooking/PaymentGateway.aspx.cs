using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace JTDC_UI.WebPortal.OnlineBooking.HotelBooking
{
    public partial class PaymentGateway : System.Web.UI.Page
    {

        protected void Page_Init(object sender, EventArgs e)
        {
            
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            //Response.Cache.SetNoStore();

            //Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
            //Response.Expires = -1500;
            //Response.CacheControl = "no-cache";
            //Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
          
      
        }


        protected void Page_Load(object sender, EventArgs e)
        {
           

            if (!IsPostBack)
            {
                try
                {
                    HiddenField1.Value = Session["PaymentID"].ToString();
                    HiddenField2.Value = Session["BookingRefNo"].ToString();
                    HiddenField3.Value = Session["BookingID"].ToString();

                    //string script = "$(document).ready(function () { $('[id*=btnSubmit]').click(); });";
                    //ClientScript.RegisterStartupScript(this.GetType(), "load", script, true);
                    btnSubmit_Click(sender, e);
                }
                catch (Exception ex)
                {
                    Response.Write(ex.Message);
                    Response.End();
                }

            } 
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            // Add Fake Delay to simulate long running process.
            System.Threading.Thread.Sleep(6000);
            Server.Transfer("HotelPrintReceipt.aspx",true);
        }
        public StateBag ReturnViewState()
        {
            return ViewState;
        }

    }
}