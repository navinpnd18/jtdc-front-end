#region Page Info
//**********************************************************************************************
// File Name             : PrintBookingDetail.aspx.cs
// Description           : This page print Tour Package invoice
// Created by            :  Subhashree Chinaray
// Created on            :  08/11/2017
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
using System.Configuration;
public partial class TouristPlace_PrintBookingDetail : System.Web.UI.Page
{
    #region MemberVariable
    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    List<Accomodation> listAcc = null;
    List<PackageDetail> listPkd = null;
    string StateNM = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    #endregion


    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Boking"] != null)
        {
            GetData();
            FillPaymentDetails();
            FillGridviewAccomo();
            FillGridviewPackageDetail();
        }
         
    }
    #endregion

    #region MemberFunction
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
                lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                foreach (var item in list)
                {
                    lblInvNo.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    //lblBillAmnt.Value = item.numbaseAmt.ToString();
                    //lblFromTo.Text = item.FromDate + "    -To-    " + item.ToDate;
                    // lblBilldt.Text = item.vchUpdatedOn;
                    lblbkgdt.Text = item.vchUpdatedOn;
                    lblName.Text = item.vchVisitorName;
                    //hdnMbl.Value = item.vchMobile;
                    //hdnEmailId.Value = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    lblPick.Text = item.Location;
                    //lblAdult.Text = item.intNoofPpl.ToString();
                    //lblchild.Text = item.intNoofChild.ToString();
                    lblMRNO.Text = item.Origin;
                    lblMRDt.Text = item.Arrival;
                    lblstate.Text = StateNM;
                    lblStateCode.Text = StateCode;
                    lblTourDuration.Text = item.bookingDt + "(" + item.vchFileName + ")";
                    lblRecvName.Text = item.vchReceiverName;
                    lblRecvAddress.Text = item.vchRecevierAddress;
                    lblGSTIN.Text = item.vchGSTIN;
                    lblRecvState.Text = item.vchState;
                    lblRecvStateCode.Text = item.vchStateCode;
                    if (item.intCancelStatus == 1)
                    {
                        //tdCancl.Visible = true;
                        //tdCancll.Visible = true;
                        lblCancelSts.Text = "Cancelled";
                    }
                    else
                    {
                        lblCancelSts.Text = string.Empty;
                        //tdCancl.Visible = false;
                        //tdCancll.Visible = false;

                    }
                    lblBkgType.Text = item.BookingAvail;
                    lblModePay.Text = item.ShowinWebsite;
                    lblCardNo.Text = item.vchSnipetE;
                    lblBookingSts.Text = item.HotelNameS;

                }

                //Send Email
                //SendMail(list[0].vchEmailId,list[0].vchInvoiceNo,list[0].PackageName);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }

    protected void FillGridviewAccomo()
    {
        listAcc = new List<Accomodation>();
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


    protected void FillGridviewPackageDetail()
    {
        listPkd = new List<PackageDetail>();
        objtour = new TourPackage();
        objtour.Action = "RBD";
        objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);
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

    #endregion

}