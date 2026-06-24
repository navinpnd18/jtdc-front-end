using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

    public partial class tenderprocessTemplate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (rbtnTemplateName.SelectedValue == "1")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Tender", "document.location.href='createSingleBidOpenTender.aspx?linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
            }
            else if (rbtnTemplateName.SelectedValue == "2")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Tender", "document.location.href='createTwoBidOpenTender.aspx?linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Tender", "document.location.href='createThreeBidOpenTender.aspx?linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
            }
        }
    }
