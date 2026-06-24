using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using OfficePortal;
using OfficePortal.Kwantify;
using OfficePortal.Login;
using System.Collections.Generic;
using System.Text;
using OfficePortal.Login.Company;
using CSMPDK_3_0;
using OfficePortal.ButtonTabCreation.ButtonTab;
using OfficePortal.ButtonTabCreation;
using System.Web.Services;
using System.Web.Script.Services;
public partial class includes_LeftMenu : System.Web.UI.UserControl
{
    //variable for get the output of  GetAccessRights ()
    string strTabaccess, strBtnaccess = null;
    //------------------------------------------------

    IKwantify objKwantify = Kwantify.getInstance;
    IList<ILoginScreen> objloginlist = new List<ILoginScreen>();
    ILoginScreen objlogin = null;
    ICompanyInfo objComapy = null;
    CommonDLL objComm = new CommonDLL();
    IButtonTabCreate objTabbtncreate = null;
    IManageBtnTabCreation objmngbtntabcreate = null;

    private int tempUser = 0;
    private string glink;
    private string plink = null;
    private string btnURL;
    private string BtnId;

    public string btn;
    public string tab = null;
    private int i = 0;

    DataTable tblButton;
    DataTable tblTab;
    DataView dvw;

    string strconnectionstring = "ConnectionString";
    protected void Page_Load(object sender, EventArgs e)
    {
        //lbltime.Text = DateTime.Now.ToString();

        objmngbtntabcreate = objKwantify.CreateButtonTabCreation();
        objTabbtncreate = objmngbtntabcreate.CreateButtonTab();
        objlogin = objKwantify.CreateLogin();
        objComapy = objlogin.CreateCompany();

        if (!IsPostBack)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("../Login.aspx");
            }
            else
            {
                CreateNodesinULLI();
            }
        }

    }



    /// <summary>
    /// Function Created By Biswaranjan on 7-Sept-2010 to Get type of access of a concern plink(ex:Add,veiw,manage)
    /// </summary>
    /// <param name="Action"></param>
    /// <param name="Buttonid"></param>
    /// <param name="TabAccess"></param>
    private void GetAccessRights(string Action, int Plinkid, int Userid)
    {
        try
        {
            string[] StrAccess = null;
            object[] arr = { "@chr_ActionCode", Action, "@IntPlinkID", Plinkid, "@IntUserid",Userid };
            DbDataReader objDbreader = (DbDataReader)objComm.ExeReader(strconnectionstring, "usp_Tab_Btn_Create", arr);

            if (objDbreader.Read())
            {
                string strReturnval = objDbreader[0].ToString() == DBNull.Value.ToString() ? "" : objDbreader[0].ToString();
                if (strReturnval == "")
                {
                    strReturnval = "blank~space";
                    StrAccess = strReturnval.Split('~');
                    StrAccess[0] = "";
                    StrAccess[1] = "";
                }
                else
                {
                    StrAccess = strReturnval.Split('~');
                }

                strTabaccess = StrAccess[0];
                strBtnaccess = StrAccess[1];
            }
        }
        catch (Exception ex)
        {
            throw new CustomException("Execution Failed", ex);
        }
    }
    
    /// <summary>
    /// Function Modified By Deepak on 7-FEB-2012 to Get Access details from Database
    /// </summary>
    /// <param name=""></param>
    /// <param name=""></param>
    /// <param name=""></param>
    private void CreateNodesinULLI()
    {
        litMenuStr.Text = string.Empty;
        StringBuilder sb = new StringBuilder();

        string strval;
        strval = Session["UserId"].ToString();

        DataSet ds = new DataSet();
        DataTable tblGLink = new DataTable();
        DataTable tblPLink = new DataTable();

        CommonDLL comDll = new CommonDLL();

        object[] arr = {"@P_INT_USER_ID", strval};
  

        ds = comDll.GetDataSet(strconnectionstring, "USP_GET_USER_PERMISSION_BY_ID",arr);
        tblGLink = ds.Tables[1];
        tblPLink = ds.Tables[2];


        if (tblGLink.Rows.Count > 0)
        {
            for (int i = 0; i < tblGLink.Rows.Count; i++)
            {
                sb.Append("<div class=\"glossymenu\">");
                //For display GLINK
                string iconName = tblGLink.Rows[i]["INT_GLINK_ID"].ToString() + ".png"; //"Business.png";            
                string glinkName = tblGLink.Rows[i]["VCH_GLINK_NAME"].ToString();
                string altText = tblGLink.Rows[i]["VCH_GLINK_NAME"].ToString();
                string glinkId = tblGLink.Rows[i]["INT_GLINK_ID"].ToString();
                sb.Append(string.Format("<a href=\"#\" class=\"menuitem submenuheader th_menuitembg\"><Img alt=\"{0}\" src=\"../images/{1}\" border=\"0\" align=\"absmiddle\"> &nbsp;{2} </a>", altText, iconName, glinkName));
                DataView dvw = new DataView();
                dvw = tblPLink.DefaultView;
                dvw.RowFilter = "INT_GLINK_ID='" + tblGLink.Rows[i]["INT_GLINK_ID"].ToString() + "'";
                DataTable tblPLink_Filtered = new DataTable();
                tblPLink_Filtered = dvw.ToTable();
                if (tblPLink_Filtered.Rows.Count > 0)
                {
                    sb.Append(string.Format("<div class=\"submenu\"><ul>"));
                    for (int j = 0; j < tblPLink_Filtered.Rows.Count; j++)
                    {
                        string plinkName, plinkId, pFileName, btnId, tabId, functionid = "";

                        plinkName = tblPLink_Filtered.Rows[j]["VCH_PLINK_NAME"].ToString();
                        plinkId = tblPLink_Filtered.Rows[j]["INT_PLINK_ID"].ToString();

                        tblButton = ds.Tables[3];
                        tblTab = ds.Tables[4];
                        pFileName = CreateURL(glinkId, plinkId);
                        if (pFileName == "")
                        {
                            pFileName = tblPLink_Filtered.Rows[j]["VCH_FILE_NAME"].ToString() + "?linkm=" + glink + "&linkn=" + plink + "&btn=0&tab=0";
                        }

                        btnId = tblPLink_Filtered.Rows[j]["INT_LNKBTN_ID"].ToString();
                        tabId = tblPLink_Filtered.Rows[j]["INT_LNKTAB_ID"].ToString();
                        functionid = tblPLink_Filtered.Rows[j]["INT_FUNCTION_ID"].ToString();
                        string url;
                        if (functionid != "0")
                        {
                            url = "../" + pFileName;
                        }
                        else
                        {
                            url = pFileName;
                        }
                        string name = plinkName;
                        sb.Append(string.Format("<li><a href=\"{0}\">{1} </a></li>", url, name));
                    }

                    sb.Append(string.Format("</ul></div>"));

                }
                sb.Append("</div>");
            }
            litMenuStr.Text = sb.ToString();
        }
    }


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
            DTbtn = GetButtons(strBtnaccess, Convert.ToInt32(plink));
            if (DTbtn.Rows.Count > 0)
            {
                if (Convert.ToInt32(DTbtn.Rows[0].ItemArray[3]) == 1)
                {
                    if (i != 1)
                    {
                        strFrstBtnID = DTbtn.Rows[0].ItemArray[0].ToString();
                        i += 1;
                    }
                    //Code To Get the URL of first tab
                    BtnId = DTbtn.Rows[0].ItemArray[0].ToString();
                    objTabbtncreate.chr_ActionCode = "B";
                    objTabbtncreate.vchTabAccess = strTabaccess;
                    objTabbtncreate.intBtnid = Convert.ToInt32(BtnId);
                    DTtab = objTabbtncreate.GetTab(objTabbtncreate);
                    if (DTtab.Rows.Count > 0)
                    {
                        inttabID = Convert.ToInt32(DTtab.Rows[0].ItemArray[0]);
                        if (DTtab.Rows[0].ItemArray[3].ToString().Contains("?"))
                        {
                            btnURL = DTtab.Rows[0].ItemArray[3].ToString() + "&linkm=" + glink + "&linkn=" + plink + "&btn=" + DTtab.Rows[0].ItemArray[1].ToString() + "&tab=" + inttabID;
                        }
                        else
                        {
                            btnURL = DTtab.Rows[0].ItemArray[3].ToString() + "?linkm=" + glink + "&linkn=" + plink + "&btn=" + DTtab.Rows[0].ItemArray[1].ToString() + "&tab=" + inttabID;
                        }
                    }
                    else
                    {
                        if (DTbtn.Rows[0].ItemArray[2].ToString().Contains("?"))
                        {
                            btnURL = DTbtn.Rows[0].ItemArray[2].ToString() + "&linkm=" + glink + "&linkn=" + plink + "&btn=" + DTbtn.Rows[0].ItemArray[0].ToString() + "&tab=" + inttabID;
                        }
                        else
                        {
                            btnURL = DTbtn.Rows[0].ItemArray[2].ToString() + "?linkm=" + glink + "&linkn=" + plink + "&btn=" + DTbtn.Rows[0].ItemArray[0].ToString() + "&tab=" + inttabID;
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
    private DataTable GetButtons(string strAccess, int intPlinkId)
    {
        DataTable objDt = new DataTable();
        string strField = "";
        string strFilter = "";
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
                dtRow[0] = tblButton.Rows[index]["INT_BUTTON_ID"].ToString();
                dtRow[1] = tblButton.Rows[index]["VCH_BUTTON_NAME"].ToString();
                dtRow[2] = tblButton.Rows[index]["VCH_FILE_NAME"].ToString();
                dtRow[3] = tblButton.Rows[index]["INT_TAB_AVAIL"].ToString();
                objDt.Rows.Add(dtRow);
            }
        }
        return objDt;

    }
}





