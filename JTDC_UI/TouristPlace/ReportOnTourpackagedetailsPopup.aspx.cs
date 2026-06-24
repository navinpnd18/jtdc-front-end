#region Page Info
//**********************************************************************************************
// File Name             : ReportOnTourpackagedetailsPopup.aspx.cs
// Description           : This page View Tour Package detail
// Created by            :  Subhashree Chinaray
// Created on            :  13/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_TourPackage
// **********************************************************************************************'*****************
#endregion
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

public partial class TouristPlace_ReportOnTourpackagedetailsPopup : System.Web.UI.Page
{
    TourPackage objTourPkg = new TourPackage();
    ManageVehicle objMangeVehicle = new ManageVehicle();
    IList<TourPackage> listItem = new List<TourPackage>();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    List<Accomodation> listAcc = null;
    List<Itinerary> listIti = null;
    List<Vehicle> listVeh = null;
    List<SiteSeeing> listSeen=null;
    PickUp objPick = null;
    List<PickUp> listPick = null;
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
                FillGridviewAccom();
                //FillGridviewFile();
                FillGridviewItenry();
                FillGridviewPrice();
                FillGridviewSite();
                //ButtonText();
                FillGridPickUp();
            }

        }
    }
    #endregion
    #region Member Function
    protected void GetData()
    {
        objTourPkg.Action = "V";
        objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listItem = proxy.GetTourPackage(objTourPkg);
        }
        if (listItem.Count > 0)
        {
            foreach (var item in listItem)
            {
                lblDescp.Text = item.Descp;
                lblPkgNm.Text = item.PackageName;
                lblFrom.Text = (item.ValidFrom) + "-" + (item.ValidTo);
                //lblTo.Text = item.ValidTo;
                if (item.CouplePackage == 1)
                {
                    lblcplpkg.Text = "Yes  "+"("+"No of people allowed- "+Convert.ToString(item.LocationNm  +" , "+item.HotelNm) +")";
                }
                else if (item.CouplePackage == 0)
                {
                    lblcplpkg.Text = "No   " + "(" + "No of people allowed- " + Convert.ToString(item.LocationNm + " , " + item.HotelNm) + ")";
                }
                lblInclu.Text = item.Inclusions;
                lblExclu.Text = item.Exclusions;
                lblcontact.Text = item.ContactDetails;
                if (item.FileId == 1)
                {
                    lblExtraPerson.Text = "Yes";
                    lblExtraPrice.Text = item.numbaseAmt.ToString();
                }
                else
                {
                    lblExtraPerson.Text = "No";
                }
            }
           
        }
        

    }
    protected void FillGridviewAccom()
    {
        listAcc = new List<Accomodation>();
        objTourPkg.Action = "VA";
        objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listAcc = proxy.GetAccomodation(objTourPkg);
        }
        grvAccomm.DataSource = listAcc;
        grvAccomm.DataBind();

    }
    protected void FillGridviewPrice()
    {
        listVeh = new List<Vehicle>();
        objTourPkg.Action = "VP";
        objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listVeh   = proxy.GetVehicle(objTourPkg);
        }
        grdVehicle.DataSource = listVeh;
        grdVehicle.DataBind();

    }
    protected void FillGridviewFile()
    {
        objTourPkg.Action = "RF";
        objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listItem = proxy.GetTourPackage(objTourPkg);
        }
        //grvPhoto.DataSource = listItem;
        //grvPhoto.DataBind();
        //ViewState["CurrentListFile"] = listItem;
    }
    protected void FillGridviewItenry()
    {
        listIti = new List<Itinerary>();
        objTourPkg.Action = "VI";
        objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listIti = proxy.GetItinerary(objTourPkg);
        }
        grvItinerary.DataSource = listIti;
        grvItinerary.DataBind();

    }
    protected void FillGridviewSite()
    {
        listSeen = new List<SiteSeeing>();
        objTourPkg.Action = "VS";
        objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listSeen = proxy.GetSiteSeeing(objTourPkg);
        }
        grdSite.DataSource = listSeen;
        grdSite.DataBind();
        //ViewState["CurrentListSite"] = listItem;
    }

    protected void FillGridPickUp()
    {
        //listAcc = new List<Accomodation>();
        objPick = new PickUp();
        listPick = new List<PickUp>();
        objPick.Action = "VP";
        objPick.intTourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listPick = proxy.GetPickUpPoint(objPick);
        }
        grdPickup.DataSource = listPick;
        grdPickup.DataBind();

    }
    #endregion

    protected void grvItinerary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //System.Web.UI.HtmlControls.HtmlContainerControl dvPlace = (System.Web.UI.HtmlControls.HtmlContainerControl)e.Row.FindControl("dvPlace");
            Label lblParticulr = (Label)e.Row.FindControl("lblParticulr");
            lblParticulr.Text = HttpUtility.HtmlDecode(lblParticulr.Text).ToString();
            // dvPlace.InnerHtml = HttpUtility.HtmlDecode(litPlace.Text).ToString();
        }

    }
    protected void grdSite_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //System.Web.UI.HtmlControls.HtmlContainerControl dvPlace = (System.Web.UI.HtmlControls.HtmlContainerControl)e.Row.FindControl("dvPlace");
            Label lblplace = (Label)e.Row.FindControl("lblplace");
            lblplace.Text = HttpUtility.HtmlDecode(lblplace.Text).ToString();
            // dvPlace.InnerHtml = HttpUtility.HtmlDecode(litPlace.Text).ToString();
        }
    }
}