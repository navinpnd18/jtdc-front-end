#region Page Info
//**********************************************************************************************
// File Name             : PrintMoneyReceipt.aspx
// Description           : This page is for print Money Receipt
// Created by            : Subhashree Chinaray
// Created on            :  25/11/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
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
using HotelManagement;
using System.Configuration;

public partial class HotelManagement_PrintMoneyReceipt : System.Web.UI.Page
{
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["PaymentId"]))
            {
                GetDetails();
            }
            lbldate.Text = System.DateTime.Now.ToString("dd-MMM-yyyy");
            lbldate1.Text = System.DateTime.Now.ToString("dd-MMM-yyyy");
        }
    }
    #endregion


    #region Member Function
    protected void GetDetails()
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "MR";

            objHotelBooking.ModeOfPayment = Convert.ToInt32(Request.QueryString["PaymentId"]);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }




            if (lstHotelBooking.Count > 0)
            {
                if (lstHotelBooking[0].IdentityTypeID == 1)
                {
                    PServiceTax.Visible = true;
                    PServiceTax1.Visible = true;
                    if (Convert.ToDateTime(lstHotelBooking[0].CheckinDate) < Convert.ToDateTime("01-Jul-2017"))
                    {
                        lblServiceTax1.Text = "Service Tax Number : AABCJ4014DSD002";
                        lblServiceTaxNo.Text = "Service Tax Number : AABCJ4014DSD002";
                    }
                    else
                    {
                        lblServiceTax1.Text = "GST Identification Number (GSTIN): "+JTDCGSTIN;
                        lblServiceTaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                    }


                }
                else
                {
                    PServiceTax.Visible = false;
                    PServiceTax1.Visible = false;
                }
                lblCustomerName.Text = lstHotelBooking[0].CustomerName;
                lblCustomerName1.Text = lstHotelBooking[0].CustomerName;
                lblUnit.Text = lstHotelBooking[0].PropertyName;
                lblUnit1.Text = lstHotelBooking[0].PropertyName;
                lblSlno.Text = lstHotelBooking[0].ChildAge1;
                lblSlno1.Text = lstHotelBooking[0].ChildAge1;
                lblBillDate.Text = lstHotelBooking[0].BillDate;
                lblBillDate1.Text = lstHotelBooking[0].BillDate;
                if (lstHotelBooking[0].ModeOfPayment == 1)
                {
                    lbldraftNo.Text = "Cash";
                }
                else if (lstHotelBooking[0].ModeOfPayment == 4)
                {
                    lbldraftNo.Text = "Card Swipe - " + lstHotelBooking[0].ChequeDDNo;
                }
                else
                {
                    lbldraftNo.Text = lstHotelBooking[0].ChequeDDNo;
                }
                lbldrawnOn.Text = lstHotelBooking[0].TotalAmount.ToString();
                hdndrawnOn.Value = lstHotelBooking[0].TotalAmount.ToString();
                //string[] rs=new string[2];
                //rs=lstHotelBooking[0].TotalAmount.ToString().Split('.');
                //if (rs.Count() == 1)
                //{
                //    hdndrawnOn.Value = Convert.ToInt64(lstHotelBooking[0].TotalAmount).ToString() ;
                //}
                //else if (rs.Count() == 2)
                //{
                //    hdndrawnOn.Value = Convert.ToInt64(rs[0]).ToString();
                //    hdndrawnPaisa.Value= Convert.ToInt64(rs[1]).ToString()   ;
                //}
                lblORSNo.Text = lstHotelBooking[0].BookingRefNo;




                lblCustomerName1.Text = lstHotelBooking[0].CustomerName;

                lblUnit1.Text = lstHotelBooking[0].PropertyName;

                lblSlno1.Text = lstHotelBooking[0].ChildAge1;

                lblBillDate1.Text = lstHotelBooking[0].BillDate;
                if (lstHotelBooking[0].ModeOfPayment == 1)
                {
                    lbldraftNo1.Text = "Cash";
                }
                else if (lstHotelBooking[0].ModeOfPayment == 4)
                {
                    lbldraftNo1.Text = "Card Swipe - " + lstHotelBooking[0].ChequeDDNo;
                }
                else
                {
                    lbldraftNo1.Text = lstHotelBooking[0].ChequeDDNo;
                }
                lbldrawnOn1.Text = lstHotelBooking[0].TotalAmount.ToString();
                hdndrawnOn1.Value = lstHotelBooking[0].TotalAmount.ToString();
                lblORSNo1.Text = lstHotelBooking[0].BookingRefNo;
            }
            else
            {
                lblCustomerName1.Text = string.Empty;
                lblUnit1.Text = string.Empty;
                lblSlno1.Text = string.Empty;
                lblBillDate1.Text = string.Empty;
                lbldrawnOn1.Text = string.Empty;
                lblORSNo1.Text = string.Empty;
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
        //lblORSNo.Text = Request.QueryString["ORSNO"].ToString();
        //lblCustomerName.Text = Request.QueryString["CName"].ToString();
        //lblsumRs.Text = Request.QueryString["AMT"].ToString();
        //lblBillDate.Text = Request.QueryString["BDate"].ToString();
        ////lblReamrks.Text = Request.QueryString["Remarks"].ToString();
    }
    #endregion
}