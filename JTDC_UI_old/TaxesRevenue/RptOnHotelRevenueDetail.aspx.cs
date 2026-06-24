#region Page Info
//**********************************************************************************************
// File Name             : RptOnHotelRevenueDetail.aspx.cs
// Description           : This page View Hotel booking detail
// Created by            :  Subhashree Chinaray
// Created on            :  06/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_GET_BOOKING_HISTORY]
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;


public partial class TaxesRevenue_RptOnHotelRevenueDetail : System.Web.UI.Page
{
    #region MemberVariable
    BookingHistoryE objReportRavenue = new BookingHistoryE();
    List<BookingHistoryE> ObjList = new List<BookingHistoryE>();

    List<Room> ObjListRoom = new List<Room>();
   
   
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["BID"] != null)
        {
            GetData();
            FillPaymentDetails();
            FillGridviewAccomo();
        }
    }
    #endregion


    #region MemberFunction

    protected void FillGridviewAccomo()
    {
        objReportRavenue=new BookingHistoryE();
        objReportRavenue.Action = "R";
        objReportRavenue.intBookingId = Convert.ToInt32(Request.QueryString["BID"]);
        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        {
            ObjListRoom = proxy.GetHotelBookingRoom(objReportRavenue);
        }
        grvAccomm.DataSource = ObjListRoom;
        grvAccomm.DataBind();

    }

    public void GetData()
    {

        try
        {

            objReportRavenue.Action = "VR";
            objReportRavenue.intBookingId = Convert.ToInt32(Request.QueryString["BID"]);
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                ObjList = proxy.GetBookingHistory(objReportRavenue);
            }
            if (ObjList.Count > 0)
            {
                foreach (var item in ObjList)
                {
                    lblBookingRef.Text = item.BookingRefNo;
                    lblHotelNm.Text = item.HotelName;
                    lblCheckindt.Text = item.CheckInDate;
                    lblCheckOutDt.Text = item.CheckOutDate;
                    lblCustomer.Text = item.CustomerName;
                    lblAddress.Text = item.Addresss;
                    lblChckInTm.Text = item.CheckinTime;
                    lblCheckOutTm.Text = item.CheckOutTime;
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
        objReportRavenue = new BookingHistoryE();
        //list = new List<TourPackage>();
        List<Amount> list = new List<Amount>();
        try
        {

            objReportRavenue.Action = "T";
            objReportRavenue.intBookingId = Convert.ToInt32(Request.QueryString["BID"]);

            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                list = proxy.GetHotelBookingPayment(objReportRavenue);
            }
           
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
            objReportRavenue = null;
            list = null;
        }
    }

    #endregion
}