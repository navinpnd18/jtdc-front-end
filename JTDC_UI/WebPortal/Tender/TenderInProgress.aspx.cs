using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

public partial class WebPortal_Tender_TenderInProgress : System.Web.UI.Page
{
    #region Member Variable
    Tender objTender = null;
    List<Tender> objList = null;
    string retVal = "";
    public string url = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    #endregion

    #region Member Function
    private void FillGrid(int BidderId)
    {
        try
        {
            objTender = new Tender();
            objTender.Action = "B";
            objTender.CreatedBy = BidderId;
            objList = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.NewTender(objTender);
            }
            if (objList.Count > 0)
            {
                grdTender.DataSource = objList;
                //divPaging.Visible = true;
                //divPagingShow.Visible = true;
                //hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                //uclPager.AddPageLinks(objList[0].TotalCount, pageSize, pageIndex);
                //ShowPageIndex(pageIndex, int.Parse(ddlsize.SelectedValue), objList[0].TotalCount);
            }
            else
            {
                grdTender.DataSource = null;
                //divPaging.Visible = false;
                //divPagingShow.Visible = false;
            }
            grdTender.DataBind();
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
    //protected void paginationLink_Click(object sender, EventArgs e)
    //{
    //    //When link is clicked, set the pageIndex from user control property
    //    pageIndex = uclPager.CurrentClickedIndex;
    //    FillGrid(pageIndex);
    //}
    //private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
    //{

    //    litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
    //    litTotalRecord.Text = totalRecords.ToString();
    //    int last = (((pageNumber - 1) * pageSize) + pageSize);
    //    litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
    //    hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
    //}

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Session Expired!');window.location='BidderLogin.aspx';", true);
        }
        //CallPaging();
        if (!IsPostBack)
        {
            FillGrid(int.Parse(Session["UserId"].ToString()));
        }
    }

    protected void lbtnRequest_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            hdnTenderId.Value = grdTender.DataKeys[row.RowIndex].Value.ToString();
            popup.Show();
        }
        catch (Exception ex)
        { 
        
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            // Assign property Values
            objTender = new Tender();
            objTender.Action = "A";
            objTender.TenderId = int.Parse(hdnTenderId.Value.Trim());
            //ViewState["TenNo"] = txtTenderNo.Text.Trim();
            objTender.BidId = int.Parse(Session["UserId"].ToString());
            objTender.TenderRequstFrom = txtDate.Text.Trim();
            objTender.Description = txtdesc.Text.Trim();
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient Proxy = new TenderBLClient())
            {
                retVal = Proxy.ManageNewTender(objTender);
            }
            switch (retVal)
            {
                case "1":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                    txtDate.Text = "";
                    txtdesc.Text = "";
                    popup.Show();
                    break;
                default:
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                    popup.Show();
                    break;
            }
        }
        catch (Exception ex)
        { }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        txtDate.Text = "";
        txtdesc.Text = "";
        popup.Show();
    }
    protected void grdTender_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hiddnintBidderId = (HiddenField)e.Row.FindControl("hiddnintBidderId");
            HiddenField hiddnintRequestId = (HiddenField)e.Row.FindControl("hiddnintRequestId");
            ////((HiddenField)e.Row.FindControl("hdnBidStatus")).Value = objList[e.Row.RowIndex].Status.ToString();
            //if (((HiddenField)e.Row.FindControl("hdnBidId")).Value == "1")
            //{
            //    // Tender Requested.
            //    ((LinkButton)e.Row.FindControl("lbtnRequest")).Visible = false;
            //    //((Label)e.Row.FindControl("lblRequest")).Visible = true;
            //    //((HyperLink)e.Row.FindControl("hypBid")).Visible = true;
            //    if (((HiddenField)e.Row.FindControl("hdnBidStatus")).Value == "1")
            //    {
            //        // Document Submitted.
            //        ((HyperLink)e.Row.FindControl("hypBid")).Visible = false;
            //        //((Label)e.Row.FindControl("lblBid")).Visible = true;
            //        if (((HiddenField)e.Row.FindControl("hdnPayStatus")).Value == "1")
            //        {
            //            // EMD & BOQ Paid
            //            ((HyperLink)e.Row.FindControl("hypPay")).Visible = false;
            //            //((Label)e.Row.FindControl("lblPay")).Visible = true;
            //        }
            //        else
            //        {
            //            // EMD & BOQ Not Paid
            //            ((HyperLink)e.Row.FindControl("hypPay")).Visible = true;
            //            //((Label)e.Row.FindControl("lblPay")).Visible = false;
            //        }
            //    }
            //    else
            //    {
            //        // Document Submission not Completed.
            //        ((HyperLink)e.Row.FindControl("hypBid")).Visible = true;
            //        //((Label)e.Row.FindControl("lblBid")).Visible = false;
            //        ((HyperLink)e.Row.FindControl("hypPay")).Visible = false;
            //        //((Label)e.Row.FindControl("lblPay")).Visible = false;
            //    }

            //}
            //else
            //{
            //    // Tender has not been requested.
            //    ((LinkButton)e.Row.FindControl("lbtnRequest")).Visible = true;
            //    //((Label)e.Row.FindControl("lblRequest")).Visible = false;
            //    ((HyperLink)e.Row.FindControl("hypBid")).Visible = false;
            //    ((HyperLink)e.Row.FindControl("hypPay")).Visible = false;
            //    //((Label)e.Row.FindControl("lblBid")).Visible = false;
            //    //((Label)e.Row.FindControl("lblPay")).Visible = false;
            //}
            ((HyperLink)e.Row.FindControl("hypBid")).NavigateUrl = "BidTender.aspx?Tid=" + grdTender.DataKeys[e.Row.RowIndex].Value + "&TName=" + e.Row.Cells[1].Text.Trim() + "&BidderId=" + hiddnintBidderId.Value.Trim() + "&RequestId=" + hiddnintRequestId.Value.Trim() ;
            //((HyperLink)e.Row.FindControl("hypPay")).NavigateUrl = "Pay.aspx?Tid=" + grdTender.DataKeys[e.Row.RowIndex].Value + "&TName=" + e.Row.Cells[1].Text.Trim() + "&EMD=" + e.Row.Cells[4].Text.Trim() + "&BOQ=" + e.Row.Cells[5].Text.Trim();

        }
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGrid(int.Parse(Session["UserId"].ToString()));
    }
}