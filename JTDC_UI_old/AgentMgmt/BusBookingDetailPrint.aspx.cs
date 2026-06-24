#region Page Info
//**********************************************************************************************
// File Name             : BusBookingDetail.aspx.cs
// Description           : This page View Bus booking detail
// Created by            :  Subhashree Chinaray
// Created on            :  01/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_TM_BookingBus]
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;

public partial class AgentMgmt_BusBookingDetailPrint : System.Web.UI.Page
{

    #region MemberVariable

    ManageBus objbus = new ManageBus();
    List<ManageBus> listbus = new List<ManageBus>();
    #endregion

    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["SId"] != null)
        {

            FillGridviewAccomo();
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


    protected void FillGridviewAccomo()
    {
        objbus = new ManageBus();
        objbus.Action = "BH";
        //--------------------------user type----------------------------------------

        objbus.RouteNameId = 2;
        objbus.BookingId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            listbus = proxy.ViewBusBooking(objbus);
        }
        foreach (var item in listbus)
        {
            lblBusName.Text = item.BusName;
            LblTicketNo.Text = item.TicketNo;
            lblBookingDt.Text = item.BookingDate;
            lblFromTo.Text = item.RouteFrom + " - " + item.RouteTo;
            lblcusto.Text = item.CustomerName;
            lblmbl.Text = item.CustomerMob;
            lblbase.Text = item.BusFare.ToString();
            lbldis.Text = item.Discount.ToString();
            Lblservicetax.Text = item.ServiceTax.ToString();
            lblseatNo.Text = item.SeatNos;

        }

    }
}