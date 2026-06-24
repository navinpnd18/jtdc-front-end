using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ManageUserSVC;
using System.Globalization;


    public partial class ViewTagUser : System.Web.UI.Page
    {
        List<ManageUserE> lst = new List<ManageUserE>();
        ManageUserE objmng=new ManageUserE();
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
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyPaging();
            if (!IsPostBack)
            {

                //if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
                //{
                //    pageIndex = int.Parse(Request.QueryString["PgIndx"]);
                //}
                //if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
                //{
                //    pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                //    ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
                //}



                FillEntityType();
                FillGridView(pageIndex, pageSize);
            }

        }


        protected void FillEntityType()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "E";
                list = proxy.GetList(objmng);
            }
            ddlEntityType.DataSource = list;
            ddlEntityType.DataValueField = "intEntityTypeID";
            ddlEntityType.DataTextField = "vchEntityType";
            ddlEntityType.DataBind();
            ddlEntityType.Items.Insert(0, new ListItem("--Select--", "0"));
        }

        protected void ddlEntityType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlEntityType.SelectedValue == "1")
            {

                FillEntityHotel();
            }
            else if (ddlEntityType.SelectedValue == "2")
            {
                FillEntityAgent();
            }
            else if (ddlEntityType.SelectedValue == "3")
            {
                FillEntityTIC();
            }
            else if (ddlEntityType.SelectedValue == "4")
            {
                FillEntityTransporter();
            }
        }




        protected void FillEntityHotel()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "P";
                objmng.intEntityTypeID = 1;
                list = proxy.GetList(objmng);
            }
            ddlEntity.DataSource = list;
            ddlEntity.DataValueField = "intPropertyID";
            ddlEntity.DataTextField = "vchUnitName";
            ddlEntity.DataBind();
            ddlEntity.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        protected void FillEntityAgent()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "P";
                objmng.intEntityTypeID = 2;
                list = proxy.GetList(objmng);
            }
            ddlEntity.DataSource = list;
            ddlEntity.DataValueField = "intAgentID";
            ddlEntity.DataTextField = "vchAgentName";
            ddlEntity.DataBind();
            ddlEntity.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        protected void FillEntityTIC()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "P";
                objmng.intEntityTypeID = 3;
                list = proxy.GetList(objmng);
            }
            ddlEntity.DataSource = list;
            ddlEntity.DataValueField = "intTICId";
            ddlEntity.DataTextField = "vchOfcName";
            ddlEntity.DataBind();
            ddlEntity.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        protected void FillEntityTransporter()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "P";
                objmng.intEntityTypeID = 4;
                list = proxy.GetList(objmng);
            }
            ddlEntity.DataSource = list;
            ddlEntity.DataValueField = "intTransporterId";
            ddlEntity.DataTextField = "vchTransporterName";
            ddlEntity.DataBind();
            ddlEntity.Items.Insert(0, new ListItem("--Select--", "0"));
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGridView(pageIndex, pageSize);
        }


        protected void FillGridView(int pageIndex, int PageSize)
        {
            objmng.Action = "V";
            objmng.intEntityID = Convert.ToInt32(ddlEntity.SelectedValue);
            objmng.intEntityTypeID = Convert.ToInt32(ddlEntityType.SelectedValue);

            //if (ddlsize.SelectedValue != "10")
            //{
            //    objmng.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            //}
            //else
            //{
            //    objmng.PageSize = 10;
            //}
            //objmng.PageNo = pageIndex;


            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                lst = proxy.GetList(objmng);
            }
            grdTagUser.DataSource = lst;
            grdTagUser.DataBind();
            if (grdTagUser.Rows.Count > 0)
            {
                // btnDelete.Visible = true;
                //-------------------------------------------------Paging------------------------------------///
                //
                //
                //divPagingShow.Visible = true;
                //divPaging.Visible = true;

                //hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                //uclPager.AddPageLinks(Convert.ToInt32(lst[0].TotalCount), pageSize, pageIndex);
                //ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lst[0].TotalCount));
            }
            else
            {
                //btnDelete.Visible = false;
                //-------------------------------------------------Paging------------------------------------///
                //
                //
                //divPagingShow.Visible = false;
                //divPaging.Visible = false;
            }
          
        }

        protected void grdTagUser_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType ==DataControlRowType.DataRow)
            {

                HiddenField hdnintEntityID = (HiddenField)e.Row.FindControl("hdnintEntityID");
                HiddenField hdnintEntityTypeID = (HiddenField)e.Row.FindControl("hdnintEntityTypeID");
                Label lblEntityName = (Label)e.Row.FindControl("lblEntityName");
                objmng.Action = "VE";
                if (ddlEntityType.SelectedValue != "0")
                {
                    objmng.intEntityTypeID = Convert.ToInt32(ddlEntityType.SelectedValue);
                }
                else
                {
                    objmng.intEntityTypeID =Convert.ToInt32(hdnintEntityTypeID.Value);
                }
                objmng.intEntityID = Convert.ToInt32(hdnintEntityID.Value);
                using (ManageUserBalClient proxy = new ManageUserBalClient())
                {
                    lst = proxy.GetList(objmng);
                }
                foreach (var item in lst)
                {

                    lblEntityName.Text = item.vchUnitName;
                }


                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }

        protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
        {
            //FillGridView(pageIndex, pageSize);
        }
        protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
        {
           // pageSize = Convert.ToInt32(ddlsize.SelectedValue);
            FillGridView(pageIndex, pageSize);
        }

        /// <summary>
        /// To aplly Paging to GridView
        /// </summary>
        protected void ApplyPaging()
        {
        //    this.uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);
        //    int tableDataCount = 1;
        //    string defaultInitialValueForHiddenControl = "Blank Value";
        //    int indexFromPreviousDataRetrieval = 1;
        //    if (!String.Equals(hdnCurrentIndex.Value, defaultInitialValueForHiddenControl))
        //    {
        //        indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
        //    }
        //    uclPager.PreviousIndex = indexFromPreviousDataRetrieval;
        //    uclPager.PreAddAllLinks(tableDataCount, pageSize, indexFromPreviousDataRetrieval);
        }
        /// <summary>
        /// To show the no of records in a label 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="totalRecords"></param>
        private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
        {

            //litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
            //litTotalRecord.Text = totalRecords.ToString();
            //int last = (((pageNumber - 1) * pageSize) + pageSize);
            //litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
            //hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
        }
        /// <summary>
        /// TO handle page index click event 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void paginationLink_Click(object sender, EventArgs e)
        {
            //When link is clicked, set the pageIndex from user control property
           // pageIndex = uclPager.CurrentClickedIndex;
            FillGridView(pageIndex, pageSize);
        }


      
    }
