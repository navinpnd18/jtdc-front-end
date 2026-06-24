#region Page Info
//**********************************************************************************************
// File Name             : AgentMasterView.aspx.cs
// Description           : This page is for view/Delete Agent Profile
// Created by            :  Kunja Bihari Sahoo
// Created on            :  06/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TA_REGISTER_PROFILE_ADD,USP_JTDC_TA_REGISTER_PROFILE_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TravelAgent;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



    public partial class AgentProfileView : System.Web.UI.Page
    {
        ManageTravelAgent objAgent = new ManageTravelAgent();
        List<ManageTravelAgent> lstAgent = new List<ManageTravelAgent>();
        string strRetval = string.Empty;
        string message = string.Empty;
        private int pageSize = 10;
        private int pageIndex = 1;
        public string Downloadurl = string.Empty;
        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
        }

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyPaging();
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                {
                    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                {
                    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                    ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
                }
                FillGridview(pageIndex, pageSize);
            }
        }
        #endregion

        #region Member Function
        protected void FillGridview(int pageIndex, int PageSize)
        {
            objAgent = new ManageTravelAgent();
            lstAgent = new List<ManageTravelAgent>();
            try
            {
                objAgent.Action = "V";
                if (ddlsize.SelectedValue != "10")
                {
                    objAgent.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
                }
                else
                {
                    objAgent.PageSize = 10;
                }
                objAgent.PageNo = pageIndex;
                using (TravelAgentBLClient proxy = new TravelAgentBLClient())
                {
                    lstAgent = proxy.ViewAgentRegisterProfile(objAgent);
                }
                grdAgentProfile.DataSource = lstAgent;
                grdAgentProfile.DataBind();

                if (grdAgentProfile.Rows.Count > 0)
                {
                    btnDelete.Visible = true;
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(lstAgent[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstAgent[0].TotalCount));

                }
                else
                {
                    btnDelete.Visible = false;
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objAgent = null;
                lstAgent = null;
            }
        }
        protected void Edit_Click(object sender, EventArgs e)
        {
           
            LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");
         
            string url = "AgentMaster.aspx?AId=" + Server.UrlEncode(Edit.CommandName)  + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
            Response.Redirect(url);

        }
        /// <summary>
        /// To aplly Paging to GridView
        /// </summary>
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
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            pageIndex = uclPager.CurrentClickedIndex;
            FillGridview(pageIndex, pageSize);
        }
        #endregion

        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridview(pageIndex, pageSize);
        }

        #region Grid rowdatabound
        protected void grdAgentProfile_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                //System.Web.UI.HtmlControls.HtmlAnchor ancDwld = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancDwld");
                //Label lblFile = (Label)e.Row.FindControl("lblFile");
                //if (lblFile.Text != "")
                //{
                //    ancDwld.Visible = true;
                //    lblFile.Visible = false;
                //    ancDwld.InnerHtml = lblFile.Text;
                //    ancDwld.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TravelAgent/" + lblFile.Text;
                //}
                //else
                //{
                //    ancDwld.Visible = false; lblFile.Visible = true;
                //}
            }
        }
        #endregion
        #region Buuton Click event
        protected void Download_Click(object sender, EventArgs e)
        {
            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;
            LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");
          
                DownloadLnk.Text = "Download Link";
                //anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
                Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;
                //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
               Response.Redirect(Downloadurl);

        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string List = string.Empty;
            objAgent = new ManageTravelAgent();
            string RetValue = string.Empty;
            try
            {
                for (int x = 0; x <= grdAgentProfile.Rows.Count - 1; x++)
                {
                    CheckBox chk = (CheckBox)grdAgentProfile.Rows[x].FindControl("chkSelectSingle");
                    if (chk.Checked == true)
                    {
                        List = grdAgentProfile.DataKeys[grdAgentProfile.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                    }
                }
                if (!string.IsNullOrEmpty(List))
                {
                    List = List.Trim(',');
                    objAgent.Action = "D";
                    objAgent.AgentIDs = List;
                    objAgent.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (TravelAgentBLClient proxy = new TravelAgentBLClient())
                    {
                        RetValue = proxy.AddRegisterProfile(objAgent);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AgentMasterView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                FillGridview(pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objAgent = null;
                lstAgent = null;
            }
        }
        #endregion
    }
