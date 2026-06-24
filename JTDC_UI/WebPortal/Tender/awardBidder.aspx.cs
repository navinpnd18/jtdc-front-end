using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

public partial class Tender_AwardBidder : System.Web.UI.Page
{
    #region Member Variables
    Tender objt = new Tender();
    List<Tender> listT = new List<Tender>();
    string strRetVal = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    #endregion

    #region Member Function
    private int tableDataCount
    {
        get
        {
            return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
        }
        set { ViewState["PAGE.SIZE"] = value; }
    }
    private void FillDDTenderNo()
    {
        try
        {
            // To fill Tender.
            objt.Action = "P";
            List<Tender> lstdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstdp = proxy.Fillddlst(objt);
            }
            ddlTenderNo.DataSource = lstdp;
            ddlTenderNo.DataValueField = "TenderNo";
            ddlTenderNo.DataTextField = "TenderNo";
            ddlTenderNo.DataBind();
            ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }

    }
    private void FillDDworkNo()
    {
        try
        {
            // To fill work against Tender.
            objt.Action = "F"; 
            objt.TenderNo = ddlTenderNo.SelectedValue;
            List<Tender> lstwdp = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                lstwdp = proxy.FillWNddlst(objt);
            }
            ddworkNo.DataSource = lstwdp;
            ddworkNo.DataValueField = "TenderId";
            ddworkNo.DataTextField = "WorkNo";
            ddworkNo.DataBind();
            ddworkNo.Items.Insert(0, new ListItem("--SELECT--", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
    }
    protected void FillGridview(int pageIndex, int PageSize)
    {
        try
        {
            objt.Action = "B";
            objt.TenderId = int.Parse(ddworkNo.SelectedValue);
            //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                listT = proxy.ViewAllDocs(objt);
            }
            if (listT.Count > 0)
            {
                grdDoc.DataSource = listT;
                divPagingShow.Visible = true;
            }
            else
            {
                grdDoc.DataSource = null;
                divPagingShow.Visible = false;
            }
            grdDoc.DataBind();

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }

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
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            // on sesion expiry
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Session Expired!');window.location='BidderLogin.aspx';", true);
        }
        if (!IsPostBack)
        {
            FillDDTenderNo();
            FillGridview(pageIndex, pageSize);
        }
    }
    #endregion

    #region Dropdown List Event
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        // To fill Gridview by no. of records.
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridview(pageIndex, pageSize);
    }
    protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            // To fill work.
            FillDDworkNo();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
    }
    #endregion

    #region Button Click Event
    protected void btnShow_Click(object sender, EventArgs e)
    {
        // To fill Gridview on show button click.
        FillGridview(pageIndex, pageSize);
    }
    #endregion
}