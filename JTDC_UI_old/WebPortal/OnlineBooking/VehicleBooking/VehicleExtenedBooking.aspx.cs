#region Page Info
//**********************************************************************************************
// File Name             : CancelBooking.aspx
// Description           : This page is for manage properties
// Created by            :  Kunja Bihari Sahoo
// Created on            :  18/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_CANCELLATION_POLICY_ADD,USP_JTDC_PROPERTY_CANCELLATION_POLICY_VIEW
// **********************************************************************************************'*****************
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

public partial class WebPortal_OnlineBooking_VehicleBooking_VehicleExtenedBooking : System.Web.UI.Page
{
    #region Memeber Variables
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    string strRetval = string.Empty;
    string message = string.Empty;
    #endregion

    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //FillPolicyDetails();
            GetData();
            //hdnUser.Value = Request.Form["UserId"];
            //hdnUser.Value = "20";
        }
    }
    #endregion

    #region Member Function
    //protected void FillPolicyDetails()
    //{
    //    objPolicy = new CancellationPolicy();
    //    lstPolicy = new List<CancellationPolicy>();
    //    try
    //    {

    //        objPolicy.Action = "V";
    //        objPolicy.BookingCategoryID = 3;
    //        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
    //        {
    //            lstPolicy = proxy.ViewCancellationPolicy(objPolicy);
    //        }
    //        ViewState["CurrentList"] = lstPolicy;
    //        grvCancell.DataSource = lstPolicy;
    //        grvCancell.DataBind();

    //    }
    //    catch (Exception ex)
    //    {
    //        throw new Exception(ex.Message);
    //    }
    //    finally
    //    {
    //        objPolicy = null;
    //        lstPolicy = null;
    //    }
    //}

    public void GetData()
    {
        objMangeVehicle.Action = "BB";
        objMangeVehicle.BookingId = Convert.ToInt32(Request.Form["BookingId"]);
        //objMangeVehicle.BookingId = 725;
        //objMangeVehicle.UserTypeId = Convert.ToInt32(Request.Form["UserId"]);
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetBookingDtls(objMangeVehicle);
        }

        foreach (var item in list)
        {
            hdnBookingId.Value = item.BookingId.ToString();
            lblBokingDate.Text = item.BooknigDate;
            lblCategory.Text = item.CategoryName;
            lblSubCategory.Text = item.SubCategoryName;
            lblEstimatedTime.Text = item.ExtraHR.ToString();
            lblDistance.Text = item.ExtraKM.ToString();
            hdnUser.Value = item.UserTypeId.ToString();
            lblFrom.Text = item.LocationFrom;
            lblTktNo.Text = item.TicketNo;
            lblTo.Text = item.LocationTo;
            hdnUserId.Value = item.CreatedBy.ToString();
            lblPickupDate.Text = item.PickUpDate;
            lblPickUpTime.Text = item.PickUpTime;
            //lblDuration.Text = item.EstimatedTime;
            //lblDistance.Text = item.Distance;
            lblAmount.Text = item.TotAmount.ToString();
            //lblTaxAmount.Text = item.ServiceTax.ToString();
            //lblCancellAmount.Text = item.TaxPer.ToString();
            //lblTotalAmount.Text = (item.TotAmount - (item.ServiceTax + item.TaxPer)).ToString();
        }
    }
    protected void ExtendedBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objMangeVehicle = new ManageVehicle();
        try
        {
            objMangeVehicle.Action = "EE";
            objMangeVehicle.BookingId = Convert.ToInt32(hdnBookingId.Value);
            objMangeVehicle.CreatedBy = Convert.ToInt32(hdnUserId.Value);
            objMangeVehicle.PickUpDate = txtPickupDate.Text;
            objMangeVehicle.PickUpTime = txtEndTime.Text;
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                RetValue = proxy.AddBookingDetails(objMangeVehicle);
            }
            string[] rtnVal = new string[4];
            rtnVal = RetValue.Split('/');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='extendConfirmationBooking.aspx?Booking=" + rtnVal[1] + "&User=" + hdnUser.Value + "&OldTicketNo=" + lblTktNo.Text + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
         
        }

        catch (FaultException ex)
        {
            objMangeVehicle = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }
    #endregion
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ExtendedBooking();
    }
}