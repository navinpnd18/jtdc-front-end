using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

//namespace JTDC_UI.WebPortal.includes
//{
    public partial class Affilationheader : System.Web.UI.UserControl
    {
        string WebportalUrl = ConfigurationManager.AppSettings["WebportalUrl"];
        protected void Page_Init(object sender, EventArgs e)
        {

           // Page.ViewStateUserKey = Session.SessionID;

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            
            //anchrFeeddBack.HRef = "http://" + WebportalUrl + "feedback";
            //anchrComplain.HRef = "http://" + WebportalUrl + "onlineComplain";
            //anchrRTI.HRef = "http://" + WebportalUrl + "applyOnlineRTI";
            //anchrHlpline.HRef = "http://" + WebportalUrl + "content/customer-care/helpline";
            //anchrBkPkg.HRef = "http://" + WebportalUrl + "tourPackages";
            //anchrBkSiteSeeing.HRef = "http://" + WebportalUrl + "siteSeeing";
            //anchrBkBs.HRef = "http://" + WebportalUrl + "bookBus";
            //anchrBkVckl.HRef = "http://" + WebportalUrl + "vehiclesBooking";
            //anchrBkHtl.HRef = "http://" + WebportalUrl + "hotelBooking";
            //anchrHom.HRef = "http://" + WebportalUrl + "home";
            anchrNavbarHom.HRef = "http://" + WebportalUrl + "home";
            if (!IsPostBack)
            {
                //if (Request["dispalyUserName"] != null)
                //{
                //    lbluser.Text = Request["dispalyUserName"].ToString();
                //    Session["dispalyUserName"] = Request["dispalyUserName"];
                //}
                //else
                //{
                //    lbluser.Text = Session["dispalyUserName"].ToString();
                //}
            }
           
        }
    }
//}