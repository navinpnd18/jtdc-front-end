#region Page Info
//**********************************************************************************************
// File Name             : registrationBidder.aspx.cs
// Description           : To manage Bidders Registration
// Created by            : Bindeswari Sahoo
// Created on            : 16-Mar-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_BIDDER_REGD_MANAGE
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;
using System.Text;
using System.Security.Cryptography;

public partial class Tender_registrationBidder : System.Web.UI.Page
{
    #region Member Variables
    Bidders objBidder = null;
    List<Bidders> objBidderList = null;
    string retVal;
    bool availability;
    MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
    UTF8Encoding encoder = new UTF8Encoding();
    private string strPassNew;
    private string pwdstringNew;
    #endregion

    #region page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillCapctha();
            ViewState["state"] = "";
            if (!string.IsNullOrEmpty(Request.QueryString["BId"]))
            {
                GetBiddersData();
                btnReset.Text = "Cancel";
                btnSubmit.Text = "Update";
                btnCheckAvailability.Visible = false;
            }
        }
    }
    #endregion

    #region Member Function
    private void GetBiddersData()
    {
        try
        {
            objBidder = new Bidders();
            objBidder.Action = "E";
            objBidder.BidderId = int.Parse(Request.QueryString["BId"]);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objBidderList = proxy.ViewBidderRegistration(objBidder);
            }
            if (objBidderList.Count > 0)
            {
                ddlNationality.SelectedValue = objBidderList[0].Nationality.ToString();
                ddlCurrency.SelectedValue = objBidderList[0].Currency;
                txtUserId.Text = objBidderList[0].UserId;

                ddlOrgType.SelectedValue = objBidderList[0].OrgType.ToString();
                txtCName.Text = objBidderList[0].CompanyName;
                txtContactPerson.Text = objBidderList[0].ContactPerson;
                txtDesignation.Text = objBidderList[0].Designation;

                txtSignCertSlNo.Text = objBidderList[0].SignCertSlno;
                txtCertUserName.Text = objBidderList[0].CertUserName;
                txtCertOwner.Text = objBidderList[0].CertOwner;
                txtCertExp.Text = objBidderList[0].CertExpiry;

                txtCertAuth.Text = objBidderList[0].CertAuthCAIssuer;
                txtCertClass.Text = objBidderList[0].CertClass;
                txtCepherSlno.Text = objBidderList[0].CepherCertSlno;
                txtCepherCertUserName.Text = objBidderList[0].CepherUserName;
                txtCepherCertOwner.Text = objBidderList[0].CepherOwner;
                txtCepherCertExp.Text = objBidderList[0].CepherExpiry;
                txtCepherCertAuth.Text = objBidderList[0].CepherAuthCAIssuer;
                txtCepherCertClass.Text = objBidderList[0].CepherClass;
           
                ddlNationality.Enabled = false;
                ddlCurrency.Enabled = false;
                txtUserId.Enabled = false;

                //ddlOrgType.SelectedValue ="0";
                //txtCName.Text = "";
                //txtContactPerson.Text = "";
                //txtDesignation.Text = "";

                txtSignCertSlNo.Enabled = false;
                txtCertUserName.Enabled = false;
                txtCertOwner.Enabled = false;
                txtCertExp.Enabled = false;

                txtCertAuth.Enabled = false;
                txtCertClass.Enabled = false;
                txtCepherSlno.Enabled = false;
                txtCepherCertUserName.Enabled = false;
                txtCepherCertOwner.Enabled = false;
                txtCepherCertExp.Enabled = false;
                txtCepherCertAuth.Enabled = false;
                txtCepherCertClass.Enabled = false;
            }
        }
        catch (Exception ex)
        { }
    }
    private string saveBidderRegistration()
    {
        try
        {
            
            Byte[] hashbytesNew = md5Hasher.ComputeHash(encoder.GetBytes("password"));
            strPassNew = BitConverter.ToString(hashbytesNew);
            pwdstringNew = strPassNew.Replace("-", null);

            objBidder = new Bidders();
            if (!string.IsNullOrEmpty(Request.QueryString["BId"]))
            {
                objBidder.Action = "U";
                objBidder.BidderId = int.Parse(Request.QueryString["BId"]);
            }
            else
            {
                objBidder.Action = "A";
            }
            objBidder.Nationality = int.Parse(ddlNationality.SelectedValue);
            objBidder.Currency = ddlCurrency.SelectedValue;
            objBidder.UserId = txtUserId.Text.Trim();
            objBidder.Password = pwdstringNew;
            objBidder.OrgType = int.Parse(ddlOrgType.SelectedValue);
            objBidder.CompanyName = txtCName.Text.Trim();
            objBidder.ContactPerson = txtContactPerson.Text.Trim();
            objBidder.Designation = txtDesignation.Text.Trim();
            objBidder.SignCertSlno = txtSignCertSlNo.Text.Trim();
            objBidder.CertUserName = txtCertUserName.Text.Trim();
            objBidder.CertOwner = txtCertOwner.Text.Trim();
            objBidder.CertExpiry = txtCertExp.Text.Trim();
            objBidder.CertAuthCAIssuer = txtCertAuth.Text.Trim();
            objBidder.CertClass = txtCertClass.Text.Trim();
            objBidder.CepherCertSlno = txtCepherSlno.Text.Trim();
            objBidder.CepherUserName = txtCepherCertUserName.Text.Trim();
            objBidder.CepherOwner = txtCepherCertOwner.Text.Trim();
            objBidder.CepherExpiry = txtCepherCertExp.Text.Trim();
            objBidder.CepherAuthCAIssuer = txtCepherCertAuth.Text.Trim();
            objBidder.CepherClass = txtCepherCertClass.Text.Trim();
            objBidder.QuestionId = int.Parse(ddlHintQuest.SelectedValue);
            objBidder.Answer = txtHintAns.Text.Trim();
            //objBidder.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.ManageBidderRegistration(objBidder);
            }
            //lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
            //MsgPopup.Show();

        }
        catch (Exception ex)
        {
            //lblMessage.Text = ex.Message;
            //MsgPopup.Show();
        }
        return retVal;
    }
    void FillCapctha()
    {
        try
        {
            Random random = new Random();
            string combination = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 6; i++)
                captcha.Append(combination[random.Next(combination.Length)]);
            Session["captcha"] = captcha.ToString();
            CaptchaImage.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch (NullReferenceException ex)
        {
            lblMessage.Text = ex.Message;
            MsgPopup.Show();
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.Message;
            MsgPopup.Show();
        }
    }
    private bool checkAvailability()
    {
        try
        {
            objBidder = new Bidders();
            objBidderList=new List<Bidders>();
            objBidder.Action="C";
            objBidder.UserId=txtUserId.Text.Trim();
            using(TenderBLClient proxy=new TenderBLClient())
            {
                objBidderList = proxy.ViewBidderRegistration(objBidder); 
            }
            if (objBidderList[0].Status.ToString() == "0")
                availability = false;
            else
                availability = true;
        
        }
        catch (Exception ex)
        {
            //lblMessage.Text = ex.Message;
            //MsgPopup.Show();
        }
        return availability;
    }
    #endregion

    #region Linkbutton Event
    protected void lbtnchangecaptcha_Click(object sender, EventArgs e)
    {
        FillCapctha();
    }
    #endregion

    #region Button  Click Event
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["captcha"].ToString() != txtCaptchaCode.Text)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Invalid Captcha Code');", true);
            //lblMessage.Text = "Invalid Captcha Code";
            FillCapctha();
            //MsgPopup.Show();
            return;
        }
        ViewState["state"] = "1";
        retVal=(string)saveBidderRegistration();
        switch (retVal)
        {
            case "721":
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');location.replace(window.location.href)';", true);
                break;
            case "2":
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='BidderProfile.aspx';", true);
                break;
            default:
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                break;
        }
    }
    protected void btnCheckAvailability_Click(object sender, EventArgs e)
    {
        if (txtUserId.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('User Id should not be left blank!');", true); txtUserId.Focus();
            return;
        }
        if (checkAvailability())
        {
            retVal = "719";
        }
        else
        {
            retVal = "722";
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
        //MsgPopup.Show();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
         if (!string.IsNullOrEmpty(Request.QueryString["BId"]))
             ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to Cancel?');window.location='BidderProfile.aspx';", true);
             //lblConfirmMsg.Text = "Are you sure want to Cancel?";
         else
             ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Are you sure want to Reset?');window.location.replace(window.location.href);", true);
        //lblConfirmMsg.Text = "Are you sure want to Reset?";
        //ConfirmPopup.Show();
       
    }
    protected void btnYes_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "window.location.replace(window.location.href);", true);
        btnReset.Focus();
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["BId"]))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "window.location='BidderProfile.aspx';", true);
        }
        else
        {
            if (ViewState["state"].ToString() == "1")
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "window.location.replace(window.location.href);", true);
            else
                MsgPopup.Hide();
        }
    }
    #endregion
}