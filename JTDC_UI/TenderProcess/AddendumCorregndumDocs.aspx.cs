#region Page Info
//**********************************************************************************************
// File Name             : AddndmCorgndmDocs.aspx.cs
// Description           : Display Addendum/Corrigendum Files.
// Created by            : Bindeswari Sahoo
// Created on            : 01-March-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_UPLOAD_CORRIGENDUM_FILES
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


    public partial class AddendumCorregndumDocs : System.Web.UI.Page
    {
        #region Member Variables
        // Variable Declaration
        Tender objTender = null;
        List<Tender> objList = null;
        private int pageSize = 10;
        private int pageIndex = 1;
        private int state = 0;
        string retVal = "";
        private string NewDirectory;
        private string tablemaxid;
        #endregion

        #region Member Functions
        private void fillTender()
        {
            try
            {
                // Fill All Tenders in dropdown
                objTender = new Tender();
                objTender.Action = "T";
                objList = new List<Tender>();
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
        private void fillWork()
        {
            try
            {
                // To fill work no against Tender.
                objTender = new Tender();
                objTender.Action = "W";
                objTender.TenderNo = ddlTenderNo.SelectedValue;
                objList = new List<Tender>();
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
        private void fillGrid()
        {
            try
            {
                // To fill Addendum/Corrigendum details.
                objTender = new Tender();
                objTender.Action = "V";
                objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objTender.FileType = rbtnList.SelectedValue;
                objTender.PageNo = 1;
                objTender.PageSize = int.Parse(ddlsize.SelectedValue);
                objList = new List<Tender>();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewAddendumorcorrigendum(objTender);
                }
                if (objList.Count > 0)
                {
                    grvTenderDocs.DataSource = objList;
                    divPaging.Visible = true;
                    divPagingShow.Visible = true;
                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(objList[0].TotalCount), int.Parse(ddlsize.SelectedValue), pageIndex);
                    ShowPageIndex(pageIndex, int.Parse(ddlsize.SelectedValue), Convert.ToInt32(objList[0].TotalCount));
                }
                else
                {
                    grvTenderDocs.DataSource = null;
                    divPaging.Visible = false;
                    divPagingShow.Visible = false;
                }
                grvTenderDocs.DataBind();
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
            // Display page numbers.
            litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
            litTotalRecord.Text = totalRecords.ToString();
            int last = (((pageNumber - 1) * pageSize) + pageSize);
            litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
            hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
        }
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Fill Tender in dropdown list and Addendum/Corrigendum details in Gridview.
                fillTender();
                fillGrid();
            }
        }
        #endregion

        #region Dropdown List Events
        protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Fill work no against Tender.
            fillWork();
        }
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Display selected no of records.
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            fillGrid();
        }
        #endregion

        #region Linkbutton Event
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageIndex = uclPager.CurrentClickedIndex;
            // Fill next page details.
            fillGrid();
        }
        protected void lbtnApprove_Click(object sender, EventArgs e)
        {
            // Approve Addendum files.
            hdnRow.Value =((GridViewRow)((LinkButton)sender).NamingContainer).RowIndex.ToString();
            txtRemarks.Text = "";
            AddPopUp.Show();
        }
        #endregion

        #region Button Click Events
        protected void btnShow_Click(object sender, EventArgs e)
        {
            // Display addendum/corrigendum details.
            fillGrid();
        }
        protected void btnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                // Approve Document(s).
                objTender = new Tender();
                objTender.Action = "P";
                objTender.FileId = grvTenderDocs.DataKeys[int.Parse(hdnRow.Value)].Value.ToString();
                objTender.Remarks = txtRemarks.Text.Trim();
                objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                using (TenderBLClient proxy = new TenderBLClient())
                {
                    retVal = proxy.UploadCorrigenderDoc(objTender);
                }
                // Display message to the user.
                switch (retVal)
                {
                    case "714":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        fillGrid();
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        AddPopUp.Show();
                        break;
                }
            }
            //catch (FaultException<CustomFault> ex)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            //}
            catch (Exception ex)
            {
                // Display Exception details.
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
            finally
            {
                objTender = null;
            }
        }
        protected void btnDiscard_Click(object sender, EventArgs e)
        {
            // To close pop up.
            //lblConfMsg.Text = "Are you sure want to Discard?";
            AddPopUp.Hide();
        }
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            // To hide confirm message.
            MsgConfPopup.Hide();
        }
        protected void btnConfCancel_Click(object sender, EventArgs e)
        {
            // To hide Confirm Message pop up.
            MsgConfPopup.Hide();
        }
        protected void btnOk_Click(object sender, EventArgs e)
        {
            //MsgConfPopup.Hide();
        }
        #endregion

        #region Gridview Events
        protected void grvTenderDocs_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Display Approve button if file has not been approved.
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[5].Text == "APPROVED")
                    ((LinkButton)e.Row.FindControl("lbtnApprove")).Visible = false;
                else
                    ((LinkButton)e.Row.FindControl("lbtnApprove")).Visible = true;
            }
        }
        #endregion
    }
