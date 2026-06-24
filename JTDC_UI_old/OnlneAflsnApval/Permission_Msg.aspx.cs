#region Page Info
//**********************************************************************************************
// File Name             : Permission_Msg.aspx
// Description           : This page is used to allow permission,send sms and email for profile edit of sales agent  
// Created by            :  Subhashree Chinaray
// Created on            :  05/12/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_Profile_AFFILIATION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using esms_client;
using System.Configuration;
public partial class OnlneAflsnApval_Permission_Msg : System.Web.UI.Page
{
    AgentAffiliationE objAffl = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    bool smsFlag = true;
    bool mailFlag = true;
    string MobileNO, EmailId;
    string strresult, message;
    string MDEmail = ConfigurationManager.AppSettings["MDEmail"];
    string SMSBit = ConfigurationManager.AppSettings["SMSBit"];
    string MailBit = ConfigurationManager.AppSettings["MailBit"];
    
        
    int AgentId;
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!string.IsNullOrEmpty( Request.QueryString["intpropertyid"]))
        {
            AgentId = Convert.ToInt32(Request.QueryString["intpropertyid"]);
           
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        btnSub.Enabled = false;
        btnCancel.Enabled = false;
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='PermissionForEditAgnt.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }
    protected void btnSub_Click(object sender, EventArgs e)
    {
        btnSub.Enabled = false;
        btnCancel.Enabled = false;
        ManageEdit(AgentId);

    }
    protected void ConfigureSMSForEditPermitted()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            //SMSGetwayTour.sendSingleSMS(hdnMobileNo.Value, "Sales Agent Affiliation bearing application no. is " + hdnApplicationNo.Value + " has been approved successfully. Payment link has been activated use this link for security payment within 6 days from the approval date. ");
            SMSGetwayTour.sendSingleSMS(MobileNO, txtSmsContent.Text);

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
    protected void ManageEdit(int AgentID)
    {
        try
        {
            objAffl = new AgentAffiliationE();
            objAffl.Action = "UP";
            objAffl.PropertyID = AgentID;
            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {

                strresult = proxy.ManageAgentAffiliationProfile(objAffl);


            }
            string[] arrString = strresult.Split('/');
            if (arrString.Count() > 1)
            {
                ///////////---------------------Send SMS
                //===========================================================================================================================================
                MobileNO = arrString[1];
                EmailId = arrString[2];
                try
                {
                    if (SMSBit == "Y")
                    {
                        ConfigureSMSForEditPermitted();
                    }
                }
                catch (Exception)
                {
                    smsFlag = false;
                }
                //===========================================================================================================================================



                ///////////---------------------Send Mail
                //===========================================================================================================================================

                string From = MDEmail;
                string To = EmailId;
                string mailbody = txtEmailContent.Text;
                //PopulateBody(lblAck.Text);

                ////CommonMail mail = new CommonMail();
                try
                {
                    if (MailBit == "Y")
                    {
                        CommonHelper.SendEMail(From, To, "Sales Agent Edit Permission", null, mailbody, From, "");
                    }
                    //mail.SendMail("Agent Affiliation Confirmation", From, To, mailbody);
                }
                catch (Exception)
                {
                    mailFlag = false;
                }
                //===========================================================================================================================================

            }
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(arrString[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='PermissionForEditAgnt.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
        finally
        {
            objAffl = null;
        }
    }

}