using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;
using System.Globalization;
using System.IO;
using CommonService;

public partial class Tender_ViewBOQCreate : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = null;
    List<Tender> objList = null;
    private int pageSize = 10;
    private int pageIndex = 1;
    private int state = 0;
    string retVal = "";
    private string NewDirectory;
    private string tablemaxid;
    string documentIds = "";
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlTenderNo.Focus();
            fillTender();
            FillGrid(pageIndex);
            UpdateDoc.Visible = false;
            //btnDelete.Visible = false;
            //divPaging.Visible = false;
            //divPagingShow.Visible = false;
        }
    }

    #region Member Functions
    private void fillTender()
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "T";
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.FillCommonDropdown(objTender);
            }
            if (objList.Count > 0)
            {
                ddlTenderNo.DataSource = objList;
                ddlTenderNo.DataTextField = "TenderNo";
                ddlTenderNo.DataValueField = "TenderNo";
            }
            else
                ddlTenderNo.DataSource = null;
            ddlTenderNo.DataBind();
            ddlTenderNo.Items.Insert(0, new ListItem("-Select-", "0"));
        }
        catch (Exception ex)
        { }
    }
    private void fillWork()
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "W";
            objTender.TenderNo = ddlTenderNo.SelectedValue;
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.FillCommonDropdown(objTender);
            }
            if (objList.Count > 0)
            {
                ddlWorkNo.DataSource = objList;
                ddlWorkNo.DataTextField = "WorkNo";
                ddlWorkNo.DataValueField = "TenderId";
            }
            else
                ddlWorkNo.DataSource = null;
            ddlWorkNo.DataBind();
            ddlWorkNo.Items.Insert(0, new ListItem("-Select-", "0"));
        }
        catch (Exception ex)
        { }
    }
    protected void FillGrid(int pageIndex)
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "V";
            objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
            objTender.PageNo = pageIndex;
            objTender.PageSize = int.Parse(ddlsize.SelectedValue);
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            objTender.AttachMntCatId = 6;
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewUploadBOQ(objTender);
            }
            grdDocs.DataSource = objList;
            grdDocs.DataBind();
            if (grdDocs.Rows.Count > 0)
            {
                btnDelete.Visible = true;
                divPaging.Visible = true;
                divPagingShow.Visible = true;
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(objList[0].TotalCount, pageSize, pageIndex);
                ShowPageIndex(pageIndex, int.Parse(ddlsize.SelectedValue), objList[0].TotalCount);
            }
            else
            {
                btnDelete.Visible = false;
                divPaging.Visible = false;
                divPagingShow.Visible = false;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }

    }
    private void CallPaging()
    {

        this.uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);

        //During all postbacks - Add the pagination links to the page
        int tableDataCount = 1;// DatabaseSimulator.GetEmployeesCount(txtEmpName.Text);

        string defaultInitialValueForHiddenControl = "Blank Value";
        int indexFromPreviousDataRetrieval = 1;
        if (!String.Equals(hdnCurrentIndex.Value, defaultInitialValueForHiddenControl))
        {
            indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
        }

        //Set property of user control
        uclPager.PreviousIndex = indexFromPreviousDataRetrieval;

        //Call method in user control
        uclPager.PreAddAllLinks(tableDataCount, pageSize, indexFromPreviousDataRetrieval);

    }
    private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
    {

        litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
        litTotalRecord.Text = totalRecords.ToString();
        int last = (((pageNumber - 1) * pageSize) + pageSize);
        litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
        hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
    }
    private void DeleteBOQ()
    {
        try
        {
            // To get all selected Ids to be deleted.
            foreach (GridViewRow row in grdDocs.Rows)
            {
                if (((CheckBox)row.FindControl("chkSelectSingle")).Checked)
                {
                    documentIds += grdDocs.DataKeys[row.RowIndex].Value.ToString() + "," + documentIds;
                    retVal = "1";
                }
            }
            if (retVal == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Please select a Record to Delete !');", true);
                return;
            }
            if (!string.IsNullOrEmpty(documentIds))
            {
                // Delete document(s)
                documentIds = documentIds.Trim(',');
                objTender = new Tender();
                objTender.Action = "D";
                objTender.UploadDocIds = documentIds;
                objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.AddUploadDocument(objTender);
                }
                switch (retVal)
                {
                    case "3":
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        FillGrid(pageIndex);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + ex.Message + "');", true);
        }
    }
    private string MakeDirectory()
    {
        try
        {
            string strFilePath = string.Empty;
            NewDirectory = Server.MapPath("~/TenderProcess/TFileUpload/");
            // Check if directory exists
            if (!System.IO.Directory.Exists(NewDirectory))
            {
                // Create the directory.
                System.IO.Directory.CreateDirectory(NewDirectory);
            }

            if (FupFile.HasFile)
            {
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    retVal = proxy.GetMaxUploadId("A").ToString();
                }
                //retVal = "130";
                tablemaxid = retVal + Path.GetExtension(FupFile.FileName);
                strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
                if (File.Exists(strFilePath))
                {
                    File.Delete(strFilePath);
                }
                FupFile.PostedFile.SaveAs(strFilePath);
                //ObjProperty.WBWMApproval = strlPageName;
            }
            else
            {
                if (lblFileName.Text != "")
                    retVal = "1";
                else
                    retVal = "";
            }

        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('" + ex.Message + "')</script>");
        }
        return retVal;
    }
    private void AddBOQDoc()
    {
        string strRetval = "";
        objTender = new Tender();
        try
        {
            //if (ViewState["BOQLIST"] == null || ((List<Tender>)ViewState["BOQLIST"]).Count == 0)
            //{
            //    //txtLicenseNumber.Focus();
            //    strRetval = FupFile.ClientID + ";Please Select BOQ File !";
            //    string[] outValues = strRetval.Split(';');
            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');", true);
            //    outValues = null;
            //}
            //else
            //{
                objTender.Action = "A";
                objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objTender.TenderList = (List<Tender>)ViewState["BOQLIST"];
                objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageUploadBOQ(objTender);
                }
                string Message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Data Updated Successfully!');", true);
                FillGrid(pageIndex);
            //}
        }
        catch (Exception ex)
        {
            objTender = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
        }
        finally { objTender = null; objList = null; }
        //try
        //{

        //    if (MakeDirectory() == "")
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
        //        return;
        //    }
        //    ///Assign Property Values
        //    objTender = new Tender();

        //    objTender.Action = "U";
        //    objTender.UploadDocId = int.Parse(ViewState["Uploadid"].ToString());
        //    objTender.TenderNo = Convert.ToString(ddlTenderNo.SelectedValue);
        //    objTender.WorkNo = Convert.ToString(ddlWorkNo.SelectedValue);
        //    objTender.AttachMntCatId = 6;
        //    objTender.UploadFile = tablemaxid;
        //    objTender.SeqNo = txtSeqNo.Text.ToString();
        //    objTender.AttachMntNm = txtAttachment.Text.ToString();
        //    objTender.Description = txtDesc.Text.ToString();
        //    objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

        //    using (TenderBLClient proxy = new TenderBLClient())
        //    {
        //        retVal = proxy.AddUploadDocument(objTender);
        //    }

        //    switch (retVal)
        //    {
        //        case "2":
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //            FillGrid(0);
        //            cancelBOQ();
        //            break;
        //        default:
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //            break;
        //    }
        //}
        //catch (Exception ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        //}

    }
    private void cancelBOQ()
    {
        UpdateDoc.Visible = false;
        lblFileName.Text = "";
        txtSeqNo.Text = "";
        txtAttachment.Text = "";
        txtDesc.Text = "";
    }
    #endregion

    protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        fillWork();
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGrid(pageIndex);
    }
    #region Linkbutton Event
    protected void lbtnEdit_Click(object sender, EventArgs e)
    {
        UpdateDoc.Visible = true;
        GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
        txtAttachment.Text = row.Cells[2].Text.Trim();
        txtSeqNo.Text = row.Cells[3].Text.Trim();
        txtDesc.Text = row.Cells[5].Text.Trim();
        lblFileName.Text = row.Cells[4].Text.Trim();
        ViewState["Uploadid"] = grdDocs.DataKeys[row.RowIndex].Value;

      
    }
    protected void lbtnUpdate_Click(object sender, EventArgs e)
    {
        objList = new List<Tender>();
        if (MakeDirectory() == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
            return;
        }
        objTender = new Tender();
        objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
        if (FupFile.HasFile) objTender.UploadFile = tablemaxid; else
        objTender.UploadFile = lblFileName.Text;
        objTender.SeqNo = txtSeqNo.Text.Trim();
        objTender.AttachMntNm = txtAttachment.Text.Trim();
        objTender.Description = txtDesc.Text.Trim();
        objList.Add(objTender);
        ViewState["BOQLIST"] = objList;
        AddBOQDoc();
    }
    protected void lbtnCancel_Click(object sender, EventArgs e)
    {
        cancelBOQ();
    }
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property
        pageIndex = uclPager.CurrentClickedIndex;
        FillGrid(pageIndex);
    }
    #endregion

    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGrid(pageIndex);
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        DeleteBOQ();
    }
}