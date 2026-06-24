#region Page Info
//**********************************************************************************************
// File Name             : MakePayment.aspx.cs
// Description           : This page is for Make Payment of Offline Hotel Booking
// Created by            :  Kunja Bihari Sahoo
// Created on            :  22/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_OFFLINE_HOTELBOOKING_ADD,USP_JTDC_HM_OFFLINE_HOTELBOOKING_VIEW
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
using CommonService;


    public partial class PaymentHistoryDetails : System.Web.UI.Page
    {
        OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
        List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
        private int pageSize = 10;
        private int pageIndex = 1;
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["BId"]))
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
                objHotelBooking.Action = "PD";
                objHotelBooking.BookingID = Convert.ToInt32(Request.QueryString["BId"]);
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }

                if (lstHotelBooking.Count > 0)
                {
                    grdPaymentHistory.DataSource = lstHotelBooking;
                    grdPaymentHistory.DataBind();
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
        #endregion

        #region Grid rowdatabound
        protected void grdPaymentHistory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }
        #endregion
    }
