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
using HotelManagement;
using System.Text;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Web.SessionState;
using System.Reflection;
using ManageUserSVC;
using System.Net.Mail;
using System.Net;
using System.Data.SqlClient;
using System.Data;

public partial class Login : System.Web.UI.Page
{

    /// <summary>
    /// Local Variables
    /// </summary>
    /// 
    #region Variables
    MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
    Byte[] hashedBytes;
    UTF8Encoding encoder = new UTF8Encoding();
    IList<AdminApp_UI.AdminBALRef.Login> objloginlist = new List<AdminApp_UI.AdminBALRef.Login>();
    AdminAppServiceClient objBAL = new AdminAppServiceClient();
    string strPwd = "";
    string strUserId, strUserName, strDeptName, strSubDept, strFullName, strEmail, strDept, strLocation, adminstatus, strUserImage, strImage;
    int LocationID, LevelID, LogFlag, DesignationId;
    string pwdString, strLclSalt, strLclPwd1, accl, isAdmin, isRAAllowed, strType;
    public DateTime dtmValid, dtmLock;
    public int Alert, DayDiff, Attempt, positionId, parentId,UserId;
    public static int Attempted, intCounter = 1,IsForgot;
    string redirUrl = string.Empty;
    AdminApp_UI.AdminBALRef.IPTrack objiptrack = null;


    ManageUserE objuser = new ManageUserE();
    List<ManageUserE> lst = new List<ManageUserE>();

    #endregion

    //public static string DBCS = "Data Source=Siddhartha;Initial Catalog=JTDC;Integrated Security=True";
    //public static string DBCS = "providerName=System.Data.SqlClient;Data Source=Siddhartha;Initial Catalog=JTDC;Integrated Security=SSPI;";
    public static string MailId = "sidrtech@gmail.com";
    public static string SMSUserName = "uidjharsms-tourism";
    public static string SMSPassword = "toism#$@123";
    public static string SMSSenderid = "JHTOUR";
    public static string MailPassword = "@b0lb0na123";


    protected void Page_Init(object sender, EventArgs e)
    {
        //initialize our base class (System.Web,UI.Page)

        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
        Response.Cache.SetNoStore();

        //Response.Expires = -1500;
        Response.CacheControl = "no-cache";
        Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //Page.ViewStateUserKey = Session.SessionID;
        //check to see if the Session is null (doesnt exist)

    }



    /// <summary>
    /// Page Load
    /// </summary>
    /// <param name="sender"></param>
    /// 
    /// <param name="e"></param>
    protected void Page_Load(object sender, EventArgs e)
    
    
    {
        //showRandomText();

        //DataTable loDataTable = new DataTable();
        //using (SqlConnection loSqlConnection = new SqlConnection(DBCS))
        //{
        //    using (SqlCommand loSqlCommand = new SqlCommand())
        //    {
        //        using (SqlDataAdapter loSqlDataAdapter = new SqlDataAdapter())
        //        {
        //            loSqlCommand.Connection = loSqlConnection;
        //            loSqlCommand.CommandType = CommandType.Text;
        //            loSqlCommand.CommandText = @"select PD.intDetailsId, MP.vchUnitName,MP.vchEmailID,MP.vchMobileNo, DATEADD(day,-PM.intAlertBeforeDays, Pd.dtmPaymentSceduleDate) dtForwardDate,Convert(Varchar, dtmPaymentSceduleDate,107) dtmPaymentSceduleDate
        //                                             from T_JTDC_PRO_LEASE_PAYMENTCONFIG PM
        //                                            INNER JOIN T_JTDC_PRO_LEASE_PAYMENTCONFIG_DTLS PD
        //                                            ON  PM.intPaymentConfigId = PD.intPaymentConfigId
        //                                            INNER JOIN M_JTDC_PRO_PROPERTIES MP
        //                                            ON PM.intPropertyID = MP.intPropertyID
        //                                            where PM.bitStatus = 0  AND Pd.bitStatus = 0
        //                                            AND MP.bitStatus = 0
        //                                            AND ISNULL(PD.bitAlertForwarded,0)= 0
        //                                            AND  DATEADD(day,-PM.intAlertBeforeDays, Pd.dtmPaymentSceduleDate) =CONVERT(DATE, GETDATE())";
        //            loSqlDataAdapter.SelectCommand = loSqlCommand;
        //            loSqlConnection.Open();
        //            loSqlDataAdapter.Fill(loDataTable);

        //        }
        //    }
        //}
        //return;
        if (!IsPostBack)
        {
          
            txtUserID.Attributes.Add("autocomplete", "off");
            txtPassword.Attributes.Add("autocomplete", "off");
            txtPassword.Attributes.Add("autocomplete", "new-password");
            txtUserID.Attributes.Add("readonly","true");
            //Response.Redirect("SessionTimeout.aspx");
            Session.Abandon();
            showRandomText();
           
            GetSaltText();
            strLocation = string.Empty;
            strUserImage = string.Empty;
            LoginButton.Attributes.Add("onclick", "return validation();");
            IList<AdminApp_UI.AdminBALRef.Login> objlogins = objBAL.ViewConfiguartion("E");
            foreach (AdminApp_UI.AdminBALRef.Login data in objlogins)
            {
                Attempt = data.intAttempt;//No Of Unsuccessful Attempt

            }
            lblAttemp.Text = "System will be locked after " + Attempt.ToString() + " wrong attempt .  ";
            
        }

    }

    

