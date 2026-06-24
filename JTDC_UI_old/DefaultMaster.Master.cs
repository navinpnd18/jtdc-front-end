using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Configuration;
using System.Xml.Linq;
using System.Data;
using System.Web.Configuration;
using System.IO;
//




public partial class DefaultMaster : SessionCheck
{
    string strLclUsername = string.Empty;
    string strCFLL1Name = string.Empty;
    string strCFLL2Name = string.Empty;
    string strShowAdmin = string.Empty;
    string strTblWidth = string.Empty;
    public string strLogdInUsrName = string.Empty;
    public string strTitle = string.Empty;
    //******************************************* Variable Declaration ******************************************************

    public int btnids, tabids;
    DataTable tblButton;
    DataView dvw;

    //******************************************* End of new variable Declarartion ************************************
    protected void Page_Init(object sender, EventArgs e)
    {
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1.0));
        Response.Cache.SetNoStore();
        Response.ExpiresAbsolute = DateTime.Now.AddDays(-1.0);
        Response.Expires = -1500;
        Response.CacheControl = "no-cache";
        Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);


    }
    string[] strIcon = new string[26] {"menu-icon icon-beach_access","menu-icon icon-user-tie", "menu-icon fa fa-wrench", "menu-icon icon-building", 
                                     "menu-icon icon-inr", "menu-icon icon-phone-square","menu-icon icon-auction","menu-icon icon-office", 
                                     "menu-icon fa fa-dollar","menu-icon fa fa-gear","menu-icon fa fa-home","menu-icon fa fa-inr", 
                                     "menu-icon icon-cab","menu-icon icon-info","menu-icon icon-thumbsup","menu-icon icon-group", 
                                     "menu-icon icon-shopping_cart","menu-icon fa fa-table","menu-icon icon-documents","menu-icon icon-bus",   
                                     "menu-icon icon-user","menu-icon fa fa-calendar-o", "menu-icon fa fa-tint","menu-icon fa fa-h-square",
                                     "menu-icon fa fa-file-text","menu-icon fa fa-h-square"};

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null)
        {
            if (!Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
                Response.Redirect("~/Login.aspx");
        }
        else
            Response.Redirect("~/Login.aspx");
        if (Session["adminstat"].ToString().ToUpper() == "SUPER")
            liAdminConsole.Visible = true;
        else
            liAdminConsole.Visible = false;
        if (!string.IsNullOrEmpty(Session["fullName"].ToString().Trim()))
        {
            strLogdInUsrName = Session["fullName"].ToString().Trim();
            strTitle = "Welcome," + Session["fullName"].ToString().Trim();
        }
        else
        {
            strLogdInUsrName = "";
            strTitle = "";
        }
        ImgPath.Src = string.IsNullOrEmpty(Session["UserImage"].ToString()) ? "~/img/noimage.jpg" : (!File.Exists(Server.MapPath("~/Console/Manage_User/User_Image/" + Session["UserImage"].ToString())) ? "~/img/noimage.jpg" : "~/Console/Manage_User/User_Image/" + Session["UserImage"].ToString());
        Session["Reset"] = (object)true;
        ScriptManager.RegisterStartupScript((Control)this, GetType(), "SessionAlert", "SessionExpireAlert(" + (object)1200000 + ");", true);
        if (IsPostBack)
            return;
        CreateNodesinULLI();
        Checkpermission();
        userXML = StaticCache.LoadStaticCache();
        btn = Request.QueryString["btn"];
        tab = Request.QueryString["tab"];
        if (btn == null || tab == null)
            return;
        Createbutton();
    }

    //private void CreateSession()
    //{
    //    Session["LevelID"] = LevelID;
    //    Session["locId"] = LocationID;
    //    Session["location"] = strLocation;
    //    Session["DeptId"] = strDept;
    //    Session["Department"] = strDeptName;
    //    Session["SubDept"] = strSubDept;
    //    Session["UserId"] = strUserId;
    //    Session["userName"] = strUserName;
    //    Session["fullName"] = strFullName;
    //    Session["adminstat"] = adminstatus;
    //    Session["menuCnt"] = 0;
    //    Session["AdminPrev"] = adminstatus;
    //    Session["UserImage"] = strImage;
    //    Session["IS.PROXY"] = "0";
    //    Session["PositionId"] = positionId;
    //    Session["ParentId"] = parentId;
    //    Session["DesigID"] = DesignationId;



    //    //Session["LevelID"] = 1;
    //    //Session["locId"] = 1;
    //    //Session["location"] = null;
    //    //Session["DeptId"] = 1;
    //    //Session["Department"] = "JTDC";
    //    //Session["SubDept"] = 0;
    //    //Session["UserId"] = 1;
    //    //Session["userName"] = "ADMIN";
    //    //Session["fullName"] = "Administrator";
    //    //Session["adminstat"] = "super";
    //    //Session["menuCnt"] = 0;
    //    //Session["AdminPrev"] = "super";
    //    //Session["UserImage"] = "admin.jpg";
    //    //Session["IS.PROXY"] = "0";
    //    //Session["PositionId"] = 1;
    //    //Session["ParentId"] = 0;
    //    //Session["DesigID"] = 1;

    //       //GetUserDetails();
    //}

    private void CreateNodesinULLI()
    {

        litMenuStr.Text = string.Empty;
        StringBuilder sb = new StringBuilder();
        string ul;
        string strval;
        int indexCnt = 0;
        strval = Session["UserId"].ToString();

        if (ConfigurationManager.AppSettings["XmlDel"] == "Y")
        {
            string strPath = "~/UserXML/" + Session["UserId"].ToString() + ".xml";
            if (!System.IO.File.Exists(Server.MapPath(strPath)))
            {
                return;
            }
            XElement menuXml = XElement.Load(Server.MapPath(strPath));
            var glinks = from glink in menuXml.Elements("GLinkMaster")
                         orderby int.Parse(glink.Element("INT_SLNO").Value) ascending
                         select new
                         {
                             glinkName = glink.Element("VCH_GLINK_NAME").Value,
                             glinkId = glink.Element("INT_GLINK_ID").Value
                         };
            int i = 0;
            foreach (var item in glinks)
            {
                string glink = item.glinkId;
                //sb.Append("<li>");
                //For display GLINK
                // string iconName = item.glinkId + ".png"; //"Business.png";            
                string glinkName = item.glinkName;
                string altText = item.glinkName.ToLower();
                if (glinkName == "Dashboard")
                {
                    ul = "../Dashboard/dashboard.aspx?linkm=G" + glink + "&linkn=1&ranNum=" + Session["RandomNo"];
                    sb.Append(string.Format("<li id=\"{1}\" style='border-top: none !important;'> <a href=\"{2}\"> <span class=\"menu-icon fa fa-tachometer\"></span> <span class=\"menu-text\"> {0}</span> </a><b class=\"arrow\"></b>", glinkName, "G" + glink, ul));
                    //<a href="../Dashboard/dashboard.aspx"> <i class="menu-icon fa fa-tachometer"></i> <span class="menu-text"> Dashboard </span> </a> <b class="arrow"></b>
                }
                else
                {
                    //string str = strIcon[int.Parse(glink) - 1];
                    sb.Append(string.Format("<li  class=\"hsub\" id=\"{1}\"> <a href=\"#\" class=\"dropdown-toggle\"> <i class=\"{2}\"></i> <span runat='server' id='" + "G" + glink + i + "' class=\"menu-text\"> {0}</span> <b class=\"arrow fa fa-angle-down\"></b> </a> <b class=\"arrow\"></b>", glinkName, "G" + glink, strIcon[int.Parse(glink) - 1]));
                }

                #region PLINK
                var plinks = (from plink in menuXml.Elements("PLinkMaster")
                              where plink.Element("INT_GLINK_ID").Value == glink
                              orderby int.Parse(plink.Element("INT_SLNO").Value) ascending
                              select new
                              {
                                  plinkName = plink.Element("VCH_PLINK_NAME").Value,
                                  plinkId = plink.Element("INT_PLINK_ID").Value,
                                  pFileName = plink.Element("VCH_FILE_NAME").Value,
                                  btnId = plink.Element("INT_LNKBTN_ID").Value,
                                  tabId = plink.Element("INT_LNKTAB_ID").Value,
                                  functionid = plink.Element("INT_FUNCTION_ID").Value

                              }).ToList();
                #region Check IF PLINK is present the add a DIV tag of call submenu

                if (glinkName != "Dashboard")
                    sb.Append(string.Format("<ul class=\"submenu serviceList\">"));

                #endregion
                #region Add List Items
                string url;
                string strchek = string.Empty;

                if (glinkName != "Dashboard")
                {
                    foreach (var pitem in plinks)
                    {
                        strchek = string.Empty;

                        if (pitem.functionid != "0")
                        {
                            //url = pitem.pFileName + "?linkm=G" + item.glinkId + "&linkn=" + pitem.plinkId + "&ranNum=" + Session["RandomNo"] + "&btn=" + pitem.btnId + "&tab=" + pitem.tabId;
                            url = CreateURL(item.glinkId, pitem.plinkId) + "?linkm=G" + item.glinkId + "&linkn=" + pitem.plinkId + "&btn=" + btnids + "&tab=" + tabids + "&ranNum=" + Session["RandomNo"];
                        }
                        else
                        {
                            strchek = "target=\"_balnk\"";
                            //url = pitem.pFileName;
                            url = CreateURL(item.glinkId, pitem.plinkId);
                        }
                        string name = pitem.plinkName;
                        //sb.Append(string.Format("<li><a  href=\"{0}\" {2} >{1} </a></li>", url, name, strchek));                      
                        sb.Append(string.Format("<li  id=\"{3}\"> <a runat='server' id='" + pitem.plinkId + i + "' href=\"{0}\"> <i class=\"menu-icon fa fa-circle-o\"></i>{1}</a> <b class=\"arrow\"></b> </li>", Page.ResolveUrl("~/" + url), name, strchek, pitem.plinkId));
                    }

                    #region If PLINK is present  then close the ul tag
                    sb.Append(string.Format("</ul>"));

                    #endregion
                }
                #endregion

                #endregion


                //sb.Append("</li>");
                indexCnt += 1;

            }

        }

        litMenuStr.Text = sb.ToString();
    }
    //Code To Added for New Modification *****************************************************************************************
    protected string CreateURL(string Glinkid, string Plinkid)
    {
        btnURL = "";
        string strFrstBtnID = "";
        DataTable DTbtn = null;
        DataTable DTtab = null;
        int inttabID = 0;
        glink = Glinkid;
        plink = Plinkid;
        if (!object.ReferenceEquals(Session["UserId"], "") && Session["UserId"] != null)
        {
            tempUser = Convert.ToInt32(Session["UserId"]);
        }
        try
        {
            GetAccessRights("A", Convert.ToInt32(plink), tempUser);
            DTbtn = GetLeftMenuButtons(strBtnaccess, Convert.ToInt32(plink));
            if (DTbtn.Rows.Count > 0)
            {
                if (Convert.ToInt32(DTbtn.Rows[0].ItemArray[3]) == 1)
                {
                    if (i != 1)
                    {
                        strFrstBtnID = DTbtn.Rows[0].ItemArray[0].ToString();
                        i += 1;
                    }
                    BtnId = DTbtn.Rows[0].ItemArray[0].ToString();
                    btnids = Convert.ToInt32(BtnId);
                    DTtab = GetTabTbl("B", strTabaccess, Convert.ToInt32(BtnId));
                    if (DTtab.Rows.Count > 0)
                    {
                        inttabID = Convert.ToInt32(DTtab.Rows[0].ItemArray[0]);
                        tabids = inttabID;
                        if (DTtab.Rows[0].ItemArray[2].ToString().Contains("?"))
                        {
                            btnURL = DTtab.Rows[0].ItemArray[2].ToString();
                        }
                        else
                        {
                            btnURL = DTtab.Rows[0].ItemArray[2].ToString();
                        }
                    }
                    else
                    {
                        if (DTbtn.Rows[0].ItemArray[2].ToString().Contains("?"))
                        {
                            btnURL = DTbtn.Rows[0].ItemArray[2].ToString();
                        }
                        else
                        {
                            btnURL = DTbtn.Rows[0].ItemArray[2].ToString();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
            //Response.Write(ex.Message);
        }
        return btnURL;
    }
    private DataTable GetTabTbl(string Action, string Tabaccess, int btnid)
    {
        DataTable Dttab1 = null;
        try
        {
            Dttab1 = GetTabs(strTabaccess, btnid);

        }
        catch (Exception ex)
        {
            Response.Redirect("~/Default.aspx");
        }
        return Dttab1;
    }

    private DataTable GetLeftMenuButtons(string strAccess, int intPlinkId)
    {
        DataTable objDt = new DataTable();
        string strField = "";
        string strFilter = "";
        tblButton = GetButton(strAccess, intPlinkId);
        if (strAccess == "M")
        {
            strAccess = "Y";
            strField = "CHR_MANAGE";
            strFilter = "  AND " + strField + "='" + strAccess + "'";
        }
        else if (strAccess == "A")
        {
            strAccess = "Y";
            strField = "CHR_ADD";
            strFilter = "  AND " + strField + "='" + strAccess + "'";
        }
        else if (strAccess == "V")
        {
            strAccess = "Y";
            strField = "CHR_VIEW";
            strFilter = "  AND " + strField + "='" + strAccess + "'";
        }


        dvw = tblButton.DefaultView;
        dvw.RowFilter = "INT_PLINK_ID='" + intPlinkId + "'" + strFilter;
        tblButton = dvw.ToTable();

        objDt.Columns.Add("int_ButtonId");
        objDt.Columns.Add("nvch_Button");
        objDt.Columns.Add("vch_Url");
        objDt.Columns.Add("int_TabAvail");

        if (tblButton.Rows.Count > 0)
        {
            for (int index = 0; index <= tblButton.Rows.Count - 1; index++)
            {
                DataRow dtRow = objDt.NewRow();
                dtRow[0] = tblButton.Rows[index]["INT_BUTTONID"].ToString();
                dtRow[1] = tblButton.Rows[index]["nvch_Button"].ToString();
                dtRow[2] = tblButton.Rows[index]["vch_Url"].ToString();
                dtRow[3] = tblButton.Rows[index]["int_TabAvail"].ToString();
                objDt.Rows.Add(dtRow);
            }
        }
        return objDt;

    }
    private DataTable GetButton(string strAccess, int intPlinkId)
    {
        DataTable objDt = new DataTable();
        string strField = "";
        if (strAccess == "M")
        {
            strAccess = "Y";
            strField = "CHR_MANAGE";
        }
        else if (strAccess == "A")
        {
            strAccess = "Y";
            strField = "CHR_ADD";
        }
        else if (strAccess == "V")
        {
            strAccess = "Y";
            strField = "CHR_VIEW";
        }
        string strPath = "";


        strPath = "~/UserXML/" + Session["UserId"].ToString() + ".xml";
        var pbtns = (from pbtn in XElement.Load(Server.MapPath(strPath)).Elements("ButtonMaster")
                     where
                         pbtn.Element("INT_PLINK_ID").Value == intPlinkId.ToString() & (pbtn.Element(strField).Value == strAccess)
                     select new
                     {
                         btnId = pbtn.Element("INT_BUTTON_ID").Value,
                         btnName = pbtn.Element("VCH_BUTTON_NAME").Value,
                         url = pbtn.Element("VCH_FILE_NAME").Value,
                         tabAvail = pbtn.Element("INT_TAB_AVAIL").Value,
                         plink = pbtn.Element("INT_PLINK_ID").Value,
                         chrmanage = pbtn.Element("CHR_MANAGE").Value,
                         chradd = pbtn.Element("CHR_ADD").Value,
                         chrview = pbtn.Element("CHR_VIEW").Value

                     }).ToList();
        objDt.Columns.Add("int_ButtonId");
        objDt.Columns.Add("nvch_Button");
        objDt.Columns.Add("vch_Url");
        objDt.Columns.Add("int_TabAvail");
        objDt.Columns.Add("INT_PLINK_ID");
        objDt.Columns.Add("CHR_MANAGE");
        objDt.Columns.Add("CHR_ADD");
        objDt.Columns.Add("CHR_VIEW");
        foreach (var item in pbtns)
        {
            DataRow dtRow = objDt.NewRow();
            dtRow[0] = item.btnId;
            dtRow[1] = item.btnName;
            dtRow[2] = item.url;
            dtRow[3] = item.tabAvail;
            dtRow[4] = item.plink;
            dtRow[5] = item.chrmanage;
            dtRow[6] = item.chradd;
            dtRow[7] = item.chrview;
            objDt.Rows.Add(dtRow);
        }
        return objDt;
    }


    //Code End the new Modification ***********************************************************************************************
    #region "Variable"
    private int tempUser = 0;
    private string glink;
    private string plink = null;
    private string btnURL;
    private string BtnId;
    private string BtnName = null;
    public string btn;
    public string tab = null;
    private string strBAccess;
    // Used to check the access level of user for the selected link and Button
    private string strTAccess;
    // Used to check the access level of user for the selected link and tab
    public string TestStr = "Test...";
    private int i = 0;
    private string strTabaccess;
    #endregion
    private string strBtnaccess = null;
    private XElement userXML;
    /// <summary>
    /// Function to Get the Plink access rights of a particular user.
    /// </summary>
    /// <param name="Action"></param>
    /// <param name="Plinkid"></param>
    /// <param name="Userid"></param>
    private void GetAccessRights(string Action, int Plinkid, int Userid)
    {
        try
        {
            string strPath = "~/UserXML/" + Session["UserId"].ToString() + ".xml";
            if (!System.IO.File.Exists(Server.MapPath(strPath)))
            {
                return;
            }
            XElement userXML = XElement.Load(Server.MapPath(strPath));
            var plinks = from plink in userXML.Elements("PLinkMaster") //XElement.Load(Server.MapPath(strPath)).Elements("PLinkMaster")
                         where plink.Element("INT_PLINK_ID").Value ==
                             Plinkid.ToString() & plink.Element("INT_USER_ID").Value == Userid.ToString()
                         select new { permission = plink.Element("CHR_PERMISSION").Value };
            //if ((plinks.Count > 0)) {
            foreach (var item in plinks)
            {

                strTabaccess = item.permission;
                strBtnaccess = item.permission;
                //}
            }
            //else {
            //    throw new Exception("no access rights");
            //}
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message.ToString());
        }
    }
    private DataTable GetButtons(string strAccess, int intPlinkId)
    {
        DataTable objDt = new DataTable();
        string strField = "";
        if (strAccess == "M")
        {
            strAccess = "Y";
            strField = "CHR_MANAGE";
        }
        else if (strAccess == "A")
        {
            strAccess = "Y";
            strField = "CHR_ADD";
        }
        else if (strAccess == "V")
        {
            strAccess = "Y";
            strField = "CHR_VIEW";
        }
        string strPath = "~/UserXML/" + Session["UserId"].ToString() + ".xml";
        XElement userXML = XElement.Load(Server.MapPath(strPath));
        var pbtns = (from pbtn in userXML.Elements("ButtonMaster")
                     where
                         pbtn.Element("INT_PLINK_ID").Value == intPlinkId.ToString() & (pbtn.Element(strField).Value == strAccess)
                     select new
                     {
                         btnId = pbtn.Element("INT_BUTTON_ID").Value,
                         btnName = pbtn.Element("VCH_BUTTON_NAME").Value,
                         url = pbtn.Element("VCH_FILE_NAME").Value,
                         tabAvail = pbtn.Element("INT_TAB_AVAIL").Value
                     }).ToList();
        objDt.Columns.Add("int_ButtonId");
        objDt.Columns.Add("nvch_Button");
        objDt.Columns.Add("vch_Url");
        objDt.Columns.Add("int_TabAvail");

        foreach (var item in pbtns)
        {
            DataRow dtRow = objDt.NewRow();
            dtRow[0] = item.btnId;
            dtRow[1] = item.btnName;
            dtRow[2] = item.url;
            dtRow[3] = item.tabAvail;
            objDt.Rows.Add(dtRow);
        }
        return objDt;
    }
    private DataTable GetTabs(string strAccess, int intBtnId)
    {
        DataTable objDt = new DataTable();
        string strField = "";

        if (strAccess == "M")
        {
            strAccess = "Y";
            strField = "CHR_MANAGE";
        }
        else if (strAccess == "A")
        {
            strAccess = "Y";
            strField = "CHR_ADD";
        }
        else if (strAccess == "V")
        {
            strAccess = "Y";
            strField = "CHR_VIEW";
        }

        string strPath = "~/UserXML/" + Session["UserId"].ToString() + ".xml";
        XElement userXML = XElement.Load(Server.MapPath(strPath));
        var ptabs = (from ptab in userXML.Elements("TabMaster")
                     where ptab.Element("INT_BUTTON_ID").Value ==
                         intBtnId.ToString() & (ptab.Element(strField).Value == strAccess)
                     select new
                     {
                         tabId = ptab.Element("INT_TAB_ID").Value,
                         tabName = ptab.Element("VCH_TAB_NAME").Value,
                         url = ptab.Element("VCH_FILE_NAME").Value
                     }).ToList();
        objDt.Columns.Add("int_TabId");
        objDt.Columns.Add("nvch_Tab");
        objDt.Columns.Add("vch_Url");

        foreach (var item in ptabs)
        {
            DataRow dtRow = objDt.NewRow();
            dtRow[0] = item.tabId;
            dtRow[1] = item.tabName;
            dtRow[2] = item.url;
            objDt.Rows.Add(dtRow);
        }
        return objDt;
    }
    /// <summary>
    /// Function To find the tab of a concern button depending on the tab access and set the tab URL.
    /// </summary>
    /// <param name="Action"></param>
    /// <param name="Tabaccess"></param>
    /// <param name="btnid"></param>
    /// <returns></returns>
    protected string Gettab(string Action, string Tabaccess, int btnid)
    {
        DataTable Dttab1 = null;
        int inttabID = 0;
        string strTabURL = null;
        string strTabName = "";
        try
        {
            //'objTabbtncreate.chr_ActionCode = "T"
            //'objTabbtncreate.vchTabAccess = strTabaccess
            //'objTabbtncreate.intBtnid = Convert.ToInt32(btn)
            //'Dttab1 = objTabbtncreate.GetTab(objTabbtncreate)
            Dttab1 = GetTabs(strTabaccess, btnid);
            if (Dttab1.Rows.Count > 0)
            {
                for (int tabcnt = 0; tabcnt <= Dttab1.Rows.Count - 1; tabcnt++)
                {
                    inttabID = Convert.ToInt32(Dttab1.Rows[tabcnt].ItemArray[0]);
                    if (Dttab1.Rows[tabcnt].ItemArray[2].ToString().Contains("?"))
                    {
                        strTabURL = Dttab1.Rows[tabcnt].ItemArray[2].ToString() + "&linkm=" + glink + "&linkn=" + plink + "&btn=" + btn + "&tab=" + inttabID + "&ranNum=" + Session["RandomNo"];
                    }
                    else
                    {
                        strTabURL = Dttab1.Rows[tabcnt].ItemArray[2].ToString() + "?linkm=" + glink + "&linkn=" + plink + "&btn=" + btn + "&tab=" + inttabID + "&ranNum=" + Session["RandomNo"];
                    }
                    strTabName = Dttab1.Rows[tabcnt].ItemArray[1].ToString();
                    hdnTabVal.Value += "../" + strTabURL + "," + inttabID + "," + strTabName + "|";
                    // Me.hdnTabVal.Value += strTabURL & "," & inttabID & "," & strTabName & "|"
                }
            }

        }
        catch (Exception ex)
        {
            Response.Redirect("~/Default.aspx");
        }
        return strTabName;
    }
    protected void Createbutton()
    {
        string strFrstBtnID = "";
        DataTable DTbtn = default(DataTable);
        DataTable DTtab = null;
        string strTabName = null;
        int inttabID = 0;

        glink = Request.QueryString["linkm"];
        plink = Request.QueryString["linkn"];
        if (!object.ReferenceEquals(Session["UserId"], "") && Session["UserId"] != null)
        {
            tempUser = Convert.ToInt32(Session["UserId"]);
        }
        try
        {
            GetAccessRights("A", Convert.ToInt32(plink), tempUser);
            DTbtn = GetButtons(strBtnaccess, Convert.ToInt32(plink));
            if (DTbtn.Rows.Count > 0)
            {
                for (int counter = 0; counter <= DTbtn.Rows.Count - 1; counter++)
                {
                    if (Convert.ToInt32(DTbtn.Rows[counter].ItemArray[3]) == 1)
                    {
                        if (i != 1)
                        {
                            strFrstBtnID = DTbtn.Rows[counter].ItemArray[0].ToString();
                            i += 1;
                        }
                        //Code To Get the URL of first tab
                        BtnId = DTbtn.Rows[counter].ItemArray[0].ToString();

                        DTtab = GetTabs(strBtnaccess, Convert.ToInt32(BtnId));
                        if (DTtab.Rows.Count > 0)
                        {
                            for (int countertab = 0; countertab <= DTtab.Rows.Count - 1; countertab++)
                            {
                                inttabID = Convert.ToInt32(DTtab.Rows[countertab].ItemArray[0]);
                                if (DTtab.Rows[countertab].ItemArray[2].ToString().Contains("?"))
                                {
                                    btnURL = DTtab.Rows[countertab].ItemArray[2].ToString() + "&linkm=" + glink + "&linkn=" + plink + "&btn=" + BtnId + "&tab=" + inttabID + "&ranNum=" + Session["RandomNo"];
                                }
                                else
                                {
                                    btnURL = DTtab.Rows[0].ItemArray[2].ToString() + "?linkm=" + glink + "&linkn=" + plink + "&btn=" + BtnId + "&tab=" + Convert.ToInt32(DTtab.Rows[0].ItemArray[0]) + "&ranNum=" + Session["RandomNo"];
                                }
                            }
                        }
                        else
                        {
                            if (DTbtn.Rows[counter].ItemArray[2].ToString().Contains("?"))
                            {
                                btnURL = DTbtn.Rows[counter].ItemArray[2].ToString() + "&linkm=" + glink + "&linkn=" + plink + "&btn=" + DTbtn.Rows[counter].ItemArray[0].ToString() + "&tab=" + inttabID + "&ranNum=" + Session["RandomNo"];
                            }
                            else
                            {
                                btnURL = DTbtn.Rows[counter].ItemArray[2].ToString() + "?linkm=" + glink + "&linkn=" + plink + "&btn=" + DTbtn.Rows[counter].ItemArray[0].ToString() + "&tab=" + inttabID + "&ranNum=" + Session["RandomNo"];
                            }
                        }
                        BtnId = DTbtn.Rows[counter].ItemArray[0].ToString();
                        BtnName = DTbtn.Rows[counter].ItemArray[1].ToString();
                        hdnBtn.Value += "../" + btnURL + "," + BtnId + "," + BtnName + "|";
                        // Me.hdnBtn.Value += btnURL & "," & BtnId & "," & BtnName & "|"
                    }
                }
            }
            //Code To Get Tab of concern button depending on the tab access and set the tab url if tab available

            if (Convert.ToInt32(btn) != 0 && Convert.ToInt32(tab) == 0)
            {
                strTabName = Gettab("T", strTabaccess, Convert.ToInt32(btn));
            }
            if (Convert.ToInt32(btn) != 0 && Convert.ToInt32(tab) != 0)
            {
                strTabName = Gettab("T", strTabaccess, Convert.ToInt32(btn));
            }

            //Code to set a default button if any plink has no tab or button

            if (Convert.ToInt32(tab) == 0 && Convert.ToInt32(tab) == 0 && Convert.ToInt32((string.IsNullOrEmpty(strFrstBtnID) ? "0" : strFrstBtnID)) != 0)
            {
                strTabName = Gettab("T", strTabaccess, Convert.ToInt32(btn));
            }
        }
        catch (Exception ex)
        {
            if (ex.Message.ToString() == "no access rights")
            {
                Response.Write("<script>alert('You donot have an access right to this page');window.location.href='../Default.aspx';</script>");
            }
            else
            {
                throw new Exception(ex.Message.ToString());
            }
        }
    }
    protected void Checkpermission()
    {
        string linkm = Request.QueryString["linkm"];
        string linkn = Request.QueryString["linkn"];
        string tab = Request.QueryString["tab"];

        string strPath = "";
        strPath = "~/UserXML/" + Session["UserId"].ToString() + ".xml";
        if ((!Request.Url.ToString().Contains("Dashboard/dashboard.aspx") && (!Request.Url.ToString().Contains("Dashboard/ChangePassword.aspx"))))
        {            
            XElement menuXml = XElement.Load(Server.MapPath(strPath));
            var glinks = (from glink in menuXml.Elements("GLinkMaster")
                          where glink.Element("INT_GLINK_ID").Value == linkm
                          select glink.Element("VCH_GLINK_NAME").Value
                         ).FirstOrDefault();

            var plinks = (from plink in menuXml.Elements("PLinkMaster")
                          where plink.Element("INT_PLINK_ID").Value == linkn
                          select plink.Element("VCH_PLINK_NAME").Value
                          ).FirstOrDefault();


            var tabs = (from plink in menuXml.Elements("TabMaster")
                          where plink.Element("INT_TAB_ID").Value == tab
                        select plink.Element("VCH_FILE_NAME").Value
                          ).FirstOrDefault();

            string strPL = Convert.ToString(plinks);
            string strGL = Convert.ToString(glinks);
            string strTabFile = Convert.ToString(tabs);

            if (string.IsNullOrEmpty(strPL) && string.IsNullOrEmpty(strGL))
            {
                //Response.Redirect("~/SessionTimeout.aspx");
                Response.Write("<script>alert('You donot have an access right to this page');window.location.href='../login.aspx';</script>");
            }
            //else if (!Request.Url.ToString().Contains(strTabFile))
            //{
            //    Response.Redirect("~/SessionTimeout.aspx");
            //}
        }
    }
}



