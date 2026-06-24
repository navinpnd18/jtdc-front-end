using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using UserRegistrationSVC;
using System.Configuration;
using MailEngine;
using System.IO;

public partial class WebPortal_OnlineBooking_TourPackageBooking_PrintConfirmationTourPackageBooking : System.Web.UI.Page
{
    UserRegistration objuser = new UserRegistration();
    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    List<Accomodation> listAcc = null;
    List<PackageDetail> listPkd = null;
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
                hdnBookingId.Value = Request.Form["BookingID"].ToString();
            }
            else
            {
                hdnBookingId.Value = Request.QueryString["BookingID"].ToString();
            }
            lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
            GetData();
            FillPaymentDetails();
            FillGridviewAccomo();
            FillGridviewPackageDetail();
        }
    }
    protected void FillGridviewAccomo()
    {
        listAcc = new List<Accomodation>();
        objtour = new TourPackage();
        objtour.Action = "VBH";
        objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listAcc = proxy.GetAccomodation(objtour);
        }
        grvAccomm.DataSource = listAcc;
        grvAccomm.DataBind();
    }

    protected void FillGridviewPackageDetail()
    {
        listPkd = new List<PackageDetail>();
        objtour = new TourPackage();
        objtour.Action = "RBD";
        objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listPkd = proxy.GetPackageDetail(objtour);
        }
        grdVehicleDetails.DataSource = listPkd;
        grdVehicleDetails.DataBind();
    }

    protected void FillPaymentDetails()
    {
        objtour = new TourPackage();
        List<TaxDetail> list = new List<TaxDetail>();
        try
        {
            objtour.Action = "PD";
            objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackageAmountDetail(objtour);
            }
            ViewState["PaymentDetails"] = list;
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
    public void GetData()
    {
        try
        {
            objtour.Action = "INVP";
            objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);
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
                    //lblAck.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    lblBillAmnt.Value = item.numbaseAmt.ToString();

                    lblBilldt.Text = item.vchUpdatedOn.ToString();
                    //lblBkgdt.Text = item.dtIssudate;
                    lblBkgdt.Text = item.vchUpdatedOn;
                    lblVisitorNm.Text = item.vchVisitorName;
                    hdnMobile.Value = item.vchMobile;
                    hdnEmail.Value = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    //lblAdult.Text = item.intNoofPpl.ToString();
                    //lblChild.Text = item.intNoofChild.ToString();
                    lblPickUp.Text = item.Location;
                    lblTransactionMessage.Text = item.vchFailedStatus;
                    lblTransactionRefNo.Text = item.vchbookingRef;
                    lblBankRefNo.Text = item.vchChqueDDNo;
                    //lblFromTo.Text = item.FromDate + "    -To-    " + item.ToDate;
                    lblMRNO.Text = item.Particulars;
                    lblMRDt.Text = item.Arrival;
                    lblstate.Text = StateNM;
                    lblStateCode.Text = StateCode;
                    //lblTourDuration.Text = item.Departure;
                    lblTourDuration.Text = item.dtIssudate + "(" + item.Departure + ")";
                    lblRecvName.Text = item.vchReceiverName;
                    lblRecvAddress.Text = item.vchRecevierAddress;
                    lblGSTIN.Text = item.vchGSTIN;
                    lblRecvState.Text = item.vchState;
                    lblRecvStateCode.Text = item.vchStateCode;
                    
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }
}