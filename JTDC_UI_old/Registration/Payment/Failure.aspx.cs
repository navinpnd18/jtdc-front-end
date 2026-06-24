using System;
using System.Web.UI;

public partial class Failure : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //if (Request.QueryString["CustomerType"] == "A")
            //{
            //    RedirectPage.Attributes.Add("href", "/Users/DashBoard.aspx");
            //    RedirectPage.Attributes.Add("target", "_self");
            //    RedirectPage.InnerHtml = "Go To DashBoard";
            //}
        }
    }
}