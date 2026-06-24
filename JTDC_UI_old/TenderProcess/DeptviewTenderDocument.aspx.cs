using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using CommonService;
using System.IO;
using TenderProcess;


    public partial class DeptviewTenderDocument : System.Web.UI.Page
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
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (CommonHelper.GetPostBackControlId(this, "ddlTenderNo"))
            //{

            //    if (grvTenderDocs.Rows.Count > 0)
            //    {
            //        //uclPager.AddPageLinks(tableDataCount, pageSize, pageIndex);
            //        uclPager.AddPageLinks(Convert.ToInt32(grvTenderDocs.Rows.Count), Convert.ToInt32(ddlsize.SelectedValue), pageIndex);

            //    }
            //}
            //else
            //{

            //    CallPaging();
            //}


           


            if (!IsPostBack)
            {
                // To fill Tenders and category of documents.
                fillTender();
                fillDocumentCat();
                //fillGrid();
                showButtons(); divPaging.Visible = false;
            }
        }
        #endregion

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
        private void fillDocumentCat()
        {
            try
            {
                objTender = new Tender();
                objTender.Action = "D";
                objTender.TenderNo = ddlTenderNo.SelectedValue;
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.FillCommonDropdown(objTender);
                }
                if (objList.Count > 0)
                {
                    //ddlDocumentType.DataSource = objList;
                    //ddlDocumentType.DataTextField = "DocCategory";
                    //ddlDocumentType.DataValueField = "DocCategoryId";

                    ddlAddAttachCat.DataSource = objList;
                    ddlAddAttachCat.DataTextField = "DocCategory";
                    ddlAddAttachCat.DataValueField = "DocCategoryId";
                }
                else
                    ddlAddAttachCat.DataSource = null;
                //ddlDocumentType.DataBind();
                //ddlDocumentType.Items.Insert(0, new ListItem("-Select-", "0"));

                ddlAddAttachCat.DataBind();
                ddlAddAttachCat.Items.Insert(0, new ListItem("-Select-", "0"));
            }
            catch (Exception ex)
            { }
        }
        private void fillGrid()
        {
            try
            {
                objTender = new Tender();
                objTender.Action = "V";
                objTender.TenderId =int.Parse(ddlWorkNo.SelectedValue);
                objTender.DocCategoryId = int.Parse(ddlDocumentType.SelectedValue);
                objTender.PageNo = 1;
                objTender.PageSize =int.Parse(ddlsize.SelectedValue);
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewTenderDocuments(objTender);
                }
                if (objList.Count > 0)
                {
                    grvTenderDocs.DataSource = objList;
                    divPaging.Visible = true;
                    divPagingShow.Visible = true;
                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(objList[0].TotalCount), int.Parse(ddlsize.SelectedValue), pageIndex);
                    ShowPageIndex(pageIndex, int.Parse(ddlsize.SelectedValue), Convert.ToInt32(objList[0].TotalCount));
                    btnAddendum.Visible = true;
                    btnCorrigendum.Visible = true;
                    //btnApprove.Visible = true;
                    btnReset.Visible = true;
                    //divDocument.Visible = true;
                }
                else
                {
                    grvTenderDocs.DataSource = null;
                    divPaging.Visible = false;
                    divPagingShow.Visible = false;
                    btnAddendum.Visible = false;
                    btnCorrigendum.Visible = false;
                    //btnApprove.Visible = false;
                    btnReset.Visible = false;
                    //divDocument.Visible = false;
                }
                grvTenderDocs.DataBind();
            }
            catch (Exception ex)
            { }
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
        private string CreateTender()
        {
            try
            {
                // Assign property Values
                objTender = new Tender();
                objTender.Action = "C";
                objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objTender.EstimatedCost = decimal.Parse(txtEstimatedCost.Text.Trim());
                objTender.EMD = decimal.Parse(txtEMD.Text.Trim());
                objTender.CostofBOQ = decimal.Parse(txtCostofBOQ.Text.Trim());
                objTender.ServiceCharge = decimal.Parse(txtServiceCharge.Text.Trim());
                objTender.GenUploadDocReq = int.Parse(rbtnGenDoc.SelectedValue);
                objTender.WorkDec = txtDescWork.Text.Trim();
                objTender.TenderRequstFrom = txtTenderReq.Text.Trim();
                objTender.TenderRequestTo = txtTenderReqTo.Text.Trim();
                objTender.RequestTimeFrom = txtTenderReqTimeFr.Text.Trim();
                objTender.RequestTimeTo = txtTenderReqTimeTo.Text.Trim();
                objTender.BOQCreation = txtBOQCreationDate.Text.Trim();
                objTender.BOQTime = txtBOQCreationTime.Text.Trim();
                objTender.BidClar = txtBidDate.Text.Trim();
                objTender.BidClarTime = txtBidTime.Text.Trim();
                objTender.TenderClosingFrom = txtTenderClosingDate.Text.Trim();
                objTender.TenderClosingTime = txtTenderClosingTime.Text.Trim();
                //objTender.GenBidOpen = txtGenBidDate.Text.Trim();
                //objTender.GenBidOpenTime = txtGenBidTime.Text.Trim();
                //objTender.TechBidOpen = txtTechBidDate.Text.Trim();
                //objTender.TechBidOpenTime = txtTechBidTime.Text.Trim();
                objTender.CostBidOpen = txtCostBidDate.Text.Trim();
                objTender.CostBidOpenTime = txtCostBidTime.Text.Trim();
                objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                ////objTender.RefNo = txtRefNo.Text.Trim();
                using (TenderBLClient Bl = new TenderBLClient())
                {
                    // update Tender according to corrigendum.
                    retVal = Bl.ManageTender(objTender);
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                if (retVal == "2")
                {
                    TenderDetails();
                    txtEstimatedCost.Enabled = false;
                    txtEMD.Enabled = false;
                    txtCostofBOQ.Enabled = false;
                    txtServiceCharge.Enabled = false;
                    rbtnGenDoc.Enabled = false;
                    txtDescWork.Enabled = false;
                    txtTenderReq.Enabled = false;
                    txtTenderReqTo.Enabled = false;
                    txtTenderReqTimeFr.Enabled = false;
                    txtTenderReqTimeTo.Enabled = false;
                    txtBOQCreationDate.Enabled = false;
                    txtBOQCreationTime.Enabled = false;
                    txtBidDate.Enabled = false;
                    txtBidTime.Enabled = false;
                    txtTenderClosingDate.Enabled = false;
                    txtTenderClosingTime.Enabled = false;
                    txtCostBidDate.Enabled = false;
                    txtCostBidTime.Enabled = false;
                    uploadDiv.Visible = true;
                    btnUpload.Visible = true;
                    btnCreate.Visible = false;
                }
            }
            catch (Exception ex)
            { }
            return retVal;
        }
        private void TenderDetails()
        {
            try
            {
                objTender = new Tender();
                objList = new List<Tender>();
                objTender.Action = "V";
                objTender.BidType = 1;
                objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewTender(objTender);
                }
                if (objList.Count > 0)
                {
                    txtEstimatedCost.Text = objList[0].EstimatedCost.ToString();
                    txtEMD.Text = objList[0].EMD.ToString();
                    txtCostofBOQ.Text = objList[0].CostofBOQ.ToString();
                    txtServiceCharge.Text = objList[0].ServiceCharge.ToString();
                    rbtnGenDoc.SelectedValue = objList[0].GenUploadDocReq.ToString();
                    txtDescWork.Text = objList[0].WorkDec.ToString();
                    txtTenderReq.Text = objList[0].TenderRequstFrom.ToString();
                    txtTenderReqTo.Text = objList[0].TenderRequestTo.ToString();
                    txtTenderReqTimeFr.Text = objList[0].RequestTimeFrom.ToString();
                    txtTenderReqTimeTo.Text = objList[0].RequestTimeTo.ToString();
                    txtBOQCreationDate.Text = objList[0].BOQCreation.ToString();
                    txtBOQCreationTime.Text = objList[0].BOQTime.ToString();
                    txtBidDate.Text = objList[0].BidClar.ToString();
                    txtBidTime.Text = objList[0].BidClarTime.ToString();
                    txtTenderClosingDate.Text = objList[0].TenderClosingFrom.ToString();
                    txtTenderClosingTime.Text = objList[0].TenderClosingTime.ToString();
                    //txtTechBidDate.Text = objList[0].TechBidOpen.ToString();
                    //txtTechBidTime.Text = objList[0].TechBidOpenTime.ToString();
                    txtCostBidDate.Text = objList[0].CostBidOpen.ToString();
                    txtCostBidTime.Text = objList[0].CostBidOpenTime.ToString();
                    txtRefNo.Text = objList[0].RefNo.ToString();
                }
                btnReset.Text = "Cancel";
                btnUpload.Visible = true;
                uploadDiv.Visible = true;
            }
            catch (Exception ex)
            { }
        }
        private string MakeDirectory(FileUpload fup)
        {
            try
            {
                string strFilePath = string.Empty;
                NewDirectory = Server.MapPath("~/TenderProcess/CorrigendumFiles/");
                // Check if directory exists
                if (!System.IO.Directory.Exists(NewDirectory))
                {
                    // Create the directory.
                    System.IO.Directory.CreateDirectory(NewDirectory);
                }

                if (fup.HasFile)
                {
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        retVal = proxy.GetMaxUploadId("A").ToString();
                    }
                    //retVal = "12";
                    tablemaxid = retVal + Path.GetExtension(fup.FileName);
                    strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
                    if (File.Exists(strFilePath))
                    {
                        File.Delete(strFilePath);
                    }
                    fup.PostedFile.SaveAs(strFilePath);
                    //ObjProperty.WBWMApproval = strlPageName;
                }
                else
                {
                    //if (lblFluphoto.Text != "")
                    //    retVal = "1";
                    //else
                        retVal = "";
                }

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "')</script>");
            }
            return retVal;
        }
        private void AddDocument()
        {
            try
            {

                if (MakeDirectory(fupAddDoc) == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                    return;
                }
                ///Assign Property Values
                //if (Request.QueryString["TNID"] == null)
                //{
                objTender = new Tender();
                objTender.Action = "A";
                //objTender.UploadDocId = 0;
                ////}
                ////else
                ////{
                //    objTender.Action = "U";
                //    objTender.UploadDocId = Convert.ToInt32(Request.QueryString["TNID"]);
                ////}

                objTender.TenderNo = Convert.ToString(ddlTenderNo.SelectedValue);
                objTender.WorkNo = Convert.ToString(ddlWorkNo.SelectedValue);
                objTender.AttachMntCatId = Convert.ToInt16(ddlAddAttachCat.SelectedValue);
                objTender.UploadFile = tablemaxid;
                hdnAddUpFileId.Value = tablemaxid; // Required to map file status.
                objTender.SeqNo = txtAddSeqNo.Text.ToString();
                objTender.AttachMntNm = txtAddAttachName.Text.ToString();
                objTender.Description = txtAddDesc.Text.ToString();
                objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.AddUploadDocument(objTender);
                }

                switch (retVal)
                {
                    case "1":
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        //fillGrid();
                        UploadDoc();
                        break;
                    case "2":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='ViewTndrDoc.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        AddPopUp.Show();
                        break;
                }
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }

        }
        private void UploadDoc()
        {
            try
            {
                if (MakeDirectory(fupAddUpFile) == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                    return;
                }
                ///Assign Property Values
                objTender = new Tender();
                objTender.Action = "A";
                objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objTender.RefNo = txtRefNo.Text.Trim();
                objTender.Remarks = txtAddUpRemarks.Text;
                objTender.FilesName = tablemaxid;
                objTender.FileType = "A";
                objTender.FileId = hdnAddUpFileId.Value;
                objTender.CreatedBy = int.Parse(Session["UserId"].ToString());

                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.UploadCorrigenderDoc(objTender);
                }

                switch (retVal)
                {
                    case "1":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;

                }
                ModifyPopup.Show();
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
        }
        private void showButtons()
        {
            btnAddDocument.Visible = false;
            btnAddendum.Visible = false;
            btnCorrigendum.Visible = false;
            btnReset.Visible = false;
            divPagingShow.Visible = false;
        }
        #endregion

        #region Dropdown List Events
        protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillWork();
        }
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            fillGrid();
        }
        #endregion

        #region Gridview Event
        protected void grvTenderDocs_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (state == 1)
                {
                    ((LinkButton)e.Row.FindControl("lbtnReplace")).Visible = true;
                    ((LinkButton)e.Row.FindControl("lbtnModify")).Visible = false;
                }
                else if (state == 2)
                {
                    ((LinkButton)e.Row.FindControl("lbtnReplace")).Visible = false;
                    ((LinkButton)e.Row.FindControl("lbtnModify")).Visible = true;
                }
                else
                {
                    ((LinkButton)e.Row.FindControl("lbtnReplace")).Visible = false;
                    ((LinkButton)e.Row.FindControl("lbtnModify")).Visible = false;
                }
            }
        }
        #endregion

        #region Linkbutton Event
        protected void lbtnDownLoad_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            string url = Server.MapPath("~/TenderProcess/TFileUpload/" + row.Cells[2].Text.Trim());
            //string url = grdMngDocMis.Rows[index].Cells[13].Text;
            System.IO.FileInfo file = new System.IO.FileInfo(url);
            if (file.Exists)
            {
                Response.Clear();
                Response.AppendHeader("Content-Disposition:", "attachment; filename=" + file.Name);
                Response.AppendHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(file.FullName);
                Response.End();
            }
            else
            {
                lblMessage.Text = "No Files Present!";
                msgPopup.Show();
            }
        }
        protected void lbtnModify_Click(object sender, EventArgs e)
        {
            TenderDetails();
            uploadDiv.Visible = false;
            txtRefNo.Text = "";
            btnUpload.Visible = false;
            txtCorrRemarks.Text = "";
            ModifyPopup.Show();
        }
        protected void lbtnReplace_Click(object sender, EventArgs e)
        {
            txtRepRefNo.Text = "";
            txtRemarks.Text = "";
            txtAddDesc.Text = "";
            txtAddUpRefNo.Text = "";
            txtAddUpRemarks.Text = "";
            ReplacePopup.Show();
        }
        protected void lbtnAddDoc_Click(object sender, EventArgs e)
        {
            txtAddSeqNo.Text = "";
            txtAddAttachName.Text = "";
            AddPopUp.Show();
        }
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageIndex = uclPager.CurrentClickedIndex;
            fillGrid();
        }
        #endregion
        
        #region Button Click Event
        protected void btnShow_Click(object sender, EventArgs e)
        {
            fillGrid();
           
        }
        // For Addendum
        protected void btnAddendum_Click(object sender, EventArgs e)
        {
            state = 1;
            fillGrid();
            btnCorrigendum.Visible = true;
            btnAddDocument.Visible = true;
            btnAddendum.Visible = false;
        }
        //Add Document
        protected void btnAddDocument_Click(object sender, EventArgs e)
        {

            txtAddSeqNo.Text = "";
            txtAddAttachName.Text = "";
            txtAddDesc.Text = "";
            btnAddUploadDoc.Visible = false;
            //AddUploadTbl.Visible = false; 
            AddPopUp.Show();
        }
        protected void btnApprove_Click(object sender, EventArgs e)
        {
            AddDocument();
            AddUploadTbl.Visible = true;
            tblAddDoc.Visible = false;
            btnApprove.Visible = false;
            btnDiscard.Visible = false;
            btnAddUploadDoc.Visible = true;
            AddPopUp.Show();

        }
        protected void btnDiscard_Click(object sender, EventArgs e)
        {

        }
        protected void btnAddUploadDoc_Click(object sender, EventArgs e)
        {
            UploadDoc();
        }
        // For Corrigendum
        protected void btnCorrigendum_Click(object sender, EventArgs e)
        {
            state = 2;
            fillGrid();
            btnAddendum.Visible = false;
            btnCorrigendum.Visible = false;
            btnAddendum.Visible = true;
        }
        protected void btnCreate_Click(object sender, EventArgs e)
        {
            retVal = CreateTender();
            ModifyPopup.Show();
            //switch (retVal)
            //{
            //    case "1":
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='createThreeBidOpenTender.aspx?TenNo=" + txtTenderNo.Text.Trim() + "&TenDt=" + txtTenderDate.Text.Trim() + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
            //        break;
            //    case "2":
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='viewBidOpenTender.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
            //        break;
            //    default:
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
            //        break;
            //}
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                if (MakeDirectory(fupFile) == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                    return;
                }
                ///Assign Property Values
                objTender = new Tender();
                objTender.Action = "A";
                objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objTender.RefNo = txtRefNo.Text.Trim();
                objTender.Remarks = txtCorrRemarks.Text;
                objTender.FilesName = tablemaxid;
                objTender.FileType = "C";
                objTender.CreatedBy = int.Parse(Session["UserId"].ToString());

                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.UploadCorrigenderDoc(objTender);
                }

                switch (retVal)
                {
                    case "1":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        ModifyPopup.Show();
                        break;

                }
                ModifyPopup.Show();
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
        }
        protected void btnFinish_Click(object sender, EventArgs e)
        {
            
        }

        protected void btnTReset_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["TId"]))
            {
                // To cancel Modifications
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='DeptviewTenderDocument.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&type=3';", true);
            }
            else
            {
                // To Reset Fields
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to Reset?');window.location.replace(window.location.href);", true);
            }
        }
        protected void btnOk_Click(object sender, EventArgs e)
        {
            msgPopup.Hide();
            //if (!string.IsNullOrEmpty(Request.QueryString["TId"]))
            //{
            //    // To cancel Modifications
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='DeptviewTenderDocument.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&type=3';", true);
            //}
            //else
            //{
            //    // To Reset Fields
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to Reset?');window.location.replace(window.location.href);", true);
            //}
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            fillGrid();
            btnAddDocument.Visible = false;
            btnAddendum.Visible = true;
            btnCorrigendum.Visible = true;
        }
        #endregion
    }
