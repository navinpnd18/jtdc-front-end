#region Page Info
//**********************************************************************************************
// File Name             : ChangePassword.aspx.cs
// Description           : Bidders change their password
// Created by            : Bindeswari Sahoo
// Created on            : 04-Apr-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_BIDDERS_LOGIN
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AdminApp_UI.AdminBALRef;
using System.Security.Cryptography;
using System.Text;
using TenderProcess;

public partial class WebPortal_Tender_ChangePassword : System.Web.UI.Page
{
    #region Member Variables
    // Variable Declaration
    string pwdString, strLclSalt, strLclPwd1;
    string strOutMsg = "";
    AdminAppServiceClient objBAL = new AdminAppServiceClient();
    MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
    Byte[] hashedBytes;
    UTF8Encoding encoder = new UTF8Encoding();
    private Bidders objBidder;
    List<Bidders> objloginlist = null;
    #endregion

    #region page Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        // Client script validation
        btnSubmit.Attributes.Add("onclick", "return validation()");
        if (!Page.IsPostBack)
        {
            // display logged user name.
            lblUserName.Text = Session["username"].ToString();
        }
    }
    #endregion

    #region Member Function
    private string GenerateHash(string SourceText)
    {
        // generate Md5 password.
        UTF8Encoding Ue = new UTF8Encoding();
        string pwdString = null;
        MD5CryptoServiceProvider Md5 = new MD5CryptoServiceProvider();
        byte[] ByteHash = Md5.ComputeHash(Ue.GetBytes(SourceText));
        pwdString = BitConverter.ToString(ByteHash);
        pwdString = pwdString.Replace("-", null);
        return pwdString;
    }
    #endregion

    #region Button Click Event
    protected void btnSubmit_Click1(object sender, EventArgs e)
    {
        try
        {
            string oldPsw = null;
            string newPsw = null;
            string userid = Session["username"].ToString();
            oldPsw = GenerateHash(txtOldPsw.Text);
            objBidder = new Bidders();
            objBidder.Action = "V";
            objBidder.UserId = userid;
            objloginlist = new List<Bidders>();
            // Check for valid old password
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objloginlist = proxy.BiddersLogin(objBidder); //objBAL.LoginUser("V", Session["username"].ToString(), "", 0, "");
            }
            if (objloginlist.Count > 0)
            {
                strLclSalt = Request.Form["hidSlt"];
                strLclPwd1 = objloginlist[0].Password;
                hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(strLclPwd1 + strLclSalt));
                pwdString = BitConverter.ToString(hashedBytes);
                pwdString = pwdString.Replace("-", null);

                if (this.txtOldPsw.Text.ToUpper().Trim() == pwdString.ToUpper().Trim())
                {
                    newPsw = GenerateHash(txtNewPsw.Text);
                    objBidder = new Bidders();
                    objBidder.Action = "C";
                    objBidder.UserId = userid;
                    objBidder.Password = newPsw;
                    // Change password here.
                    using (TenderBLClient proxy = new TenderBLClient())
                    {
                        strOutMsg = proxy.ManageBidderLogin(objBidder);
                    }
                }
                else
                {
                    //old password validation
                    strOutMsg = "Old password is not the correct one.";
                    Response.Write("<script>alert('" + strOutMsg + "');document.location.href='ChangePassword.aspx'</script>");
                    return;
                }
            }
            else
            {
                //old password validation
                strOutMsg = "Old password is not the correct one.";
                Response.Write("<script>alert('" + strOutMsg + "');document.location.href='ChangePassword.aspx'</script>");
                return;
            }


            if (strOutMsg == "723")
            {
                // password changed message.
                strOutMsg = "Password Changed Successfully";
                Response.Write("<script>alert('" + strOutMsg + "');document.location.href='BidderLogin.aspx';</script>");
            }


        }
        catch (Exception ex)
        {
            // throw exception.
            Response.Write("<script>alert('" + ex.Message + "');document.location.href='ChangePassword.aspx';</script>");

        }
        finally
        {
            objBidder = null;
            objloginlist = null;
        }

    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect("BidderLogin.aspx");
    }
    #endregion
}