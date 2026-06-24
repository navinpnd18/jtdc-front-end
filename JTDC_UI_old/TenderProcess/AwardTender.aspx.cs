#region Page Info
//**********************************************************************************************
// File Name             : AwardTender.aspx.cs
// Description           : Display Tenders to be Awarded.
// Created by            : Bindeswari Sahoo
// Created on            : 15-Feb-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_AWARDED_TENDER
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


    public partial class AwardTender : System.Web.UI.Page
    {
        #region Member Variable
        // Variable Declaration
        Tender objTender = null;
        CurTender objCurTender = null;
        List<Tender> objList = null;
        string retVal = "";
        public string url = "";
        private int pageSize = 10;
        private int pageIndex = 1;
        private Bidders objBidder;
        List<Bidders> objBidderList = null;
        string AwardedBidderIds = "";
        string RejectedBidderTds = "";
        public string Downloadurl = string.Empty;
        #endregion

        #region Member Functions
        private void FillGrid(int pageIndex)
        {
            try
            {
                // Fill List of Tender to be Awarded.
                objTender = new Tender();
                objTender.Action = "V";
                objTender.BidType = int.Parse(ddlType.SelectedValue);
                objTender.PageNo = pageIndex;
                objTender.PageSize =int.Parse(ddlsize.SelectedValue);
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewTenderstobeAwarded(objTender);
                }
                if (objList.Count > 0)
                {
                    grdTender.DataSource = objList;
                    chkList.Visible = true;
                    divPaging.Visible = true;
                    divPagingShow.Visible = true;
                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(objList[0].TotCount, pageSize, pageIndex);
                    ShowPageIndex(pageIndex, int.Parse(ddlsize.SelectedValue), objList[0].TotCount);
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
            //catch (FaultException<CustomFault> ex)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            //}
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objTender = null;
                // objList is used in row databound event.
            }
        }
        private void FillVendors(int TenderId)
        {
            try
            {
                // Fill Vender/Bidder List have made payment for the Tender.
                objBidder = new Bidders();
                objBidder.Action = "B";
                objBidder.BidCategory = int.Parse(ddlType.SelectedValue);
                objBidder.TendId = TenderId;
                objBidder.PageNo = pageIndex;
                objBidder.PageSize = 10;
                objBidderList = new List<Bidders>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objBidderList = proxy.ViewAwardTender(objBidder);
                }
                if (objBidderList.Count > 0)
                {
                    grdVendors.DataSource = objBidderList;
                }
                else
                {
                    grdVendors.DataSource = null;
                }
                grdVendors.DataBind();
            }
            //catch (FaultException<CustomFault> ex)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            //}
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objBidder = null;
                objBidderList = null;
            }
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
                // To fill Tender details.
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
            //catch (FaultException<CustomFault> ex)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            //}
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objTender = null;
                objList = null;
            }
        }
        private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
        {
            // Display Page number.
            litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
            litTotalRecord.Text = totalRecords.ToString();
            int last = (((pageNumber - 1) * pageSize) + pageSize);
            litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
            hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
        }
        #endregion

        #region Page load
        protected void Page_Load(object sender, EventArgs e)
        {
            // Call Paging
            CallPaging();
            if (!IsPostBack)
            {
                // Fill Awarded Tender details.
                FillGrid(pageIndex);
            }
        }
        #endregion

        #region Button Click Events
        protected void btnShow_Click(object sender, EventArgs e)
        {
            // Fill List of Tender to be Awarded.
            FillGrid(pageIndex);
        }
        #endregion

        #region CheckBox List Event
        protected void chkList_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Display Column on Gridview.
            ShowGirdCol();
        }
        #endregion

        #region LinkButton Events
        protected void lbtnD_Click(object sender, EventArgs e)
        {
            // Show Tender details pop up.
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            TenderDetails(int.Parse(grdTender.DataKeys[row.RowIndex].Values[0].ToString()));
            popup.Show();
        }
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageIndex = uclPager.CurrentClickedIndex;
            FillGrid(pageIndex);
        }
        protected void lbtnAward_Click(object sender, EventArgs e)
        {
            // Show pop up to Award/Reject Tender.
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            hdnTenderId.Value = grdTender.DataKeys[row.RowIndex].Values[0].ToString();
            FillVendors(int.Parse(hdnTenderId.Value));
            AwardPopUp.Show();
        }
        protected void lbtnShowDoc_Onclick(object sender, EventArgs e)
        {
            // Display Document Details.
            try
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
            }
            //catch (FaultException<CustomFault> ex)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            //}
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objTender = null;
                objList = null;
            }
            popupShow.Show();

        }
        #endregion

        #region Button Click Event
        protected void btnAward_Click(object sender, EventArgs e)
        {
            // Save Tender Awarded/Rejected.
            try
            {
                // Get List of Bidders/Venders ids separated by ','
                foreach (GridViewRow row in grdVendors.Rows)
                {
                    if (((CheckBox)row.FindControl("chkSelect")).Checked)
                    {
                        AwardedBidderIds += grdVendors.DataKeys[row.RowIndex].Value + ",";
                    }
                    else
                    {
                        RejectedBidderTds += grdVendors.DataKeys[row.RowIndex].Value + ",";
                    }
                }
                objBidder = new Bidders();
                objBidder.Action = "A";
                objBidder.BidCategory = int.Parse(ddlType.SelectedValue);
                objBidder.TendId = int.Parse(hdnTenderId.Value);
                objBidder.AwardedeBidderIds = AwardedBidderIds.Trim(',');
                objBidder.RejectedBidderIds = RejectedBidderTds.Trim(',');
                objBidder.AwardedRemarks = txtQRemarks.Text.Trim();
                objBidder.RejectedRemarks = txtRRemarks.Text.Trim();
                objBidder.CreatedBy = int.Parse(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageAwardTender(objBidder);
                }
                //lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                //MsgPopUp.Show();
                switch (retVal)
                {
                    case "1":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                        FillGrid(pageIndex);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }

            }
            //catch (FaultException<CustomFault> ex)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            //}
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objBidder = null;
            }
        }
        #endregion

        #region Dropdown List Event
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Display selected no. of records 
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGrid(pageIndex);
        }
        #endregion

        #region Gridview Events
        protected void grdTender_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Show Award button visible if EMD and BOQ View against Tender has been Completed in previous page.
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (objList[e.Row.RowIndex].EMDStatus == 1 && objList[e.Row.RowIndex].BOQStatus == 1 && objList[e.Row.RowIndex].WithdrawStatus == 0 && ((HiddenField)e.Row.FindControl("hdnStatus")).Value=="0")
                {
                    ((LinkButton)e.Row.FindControl("lbtnAward")).Visible = true;
                    ((Label)e.Row.FindControl("lblAward")).Visible = false;
                }
                else if (((HiddenField)e.Row.FindControl("hdnStatus")).Value == "1" )
                {
                    ((LinkButton)e.Row.FindControl("lbtnAward")).Visible = false;
                    ((Label)e.Row.FindControl("lblAward")).Visible = true;
                }
                else
                {
                    ((LinkButton)e.Row.FindControl("lbtnAward")).Visible = false;
                    ((Label)e.Row.FindControl("lblAward")).Visible = false;
                }
            }
        }
        protected void grdShowDoc_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // If file available then only download link will be available otherwise only file name will display. 
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //System.Web.UI.HtmlControls.HtmlAnchor ancDwld = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancDwld");
                //Label lblFile = (Label)e.Row.FindControl("lblFile");
                LinkButton ancDwld = (LinkButton)e.Row.FindControl("DownloadLnk");
                if (ancDwld.CommandName != "")
                {
                    ancDwld.Visible = true;
                    //lblFile.Visible = false;
                   // ancDwld.InnerHtml = lblFile.Text;
                    //ancDwld.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/TenderProcess/TFileUpload/" + lblFile.Text;
                }
                else
                {
                    ancDwld.Visible = false;
                   // lblFile.Visible = true;
                }
            }
        }
        protected void Download_Click(object sender, EventArgs e)
        {
            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;
            LinkButton lblFile = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");

            Downloadurl = "../Download.ashx?fid=" + lblFile.CommandName + "&fnm=TenderProcess/TFileUpload&TIC=1&GUIDSTR=" + GUIDSTR;
                Response.Redirect(Downloadurl);
            
        }

        #endregion
    }
