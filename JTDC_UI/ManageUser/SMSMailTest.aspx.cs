using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using esms_client;
using System.Globalization;

public partial class ManageUser_SMSMailTest : System.Web.UI.Page
{
    string SMSBit = ConfigurationManager.AppSettings["SMSBit"];
    string MailBit = ConfigurationManager.AppSettings["MailBit"];
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    bool smsFlag = true;
    bool mailFlag = true;

    protected void Page_Load(object sender, EventArgs e)
    {
        txtEmail.Text = DateTime.Now.ToString("yyyyMMddhhmmss");
        
        if (!IsPostBack)
        {
            rbtnSMS.SelectedIndex = 1;
            trMobile.Visible = false;
        }
    }
    protected void rbtnSMS_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtnSMS.SelectedIndex == 0)
        {
            trMobile.Visible = true;
            trEmail.Visible = false;
            trSub.Visible = false;
            txtSmsContext.Attributes.Add("MaxLength", "162");
        }
        else
        {
            trMobile.Visible = false;
            trEmail.Visible = true;
            trSub.Visible = true;
            txtSmsContext.Attributes.Add("MaxLength", "500");
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (rbtnSMS.SelectedIndex == 0)
        {
            if (SMSBit == "Y")
            {
                try
                {
                    SMSGetwayTour.sendBulkSMS(txtMobile.Text, txtSmsContext.Text);
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('SMS sent successfully');window.location='SMSMailTest.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                }
                catch (Exception ex)
                {
                    smsFlag = false;
                    lblMsg.Text = "Error occured Druing SMS Send and Error is :" + ex.Message.ToString();
                }
            }
        }
        else
        {
            if (MailBit == "Y")
            {
                string From = TICEmail;
                string To = txtEmail.Text;
                string mailbody = txtSmsContext.Text;
                try
                {
                    
                    CommonHelper.SendBulkEMail(TICEmail, To, txtHeader.Text, null, mailbody, "", "", "");
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Email sent successfully');window.location='SMSMailTest.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                }
                catch (Exception ex)
                {
                    mailFlag = false;
                    lblMsg.Text = "Error occured Druing Email Send and Error is :" + ex.Message.ToString();
                }
                
            }
        }
    }
}