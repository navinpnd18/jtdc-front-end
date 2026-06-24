#region Page Info
//**********************************************************************************************
// File Name             : AssignContractToHotelAffiliation.aspx
// Description           : This page used to Assign Contract Period for Hotel Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  26/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_HOTEL_AFFILIATION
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
using MailEngine;
public partial class OnlneAflsnApval_AssignContractToHotelAffiliation : System.Web.UI.Page
{
    #region Member variable

    HotelAffiliationE objmng = new HotelAffiliationE();
    List<HotelAffiliationE> list = new List<HotelAffiliationE>();
    string strresult, message;
    bool smsFlag = true;
    bool mailFlag = true;
    string MDJTDCMobileNo = ConfigurationManager.AppSettings["MDJTDCMobileNo"];
    string MDEmail = ConfigurationManager.AppSettings["MDEmail"];
    #endregion


    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!IsPostBack)
        {
            if (Request.QueryString["intaffilid"] != null)
            {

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
        objmng = new HotelAffiliationE();
        objmng.Action = "GD";
        objmng.intaffilid = Convert.ToInt32(Server.UrlDecode( Request.QueryString["intaffilid"]));

        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetHotelAffiliation(objmng);
        }
        foreach (var item in list)
        {

            txtContractStrted.Text = item.dtmcontractstarteddt;
            txtContractEnded.Text = item.dtmcontractendeddt;
            hdnHotelierMob.Value = item.MobileNo;
            hdnHotelApplNo.Value = item.vchapplicationno;
            hdnHotelierEmail.Value = item.EmailID;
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
               
                if (CommonHelper.ValidateTextbox_First_Char(txtActionInfo, "enter Remark") != "PASS")
                {
                    return txtActionInfo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtActionInfo, "enter Remark");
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
                objmng.PropertyID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["intpropertyid"]));
            }

            if (Request.QueryString["vchapplicationno"] != null)
            {
                objmng.vchapplicationno =Server.UrlDecode( Request.QueryString["vchapplicationno"]);
            }

            objmng.vchRemark = txtActionInfo.Text;

            objmng.dtmcontractendeddt = txtContractEnded.Text;
            objmng.dtmcontractstarteddt = txtContractStrted.Text;


            objmng.CreatedBy = Convert.ToInt32(Session["DesigID"]);


            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {

                strresult = proxy.ManageHotelAffiliation(objmng);


            }
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));


            ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
            try
            {
                ConfigureSMSForHotelAffiliation();
            }
            catch (Exception)
            {
                smsFlag = false;
            }

            ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------

             ///////////---------------------Send Mail
            //===========================================================================================================================================

            string From = MDEmail;
            string To = hdnHotelierEmail.Value;
            string mailbody = "Congratulation! Your affiliation number " + hdnHotelApplNo.Value + " has been authorized successfully, now you are the authorized Hotelier for the period of  " + txtContractStrted.Text + " to " + txtContractEnded.Text + " You can use our online services for tourist as per JTDC terms and condition. ";
            //PopulateBody(lblAck.Text);

            ////CommonMail mail = new CommonMail();
            try
            {
                CommonHelper.SendEMail(From, To, "Hotel Affiliation Confirmation", null,mailbody, From, "");
                //mail.SendMail("Hotel Affiliation Confirmation", From, To, mailbody);
            }
            catch (Exception)
            {
                mailFlag = false;
            }
            //===========================================================================================================================================
           

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewApplicationStatus.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] +"';", true);

            //window.location='viewApplicationStatus.aspx?linkm=G15&linkn=30&btn=17&tab=133';

        }




        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }

    }
    protected void ConfigureSMSForHotelAffiliation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

            // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
            //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);

            //Message To Affiliated User

            SMSGetwayTour.sendSingleSMS(hdnHotelierMob.Value, " Hotel Affiliation bearing Application No " +hdnHotelApplNo.Value+ " whose Contract Start Date is " + txtContractStrted.Text + " and Contract End Date is " + txtContractEnded.Text );
            // Message To MD JTDC

            SMSGetwayTour.sendSingleSMS(MDJTDCMobileNo, " Hotel Affiliation bearing Application No " + hdnHotelApplNo.Value + " whose Contract Start Date is " + txtContractStrted.Text + " and Contract End Date is " + txtContractEnded.Text);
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


    #endregion


    #region Button Click

    protected void btnSub_Click(object sender, EventArgs e)
    {
        // objmng.intApprovalSts = 1;

        try
        {
            if ((strresult = ValidateAll()) == "1")
            {

                objmng.Action = "AC";
              
                TakeAction();
            }
            else
            {
                string[] outValues = strresult.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }


        }

        catch (Exception ex) { throw ex; }
        finally { objmng = null; }


    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='viewApplicationStatus.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] +"';", true);
        //window.location='viewApplicationStatus.aspx?linkm=G15&linkn=30&btn=17&tab=133';
    }

    #endregion

   

}