#region Page Info
//**********************************************************************************************
// File Name             : addBookingCancellation.aspx.cs
// Description           : This page is for cancel counter booking
// Created by            :  Kunja Bihari Sahoo
// Created on            :  01/09/2016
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

public partial class addBookingCancellation : System.Web.UI.Page
{
    #region Memeber Variables
    CancellationPolicy objPolicy = new CancellationPolicy();
    List<CancellationPolicy> lstPolicy = new List<CancellationPolicy>();

    OfflineHotelBooking objBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstBooking = new List<OfflineHotelBooking>();
    List<OfflineHotelBooking> lstBillDetail = new List<OfflineHotelBooking>();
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
        System.Threading.Thread.Sleep(1000);
        if (!Page.IsPostBack)
        {
            FillPolicyDetails();
            divDetails.Visible = false;
            divMsg.Visible = false;
            divMsg1.Visible = false;
            divPartial.Visible = false;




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

            objBooking.Action = "BC";
            objBooking.BookingRefNo = txtRefNo.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBooking = proxy.GetOfflineHotelBooking(objBooking);
            }
            if (lstBooking.Count > 0)
            {
                divDetails.Visible = true;
                divMsg.Visible = false;
                divPartial.Visible = false;
                hdnBookingID.Value = lstBooking[0].BookingID.ToString();
                ltrlHotelName.Text = lstBooking[0].PropertyName.ToString();
                lblCustomer.Text = lstBooking[0].CustomerName.ToString();
                ltrlAddress.Text = lstBooking[0].Address.ToString();
                ltrlPhoneNo.Text = lstBooking[0].MobileNo.ToString();
                ltrlEmail.Text = lstBooking[0].EmailID.ToString();
                hdnHtlMgrMob.Value = lstBooking[0].IdentityNo.ToString();
                hdnHtlMgrEmailId.Value = lstBooking[0].Nationality.ToString();
                lblCheckInDate.Text = lstBooking[0].CheckinDate.ToString();
                lblCheckOutDate.Text = lstBooking[0].CheckOutDate.ToString();
                lblAmount.Text = lstBooking[0].TotalAmount.ToString();
                hdnTotalBookingAmount.Value = lstBooking[0].TotalAmount.ToString();
                lblTaxAmount.Text = lstBooking[0].TaxAmount.ToString();
                lblCancellAmount.Text = lstBooking[0].Amount.ToString();
                lblAdvanceAmount.Text = lstBooking[0].Discount.ToString();
                lblTotalAmount.Text = (lstBooking[0].TotalAmount - (lstBooking[0].Amount + lstBooking[0].TaxAmount)).ToString();
                DateTime dt1 = Convert.ToDateTime(lblCheckInDate.Text);
                DateTime dt2 = DateTime.Now;
                int day = Convert.ToInt32((dt1 - dt2).TotalDays);
                hdnPartialCancelStatus.Value = lstBooking[0].CancelID.ToString();
                grdBookingDetails.DataSource = lstBooking;
                grdBookingDetails.DataBind();
                if (day < 2)
                {
                    divCancelRemarks.Visible = false;
                    btnSubmit.Visible = false;
                    btnReset.Visible = false;
                    trPartlCanlRmk.Visible = false;
                    btnPartlcancel.Visible = false;
                    btnPartlReset.Visible = false;
                    divMsg1.Visible = true;
                }
                else
                {
                    divCancelRemarks.Visible = true;
                    btnSubmit.Visible = true;
                    btnReset.Visible = true;
                    trPartlCanlRmk.Visible = true;
                    btnPartlcancel.Visible = true;
                    btnPartlReset.Visible = true;
                    divMsg1.Visible = false;
                }
                if (rbnCancellationType.SelectedValue == "1" && hdnPartialCancelStatus.Value=="0")
                {
                    divRoomDetails.Visible = false;
                    divBillDetails.Visible = true;
                    ////divPartial.Visible = false;
                    divPaymentDetail.Visible = false;
                }
                else
                {
                    divRoomDetails.Visible = true;
                    divBillDetails.Visible = false;
                    divPaymentDetail.Visible = true;
                    //// divPartial.Visible = true;
                }


            }
            else
            {
                divDetails.Visible = false;
                divMsg.Visible = true;
                divPartial.Visible = false;

            }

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
            objBooking.Action = "OC";
            objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            objBooking.TotalAmount = Convert.ToDecimal(lblAmount.Text);
            objBooking.TaxAmount = Convert.ToDecimal(lblTaxAmount.Text);
            objBooking.Discount = Convert.ToDecimal(lblCancellAmount.Text);
            objBooking.PricePerDay = Convert.ToDecimal(lblAdvanceAmount.Text);
            objBooking.Amount = Convert.ToDecimal(lblTotalAmount.Text);
            objBooking.Remarks = txtRemarks.Text;
            objBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            hdnBookingRef.Value = txtRefNo.Text;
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


                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                try
                {
                    //ConfigureSMSForCancellation();
                }
                catch (Exception)
                {
                    smsFlag = false;
                }

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------


