#region Page Info
//**********************************************************************************************
// File Name             : PrintHotelInvoice.aspx
// Description           : This page is for view Invoice details
// Created by            :  Kunja Bihari Sahoo
// Created on            :  08/04/2016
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
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using esms_client;
using MailEngine;
using System.Configuration;
public partial class HotelManagement_HotelInvoiceDetails : System.Web.UI.Page
{
    #region Member Variables
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    decimal lgTots = 0;
    bool smsFlag = true;
    bool mailFlag = true;
    private int pageSize = 10;
    private int pageIndex = 1;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["BID"]))
            {

                try
                {
                    GetDetails();


                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                    try
                    {
                       ConfigureSMSForBooking();
                    }
                    catch (Exception)
                    {
                        smsFlag = false;
                    }

                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



                    ///////////---------------------Send Mail
                    //===========================================================================================================================================

                    string From = TICEmail;
                    string To = hdnEmailId.Value;
                    string mailbody = "Invoice is generated successfully against Hotel booking number " + lblORSNo.Text + " .";
                        
                    //PopulateBody(lblORSNo.Text);

                    ////CommonMail mail = new CommonMail();
                    try
                    {
                       //// mail.SendMail("Hotel Invoice Generate Confirmation", From, To, mailbody);

                        CommonHelper.SendEMail(From, To, "Hotel Invoice Generate Confirmation",null,mailbody, "", "");

                    }
                    catch (Exception)
                    {
                        mailFlag = false;
                    }

                    //===========================================================================================================================================

                }

                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
                }
            }
        }
    }
    #region Member Function

    protected void ConfigureSMSForBooking()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(hdnMblNo.Value, "Invoice is generated successfully against Hotel booking number " + lblORSNo.Text + " .");
        }
        catch (Exception ex)
        {
            throw ex;
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }
    private string PopulateBody(string BookingRefno)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/HotelBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Hotel Booking !");
        body = body.Replace("{Message1}", "Invoice is generated successfully against Hotel booking number " + BookingRefno + " .");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;
    }


    protected void GetDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "GI";
            objHotelBooking.BookingID = Convert.ToInt32(Request.QueryString["BID"]);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            if (lstHotelBooking.Count > 0)
            {

                if (lstHotelBooking[0].IdentityTypeID == 1)
                {
                    lblServicetaxNo.Visible = true;
                    if (Convert.ToDateTime(lstHotelBooking[0].BillDate) < Convert.ToDateTime("01-Jul-2017"))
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


                hdnHotelID.Value = lstHotelBooking[0].PropertyID.ToString();
                lblBillNo.Text = lstHotelBooking[0].ChequeDDNo.ToString();
                lblDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                lblORSNo.Text = lstHotelBooking[0].BookingRefNo.ToString();
                lblUnit.Text = lstHotelBooking[0].PropertyName.ToString();
                lblName.Text = lstHotelBooking[0].CustomerName.ToString();
                lblAddress.Text = lstHotelBooking[0].Address.ToString();
                
                lblBookingTm.Text = lstHotelBooking[0].IssueDate.ToString();
                lblCheckInDate.Text = lstHotelBooking[0].CheckinDate.ToString();
                lblCheckOutDate.Text = lstHotelBooking[0].CheckOutDate.ToString();
                lblCheckInTime.Text = lstHotelBooking[0].CheckinTime.ToString();
                lblCheckOutTime.Text = lstHotelBooking[0].CheckOutTime.ToString();
                lblDiscount.Text = lstHotelBooking[0].Discount.ToString();
                hdnMblNo.Value = lstHotelBooking[0].MobileNo.ToString();
                hdnEmailId.Value = lstHotelBooking[0].EmailID.ToString();
                hdnAmount.Value = lstHotelBooking[0].EmailID.ToString();
                grdRoomDetails.DataSource = lstHotelBooking;
                grdRoomDetails.DataBind();

                if (lstHotelBooking.Count > 0)
                {
                    List<OfflineHotelBooking> lstresult = lstHotelBooking.GroupBy(l => l.RoomID).Select(cl => new OfflineHotelBooking
                    {
                        //NoofBooking = cl.First().NoofBooking,
                        //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                        TotalAmount = cl.First().Amount
                    }).ToList();

                    lgTots = lstresult.AsEnumerable().Sum(row => row.TotalAmount);
                    Label lblTotAmount = (Label)grdRoomDetails.FooterRow.FindControl("lblTotAmount");
                    lblTotAmount.Text = lgTots.ToString("0.00");
                    hdnAmount.Value = lgTots.ToString("0.00");

                }


                GetTaxAmount();
                //List<OfflineHotelBooking> listAmountDetails = (List<OfflineHotelBooking>)Session["PaymentDetails"];
                //grdPaymentDetails.DataSource = listAmountDetails;
                //grdPaymentDetails.DataBind();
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
    }
    protected void GetTaxAmount()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "NTA";
            objHotelBooking.BookingID = Convert.ToInt32(Request.QueryString["BID"]);
            objHotelBooking.PropertyID = Convert.ToInt32(hdnHotelID.Value);
            objHotelBooking.Amount = Convert.ToDecimal(hdnAmount.Value) - Convert.ToDecimal(lblDiscount.Text);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            grdPaymentDetails.DataSource = lstHotelBooking;
            grdPaymentDetails.DataBind();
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
    }
    #endregion
    protected void grdRoomDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        //    Label lblAmount = (Label)e.Row.FindControl("lblAmount");

        //    lgTots = lgTots + Convert.ToDecimal(lblAmount.Text);

        //}
        //if (e.Row.RowType == DataControlRowType.Footer)
        //{
        //    Label lblTotAmount = (Label)e.Row.FindControl("lblTotAmount");
        //    lblTotAmount.Text = lgTots.ToString("0.00");
        //    hdnAmount.Value = lgTots.ToString("0.00");
        //}

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[9].Text == "0" || e.Row.Cells[9].Text == "")
            {
                grdRoomDetails.Columns[8].Visible = false;
                grdRoomDetails.Columns[9].Visible = false;
                grdRoomDetails.Columns[10].Visible = false;

            }
            else
            {
                grdRoomDetails.Columns[8].Visible = true;
                grdRoomDetails.Columns[9].Visible = true;
                grdRoomDetails.Columns[10].Visible = true;
            }
        }
    }
}
