#region Page Info
//**********************************************************************************************
// File Name             : BOQDocuUpload.aspx
// Description           : This page is for Upload Bidder BOQ Document 
// Created by            : Subhashree Chinaray
// Created on            :  09/Sep/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TEN_BID_UPLOAD,USP_JTDC_TEN_BID_NEWTENDER
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;
using System.IO;
using CommonService;
using System.Data;

public partial class WebPortal_Tender_BOQDocuUpload : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = new Tender();
    List<Tender> listT = new List<Tender>();
    string strRetVal = "";
    //private int pageSize = 10;
    //private int pageIndex = 1;
    //private List<Tender> objList;
    private int category = 6;
    private string NewDirectory;
    private string retVal;
    private string tablemaxid;
    private string message;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Session Expired!');window.location='BidderLogin.aspx';", true);
        }
        if (!IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["TenderId"]))
            {
                hidnTenderId.Value = Request.QueryString["TenderId"];
            }
            if (!string.IsNullOrEmpty(Request.QueryString["BidderId"]))
            {
                hiddnintBidderId.Value = Request.QueryString["BidderId"];
            }
            if (!string.IsNullOrEmpty(Request.QueryString["BOQDocuId"]))
            {
                hiddnBOQDocuId.Value = Request.QueryString["BOQDocuId"];
            }
        }
    }



    protected void btnUpload_Click(object sender, EventArgs e)
    {
       SaveData();
    }

    #region MemberFunction
    private string MakeDirectory()
    {
        try
        {
            string strFilePath = string.Empty;
            NewDirectory = Server.MapPath("~/Tender/TenderFiles/");
            // Check if directory exists
            if (!System.IO.Directory.Exists(NewDirectory))
            {
                // Create the directory.
                System.IO.Directory.CreateDirectory(NewDirectory);
            }

            if (fileuploadBoqDocu.HasFile)
            {
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    retVal = proxy.GetMaxUploadId("A").ToString();
                }
                //retVal = "130";
                tablemaxid = retVal + Path.GetExtension(fileuploadBoqDocu.FileName);
                strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
                if (File.Exists(strFilePath))
                {
                    File.Delete(strFilePath);
                }
                fileuploadBoqDocu.PostedFile.SaveAs(strFilePath);
                //ObjProperty.WBWMApproval = strlPageName;
            }
            else
            {
                retVal = "";
            }

        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('" + ex.Message + "')</script>");
        }
        //return retVal;
        return tablemaxid;
    }
  

    private void ClearFields()
    {
        txtTitle.Text = string.Empty;

    }



    private string SaveData()
    {
        string strRetval = "";
        objTender = new Tender();
        try
        {
            //if (ViewState["DOCLIST"] == null || ((List<Tender>)ViewState["DOCLIST"]).Count == 0)
            //{
            //    //txtLicenseNumber.Focus();
            //    strRetval = FupFile.ClientID + ";Please Upload Document(s)!";
            //    string[] outValues = strRetval.Split(';');
            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');", true);
            //    outValues = null;
            //}
            //else
            //{
            objTender.Action = "A";
            objTender.TenderId = int.Parse(hidnTenderId.Value);

            objTender.intBOQDocuId = int.Parse(hiddnBOQDocuId.Value);
            objTender.vchTitle = txtTitle.Text;
            objTender.vchUploadFile = MakeDirectory();
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.ManageBidderDocs(objTender);
            }
            //}

            string[] rtnVal = new string[2];
            rtnVal = retVal.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');$('#pageModal').modal('toggle');window.location='ApproveHotelProfile.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            string myscript = "alert('" + message + "');top.hidePageModal({reload:true});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", myscript, true);
        }
        catch (Exception ex)
        {
            objTender = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
        }
        finally { objTender = null;  }
        return retVal;
    }

    #endregion
}