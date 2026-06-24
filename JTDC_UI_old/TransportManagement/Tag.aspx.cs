#region Page Info
//**********************************************************************************************
// File Name             : Tag.aspx.cs
// Description           : This page View Bus details
// Created by            :  Swasti Shashwati Jena
// Created on            :  04/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_ManageBus
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.IO;
using esms_client;



public partial class Tag : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    TransporterRegd objTransporterRegd = new TransporterRegd();
    List<TransporterRegd> ObjList = new List<TransporterRegd>();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    string message = string.Empty;
    string message2 = string.Empty;
    string strRetval = string.Empty;
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["TransporterId"]))
            {
                hddnTransporterId.Value =Server.UrlDecode( Request.QueryString["TransporterId"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PickUpDate"]))
            {
                hddnPickUpDate.Value =Server.UrlDecode( Request.QueryString["PickUpDate"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PickUpTime"]))
            {
                HddnPickUpTime.Value =Server.UrlDecode( Request.QueryString["PickUpTime"]);
            }

            if (!string.IsNullOrEmpty(Request.QueryString["VisitorName"]))
            {
                HddnVisitorNm.Value =Server.UrlDecode( Request.QueryString["VisitorName"]);
            }
            
            
            if (!string.IsNullOrEmpty(Request.QueryString["VisitorMobile"]))
            {
                HddnVisitorMob.Value =Server.UrlDecode( Request.QueryString["VisitorMobile"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["From"]))
            {

                HddnFrom.Value =Server.UrlDecode( Request.QueryString["From"].ToString());

            }
            if (!string.IsNullOrEmpty(Request.QueryString["To"]))
            {

                HddnTo.Value =Server.UrlDecode( Request.QueryString["To"].ToString());

            }
            if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
            {

                //hdnlinkm.Value = Request.QueryString["linkm"].ToString();
                //hdnlinkn.Value = Request.QueryString["linkn"].ToString();
                //hdnbtn.Value = Request.QueryString["btn"].ToString();
                //hdntab.Value = Request.QueryString["tab"].ToString();
                FillGridview();
            }
           
        }
    }
    #endregion
    #region Member Function

    protected void FillGridview()
    {
        objTransporterRegd.Action = "VT";
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjList = proxy.GetAllTransporter(objTransporterRegd);
        }
        grdTransport.DataSource = ObjList;
        grdTransport.DataBind();
    }



    protected void ConfigureSMSForTransporter()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

           // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }
    #endregion
    #region Buuton Click event
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            objMangeVehicle.Action = "AT";
            string List = string.Empty;
            for (int x = 0; x <= grdTransport.Rows.Count - 1; x++)
            {
                RadioButton chk = (RadioButton)grdTransport.Rows[x].FindControl("rdItem");
                if (chk.Checked == true)
                {
                    List = grdTransport.DataKeys[grdTransport.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                    HddnTransprtMob.Value=grdTransport.Rows[x].Cells[4].Text.ToString();
                }
            }
            List = List.Trim(',');
            objMangeVehicle.BankRemarks =Server.UrlDecode( Request.QueryString["SId"]);
            objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objMangeVehicle.TransporterId = Convert.ToInt32(List);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                strRetval = proxy.AddBookingDetails(objMangeVehicle);
            }
            string[] rtnVal = new string[5];
            rtnVal = strRetval.Split('/');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

            ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------

            ConfigureSMSForTransporter();

            ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='TransportTagging.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }
    protected void grdTransport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            RadioButton rdItem=(RadioButton)e.Row.FindControl("rdItem");
            HiddenField hdnTrnsPrtID = (HiddenField)e.Row.FindControl("hdnTrnsPrtID");

            if (hdnTrnsPrtID.Value != "0")
            {
                if(hdnTrnsPrtID.Value==hddnTransporterId.Value)
                rdItem.Checked = true;
            }
        }

    }
}

    #endregion

