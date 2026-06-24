#region Page Info
//**********************************************************************************************
// File Name             : LeasePropertyMsgAlert.aspx.cs
// Description           : View data for sending Email
// Created by            : Gaytri Prasad Das
// Created on            : 05-Apr-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_PRO_LEASESHOP_MSGALERTDTLS
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using MailEngine;
using System.Configuration;
using esms_client;

public partial class PropertyMgmt_LeasePropertyMsgAlert : System.Web.UI.Page
{
    string SMSBit = ConfigurationManager.AppSettings["SMSBit"];
    string MailBit = ConfigurationManager.AppSettings["MailBit"];
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    bool smsFlag = true;
    bool mailFlag = true;
    #region "Page Load event"
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!Page.IsPostBack)
        {
            rdbSendingMode_SelectedIndexChanged(sender, e);
            FillGridView();
        }
    }
    #endregion
    #region "Send Email button click event"
    protected void btnSend_Click(object sender, EventArgs e)
    {
        //Hashtable verbs = new Hashtable();
        string List = string.Empty;
        //Parser parser = new Parser(Server.MapPath("~/eMailTemplate/Notification1.htm"), verbs);
        //Response.Write(parser.Parse());
        //Response.End();



        //CommonMail mail = new CommonMail();
        //MailTemplate template = new MailTemplate();
        //template.Verbs = verbs;
        //template.TemplatePath = @"~/MessageAlert/Template/LeasePropertyPaymentNotification.htm";
        try
        {

            //foreach (GridViewRow rw in grdDtls.Rows)
            //{
            //    verbs = new Hashtable();
            //    verbs.Add("DueMonth", rw.Cells[1].Text.Trim());
            //    verbs.Add("PropertyName", rw.Cells[2].Text.Trim());
            //    verbs.Add("RecipientName", rw.Cells[3].Text.Trim());
            //    verbs.Add("RecipientMailId", rw.Cells[4].Text.Trim());
            //    verbs.Add("RecipientAddress", rw.Cells[6].Text.Trim());
            //    if (Convert.ToInt32(grdDtls.DataKeys[rw.RowIndex].Values[0].ToString()) == 0)
            //    {
            //        verbs.Add("MailSubject", "Reminder for payment of Lease Property " + rw.Cells[2].Text.Trim());
            //    }
            //    else
            //    {
            //        verbs.Add("MailSubject", "Reminder for pending payment of Lease Property " + rw.Cells[2].Text.Trim());
            //    }
            //    if (Convert.ToInt32(grdDtls.DataKeys[rw.RowIndex].Values[0].ToString()) == 0)
            //    {
            //        verbs.Add("BodyContent", "pay the payment of Lease Property " + rw.Cells[2].Text.Trim() + " for the month " + rw.Cells[1].Text.Trim());
            //    }
            //    else
            //    {
            //        verbs.Add("BodyContent", "pay the payment which is pending from  " + rw.Cells[1].Text.Trim() + " of Lease Property " + rw.Cells[2].Text.Trim());
            //    }
            //    template = new MailTemplate();
            //    template.Verbs = verbs;
            //    template.TemplatePath = @"~/MessageAlert/Template/LeasePropertyPaymentNotification.htm";

            //    // if (mail.SendMail("Test mail", "gayatri.das@csmpl.com", rw.Cells[4].Text.Trim(), template) > 0)
            //    //{
            //    //    Response.Write("Success");
            //    //}
            //    //else
            //    //{
            //    //    Response.Write("Fail");
            //    //}

            //    CommonHelper.SendEMail(TICEmail, "gayatri.das@csmpl.com", "Test mail", template, "");
            //}

            if (rdbSendingMode.SelectedValue == "1") ///// Sending SMS to user
            {
                for (int x = 0; x <= grdDtls.Rows.Count - 1; x++)
                {
                    CheckBox chk = (CheckBox)grdDtls.Rows[x].FindControl("chkSelectSingle");
                    if (chk.Checked == true)
                    {
                        Label lblMob = (Label)grdDtls.Rows[x].FindControl("lblMob");
                        if (lblMob.Text != "")
                        {
                            List = lblMob.Text.Trim() + "," + List;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(List))
                {
                   List = List.Trim(',');

                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                    try
                    {
                        if (SMSBit == "Y")
                        {
                            ConfigureSMS(List);
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('SMS sent successfully');window.location='LeasePropertyMsgAlert.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                            return;
                        }
                    }
                    catch (Exception)
                    {
                        smsFlag = false;
                    }
                }
            }

            else ///// sending Email to User
            {
                for (int x = 0; x <= grdDtls.Rows.Count - 1; x++)
                {
                    CheckBox chk = (CheckBox)grdDtls.Rows[x].FindControl("chkSelectSingle");
                    if (chk.Checked == true)
                    {
                        Label lblEmail = (Label)grdDtls.Rows[x].FindControl("lblEmail");
                        if (lblEmail.Text != "")
                        {
                            List = lblEmail.Text.Trim() + "," + List;
                        }
                    }
                }

                ///////////---------------------Send Mail
                //===========================================================================================================================================

                if (!string.IsNullOrEmpty(List))
                {
                    if (MailBit == "Y")
                    {
                        List = List.Trim(',');
                        string From = TICEmail;
                        string To = List;//hdnUserMailId.Value;
                        string mailbody = txtSmsContext.Text;//"We wish to inform you that your Tour Package against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";

                        try
                        {

                            CommonHelper.SendBulkEMail(TICEmail, To, txtHeader.Text, null, mailbody, "", "", "");

                        }
                        catch (Exception)
                        {
                            mailFlag = false;
                        }
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Email sent successfully');window.location='LeasePropertyMsgAlert.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                        return;
                    }
                }
            }  
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
        Response.End();

    }
    #endregion
    #region "Send mail radio button Selected Index changed Eveent"
    protected void rdbSendingMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdbSendingMode.SelectedValue == "1")
        {
            divSubject.Visible = false;
            txtSmsContext.Attributes.Add("MaxLength", "162");
        }
        else
        {
            divSubject.Visible = true;
            txtSmsContext.Attributes.Add("MaxLength", "500");
        }
    }
    #endregion
    #region "FillGridview"
    protected void FillGridView()
    {
        MessageAlert objLeasPrptyMsgAlrt = new MessageAlert();
        List<MessageAlert> objLst = new List<MessageAlert>();
        try
        {
            objLeasPrptyMsgAlrt.Action = "ML";
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                objLst = proxy.ViewLeasePropertyDueMsgAlrtDtls(objLeasPrptyMsgAlrt);
            }
            grdDtls.DataSource = objLst;
            grdDtls.DataBind();

            if (grdDtls.Rows.Count > 0)
            {
                divViewSrvcDtls.Visible = true;
                lblShowText.Text = "";
            }
            else
            {
                divViewSrvcDtls.Visible = false;
                lblShowText.Text = " No Records Found."; 
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objLeasPrptyMsgAlrt = null;
            objLst = null;
        }
    }
    #endregion

    #region Send SMS or Mail
    protected void ConfigureSMS(string MobileNos)
    {

        try
        {
            SMSGetwayTour.sendBulkSMS(MobileNos, txtSmsContext.Text);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

        }

    }
    #endregion
}