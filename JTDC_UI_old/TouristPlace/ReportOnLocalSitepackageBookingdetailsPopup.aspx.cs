#region Page Info
//**********************************************************************************************
// File Name             : ReportOnLocalSitepackageBookingdetailsPopup.aspx.cs
// Description           : This page View Local Site Package booking detail
// Created by            :  Abhishek Behera
// Created on            :  01/06/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_Tour_LocalSitePackage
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
using System.ServiceModel;

public partial class TouristPlace_ReportOnLocalSitepackageBookingdetailsPopup : System.Web.UI.Page
{
    #region MemberVariable
    //UserRegistration objuser = new UserRegistration();
    LocalSite objLocalSite = new LocalSite();
    List<LocalSite> list = new List<LocalSite>();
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
        }
       
    }
    //protected void FillGridviewAccomo()
    //{
    //    objtour = new TourPackage();
    //    objtour.Action = "BH";
    //    objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);
    //    using (TourManagementBALClient proxy = new TourManagementBALClient())
    //    {
    //        list = proxy.GetTourPackage(objtour);
    //    }
    //    grvAccomm.DataSource = list;
    //    grvAccomm.DataBind();

    //}



    public void GetData()
    {

        try
        {

            objLocalSite.Action = "RBL";
            objLocalSite.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);
            list = new List<LocalSite>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetPackage(objLocalSite);
            }
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    lblInvNo.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    lblBillAmnt.Value = item.numbaseAmt.ToString();
                    hdncreatedon.Value =item.CreatedOn.ToString();
                    //lblFromTo.Text = item.FromDate + "    -To-    " + item.ToDate;
                    lblBilldt.Text = item.FromDate;
                    lblbkgdt.Text = item.dtBookingDt;
                    lblName.Text = item.vchVisitorName;
                    lblMbl.Text = item.vchMobile;
                    lblEmailId.Text = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;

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
        objLocalSite = new LocalSite();
        list = new List<LocalSite>();
        try
        {

            objLocalSite.Action = "PDL";

            objLocalSite.numbaseAmt = Convert.ToDecimal(lblBillAmnt.Value);


            objLocalSite.dtBookingDt = Convert.ToDateTime(hdncreatedon.Value).ToString("dd-MMM-yyyy");
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetLocalPaymentDynamic(objLocalSite);
            }
            ViewState["PaymentDetails"] = list;
            //txtCustomerName.Text = lstHotelBooking[0].CustomerName;
            //txtCustomerName.Enabled = false;
            grdPaymentDetails.DataSource = list;
            grdPaymentDetails.DataBind();

        }
        catch (FaultException ex)
        {

            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            objLocalSite = null;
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
              
                lblTaxType.Text ="Total Paid Amt.";
              
            }
        }
    }
   
}