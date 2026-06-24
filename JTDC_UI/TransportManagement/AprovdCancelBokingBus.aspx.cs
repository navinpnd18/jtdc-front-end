#region Page Info
//**********************************************************************************************
// File Name             : ApprovedCancelBooking.aspx
// Description           : This page is for Approve cancel hotel booking for 
// Created by            :  Kunja Bihari Sahoo
// Created on            :  22/04/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_CANCEL_HOTELBOOKING,USP_JTDC_HM_CANCEL_HOTELBOOKING_VIEW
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
using Transport;
using System.IO.Compression;

public partial class TransportManagement_AprovdCancelBokingBus : System.Web.UI.Page
{
    #region Memeber Variables
    ManageBus objManageBus = new ManageBus();
    List<ManageBus> ObjCat = new List<ManageBus>();
    string strRetval = string.Empty;
    string message = string.Empty;
    #endregion


    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillGridview();
        }
        txtFromDt.Attributes.Add("readonly", "true");
        txtToDt.Attributes.Add("readonly", "true");
    }
    #endregion

    #region Member Function
    protected void FillGridview()
    {
        objManageBus.Action = "QQ";
        objManageBus.RouteFrom = txtFromDt.Text == "" ? "" : txtFromDt.Text;
        objManageBus.RouteTo = txtToDt.Text == "" ? "" : txtToDt.Text;
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = proxy.ViewBusBooking(objManageBus);
        }
        grdBus.DataSource = ObjCat;
        grdBus.DataBind();
        if (ObjCat.Count > 0)
        {
            btnSubmit.Visible = true;
        }
        else
        {
            btnSubmit.Visible = false;
        }
    }
    private List<ManageBus> ConvertToList()
    {
        List<ManageBus> lstHotelBooking = new List<ManageBus>();
        ManageBus objHotelBooking = new ManageBus();
        foreach (GridViewRow row in this.grdBus.Rows)
        {
            CheckBox chkItem = (CheckBox)grdBus.Rows[row.RowIndex].FindControl("chkSelectSingle");
            HiddenField hdnCancelID = (HiddenField)grdBus.Rows[row.RowIndex].FindControl("hdnCancelID");
            HiddenField hdnBookingID = (HiddenField)grdBus.Rows[row.RowIndex].FindControl("hdnBookingID");

            if (chkItem.Checked == true)
            {
                objHotelBooking = new ManageBus();
                objHotelBooking.TBusDtailsId = Convert.ToInt32(hdnCancelID.Value);
                objHotelBooking.BookingId = Convert.ToInt32(hdnBookingID.Value);
                lstHotelBooking.Add(objHotelBooking);
            }
        }
        return lstHotelBooking;
    }

    protected void ApproveCancelRequest()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        ManageBus objUpdateHotelBooking = new ManageBus();
        try
        {
            objUpdateHotelBooking.Action = "PC";
            List<ManageBus> lstXML = ConvertToList();
            objUpdateHotelBooking.XMlSeat = lstXML;
            objUpdateHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                RetValue = proxy.AddBusBooking(objUpdateHotelBooking);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AprovdCancelBokingBus.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }

        catch (FaultException ex)
        {
            objUpdateHotelBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objUpdateHotelBooking = null; }
    }

    #endregion
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridview();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        ApproveCancelRequest();
    }
}