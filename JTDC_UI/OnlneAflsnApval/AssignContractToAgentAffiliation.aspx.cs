#region Page Info
//****************************************************************************************************************
// File Name             :  AssignContractToAgentAffiliation.aspx.cs
// Description           :  This page used to Assign Contract Period for Agent Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  26/12/2016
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
using System.Configuration;
using esms_client;
using MailEngine;
using System.Text;
using System.Security.Cryptography;
public partial class OnlneAflsnApval_AssignContractToAgentAffiliation : System.Web.UI.Page
{
    #region Member Variable

    AgentAffiliationE objmng = new AgentAffiliationE();
  
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    string strresult,strrUseresult, message;
    string strRetval = string.Empty;
    char[] chararry = { '<', '>', '\'', '\"', '&', '%', '!', '=' };
    bool smsFlag = true;
    bool mailFlag = true;
    string MDJTDCMobileNo = ConfigurationManager.AppSettings["MDJTDCMobileNo"];
    string MDEmail = ConfigurationManager.AppSettings["MDEmail"];
   
    #endregion

    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!IsPostBack)
        {
            if (Request.QueryString["intaffilid"] != null)
            {
                GetPatmentData();
                GetData();
            }
            txtContractStrted.Attributes.Add("readonly", "true");
            txtContractEnded.Attributes.Add("readonly", "true");
        }

    }

    #endregion

    #region MemberFunction

    protected void GetData()
    {
        objmng = new AgentAffiliationE();
        objmng.Action = "GD";
        objmng.intaffilId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["intaffilid"]));

        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgentAffiliation(objmng);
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
    protected string ValidateAll()
    {
        try
        {


            if (txtContractStrted.Text == string.Empty)
            {
                return txtContractStrted.ClientID + ";Please enter Contract From !";
            }
            if (txtContractEnded.Text == string.Empty)
            {
                return txtContractEnded.ClientID + ";Please enter Contract To !";
            }

           
            if (txtActionInfo.Text != string.Empty)
            {
              
                if (txtActionInfo.Text[0] == '!' || txtActionInfo.Text[0] == '@' || txtActionInfo.Text[0] == '#' || txtActionInfo.Text[0] == '$' || txtActionInfo.Text[0] == '%' || txtActionInfo.Text[0] == '^' || txtActionInfo.Text[0] == '&' ||
                 txtActionInfo.Text[0] == '*' || txtActionInfo.Text[0] == '(' || txtActionInfo.Text[0] == ')' || txtActionInfo.Text[0] == '-' || txtActionInfo.Text[0] == '_' || txtActionInfo.Text[0] == '+' || txtActionInfo.Text[0] == '=' ||
                 txtActionInfo.Text[0] == '{' || txtActionInfo.Text[0] == '}' || txtActionInfo.Text[0] == '[' || txtActionInfo.Text[0] == ']' || txtActionInfo.Text[0] == '|' || txtActionInfo.Text[0] == ';' || txtActionInfo.Text[0] == ':' ||
                 txtActionInfo.Text[0] == '<' || txtActionInfo.Text[0] == '>' || txtActionInfo.Text[0] == '?' || txtActionInfo.Text[0] == ',' || txtActionInfo.Text[0] == '.' || txtActionInfo.Text[0] == '/' || txtActionInfo.Text[0] == '\\' ||
                 txtActionInfo.Text[0] == '~' || txtActionInfo.Text[0] == '`' || txtActionInfo.Text[0] == '\'' || txtActionInfo.Text[0] == '\"')
                {

                    return txtActionInfo.ClientID + ";Cannot allow special characters in 1st place of Enter Remark !";

                }
                if (chararry.Any(c => txtActionInfo.Text.Contains(c)))
                {
                    return txtActionInfo.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Enter Remark !";


                }

            }
            return "1";
        }
        catch { return txtContractStrted.ClientID + ";Sorry ! You can not Assign Contractual Period !"; }
    }
   
   
   
    private void TakeAction()
    {
        try
        {

            if (Request.QueryString["intpropertyid"] != null)
            {
                objmng.PropertyID = Convert.ToInt32(Server.UrlDecode(Request.QueryString["intpropertyid"]));
            }
           
            if (Request.QueryString["vchapplicationno"] != null)
            {
                objmng.vchapplicationNo =Server.UrlDecode(Request.QueryString["vchapplicationno"]);
            }

            objmng.vchRemark = txtActionInfo.Text;

            objmng.dtmcontractendeddt = txtContractEnded.Text;
            objmng.dtmcontractstarteddt = txtContractStrted.Text;
            objmng.CreatedBy = Convert.ToInt32(Session["DesigID"]);
            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {

              strresult = proxy.ManageAgentAffiliation(objmng);


            }

            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));

           
            if (strresult == "606")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='GenerateApprovalCertificate.aspx?intaffilid=" + Request.QueryString["intaffilid"] + "&AgentNm=" + hdnAgentName.Value + "&StrtDt=" + txtContractStrted.Text + "&EndDt=" + txtContractEnded.Text + "&ApplNo=" + hdnAgentApplNo.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
            }


        }




        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }

    }

  

    #endregion

    #region ButtonClick
    protected void btnSub_Click(object sender, EventArgs e)
    {
        //objmng.vchApprovests = 1;

        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {


                objmng.Action = "AC";
               
                TakeAction();
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }


        }

        catch (Exception ex) { throw ex; }
        finally { objmng = null; }

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='VerifyAssignAgentAffContract.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }


    protected void GetPatmentData()
    {

        try
        {
            objmng = new AgentAffiliationE();
            objmng.Action = "AAD";
            objmng.intaffilId = Convert.ToInt32(Request.QueryString["intaffilid"]);

            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetAgentAffiliation(objmng);
            }


            if (list.Count > 0)
            {

                foreach (var item in list)
                {
                    lblbnkRefNo.Text = item.vchBankReferenceNo;
                    lbltrancRefNo.Text = item.vchTxnReferenceNo;
                    lblAmount.Text = item.amount.ToString();
                    lblPaymentsts.Text = item.vchStatusReason;
                    lblTransdate.Text = item.vchTxnDate;
                }

            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }


    #endregion
}