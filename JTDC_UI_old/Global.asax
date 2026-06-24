<%@ Application Language="C#" %>

<script runat="server">

    void Application_Start(object sender, EventArgs e) 
    {
        // Code that runs on application startup

       
        
    }
    
    void Application_End(object sender, EventArgs e) 
    {
        //  Code that runs on application shutdown

    }
        
    

    void Session_Start(object sender, EventArgs e) 
    {
        // Code that runs when a new session is started

        // secure the ASP.NET Session ID only if using SSL
        // if you don't check for the issecureconnection, it will not work.
        ////Added by Subhashree Chinaray

        // May write in Page _Init event handler or Application_BeginRequest handler of global.asax
        string pstr = "no-store,no-cache,must-revalidate";
        Response.AddHeader("pragma", "no-cache");
        Response.AddHeader("cache-control", pstr);
        Response.Cache.SetAllowResponseInBrowserHistory(false);
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetExpires(DateTime.Now);
        Response.Cache.SetNoStore();
        Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        
        if (Request.IsSecureConnection == true)
        {
            if (Response.Cookies.Count > 0)
            {
                foreach (string s in Response.Cookies.AllKeys)
                {
                    if (s == FormsAuthentication.FormsCookieName || s.ToLower() == "asp.net_sessionid")
                    {
                        Response.Cookies[s].Secure = true;
                        Response.Cookies[s].HttpOnly = true;
                        Response.Cookies[s].Path = "http://103.97.108.106/JTDC_UI/";
                       // Response.Cookies[s].Path = "http://server22/ITA-JTMS_test/";
                       // Response.Cookies[s].Path = "/JTDC_UI/";
                        Response.Cookies[s].Expires = DateTime.Now.AddDays(1);
                    }
                }
            } 
        }
        //if (Response.Cookies.Count > 0)
        //{
        //    foreach (string s in Response.Cookies.AllKeys)
        //    {
        //        if (s == "ASP.NET_SessionId")
        //        {
        //            Response.Cookies[s].Path = "/JTDC_UI/";
        //            Response.Cookies[s].Value = "";
                    
        //        }

        //    }
        //}
        
    }

    void Session_End(object sender, EventArgs e) 
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }
    void Application_BeginRequest(object sender, EventArgs e)
    {
       // HttpContext.Current.Response.AddHeader("Access-Control-Allow-Origin", "http://118.185.9.237/JTDCPORTAL/");
        HttpContext.Current.Response.AddHeader("Access-Control-Allow-Origin", "*");
        HttpContext.Current.Response.AddHeader("X-Frame-Options", "*");
        if (HttpContext.Current.Request.HttpMethod == "OPTIONS")
        {
            //These headers are handling the "pre-flight" OPTIONS call sent by the browser
            HttpContext.Current.Response.AddHeader("Access-Control-Allow-Methods", "GET, POST");
            HttpContext.Current.Response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Accept");
            HttpContext.Current.Response.AddHeader("Access-Control-Max-Age", "1728000");
            HttpContext.Current.Response.End();
        }
        
    }
    
    protected void Application_PreSendRequestHeaders()
    {

        //Response.Headers.Remove("Server");

        Response.Headers.Set("Server", "*****************");

        //Response.Headers.Set("Access-Control-Allow-Origin", "localhost");

        Response.Headers.Remove("X-AspNet-Version"); //alternative to above solution

        Response.Headers.Remove("X-AspNetMvc-Version"); //alternative to above solution

        
    }
    protected void Application_Error(object sender, EventArgs e)
    {
        Exception ex = HttpContext.Current.Server.GetLastError();
        if (ex.Message == "URL_TMPR")
        {
            //HttpContext.Current.Server.ClearError();
            HttpContext.Current.Response.Redirect("~/SessionTimeout.aspx");
        }
        
         if (ex is HttpException && ex.InnerException is ViewStateException)
        {
          //Response.Redirect(Request.Url.AbsoluteUri);
          return;
        }
    }
    protected void Application_AuthenticateRequest(Object sender, EventArgs e)
        {
            // I take the url referer host. (manipulating the query string this value is null or your local address)
            string strRefererHost = Request.UrlReferrer == null ? string.Empty : Request.UrlReferrer.Host;

            // This is the host name the application 
            string strUrlHost = Request.Url.Host;

            // I read the query string parameters
            string strQSPars = Request.Url.Query ?? string.Empty;

            // If the referer is not the application host (... someone manipulated the qs)...  
            // and    there is a query string parameter (be sure of this otherwise nobody can access the default page of your site
            // because this page has always a local referer...)
            //System.IO.File.WriteAllText(Server.MapPath("~/UserXml/log.txt"), "strRefererHost=" + strRefererHost + ",strUrlHost=" + strUrlHost + ",strQSPars=" + strQSPars);
            if (strRefererHost != strUrlHost && strQSPars != string.Empty)
            {
                //System.IO.File.WriteAllText(Server.MapPath("~/UserXml/logg.txt"), "strRefererHost=" + strRefererHost + ",strUrlHost=" + strUrlHost + ",strQSPars=" + strQSPars);

                //Response.Redirect("~/Login.aspx");
            }
            // your error page
    }
   

</script>
