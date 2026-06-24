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


    public partial class TourPackageDetails : System.Web.UI.Page
    {
        TourPackage objTourPkg = new TourPackage();
        ManageVehicle objMangeVehicle = new ManageVehicle();
        IList<TourPackage> listItem = new List<TourPackage>();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        List<Accomodation> listAcc = null;
        List<Itinerary> listIti = null;
        List<Vehicle> listVeh = null;
        List<SiteSeeing> listSeen = null;
        PickUp objPick=null;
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
                    FillGridPickUp();
                    //ButtonText();
                }

                //Checking parent page is booking page or not if yes then show else hide pickup Point
                if ((!string.IsNullOrEmpty(Request.QueryString["BookingPg"])) && Request.QueryString["BookingPg"] == "1")
                {
                    divPick.Visible = true;
                }
                else
                {
                    divPick.Visible = false;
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
                    lblFrom.Text = (item.ValidFrom)+"-"+(item.ValidTo) ;
                    //lblTo.Text = item.ValidTo;
                    lblInclu.Text = item.Inclusions;
                    lblExclu.Text = item.Exclusions;
                    //if (item.CouplePackage == 1)
                    //{
                    //    lblCouplpkg.Text = "Yes";
                    //    lblNoofPeople.Text = "Adult - " + item.intNoofPpl;
                    //}
                    //else
                    //{

                    //    lblCouplpkg.Text = "No";
                    //    if (item.intNoofPpl > 0 && item.intNoofChild > 0)
                    //    {
                    //        lblNoofPeople.Text = "Adult - " + item.intNoofPpl + "  Child - " + item.intNoofChild;

                    //    }

                    //    if (item.intNoofPpl > 0 && item.intNoofChild == 0)
                    //    {
                    //        lblNoofPeople.Text = "Adult - " + item.intNoofPpl;

                    //    }


                       
                        
                    //}

                    //if (item.FileId == 1)
                    //{
                    //    lblExtraPerson.Text = "Yes";
                    //    lblExtraPrice.Text = item.numbaseAmt.ToString();
                    //}
                    //else
                    //{
                    //    lblExtraPerson.Text = "No";
                    //}
                    lblcontactdetails.Text = item.ContactDetails;
                    lblMbl.Text = item.vchMob;
                    lblFoodChrg.Text = item.numFoodCharge.ToString();
                    lblRecChrg.Text = item.numRecreation.ToString();
                }
            }

        }
        protected void FillGridviewAccom()
        {
            //listAcc = new List<Accomodation>();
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
            objTourPkg.Action = "VP";
            objTourPkg.TourPackageId = Convert.ToInt32(Request.QueryString["SId"]);
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listVeh = proxy.GetVehicle(objTourPkg);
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
            grdPickUp.DataSource = listPick;
            grdPickUp.DataBind();

        }
        #endregion
       
        protected void grdSite_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                Label lblplace = (Label)e.Row.FindControl("lblplace");
                lblplace.Text = HttpUtility.HtmlDecode(lblplace.Text).ToString();

            }
        }
        protected void grvItinerary_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                Label lblParticulr = (Label)e.Row.FindControl("lblParticulr");
                lblParticulr.Text = HttpUtility.HtmlDecode(lblParticulr.Text).ToString();

            }
        }
}
