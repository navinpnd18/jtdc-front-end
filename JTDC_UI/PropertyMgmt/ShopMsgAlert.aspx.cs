#region Page Info
//**********************************************************************************************
// File Name             : ShopMsgAlert.aspx.cs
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

public partial class PropertyMgmt_ShopMsgAlert : System.Web.UI.Page
{
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    bool mailFlag = true;
    #region "Page Load event"
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillGridView();
        }
    }
    #endregion
    #region "Send Email button click event"
    protected void btnSend_Click(object sender, EventArgs e)
    {
        Hashtable verbs = new Hashtable();

        //Parser parser = new Parser(Server.MapPath("~/eMailTemplate/Notification1.htm"), verbs);
        //Response.Write(parser.Parse());
        //Response.End();



       //// CommonMail mail = new CommonMail();
        MailTemplate template = new MailTemplate();
        template.Verbs = verbs;
        template.TemplatePath = @"~/MessageAlert/Template/ShopPaymentNotification.htm";
        try
        {

            foreach (GridViewRow rw in grdDtls.Rows)
            {
                verbs = new Hashtable();
                verbs.Add("DueMonth", rw.Cells[1].Text.Trim());
                verbs.Add("PropertyName", rw.Cells[2].Text.Trim());
                verbs.Add("ShopNo", rw.Cells[3].Text.Trim());
                verbs.Add("RecipientName", rw.Cells[4].Text.Trim());
                verbs.Add("RecipientMailId", rw.Cells[5].Text.Trim());
                verbs.Add("RecipientAddress", rw.Cells[7].Text.Trim());
                if (Convert.ToInt32(grdDtls.DataKeys[rw.RowIndex].Values[0].ToString()) == 0)
                {
                    verbs.Add("MailSubject", "Reminder for payment of Shop " + rw.Cells[3].Text.Trim() + " of Shopping Complex "  + rw.Cells[2].Text.Trim()) ;
                }
                else
                {
                    verbs.Add("MailSubject", "Reminder for pending payment of Shop " + rw.Cells[3].Text.Trim() + " of Shopping Complex "  + rw.Cells[2].Text.Trim());
                }
                if (Convert.ToInt32(grdDtls.DataKeys[rw.RowIndex].Values[0].ToString()) == 0)
                {
                    verbs.Add("BodyContent", "pay the payment of Shop " + rw.Cells[3].Text.Trim() + " of Shopping Complex " + rw.Cells[2].Text.Trim() + " for the month " + rw.Cells[1].Text.Trim());
                }
                else
                {
                    verbs.Add("BodyContent", "pay the payment which is pending from  " + rw.Cells[1].Text.Trim() + " of Shop " + rw.Cells[2].Text.Trim() + " of the Shopping Complex " + rw.Cells[2].Text.Trim());
                }
                template = new MailTemplate();
                template.Verbs = verbs;
                template.TemplatePath = @"~/MessageAlert/Template/ShopPaymentNotification.htm";

                ////if (mail.SendMail("Test mail", "gayatri.das@csmpl.com", rw.Cells[5].Text.Trim(), template) > 0)
                ////{
                ////    Response.Write("Success");
                ////}
                ////else
                ////{
                ////    Response.Write("Fail");
                ////}
                try
                {
                    CommonHelper.SendEMail(TICEmail, "gayatri.das@csmpl.com", rw.Cells[5].Text.Trim(), template, "");
                    
                }
                catch (Exception)
                {
                    mailFlag = false;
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

    }
    #endregion
    #region "FillGridview"
    protected void FillGridView()
    {
        MessageAlert objLeasPrptyMsgAlrt = new MessageAlert();
        List<MessageAlert> objLst = new List<MessageAlert>();
        try
        {
            objLeasPrptyMsgAlrt.Action = "MS";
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
}