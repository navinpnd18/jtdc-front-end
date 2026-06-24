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
using TourManagementSVC;


public partial class LocalSiteDetails : System.Web.UI.Page
{
    LocalSite objLocalSite = new LocalSite();
    List<LocalSite> ObjCat = new List<LocalSite>();
    List<Destination> listDesti = new List<Destination>();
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
                FillGridviewPrice();
                FillGridviewDestination();
            }

        }
    }
    #endregion
    #region Member Function
    protected void FillGridviewDestination()
    {
        objLocalSite.Action = "LD";
        objLocalSite.LocalSitePackageId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["SId"]));
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listDesti = proxy.GetDestination(objLocalSite);
        }
        for (int i = 0; i < listDesti.Count(); i++)
        {
            Destination item = listDesti[i];
            listDesti[i].vchPlace = HttpUtility.HtmlDecode(item.vchPlace).ToString();
        }
        grdSite.DataSource = listDesti;
        grdSite.DataBind();
    }
    protected void FillGridviewPrice()
    {
        objLocalSite.Action = "RP";
        objLocalSite.LocalSitePackageId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            ObjCat = proxy.GetPackage(objLocalSite);
        }
        grdVehicle.DataSource = ObjCat;
        grdVehicle.DataBind();
       
    }

    public void GetData()
    {
        objLocalSite.Action = "VP";
        objLocalSite.LocalSitePackageId = Convert.ToInt32(Request.QueryString["SId"].ToString());
        ObjCat = new List<LocalSite>();
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            ObjCat = proxy.GetPackage(objLocalSite);
        }

        foreach (var item in ObjCat)
        {
            lblPackage.Text = item.PackageName;
           
            lblPackageIter.Text = item.Iteration;
           
            lblDptime.Text = item.Dptime;
            lblSnipt.Text = item.vchSnippet;
            lblArtime.Text = item.Artime;
            lblValidfrom.Text = item.VFromDate;
            lblValidto.Text = item.VToDate;

            if (item.ShowinWeb == 0)
            {
                lblShwWeb.Text = "Yes";
            }
            else if(item.ShowinWeb==1)
            {
                lblShwWeb.Text = "No";
            }
            if (item.BookingAvailable == 0)
            {
                lblBookingAvail.Text = "Yes";
            }
            else if (item.BookingAvailable == 1)
            {
                lblBookingAvail.Text = "No";
            }
            lblFoodPrice.Text = item.numFoodPrice.ToString();
            lblRecretionPrice.Text = item.numRecreationPrice.ToString();
            lblFoodingDesc.Text = item.vchFoodDesc;
            lblRecreationDesc.Text = item.vchRecreationDesc;
            lblTemrsConditn.Text = item.Description;
            lbliternery.Text = item.vchItinerary;
            lblInclusions.Text = item.vchInclusion;
            lblExclusions.Text = item.vchExclusion;
            lblMbl.Text = item.vchMobile;
            
        }
    }
    #endregion
}
