using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using TenderProcess;

    public partial class OpenTender : System.Web.UI.Page
    {
        #region Member Variable
        Tender objTender = null;
        CurTender objCurTender = null;
        List<Tender> objList = null;
        Bidders objBidder = null;
        List<Bidders> objBidderList = null;
        string retVal = "";
        public string url = "";
        private int pageSize = 10;
        private int pageIndex = 1;
        #endregion

        #region Member Function
        //private void FillVenders(int pageIndex)
        //{
        //    try
        //    {
        //        objTender = new Tender();
        //        objTender.Action = "E";
        //        objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
        //        objTender.PageNo = pageIndex;
        //        objTender.PageSize = 100;
        //        objList = new List<Tender>();
        //        using (TenderBLClient proxy = new TenderBLClient())
        //        {
        //            objList = proxy.ViewOpenedTender(objTender);
        //        }
        //        if (objList.Count > 0)
        //        {
        //            grdVenders.DataSource = objList;
        //            grdVendersEMD.DataSource = objList;
        //            grdVendorForBOQ.DataSource = objList;
        //        }
        //        else
        //        {
        //            grdVenders.DataSource = null;
        //            grdVendersEMD.DataSource = null;
        //            grdVendorForBOQ.DataSource = null;
        //        }
        //        grdVenders.DataBind();
        //        grdVendersEMD.DataBind();
        //        grdVendorForBOQ.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        //lblMessage.Text = ex.Message;
        //        //MsgPopup.Show();
        //    }
        //}
        private void FillVenders(int pageIndex)
        {
            try
            {
                objBidder = new Bidders();
                objBidder.Action = "C";
                objBidder.TendId = int.Parse(ddlWorkNo.SelectedValue);
                objBidder.PageNo = pageIndex;
                objBidder.PageSize = 100;
                objBidderList = new List<Bidders>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objBidderList = proxy.ViewBidders(objBidder);
                }
                if (objList.Count > 0)
                {
                    grdVenders.DataSource = objBidderList;
                    //grdVendersEMD.DataSource = objBidderList;
                    //grdVendorForBOQ.DataSource = objBidderList;
                }
                else
                {
                    grdVenders.DataSource = null;
                    //grdVendersEMD.DataSource = null;
                    //grdVendorForBOQ.DataSource = null;
                }
                grdVenders.DataBind();
                //grdVendersEMD.DataBind();
                //grdVendorForBOQ.DataBind();
            }
            catch (Exception ex)
            {
                //lblMessage.Text = ex.Message;
                //MsgPopup.Show();
            }
        }
        private void FillEMDnBOQ(int bidderId)
        {
            try
            {
                objBidder = new Bidders();
                objBidder.Action = "B";
                objBidder.TendId = int.Parse(ddlWorkNo.SelectedValue);
                objBidder.PageNo = bidderId;
                //objBidder.PageSize = 100;
                objBidderList = new List<Bidders>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objBidderList = proxy.ViewBidders(objBidder);
                }
                if (objBidderList.Count > 0)
                {
                    grdVendersEMD.DataSource = objBidderList;
                    grdVendorForBOQ.DataSource = objBidderList;
                }
                else
                {
                    grdVendersEMD.DataSource = null;
                    grdVendorForBOQ.DataSource = null;
                }
                grdVendersEMD.DataBind();
                grdVendorForBOQ.DataBind();
            }
            catch (Exception ex)
            {
                //lblMessage.Text = ex.Message;
                //MsgPopup.Show();
            }
        }
        private void FillTender()
        {
            try
            {
                ddlTender.Items.Clear();
                objTender = new Tender();
                objTender.Action = "T";
                objTender.BidType = int.Parse(ddlType.SelectedValue);
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewOpenedTender(objTender);
                }
                if (objList.Count > 0)
                {
                    ddlTender.DataSource = objList;
                    ddlTender.DataTextField = "TENDERNO";
                    ddlTender.DataValueField = "TENDERNO";

                }
                else
                    ddlTender.DataSource = null;
                ddlTender.DataBind();
                ddlTender.Items.Insert(0, new ListItem("-All-", "0"));
            }
            catch (Exception ex)
            { }
        }
        private void FillWorkNo()
        {
            try
            {
                ddlWorkNo.Items.Clear();
                objTender = new Tender();
                objTender.Action = "W";
                objTender.TenderNo = ddlTender.SelectedValue;
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewOpenedTender(objTender);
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
        //private void CallPaging()
        //{

        //    this.uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);

        //    //During all postbacks - Add the pagination links to the page
        //    int tableDataCount = 1;// DatabaseSimulator.GetEmployeesCount(txtEmpName.Text);

        //    string defaultInitialValueForHiddenControl = "Blank Value";
        //    int indexFromPreviousDataRetrieval = 1;
        //    if (!String.Equals(hdnCurrentIndex.Value, defaultInitialValueForHiddenControl))
        //    {
        //        indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
        //    }

        //    //Set property of user control
        //    uclPager.PreviousIndex = indexFromPreviousDataRetrieval;

        //    //Call method in user control
        //    uclPager.PreAddAllLinks(tableDataCount, pageSize, indexFromPreviousDataRetrieval);

        //}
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
                    objList = proxy.ViewOpenedTender(objTender);
                }
                if (objList.Count > 0)
                {
                    lblTenderNo.Text = objList[0].TenderNo;
                    lblWno.Text = objList[0].WorkNo;
                    lblEstcost.Text = objList[0].EstimatedCost.ToString();
                    lblCOT.Text = objList[0].COTDesc.ToString();
                    lblCOB.Text = objList[0].CostofBOQ.ToString();
                    lblEMD.Text = objList[0].EMD.ToString();
                    lblGenOpenDate.Text = objList[0].GenBidOpen.ToString();
                    lblTechOpenDate.Text = objList[0].TechBidOpen.Trim();
                    lblCostOpenDate.Text = objList[0].CostBidOpen.Trim();
                    lblDesc.Text = objList[0].Description.Trim();
                    DetailsDiv.Visible = true;
                }
                else{
                    lblTenderNo.Text = "";
                    lblWno.Text ="";
                    lblEstcost.Text = "";
                    lblCOT.Text = "";
                    lblCOB.Text = "";
                    lblEMD.Text = "";
                    lblGenOpenDate.Text = "";
                    lblTechOpenDate.Text = "";
                    lblCostOpenDate.Text = "";
                    lblDesc.Text = "";
                    DetailsDiv.Visible = false;
                }

            }
            catch (Exception ex)
            { }
        }
        private void EMDAuthorization(int status)
        {
            try
            {
                objCurTender = new CurTender();
                objCurTender.Action = "A";
                objCurTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objCurTender.BidderId = int.Parse(grdVendersEMD.DataKeys[0].Value.ToString());
                objCurTender.Remarks = txtRemarks.Text.Trim();
                objCurTender.EMDAuth = status;
                objCurTender.Disqualify = status-1;
                objCurTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageOpenedTender(objCurTender);
                }
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                MsgPopup.Show();
            }
            catch (Exception ex)
            { }
        }
        private void BOQAuthorization(int status)
        {
            try
            {
                objCurTender = new CurTender();
                objCurTender.Action = "B";
                objCurTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objCurTender.BidderId = int.Parse(grdVendorForBOQ.DataKeys[0].Value.ToString()); ;
                objCurTender.Remarks = txtBOQRemarks.Text.Trim();
                objCurTender.BOQAuth = status;
                objCurTender.Disqualify = status - 1;
                objCurTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageOpenedTender(objCurTender);
                }
                lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                MsgPopup.Show();
                //FillGrid(pageIndex);
            }
            catch (Exception ex)
            { }
        }
        private int CheckTenderOpenStatus()
        {
            objList = new List<Tender>();
            try
            {
                objTender = new Tender();
                objTender.Action = "C";
                objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
               
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewOpenedTender(objTender);
                }
                
            }
            catch (Exception ex)
            { }
            return objList[0].TotCount;
        }
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillTender();
                DetailsDiv.Visible = false;
            }
        }
        #endregion

        #region DropdownList Events
        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillTender();
        }
        protected void ddlTender_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillWorkNo();
        }
        #endregion

       
        #region Button Events
        protected void btnShow_Click(object sender, EventArgs e)
        {
            if (CheckTenderOpenStatus() == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Tender has not been opened by all Committee Members!');", true); return;
            }

            TenderDetails(int.Parse(ddlWorkNo.SelectedValue));
            FillVenders(pageIndex);
        }
        protected void lbtnEMD_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            FillEMDnBOQ(int.Parse(grdVenders.DataKeys[row.RowIndex].Values[0].ToString()));
            EMDPopup.Show();
        }
        protected void lbtnBOQ_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            FillEMDnBOQ(int.Parse(grdVenders.DataKeys[row.RowIndex].Values[0].ToString()));
            BOQPopup.Show();
        }
        protected void lbtnDisqualify_Click(object sender, EventArgs e)
        {
            DisqualifyPopup.Show();
        }
        //protected void lbtnShowDoc_click(object sender, EventArgs e)
        //{
        //    EMDPopup.Show();
        //}
        protected void btnAuthEMD_Click(object sender, EventArgs e)
        {
            EMDAuthorization(1);
        }
        protected void btnEMDRejected_Click(object sender, EventArgs e)
        {
            EMDAuthorization(2);
        }
        protected void btnAuthBOQ_Click(object sender, EventArgs e)
        {
            BOQAuthorization(1);
        }
        protected void btnRejectBOQ_Click(object sender, EventArgs e)
        {
            BOQAuthorization(2);
        }
        protected void btnBOQReset_Click(object sender, EventArgs e)
        {
            txtBOQRemarks.Text = "";
            BOQPopup.Show();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtRemarks.Text = "";
            EMDPopup.Show();
        }
        protected void btnDisReset_Click(object sender, EventArgs e)
        {
            txtDisRemarks.Text = "";
        }
        protected void btnDisqualify_Click(object sender, EventArgs e)
        {
            try
            {
                objCurTender = new CurTender();
                objCurTender.Action = "D";
                objCurTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objCurTender.BidderId = 205;
                objCurTender.Remarks = txtDisRemarks.Text.Trim();
                objCurTender.Disqualify = 1;
                objCurTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.ManageOpenedTender(objCurTender);
                }
                //lblMessage.Text = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                //MsgPopup.Show();
                //FillGrid(pageIndex);
            }
            catch (Exception ex)
            { }
        }
        #endregion

        protected void lbtnShowDoc_Onclick(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                objTender = new Tender();
                objTender.Action = "B";
                objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objTender.CreatedBy = int.Parse(grdVenders.DataKeys[row.RowIndex].Value.ToString());
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewBidderDocs(objTender);
                }
                if (objList.Count > 0)
                {
                    grdShowDoc.DataSource = objList;
                }
                else grdShowDoc.DataSource = null;
                grdShowDoc.DataBind();
                popupShow.Show();
                //DisqualifyPopup.Hide();
                //EMDPopup
            }
            catch (Exception ex)
            { }
        }
        protected void grdShowDoc_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                System.Web.UI.HtmlControls.HtmlAnchor ancDwld = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancDwld");
                Label lblFile = (Label)e.Row.FindControl("lblFile");
                if (e.Row.Cells[2].Text != "")
                {
                    ancDwld.Visible = true;
                    lblFile.Visible = false;
                    ancDwld.InnerHtml = lblFile.Text;
                    ancDwld.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/TenderProcess/TFileUpload/" + lblFile.Text;
                }
                else
                {
                    ancDwld.Visible = false; lblFile.Visible = true;
                }
            }
        }

    }
