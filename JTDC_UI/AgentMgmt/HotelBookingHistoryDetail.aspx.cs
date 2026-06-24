#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingHistoryDetail.aspx.cs
// Description           : This page View Hotel booking detail
// Created by            :  Subhashree Chinaray
// Created on            :  05/08/2016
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
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using PropertyManagement;
using HotelManagement;
using CommonService;

public partial class AgentMgmt_HotelBookingHistoryDetail : System.Web.UI.Page
{


    #region Member Variable

    BookingHistoryE objBookingHis = new BookingHistoryE();
    List<BookingHistoryE> ListBookingHis = new List<BookingHistoryE>();
    List<Amount> ListPayment = new List<Amount>();
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
            
           if (Request.QueryString["SId"] != null)
        {

                GetData();
                FillGridview();
                Fillpayment();
            }
           if (!string.IsNullOrEmpty(Request.QueryString["Csts"]))
           {
               if (Request.QueryString["Csts"] == "1")
               {
                   DivPrint.Visible = false;
               }

               else
               {
                   DivPrint.Visible = true;
               }

           }
    }

    #endregion



    #region Member Function

    #region Member Function
    protected void GetData()
    {
        objBookingHis = new BookingHistoryE();

        objBookingHis.Action = "V";
        objBookingHis.intEntityType = 2;
        objBookingHis.intBookingId =Convert.ToInt32( Request.QueryString["SId"]);
        //--------------------------user type----------------------------------------

        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        {
            ListBookingHis = proxy.GetBookingHistory(objBookingHis);
        }
        foreach (var item in ListBookingHis)
        {
            lblBookingRef.Text = item.BookingRefNo;
            lblHotlNm.Text = item.HotelName;
            lblCustNm.Text = item.CustomerName;
            lblAddress.Text = item.Addresss;
            lblcheckIn.Text = item.CheckInDate;
            lblCheckOut.Text = item.CheckOutDate;
            if(item.intCancelStatus==1)
            {
                lblststuas.Text = "Booking is already cancelled";

            }
            if (item.intExtendStatus == 1)
            {
                lblststuas.Text = "Booking is already extended";
            }
            //string[] taxarray = item.TaxAmount.Split('/');
            //if (taxarray.Count() > 0)
            //{

            //    lblServiceTx.Text=
            //}

            //lblServiceTx.Text=
            //lblTotalAmnt.Text = item.TotalAmount.ToString();
            //lblPaidAmt.Text = item.PaidAmount.ToString();
           
        }

    }
    protected void FillGridview()
    {
        objBookingHis = new BookingHistoryE();
        objBookingHis.Action = "R";

        objBookingHis.intBookingId =Convert.ToInt32( Request.QueryString["SId"]);


        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        {
            ListBookingHis = proxy.GetBookingHistory(objBookingHis);
        }
        grvRoomDetail.DataSource = ListBookingHis;
        grvRoomDetail.DataBind();
        
    }


    protected void Fillpayment()
    {

        objBookingHis = new BookingHistoryE();
        objBookingHis.Action = "T";

        objBookingHis.intBookingId = Convert.ToInt32(Request.QueryString["SId"]);


        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        {
            ListPayment = proxy.GetHotelBookingPayment(objBookingHis);
        }
        grdPayment.DataSource = ListPayment;
        grdPayment.DataBind();

    }
    #endregion


    #endregion


}
