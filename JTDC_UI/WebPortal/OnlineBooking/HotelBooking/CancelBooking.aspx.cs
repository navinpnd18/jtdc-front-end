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
using PropertyManagement;
using HotelManagement;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Configuration;
using MailEngine;
using esms_client;
public partial class WebPortal_OnlineBooking_HotelBooking_CancelBooking : System.Web.UI.Page
{
    #region Memeber Variables
    CancellationPolicy objPolicy = new CancellationPolicy();
    List<CancellationPolicy> lstPolicy = new List<CancellationPolicy>();

    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
    string strRetval = string.Empty;
    string message = string.Empty;
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string JTDCOfficialsMob = ConfigurationManager.AppSettings["JTDCOfficials"];
    bool smsFlag = true;
    bool mailFlag = true;
    #endregion

    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {

       // System.Threading.Thread.Sleep(900);
        
       
        if (!Page.IsPostBack)
        {
            hdnBookingID.Value = Request["BookingID"];
            hdnUserID.Value = Request["UID"];
            FillPolicyDetails();
            FillBookingDetails();

        }
    }
    #endregion

    #region Member Function
    protected void FillPolicyDetails()
    {
        objPolicy = new CancellationPolicy();
        lstPolicy = new List<CancellationPolicy>();
        try
        {

            objPolicy.Action = "V";
            objPolicy.BookingCategoryID = 1;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstPolicy = proxy.ViewCancellationPolicy(objPolicy);
            }
            ViewState["CurrentList"] = lstPolicy;
            grvCancell.DataSource = lstPolicy;
            grvCancell.DataBind();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objPolicy = null;
            lstPolicy = null;
        }
    }

    protected void FillBookingDetails()
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {

            objBooking.Action = "CB";
            objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetOfflineHotelBooking(objBooking);
            }
            if (lstBooking.Count >= 0)
            {
                ltrlHotelName.Text = lstBooking[0].PropertyName.ToString();
                ltrlAddress.Text = lstBooking[0].Address.ToString();
                ltrlPhoneNo.Text = lstBooking[0].MobileNo.ToString();
                ltrlEmail.Text = lstBooking[0].EmailID.ToString();
                lblCheckInDate.Text = lstBooking[0].CheckinDate.ToString();
                lblCheckOutDate.Text = lstBooking[0].CheckOutDate.ToString();
                lblAmount.Text = lstBooking[0].TotalAmount.ToString();
                lblTaxAmount.Text = lstBooking[0].TaxAmount.ToString();
                lblCancellAmount.Text = lstBooking[0].Amount.ToString();
                lblTotalAmount.Text = (lstBooking[0].TotalAmount - (lstBooking[0].TaxAmount + lstBooking[0].Amount)).ToString();
                hdnBookingRefno.Value = lstBooking[0].BookingRefNo;
                hdnUserMailId.Value = lstBooking[0].Nationality;
                hdnVisitorMob.Value = lstBooking[0].IdentityNo;
                hdnPartialCancelStatus.Value = lstBooking[0].CancelID.ToString();
                grdRoomDetails.DataSource = lstBooking;
                grdRoomDetails.DataBind();
                if (rbnCancellationType.SelectedValue == "1" && hdnPartialCancelStatus.Value == "0")
                {
                    divTotal.Visible = true;
                    divTotal1.Visible = true;
                    divPartial.Visible = false;
                    divPartial1.Visible = false;
                    divRoomDetails.Visible = false;
                }
                else
                {
                    FillPartialRoomBookingDetails();
                    divTotal.Visible = false;
                    divTotal1.Visible = false;
                    divPartial.Visible = true;
                    divPartial1.Visible = true;
                    divRoomDetails.Visible = true;
                }
            }
            

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBooking = null;
            lstBooking = null;
        }
    }

    protected void FillPartialRoomBookingDetails()
    {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {
            //*********************************************************
            //////Binding Room Detail
            //*********************************************************

            objBooking.Action = "CB";
            objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetOfflineHotelBooking(objBooking);
            }
            
            grdRoomDetailPartial.DataSource = lstBooking;
            grdRoomDetailPartial.DataBind();


            //*********************************************************
            //////Binding payment Detail
            //*********************************************************

            objBooking.Action = "BPD";
            objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetOfflineHotelBooking(objBooking);
            }
            if (lstBooking.Count > 0)
            {
                grdPaymentDetails.DataSource = lstBooking;
                grdPaymentDetails.DataBind();
            }
           


        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBooking = null;
            lstBooking = null;
        }
    }


    protected void CancelHotelBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objBooking = new OfflineHotelBooking();
        try
        {
                objBooking.Action = "C";
                objBooking.BookingType = 2;
                objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                objBooking.TotalAmount = Convert.ToDecimal(lblAmount.Text);
                objBooking.TaxAmount = Convert.ToDecimal(lblTaxAmount.Text);
                objBooking.Discount = Convert.ToDecimal(lblCancellAmount.Text);
                objBooking.Amount = Convert.ToDecimal(lblTotalAmount.Text);
                objBooking.CreatedBy = Convert.ToInt32(hdnUserID.Value);
                //objBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    RetValue = proxy.CancelHotelBooking(objBooking);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                if (rtnVal[0] == "500")
                {
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);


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


                    string From = TICEmail;
                    string To = hdnUserMailId.Value;
                   
                    string mailbody = "We wish to inform you that your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";
                        
                    //PopulateBody(hdnBookingRefno.Value);

                    CommonMail mail = new CommonMail();

                    try
                    {
                        //mail.SendMail("Cancel Hotel Booking Confirmation", From, To, mailbody);
                        
                        CommonHelper.SendEMail(TICEmail, To, "Cancel Hotel Booking Confirmation",null, mailbody);

                    }

                    catch (Exception)
                    {
                        mailFlag = false;
                    }


                    //===========================================================================================================================================



                    Server.Transfer("CancelBookingMessage.aspx");
                }
        }

        catch (FaultException ex)
        {
            objBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objBooking = null; }
    }

    protected void ConfigureSMSForCancellation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(hdnVisitorMob.Value, "Your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully.");
            SMSGetwayTour.sendSingleSMS(ltrlPhoneNo.Text, "Your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully.");
            SMSGetwayTour.sendSingleSMS(JTDCOfficialsMob, "Your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully.");
        }
        catch (Exception ex)
        {
            throw ex;
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }


    protected void ConfigureSMSForPartialCancellation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            SMSGetwayTour.sendSingleSMS(hdnVisitorMob.Value, "Your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been partially cancelled .");
            SMSGetwayTour.sendSingleSMS(ltrlPhoneNo.Text, "Your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been partially cancelled .");
            SMSGetwayTour.sendSingleSMS(JTDCOfficialsMob, "Your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been partially cancelled .");
        }
        catch (Exception ex)
        {
            throw ex;
            //ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }
    private string PopulateBody(string tcktno)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/MessageAlert/Template/CancelHotelBookingConfirmation.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{Header}", "Cancel Hotel Booking !");
        body = body.Replace("{Message1}", "We wish to inform you that your hotel booking against your booking reference number "+tcktno+" has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;

    }

    #endregion
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        CancelHotelBooking();
    }
    protected void rbnCancellationType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbnCancellationType.SelectedValue == "1" && hdnPartialCancelStatus.Value == "0")
        {
            divTotal.Visible = true;
            divTotal1.Visible = true;
            divPartial.Visible = false;
            divPartial1.Visible = false;
            divRoomDetails.Visible = false;
        }
        else
        {
            FillPartialRoomBookingDetails();
            divTotal.Visible = false;
            divTotal1.Visible = false;
            divPartial.Visible = true;
            divPartial1.Visible = true;
            divRoomDetails.Visible = true;
        }
    }
    decimal price = 0;
    int count = 0;
    string RoomBookingId = string.Empty;
    protected void chkSelectSingle_CheckedChanged(object sender, EventArgs e)
        {
        objBooking = new OfflineHotelBooking();
        lstBooking = new List<OfflineHotelBooking>();
        try
        {
            if (lblPartlAmt.Text == "")
            {
                lblPartlAmt.Text = "0";
            }
            foreach (GridViewRow gvrow in grdRoomDetailPartial.Rows)
            {
                HiddenField hdnTotalPrice = (HiddenField)gvrow.FindControl("hdnTotalPrice");
                CheckBox chk = (CheckBox)gvrow.FindControl("chkSelectSingle");
                if (chk.Checked)
                {
                    count += 1;
                    price += Convert.ToDecimal(hdnTotalPrice.Value);

                }

            }


            //DateTime dt1 = Convert.ToDateTime(lblCheckInDate.Text);
            //DateTime dt2 = DateTime.Now;
            //int day = Convert.ToInt32((dt1 - dt2).TotalDays);
            //if (day < 2)
            //{
            //    divPartial.Visible = false;

            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Cancel duration is already over');", true);
            //}
            //else
            //{


                if (count >= 1)
                {
                    divPartial.Visible = true;

                    //if (count == grdRoomDetailPartial.Rows.Count)
                    //{
                    //    divPartial1.Visible = false;
                       
                    //}

                    //else
                    //{
                    //    divPartial1.Visible = true;
                       

                    //}


                }
                else
                {
                    divPartial.Visible = false;
                    divPartial1.Visible = false;
                }
            //}
            lblPartlAmt.Text = price.ToString();
            //*********************************************************
            // Calculate Cancellation Charges
            //*********************************************************
            objBooking.Action = "GCC";
            objBooking.CheckinDate = lblCheckInDate.Text;
            objBooking.Amount = Convert.ToDecimal(lblPartlAmt.Text);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetOfflineHotelBooking(objBooking);
            }
            foreach (var item in lstBooking)
            {
                lblPartlCanclCharges.Text = lstBooking[0].Amount.ToString();

            }
            lblPartlRefAmt.Text = (Convert.ToDecimal(lblPartlAmt.Text) - Convert.ToDecimal(lblPartlCanclCharges.Text)).ToString();

            // Binding Bill Detail Grid

          

            //lblBookingAmtAftrCancel.Text = (Convert.ToDecimal(hdnTotalBookingAmount.Value) - Convert.ToDecimal(lblPartlRefAmt.Text)).ToString();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBooking = null;
            lstBooking = null;
           

        }


    }


    protected void btnPartialCancel_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objBooking = new OfflineHotelBooking();
        bool flag=false;
        try
        {
            foreach (GridViewRow gvrow in grdRoomDetailPartial.Rows)
            {
                HiddenField hdnRoomBookingID = (HiddenField)gvrow.FindControl("hdnRoomBookingID");
                CheckBox chk = (CheckBox)gvrow.FindControl("chkSelectSingle");

                if (chk.Checked)
                {
                    flag = true;
                    RoomBookingId = Convert.ToDecimal(hdnRoomBookingID.Value) + "," + RoomBookingId;

                }

            }
            if (flag == false)
            {
                message = "Please select Record(s) Want To Cancel";
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
            }
            else
            {
                objBooking.Action = "NPC";
                objBooking.BookingType = 2;
                objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                objBooking.TotalAmount = Convert.ToDecimal(lblAmount.Text);
                objBooking.TaxAmount = Convert.ToDecimal(lblTaxAmount.Text);
                objBooking.Discount = Convert.ToDecimal(lblPartlCanclCharges.Text);
                objBooking.Amount = Convert.ToDecimal(lblPartlRefAmt.Text);
                objBooking.CreatedBy = Convert.ToInt32(hdnUserID.Value);
                objBooking.RoomNo = RoomBookingId.Trim(',');
                objBooking.TaxPercentage = Convert.ToDecimal(lblPartlAmt.Text);
                //objBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    RetValue = proxy.CancelHotelBooking(objBooking);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                if (rtnVal[0] == "500")
                {
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);


                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                    try
                    {
                        ConfigureSMSForPartialCancellation();
                    }
                    catch (Exception)
                    {
                        smsFlag = false;
                    }

                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------


                    ///////////---------------------Send Mail
                    //===========================================================================================================================================


                    string From = TICEmail;
                    string To = hdnUserMailId.Value;

                    string mailbody = "We wish to inform you that your hotel booking against your booking reference number " + hdnBookingRefno.Value + " has been partially cancelled as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";

                    //PopulateBody(hdnBookingRefno.Value);

                    CommonMail mail = new CommonMail();

                    try
                    {
                        //mail.SendMail("Partial Cancel Confirmation", From, To, mailbody);

                        CommonHelper.SendEMail(From, To, "Partial Cancel Confirmation", null, mailbody);

                    }

                    catch (Exception)
                    {
                        mailFlag = false;
                    }


                    //===========================================================================================================================================

                    Response.Redirect("CancelBookingMessage.aspx", false);
                    //Server.Execute("CancelBookingMessage.aspx");
                }
            }
        }
        catch (FaultException ex)
        {
            objBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objBooking = null; }
    }
}