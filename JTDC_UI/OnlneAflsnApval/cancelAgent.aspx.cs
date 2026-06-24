#region Page Info
//**********************************************************************************************
// File Name             : cancelAgent.aspx.cs
// Description           : This page is used to cancel Agents 
// Created by            :  Subhashree Chinaray
// Created on            :  30/08/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_AGENT_AFFILIATION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Globalization;
using CommonService;
using System.ServiceModel;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using esms_client;
using System.Configuration;
public partial class OnlneAflsnApval_cancelAgent : System.Web.UI.Page
{
    #region MemberVariable
    AgentAffiliationE objAgent = new AgentAffiliationE();
    AgentAffiliationE objAgnt = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    string message, strRetval, strrUseresult, strresult = string.Empty;
    
    string MDEmail = ConfigurationManager.AppSettings["MDEmail"];
    bool smsFlag = true;
    bool mailFlag = true;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["AffId"]))
        {
            hdnaffilid.Value = Request.QueryString["AffId"];
            GetData();
        }
    }
    protected string ValidateAll()
    {
        try
        {

            if (txtActionInfo.Text != string.Empty)
            {
                if (txtActionInfo.Text[0] == '!' || txtActionInfo.Text[0] == '@' || txtActionInfo.Text[0] == '#' || txtActionInfo.Text[0] == '$' || txtActionInfo.Text[0] == '%' || txtActionInfo.Text[0] == '^' || txtActionInfo.Text[0] == '&' ||
                txtActionInfo.Text[0] == '*' || txtActionInfo.Text[0] == '(' || txtActionInfo.Text[0] == ')' || txtActionInfo.Text[0] == '-' || txtActionInfo.Text[0] == '_' || txtActionInfo.Text[0] == '+' || txtActionInfo.Text[0] == '=' ||
                txtActionInfo.Text[0] == '{' || txtActionInfo.Text[0] == '}' || txtActionInfo.Text[0] == '[' || txtActionInfo.Text[0] == ']' || txtActionInfo.Text[0] == '|' || txtActionInfo.Text[0] == ';' || txtActionInfo.Text[0] == ':' ||
                txtActionInfo.Text[0] == '?' || txtActionInfo.Text[0] == ',' || txtActionInfo.Text[0] == '.' || txtActionInfo.Text[0] == '/' || txtActionInfo.Text[0] == '\\' ||
                txtActionInfo.Text[0] == '~' || txtActionInfo.Text[0] == '`' || txtActionInfo.Text[0] == '\'' || txtActionInfo.Text[0] == '\"')
                {

                    return txtActionInfo.ClientID + ";Cannot allow special characters in 1st place of Remarks !";

                }

            }

            return "1";
        }
        catch { return txtActionInfo.ClientID + "; Sorry ! You can not Cancel Agent !"; }
    }
    protected void GetData()
    {
        objAgent = new AgentAffiliationE();
        objAgent.Action = "GD";
        objAgent.intaffilId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["AffId"]));

        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgentAffiliation(objAgent);
        }
        foreach (var item in list)
        {

            //txtContractStrted.Text = item.dtmcontractstarteddt;
            //txtContractEnded.Text = item.dtmcontractendeddt;
            hdnAgentMob.Value = item.vchMobileNo;
            hdnAgentEmail.Value = item.vchEmailID;
            hdnAgentApplNo.Value = item.vchapplicationNo;
            hdnAgentName.Value = item.vchAgentName;
            hdnAgentAddrss.Value = item.vchAddress;
            hdnAgentId.Value = item.intAgentID.ToString();

        }
    }

    protected void btnApprove_Click(object sender, EventArgs e)
    {
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {

                objAgent = new AgentAffiliationE();
                objAgent.Action = "CAF";
                objAgent.intaffilId = Convert.ToInt32(hdnaffilid.Value);
                objAgent.vchRemark = txtActionInfo.Text;
                objAgent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {

                    strresult = proxy.ManageAgentAffiliation(objAgent);


                }
            }
            else
            {

                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
                return;
            }

           
            ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
            try
            {
                ConfigureSMSForcancelAgentAffiliation();
            }
            catch (Exception)
            {
                smsFlag = false;
            }

            ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



            ///----------------------------------------------------------------------------Send Mail----------------------------------------------------------------------------
            //===========================================================================================================================================

            string From = MDEmail;
            string To = hdnAgentEmail.Value;
            string mailbody = "Dear applicant, Your  sales agent affiliation has been cancelled successfully. ";
            //"Congratulation! Your affiliation number <b>" + hdnAgentApplNo.Value + "</b> has been authorized successfully, now you are authorized Booking Sales Agent for the period of <b>" + txtContractStrted.Text + "</b> to <b>" + txtContractEnded.Text + "</b> . You can use our online services for tourist as per JTDC terms and condition.</b> UserName is <b>" + username + "</b> Password is  <b>" + pwd + "<b>";
            // 
            //PopulateBody(lblAck.Text);

            ////CommonMail mail = new CommonMail();
            try
            {
                CommonHelper.SendEMail(From, To, "Sales Agent Affiliation Cancellation", null, mailbody, From, "");
                //mail.SendMail("Agent Affiliation Confirmation", From, To, mailbody);
            }
            catch (Exception)
            {
                mailFlag = false;
            }
            //===========================================================================================================================================

            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');top.hidePageModal({reload:true});", true);


        }

        catch (Exception ex) { throw ex; }
        finally { objAgent = null; }
    }

    protected void ConfigureSMSForcancelAgentAffiliation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {
            SMSGetwayTour.sendSingleSMS(hdnAgentMob.Value, " Your sales agent affiliation has been cancelled successfully. ");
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

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "top.hidePageModal({reload:true});", true);

    }


}