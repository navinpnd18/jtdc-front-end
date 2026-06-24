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
using System.Configuration;

public partial class HotelManagement_PrintHotelInvoice : System.Web.UI.Page
{
    #region Member Variables
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    decimal lgTots = 0;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["BID"]))
            {
                GetDetails();
            }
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
                    lblServiceTaxNo.Visible = true;
                    if (Convert.ToDateTime(lstHotelBooking[0].BillDate) < Convert.ToDateTime("01-Jul-2017"))
                    {
                       
                        lblServiceTaxNo.Text = "Service Tax Number : AABCJ4014DSD002";
                    }
                    else
                    {

                        lblServiceTaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                    }

                }
                else
                {
                    lblServiceTaxNo.Visible = false;
                   
                }
                hdnHotelID.Value = lstHotelBooking[0].PropertyID.ToString();
                lblBillNo.Text = lstHotelBooking[0].ChequeDDNo.ToString();
                lblDate.Text = lstHotelBooking[0].Relation;
                lblORSNo.Text = lstHotelBooking[0].BookingRefNo.ToString();
                lblUnit.Text = lstHotelBooking[0].PropertyName.ToString();
                lblName.Text = lstHotelBooking[0].CustomerName.ToString();
                lblAddress.Text = lstHotelBooking[0].Address.ToString();
              
                lblbookingTm.Text = lstHotelBooking[0].IssueDate.ToString();
                lblCheckInDate.Text = lstHotelBooking[0].CheckinDate.ToString();
                lblCheckOutDate.Text = lstHotelBooking[0].CheckOutDate.ToString();
                lblCheckInTime.Text = lstHotelBooking[0].CheckinTime.ToString();
                lblCheckOutTime.Text = lstHotelBooking[0].CheckOutTime.ToString();
                lblDiscount.Text = lstHotelBooking[0].Discount.ToString();
                hdnSubTot.Value = lstHotelBooking[0].TaxPercentage.ToString();
                hdnRounded.Value = lstHotelBooking[0].ChildAge1.ToString();
                hdnRoundedAmt.Value = lstHotelBooking[0].TaxAmount.ToString();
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
            objHotelBooking.ExtraPersonRate = Convert.ToDecimal(hdnSubTot.Value);
            objHotelBooking.ChequeDDNo = hdnRounded.Value;
            objHotelBooking.Discount = Convert.ToDecimal(hdnRoundedAmt.Value);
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
            if (e.Row.Cells[11].Text == "0" || e.Row.Cells[11].Text == "")
            {
                grdRoomDetails.Columns[10].Visible = false;
                grdRoomDetails.Columns[11].Visible = false;
                grdRoomDetails.Columns[12].Visible = false;

            }
            else
            {
                grdRoomDetails.Columns[10].Visible = true;
                grdRoomDetails.Columns[11].Visible = true;
                grdRoomDetails.Columns[12].Visible = true;
            }
        }


    }
}