                ///////////---------------------Send Mail
                //===========================================================================================================================================


                string From = TICEmail;
                string To = ltrlEmail.Text;
                string mailbody = "We wish to inform you that your hotel booking against your booking reference number " + hdnBookingRef.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";
                //PopulateBody(hdnBookingRef.Value);

                ////CommonMail mail = new CommonMail();
                try
                {
                   //// mail.SendMail("Cancel Hotel Booking Confirmation", From, To, mailbody);

                    //CommonHelper.SendEMail(From, To, "Cancel Hotel Booking Confirmation",null, mailbody);
                }
                catch (Exception)
                {
                    mailFlag = false;
                }


                //===========================================================================================================================================




                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addBookingCancellation.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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
            SMSGetwayTour.sendSingleSMS(ltrlPhoneNo.Text, "Your hotel booking against your booking reference number " + hdnBookingRef.Value + " has been cancelled successfully.");
            SMSGetwayTour.sendSingleSMS(hdnHtlMgrMob.Value, "Your hotel booking against your booking reference number " + hdnBookingRef.Value + " has been cancelled successfully.");
            SMSGetwayTour.sendSingleSMS(JTDCOfficialsMob, "Your hotel booking against your booking reference number " + hdnBookingRef.Value + " has been cancelled successfully.");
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
            SMSGetwayTour.sendSingleSMS(ltrlPhoneNo.Text, "Your hotel booking against your booking reference number " + hdnBookingRef.Value + " has been partially cancelled .");
            SMSGetwayTour.sendSingleSMS(hdnHtlMgrMob.Value, "Your hotel booking against your booking reference number " + hdnBookingRef.Value + " has been partially cancelled .");
            SMSGetwayTour.sendSingleSMS(JTDCOfficialsMob, "Your hotel booking against your booking reference number " + hdnBookingRef.Value + " has been partially cancelled .");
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
        body = body.Replace("{Message1}", "We wish to inform you that your hotel booking against your booking reference number " + tcktno + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.");
        body = body.Replace("{Message2}", "");
        body = body.Replace("{Grid}", null);
        body = body.Replace("{Url}", LogInUrl);
        return body;

    }
    #endregion
    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (CommonHelper.Validate_Regex_Alphanumeric(txtRefNo, " Reference No.") == "PASS")
        {
            FillBookingDetails();
        }
        else
        {
            txtRefNo.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtRefNo, " Reference No.") + "');", true);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        CancelHotelBooking();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='addBookingCancellation.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }
    protected void grdBookingDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
    protected void btnPartlReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='addBookingCancellation.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }
    decimal price = 0;
    int count = 0;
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
            foreach (GridViewRow gvrow in grdBookingDetails.Rows)
            {
                HiddenField hdnTotalPrice = (HiddenField)gvrow.FindControl("hdnTotalPrice");
                CheckBox chk = (CheckBox)gvrow.FindControl("chkSelectSingle");
                if (chk.Checked)
                {
                    count += 1;
                    price += Convert.ToDecimal(hdnTotalPrice.Value);

                }

            }


            DateTime dt1 = Convert.ToDateTime(lblCheckInDate.Text);
            DateTime dt2 = DateTime.Now;
            int day = Convert.ToInt32((dt1 - dt2).TotalDays);
            if (day < 2)
            {
                divPartial.Visible = false;

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Cancel duration is already over');", true);
            }
            else
            {


                if (count >= 1)
                {
                    divPartial.Visible = true;

                    //if (count == grdBookingDetails.Rows.Count)
                    //{
                    //    btnPartlcancel.Visible = false;
                    //    btnPartlReset.Visible = false;
                    //}

                    //else
                    //{
                    //    btnPartlcancel.Visible = true;
                    //    btnPartlReset.Visible = true;

                    //}


                }
                else
                {
                    divPartial.Visible = false;

                }
            }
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

            OfflineHotelBooking objBooking1 = new OfflineHotelBooking();
            objBooking1.CustomerName = "Total Amount (in RS)";
            objBooking1.PropertyName = lblPartlAmt.Text;
            lstBillDetail.Add(objBooking1);
            OfflineHotelBooking objBooking2 = new OfflineHotelBooking();
            objBooking2.CustomerName = "Total Cancellation Charges (in RS)";
            objBooking2.PropertyName = lblPartlCanclCharges.Text;
            lstBillDetail.Add(objBooking2);
            OfflineHotelBooking objBooking3 = new OfflineHotelBooking();
            objBooking3.CustomerName = "Total Refund Amount (in RS)";
            objBooking3.PropertyName = lblPartlRefAmt.Text;
            lstBillDetail.Add(objBooking3);
            GridBillDetails.DataSource = lstBillDetail;
            GridBillDetails.DataBind();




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
            lstBillDetail = null;


        }


    }
    string RoomBookingId = string.Empty;
    protected void btnPartlcancel_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objBooking = new OfflineHotelBooking();
        try
        {

            foreach (GridViewRow gvrow in grdBookingDetails.Rows)
            {
                HiddenField hdnRoomBookingID = (HiddenField)gvrow.FindControl("hdnRoomBookingID");
                CheckBox chk = (CheckBox)gvrow.FindControl("chkSelectSingle");
                if (chk.Checked)
                {

                    RoomBookingId = Convert.ToDecimal(hdnRoomBookingID.Value) + "," + RoomBookingId;

                }

            }

            objBooking.Action = "OPC";
            objBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
            objBooking.RoomNo = RoomBookingId.Trim(',');
            objBooking.TotalAmount = Convert.ToDecimal(lblAmount.Text);
            objBooking.TaxAmount = Convert.ToDecimal(lblTaxAmount.Text);
            objBooking.Discount = Convert.ToDecimal(lblPartlCanclCharges.Text);
            objBooking.PricePerDay = Convert.ToDecimal(lblAdvanceAmount.Text);
            objBooking.Amount = Convert.ToDecimal(lblPartlRefAmt.Text);
            objBooking.Remarks = txtCanclRemrk.Text;
            objBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objBooking.TaxPercentage = Convert.ToDecimal(lblPartlAmt.Text);
            //objBooking.ExtraPersonRate = Convert.ToDecimal(lblBookingAmtAftrCancel.Text);
            hdnBookingRef.Value = txtRefNo.Text;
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
                string To = ltrlEmail.Text;
                string mailbody = "We wish to inform you that your hotel booking against your booking reference number " + hdnBookingRef.Value + " has been partially cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";
                //PopulateBody(hdnBookingRef.Value);

                ////CommonMail mail = new CommonMail();
                try
                {
                    ////mail.SendMail(" Partial Cancel Confirmation", From, To, mailbody);

                    CommonHelper.SendEMail(From, To, "Partial Cancel Confirmation",null, mailbody, "", "");
                }
                catch (Exception)
                {
                    mailFlag = false;
                }


                //===========================================================================================================================================




                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addBookingCancellation.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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
