using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

//namespace JTDC_UI.WebPortal.includes
//{
    public partial class footer : System.Web.UI.UserControl
    {
        string WebportalUrl = ConfigurationManager.AppSettings["WebportalUrl"];
        protected void Page_Init(object sender, EventArgs e)
        {

            //Page.ViewStateUserKey = Session.SessionID;

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            anchrHom.HRef = "http://" + WebportalUrl + "home";
            anchrDwnlod.HRef = "http://" + WebportalUrl + "downloads";
            anchrContact.HRef = "http://" + WebportalUrl + "contact";
            anchrUsful.HRef = "http://" + WebportalUrl + "importantLink";
            anchrTurstGude.HRef = "http://" + WebportalUrl + "touristGuide";
            anchrPrvcyPolis.HRef = "http://" + WebportalUrl + "content/policy";
            anchrTrmCondTion.HRef = "http://" + WebportalUrl + "content/terms";
        }
    }
//}