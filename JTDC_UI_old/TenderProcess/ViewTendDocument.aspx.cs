using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

public partial class ViewTendDocument : System.Web.UI.Page
{
    #region Member Variables
    Tender objt = new Tender();
    List<Tender> listT = new List<Tender>();
    string strRetVal = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillTNDropDown();
        }
    }
    private void FillTNDropDown()
    {
        objt.Action = "P";
        List<Tender> lstdp = new List<Tender>();
        using (TenderBLClient proxy = new TenderBLClient())
        {
            lstdp = proxy.Fillddlst(objt);
        }
        ddl.DataSource = lstdp;
        ddl.DataValueField = "TenderId";
        ddl.DataTextField = "TenderNo";
        ddl.DataBind();
        ddl.Items.Insert(0, new ListItem("--SELECT--", "0"));

    }
    private void FillWNDropDown()
    {
        objt.Action = "F";
        List<Tender> lstwdp = new List<Tender>();
        using (TenderBLClient proxy = new TenderBLClient())
        {
            lstwdp = proxy.FillWNddlst(objt);
        }
        ddlWorkNo.DataSource = lstwdp;
        ddlWorkNo.DataValueField = "TenderId";
        ddlWorkNo.DataTextField = "WorkNo";
        ddlWorkNo.DataBind();
        ddlWorkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

    }

    protected void ddlTenderNoEvent(object sender, EventArgs e)
    {
        ddlWorkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {

    }
    //href="../TenderProcess/AddTenderDocument.aspx?TNID=<%# DataBinder.Eval(Container.DataItem,"UploadDocId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=176"
    protected void Action_Click(object sender, EventArgs e)
    {

        LinkButton Edit = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("Edit");

        string url = "AddTenderDocument.aspx?TNID=" + Server.UrlEncode(Edit.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue);
        Response.Redirect(url);

    }
    protected void ddl_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlWorkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
    }

    protected void ddlWorkNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddAtchmentCat.Items.Insert(0, new ListItem("--X--", "0"));
    }
}
