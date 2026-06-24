
#region Page Info
//**********************************************************************************************
// File Name             : TourPackageBookingHistoryDetail.aspx.cs
// Description           : This page View Tour Package booking detail
// Created by            :  Subhashree Chinaray
// Created on            :  29/07/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_Tour_TourPackage,USP_JTDC_Tour_DynamicPayment
// ***************************************************************************************************************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using UserRegistrationSVC;

public partial class AgentMgmt_TourPackageBookingHistoryDetail : System.Web.UI.Page
{

    #region MemberVariable
    UserRegistration objuser = new UserRegistration();
    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    #endregion

    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["SId"] != null)
        {
            GetData();
            FillPaymentDetails();
            FillGridviewAccomo();
        }
    }

    protected void FillGridviewAccomo()
    {
        objtour = new TourPackage();
        objtour.Action = "BHP";
        objtour.intBookingId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            list = proxy.GetTourPackage(objtour);
        }
        grvAccomm.DataSource = list;
        grvAccomm.DataBind();

    }



    public void GetData()
    {

        try
        {

            objtour.Action = "INV";
            objtour.intBookingId = Convert.ToInt32(Request.QueryString["SId"]);
            List<TourPackage> list = new List<TourPackage>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackage(objtour);
            }
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    lblName.Text = item.vchVisitorName;
                    lblMbl.Text = item.vchMobile;
                    lblEmailId.Text = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    lblInvNo.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    lblBillAmnt.Value = item.numbaseAmt.ToString();
                    lblcouple.Text = (item.CouplePackage == 1?"Yes":"No");
                    lblAdult.Text = item.Inclusions;
                    lblChild.Text = item.Exclusions;
                    if(item.CouplePackage==1)

                        {
                            lblChild.Visible = false;

                        }

                    else
                        {
                            lblChild.Visible = true;
                        }
                    //lblFromTo.Text = item.FromDate + "    -To-    " + item.ToDate;
                    lblBilldt.Text = item.vchUpdatedOn;
                    lblbkgdt.Text = item.bookingDt;
                    lblPick.Text = item.Location;
                    if(item.intCancelStatus==1)

                    {
                        divCancl.Visible = true;
                        lblcancelsts.Text = "Cancelled";
                   }
                        else
                        {

                            divCancl.Visible = false;
                           
                        }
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
            objtour.intBookingId = Convert.ToInt32(Request.QueryString["SId"]);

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