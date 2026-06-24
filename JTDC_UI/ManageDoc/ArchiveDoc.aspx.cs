#region Page Info
//**********************************************************************************************
// File Name             : ArchiveDoc.aspx.cs
// Description           : Add Document Details
// Created by            : Rakesh Rana
// Created on            : 10-Jan-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_DOCUMENT_MANAGE
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DocumentManage;
using System.IO;
using TIC;
using System.Globalization;

    public partial class ArchiveDoc : System.Web.UI.Page
    {
        #region Member Variables
        ManageDocE objmD = new ManageDocE();
        List<ManageDocE> list = new List<ManageDocE>();
       // string strRetVal = "";
        private int pageSize = 10;
        private int pageIndex = 1; 
        ManageTicE objTIC = new ManageTicE();
        List<ManageTicE> objList = null;
        #endregion

        private void fillDocumentCategory()
        {
            try
            {
                objTIC = new ManageTicE();
                objTIC.Action = "C";
                objList = new List<ManageTicE>();
                using (ManageTicBalClient proxy = new ManageTicBalClient())
                {
                    objList = proxy.ViewDocCategory(objTIC);
                }

                ddlCatagoryNm.DataSource = objList;
                ddlCatagoryNm.DataValueField = "CatgoryId";
                ddlCatagoryNm.DataTextField = "CatgoryName";
                ddlCatagoryNm.DataBind();
                ddlCatagoryNm.Items.Insert(0, new ListItem("-Select-", "0"));
            }
            catch (Exception ex)
            { objTIC = null; objList = null; }
        }
        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }
        public string Result = string.Empty;
        string message = string.Empty;
        protected void FillGridview(int pageIndex, int PageSize)
        {
            objmD.Action = "R";
            objmD.PageNo = pageIndex;
            objmD.PageSize = int.Parse(ddlsize.SelectedValue);
            objmD.CatagoryId = Convert.ToInt32(ddlCatagoryNm.SelectedValue);
            using (ManageDocBALClient proxy = new ManageDocBALClient())
            {
                list = proxy.ViewDoc(objmD);
            }
            grdMngDocArchive.DataSource = list;
            grdMngDocArchive.DataBind();
            if (grdMngDocArchive.Rows.Count > 0)
            {
                divPaging.Visible = true;
                divPagingShow.Visible = true;
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));
            }
            else
            {
                divPaging.Visible = false;
                divPagingShow.Visible = false;
            }

        }

        protected void ApplyPaging()
        {
            this.uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);
            int tableDataCount = 1;
            string defaultInitialValueForHiddenControl = "Blank Value";
            int indexFromPreviousDataRetrieval = 1;
            if (!String.Equals(hdnCurrentIndex.Value, defaultInitialValueForHiddenControl))
            {
                //indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
            }
            uclPager.PreviousIndex = indexFromPreviousDataRetrieval;
            uclPager.PreAddAllLinks(tableDataCount, pageSize, indexFromPreviousDataRetrieval);
        }
        /// <summary>
        /// To show the no of records in a label 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalRecords"></param>
        private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
        {

            litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
            litTotalRecord.Text = totalRecords.ToString();
            int last = (((pageNumber - 1) * pageSize) + pageSize);
            litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
            hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
        }
        /// <summary>
        /// TO handle page index click event 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            pageIndex = uclPager.CurrentClickedIndex;
            FillGridview(pageIndex, pageSize);
        }
        protected void ArchiveFillGridview()
        {
            objmD.Action = "R";
            objmD.CatagoryId = Convert.ToInt32(ddlCatagoryNm.SelectedValue);
            using (ManageDocBALClient proxy = new ManageDocBALClient())
            {

                list = proxy.ViewDoc(objmD);


            }
            grdMngDocArchive.DataSource = list;
            grdMngDocArchive.DataBind();

        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack) { Page.Trace.IsEnabled = false; } else if (ScriptManager.GetCurrent(this.Page).IsInAsyncPostBack) { Page.Trace.IsEnabled = false; }
            {
                fillDocumentCategory();
                ApplyPaging();
                FillGridview(pageIndex, pageSize);
            }
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGridview(pageIndex, pageSize);
        }

        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }
    }
