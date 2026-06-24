#region Page Info
//**********************************************************************************************
// File Name             : BusBookingExtend.aspx.cs
// Description           : This page used to Extend Bus booking 
// Created by            :  Subhashree Chinaray
// Created on            :  02/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_TM_BookingBus]
// ***************************************************************************************************************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class AgentMgmt_BusBookingExtend : System.Web.UI.Page
{

    #region Memeber Variables
    ManageBus objManageBus = new ManageBus();
    List<ManageBus> ObjLst = new List<ManageBus>();
    string strRetval = string.Empty;
    string message = string.Empty;
    #endregion

    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            if (Request.QueryString["BId"] != null)
            {

            GetData();

            }
            //hdnUser.Value = Request.Form["UserId"];
            divMsg.Visible = false;
            btnCancel.Enabled = false;

        }
    }
    #endregion


    #region Member Function


    public void GetData()
    {
        objManageBus.Action = "GE";

        objManageBus.BookingId = Convert.ToInt32(Request.QueryString["BId"]);
        //objManageBus.BookingId = 1059;
        //objMangeVehicle.UserTypeId = Convert.ToInt32(Request.Form["UserId"]);
        List<ManageBus> list = new List<ManageBus>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.ViewBusBooking(objManageBus);
        }

        foreach (var item in list)
        {
            hdnBookingId.Value = item.BookingId.ToString();
            lblFrom.Text = item.RouteFrom;
            hdnSS.Value = item.StreamStatus.ToString();
            lblTo.Text = item.RouteTo;
            lblBusName.Text = item.BusName;
            lblBookingDate.Text = item.BookingDate;
            lblDepature.Text = item.StartDeparture;
            lblArrival.Text = item.EndingArival;
            lblSeatNo.Text = item.SeatNos;
            lblInvoice.Text = item.Source;
            lblTktNo.Text = item.TicketNo;
            lblPaymentAmt.Text = item.AfterServiceTaxAmt.ToString();
            hdnUser.Value = item.UserTypeId.ToString();
            hdnUserId.Value = item.CreatedBy.ToString();
            hdnBusId.Value = item.BusDtailsId.ToString();
        }
    }
    protected void ExtendedBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objManageBus = new ManageBus();
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {

                objManageBus.Action = "EE";
                objManageBus.BookingId = Convert.ToInt32(hdnBookingId.Value);
                objManageBus.CreatedBy = Convert.ToInt32(hdnUserId.Value);
                objManageBus.BookingDate = txtPickupDate.Text;
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    RetValue = proxy.AddBusBooking(objManageBus);
                }
                string[] rtnVal = new string[4];
                rtnVal = RetValue.Split('/');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ExtendedBusPrintReceipt.aspx?Booking=" + rtnVal[1] + "&User=" + hdnUser.Value + "&OldTicketNo=" + lblTktNo.Text + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);

            }
            else
            {
                strRetval = ValidateAll();
                ScriptManager.RegisterStartupScript(btnCancel, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            }
        }

        catch (FaultException ex)
        {
            objManageBus = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objManageBus = null; }
    }
    #endregion


    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ExtendedBooking();
    }

    protected string ValidateAll()
    {
        try
        {

            if (txtPickupDate.Text == string.Empty)
            {
                txtPickupDate.Focus();
                return strRetval = "Please select Extended Booking Date";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtPickupDate, "Extended Booking Date") != "PASS")
                {
                    txtPickupDate.Focus();
                    return strRetval = CommonHelper.ValidateTextbox_First_Char(txtPickupDate, "Extended Booking Date");
                }
            }

            return "1";
        }
        catch { return txtPickupDate.ClientID + ";Sorry ! You can not Extend Booking !"; }
    }
    protected void btnCheck_Click(object sender, EventArgs e)
    {
        try
        {

            if ((strRetval = ValidateAll()) == "1")
            {

                objManageBus.Action = "CA";
                objManageBus.BookingDate = txtPickupDate.Text;
                objManageBus.RouteFrom = lblFrom.Text;
                objManageBus.RouteTo = lblTo.Text;
                objManageBus.BusDtailsId = Convert.ToInt32(hdnBusId.Value);
                objManageBus.StreamStatus = Convert.ToInt32(hdnSS.Value);
                List<ManageBus> list = new List<ManageBus>();
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    list = proxy.ViewBusBooking(objManageBus);
                }
                foreach (var item in list)
                {

                    hdnSeatAvl.Value = item.BlockSeats + "," + item.Descp;
                    hdnSS.Value = item.SeatAvaible.ToString();
                    if (hdnSeatAvl.Value.Contains(lblSeatNo.Text))
                    {
                        divMsg.Visible = true;
                        lblMsg.Text = "Seat Not Available";
                        btnCancel.Enabled = false;
                    }
                    else
                    {
                        divMsg.Visible = true;
                        lblMsg.Text = "Seat Available";
                        btnCancel.Enabled = true;
                    }
                }

            }
            else
            {
                strRetval = ValidateAll();
                ScriptManager.RegisterStartupScript(btnCancel, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            }

        }

        catch (FaultException ex)
        {
            objManageBus = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
    }
}