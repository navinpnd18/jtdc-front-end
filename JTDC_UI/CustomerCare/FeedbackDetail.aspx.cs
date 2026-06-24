using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;


    public partial class FeedbackDetail : System.Web.UI.Page
    {
        FeedbackE objFeedbk = new FeedbackE();
        List<FeedbackE> list;
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                if (!string.IsNullOrEmpty(Request.QueryString["TokenId"]))
                {
                    objFeedbk.TokenId = Request.QueryString["TokenId"].ToString();
                    Getdata(objFeedbk);

                }
               
            }


              
        }

        private void Getdata(FeedbackE objfeedbk)
        {
            objfeedbk.Action = "V";
            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
              list=  proxy.GetFeedbackList(objfeedbk);
            }

            foreach (var item in list)
            {
                lblFeedbackDtl.Text = item.Feedback;
               
            }


        }
    }
