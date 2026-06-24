using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using TIC;


    public partial class DocumentCategory : System.Web.UI.Page
    {
        #region Member Variable
        ManageTicE objTIC = new ManageTicE();
        List<ManageTicE> objList = null;
        string retVal = ""; 
        private int pageSize = 10;
        private int pageIndex = 1;
        #endregion

        #region Member Function
        private void CreateCategory()
        {
            try
            {
                //Assign Property Values
                if (!string.IsNullOrEmpty(ViewState["Status"].ToString()))
                {
                    objTIC.Action = "U";
                    objTIC.CatgoryId = Convert.ToInt32(hdnfldSub.Value);
                }
                else
                {
                    objTIC.Action = "A";
                    objTIC.CatgoryId = 0;
                }

                objTIC.CatgoryName = txtCategory.Text.ToString();
                objTIC.Description = txtDescription.Text.ToString();
                objTIC.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                using (ManageTicBalClient proxy = new ManageTicBalClient())
                {
                    retVal = proxy.ManageDocCategory(objTIC);
                }

                switch (retVal)
                {
                    case "1":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                        fillGrid(pageIndex,pageSize);
                        break;
                    case "2":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                        fillGrid(pageIndex, pageSize);
                        hdnfldSub.Value = "";
                        btnSubmit.Text = "Submit";
                        btnReset.Text = "Reset";
                        ViewState["Status"] = null;
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }

        }
        //public void GetData()
        //{
        //    objTIC.Action = "V";
        //    objTIC.TicId = Convert.ToInt32(Request.QueryString["TID"].ToString());
        //    List<ManageTicE> objList = new List<ManageTicE>();
        //    using (ManageTicBalClient proxy = new ManageTicBalClient())
        //    {
        //        objList = proxy.ViewTic(objm);
        //    }
        //    foreach (var item in objList)
        //    {
        //        txtCategory.Text = item.CatgoryName.Trim();
        //        txtDescription.Text = item.Description.ToString();
        //    }
        //}
        private void fillGrid(int pageIndex, int PageSize)
        {
            try {
                objTIC = new ManageTicE();
                objTIC.Action = "V";
                objList = new List<ManageTicE>();
                objTIC.PageSize = int.Parse(ddlsize.SelectedValue);
                objTIC.PageNo = pageIndex;
                using (ManageTicBalClient proxy = new ManageTicBalClient())
                {
                    objList = proxy.ViewDocCategory(objTIC);
                }

                grdDocuments.DataSource = objList;
                grdDocuments.DataBind();
                if (grdDocuments.Rows.Count > 0)
                {
                    divPagingShow.Visible = true;
                    divPaging.Visible = true;

                    hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                    uclPager.AddPageLinks(Convert.ToInt32(objList[0].TotalCount), pageSize, pageIndex);
                    ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(objList[0].TotalCount));
                }
                else
                {
                    divPagingShow.Visible = false;
                    divPaging.Visible = false;
                }
            }
            catch (Exception ex)
            { }
        }

        private int tableDataCount
        {
            get
            {
                return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
            }
            set { ViewState["PAGE.SIZE"] = value; }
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
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            pageIndex = uclPager.CurrentClickedIndex;
            fillGrid(pageIndex,pageSize);
        }
        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ApplyPaging();
                ViewState["Status"] = retVal;
                //GetData();
                fillGrid(pageIndex, pageSize);
            } 
        }
        protected string ValidateAll()
        {
            try
            {
                if (txtCategory.Text == string.Empty)
                {
                    return txtCategory.ClientID + ";Please enter Category Name !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtCategory, "Category Name") != "PASS")
                    {
                        return txtCategory.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtCategory, "Category Name");
                    }
                }
                if (txtDescription.Text != string.Empty)
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtDescription, "Descrption ") != "PASS")
                    {
                        return txtDescription.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescription, "Descrption");
                    }
                }
                
                return "1";
            }
            catch { return txtCategory.ClientID + ";Sorry ! You can not add Effective date !"; }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if ((retVal = ValidateAll()) == "1")
                {
                    CreateCategory();
                }


                else
                {
                    string[] outValues = retVal.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
                
            }
            finally
            {
                objTIC = null;
                retVal = string.Empty;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ViewState["Status"].ToString()))
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to reset?');window.location.replace(window.location.href);", true);

            else
            {
                ViewState["Status"] = null;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location.replace(window.location.href);", true);
            }
        
        }

       
        protected void lnkEdit_Click(object sender, EventArgs e)
        {
            GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
            txtCategory.Text = row.Cells[1].Text.Trim();
            txtDescription.Text = row.Cells[2].Text.Trim();
            btnSubmit.Text = "Update";
            btnReset.Text = "Cancel";
            ViewState["Status"] = "1";
            hdnfldSub.Value = grdDocuments.DataKeys[row.RowIndex].Value.ToString();
        }
        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)((LinkButton)sender).NamingContainer;
                //Assign Property Values
                objTIC = new ManageTicE();
                objTIC.Action = "D";
                objTIC.CatgoryId =int.Parse(grdDocuments.DataKeys[row.RowIndex].Value.ToString());
                objTIC.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                using (ManageTicBalClient proxy = new ManageTicBalClient())
                {
                    retVal = proxy.ManageDocCategory(objTIC);
                }

                switch (retVal)
                {
                    case "3":
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "')", true);
                        fillGrid(pageIndex,pageSize);
                        break;
                    default:
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                        break;
                }
            }

            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
        }
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            fillGrid(pageIndex, pageSize);
        }
    }
