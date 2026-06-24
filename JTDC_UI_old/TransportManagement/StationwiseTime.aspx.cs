using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;


    public partial class StationwiseTime : System.Web.UI.Page
    {
        ManageBus objMangeVehicle = new ManageBus();
        List<ManageBus> ObjCat = new List<ManageBus>();
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
                {
                    FillGridview();
                }

            }
        }
        #endregion
        #region Member Function
        protected void FillGridview()
        {
            objMangeVehicle.Action = "V";
            objMangeVehicle.RouteMapId = Convert.ToInt32(Request.QueryString["SId"].ToString()); ;
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetRoute(objMangeVehicle);
            }
            grdBus.DataSource = ObjCat;
            grdBus.DataBind();  
        }
        #endregion
    }
