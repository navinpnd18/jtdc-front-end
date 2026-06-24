#region Page Info
//**********************************************************************************************
// File Name             : ReportOnTourpackageBookingdetailsPopup.aspx.cs
// Description           : This page View Tour Package booking detail
// Created by            :  Subhashree Chinaray
// Created on            :  13/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_Tour_TourPackage,USP_JTDC_Tour_DynamicPayment
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using UserRegistrationSVC;

public partial class TouristPlace_ReportOnTourpackageBookingdetailsPopup : System.Web.UI.Page
{
    #region MemberVariable
    UserRegistration objuser = new UserRegistration();
    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    List<Accomodation> listAcc=null;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.QueryString["Boking"] != null)
        {
            GetData();
            FillPaymentDetails();
            FillGridviewAccomo();
        }
        
    }
    protected void FillGridviewAccomo()
    {
        listAcc=new List<Accomodation>();
        objtour = new TourPackage();
        objtour.Action = "VBH";
        objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listAcc = proxy.GetAccomodation(objtour);
        }
        grvAccomm.DataSource = listAcc;
        grvAccomm.DataBind();

    }



    public void GetData()
    {

        try
        {

            objtour.Action = "INV";
            objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);
            List<TourPackage> list = new List<TourPackage>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackage(objtour);
            }
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    lblInvNo.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    lblcouple.Text = (item.CouplePackage == 1 ? "Yes" : "No");
                    lblAdult.Text = item.Inclusions;
                    lblChild.Text = item.Exclusions;
                    if (item.CouplePackage == 1)
                    {
                        lblChild.Visible = false;

                    }

                    else
                    {
                        lblChild.Visible = true;
                    }
                    lblBillAmnt.Value = item.numbaseAmt.ToString();

                    //lblFromTo.Text = item.FromDate + "    -To-    " + item.ToDate;
                    lblBilldt.Text = item.vchUpdatedOn;
                    lblbkgdt.Text = item.bookingDt;
                    lblName.Text = item.vchVisitorName;
                    lblMbl.Text = item.vchMobile;
                    lblEmailId.Text = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    lblPick.Text = item.Location;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }
    protected void FillPaymentDetails()
    {
        objtour = new TourPackage();
        //list = new List<TourPackage>();
        List<TaxDetail> list = new List<TaxDetail>();
        try
        {

            objtour.Action = "PD";
            objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackageAmountDetail(objtour);
            }
            ViewState["PaymentDetails"] = list;
            //txtCustomerName.Text = lstHotelBooking[0].CustomerName;
            //txtCustomerName.Enabled = false;
            grdPaymentDetails.DataSource = list;
            grdPaymentDetails.DataBind();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objtour = null;
            list = null;
        }
    }
    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblTaxType = (Label)e.Row.FindControl("lblTaxType");
            if (lblTaxType.Text == "Total Payable")
            {

                lblTaxType.Text = "Total Paid Amt.";

            }
        }
    }
}