#region Page Info
//**********************************************************************************************
// File Name             : PrintOnlineBookingReceipt.aspx.cs
// Description           : This Page Prints Booking Receipt
// Created by            : Subhashree Chinaray
// Created on            : 17/07/2017
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : 
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using proxyHotelBooking;
using System.Reflection;
using System.Configuration;
using System.IO;

public partial class WebPortal_OnlineBooking_HotelBooking_PrintOnlineBookingReceiptt : System.Web.UI.Page
{
    #region Objects and Variables

    List<PaymentDetails> objPayment = null;
    HotelBooking_BLLClient proxy = null;
    HotelBook objBooking = null;

    string msg = null;

    string State = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    decimal lgTots = 0;
    bool smsFlag = true;
    bool mailFlag = true;
    private int pageSize = 10;
    private int pageIndex = 1;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {

                objBooking = new HotelBook();
                //objBooking.intPaymentId = Convert.ToInt16(((HiddenField)Page.PreviousPage.FindControl("HiddenField1")).Value);
                //objBooking.BookingRefNo = ((HiddenField)Page.PreviousPage.FindControl("HiddenField2")).Value;
                if (!string.IsNullOrEmpty(Request.QueryString["PaymentId"]))
                {
                    objBooking.intPaymentId = Convert.ToInt32(Request.QueryString["PaymentId"]);
                    objBooking.BookingRefNo = Request.QueryString["BrefNo"];
                }
                else
                {
                    objBooking.intPaymentId = Convert.ToInt32(Request.Form["PaymentId"]);
                    objBooking.BookingRefNo = Request.Form["BrefNo"];
                }
                lblBookingNo.Text = objBooking.BookingRefNo;

                using (proxy = new HotelBooking_BLLClient())
                {
                    objPayment = proxy.GetPaymentDetails(Convert.ToInt32(objBooking.intPaymentId));
                }

                if (objPayment[0].intPropertyTypeID == 1)
                {
                    lblServicetaxNo.Visible = true;
                    if (Convert.ToDateTime(objPayment[0].consumerId) < Convert.ToDateTime("01-Jul-2017"))
                    {

                        lblServicetaxNo.Text = "Service Tax Number : AABCJ4014DSD002";
                    }
                    else
                    {

                        lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                    }

                }
                else
                {
                    lblServicetaxNo.Visible = false;

                }

                hdnPropertyID.Value = objPayment[0].intPaymentId.ToString();
                hdnBookingId.Value = objPayment[0].intBookingId.ToString();
                lblCustomerAddress.Text = objPayment[0].Addresss;
                lblCustomerNm.Text = objPayment[0].VisitorName;
                lblIdentityType.Text = objPayment[0].additionalInfo1;
                lblIdentityNo.Text = objPayment[0].IdentityNo;
                lblEmailID.Text = objPayment[0].userEMailID;
                lblMobNo.Text = objPayment[0].userMobileNumber;
                lblStatus.Text = objPayment[0].strPaymentStatus;
                lblTranNo.Text = objPayment[0].strTransactinNo;
                lblBankRefNo.Text = objPayment[0].strReferenceNo;
                lblHotelName.Text = objPayment[0].strAttribute2;
                lblHotelMobileNo.Text = objPayment[0].Mobile;
                lblBookingDt.Text = objPayment[0].TxnDate;
                lblCheckIndt.Text = objPayment[0].strAttribute3.ToString();
                lblCheckOutdt.Text = objPayment[0].strAttribute4.ToString();
                lblCheckInTime.Text = (objPayment[0].strAttribute3.Split(' '))[1];
                lblCheckoutTime.Text = (objPayment[0].strAttribute4.Split(' '))[1];
                HdnNoofRoom.Value = objPayment[0].strAttribute5.ToString();
                hdnRoomType.Value = objPayment[0].strAttribute1.ToString();
                hdnHtlManagerMail.Value = objPayment[0].additionalInfo4.ToString();
                lblRecvName.Text = objPayment[0].vchReceiverName;
                lblRecvAddress.Text = objPayment[0].vchRecevierAddress;
                lblRecvState.Text = objPayment[0].vchState;
                lblRecvStateCode.Text = objPayment[0].vchstatecode.ToString();
                lblGSTIN.Text = objPayment[0].vchGSTIN.ToString();
                lblMRNO.Text = objPayment[0].vchMRNumber.ToString();
                lblMRDt.Text = objPayment[0].consumerId.ToString();
                //lblPlaceOfSuppl.Text = State;
                lblstate.Text = State;
                lblStateCode.Text = StateCode;
                lblNoofDay.Text = objPayment[0].NoOfDay.ToString();
                lblBookingMode.Text = objPayment[0].SettlementType.ToString();
                lblPaymentMode.Text = objPayment[0].currency.ToString();
                grdRoomDetails.DataSource = objPayment;
                grdRoomDetails.DataBind();
                // Added in 12-07-2017 by subhashree chinaray

                if (objPayment.Count > 0)
                {
                    List<PaymentDetails> lstresult = objPayment.GroupBy(l => l.RoomID).Select(cl => new PaymentDetails
                    {
                        //NoofBooking = cl.First().NoofBooking,
                        //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                        TotalAmt = cl.First().TotalAmt
                    }).ToList();

                    lgTots = lstresult.AsEnumerable().Sum(row => row.TotalAmt);
                    Label lblTotAmount = (Label)grdRoomDetails.FooterRow.FindControl("lblTotAmount");
                    lblTotAmount.Text = lgTots.ToString("0.00");
                    hdnAmount.Value = lgTots.ToString("0.00");

                }
                GetTaxAmount();
                hdnAmountPaid.Value = (Convert.ToDecimal(hdnAmount.Value) + objPayment[0].Amount).ToString();
                //if (Request.QueryString["AuthStatus"] == "0300")
                //{
                //    divMsg.InnerHtml = " <p>Thank you for your booking.<br />Your booking is CONFIRMED and is subject to the booking terms and conditions.<br />Click on the following button for your printable voucher.</p>";
                //}
                //else if (Request.QueryString["AuthStatus"] == "0399")
                //{
                //    divMsg.InnerHtml = " <p>Your Transaction is Canceled.</p>";
                //}
                //else if (Request.QueryString["AuthStatus"] == "NA")
                //{
                //    divMsg.InnerHtml = " <p>Your Transaction is Canceled.</p>";
                //}
                //else if (Request.QueryString["AuthStatus"] == "0002")
                //{
                //    divMsg.InnerHtml = " <p>Thank you for your booking.<br />Your Transaction is Pending.</p>";
                //}
                //else if (Request.QueryString["AuthStatus"] == "0001")
                //{
                //    divMsg.InnerHtml = "<p>Your Transaction is Canceled.</p>";
                //}
                //if (msg == "59")
                //    throw new Exception("Error Occured from DB.");


            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }

        }

    }

    protected void GetTaxAmount()
    {
        PaymentDetails objTaxDetails = new PaymentDetails();
        List<PaymentDetails> lstTaxDetails = new List<PaymentDetails>();
        try
        {
            objTaxDetails.Action = "BA";
            objTaxDetails.intBookingId = Convert.ToInt32(hdnBookingId.Value);
            objTaxDetails.intPaymentId = Convert.ToInt32(hdnPropertyID.Value);
            objTaxDetails.TotalAmt = Convert.ToDecimal(hdnAmount.Value);
            using (HotelBooking_BLLClient proxy = new HotelBooking_BLLClient())
            {
                lstTaxDetails = proxy.GetTaxAmountDetails(objTaxDetails);
            }

            grdPaymentDetails.DataSource = lstTaxDetails;
            grdPaymentDetails.DataBind();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objTaxDetails = null;
            lstTaxDetails = null;
        }
    }
    //private StateBag PreviousPageViewState
    //{
    //    get
    //    {
    //        StateBag returnValue = null;
    //        if (PreviousPage != null)
    //        {
    //            Object objPreviousPage = (Object)PreviousPage;
    //            MethodInfo objMethod = objPreviousPage.GetType().GetMethod("ReturnViewState");
    //            return (StateBag)objMethod.Invoke(objPreviousPage, null);
    //        }
    //        return returnValue;
    //    }
    //}

    protected void grdRoomDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
}