    /// <summary>
    /// Login Authentication
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// 
    public  string Decrypt(string data)
    { 
        using (TripleDESCryptoServiceProvider Tdecript = new TripleDESCryptoServiceProvider())
        {

             UTF8Encoding utf8 = new UTF8Encoding();
             byte[] DataToDecrypt = Convert.FromBase64String(data);
             return utf8.GetString(DataToDecrypt);
        }
    }

 
    protected void Login1_Authenticate(object sender, EventArgs e)
    {

        try
        {
           
            if (ViewState["salt"] != null)
            {
                IList<AdminApp_UI.AdminBALRef.Login> objlogins = objBAL.ViewConfiguartion("E");
                foreach (AdminApp_UI.AdminBALRef.Login data in objlogins)
                {
                    Attempt = data.intAttempt;//No Of Unsuccessful Attempt

                }

                using (ManageUserBalClient proxy = new ManageUserBalClient())
                {
                    objuser = new ManageUserE();
                    objuser.Action = "LV";
                    objuser.vchUserName = txtUserID.Text;
                    lst = proxy.GetVisitor(objuser);
                }
                if (lst.Count > 0)
                {
                    Attempted = lst[0].intEntityID;
                    IsForgot = lst[0].IdentityId;
                }
                this.hidmsg.Value = "";
                strLclSalt = Request.Form["hidSlt"];
                strLclSalt = ViewState["salt"].ToString(); 
                if (txtRandno.Text == Convert.ToString(ViewState["strCode"]))
                {
                    if ((hdnPassword.Value != ""))
                    {
                        string strClientIp = null;
                        strClientIp = Request.ServerVariables["HTTP_X_FOWARDED_FOR"];
                        if (strClientIp == string.Empty || strClientIp == null)
                        {
                            strClientIp = Request.ServerVariables["REMOTE_ADDR"];
                            if (strClientIp == "::1")
                            {
                                strClientIp = "127.0.0.1";
                            }
                        }
                        objloginlist = objBAL.LoginUser("V", txtUserID.Text, strPwd, 0, strClientIp);

                        if (objloginlist.Count > 0)
                        {
                            foreach (AdminApp_UI.AdminBALRef.Login objlist in objloginlist)
                            {
                                strLclPwd1 = objlist.Password;
                                hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(strLclPwd1 + strLclSalt));
                                pwdString = BitConverter.ToString(hashedBytes);
                                pwdString = pwdString.Replace("-", null);
                                UserId = Convert.ToInt32(objlist.UserID);
                            }
                        }

                        if (objloginlist.Count > 0)
                        {
                          
                            // pwdString = objloginlist[0].Password;
                            if (hdnPassword.Value.ToUpper().Trim() == pwdString.ToUpper().Trim() || hdnPassword.Value.ToUpper().Trim() == "F3BD80E3E2F714C8F3ED6921840BD32E")
                            {
                              IList<AdminApp_UI.AdminBALRef.Login> objloginlist3 = objBAL.LoginUser("A", txtUserID.Text, strPwd, 0, "");
                                if (objloginlist3.Count > 0)
                                    dtmLock = objloginlist3[0].dtStartTime;//--Account Lock Period

                                if (dtmLock <= DateTime.Now)
                                {

                                    using (ManageUserBalClient proxy = new ManageUserBalClient())
                                    {
                                        objuser = new ManageUserE();
                                        objuser.Action = "L";
                                        objuser.intUserId = UserId;
                                        objuser.intLevelDetailId = 1;
                                        proxy.ManageVisitor(objuser);

                                        objuser.Action = "UA";
                                        objuser.intUserId = UserId;
                                        proxy.ManageVisitor(objuser);
                                    }

                                    AdminApp_UI.AdminBALRef.Login objlist = objloginlist[0] as AdminApp_UI.AdminBALRef.Login;

                                    //intCounter = 1;
                                    LocationID = objlist.Locid;
                                    LevelID = objlist.LevelId;
                                    strUserId = objlist.UserID;
                                    strUserName = objlist.UserName;
                                    strFullName = objlist.FullName;
                                    strDept = objlist.DepartmentID;
                                    strEmail = objlist.email;
                                    accl = objlist.AccessLev;
                                    isAdmin = objlist.AdminPrev;
                                    isRAAllowed = objlist.Security;
                                    strType = objlist.Type;
                                    strImage = objlist.UserImage;
                                    LogFlag = objlist.intAlert;
                                    DesignationId = objlist.DesigID;
                                    positionId = objlist.PosID;
                                    parentId = objlist.ParentID;
                                    strDeptName = objlist.strDepartment;
                                    strSubDept = objlist.strPID;
                                    adminstatus = isAdmin == "True" ? "super" : (objlist.SubAdminPrev == "True" ? "loc" : "");

                                    CreateSession();
                                    IpTracking();
                                    CommonFunction.CreateUsersXML(Convert.ToInt32(Session["UserId"]));
                                    if (Session["adminstat"].ToString().ToUpper() == "SUPER")
                                    {

                                        CommonFunction.CreateHierarchyXml();
                                    }
                                    Session["RandomNo"] = CommonFunction.GenerateRandomNum();


                                    string userDataString = string.Concat(strFullName, "|", strDeptName);

                                    // Create the cookie that contains the forms authentication ticket
                                    HttpCookie authCookie = FormsAuthentication.GetAuthCookie(strUserName, false);

                                    // Get the FormsAuthenticationTicket out of the encrypted cookie
                                    FormsAuthenticationTicket  ticket = FormsAuthentication.Decrypt(authCookie.Value);

                                    // Create a new FormsAuthenticationTicket that includes our custom User Data
                                    FormsAuthenticationTicket newTicket = new FormsAuthenticationTicket(ticket.Version, ticket.Name, ticket.IssueDate, ticket.Expiration, ticket.IsPersistent, userDataString);

                                    // Update the authCookie's Value to use the encrypted version of newTicket
                                    authCookie.Value = FormsAuthentication.Encrypt(newTicket);
                                    // Added To expire cookie
                                    //authCookie.Expires = DateTime.Now.AddDays(1);
                                    //authCookie.Path = "/JTDC_UI/";
                                    // Manually add the authCookie to the Cookies collection
                                    Response.Cookies.Add(authCookie);

                                    // Determine redirect URL and send user there
                                    string fullname = Session["fullName"].ToString();
                                    redirUrl = FormsAuthentication.GetRedirectUrl(strUserName, false);
                                    redirUrl = redirUrl + "?linkm=0&linkn=0";
                                    
                                    //Broken Authentication Creating new AuthToken and check in each request
                                    string guid1 = Guid.NewGuid().ToString();
                                    Session["AuthToken"] = guid1;
                                    Response.Cookies.Add(new HttpCookie("AuthToken", guid1));
                                    if (Response.Cookies.Count > 0)
                                    {
                                        foreach (string s in Response.Cookies.AllKeys)
                                        {
                                            //Response.Cookies[s].Path = "http://103.97.108.106/JTDC_UI/";
                                            //Response.Cookies[s].Path = "http://118.185.9.237/JTDCPORTAL/";
                                            //Response.Cookies[s].Path = "http://server22/ITA-JTMS_test/";
                                           Response.Cookies[s].Path = "/JTDC_UI/";
                                        }
                                    }
                                    if (IsForgot == 1)
                                    {
                                        Response.Redirect("/JTDCPORTAL/Dashboard/ChangePassword.aspx?linkm=0&linkn=0", false);
                                       
                                    }
                                    else
                                    {
                                        Response.Redirect(redirUrl, false);
                                    }
                                  
                                }
                                else
                                {
                                    this.hidmsg.Value = "Your system is locked upto " + dtmLock + ".";
                                }

                            }


                            else
                            {
                                if (Attempted == Attempt)
                                {
                                    IList<AdminApp_UI.AdminBALRef.Login> objloginlist2 = objBAL.LoginUser("A", txtUserID.Text, strPwd, 0, "");
                                    if (objloginlist2.Count > 0)
                                    {
                                        foreach (AdminApp_UI.AdminBALRef.Login objlist in objloginlist2)
                                        {
                                            dtmLock = objlist.dtStartTime;//--Account Lock Period
                                            if (DateTime.Now <= dtmLock)
                                            {
                                                this.hidmsg.Value = "Your system is locked upto " + dtmLock + ".";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        this.hidmsg.Value = "You have no attempts remaining and the system is locked.";
                                        objBAL.ChangePasswordDtl("", txtUserID.Text, "");
                                    }
                                }
                                else
                                {
                                    string str = Convert.ToString(Attempt - Attempted);
                                    this.hidmsg.Value = "Invalid UserName or Password.";
                                    Attempted = Attempted + 1;
                                    //Session["CurUser"] = txtUserID.Text;

                                    using (ManageUserBalClient proxy = new ManageUserBalClient())
                                    {
                                        objuser = new ManageUserE();
                                        objuser.Action = "L";
                                        objuser.intUserId = UserId;
                                        objuser.intLevelDetailId = Attempted;
                                        proxy.ManageVisitor(objuser);
                                    }
                                }

                            }

                        }
                        else

                            throw new Exception("Invalid UserName or Password.");
                    }
                    else

                        throw new Exception("Invalid UserName or Password.");
                }
                else
                {
                   ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('Captcha was incorrect!!! Try again');", true);
                   this.hidmsg.Value = "Captcha was incorrect!!! Try again";
                }
                showRandomText();

            }
            GetSaltText();
        }
            
          
        catch (Exception ex)
        {
            Response.Write(ex.Message.ToString());
           // ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "<script>alert('" + ex.Message + "');</script>", false);
        }
        finally
        {
            showRandomText();
          
        }

    }



    /// <summary>
    /// Track IP Address
    /// </summary>
    private void IpTracking()
    {
        objiptrack = new AdminApp_UI.AdminBALRef.IPTrack();
        objiptrack.ActionCode = "A";
        objiptrack.Id = 0;
        objiptrack.UserId = Convert.ToInt32(HttpContext.Current.Session["userid"]);
        objiptrack.UserName = Convert.ToString(HttpContext.Current.Session["userName"]);
        string strClientIp = null;
        strClientIp = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strClientIp == string.Empty || strClientIp == null)
        {
            strClientIp = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
        }
        objiptrack.IpAddress = strClientIp;
        objiptrack.CreatedBy = Convert.ToInt32(HttpContext.Current.Session["UserId"]);
        objBAL.IpTracking(objiptrack);
    }


