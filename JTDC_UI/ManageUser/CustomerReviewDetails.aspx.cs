using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using System.Configuration;

 
    public partial class CustomerReviewDetails : System.Web.UI.Page
    {
        CustomerReviewE objCust = new CustomerReviewE();
        List<CustomerReviewE> list;
        int pageIndex = 1;
        int pageSize = 10;
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ReviewId"]))
                {
                   
                    GetData();

                    GetImg();

                }
            }

        }



        protected void GetData()
        {
            objCust.Action = "VPC";
            objCust.ReviewId = Convert.ToInt32((Request.QueryString["ReviewId"]));
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                list = proxy.GetCustomerReview(objCust);
            }

            if (list.Count > 0)
            {

                foreach (var item in list)
                {
                    if (string.IsNullOrEmpty(item.CustomerNm))
                    {
                        lblVisitorNm.Text = "";
                    }
                    else
                    {
                        lblVisitorNm.Text = item.CustomerNm.Trim();
                    }
                    if (string.IsNullOrEmpty(item.HotelNm))
                    {
                        lblHotelNm.Text = "";
                    }
                    else
                    {
                        lblHotelNm.Text = item.HotelNm.ToString();
                    }

                    if (string.IsNullOrEmpty(item.TitleReview))
                    {
                        lblReviewTitle.Text = "";
                    }
                    else
                    {
                        lblReviewTitle.Text = item.TitleReview.Trim();
                    }
                    if (string.IsNullOrEmpty(item.Review))
                    {
                        LblReviewDtl.Text = "";
                    }
                    else
                    {
                        LblReviewDtl.Text = item.Review.Trim();
                    }
                    lblReviewDt.Text = item.TakeActionDate;
                    LblReviewedRemark.Text = item.Remark;
                    if (item.ApproveSts == 1)
                    {
                        lblReviewSts.Text = "Approved";
                    }

                    else if (item.RejectSts == 1)
                    {
                        lblReviewSts.Text = "Rejected";
                    }
                    else
                    {
                        lblReviewSts.Text = "";
                    }
                    

                }
            }



        }


        protected void GetImg()
        {
            objCust.Action = "VPCI";
            objCust.ReviewId = Convert.ToInt32((Request.QueryString["ReviewId"]));

            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                list = proxy.GetCustomerReview(objCust);
            }

            if (list.Count > 0)
            {
                grdReviewImg.DataSource = list;
                grdReviewImg.DataBind();
                
            }



        }

        protected void grdReviewImg_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Image imgReview = (Image)e.Row.FindControl("imgReview");
                HiddenField hdnImgnm = (HiddenField)e.Row.FindControl("hdnImgnm");
                if (!string.IsNullOrEmpty(imgReview.ImageUrl))
                {
                   
                    imgReview.ImageUrl = ConfigurationManager.AppSettings["imgCustomerReview"].ToString() + imgReview.ImageUrl;
                    
                }
                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }
    }
