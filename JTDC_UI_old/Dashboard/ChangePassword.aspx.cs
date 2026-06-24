using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Security.Cryptography;
using AdminBALRef;
using Admin.CommonFunction;
using System.Text;


    public partial class ChangePassword : System.Web.UI.Page
    {
        #region "Declaration"
        string pwdString, strLclSalt, strLclPwd1;
        string strOutMsg = "";
        AdminAppServiceClient objBAL = new AdminAppServiceClient();
        MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
        Byte[] hashedBytes;
        UTF8Encoding encoder = new UTF8Encoding();
        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
        {
            txtOldPsw.Attributes.Add("autocomplete", "off");
            txtNewPsw.Attributes.Add("autocomplete", "off");
            txtRetypPsw.Attributes.Add("autocomplete", "off");

            string strSessionVal = Session["UserId"] as string;
            if (string.IsNullOrEmpty(strSessionVal))
            {
                Session.Abandon();
                Response.Redirect("Login.aspx");
            }
            btnSubmit.Attributes.Add("onclick", "return validation()");
            if (!Page.IsPostBack)
            {
                lblUsrName.Text = Session["fullname"].ToString();
            }
        }
        #endregion
        #region "Generate HashCode"
        private string GenerateHash(string SourceText)
        {
            UTF8Encoding Ue = new UTF8Encoding();
            string pwdString = null;
            MD5CryptoServiceProvider Md5 = new MD5CryptoServiceProvider();
            byte[] ByteHash = Md5.ComputeHash(Ue.GetBytes(SourceText));
            pwdString = BitConverter.ToString(ByteHash);
            pwdString = pwdString.Replace("-", null);
            return pwdString;
        }
        #endregion
        #region "Submit Button Click Event"
        string userid = "";
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string oldPsw = null;
            string newPsw = null;
             userid = Session["userid"].ToString();
            oldPsw = GenerateHash(txtOldPsw.Text);
            IList<AdminApp_UI.AdminBALRef.Login> objloginlist = new List<AdminApp_UI.AdminBALRef.Login>();
            objloginlist = objBAL.LoginUser("V", Session["username"].ToString(), "", 0, "");
            if (objloginlist.Count > 0)
            {
                foreach (AdminApp_UI.AdminBALRef.Login objlist in objloginlist)
                {
                    strLclSalt = hidSlt.Value;//Request.Form["hidSlt"];
                    strLclPwd1 = objlist.Password;
                    hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(strLclPwd1 + strLclSalt));
                    pwdString = BitConverter.ToString(hashedBytes);
                    pwdString = pwdString.Replace("-", null);
                }
                if (this.txtOldPsw.Text.ToUpper().Trim() == pwdString.ToUpper().Trim())
                {
                    newPsw = GenerateHash(txtNewPsw.Text);
                    strOutMsg = objBAL.ChangePasswordDtl(strLclPwd1, newPsw, userid);
                }
                else
                {
                    strOutMsg = "Current Password is not the correct one.";
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strOutMsg + "');", true);
                    txtOldPsw.Focus();
                }
            }
            else
            {
                strOutMsg = "Current Password is not the correct one.";
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strOutMsg + "');", true);
                txtOldPsw.Focus();
            }

            try
            {
                if (strOutMsg == "2")
                {
                    strOutMsg = "Password Changed Successfully";
                    Session.Clear();
                    Session.Abandon();
                   // Delete_Cookie();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strOutMsg + "');window.location.href='../Logout.aspx';", true);
                }


            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');document.location.href='ChangePassword.aspx';</script>");
            }
            finally
            {
            }
        }
        #endregion
        #region "Reset Button Click Event"
        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("dashboard.aspx");
        }
        #endregion

        //protected void Delete_Cookie()
        //{

        //    HttpCookie aCookie;
        //    string cookieName;
        //    int limit = Request.Cookies.Count;
        //    for (int i = 0; i < limit; i++)
        //    {
        //        cookieName = Request.Cookies[i].Name;
        //        aCookie = new HttpCookie(cookieName);
        //        aCookie.Expires = DateTime.Now.AddDays(-1);
        //        Response.Cookies.Add(aCookie);
        //    }
        //}
    }
