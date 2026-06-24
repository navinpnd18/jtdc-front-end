using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

public partial class WebPortal_Tender_Pay : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = new Tender();
    List<Tender> listT = new List<Tender>();
    string strRetVal = "";
    private int pageSize = 10;
    private int pageIndex = 1;
    private List<Tender> objList;
    private int category = 6;
    private string NewDirectory;
    private string retVal;
    private string tablemaxid;
    #endregion

    #region Member Function
    private void FillTenderNo()
    {
        objTender.Action = "P";
        List<Tender> lstdp = new List<Tender>();
        using (TenderBLClient proxy = new TenderBLClient())
        {
            lstdp = proxy.Fillddlst(objTender);
        }
        ddlTenderNo.DataSource = lstdp;
        ddlTenderNo.DataValueField = "TenderNo";
        ddlTenderNo.DataTextField = "TenderNo";
        ddlTenderNo.DataBind();
        ddlTenderNo.Items.Insert(0, new ListItem("--SELECT--", "0"));

    }
    public void FillWork()
    {
        objTender.Action = "F";
        objTender.TenderNo = ddlTenderNo.SelectedValue;
        List<Tender> lstwdp = new List<Tender>();
        using (TenderBLClient proxy = new TenderBLClient())
        {
            lstwdp = proxy.FillWNddlst(objTender);
        }
        ddlWork.DataSource = lstwdp;
        ddlWork.DataValueField = "TenderId";
        ddlWork.DataTextField = "WorkNo";
        ddlWork.DataBind();
        ddlWork.Items.Insert(0, new ListItem("--SELECT--", "0"));

    }
    //private string SaveData(int finishStatus)
    //{
    //    string strRetval = "";
    //    objTender = new Tender();
    //    try
    //    {
    //        if (ViewState["DOCLIST"] == null || ((List<Tender>)ViewState["DOCLIST"]).Count == 0)
    //        {
    //            //txtLicenseNumber.Focus();
    //            strRetval = FupFile.ClientID + ";Please Upload Document(s)!";
    //            string[] outValues = strRetval.Split(';');
    //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');", true);
    //            outValues = null;
    //        }
    //        else
    //        {
    //            objTender.Action = "A";
    //            objTender.TenderId = int.Parse(ddlWork.SelectedValue);
    //            objTender.TenderList = (List<Tender>)ViewState["DOCLIST"];
    //            objTender.BidId = int.Parse(hdnBidId.Value);
    //            objTender.FinishStatus = finishStatus;
    //            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
    //            using (TenderBLClient proxy = new TenderBLClient())
    //            {
    //                retVal = proxy.ManageBidderDocs(objTender);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        objTender = null; strRetval = null;
    //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
    //    }
    //    finally { objTender = null; objList = null; }
    //    return retVal;
    //}
    private string SaveData(int p,decimal amount)
    {
        try
        {
            objTender.Action = "C";
            objTender.TenderId = int.Parse(ddlWork.SelectedValue);
            if (p == 1)
                objTender.EMD = decimal.Parse(txtEMDAMt.Text);
            else
                objTender.CostofBOQ = decimal.Parse(txtBOQAmt.Text);
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.ManageBidderDocs(objTender);
            }
        }
        catch (Exception ex)
        {
            objTender = null; 
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
        }
    finally { objTender = null; objList = null; }
    return retVal;
    }
    private void paymentStatus(string Message)
    {
        try 
        {
            objTender = new Tender();
            objTender.Action = "D";
            objTender.TenderId=int.Parse(ddlWork.SelectedValue);
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            objList = new List<Tender>();
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewBidderDocs(objTender);
            }
            if (objList.Count > 0)
            {
                if (objList[0].EMDStatus == 1)
                {
                    btnPayEMD.Enabled = false;
                    btnPayEMD.Text = "Paid";
                }
                if (objList[0].BOQStatus == 1)
                {
                    btnPayBOQ.Enabled = false;
                    btnPayBOQ.Text = "Paid";
                }
                if (btnPayEMD.Text == "Paid" && btnPayBOQ.Text == "Paid")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + Message + "');window.location='RequestBidderView.aspx?linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location.replace(window.location.href);", true);
                }
            }
        }
        catch (Exception ex)
        { }
       
    }
    #endregion

    #region Dropdownlist Event
    protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillWork();
    }
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Session Expired!');window.location='BidderLogin.aspx';", true);
        }
        if (!IsPostBack)
        {
            FillTenderNo();
            objList = new List<Tender>();
            ViewState["DOCLIST"] = objList;
            txtEMDAMt.Text = Request.QueryString["EMD"];
            txtBOQAmt.Text=Request.QueryString["BOQ"];
            txtEMDAMt.Enabled = false;
            txtBOQAmt.Enabled = false;
           
            if (!string.IsNullOrEmpty(Request.QueryString["Tid"]))
            {
                ddlTenderNo.SelectedValue = Request.QueryString["TName"];
                FillWork();
                ddlWork.SelectedValue = Request.QueryString["Tid"];
                ddlTenderNo.Enabled = false;
                ddlWork.Enabled = false;
                //paymentStatus();
            }
        }
    }
    #endregion

    #region Button Click Events
    protected void btnPayEMD_Click(object sender, EventArgs e)
    {
        retVal = (string)SaveData(1,decimal.Parse(txtEMDAMt.Text.Trim()));
        string Message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
        paymentStatus(Message);
        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location.replace(window.location.href);", true);
       
    }

   
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='RequestBidderView.aspx?linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
    }
    protected void btnPayBOQ_Click(object sender, EventArgs e)
    {
        retVal = (string)SaveData(2,decimal.Parse(txtBOQAmt.Text.Trim()));
        string Message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
        paymentStatus(Message);
        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location.replace(window.location.href);", true);
       
    }
    #endregion
}