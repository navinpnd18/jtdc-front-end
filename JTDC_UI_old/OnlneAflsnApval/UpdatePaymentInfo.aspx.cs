#region Page Info
//**********************************************************************************************
// File Name             : UpdatePaymentInfo.aspx.cs
// Description           : This page is used to upload payment info
// Created by            :  Subhashree Chinaray
// Created on            :  18/08/2017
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
public partial class OnlneAflsnApval_UpdatePaymentInfo : System.Web.UI.Page
{
    #region MemberVariable
    AgentAffiliationE objAgent = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    string message, MaxID, NewFileName, strRetval, strresult = string.Empty;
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
        }
    }

    protected string ValidateAll()
    {
        try
        {

            if (txtbankref.Text != string.Empty)
            {
                if (txtbankref.Text[0] == '!' || txtbankref.Text[0] == '@' || txtbankref.Text[0] == '#' || txtbankref.Text[0] == '$' || txtbankref.Text[0] == '%' || txtbankref.Text[0] == '^' || txtbankref.Text[0] == '&' ||
                txtbankref.Text[0] == '*' || txtbankref.Text[0] == '(' || txtbankref.Text[0] == ')' || txtbankref.Text[0] == '-' || txtbankref.Text[0] == '_' || txtbankref.Text[0] == '+' || txtbankref.Text[0] == '=' ||
                txtbankref.Text[0] == '{' || txtbankref.Text[0] == '}' || txtbankref.Text[0] == '[' || txtbankref.Text[0] == ']' || txtbankref.Text[0] == '|' || txtbankref.Text[0] == ';' || txtbankref.Text[0] == ':' ||
                txtbankref.Text[0] == '?' || txtbankref.Text[0] == ',' || txtbankref.Text[0] == '.' || txtbankref.Text[0] == '/' || txtbankref.Text[0] == '\\' ||
                txtbankref.Text[0] == '~' || txtbankref.Text[0] == '`' || txtbankref.Text[0] == '\'' || txtbankref.Text[0] == '\"')
                {

                    return txtbankref.ClientID + ";Cannot allow special characters in 1st place of Bank Reference No !";

                }

            }
            if (txttransactref.Text != string.Empty)
            {
                if (txttransactref.Text[0] == '!' || txttransactref.Text[0] == '@' || txttransactref.Text[0] == '#' || txttransactref.Text[0] == '$' || txttransactref.Text[0] == '%' || txttransactref.Text[0] == '^' || txttransactref.Text[0] == '&' ||
                txttransactref.Text[0] == '*' || txttransactref.Text[0] == '(' || txttransactref.Text[0] == ')' || txttransactref.Text[0] == '-' || txttransactref.Text[0] == '_' || txttransactref.Text[0] == '+' || txttransactref.Text[0] == '=' ||
                txttransactref.Text[0] == '{' || txttransactref.Text[0] == '}' || txttransactref.Text[0] == '[' || txttransactref.Text[0] == ']' || txttransactref.Text[0] == '|' || txttransactref.Text[0] == ';' || txttransactref.Text[0] == ':' ||
                txttransactref.Text[0] == '?' || txttransactref.Text[0] == ',' || txttransactref.Text[0] == '.' || txttransactref.Text[0] == '/' || txttransactref.Text[0] == '\\' ||
                txttransactref.Text[0] == '~' || txttransactref.Text[0] == '`' || txttransactref.Text[0] == '\'' || txttransactref.Text[0] == '\"')
                {

                    return txttransactref.ClientID + ";Cannot allow special characters in 1st place of Transaction Reference No !";

                }

            }
            return "1";
        }
        catch { return txtbankref.ClientID + "; Sorry ! You can not update Bank Reference No !"; }
    }

    protected void btnApprove_Click(object sender, EventArgs e)
    {
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {

                objAgent = new AgentAffiliationE();
                objAgent.Action = "UP";
                objAgent.intaffilId = Convert.ToInt32(hdnaffilid.Value);
                objAgent.vchRemark = txtbankref.Text;
                objAgent.vchAccountNo = txttransactref.Text;
                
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

            

            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');top.hidePageModal({reload:true});", true);


        }

        catch (Exception ex) { throw ex; }
        finally { objAgent = null; }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "top.hidePageModal({reload:true});", true);

    }
}