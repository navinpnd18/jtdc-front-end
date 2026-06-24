using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;


public partial class BusCancelInvoice : System.Web.UI.Page
    {
    ManageBus objManageBus = new ManageBus();
    List<ManageBus> ObjCat = new List<ManageBus>();
  
        #region Page event
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
                {
                  GetData();
                  
                }
            }
        }
        #endregion
        #region Member Function

        public void GetData()
        {
            objManageBus.Action = "YYY";
            objManageBus.BookingId = Convert.ToInt32(Request.QueryString["SId"]);
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.ViewBusBooking(objManageBus);
            }
            foreach (var item in list)
            {
                //hdnBookingId.Value = item.BookingId.ToString();
                lblFrom.Text = item.RouteFrom;
                lblTo.Text = item.RouteTo;
                txtDeparture.Text = item.StartDeparture;
                txtArrival.Text = item.EndingArival;
                lblBusNm.Text = item.BusName;
                lblFare.Text = item.BusFare.ToString();
                lblDateJourny.Text = item.BookingDate;
                lblNoOfPerson.Text = item.SeatNos;
                lblTktNo.Text = item.TicketNo;
                lblFare.Text = item.BusFare.ToString();
                lblDedcted.Text = item.ServiceTax.ToString();  //Deducted Amt
                lblVat.Text = item.TaxValue.ToString(); //Paid Amount
                lblRefund.Text = (item.BusFare - (item.ServiceTax + item.TaxValue)).ToString();
            }
        }
        
        #endregion
    }
