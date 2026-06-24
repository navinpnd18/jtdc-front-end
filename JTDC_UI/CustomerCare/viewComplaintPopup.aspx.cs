using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.Configuration;


    public partial class viewComplaintPopup : System.Web.UI.Page
    {
        ComplaintE objComplaint = new ComplaintE();
        List<ComplaintE> list = new List<ComplaintE>();
        string strRetval;
        public string Downloadurl = string.Empty;
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ComId"]))
                {
                    GetData();

                }

            }
        }
        protected void DownloadLnk_Attached_Click(object sender, EventArgs e)
        {
            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;

            Downloadurl = "../Download.ashx?fid=" + DownloadLnk_Attached.CommandName + "&fnm=CustomerCare&GUIDSTR=" + GUIDSTR;

            Response.Redirect(Downloadurl);

        }
        protected void GetData()
        {

            try
            {

                objComplaint.Action = "E";
                objComplaint.ComplaintId = Convert.ToInt32(Request.QueryString["ComId"]);

                using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
                {
                    list = proxy.GetComplaintList(objComplaint);
                }


                if (list.Count > 0)
                {

                    foreach (var item in list)
                    {

                        if (string.IsNullOrEmpty(item.TokenId))
                        {
                            lblTokenId.Text = "";
                        }
                        else
                        {
                            lblTokenId.Text = item.TokenId.ToString();
                        }

                        if (string.IsNullOrEmpty(item.ComplaintName))
                        {
                            lblComplaintName.Text = "";
                        }
                        else
                        {
                            lblComplaintName.Text = item.ComplaintName.Trim();
                        }



                        if (string.IsNullOrEmpty(item.ComplaintDt))
                        {
                            lblComplaintDt.Text = "";
                        }

                        else
                        {
                            lblComplaintDt.Text = item.ComplaintDt.Trim().ToString();
                        }

                        if (string.IsNullOrEmpty(item.EmailId))
                        {
                            lblEmailId.Text = "";
                        }
                        else
                        {
                            lblEmailId.Text = item.EmailId.Trim();
                        }

                        if (string.IsNullOrEmpty(item.Phone))
                        {
                            lblPhone.Text = "";
                        }
                        else
                        {
                            lblPhone.Text = item.Phone.Trim().ToString();
                        }

                        if (string.IsNullOrEmpty(item.ComplaintDetail))
                        {
                            lblDetail.Text = "";
                        }

                        else
                        {
                            lblDetail.Text = item.ComplaintDetail.Trim().ToString();
                        }

                        if (item.Gender == "M")
                        {
                            lblGender.Text = "Male";
                        }
                        else if (item.Gender == "F")
                        {
                            lblGender.Text = "Female";
                        }
                        else
                        {
                            lblGender.Text = "";
                        }
                       
                        if (!string.IsNullOrEmpty(item.StateName))
                        {
                            lblState.Text = item.StateName.Trim();

                        }
                        else
                        {
                            lblState.Text = "";
                        }
                        if (!string.IsNullOrEmpty(item.ComplaintCategoryName))
                        {
                            lblComplaintCategory.Text = item.ComplaintCategoryName.Trim().ToString();

                        }
                        else
                        {
                            lblComplaintCategory.Text = "";
                        }
                        if (!string.IsNullOrEmpty(item.Addess))
                        {
                            lblAddress.Text = item.Addess.Trim().ToString();

                        }
                        else
                        {
                            lblAddress.Text = "";
                        }
                        if (!string.IsNullOrEmpty(item.StatusName))
                        {
                            lblSts.Text = item.StatusName.Trim().ToString();

                        }
                        else
                        {
                            lblSts.Text = "";
                        }

                        if (!string.IsNullOrEmpty(item.DocuFilename))
                        {
                            DownloadLnk_Attached.Visible = true;
                            DownloadLnk_Attached.CommandName = item.DocuFilename;
                           // anchView.InnerHtml = "Download Link";
                           // anchView.HRef = ConfigurationManager.AppSettings["FileCustomerCare"].ToString() + item.DocuFilename;
                        }
                        else
                        {
                            DownloadLnk_Attached.Visible = false;
                        }
        

                    }
                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
            }
        }
    }
