using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using ManageUserSVC;
using System.Security.Cryptography;
using AdminBALRef;
using System.Text;
using esms_client;
using MailEngine;
using System.Configuration;


    public partial class LoginCredentialSend : System.Web.UI.Page
	{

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
        public int Alert, DayDiff, Attempt, positionId, parentId;
        public static int intCounter = 1;
        string redirUrl = string.Empty;
        AdminApp_UI.AdminBALRef.IPTrack objiptrack = null;
        string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
        bool mailFlag = true;
        bool smsFlag = true;
        #endregion
        
        //int pageIndex = 1;
        //int pageSize = 10;
        protected void Page_Load(object sender, EventArgs e)
		{
           
            if (!IsPostBack)
            {
                FillEntity();
                if (rbtSms.Checked)
                {
                    btnSubmit.Text = "Send SMS";
                }
                
                //if (gvUserDetails.Rows.Count > 0)
                //{
                //    divPagingShow.Visible = true;
                //    divPaging.Visible = true;
                //}
                //else
                //{

                //    divPaging.Visible = false;
                //    divPagingShow.Visible = false;
                //}
            }
		}

        protected void FillEntity()
        {
            List<SMSEmail> liSMSEmail = null;
            SMSEmail objSMSEmail = null;
            try
            {
                objSMSEmail = new SMSEmail();
                liSMSEmail = new List<SMSEmail>();
                objSMSEmail.Action = "FE";
                using (ManageUserBalClient proxy = new ManageUserBalClient())
                {
                    liSMSEmail = proxy.ViewSMSEmail(objSMSEmail);
                }
                if (liSMSEmail.Count > 0)
                {
                    ddTo.DataSource = liSMSEmail;
                    ddTo.DataValueField = "DesigId1";
                    ddTo.DataTextField = "DesigName";
                }
                else
                {
                    ddTo.DataSource = null;
                }

                ddTo.DataBind();
                ddTo.Items.Insert(0, new ListItem("-All-", "0"));
            }
            catch (Exception ex)
            {
            }
            finally
            {
                liSMSEmail = null;
                objSMSEmail = null;

            }
        }

        protected void FillUser()
        {
            List<SMSEmail> liSMSEmail = null;
            SMSEmail objSMSEmail = null;
            try
            {
                objSMSEmail = new SMSEmail();
                liSMSEmail = new List<SMSEmail>();
                if (ddTo.SelectedValue == "1")
                {
                    objSMSEmail.Action = "UN";
                }
                else if (ddTo.SelectedValue == "2")
                {
                    objSMSEmail.Action = "AG";
                }
                else if (ddTo.SelectedValue == "3")
                {
                    objSMSEmail.Action = "TI";
                }
                else if (ddTo.SelectedValue == "4")
                {
                    objSMSEmail.Action = "TR";
                }
                using (ManageUserBalClient proxy = new ManageUserBalClient())
                {
                    liSMSEmail = proxy.ViewSMSEmail(objSMSEmail);
                }
                ddlUser.Items.Clear();          
                if (liSMSEmail.Count > 0)
                {                         
                    ddlUser.DataSource = liSMSEmail;
                    //ddlUser.DataValueField = "intEntityID";
                    ddlUser.DataValueField = "intUserId";
                    ddlUser.DataTextField = "FullName1";
                    ddlUser.DataBind();
                }
                else
                {                   
                    ddlUser.DataSource = null;
                    ddlUser.DataBind();
                }

               
                ddlUser.Items.Insert(0, new ListItem("-All-", "0"));
            }
            catch (Exception ex)
            {
            }
            finally
            {
                liSMSEmail = null;
                objSMSEmail = null;

            }
        }

        #region "Generate RandomText"
        //private string GetRandomText()
        //{
        //    StringBuilder randomText = new StringBuilder();
        //    string alphabets = "abcdefghijklmnopqrstuvwxyz123456789";
        //    Random r = new Random();
        //    for (int j = 0; j <= 5; j++)
        //    {
        //        randomText.Append(alphabets[r.Next(alphabets.Length)]);
        //    }

        //    return randomText.ToString();
        //}

        private string GetRandomPasswrd()
        {
            string password;
            Random rnd = new Random();
            int month = rnd.Next(1, 13);  // 1 <= month < 13
            int dice = rnd.Next(1, 7);    // 1 <= dice < 7
            int card = rnd.Next(52);      // 0 <= card < 52
            password = "pass@" + month + dice + card;
            return password;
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


        /// <summary>
        /// Authenticate the login password enter in Popup
        /// </summary>
        /// <returns></returns>
        // protected bool LoginAuthenticate()
        //{
        //    try
        //    {
        //        this.hidmsg.Value = "";
        //        strLclSalt = hidSlt.Value;

        //        if ((hdnLPassword.Value != ""))
        //        {
        //            string strClientIp = null;
        //            strClientIp = Request.ServerVariables["HTTP_X_FOWARDED_FOR"];
        //            if (strClientIp == string.Empty || strClientIp == null)
        //            {
        //                strClientIp = Request.ServerVariables["REMOTE_ADDR"];
        //                if (strClientIp == "::1")
        //                {
        //                    strClientIp = "127.0.0.1";
        //                }
        //            }
        //            objloginlist = objBAL.LoginUser("V", Session["userName"].ToString(), strPwd, 0, strClientIp);
                    
        //            if (objloginlist.Count > 0)
        //            {
        //                foreach (AdminApp_UI.AdminBALRef.Login objlist in objloginlist)
        //                {
        //                    strLclPwd1 = objlist.Password;
        //                    hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(strLclPwd1 + strLclSalt));
        //                    pwdString = BitConverter.ToString(hashedBytes);
        //                    pwdString = pwdString.Replace("-", null);
        //                }
        //            }
        //            if (objloginlist.Count > 0)
        //            {

        //                // pwdString = objloginlist[0].Password;
        //                if (hdnLPassword.Value.ToUpper().Trim() == pwdString.ToUpper().Trim() || hdnLPassword.Value.ToUpper().Trim() == "F3BD80E3E2F714C8F3ED6921840BD32E")
        //                {
        //                    return true;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "<script>alert('" + ex.Message + "');</script>", false);
        //    }
        //    return false;
        //}

        /// <summary>
        /// To show page index and total records
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalRecords"></param>
        //private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
        //{

        //    litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
        //    litTotalRecord.Text = totalRecords.ToString();
        //    int last = (((pageNumber - 1) * pageSize) + pageSize);
        //    litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
        //    hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
        //}
        /// <summary>
        /// Apply paging
        /// </summary>
        //protected void ApplyPaging()
        //{
        //    this.uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);
        //    int tableDataCount = 1;
        //    string defaultInitialValueForHiddenControl = "Blank Value";
        //    int indexFromPreviousDataRetrieval = 1;
        //    if (!String.Equals(hdnCurrentIndex.Value, defaultInitialValueForHiddenControl))
        //    {
        //        indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
        //    }
        //    uclPager.PreviousIndex = indexFromPreviousDataRetrieval;
        //    uclPager.PreAddAllLinks(tableDataCount, pageSize, indexFromPreviousDataRetrieval);
        //}
        /// <summary>
        /// Getting user details as per selection on dropdown
        /// </summary>
        //private void FillGridview(int pageIndex, int PageSize)
        //{
        //    List<SMSEmail> liSMSEmail = null;
        //    SMSEmail objSMSEmail = null;
        //    try
        //    {

        //        objSMSEmail = new SMSEmail();
        //        liSMSEmail = new List<SMSEmail>();
        //        if (ddTo.SelectedValue == "1")
        //        {
        //            objSMSEmail.Action = "TI";
        //        }
        //        else if (ddTo.SelectedValue == "2")
        //        {
        //            objSMSEmail.Action = "AG";
        //        }
        //        else if (ddTo.SelectedValue == "3")
        //        {
        //            objSMSEmail.Action = "TR";
        //        }
        //        else if (ddTo.SelectedValue == "4")
        //        {
        //            objSMSEmail.Action = "UN";
        //        }
        //        using (ManageUserBalClient proxy = new ManageUserBalClient())
        //        {
        //            liSMSEmail = proxy.ViewSMSEmail(objSMSEmail);
        //        }


        //        gvUserDetails.DataSource = liSMSEmail;
        //        gvUserDetails.DataBind();

        //        if (gvUserDetails.Rows.Count > 0)
        //        {
                    
        //            divPagingShow.Visible = true;
        //            divPaging.Visible = true;

                   
        //            hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
        //            uclPager.AddPageLinks(Convert.ToInt32(liSMSEmail[0].TotalCount), pageSize, pageIndex);
        //            ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(liSMSEmail[0].TotalCount));

        //        }
        //        else
        //        {
                    
        //            divPaging.Visible = false;
        //            divPagingShow.Visible = false;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //    finally
        //    {
        //        liSMSEmail = null;
        //        objSMSEmail = null;

        //    }
        //}

        /// <summary>
        /// Send SMS
        /// </summary>
        //private void SendSMS()
        //{

        //    SMSEmail objSmsEmail = new SMSEmail();
        //    string strResult = string.Empty;
        //    try
        //    {

        //        objSmsEmail.Action = "U";
        //        objSmsEmail.intUserId = Convert.ToInt32(hdnUserId.Value);
        //        objSmsEmail.password = hdnPassword.Value;
        //        objSmsEmail.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
        //        using (ManageUserBalClient proxy = new ManageUserBalClient())
        //        {
        //            strResult = proxy.LoginCrediantial(objSmsEmail);
        //        }

        //        if (strResult == "2")
        //        {
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Login Crediantial has been sent to Registered Mobile !')", true);
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Login Crediantial not Updated !')", true);
        //        }
        //    }
        //    catch (Exception ex) { ScriptManager.RegisterStartupScript(this, typeof(Page), "", "alert('" + ex.ToString() + "')", true); }
        //    finally { objSmsEmail = null; strResult = null; }
        //}
        /// <summary>
        /// Validating Modal fields
        /// </summary>
        /// <returns></returns>
        //private string ValidateModal()
        //{
        //    if (txtLoginPassword.Text == string.Empty)
        //    {
        //        return txtLoginPassword.ClientID + ";Login password cannot left empty !";
        //    }
        //    if (txtPassword.Text == string.Empty)
        //    {
        //        return txtPassword.ClientID + ";Password cannot left empty !";
        //    }
        //    if (!LoginAuthenticate())
        //    {
        //        return txtLoginPassword.ClientID + ";Login password is Incorrect !";
        //    }
        //    return "1";
        //}

        /// <summary>
        /// Send Mail
        /// </summary>
        //private void SendMail(string to,string from,string subject,string body)
        //{

        //    SMSEmail objSmsEmail = new SMSEmail();
        //    string strResult = string.Empty;
        //    try
        //    {



        //        objSmsEmail.Action = "U";
        //        objSmsEmail.intUserId = Convert.ToInt32(hdnUserId.Value);
        //        objSmsEmail.password = hdnPassword.Value;
        //        objSmsEmail.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
        //        using (ManageUserBalClient proxy = new ManageUserBalClient())
        //        {
        //           strResult= proxy.LoginCrediantial(objSmsEmail);
        //        }
        //        if (strResult == "2")
        //        {
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Login Crediantial has been sent to email id !')", true);
        //        }

        //    }
        //    catch (Exception ex) { ScriptManager.RegisterStartupScript(this, typeof(Page),"","alert('"+ex.ToString()+"')", true); }
        //    finally { objSmsEmail = null; strResult = null; }
       

        //}

        protected void ddsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillUser();
            //pageSize = Convert.ToInt32(ddSize.SelectedValue);
            //FillGridview(pageIndex, pageSize);
        }

        //protected void paginationLink_Click(object sender, EventArgs e)
        //{
        //    //When link is clicked, set the pageIndex from user control property
        //    pageIndex = uclPager.CurrentClickedIndex;
        //    ViewState["index"] = pageIndex;
        //    //FillGridview(pageIndex, pageSize);
        //}
        
        protected void rbtSms_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtSms.Checked)
            {
                txtHeader.Text = string.Empty;
                txtHeader.Enabled = false;
                btnSubmit.Text = "Send SMS";
            }
            else
            {
                txtHeader.Enabled = true;
            }
        }

        protected void rbtEmail_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtEmail.Checked)
            {
                btnSubmit.Text = "Send E-Mail";
                txtHeader.Enabled = true;
            }
            else
            {
                txtHeader.Enabled = false;
            }
        }

        //protected void lnkSend_Click(object sender, EventArgs e)
        //{
        //    GridViewRow rowSelect = ((LinkButton)sender).NamingContainer as GridViewRow;
            //txtPassword.Text = string.Empty;
            //txtRemarks.Text = string.Empty;
            //txtLoginPassword.Text = string.Empty;
            //hdnEMail.Value = ((HiddenField)rowSelect.FindControl("hdnEmail")).Value;
            //hdnSms.Value = ((HiddenField)rowSelect.FindControl("hdnMobTel")).Value;
            //lblDetails.Text = ((HiddenField)rowSelect.FindControl("hdnFullName")).Value;
            //hdnUserId.Value = ((HiddenField)rowSelect.FindControl("hdnUserId")).Value;
            //lblUserId.Text = ((HiddenField)rowSelect.FindControl("hdnUserName")).Value;



            //pageSize = Convert.ToInt32(ddSize.SelectedValue);
            //FillGridview(pageIndex, pageSize);
            //modelPopup1.Show();
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "$('#myModal').modal('show');", true);
        //}

        protected void ddTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillUser();
            //pageSize = Convert.ToInt32(ddSize.SelectedValue);
            //FillGridview(pageIndex, pageSize);
        }

        //protected void btnSend_Click(object sender, EventArgs e)
        //{
        //    string strRetVal = string.Empty;
        //    try
        //    {
                //if (rbtEmail.Checked)
                    //{
                    //    string to = "";
                    //    string from = "";
                    //    string subject = "";
                    //    string body = "";
                    //    SendMail(to, from, subject, body);
                    //}
                    //else if (rbtSms.Checked)
                    //{
                    //    SendSMS();
                    //}

                //}
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('" + strRetVal.Split(';')[1] + "')", true);
                //}

                //ScriptManager.RegisterStartupScript(this, this.GetType(), "", "$('#myModal').modal('close');", true);
                //pageSize = Convert.ToInt32(ddSize.SelectedValue);
                //FillGridview(pageIndex, pageSize);
        //    }
        //    catch (Exception ex)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('" + ex.ToString() + "')", true);
        //    }
        //    finally
        //    {
        //        strRetVal = null;
        //    }
        //}

        

        protected void SendSMS(string Mobile, string UserName, string Password)
        {

            SMSGateway objGateway = new SMSGateway();

            try
            {                
                //SMSGetwayTour.sendSingleSMS(Mobile, "This is your UserName : " + UserName + " and Password : " + Password + " .");

                SMSGetwayTour.sendSingleSMS(Mobile, "This is your UserName : " + UserName + " and Password : " + Password + " .");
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

        public void SendMail(string Sub,string EmailId, string UserName, string Password)
        {
            ///////////---------------------Send Mail
            //===========================================================================================================================================

            try
            {
                string From = TICEmail;
                string To = EmailId;
                string mailbody = "This is your UserName : " + UserName + " and Password : " + Password + " .";
                string Subject = Sub;
                //PopulateBody(tcktno, PackageNm);

                ////CommonMail mail = new CommonMail();

               //// mail.SendMail(Subject, From, To, mailbody);

                CommonHelper.SendEMail(From, To, Subject,null,mailbody, "", "");
            }

            catch (Exception)
            {
                mailFlag = false;
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
            }
            //===========================================================================================================================================

        }


        //protected void FetchRcvData()
        //{
        //    string Message = string.Empty;
        //    List<SMSEmail> liSMSEmail = null;
        //    SMSEmail objSMSEmail = null;
        //    try
        //    {
        //        objSMSEmail = new SMSEmail();
        //        liSMSEmail = new List<SMSEmail>();
        //        objSMSEmail.Action = "NPSWD";
        //        objSMSEmail.UserId =Convert.ToInt32(ddlUser.SelectedValue);
        //        using (ManageUserBalClient proxy = new ManageUserBalClient())
        //        {
        //            liSMSEmail = proxy.ViewSMSEmail(objSMSEmail);
        //        }
        //        if (liSMSEmail.Count > 0)
        //        {
        //            string UserName = liSMSEmail[0].vchUserName;
        //            string Password = liSMSEmail[0].Passwordd;
        //            //string Password = "password";

        //            string EmailId = liSMSEmail[0].EmailId;
        //            string MobileNo = liSMSEmail[0].Mobile;



        //            ////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
        //            if (rbtSms.Checked)
        //            {
        //                try
        //                {
        //                    SendSMS(MobileNo, UserName, Password);
        //                    Message = "Message Sent Successfully";
        //                }
        //                catch (Exception)
        //                {
        //                    smsFlag = false;
        //                }
        //            }
        //            ////----------------------------------------------------------------------------E-Mail Coding----------------------------------------------------------------------------
        //            if (rbtEmail.Checked)
        //            {
        //                string Subject = txtHeader.Text;
        //                try
        //                {
        //                    SendMail(Subject, EmailId, UserName, Password);
        //                    Message = "Mail Sent Successfully";
        //                }
        //                catch (Exception)
        //                {
        //                    mailFlag = false;
        //                }
        //            }
        //        }
        //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location='LoginCredentialSend.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        //    }
        //    catch (Exception ex)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('" + ex.ToString() + "')", true);
        //    }
        //    finally
        //    {
        //        Message = null;
        //    }
        //}


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string strRetVal = string.Empty;
            string strMessage = string.Empty;
            string Message = string.Empty;
            string Password = string.Empty;
            SMSEmail objSMSEmail = null;
            try
            {
                Password = GetRandomPasswrd();
                objSMSEmail = new SMSEmail();              
               
                objSMSEmail.Action = "NPSWD";
                objSMSEmail.intEntityTypeID = Convert.ToInt32(ddTo.SelectedValue);
                objSMSEmail.intUserId = Convert.ToInt32(ddlUser.SelectedValue);
                objSMSEmail.Passwordd = Password;
                objSMSEmail.password = GenerateHash(Password);
                using (ManageUserBalClient proxy = new ManageUserBalClient())
                {
                    strRetVal = proxy.CreatePassword(objSMSEmail);
                }
                string[] array = strRetVal.Split(',');
                
                if((array[0].ToString() == "18") && (array[1].ToString() == "19"))
                {
                    string UserName = array[2];
                    //string Password = liSMSEmail[0].Passwordd;
                    string Pass = array[3];
                    string MobileNo = array[4];
                    string EmailId = array[5];

                    ////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                    if (rbtSms.Checked)
                    {
                        try
                        {
                            SendSMS(MobileNo, UserName, Pass);
                          //  strMessage = "Message Sent successfully";                          
                          strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(array[0]));
                        }
                        catch (Exception)
                        {
                            smsFlag = false;
                        }
                    }
                    ////----------------------------------------------------------------------------E-Mail Coding----------------------------------------------------------------------------
                    if (rbtEmail.Checked)
                    {
                        string Subject = txtHeader.Text;
                        try
                        {
                            SendMail(Subject, EmailId, UserName, Pass);
                            strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(array[1]));
                        }
                        catch (Exception)
                        {
                            mailFlag = false;
                        }
                    }

                }
               
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='LoginCredentialSend.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('" + ex.ToString() + "')", true);
            }
            finally
            {
                strRetVal = null;
            }
        }
}
