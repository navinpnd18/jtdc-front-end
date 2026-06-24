using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;


    public partial class LogOut : System.Web.UI.Page
    {


        protected void Page_Init(object sender, EventArgs e)
        {
            //initialize our base class (System.Web,UI.Page)
            AddRedirCookie();
            string redirectUrl = FormsAuthentication.LoginUrl;
            Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
            Response.Cookies.Add(new HttpCookie("authCookie", ""));
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();

            Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
            Response.Expires = -1500;
            Response.CacheControl = "no-cache";
            Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Session.Abandon();
            Delete_Cookie();
            FormsAuthentication.SignOut();
            Response.Redirect(redirectUrl);
        }

        private void AddRedirCookie()
        {

            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, "Test", DateTime.Now, DateTime.Now.AddSeconds(5), false, "");
            string encryptedText = FormsAuthentication.Encrypt(ticket);
            Response.Cookies.Add(new HttpCookie("__LOGINCOOKIE__", encryptedText));
        }
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Delete_Cookie()
        {

            HttpCookie aCookie;
            string cookieName;
            int limit = Request.Cookies.Count;
            for (int i = 0; i < limit; i++)
            {
                cookieName = Request.Cookies[i].Name;
                aCookie = new HttpCookie(cookieName);
                aCookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(aCookie);
            }
        }
    }
