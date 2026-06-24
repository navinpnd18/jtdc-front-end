
#region Page Info
//**********************************************************************************************
// File Name             : TagDriver.aspx.aspx.cs
// Description           : This page used to tag driver
// Created by            : Subhashree Chinaray
// Created on            :  04/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.Globalization;
using esms_client;
//using MailEngine;

public partial class TransportManagement_TagDriver : System.Web.UI.Page
{
      ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        string message = string.Empty;
        string message2 = string.Empty;
        string strRetval = string.Empty;
        private int pageSize = 10;
        private int pageIndex = 1;
        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }



    protected void Page_Load(object sender, EventArgs e)
    {
         if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["DriverId"]))
            {
                hddnintDriverId.Value =Server.UrlDecode( Request.QueryString["DriverId"].ToString());
            }
            if (!string.IsNullOrEmpty(Request.QueryString["VisitorMob"]))
            {
                hddnVisitorMob.Value =Server.UrlDecode(  Request.QueryString["VisitorMob"].ToString());
                hddnVisitorMob.Value=hddnVisitorMob.Value.Substring(2, 10);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PickUpdate"]))

            {

                hddnPickUpdate.Value = Server.UrlDecode( Request.QueryString["PickUpdate"].ToString());

            }
            if (!string.IsNullOrEmpty(Request.QueryString["PickUpTime"]))
            {

                hddnPickUptime.Value = Server.UrlDecode( Request.QueryString["PickUpTime"].ToString());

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

    #region Member Function

    protected void FillGridview()
    {
        objMangeVehicle.Action = "VD";
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = proxy.ExploreVehicle(objMangeVehicle);
        }
        grdTransport.DataSource = ObjCat;
        grdTransport.DataBind();
        if (grdTransport.Rows.Count > 0)
        {
            btnSubmit.Visible = true;
        }
        else
        {
            btnSubmit.Visible = false;
        }
    }
    #endregion


     #region Buuton Click event
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            objMangeVehicle.Action = "DTB";
            string List = string.Empty;
            for (int x = 0; x <= grdTransport.Rows.Count - 1; x++)
            {

                RadioButton chk = (RadioButton)grdTransport.Rows[x].FindControl("rdItem");
                if (chk.Checked == true)
                {
                    List = grdTransport.DataKeys[grdTransport.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                    hddnDriverMobileNo.Value = grdTransport.Rows[x].Cells[3].Text;
                    hddnVehicleNo.Value = grdTransport.Rows[x].Cells[4].Text;
                }
            }
            List = List.Trim(',');
            objMangeVehicle.BankRemarks =Server.UrlDecode(  Request.QueryString["SId"]);
            objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objMangeVehicle.intDriverId = Convert.ToInt32(List);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                strRetval = proxy.AddBookingDetails(objMangeVehicle);
            }
            string[] rtnVal = new string[5];
            rtnVal = strRetval.Split('/');

            ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
            ConfigureSMSForVisitor();
            ConfigureSMSForDriver();
            ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------

            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
           
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='TaggingDriver.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }

    protected void ConfigureSMSForVisitor()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });
       
        //SMSGateway objGateway = new SMSGateway();
       

        try
        {
         
            //string status = objGateway.sendBulkSMS(hddnVisitorMob.Value, "Driver Mobile No. is " + hddnDriverMobileNo.Value + " and Vehicle No. is " + hddnVehicleNo.Value );

           SMSGetwayTour.sendSingleSMS(hddnVisitorMob.Value, "Driver Mobile No. is " + hddnDriverMobileNo.Value + " and Vehicle No. is " + hddnVehicleNo.Value);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            //objGateway = null;
        }

    }
    protected void ConfigureSMSForDriver()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            //string status = objGateway.sendBulkSMS(hddnDriverMobileNo.Value, "Visitor bearing Mobile No. is " + hddnVisitorMob.Value + " has booked for Vehicle No."+hddnVehicleNo.Value +" PickUp date is " + hddnPickUpdate.Value + " and PickUp Time is " + hddnPickUptime.Value);
            SMSGetwayTour.sendSingleSMS(hddnDriverMobileNo.Value, "Visitor bearing Mobile No. is " + hddnVisitorMob.Value + " has booked for Vehicle No." + hddnVehicleNo.Value + " PickUp date is " + hddnPickUpdate.Value + " and PickUp Time is " + hddnPickUptime.Value);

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

    

    protected void grdTransport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            RadioButton rdItem=(RadioButton)e.Row.FindControl("rdItem");
            HiddenField hdnDriverId = (HiddenField)e.Row.FindControl("hdnDriverId");

            if (hdnDriverId.Value != "0")
            {
                if(hdnDriverId.Value==hddnintDriverId.Value)
                rdItem.Checked = true;
            }
        }
    }
}

    #endregion

