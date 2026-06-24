#region Page Info
//***************************************************************************************************************
// File Name             : RefundSalesAgent.aspx
// Description           : This page is used to refund sales agent security
// Created by            :  Subhashree Chinaray
// Created on            :  06/02/2018
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  [USP_JTDC_AFF_MANAGE_AGENT_Profile_AFFILIATION]
// ***************************************************************************************************************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
public partial class OnlneAflsnApval_RefundSalesAgent : System.Web.UI.Page
{
    AgentAffiliationE objAffl = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    string strRetval, message;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["intaffilid"]))
            {
               
                GetData();

            }

        }
        trIssueDt.Visible = false;
        trChqDDNo.Visible = false;
    }

    protected void GetData()
    {

        try
        {
            objAffl.Action = "PRS";
            objAffl.intaffilId =Convert.ToInt32(Request.QueryString["intaffilid"]);
            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetAgentAffiliationForProfileEditPermit(objAffl);
            }
           

            if (list.Count > 0)
            {

                foreach (var item in list)
                {

                    lblApplId.Text = item.vchapplicationNo;
                    lblSalesAgent.Text = item.vchAgentName;
                    lblContractFrom.Text = item.dtmcontractstarteddt;
                    lblContractTo.Text = item.dtmcontractendeddt;
                    lblRefAmt.Text = item.amount.ToString();
                    

                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }
    protected string ValidateAll()
    {
        try
        {
            if (rdbModPymnt.SelectedValue != "1")
            {
                if (txtIssueDate.Text == string.Empty)
                {
                    return txtIssueDate.ClientID + ";Please enter Issue Date !";
                }
                else if (txtChqDDNo.Text == string.Empty)
                {
                    return txtChqDDNo.ClientID + ";Please enter Cheque/DD No. !";
                }
               

            }
            if (txtRemark.Text == string.Empty)
            {
                return txtRemark.ClientID + ";Please enter Remarks !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtRemark, "Remarks") != "PASS")
                {
                    return txtRemark.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRemark, "Remarks");
                }

            }           
            return "1";
        }
        catch { return txtRemark.ClientID + ";Sorry ! You can not Take Action !"; }



    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

       
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {


                if (!string.IsNullOrEmpty(Request.QueryString["intaffilid"]))
                {
                    objAffl.intaffilId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["intaffilid"].ToString()));
                }

                objAffl.Action = "AR";
                if (!string.IsNullOrEmpty(Request.QueryString["intpropertyid"]))
                {
                    objAffl.PropertyID = Convert.ToInt32(Server.UrlDecode(Request.QueryString["intpropertyid"].ToString()));
                }
                objAffl.vchAddress = txtRemark.Text;
                objAffl.amount = Convert.ToDecimal(lblRefAmt.Text);
                objAffl.intCountryId = Convert.ToInt32(rdbModPymnt.SelectedValue);

                if (rdbModPymnt.SelectedValue != "1")
                {
                    objAffl.vchContactPerson = txtIssueDate.Text;
                    objAffl.vchLandLineSTDCode = txtChqDDNo.Text;
                }

                objAffl.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    strRetval = proxy.ManageAgentAffiliationProfile(objAffl);
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                }
                

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='PreRefundSalesAgent.aspx?linkn=" + Server.UrlDecode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlDecode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlDecode(Request.QueryString["btn"]) + "&tab=" + Server.UrlDecode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlDecode(Request.QueryString["PgIndx"]) + "&PgSize=" + Server.UrlDecode(Request.QueryString["PgSize"]) + "';", true);
                btnSubmit.Enabled = false;
                //window.location='viewAdminComplain.aspx?linkm=G6&linkn=39&btn=54&tab=74&ranNum=FCF55A303B71B84D326FB1D06E332A26';
            }


            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }
        }

        catch (Exception ex)
        {
            objAffl = null;
            strRetval = string.Empty;
            throw new Exception(ex.Message);
        }
        finally
        {
            objAffl = null;
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='PreRefundSalesAgent.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }
    protected void rdbModPymnt_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdbModPymnt.SelectedValue != "1")
        {
            trIssueDt.Visible = true;
            trChqDDNo.Visible = true;
            
            txtIssueDate.Attributes.Add("readonly", "readonly");
        }
        else
        {
           
                trIssueDt.Visible = false;
                trChqDDNo.Visible = false;
           
        }
        txtIssueDate.Text = "";
        txtChqDDNo.Text = "";
      
    }
}