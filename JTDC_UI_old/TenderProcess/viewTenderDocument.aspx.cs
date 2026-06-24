#region Page Info
//**********************************************************************************************
// File Name             : viewTenderDocument.aspx.cs
// Description           : Add  Upload Document Details
// Created by            : Rakesh Rana
// Created on            : 25-jan-2016
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_UPLDDOC
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using CommonService;
using TenderProcess;


    public partial class viewTenderDocument : System.Web.UI.Page
    {
        #region Member Variables
        Tender objt = new Tender();
        List<Tender> listT = new List<Tender>();
        string strRetVal = "";
        private int pageSize = 10;
        private int pageIndex = 1;
        #endregion

        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }
        public void FillTNDropDown()
        {
            objt.Action = "S";
            List<Tender> lstdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstdp = proxy.Fillddlst(objt);
            }
            ddlTenderNo.DataSource = lstdp;
            ddlTenderNo.DataValueField = "TenderNo";
            ddlTenderNo.DataTextField = "TenderNo";
            ddlTenderNo.DataBind();
            ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

        }
        public void FillWNDropDown(string strTndNo)
        {
            objt.Action = "F";
            objt.TenderNo = strTndNo;
            List<Tender> lstwdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstwdp = proxy.FillWNddlst(objt);
            }
            ddlWorkNo.DataSource = lstwdp;
            ddlWorkNo.DataValueField = "TenderId";
            ddlWorkNo.DataTextField = "WorkNo";
            ddlWorkNo.DataBind();
            ddlWorkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

        }
        public void FillDocuments()
        {
            objt.Action = "R";
            List<Tender> lstdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstdp = proxy.Fillddlst(objt);
            }
            ddlAtchmentCat.DataSource = lstdp;
            ddlAtchmentCat.DataValueField = "DocCategoryId";
            ddlAtchmentCat.DataTextField = "DocCategory";
            ddlAtchmentCat.DataBind();
            ddlAtchmentCat.Items.Insert(0, new ListItem("--SELECT--", "0"));

        }
        protected void FillGridview(int pageIndex, int PageSize)
        {
            objt.Action = "V";
            objt.WorkNo = ddlWorkNo.SelectedValue;
            objt.PageNo = pageIndex;
            objt.PageSize = int.Parse(ddlsize.SelectedValue);
            objt.AttachMntCatId = int.Parse(ddlAtchmentCat.SelectedValue);
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                listT = proxy.ViewTndrDoc(objt);
            }
            grdTndrDoc.DataSource = listT;
            grdTndrDoc.DataBind();
            if (grdTndrDoc.Rows.Count > 0)
            {
                divPagingShow.Visible = true;
                ddlsize.Visible = true;
                btnDelete.Visible = true;
                divPaging.Visible = true;
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(listT[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(listT[0].TotalCount));
            }
            else
            {
                divPagingShow.Visible = false;
                btnDelete.Visible = false;
                ddlsize.Visible = false;
                divPaging.Visible = false;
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
                indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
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
            pageIndex = uclPager.CurrentClickedIndex;
            FillGridview(pageIndex, pageSize);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyPaging();
            if (!Page.IsPostBack)
            {
                FillDocuments();

                FillTNDropDown();
                //FillWNDropDown();
                FillGridview(pageIndex, pageSize);

                //btnDelete.Visible = false;
            }
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGridview(pageIndex, pageSize);
        }
        protected void Action_Click(object sender, EventArgs e)
        {
            
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");

            string url = "AddTenderDocument.aspx?TNID=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
            Response.Redirect(url);

        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string cbSelect = string.Empty;
            strRetVal = "";
            foreach (GridViewRow row in grdTndrDoc.Rows)
            {
                if (((CheckBox)row.FindControl("chkSelectSingle")).Checked)
                {
                    cbSelect += grdTndrDoc.DataKeys[row.RowIndex].Value.ToString() + "," + cbSelect;
                    strRetVal = "1";
                }
            }
            if (strRetVal == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Please select a Record to Delete !');", true);
                return;
            }

            if (!string.IsNullOrEmpty(cbSelect))
            {
                cbSelect = cbSelect.Trim(',');
                objt.Action = "D";
                objt.UploadDocIds = cbSelect;
                objt.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    strRetVal = proxy.AddUploadDocument(objt);
                }


                if (strRetVal == "3")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Record deleted Successfully!');window.location='ViewTndrDoc.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                }

                FillGridview(pageIndex, pageSize);
            }
        }

        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }

        protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Tender objt = new Tender();
            //objt.Action = "F";
            //objt.TenderNo = ddlTenderNo.SelectedItem.Text.Trim();
            ////    //objt.TenderId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            FillWNDropDown(ddlTenderNo.SelectedValue);
            //using (TenderBLClient proxy = new TenderBLClient())
            //{
            //    listT = proxy.FillWNddlst(objt);
            //}
            //ddlWorkNo.DataSource = listT;
            //ddlWorkNo.DataBind();
        }

        protected void grdTndrDoc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //if (e.CommandName == "download")
            //{
            //    //int index = Convert.ToInt32(e.CommandArgument);
            //    string url = Server.MapPath("~/TenderProcess/TFileUpload/" + e.CommandArgument.ToString());
            //    //string url = grdMngDocMis.Rows[index].Cells[13].Text;
            //    System.IO.FileInfo file = new System.IO.FileInfo(url);
            //    if (file.Exists)
            //    {
            //        Response.Clear();
            //        Response.AppendHeader("Content-Disposition:", "attachment; filename=" + file.Name);
            //        Response.AppendHeader("Content-Length", file.Length.ToString());
            //        Response.ContentType = "application/octet-stream";
            //        Response.TransmitFile(file.FullName);
            //        Response.End();
            //    }
            //    else
            //    {
            //        Response.Write("NO FILE PRESENT");
            //    }
            //}
        }

        protected void grdTndrDoc_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
                System.Web.UI.HtmlControls.HtmlAnchor ancDwld = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancDwld");
                Label lblFile = (Label)e.Row.FindControl("lblFile");
                if (e.Row.Cells[3].Text != "")
                {
                    ancDwld.Visible = true;
                    lblFile.Visible = false;
                    ancDwld.InnerHtml = lblFile.Text;
                    ancDwld.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/TenderProcess/TFileUpload/" + e.Row.Cells[3].Text;
                }
                else
                {
                    ancDwld.Visible = false; lblFile.Visible = true;
                }
            }
        }
    }
