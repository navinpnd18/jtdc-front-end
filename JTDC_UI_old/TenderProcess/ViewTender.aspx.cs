#region Page Info
//**********************************************************************************************
// File Name             : ViewTender.aspx.cs
// Description           : To View and authorize unapplied Tender
// Created by            : Bindeswari Sahoo
// Created on            : 05-FEB-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_MANAGEUNAPPLIEDTENDER
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using TenderProcess;

    public partial class ViewTender : System.Web.UI.Page
    {

        #region Member Variable
        Tender objTender = null;
        List<Tender> objList = null;
        string retVal = "";
        public string url = "";
        private int pageSize = 10;
        private int pageIndex = 1;
        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }
        public string Downloadurl = string.Empty;
        #endregion

        #region Member Function
        private void FillGrid(int pageInd)
        {
            try
            {
                objTender = new Tender();
                objTender.Action = "V";
                objTender.BidType = int.Parse(ddlType.SelectedValue);
                objTender.PageNo = pageIndex;
                objTender.PageSize = int.Parse(ddlsize.SelectedValue);
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewUnappliedTender(objTender);
                }
                if (objList.Count > 0)
                {
                    grdTender.DataSource = objList;
                    chkList.Visible = true;
                    divPaging.Visible = true;
                    divPagingShow.Visible = true;
                    hdnCurrentIndex.Value = pageInd.ToString(CultureInfo.InvariantCulture);
                    if (ddlsize.SelectedValue != "10")
                    {
                        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
                    }
                    else
                    {
                        pageSize = 10;
                    }
                    uclPager.AddPageLinks(objList[0].TotalCount, pageSize, pageInd);
                    ShowPageIndex(pageInd, int.Parse(ddlsize.SelectedValue), objList[0].TotalCount);
                }
                else
                {
                    chkList.Visible = false;
                    grdTender.DataSource = null;
                    divPaging.Visible = false;
                    divPagingShow.Visible = false;
                }
                grdTender.DataBind();
                ShowGirdCol();
            }
            catch (Exception ex)
            { }
        }
        private void ShowGirdCol()
        {
            if (chkList.Items[0].Selected == true)
                grdTender.Columns[6].Visible = true;
            else
                grdTender.Columns[6].Visible = false;

            if (chkList.Items[1].Selected == true)
                grdTender.Columns[7].Visible = true;
            else
                grdTender.Columns[7].Visible = false;

            if (chkList.Items[2].Selected == true)
                grdTender.Columns[8].Visible = true;
            else
                grdTender.Columns[8].Visible = false;

            if (chkList.Items[3].Selected == true)
                grdTender.Columns[9].Visible = true;
            else
                grdTender.Columns[9].Visible = false;

            if (chkList.Items[4].Selected == true)
                grdTender.Columns[10].Visible = true;
            else
                grdTender.Columns[10].Visible = false;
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
        private void TenderDetails(int TenderId)
        {
            try
            {
                objTender = new Tender();
                objList = new List<Tender>();
                objTender.Action = "V";
                objTender.BidType = 1;
                objTender.TenderId = TenderId;
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewTender(objTender);
                }
                if (objList.Count > 0)
                {
                    txtTenderNo.Text = objList[0].TenderNo;
                    txtTenderDate.Text = objList[0].TenderCreationDate;
                    txtWorkNo.Text = objList[0].WorkNo;
                    lblTYpe.Text = objList[0].TenderType.ToString();
                    txtNoofStages.Text = objList[0].NoofStage.ToString();
                    lblDocCat.Text = objList[0].DocCategory.ToString();
                    txtTenderCalledFor.Text = objList[0].TenderCalledFor.ToString();
                    txtMobileNo.Text = objList[0].MobileNo.Trim();
                    txtEmailId.Text = objList[0].EmailId.Trim();
                    txtPhoneNo.Text = objList[0].PhoneNo.Trim();
                    txtEstimatedCost.Text = objList[0].EstimatedCost.ToString();
                    txtEMD.Text = objList[0].EMD.ToString();
                    txtCostofBOQ.Text = objList[0].CostofBOQ.ToString();
                    txtServiceCharge.Text = objList[0].ServiceCharge.ToString();
                    lblRegion.Text = objList[0].RegionName.ToString();
                    lblCOT.Text = objList[0].COTDesc.ToString();
                    lblMultipleSubmission.Text = objList[0].MulSubmission.ToString();
                    lblGenDoc.Text = objList[0].GenDocReq.ToString();
                    txtDescWork.Text = objList[0].WorkDec.ToString();
                    txtRemarks.Text = objList[0].Remarks.ToString();
                    txtTenderReq.Text = objList[0].TenderRequstFrom.ToString();
                    txtTenderReqTo.Text = objList[0].TenderRequestTo.ToString();
                    txtTenderReqTimeFr.Text = objList[0].RequestTimeFrom.ToString();
                    txtTenderReqTimeTo.Text = objList[0].RequestTimeTo.ToString();
                    txtBOQCreationDate.Text = objList[0].BOQCreation.ToString();
                    txtBOQCreationTime.Text = objList[0].BOQTime.ToString();
                    txtBidDate.Text = objList[0].BidClar.ToString();
                    txtBidTime.Text = objList[0].BidClarTime.ToString();
                    txtTenderClosingDate.Text = objList[0].TenderCreationDate.ToString();
                    txtTenderClosingTime.Text = objList[0].TenderClosingTime.ToString();
                    txtCostBidDate.Text = objList[0].CostBidOpen.ToString();
                    txtCostBidTime.Text = objList[0].CostBidOpenTime.ToString();
                }

            }
            catch (Exception ex)
            { }
        }
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            //ScriptManager1.RegisterAsyncPostBackControl(chkList);
            //UpdatePanel1.Triggers.Add(new AsyncPostBackTrigger
            //{
            //    ControlID = Master.FindControl("chkList").UniqueID
            //});

            if (CommonHelper.GetPostBackControlId(this, "chkList"))
            {

                if (grdTender.Rows.Count > 0)
                {
                    //uclPager.AddPageLinks(tableDataCount, pageSize, pageIndex);
                    uclPager.AddPageLinks(Convert.ToInt32(grdTender.Rows.Count), Convert.ToInt32(ddlsize.SelectedValue), pageIndex);

                }
            }
            else
            {

                CallPaging();
            }
           


            if (!IsPostBack)
            {
               
                if (!string.IsNullOrEmpty(Request.QueryString["TypeId"]))
                    ddlType.SelectedValue = Request.QueryString["TypeId"];
                FillGrid(pageIndex);
            }

        }
        #endregion

        #region LinkButton Events
        protected void lbtnAuth_Onclick(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                objTender = new Tender();
                objTender.Action = "A";
                objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                objTender.TenderNo = row.Cells[1].Text.Trim();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageUnappliedTender(objTender);
                }
                switch (retVal)
                {
                    case "703":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                        FillGrid(pageIndex);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }
            }
            catch (Exception ex)
            { }
        }
        protected void lbtnShowDoc_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            objTender = new Tender();
            objTender.Action = "S";
            objTender.TenderId = int.Parse(grdTender.DataKeys[row.RowIndex].Values[0].ToString());
            objList = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewUnappliedTender(objTender);
            }
            if (objList.Count > 0)
            {
                grdShowDoc.DataSource = objList;
            }
            else grdShowDoc.DataSource = null;
            grdShowDoc.DataBind();
            popupShow.Show();
        }
        protected void lbtnW_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            if (int.Parse(grdTender.DataKeys[row.RowIndex].Values[1].ToString()) == 1)
                Response.Redirect("createSingleBidOpenTender.aspx?TId=" + grdTender.DataKeys[row.RowIndex].Values[0].ToString() + "&linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&TypeId=" + ddlType.SelectedValue + "");
            else if (int.Parse(grdTender.DataKeys[row.RowIndex].Values[1].ToString()) == 2)
                Response.Redirect("createTwoBidOpenTender.aspx?TId=" + grdTender.DataKeys[row.RowIndex].Values[0].ToString() + "&linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&TypeId=" + ddlType.SelectedValue + "");
            else
                Response.Redirect("createThreeBidOpenTender.aspx?TId=" + grdTender.DataKeys[row.RowIndex].Values[0].ToString() + "&linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&TypeId=" + ddlType.SelectedValue + "");
        }
        protected void lbtnD_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            TenderDetails(int.Parse(grdTender.DataKeys[row.RowIndex].Values[0].ToString()));
            popup.Show();
            popupShow.Hide();
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "window.open('ViewCoverTender.aspx?TId=" + grdTender.DataKeys[0].Value.ToString() + "');", true);
            //"ViewCoverTender.aspx?TId=" + grdTender.DataKeys[0].Value.ToString() + "&linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "");
        }
        #endregion

        #region Gridview Events
        protected void grdTender_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lbtnAuth = (LinkButton)e.Row.FindControl("lbtnAuth");
                HiddenField hdnAwrdId = (HiddenField)e.Row.FindControl("hdnAwrdId");
               
                System.Web.UI.HtmlControls.HtmlAnchor anchAdd = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchAdd");
                lbtnAuth.Attributes.Add("onclick", "return confirm('Are you sure you want to Authorize?')");
                // Do not show authorization link after authorization.
                if (((HiddenField)e.Row.FindControl("hdnStatus")).Value == "2")
                {
                    ((LinkButton)e.Row.FindControl("lbtnAuth")).Visible = false;
                    ((LinkButton)e.Row.FindControl("lbtnW")).Visible = false;
                    ((LinkButton)e.Row.FindControl("lbtnShowDocument")).Visible = true;
                
                    //anchAdd.Visible = true;
                   
                }
                else
                {
                    // Make Authorization link disabled, if document has not been uploaded.
                    if (((HiddenField)e.Row.FindControl("hdnUploadStatus")).Value != "0")
                        ((LinkButton)e.Row.FindControl("lbtnAuth")).Visible = true;
                    else
                        ((LinkButton)e.Row.FindControl("lbtnAuth")).Visible = false;
                    ((LinkButton)e.Row.FindControl("lbtnW")).Visible = true;
                    ((LinkButton)e.Row.FindControl("lbtnShowDocument")).Visible = false;
                    //anchAdd.Visible = false;
                }


                //-----if awarded tender then corrigendum will not show----------------------------

                if (hdnAwrdId.Value == "1")
                {
                    anchAdd.Visible = false;
                }

            }
        }
        protected void grdShowDoc_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton ancDwld = (LinkButton)e.Row.FindControl("DownloadLnk");
                //Label lblFile = (Label)e.Row.FindControl("lblFile");
                if (ancDwld.CommandName != "")
                {
                    ancDwld.Visible = true;
                //    lblFile.Visible = false;
                //    ancDwld.InnerHtml = lblFile.Text;
                //    ancDwld.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/TenderProcess/TFileUpload/" + lblFile.Text;
                }
                else
                {
                    ancDwld.Visible = false; 
                    //lblFile.Visible = true;
                }
            }
        }
        #endregion

        #region Button Click Events

        protected void Download_Click(object sender, EventArgs e)
        {
            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;
            LinkButton lblFile = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");

            Downloadurl = "../Download.ashx?fid=" + lblFile.CommandName + "&fnm=TenderProcess/TFileUpload&TIC=1&GUIDSTR=" + GUIDSTR;
            Response.Redirect(Downloadurl);

        }
        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGrid(pageIndex);
        }
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageIndex = uclPager.CurrentClickedIndex;
            FillGrid(pageIndex);
        }
        private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
        {

            litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
            litTotalRecord.Text = totalRecords.ToString();
            int last = (((pageNumber - 1) * pageSize) + pageSize);
            litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
            hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
        }

        #endregion

        #region CheckBox List Event
        protected void chkList_SelectedIndexChanged(object sender, EventArgs e)
        {

            ShowGirdCol();
            //((UpdatePanel)mainContent.FindControl("UpdatePanel1")).Update();
        }
        #endregion

        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGrid(pageIndex);
        }

    }