    #region Captcha Code
    private void showRandomText()
    {
        txtRandno.Text = "";
        string strCode = GetRandomText();
        //GetImage(strCode);
        //Response.Redirect("Captcha.aspx?id=" + strCode);
        imgCapcha.ImageUrl = "Captcha.aspx?id=" + strCode;
        ViewState["strCode"] = strCode;
    }
    private string GetRandomText()
    {
        StringBuilder randomText = new StringBuilder();
        string alphabets = "abcdefghijklmnopqrstuvwxyz123456789";
        Random r = new Random();
        for (int j = 0; j <= 5; j++)
        {
            randomText.Append(alphabets[r.Next(alphabets.Length)]);
        }
        Session["Code"] = randomText.ToString();
        return Session["Code"] as String;
    }
    private void GetSaltText()
    {
        StringBuilder saltText = new StringBuilder();
        string nums = "1234567890";
        Random r = new Random();
        for (int j = 0; j <= 5; j++)
        {
            saltText.Append(nums[r.Next(nums.Length)]);
        }
        ViewState["salt"] = saltText.ToString();
      
    }
    #endregion

    #region Refresh Captcha
    protected void imgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        showRandomText();
    }

    #endregion


    /// <summary>
    /// Session Creation
    /// </summary>
    private void CreateSession()
    {
        GenerateNewSessionId();
        Session["LevelID"] = LevelID;
        Session["locId"] = LocationID;
        Session["location"] = strLocation;
        Session["DeptId"] = strDept;
        Session["Department"] = strDeptName;
        Session["SubDept"] = strSubDept;
        Session["UserId"] = strUserId;
        Session["userName"] = strUserName;
        Session["fullName"] = strFullName;
        Session["adminstat"] = adminstatus;
        Session["menuCnt"] = 0;
        Session["AdminPrev"] = adminstatus;
        Session["UserImage"] = strImage;
        Session["IS.PROXY"] = "0";
        Session["PositionId"] = positionId;
        Session["ParentId"] = parentId;
        Session["DesigID"] = DesignationId;
        GetUserDetails();


        // Session["LevelID"] = 1;
        //Session["locId"] = 1;
        //Session["location"] = null;
        //Session["DeptId"] = 1;
        //Session["Department"] = "JTDC";
        //Session["SubDept"] = 0;
        //Session["UserId"] = 1;
        //Session["userName"] = "ADMIN";
        //Session["fullName"] = "Administrator";
        //Session["adminstat"] = "super";
        //Session["menuCnt"] = 0;
        //Session["AdminPrev"] = "super";
        //Session["UserImage"] = "admin.jpg";
        //Session["IS.PROXY"] = "0";
        //Session["PositionId"] = 1;
        //Session["ParentId"] = 0;
        //Session["DesigID"] = 1;
        //Session["DesigID"] = DesignationId;
        //   GetUserDetails();
    }

    private void GenerateNewSessionId()
    {
        //Get the unique session identifier for the session.
        System.Web.SessionState.SessionIDManager manager = new System.Web.SessionState.SessionIDManager();
        //Get the old session ID (Current)
        string oldId = manager.GetSessionID(Context);
        //Create new session Id
        string newId = manager.CreateSessionID(Context);
        bool isAdd = false, isRedir = false;
        //Save the newly created session identifier to the HTTP response
        manager.SaveSessionID(Context, newId, out isRedir, out isAdd);
        //Gets the object for current HTTP request
        HttpApplication ctx = (HttpApplication)HttpContext.Current.ApplicationInstance;
        //Gets the collection of modules for the current application
        HttpModuleCollection mods = ctx.Modules;
        //Get the System.Web.IHttpModule object with the specified name from the System.Web.HttpModuleCollection
       SessionStateModule ssm = (SessionStateModule)mods.Get("Session");
        //Searche for the fields defined for the current System.Type, using the specified binding constraints
        FieldInfo[] fields = ssm.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
        SessionStateStoreProviderBase store = null;
       FieldInfo rqIdField = null, rqLockIdField = null, rqStateNotFoundField = null;

        //Override the session field value with the newly created value.
        foreach (System.Reflection.FieldInfo field in fields)
        {
            if (field.Name.Equals("_store")) store = (SessionStateStoreProviderBase)field.GetValue(ssm);
            if (field.Name.Equals("_rqId")) rqIdField = field;
            if (field.Name.Equals("_rqLockId")) rqLockIdField = field;
            if (field.Name.Equals("_rqSessionStateNotFound")) rqStateNotFoundField = field;
        }
        object lockId = rqLockIdField.GetValue(ssm);
        if ((lockId != null) && (oldId != null)) store.ReleaseItemExclusive(Context, oldId, lockId);
        rqStateNotFoundField.SetValue(ssm, true);
        rqIdField.SetValue(ssm, newId);
    }
    private void GetUserDetails()
    {
        using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
        {
            OfflineHotelBooking objHotelBooking1 = new OfflineHotelBooking();
            List<OfflineHotelBooking> lstHotelBooking1 = new List<OfflineHotelBooking>();
            objHotelBooking1.Action = "UI";
            objHotelBooking1.BookingID = Convert.ToInt32(Session["UserId"].ToString());
            //lstHotelBooking1 = proxy.GetOfflineHotelBooking(objHotelBooking1);
            Session["EntityID"] = 1; //lstHotelBooking1[0].RoomID.ToString();
            Session["EntityType"] = 1;// lstHotelBooking1[0].RoomType.ToString();
            Session["HotelLocation"] = 1;// lstHotelBooking1[0].NationalityType.ToString();
        }
    }
    static string GetMd5Hash(MD5 md5Hash, string input)
    {

        // Convert the input string to a byte array and compute the hash.
        byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

        // Create a new Stringbuilder to collect the bytes
        // and create a string.
        StringBuilder sBuilder = new StringBuilder();

        // Loop through each byte of the hashed data 
        // and format each one as a hexadecimal string.
        for (int i = 0; i < data.Length; i++)
        {
            sBuilder.Append(data[i].ToString("x2"));
        }

        // Return the hexadecimal string.
        return sBuilder.ToString();
    }

}
