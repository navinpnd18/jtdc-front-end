#region Page Info
//**********************************************************************************************
// File Name             : ManageVisitor.aspx
// Description           : This page used to manage visitors
// Created by            :  Subhashree Chinaray
// Created on            :  05/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_USER_USERREGISTRATION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ManageUserSVC;
using System.ServiceModel;

public partial class ManageUser_ManageVisitor : System.Web.UI.Page
{
    #region MemberVariable
    ManageUserE objtour = new ManageUserE();
    List<ManageUserE> lst = new List<ManageUserE>();
    string message = string.Empty;
    string strRetval = string.Empty;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            if (!string.IsNullOrEmpty(Request.QueryString["RegistrationId"]))
            {
                hdnCID.Value =Server.UrlDecode( Request.QueryString["RegistrationId"]);
                GetData();
                ButtonText();
            }
            else
            {
                hdnCID.Value = "0";
            }
            if (btnSubmit.Text == "Submit")
            {
                btnSubmit.Enabled = false;
            }
            else
            {
                btnSubmit.Enabled = true;
            }
        }
    }
    public void GetData()
    {
        try
        {
            objtour = new ManageUserE();
            lst = new List<ManageUserE>();
            objtour.Action = "E";
            objtour.intUserId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["RegistrationId"].ToString()));

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                lst = proxy.GetVisitor(objtour);
            }

            foreach (var item in lst)
            {
                hdnId.Value = item.RegistrationId.ToString();
                txtPackageNm.Text = item.VisitorName.ToString();
                txtMobile.Text = item.Mobile.ToString();
                txtEmail.Text = item.EmailId;
                if (!string.IsNullOrEmpty(item.Addresss))
                {
                    txtContactDtls.Text = item.Addresss.ToString();
                }

            }
        }
        catch (Exception ex)
        {
            objtour = null; strRetval = null;
        }
    }
    private void ButtonText()
    {
        if (hdnId.Value == "0")
        {
            btnSubmit.Text = "Submit";
            btnSubmit.Enabled=false;
            btnReset.Text = "Cancel";
        }
        else
        {
            btnSubmit.Text = "Update";
            btnReset.Text = "Cancel";
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        //window.location='ViewVisitor.aspx?linkm=G21&linkn=80&btn=137&tab=244';
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ViewVisitor.aspx?linkn=" +Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }

    protected string ValidateAll()
    {
        try
        {

            if (txtPackageNm.Text == string.Empty)
            {
                return txtPackageNm.ClientID + ";Please enter Visitor Name !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtPackageNm, "Visitor Name") != "PASS")
                {
                    return txtPackageNm.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtPackageNm, "Visitor Name");
                }
            }
            if (txtContactDtls.Text == string.Empty)
            {
                return txtContactDtls.ClientID + ";Please enter Address !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtContactDtls, "Address") != "PASS")
                {
                    return txtContactDtls.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtContactDtls, "Address");
                }
            }
            if (CommonHelper.ValidateMobile(txtMobile, "Mobile No", "YES") != "PASS")
            {
                return txtMobile.ClientID + ";" + CommonHelper.ValidateMobile(txtMobile, "Mobile No", "YES");
            }
            if (CommonHelper.ValidateEmailTextBox(txtEmail, "EmailId",50) != "PASS")
            {
                return txtEmail.ClientID + ";" + CommonHelper.ValidateMobile(txtEmail, "Mobile No", "YES");
            }
             



            return "1";
        }
        catch { return txtPackageNm.ClientID + ";Sorry ! You can not Update Visitor Details !"; }



    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Add();
    }
    private void Add()
    {
       

        objtour = new ManageUserE();
        lst = new List<ManageUserE>();
        string MaxID = string.Empty;
        try
        {


            if ((strRetval = ValidateAll()) == "1")
            {

            if (hdnCID.Value != "0")
            {

                objtour.Action = "UV";
                objtour.intUserId = Convert.ToInt32(hdnCID.Value);

            }
            else
            {
                objtour.Action = "UV";
            }

            objtour.UserId = Convert.ToInt32(hdnCID.Value);
            objtour.vchUserName = txtPackageNm.Text;
            objtour.Mobile = txtMobile.Text;
            objtour.EmailId = txtEmail.Text;
            objtour.Addresss = txtContactDtls.Text;

            objtour.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                strRetval = proxy.ManageVisitor(objtour);
            }

            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
           
            if (hdnId.Value == "0")
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ManageVisitor.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVisitor.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            //else
            //{
            //    string[] outValues = strRetval.Split(';');

            //    outValues = null;
            //}

             }


            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }

        

        }

        catch(Exception ex)
        {
            objtour = null; strRetval = null;
            throw new Exception(ex.Message);
            
        }
        finally { objtour = null; }
    }
}