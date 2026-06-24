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


    public partial class BusDtls : System.Web.UI.Page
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
                  GetData();
                }

            }
        }
        #endregion
        #region Member Function
        public void GetData()
        {
            objMangeVehicle.Action = "VB";
            objMangeVehicle.BusDtailsId = Convert.ToInt32(Request.QueryString["SId"].ToString());
            ObjCat = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetRoute(objMangeVehicle);
            }

            foreach (var item in ObjCat)
            {
                lblBusName.Text = item.BusName;
                lblAddress.Text = item.Address;
                lblMob.Text = item.MobileNo;
                lblContanct.Text = item.ContactPerson;
                lblBusNo.Text = item.BusNo;
                lblBusType.Text = item.BusCategoryName;
                lblNoSeats.Text = item.NoOfSeats.ToString();
                lblRouteNm.Text = item.RouteName;
                lblBlock.Text = item.BlockSeats;
                lblPrice.Text = item.PricePerKM;
            }
        }
        #endregion
    }
