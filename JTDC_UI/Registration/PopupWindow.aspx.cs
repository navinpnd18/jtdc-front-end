using System;

public partial class Registration_PopupWindow : System.Web.UI.Page
{
    public string msPath = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        msPath = Request.QueryString["path"];
    }
}
