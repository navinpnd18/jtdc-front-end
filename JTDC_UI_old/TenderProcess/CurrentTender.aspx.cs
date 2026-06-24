#region Page Info
//**********************************************************************************************
// File Name             : CurrentTender.aspx.cs
// Description           : To view and open Tenders
// Created by            : Bindeswari Sahoo
// Created on            : 09-FEB-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_CURRENTTENDER_MANAGE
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

    public partial class CurrentTender : System.Web.UI.Page
    {
        #region Member Variable
        Tender objTender = null;
        CurTender objCurTender = null;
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
        private int isComitMember = 0;
        #endregion

        #region Member Function
        private void FillGrid(int pageIndex)
        {
            try
            {
                objTender = new Tender();
                objTender.Action = "V";
                objTender.BidType = int.Parse(ddlType.SelectedValue);
                objTender.PageNo = pageIndex;
                objTender.PageSize = int.Parse(ddlsize.SelectedValue);
                objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewCurrentTender(objTender);
                }
                if (objList.Count > 0)
                {
                    grdTender.DataSource = objList;
                    chkList.Visible = true;
                    divPaging.Visible = true;
                    divPagingShow.Visible = true;
                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    if (ddlsize.SelectedValue != "10")
                    {
                        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
                    }
                    else
                    {
                        pageSize = 10;
                    }
                    uclPager.AddPageLinks(Convert.ToInt32(objList[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objList[0].TotalCount));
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
        private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
        {

            litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
            litTotalRecord.Text = totalRecords.ToString();
            int last = (((pageNumber - 1) * pageSize) + pageSize);
            litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
            hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
        }
        private bool isCommitteeMember(string action, int tendId)
        {
            // Check if logged on user is committee member or not
            try 
            {
                objTender = new Tender();
                objTender.Action = action;
                objTender.TenderId = tendId;
                objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewCurrentTender(objTender);
                }
                
            }
            catch (Exception ex)
            { }
            if (objList.Count > 0)
                return true;
            else
                return false;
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
            
            if (!IsPostBack)
            {
                //if (isCommitteeMember())
                //    isComitMember = 1;
                FillGrid(pageIndex);
               
            }

        }
        #endregion

        #region LinkButton Events
        protected void lbtnD_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            TenderDetails(int.Parse(grdTender.DataKeys[row.RowIndex].Values[0].ToString()));
            popup.Show();
        }
        protected void lbtnOpen_Click(object sender, EventArgs e)
        {
            try
            {

                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                if (((HiddenField)row.FindControl("hdnEmdStatus")).Value == "0" )
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('EMD Amount has not been paid!');", true); return;
                }
                else if (((HiddenField)row.FindControl("hdnBoqStatus")).Value == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('BoQ Amount has not been paid!');", true); return;
                }
                else
                {
                    hdnTNo.Value = grdTender.DataKeys[row.RowIndex].Values[0].ToString();
                    txtOpenTenderNo.Text = row.Cells[1].Text.Trim();
                    txtLineNo.Text = grdTender.DataKeys[row.RowIndex].Values[2].ToString();

                    objTender = new Tender();
                    objTender.Action = "F";
                    objTender.TenderId = int.Parse(grdTender.DataKeys[row.RowIndex].Values[0].ToString());
                    objList = new List<Tender>();
                    using (TenderBLClient proxy = new TenderBLClient())
                    {
                        objList = proxy.ViewCurrentTender(objTender);
                    }
                    if (objList.Count > 0)
                    {
                        txtVenRequested.Text = objList[0].requested.ToString();
                        txtVenRejected.Text = objList[0].rejected.ToString();
                        txtVenReceived.Text = objList[0].received.ToString();
                        txtVenSubmitted.Text = objList[0].submitted.ToString();
                        txtVenWithDraw.Text = objList[0].withdraw.ToString();
                        OpenPopUp.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
           
        }
        protected void lbtnAuth_Onclick(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                hdnTNo.Value = grdTender.DataKeys[row.RowIndex].Values[0].ToString();
                if (grdTender.DataKeys[row.RowIndex].Values[3].ToString() == "0")
                    hdnNoofStatge.Value = "B";
                else if (grdTender.DataKeys[row.RowIndex].Values[3].ToString() == "1")
                    hdnNoofStatge.Value = "C";
                else if (grdTender.DataKeys[row.RowIndex].Values[3].ToString() == "2")
                    hdnNoofStatge.Value = "D";
                AuthPopup.Show();

            }
            catch (Exception ex)
            { }
        }
        protected void lbtnCancel_Onclick(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            hdnTNo.Value = grdTender.DataKeys[row.RowIndex].Values[0].ToString();
            CancelPopup.Show();
        }
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageIndex = uclPager.CurrentClickedIndex;
            FillGrid(pageIndex);
        }
        #endregion

        #region Gridview Events
        protected void grdTender_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //if (((HiddenField)e.Row.FindControl("hdnPayStatus")).Value == "1" && isCommitteeMember("G",int.Parse(grdTender.DataKeys[e.Row.RowIndex].Values[0].ToString()))==true)
                if (((HiddenField)e.Row.FindControl("hdnPayStatus")).Value == "1" && objList[e.Row.RowIndex].GroupId == 1)
                {
                    if (objList[e.Row.RowIndex].commitsetid == 1)
                    {
                        ((LinkButton)e.Row.FindControl("lbtnOpen")).Visible = false;
                        ((Label)e.Row.FindControl("lblOpenStatus")).Visible = true;
                    }
                    else
                    {
                        ((LinkButton)e.Row.FindControl("lbtnOpen")).Visible = true;
                        ((Label)e.Row.FindControl("lblOpenStatus")).Visible = false;
                    }
                }
                else
                {
                    ((LinkButton)e.Row.FindControl("lbtnOpen")).Visible = false;
                    ((Label)e.Row.FindControl("lblOpenStatus")).Visible = false;
                }
            }
        }
        #endregion

        #region Button Click Events
        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGrid(pageIndex);
        }
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                objCurTender = new CurTender();
                objCurTender.Action = "A";
                objCurTender.NoofVenderRequested = int.Parse(txtVenRequested.Text.Trim());
                objCurTender.NoofVenderRejected = int.Parse(txtVenRejected.Text.Trim());
                objCurTender.NoofVenderReceived = int.Parse(txtVenReceived.Text.Trim());
                objCurTender.NoofVenderSubmitted = int.Parse(txtVenSubmitted.Text.Trim());
                objCurTender.NoofVenderWithdraw = int.Parse(txtVenWithDraw.Text.Trim());
                objCurTender.Remarks = txtAuthRemarks.Text.Trim();
                objCurTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                objCurTender.TenderId = int.Parse(hdnTNo.Value);
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageCurrentTender(objCurTender);
                }
                //lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                //MsgPopup.Show();
                FillGrid(pageIndex);
                switch (retVal)
                {
                    case "704":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                        FillGrid(pageIndex);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }
            }
            catch (Exception ex)
            { ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true); }
        }
        protected void btnApprove_Onclick(object sender, EventArgs e)
        {
            try
            {
                objCurTender = new CurTender();
                objCurTender.Action = hdnNoofStatge.Value;
                objCurTender.Remarks = txtAuthRemarks.Text.Trim();
                objCurTender.TenderId = int.Parse(hdnTNo.Value);
                objCurTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageCurrentTender(objCurTender);
                }
                lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                MsgPopup.Show();
                FillGrid(pageIndex);
                //switch (retVal)
                //{
                //    case "705":
                //        lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                //        MsgPopup.Show();
                //        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                //        FillGrid(pageIndex);
                //        break;
                //    default:
                //        lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                //        MsgPopup.Show();
                //        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                //        break;
                //}
            }
            catch (Exception ex)
            { ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true); }

        }
        protected void btnCancelTender_Onclick(object sender, EventArgs e)
        {
            try
            {
                objCurTender = new CurTender();
                objCurTender.Action = "E";
                objCurTender.Remarks = txtCancelRemarks.Text.Trim();
                objCurTender.TenderId = int.Parse(hdnTNo.Value);
                objCurTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageCurrentTender(objCurTender);
                }
                lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                MsgPopup.Show();
                FillGrid(pageIndex);
                //switch (retVal)
                //{
                //    case "705":
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                //        FillGrid(pageIndex);
                //        break;
                //    default:
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                //        break;
                //}
            }
            catch (Exception ex)
            { ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true); }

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
