#region Page Info
//**********************************************************************************************
// File Name             : PrintConfirmation_LSS_Booking.aspx
// Description           : Local Site Seeing Invoice Print
// Created by            :  Subhashree Chinaray
// Created on            :  16/12/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_LSS_PICKUPPOINT,USP_JTDC_Tour_LocalSitePackage
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.IO;
using System.Configuration;
using System.ServiceModel;
public partial class WebPortal_OnlineBooking_LocalSiteSeeing_PrintConfirmation_LSS_Booking : System.Web.UI.Page
{
    LocalSite objlocal = new LocalSite();
    List<LocalSite> list = new List<LocalSite>();
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string StateNM = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
           

            if (!string.IsNullOrEmpty(Request.Form["BookingID"]))
            {
                hdnBokingId.Value = Request.Form["BookingID"].ToString();
            }
            else
            {
                hdnBokingId.Value = Request.QueryString["BookingID"].ToString();
            }



            lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
            GetData();
            FillVehicleDetail();
            FillPaymentDetails();
            FillPassengerDetail();
        }

    }
    public void GetData()
    {

        try
        {
            objlocal = new LocalSite();
            list = new List<LocalSite>();
            objlocal.Action = "INVP";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetPackage(objlocal);
            }
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    lblVisitorNm.Text = item.vchVisitorName;
                    hdnMobile.Value = item.vchMobile;
                    hdnEmail.Value = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    //lblnoofAdlt.Text = item.intNoofAdlt.ToString();
                    //lblnoOfchild.Text = item.intNoofChlid.ToString();

                    lblInvNo.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    lblBkgdt.Text = item.ToDate;
                    //lblBkgdt.Text = item.dtBookingDt;
                    //lblNoofPackage.Text = item.intNoofPackgSelect.ToString();
                    //lblpkgIter.Text = item.Iteration;
                    //lbldeptime.Text = item.Dptime;
                    //lblaritime.Text = item.Artime;
                    //lblsnpt.Text = item.vchSnippet;
                    hdnbasicAmt.Value = item.numbaseAmt.ToString();
                    hdnCreatedOn.Value = item.vchcreatedOn;
                    //lblAck.Text = item.vchInvoiceNo;
                    lblTransactionMessage.Text = item.vchFailedStatus;
                    lblTransactionRefNo.Text = item.vchbookingRef;
                    lblBankRefNo.Text = item.vchChqueDDNo;
                    lblMRNO.Text = item.vchMRNumber;
                    lblMRDt.Text = item.dtMRDt;
                    lblstate.Text = StateNM;
                    lblStateCode.Text = StateCode;
                    //******************************** Receiver  GSTIN Information ***********************************
                    lblRecvName.Text = item.vchReceiverName;
                    lblRecvAddress.Text = item.vchRecevierAddress;
                    lblGSTIN.Text = item.vchGSTIN;
                    lblRecvState.Text = item.BookingAvail;
                    lblRecvStateCode.Text = item.vchstatecode;
                    lblPickUp.Text = item.vchInclusion;
                    lblBookeddt.Text = item.dtBookingDt;
                    lblBilldt.Text = item.vchcreatedOn;
                    if (item.intCancelStatus == 1)
                    {
                        trCancel.Visible = true;
                    }
                    else
                    {
                        trCancel.Visible = false;
                    }
                }
            }
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }
    protected void FillPaymentDetails()
    {
        objlocal = new LocalSite();
        List<TaxDetail> listt = new List<TaxDetail>();
        try
        {

            objlocal.Action = "PLSS";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listt = proxy.GetLSSPrice(objlocal);
            }

            grdPaymentDetails.DataSource = listt;
            grdPaymentDetails.DataBind();
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }

        finally
        {
            objlocal = null;
            listt = null;
        }
    }

    protected void FillPassengerDetail()
    {
        objlocal = new LocalSite();
        list = new List<LocalSite>();
        try
        {

            objlocal.Action = "PSG";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetPackage(objlocal);
            }

            grvTarif.DataSource = list;
            grvTarif.DataBind();
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }

        finally
        {
            objlocal = null;
            list = null;
        }
    }

    protected void FillVehicleDetail()
    {
        objlocal = new LocalSite();

        List<PackageDetail> listPkgDtl = new List<PackageDetail>();
        try
        {

            objlocal.Action = "VPD";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listPkgDtl = proxy.GetLSSVehiclePrice(objlocal);
            }

            grdVehicleDetails.DataSource = listPkgDtl;
            grdVehicleDetails.DataBind();
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }

        finally
        {
            objlocal = null;
            listPkgDtl = null;
        }
    }
    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblTaxType = (Label)e.Row.FindControl("lblTaxType");
            if (lblTaxType.Text == "Total Payable")
            {
                ViewState["TotalPayble"] = lblTaxType.Text;

            }
        }
    }

}