#region Page Info
//**********************************************************************************************
// File Name             : AgentAffiliationAction.aspx
// Description           : This page approves Agent Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  05/03/2016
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
using esms_client;
using System.Configuration;


public partial class AgentAffiliationAction : System.Web.UI.Page
{
    AgentAffiliationE objmng = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    string strresult, message;
    string strRetval = string.Empty;
    char[] chararry = { '<', '>', '\'', '\"', '&', '%', '!', '=' };
    bool smsFlag = true;
    bool mailFlag = true;
    string MDJTDCMobileNo = ConfigurationManager.AppSettings["MDJTDCMobileNo"];
    string MDEmail = ConfigurationManager.AppSettings["MDEmail"];

    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!IsPostBack)
        {
            hdnApplicationNo.Value = Server.UrlDecode(Request.QueryString["vchapplicationno"]);
            if (Request.QueryString["intaffilid"] != null)
            {
                GetData();
               // GetRemark();
            }
            txtApprovedt.Text = DateTime.Now.Date.ToString("dd-MMM-yyyy");
            txtApprovedt.Attributes.Add("readonly", "true");
            //txtContractStrted.Attributes.Add("readonly", "true");
            //txtContractEnded.Attributes.Add("readonly", "true");
            txtPayable.Attributes.Add("readonly", "true");
            GetAmount();
        }
       
    }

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
            txtApprovedt.Text = item.dtmapproveddt;
            hdnAgentEmail.Value = item.vchEmailID;
            //txtContractStrted.Text = item.dtmcontractstarteddt;
            //txtContractEnded.Text = item.dtmcontractendeddt;
            
        }
    }

    protected void GetAmount()
    {
        objmng = new AgentAffiliationE();
        objmng.Action = "Fee";


        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgentAffiliation(objmng);
        }
        foreach (var item in list)
        {

            txtPayable.Text = Convert.ToString(item.amount);
        }
        if (txtPayable.Text == string.Empty || txtPayable.Text == "0" || txtPayable.Text == "0.00")
        {
            lblMsg.Visible = true;
        }
        else
        {
            lblMsg.Visible = false;
        }
    }
    protected string ValidateAll()
    {
        try
        {


            if (txtApprovedt.Text == string.Empty)
            {
                return txtApprovedt.ClientID + ";Please enter Approve Date !";
            }
            //if (txtContractStrted.Text == string.Empty)
            //{
            //    return txtContractStrted.ClientID + ";Please enter Contract From !";
            //}
            //if (txtContractEnded.Text == string.Empty)
            //{
            //    return txtContractEnded.ClientID + ";Please enter Contract To !";
            //}
           
            if (CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPayable, "Payable", 10) != "PASS")
            {

                return txtPayable.ClientID + ";"+CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPayable, "Payable", 10);

            }

            if (txtActionInfo.Text == string.Empty)
            {
                return txtActionInfo.ClientID + ";Please enter Remark   !";
            }
            else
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
        catch { return txtApprovedt.ClientID + ";Sorry ! You can not Approve/Reject !"; }
    }

    protected string ValidateReject()
    {
        try
        {


            if (txtApprovedt.Text == string.Empty)
            {
                return txtApprovedt.ClientID + ";Please enter Approve Date !";
            }

            if (txtActionInfo.Text == string.Empty)
            {
                return txtActionInfo.ClientID + ";Please enter Remark   !";
            }
            else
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
        catch { return txtApprovedt.ClientID + ";Sorry ! You can not Approve/Reject !"; }
    }
    private void TakeAction()
    {
        try
        {
            if (Request.QueryString["intpropertyid"] != null)
            {
                objmng.PropertyID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["intpropertyid"]));
            }
            if (Request.QueryString["intNoofApproval"] != null)
            {
                objmng.intNoofApproval = Convert.ToInt32(Server.UrlDecode(Request.QueryString["intNoofApproval"]));
            }
            if (Request.QueryString["intaffilid"] != null)
            {
                objmng.intaffilId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["intaffilid"]));
            }
            if (Request.QueryString["intlevelid"] != null)
            {
                objmng.intlevelid = Convert.ToInt32(Server.UrlDecode(Request.QueryString["intlevelid"]));
            }
            if (Request.QueryString["vchapplicationno"] != null)
            {
                objmng.vchapplicationNo =Server.UrlDecode(Request.QueryString["vchapplicationno"]);
            }

            objmng.vchRemark = txtActionInfo.Text;

            objmng.dtmapproveddt = txtApprovedt.Text;

            //objmng.dtmcontractendeddt = txtContractEnded.Text;
            //objmng.dtmcontractstarteddt = txtContractStrted.Text;


            if (txtPayable.Text == "")
            {
                txtPayable.Text = "0.00";
            }
            objmng.amount = Convert.ToDecimal(txtPayable.Text);

            objmng.CreatedBy = Convert.ToInt32(Session["DesigID"]);
            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {

                strresult = proxy.ManageAgentAffiliation(objmng);


            }
            string[] arrString = strresult.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(arrString[0]));

            // SMS to applicant for security payment after approval complete
            if (arrString.Count() > 1)
            {
                if (arrString[1] == "0")
                {
                    if (arrString[1] == "0" & arrString[3] == "0")
                    {
                        hdnMobileNo.Value = arrString[2];

                        ///////////---------------------Send SMS
                        //===========================================================================================================================================

                        try
                        {
                            ConfigureSMSForApproval();
                        }
                        catch (Exception)
                        {
                            smsFlag = false;
                        }
                        //===========================================================================================================================================



                        ///////////---------------------Send Mail
                        //===========================================================================================================================================

                        string From = MDEmail;
                        string To = hdnAgentEmail.Value;
                        string mailbody = "Dear applicant, your Sales Agent Affiliation bearing Acknowledgement no <b>" + hdnApplicationNo.Value + "</b> has been approved successfully. Payment link has been activated in \"Track Status\".Use this link for security payment within 6 days from the date of approval .Thank You. ";
                        //PopulateBody(lblAck.Text);

                        ////CommonMail mail = new CommonMail();
                        try
                        {
                            CommonHelper.SendEMail(From, To, "Sales Agent Approval Confirmation", null, mailbody, From, "");
                            //mail.SendMail("Agent Affiliation Confirmation", From, To, mailbody);
                        }
                        catch (Exception)
                        {
                            mailFlag = false;
                        }
                        //===========================================================================================================================================

                    }

                    else if (arrString[1] == "0" & arrString[3] == "1") //Mail and SMS for renewal
                    {
                        hdnMobileNo.Value = arrString[2];

                        ///////////---------------------Send SMS
                        //===========================================================================================================================================

                        try
                        {
                            ConfigureSMSForRenewal();
                        }
                        catch (Exception)
                        {
                            smsFlag = false;
                        }
                        //===========================================================================================================================================



                        ///////////---------------------Send Mail
                        //===========================================================================================================================================

                        string From = MDEmail;
                        string To = hdnAgentEmail.Value;
                        string mailbody = "Dear applicant, your Sales Agent Affiliation bearing Acknowledgement no <b>" + hdnApplicationNo.Value + "</b> has been approved successfully. If refund has been made against previous application then  use \"Track Status\" link for security payment within 6 days from the date of approval else verify status. Thank You.  ";
                        //PopulateBody(lblAck.Text);

                        ////CommonMail mail = new CommonMail();
                        try
                        {
                            CommonHelper.SendEMail(From, To, "Sales Agent Approval Confirmation", null, mailbody, From, "");
                            //mail.SendMail("Agent Affiliation Confirmation", From, To, mailbody);
                        }
                        catch (Exception)
                        {
                            mailFlag = false;
                        }
                        //===========================================================================================================================================






                    }

                }
            }

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewAplcsnStusAgnt.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"]+"';", true);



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


                objmng.Action = "T";
                if (Request.QueryString["vchApprovests"] != null)
                {
                    objmng.vchApprovests = Convert.ToInt32(Request.QueryString["vchApprovests"]);
                }
                btnSub.Enabled = false;
                btnReject.Enabled = false;
                btnCancel.Enabled = false;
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

    protected void btnReject_Click(object sender, EventArgs e)
    {
        try
        {
            if ((strRetval = ValidateReject()) == "1")
            {
                btnSub.Enabled = false;
                btnReject.Enabled = false;
                btnCancel.Enabled = false;

                //objmng.vchApprovests = 2;
                objmng.Action = "RE";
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
        btnSub.Enabled = false;
        btnReject.Enabled = false;
        btnCancel.Enabled = false;
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='viewAplcsnStusAgnt.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"]+"';", true);
    }
    
    protected void  ConfigureSMSForApproval()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            //SMSGetwayTour.sendSingleSMS(hdnMobileNo.Value, "Sales Agent Affiliation bearing application no. is " + hdnApplicationNo.Value + " has been approved successfully. Payment link has been activated use this link for security payment within 6 days from the approval date. ");
            SMSGetwayTour.sendSingleSMS(hdnMobileNo.Value, "Acknowledgement no " + hdnApplicationNo.Value + " has been approved successfully. Use \"Track Status\" link for security payment within 6 days. Thank You.  ");
           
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

    protected void ConfigureSMSForRenewal()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
            //SMSGetwayTour.sendSingleSMS(hdnMobileNo.Value, "Sales Agent Affiliation bearing application no. is " + hdnApplicationNo.Value + " has been approved successfully. Payment link has been activated use this link for security payment within 6 days from the approval date. ");
            SMSGetwayTour.sendSingleSMS(hdnMobileNo.Value, "Acknowledgement no " + hdnApplicationNo.Value + " has been approved successfully. If refund against previous application has been made then use \"Track Status\" link for security payment within 6 days else verify status. Thank You.  ");
           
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



    

    protected void txtApprovedt_TextChanged(object sender, EventArgs e)
    {
        if (txtApprovedt.Text == string.Empty)
        {
            txtApprovedt.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Approve Date can not left blank');", true);
        }

        else
        {
            if (!(Convert.ToDateTime(txtApprovedt.Text) == DateTime.Now.Date))
            {
                txtApprovedt.Text = string.Empty;
                txtApprovedt.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Approve Date should be current date');", true);

            }

        }
    }
}
