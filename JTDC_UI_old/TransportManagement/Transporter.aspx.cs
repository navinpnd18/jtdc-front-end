using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;


    public partial class Transporter : System.Web.UI.Page
    {
        TourPackage objTourPkg = new TourPackage();
        ManageVehicle objMangeVehicle = new ManageVehicle();
        IList<TourPackage> listItem = new List<TourPackage>();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
                //{
                //    GetData();
                //    FillGridviewAccom();
                //    //FillGridviewFile();
                //    FillGridviewItenry();
                //    FillGridviewPrice();
                //    //FillGridviewSite();
                //    //ButtonText();
                //}

            }
        }
        #endregion
        //#region Member Function
        //protected void GetData()
        //{
        //    objTourPkg.Action = "V";
        //    objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        //    using (TourManagementBALClient proxy = new TourManagementBALClient())
        //    {
        //        listItem = proxy.GetTourPackage(objTourPkg);
        //    }
        //    if (listItem.Count > 0)
        //    {
        //        foreach (var item in listItem)
        //        {
        //            lblDescp.Text = item.Descp;
        //            lblPkgNm.Text = item.PackageName;
        //            lblFrom.Text = item.ValidFrom;
        //            lblTo.Text = item.ValidTo;
        //            lblInclu.Text = item.Inclusions;
        //            lblExclu.Text = item.Exclusions;
        //        }
        //    }

        //}
        //protected void FillGridviewAccom()
        //{
        //    objTourPkg.Action = "RA";
        //    objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        //    using (TourManagementBALClient proxy = new TourManagementBALClient())
        //    {
        //        listItem = proxy.GetTourPackage(objTourPkg);
        //    }
        //    grvAccomm.DataSource = listItem;
        //    grvAccomm.DataBind();

        //}
        //protected void FillGridviewPrice()
        //{
        //    objTourPkg.Action = "RP";
        //    objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        //    using (TourManagementBALClient proxy = new TourManagementBALClient())
        //    {
        //        listItem = proxy.GetTourPackage(objTourPkg);
        //    }
        //    grdVehicle.DataSource = listItem;
        //    grdVehicle.DataBind();

        //}
        //protected void FillGridviewFile()
        //{
        //    objTourPkg.Action = "RF";
        //    objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        //    using (TourManagementBALClient proxy = new TourManagementBALClient())
        //    {
        //        listItem = proxy.GetTourPackage(objTourPkg);
        //    }
        //    //grvPhoto.DataSource = listItem;
        //    //grvPhoto.DataBind();
        //    //ViewState["CurrentListFile"] = listItem;
        //}
        //protected void FillGridviewItenry()
        //{
        //    objTourPkg.Action = "RI";
        //    objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        //    using (TourManagementBALClient proxy = new TourManagementBALClient())
        //    {
        //        listItem = proxy.GetTourPackage(objTourPkg);
        //    }
        //    grvItinerary.DataSource = listItem;
        //    grvItinerary.DataBind();

        //}
        //protected void FillGridviewSite()
        //{
        //    objTourPkg.Action = "RS";
        //    objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        //    using (TourManagementBALClient proxy = new TourManagementBALClient())
        //    {
        //        listItem = proxy.GetTourPackage(objTourPkg);
        //    }
        //    //grdSite.DataSource = listItem;
        //    //grdSite.DataBind();
        //    //ViewState["CurrentListSite"] = listItem;
        //}
        //#endregion
    }
