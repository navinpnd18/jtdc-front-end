#region Page Info
//**********************************************************************************************
// File Name             : BidderLogin.aspx.cs
// Description           : Bidders login with valid credentials 
// Created by            : Bindeswari Sahoo
// Created on            : 16-Mar-2016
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
using System.Security.Cryptography;
using System.Text;
using TenderProcess;
public partial class BidderLogin : System.Web.UI.Page
{

   
    #region Member Variables
    MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
    Byte[] hashedBytes;
    UTF8Encoding encoder = new UTF8Encoding();
    string strPwd = "";
    string strUserId, strUserName, strDeptName, strSubDept, strFullName, strEmail, strDept, strLocation, adminstatus, strUserImage, strImage;
    int LocationID, LevelID, LogFlag, DesignationId;
    string pwdString, strLclSalt, strLclPwd1, accl, isAdmin, isRAAllowed, strType;
    public DateTime dtmValid, dtmLock;
    public int Alert, DayDiff, Attempt, positionId, parentId;
    public static int intCounter = 1;
    string redirUrl = string.Empty;
    Bidders objBidder = null;
    List<Bidders> objList = null;
    #endregion

    protected void Page_Init(object sender, EventArgs e)
    {
        //initialize our base class (System.Web,UI.Page)

        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
        Response.Cache.SetNoStore();

        Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
        Response.Expires = -1500;
        Response.CacheControl = "no-cache";
        Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //check to see if the Session is null (doesnt exist)
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        btnLogin.Attributes.Add("onclick", "return validation();");
        if (!Page.IsPostBack) //check if the webpage is loaded for the first time.
        {
        }
    }
    /// <summary>
    /// Button Click event
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        this.hidmsg.Value = ""; 
        strLclSalt = Request.Form["hidSlt"];
        if ((hdnPassword.Value != ""))
        {
            objBidder = new Bidders();
            objList = new List<Bidders>();
            objBidder.Action = "V";
            objBidder.UserId = txtUserID.Text.Trim();
            objBidder.Password = txtPassword.Text.Trim();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.BiddersLogin(objBidder);
            }
            if (objList.Count > 0)
            {
                strLclPwd1 = objList[0].Password;
                hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(strLclPwd1 + strLclSalt));
                pwdString = BitConverter.ToString(hashedBytes);
                pwdString = pwdString.Replace("-", null);

                if (hdnPassword.Value.ToUpper().Trim() == pwdString.ToUpper().Trim())
                {
                    Session["UserId"] = objList[0].BidderId.ToString();
                    Session["fullname"] = objList[0].CompanyName.ToString();
                    Session["username"] = objList[0].UserId.ToString();
                    Response.Redirect("TesnderStatus.aspx");
                }
                else
                {
                    lblMessage.Text = "Invalid Credential";
                    MsgPopup.Show();
                    Response.Redirect("TesnderStatus.aspx");
                }

            }
            
        }
    }
}