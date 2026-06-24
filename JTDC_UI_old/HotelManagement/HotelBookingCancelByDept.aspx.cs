using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using HotelManagement;
using System.ServiceModel;
using MailEngine;
using esms_client;
using System.Configuration;

public partial class HotelManagement_HotelBookingCancelByDept : System.Web.UI.Page
{
    ManageProperty objProperty = new ManageProperty();
    List<ManageProperty> lstProperty = new List<ManageProperty>();
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string message;
    string[] rtnVal = new string[4];
    string MobileNos = string.Empty;
    string EmailIds = string.Empty;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string SMSBit = ConfigurationManager.AppSettings["SMSBit"];
    string MailBit = ConfigurationManager.AppSettings["MailBit"];
    bool smsFlag = true;
    bool mailFlag = true;
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        txtChkIn.Attributes.Add("readonly", "readonly");
        if (!Page.IsPostBack)
        {
            FillUnit();

            
        }
    }
    #region Member Function
    protected void FillUnit()
    {
        objProperty = new ManageProperty();
        lstProperty = new List<ManageProperty>();
        try
        {
            objProperty.Action = "GU";
            objProperty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstProperty = proxy.ViewPropertyManage(objProperty);
            }
            ddlHotelName.DataSource = lstProperty;
            ddlHotelName.DataValueField = "PropertyID";
            ddlHotelName.DataTextField = "UnitName";
            ddlHotelName.DataBind();
            ddlHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objProperty = null;
            lstProperty = null;
        }
    }

    protected void FillGridView()
    {
        objHotelBooking.Action = "CBD";
        objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
        objHotelBooking.CheckinDate = txtChkIn.Text;
        using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
        {
            lstHotelBooking = proxy.GetDetailsToCancelByDept(objHotelBooking);
        }
        grdConsolidated.DataSource = lstHotelBooking;
        grdConsolidated.DataBind();
        if (grdConsolidated.Rows.Count > 0)
        {
            btncancel.Visible = true;
            divContent.Visible = true;

        }
        else
        {
            btncancel.Visible = false;
            divContent.Visible = false;
        }
        
    } 
    #endregion
    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridView();
    }

    protected string CancelHotelBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objHotelBooking = new OfflineHotelBooking();
        try
        {

            string List = string.Empty;
            for (int x = 0; x <= grdConsolidated.Rows.Count - 1; x++)
            {
                CheckBox chk = (CheckBox)grdConsolidated.Rows[x].FindControl("chkSelectSingle");
                if (chk.Checked == true)
                {
                    List = grdConsolidated.DataKeys[grdConsolidated.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                }
            }
            if (!string.IsNullOrEmpty(List))
            {
                List = List.Trim(',');
                // add list 
                objHotelBooking.Action = "CD";
                objHotelBooking.BookingType = 2;
                objHotelBooking.Remarks = List;
                objHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                //objBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    RetValue = proxy.CancelHotelBooking(objHotelBooking);
                }

                rtnVal = RetValue.Split('-');
                if (rtnVal[0] == "500")
                {

                    /// Mail  and SMS for Cancel
                    MobileNos = rtnVal[1];
                    EmailIds = rtnVal[2];

                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                    try
                    {
                        ConfigureSMSForCancellation();
                    }
                    catch (Exception)
                    {
                        smsFlag = false;
                    }

                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



                    ///////////---------------------Send Mail
                    //===========================================================================================================================================

                    if (MailBit == "Y")
                    {
                        string From = TICEmail;
                        string To = EmailIds;//hdnUserMailId.Value;
                        string mailbody = txtEmailCont.Text;//"We wish to inform you that your Tour Package against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";

                        //PopulateBody(hdnBookingRefno.Value);

                        CommonMail mail = new CommonMail();

                        try
                        {

                            CommonHelper.SendBulkEMail(TICEmail, To, "Cancel Hotel Booking Confirmation", null, mailbody, "", "", "");

                        }
                        catch (Exception)
                        {
                            mailFlag = false;
                        }
                    }

                    //===========================================================================================================================================




                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='HotelBookingCancelByDept.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);

                }
            }
        }

        catch (FaultException ex)
        {
            objHotelBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objHotelBooking = null; }

        return rtnVal[1];
    }
    protected void ConfigureSMSForCancellation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            //SMSGetwayTour.sendSingleSMS(hdnMob.Value, "Your Tour Package against your booking no " + hdnBookingRefno.Value + " has been cancelled Successfully.");
            if (SMSBit == "Y")
            {
                SMSGetwayTour.sendBulkSMS(MobileNos, txtSMSCont.Text);
            }

        }
        catch (Exception ex)
        {
            throw ex;
            // ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    Button btnSubmit = ((Button)sender);
    //    GridViewRow gvr = (GridViewRow)btnSubmit.Parent.Parent;
       
    //    HiddenField hdnBookingID = (HiddenField)gvr.FindControl("hdnBookingID");
    //    HiddenField hdnBookingNo = (HiddenField)gvr.FindControl("hdnBookingNo");
    //    HiddenField hdnTotalAmount = (HiddenField)gvr.FindControl("hdnTotalAmount");
    //    HiddenField hdnTransactionNo = (HiddenField)gvr.FindControl("hdnTransactionNo");
    //    HiddenField hdnTransactionDate = (HiddenField)gvr.FindControl("hdnTransactionDate");
    //    btnSubmit.Visible = false;

    //    // Code For Cancellation

    //    string cancelId= CancelHotelBooking(Convert.ToInt32(hdnBookingID.Value), Convert.ToDecimal(hdnTotalAmount.Value));

    //    //End

    //    //HiddenField hdnCancelID = (HiddenField)gvr.FindControl("hdnCancelID");
    //    //hdnCancelID.Value = cancelId;
    //    // href="../WebPortal/Payment/PaymentRequest.aspx?TType=R&ServiceType=HotelRefund&BRefNo=<%# DataBinder.Eval(Container.DataItem,"BookingRefNo") %>&SId=11&BId=<%# DataBinder.Eval(Container.DataItem,"BookingID") %>&CId=<%# DataBinder.Eval(Container.DataItem,"CancelID") %>&TXNAmt=<%# DataBinder.Eval(Container.DataItem,"TotalAmount") %>&RAmount=<%# DataBinder.Eval(Container.DataItem,"Amount") %>&TranNo=<%# DataBinder.Eval(Container.DataItem,"ChequeDDNo") %>&TranDate=<%# DataBinder.Eval(Container.DataItem,"BillDate") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>"
    //    string strFileName = "../WebPortal/Payment/PaymentRequest.aspx?TType=R&ServiceType=HotelRefund&BRefNo=" + hdnBookingNo.Value + "&SId=11&BId=" + hdnBookingID.Value + "&CId=" + cancelId + "&TXNAmt=" + hdnTotalAmount.Value + "&RAmount=" + hdnTotalAmount.Value + "&TranNo=" + hdnTransactionNo.Value + "&TranDate=" + hdnTransactionDate.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"];
    //    CommonHelper.Redirect(strFileName, "_blank", "");
    //}
    protected void btncancel_Click(object sender, EventArgs e)
    {
        CancelHotelBooking();
    }
}