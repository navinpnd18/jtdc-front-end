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
//using System.Reflection;

public partial class Tender_BidTender : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = new Tender();
    List<Tender> listT = new List<Tender>();
    string strRetVal = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    private List<Tender> objList;
    private int category = 6;
    private string NewDirectory;
    private string retVal;
    private string tablemaxid;
    #endregion

    #region Member Function
    private void FillTenderNo()
    {
        // To fill Authorized Tenders
        objTender.Action = "P";
        List<Tender> lstdp = new List<Tender>();
        using (TenderBLClient proxy = new TenderBLClient())
        {
            lstdp = proxy.Fillddlst(objTender);
        }
        ddlTenderNo.DataSource = lstdp;
        ddlTenderNo.DataValueField = "TenderNo";
        ddlTenderNo.DataTextField = "TenderNo";
        ddlTenderNo.DataBind();
        ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

    }
    public void FillWork()
    {
        objTender.Action = "F";
        objTender.TenderNo = ddlTenderNo.SelectedValue;
        List<Tender> lstwdp = new List<Tender>();
        using (TenderBLClient proxy = new TenderBLClient())
        {
            lstwdp = proxy.FillWNddlst(objTender);
        }
        ddlWork.DataSource = lstwdp;
        ddlWork.DataValueField = "TenderId";
        ddlWork.DataTextField = "WorkNo";
        ddlWork.DataBind();
        ddlWork.Items.Insert(0, new ListItem("--SELECT--", "0"));

    }
    //public static DataTable ToDataTable<TSource>(this IList<TSource> data)
    //{
    //    DataTable dataTable = new DataTable(typeof(TSource).Name);
    //    PropertyInfo[] props = typeof(TSource).GetProperties(BindingFlags.Public | BindingFlags.Instance);
    //    foreach (PropertyInfo prop in props)
    //    {
    //        dataTable.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ??
    //            prop.PropertyType);
    //    }

    //    foreach (TSource item in data)
    //    {
    //        var values = new object[props.Length];
    //        for (int i = 0; i < props.Length; i++)
    //        {
    //            values[i] = props[i].GetValue(item, null);
    //        }
    //        dataTable.Rows.Add(values);
    //    }
    //    return dataTable;
    //}  
    protected void GetTender()
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "GT";
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            objTender.TenderId = int.Parse(ddlWork.SelectedValue);
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewBidderDocs(objTender);
            }
            if (objList.Count > 0)
            {
                
                foreach (var item in objList)
                {

                    hiddnTenderNo.Value = item.TenderNo.ToString();
                    hiddnBidId.Value = item.BidId.ToString();
                    hiddnGenDocuSts.Value = item.GenUploadDocReq.ToString();
                    txtEMDAMt.Text = item.EMD.ToString();
                    txtBOQAmt.Text = item.CostofBOQ.ToString();
                    txtEMDAMt.Enabled = false;
                    txtBOQAmt.Enabled = false;
                    if (item.FinishStatus != 0)
                    {
                        btnSubmit.Enabled = true;
                    }
                    else
                    {
                        btnSubmit.Enabled = false;
                    }
                }
            }
           
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
    }
    protected void FillGrid()
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "B";
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            objTender.TenderId = int.Parse(ddlWork.SelectedValue);
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewBidderDocs(objTender);
            }
            if (objList.Count > 0)
            {
                ViewState["DOCLIST"] = objList;
                grdDocs.DataSource = objList;// ViewState["DOCLIST"].ToString();
                //btnFinish.Visible = true;
               
            }
            else
            {
                grdDocs.DataSource = null;
                //btnFinish.Visible = false;
            }
            grdDocs.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
    }
    protected void FillGenericGrid()
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "VG";
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            objTender.TenderId = int.Parse(ddlWork.SelectedValue);
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewBidderDocs(objTender);
            }
            if (objList.Count > 0)
            {
                
                grdGenDocu.DataSource = objList;// ViewState["DOCLIST"].ToString();
                //btnFinish.Visible = true;
                
            }
            else
            {
                grdGenDocu.DataSource = null;
                //btnFinish.Visible = false;
            }
            grdGenDocu.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
    }
    private string SaveData(int p, decimal amount)
    {
        try
        {
            objTender.Action = "C";
            objTender.TenderId = int.Parse(ddlWork.SelectedValue);
            if (p == 1)
                objTender.EMD = decimal.Parse(txtEMDAMt.Text);
            else
                objTender.CostofBOQ = decimal.Parse(txtBOQAmt.Text);
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.ManageBidderDocs(objTender);
            }
        }
        catch (Exception ex)
        {
            objTender = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
        }
        finally { objTender = null; objList = null; }
        return retVal;
    }
    private void paymentStatus(string Message)
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "D";
            objTender.TenderId = int.Parse(ddlWork.SelectedValue);
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            objList = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewBidderDocs(objTender);
            }
            if (objList.Count > 0)
            {
                if (objList[0].EMDStatus == 1)
                {
                    btnPayEMD.Enabled = false;
                    btnPayEMD.Text = "Paid";
                }
                if (objList[0].BOQStatus == 1)
                {
                    btnPayBOQ.Enabled = false;
                    btnPayBOQ.Text = "Paid";
                }
                if (Message != "NOMSG")
                {
                    if (btnPayEMD.Text == "Paid" && btnPayBOQ.Text == "Paid")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + Message + "');", true);
                    }
                    else
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location.replace(window.location.href);", true);

                    }
                }
            }
        }
        catch (Exception ex)
        { }

    }

    private string DettachDocu(int GenDocuId)
    {
        string strRetval = "";
        objTender = new Tender();
        try
        {
            
            objTender.Action = "DG";
            objTender.intGenDocuId = GenDocuId;
            //----------------------requestId----------------------------------
           
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.ManageBidderDocs(objTender);
            }
            //}

            string[] rtnVal = new string[2];
            rtnVal = retVal.Split(',');
             string  message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
           
        }
        catch (Exception ex)
        {
            objTender = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
        }
        finally { objTender = null; }
        return retVal;
    }
    private void SubmitForm(int bidid)
    {
        string strRetval = "";
        objTender = new Tender();
        try
        {

            objTender.Action = "STF";
            objTender.BidId = bidid;
            //----------------------requestId----------------------------------

            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.ManageBidderDocs(objTender);
            }
            //}

            string[] rtnVal = new string[2];
            rtnVal = retVal.Split(',');
            string message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);

        }
        catch (Exception ex)
        {
            objTender = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
        }
        finally { objTender = null; }
        
    }
    //private string MakeDirectory()
    //{
    //    try
    //    {
    //        string strFilePath = string.Empty;
    //        NewDirectory = Server.MapPath("~/Tender/TenderFiles/");
    //        // Check if directory exists
    //        if (!System.IO.Directory.Exists(NewDirectory))
    //        {
    //            // Create the directory.
    //            System.IO.Directory.CreateDirectory(NewDirectory);
    //        }

    //        if (FupFile.HasFile)
    //        {
    //            using (CommonBLClient proxy = new CommonBLClient())
    //            {
    //                retVal = proxy.GetMaxUploadId("A").ToString();
    //            }
    //            //retVal = "130";
    //            tablemaxid = retVal + Path.GetExtension(FupFile.FileName);
    //            strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
    //            if (File.Exists(strFilePath))
    //            {
    //                File.Delete(strFilePath);
    //            }
    //            FupFile.PostedFile.SaveAs(strFilePath);
    //            //ObjProperty.WBWMApproval = strlPageName;
    //        }
    //        else
    //        {
    //            retVal = "";
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        Response.Write("<script>alert('" + ex.Message + "')</script>");
    //    }
    //    return retVal;
    //}
    //private void addMoreBOQ()
    //{
    //    objTender = new Tender();
    //    if (ViewState["DOCLIST"] != null)
    //    {
    //        objList = (List<Tender>)ViewState["DOCLIST"];
    //        if (MakeDirectory() == "")
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
    //            return;
    //        }
    //        objTender.TenderId = int.Parse(ddlWork.SelectedValue);
    //        objTender.UploadFile = tablemaxid;
    //        objTender.FilesName = txtFileName.Text.Trim();
    //        var PNo = objList.Where(P => P.SeqNo == txtFileName.Text.Trim());
    //        if (PNo.Count<Tender>() > 0)
    //        {
    //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtFileName.ClientID + "').focus();alert('Duplicate Document Name!');", true);
    //        }
    //        else
    //        {
    //            objList.Add(objTender);
    //            ClearFields();
    //        }

    //        ViewState["DOCLIST"] = objList;
    //        grdDocs.DataSource = objList;
    //        grdDocs.DataBind();
    //        if (objList.Count > 0)
    //        {
    //            btnFinish.Visible = true;
    //        }
    //        else
    //        {
    //            btnFinish.Visible = false;
    //        }
    //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + lbtnAddMore.ClientID + "').focus();", true);
    //    }
    //    else
    //    {
    //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Documents", true);
    //    }
    //}

    //private void ClearFields()
    //{
    //    txtFileName.Text = "";
    //}

    private string SaveData(int finishStatus)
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
            objTender.TenderId = int.Parse(ddlWork.SelectedValue);
            objTender.TenderList = (List<Tender>)ViewState["DOCLIST"];
            objTender.BidId = int.Parse(hdnBidId.Value);
            objTender.FinishStatus = finishStatus;
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.ManageBidderDocs(objTender);
            }
            //}
        }
        catch (Exception ex)
        {
            objTender = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
        }
        finally { objTender = null; objList = null; }
        return retVal;
    }
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Session Expired!');window.location='BidderLogin.aspx';", true);
        }
        hypTend.NavigateUrl = "viewTenderDocument.aspx?Tid=" + Request.QueryString["Tid"] + "&TName=" + Request.QueryString["TName"];
        hypBid.NavigateUrl = "#";
        hypMand.NavigateUrl = "uploadMandatoryDocu.aspx?Tid=" + Request.QueryString["Tid"] + "&TName=" + Request.QueryString["TName"];
        if (!IsPostBack)
        {
            FillTenderNo();
            objList = new List<Tender>();
            ViewState["DOCLIST"] = objList;
            if (!string.IsNullOrEmpty(Request.QueryString["RequestId"]))
            {
                hiddnintRequestId.Value = Request.QueryString["RequestId"];
            }
            if (!string.IsNullOrEmpty(Request.QueryString["BidderId"]))
            {
                hiddnintBidderId.Value = Request.QueryString["BidderId"];
            }
            if (!string.IsNullOrEmpty(Request.QueryString["Tid"]))
            {
                hidnTenderId.Value = Request.QueryString["Tid"];

                ddlTenderNo.SelectedValue = Request.QueryString["TName"];
                FillWork();
                ddlWork.SelectedValue = Request.QueryString["Tid"];
                ddlTenderNo.Enabled = false;
                ddlWork.Enabled = false;
                FillGrid();
                GetTender();
                paymentStatus("NOMSG");
                FillGenericGrid();
            }

        }
    }
    #endregion

    #region Dropdownlist Event
    protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillWork();
    }
    #endregion

    #region Linkbutton Event
    //protected void lbtnAddMore_Click(object sender, EventArgs e)
    //{
    //    addMoreBOQ();
    //}

    //protected void lbtnDetach_Click(object sender, EventArgs e)
    //{
    //    GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
    //    //DeleteBOQ(row.RowIndex);
    //    if (ViewState["DOCLIST"] != null)
    //    {
    //        ClearFields();
    //        objList = new List<Tender>();
    //        try
    //        {
    //            objList = (List<Tender>)ViewState["DOCLIST"];
    //            objList.RemoveAt(row.RowIndex);
    //            ViewState["DOCLIST"] = objList;
    //            grdDocs.DataSource = objList;
    //            grdDocs.DataBind();
    //        }
    //        catch { objList = null; }
    //        finally { objList = null; }
    //    }
    //}
    #endregion

    #region Grid Events
    protected void grdDocs_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
            System.Web.UI.HtmlControls.HtmlAnchor anchFillDownLoad = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchFillDownLoad");
            HiddenField hiddnUploadFile = (HiddenField)e.Row.FindControl("hiddnUploadFile");
            HiddenField hiddnAttachMntNm = (HiddenField)e.Row.FindControl("hiddnAttachMntNm");
            HiddenField hiddnBOQDocu = (HiddenField)e.Row.FindControl("hiddnBOQDocu");
            string[] strarry = hiddnUploadFile.Value.Split('.');
            if (hiddnBOQDocu.Value != string.Empty)
            {
                e.Row.Cells[2].Text = hiddnAttachMntNm.Value + "." + strarry[1];
            }
            else
            {
                e.Row.Cells[2].Text = "NA";
            }
            //-------------------------Blank Download--------------------------------------------------------

            if (hiddnUploadFile.Value != "")
            {

                //anchView.InnerHtml = hdnFilePath.Value;

                anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Tender/Files/" + hiddnUploadFile.Value;
                
            }
            else
            {
                anchView.HRef = "";
            }

            //-------------------------Fill Download--------------------------------------------------------
            if (hiddnBOQDocu.Value != "")
            {
                anchFillDownLoad.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Tender/TenderFiles/" + hiddnBOQDocu.Value;
               
                
            }

            else
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('First Upload file then download !');", true);
                anchFillDownLoad.HRef = "";
                
            }

            if (hdnBidId.Value == "0")
                hdnBidId.Value = grdDocs.DataKeys[e.Row.RowIndex].Values[1].ToString();
        }
    }




    protected void grdGenDocu_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                System.Web.UI.HtmlControls.HtmlAnchor anchGenDownLoad = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchGenDownLoad");
                LinkButton lnkGenDettach = (LinkButton)e.Row.FindControl("lnkGenDettach");
                HiddenField hiddnvchGenTitle = (HiddenField)e.Row.FindControl("hiddnvchGenTitle");
                HiddenField hidnGenFilenm = (HiddenField)e.Row.FindControl("hidnGenFilenm");

                //HiddenField hiddnBOQDocu = (HiddenField)e.Row.FindControl("hiddnBOQDocu");


                string[] strarry = e.Row.Cells[1].Text.Split('.');
                if (hiddnvchGenTitle.Value != string.Empty)
                {
                    e.Row.Cells[1].Text = hiddnvchGenTitle.Value + "." + strarry[1];
                }

                if (hidnGenFilenm.Value != "")
                {

                    //anchView.InnerHtml = hdnFilePath.Value;

                    anchGenDownLoad.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Tender/TenderFiles/" + hidnGenFilenm.Value;

                }
                else
                {
                    anchGenDownLoad.HRef = "";
                }


            }
        }
    }



    protected void grdGenDocu_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int genDocuId = Convert.ToInt32(grdGenDocu.DataKeys[e.RowIndex].Value);
        DettachDocu(genDocuId);
        FillGenericGrid();

    }




    #endregion

    #region Button Click Events
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    retVal = (string)SaveData(0);
    //    string Message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
    //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location.replace(window.location.href);", true);

    //}
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to Reset?');window.location='TenderInProgress.aspx?linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
    }
    protected void btnFinish_Click(object sender, EventArgs e)
    {
        retVal = (string)SaveData(1);
        string Message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location='RequestBidderView.aspx?linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);

    }

    protected void btnPayBOQ_Click(object sender, EventArgs e)
    {
        retVal = (string)SaveData(2, decimal.Parse(txtBOQAmt.Text.Trim()));
        string Message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
        
        paymentStatus(Message);
        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location.replace(window.location.href);", true);

    }

    protected void btnPayEMD_Click(object sender, EventArgs e)
    {
        retVal = (string)SaveData(1, decimal.Parse(txtEMDAMt.Text.Trim()));
        string Message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
      
        paymentStatus(Message);
        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location.replace(window.location.href);", true);

    }

   


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        
        if (btnPayEMD.Text != "Paid")
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Pay EMD Amount');", true);
            btnPayEMD.Focus();
            return;
        }
        if (btnPayBOQ.Text != "Paid")
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Pay BOQ Amount');", true);
            btnPayBOQ.Focus();
            return;
        }

        foreach (GridViewRow row in grdDocs.Rows)
        {
            HiddenField hiddnUploadFile = (HiddenField)row.FindControl("hiddnUploadFile");
            System.Web.UI.HtmlControls.HtmlAnchor anchUpload = (System.Web.UI.HtmlControls.HtmlAnchor)row.FindControl("anchUpload");
            if (hiddnUploadFile.Value == "0" || hiddnUploadFile.Value == "")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Please Upload Bid Document !');", true);
                anchUpload.Focus();
                return;
            }
        }
        if (hiddnGenDocuSts.Value == "1")
        {
            if (grdGenDocu.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Please Upload Generic Document !');", true);
                anchGenDocu.Focus();
                return;
            }
        }
        SubmitForm(Convert.ToInt32( hiddnBidId.Value));



    }
    
    
    #endregion
}