
#region Page Info
//***************************************************************************************************************
// File Name             :  HotelFeedBack.aspx.cs
// Description           :  Hotel Feed Back
// Created by            :  Subhashree Chinaray
// Created on            :  16/06/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_CC_ManageFeedback
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.ServiceModel;
using proxyHotelBooking;
public partial class WebPortal_OnlineBooking_HotelBooking_HotelFeedBack : System.Web.UI.Page
{
   
    #region Objects and Variable
    FeedbackE objFeedbk = new FeedbackE();
    List<FeedbackE> list;
    string message = string.Empty;
    string strRetval = string.Empty;
    List<PaymentDetails> objPayment = null;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        using (HotelBooking_BLLClient proxy = new HotelBooking_BLLClient())
        {

            objPayment = proxy.GetPaymentDetails(Convert.ToInt32(Request.QueryString["PaymentId"]));
        }
        txtFname.Text = objPayment[0].VisitorName;
        txtEmail.Text = objPayment[0].userEMailID;
        txtMbl.Text = objPayment[0].userMobileNumber;
        txtFname.Enabled = false;
        txtEmail.Enabled = false;
        txtMbl.Enabled = false;
    }
    #region Member Function
    private void ApproveHotelProfile()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        objFeedbk = new FeedbackE();
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {
                objFeedbk.Action = "A";
                objFeedbk.Name = txtFname.Text;
                objFeedbk.EmailId =txtEmail.Text;
                objFeedbk.Phone = txtMbl.Text;
                objFeedbk.Subjectt = txtSubject.Text;
                objFeedbk.Feedback = txtFeedBack.Text;
                using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
                {
                    RetValue = proxy.ManageFeedback(objFeedbk);
                }
                if (RetValue == "1")
                {
                    message = "Thank you for your feedback. Department will take required action regarding the feedback.";
                    //MobileNo = objfeedback.Phone.Split('-');
                    //ConfigureSMSForFeedback(MobileNo[1]);
                }
                else if (RetValue == "59")
                {
                    message =  CommonHelper.GetEnumDescription((CommonMessages)int.Parse(RetValue));

                }


                //string[] rtnVal = new string[2];
                //rtnVal = RetValue.Split(',');

                //message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');$('#pageModal').modal('toggle');window.location='ApproveHotelProfile.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                string myscript = "alert('" + message + "');top.hidePageModal();";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", myscript, true);
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                outValues = null;
            }
        }

        catch (FaultException ex)
        {
            objFeedbk = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objFeedbk = null; }
    }
    protected string ValidateAll()
    {
        try
        {
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtFeedBack, "Name ", 200);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateMobile(txtMbl, "Mobile ", "YES");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtEmail, "Email ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateEmailTextBox(txtEmail, "Email", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }


            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtSubject, "Subject ", 500);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtFeedBack, "FeedBack ", 500);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            return "1";
        }
        catch { return txtFname.ClientID + ";Sorry ! You can not Provide FeedBack !"; }
    }
    #endregion
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        ApproveHotelProfile();
    }
}