using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using TourManagementSVC;


public partial class TouristPlace_ReportOnLocalSitepackagedetailsPopup : System.Web.UI.Page
{
    LocalSite objLocalSite = new LocalSite();
    List<LocalSite> ObjCat = new List<LocalSite>();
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
            }

        }
    }
    #endregion
    #region Member Function

    protected void FillGridviewPrice()
    {
        ObjCat = new List<LocalSite>();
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
            lblDescp.Text = item.Description;
        }
    }
    #endregion
}
