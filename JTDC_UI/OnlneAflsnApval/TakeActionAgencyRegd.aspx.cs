#region Page Info
//**********************************************************************************************
// File Name             : TakeActionAgencyRegd.aspx.cs
// Description           : This page approves/rejects Verified Order
// Created by            :  Subhashree Chinaray
// Created on            :  02/01/2017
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
public partial class OnlneAflsnApval_TakeActionAgencyRegd : System.Web.UI.Page
{

    #region
    AgencyRegistration objAgency = new AgencyRegistration();
    List<AgencyRegistration> list = new List<AgencyRegistration>();
    string strresult, message;
    string strRetval = string.Empty;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["AgencyId"] != null)
        {
            hdnintAgencyId.Value = Request.QueryString["AgencyId"].ToString();
        }

        txtContractStrted.Attributes.Add("readonly", "true");
        txtContractEnded.Attributes.Add("readonly", "true");
        txtContractStrted.Text = DateTime.Now.Date.ToString("dd-MMM-yyyy");
       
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
            
           
            return "1";
        }
        catch { return txtContractStrted.ClientID + ";Sorry ! You can not Approve/Reject !"; }
    }
    private void TakeAction()
    {
        try
        {
            objAgency = new AgencyRegistration();
            objAgency.Action = "APP";
            objAgency.intApprove = 1;
            objAgency.intAgencyId =Convert.ToInt32( hdnintAgencyId.Value);
            objAgency.dtmContractFrom =txtContractStrted.Text;

            objAgency.dtmContractTo = txtContractEnded .Text;
            objAgency.vchApproveRemark = txtActionInfo.Text;

            objAgency.CreatedBy = Convert.ToInt32(Session["UserId"]);
            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {

                strresult = proxy.ManageAgencyRegd(objAgency);


            }

            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ApprovalCertificate.aspx?AgencyId=" + hdnintAgencyId.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);



        }




        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }

    }
    protected void btnSub_Click(object sender, EventArgs e)
    {
        //objmng.vchApprovests = 1;

        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {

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
        finally { objAgency  = null; }

    }

    protected void btnReject_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtActionInfo.Text == string.Empty)
            {
                txtActionInfo.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Remark can not be left blank');", true);

            }
            else
            {
                objAgency = new AgencyRegistration();
                objAgency.Action = "APP";
                objAgency.intApprove = 2;
                objAgency.intAgencyId = Convert.ToInt32(hdnintAgencyId.Value);
                objAgency.CreatedBy = Convert.ToInt32(Session["UserId"]);
                objAgency.vchApproveRemark = txtActionInfo.Text;
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {

                    strresult = proxy.ManageAgencyRegd(objAgency);


                }

                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVerifictnToDirector.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

            }
        }

        catch (Exception ex) { throw ex; }
        finally { objAgency = null; }

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ViewVerifictnToDirector.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }



}