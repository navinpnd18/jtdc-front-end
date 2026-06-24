#region Page Info
//**********************************************************************************************
// File Name             : viewAdminFeedBack.aspx.cs
// Description           : This page View Category
// Created by            :  Subhashree Chinaray
// Created on            :  16/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_TM_Category
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.Globalization;
using System.Text.RegularExpressions;


    public partial class viewAdminFeedBack : System.Web.UI.Page
    {
        FeedbackE objfeedback = new FeedbackE();
        List<FeedbackE> list = new List<FeedbackE>();
        string Result, message;
        int pageIndex = 1;
        int pageSize = 10;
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
            CrossSiteRequestForgery();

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
            objfeedback.Action = "V";
            objfeedback.TokenId = txtTokenNo.Text.Trim().ToString();
            if (ddlsize.SelectedValue != "10")
            {
                objfeedback.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objfeedback.PageSize = 10;
            }
            objfeedback.PageNo = pageIndex;
            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                list = proxy.GetFeedbackList(objfeedback);
            }
            grdFeedback.DataSource = list;
            grdFeedback.DataBind();

            if (grdFeedback.Rows.Count > 0)
            {
               
                divPagingShow.Visible = true;
                divPaging.Visible = true;
                img_export.Visible = true;
                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(list[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(list[0].TotalCount));

            }
            else
            {
                
                divPagingShow.Visible = false;
                divPaging.Visible = false;
                img_export.Visible = false;
            }

        }
        protected void CrossSiteRequestForgery()
        {

            //Code start for Cross Site Request Forgery
            Random randomobj = new Random();
            Session["randomno"] = Convert.ToString(randomobj.Next())  ;
            csrfval.Value = Session["randomno"].ToString();
            //End Code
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
            if (csrfval.Value == Session["randomno"].ToString())
            {
                litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
                litTotalRecord.Text = totalRecords.ToString();
                int last = (((pageNumber - 1) * pageSize) + pageSize);
                litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
                hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
            }
            CrossSiteRequestForgery();
        }
        /// <summary>
        /// TO handle page index click event 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            if (csrfval.Value == Session["randomno"].ToString())
            {
                //When link is clicked, set the pageIndex from user control property
                pageSize = Convert.ToInt32(ddlsize.SelectedValue);
                pageIndex = uclPager.CurrentClickedIndex;
                FillGridview(pageIndex, pageSize);
            }
            CrossSiteRequestForgery();
        }


        //protected void FillGridview(int pageIndex, int PageSize)
        //{
        //    objfeedback.Action = "V";
        //    objMangeVehicle.CategoryId = Convert.ToInt32(ddlVecleCatgory.SelectedValue);
        //    if (ddlsize.SelectedValue != "10")
        //    {
        //        objMangeVehicle.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
        //    }
        //    else
        //    {
        //        objMangeVehicle.PageSize = 10;
        //    }
        //    objMangeVehicle.PageNo = pageIndex;
        //    using (TransportManagementClient proxy = new TransportManagementClient())
        //    {
        //        ObjCat = proxy.GetCategory(objMangeVehicle);
        //    }
        //    grdCategory.DataSource = ObjCat;
        //    grdCategory.DataBind();

        //    if (grdCategory.Rows.Count > 0)
        //    {
        //        btnDelete.Visible = true;
        //        divPagingShow.Visible = true;
        //        divPaging.Visible = true;

        //        hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
        //        uclPager.AddPageLinks(Convert.ToInt32(ObjCat[0].TotalCount), pageSize, pageIndex);
        //        ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(ObjCat[0].TotalCount));

        //    }
        //    else
        //    {
        //        //btnDelete.Visible = false;
        //        divPagingShow.Visible = false;
        //        divPaging.Visible = false;
        //    }

        //}


         #endregion

        #region Button Show
        protected void btnshow_Click(object sender, EventArgs e) 
        {
            if (csrfval.Value == Session["randomno"].ToString())
            {
                if (CommonHelper.Validate_Regex_Number(txtTokenNo, "Enter Token No.") == "PASS")
                {
                    FillGridview(pageIndex, pageSize);
                }
                else
                {
                    txtTokenNo.Focus();
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Number(txtTokenNo, "Enter Token No.") + "');", true);
                }
            }
            CrossSiteRequestForgery();
        }
        #endregion

        protected void grdFeedback_RowDataBound(object sender, GridViewRowEventArgs e)
        {
             if (e.Row.RowType == DataControlRowType.DataRow)
             {
                 e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
             }
        }

        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (csrfval.Value == Session["randomno"].ToString())
            {
                pageSize = Convert.ToInt32(ddlsize.SelectedValue);
                FillGridview(pageIndex, pageSize);
            }
            CrossSiteRequestForgery();
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (csrfval.Value == Session["randomno"].ToString())
            {
                string List = string.Empty;
                for (int x = 0; x <= grdFeedback.Rows.Count - 1; x++)
                {
                    CheckBox chk = (CheckBox)grdFeedback.Rows[x].FindControl("chkSelectSingle");
                    if (chk.Checked == true)
                    {
                        List = grdFeedback.DataKeys[grdFeedback.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                    }
                }
                if (!string.IsNullOrEmpty(List))
                {
                    List = List.Trim(',');
                    objfeedback.Action = "D";
                    objfeedback.Feedback = List;
                    objfeedback.UpdatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
                    {
                        Result = proxy.ManageFeedback(objfeedback);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = Result.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewAdminFeedBack.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                }
                FillGridview(pageIndex, pageSize);
            }
            CrossSiteRequestForgery();
        }
}
