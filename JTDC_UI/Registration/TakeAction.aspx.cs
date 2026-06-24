#region Page Info
//**********************************************************************************************
// File Name             : AffActionRemark.aspx.cs
// Description           : This page display details remark of Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  08/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_HOTEL_AFFILIATION_DETAILS
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Configuration;
using Models;

public partial class OnlneAflsnApval_AffActionRemark : System.Web.UI.Page
{
    HotelAffiliationE objAff = new HotelAffiliationE();
    List<HotelAffiliationE> list = new List<HotelAffiliationE>();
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
            if (!string.IsNullOrEmpty(Request.QueryString["AffId"]))
            {
                FillFacilityGridView();
                
            }
            if (Session["DesigID"].ToString() == "4")
            {
                divCategory.Visible = true;
            }
            else
            {
                divCategory.Visible = false;
            }
        }
    }
    protected void FillFacilityGridView()
    {
        objAff.Action = "RM";
        objAff.intaffilid = Convert.ToInt32(Request.QueryString["AffId"]);



        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetHotelAffiliation(objAff);
        }

    }
   
    protected void grdRemark_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        RegEntity.RegRequest loReq = new RegEntity.RegRequest();
        loReq.inActionById = Convert.ToInt32(Session["UserId"]);
        loReq.inRegId = Convert.ToInt32(Request.QueryString["RegId"]);

        string strresult, message = null;
        if (Session["DesigID"].ToString() == "4")
        {
            loReq.Action = "DGM";
            loReq.stCategory = ddlCategory.SelectedItem.Text;
            loReq.inCategoryAmt = Convert.ToInt32(ddlCategory.SelectedValue);

            if (ddlAction.SelectedIndex == 1)
            {
                loReq.bitApprovedByDGM = true;
            }
            else
            {
                loReq.bitApprovedByDGM = false;
            }
            loReq.stApprovedByDGMRemarks = txtRemarks.Text;
            using (RegBLL loRegBLL = new RegBLL())
            {
                strresult = loRegBLL.ActionByDGM(loReq);
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='../Registration/ViewRegApplication.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
        else if (Session["DesigID"].ToString() == "3")
        {
            loReq.Action = "GM";
            loReq.stApprovedByGMRemarks = txtRemarks.Text;
            if (ddlAction.SelectedIndex == 1)
            {
                loReq.bitApprovedByGM = true;
            }
            else
            {
                loReq.bitApprovedByGM = false;
            }
            using (RegBLL loRegBLL = new RegBLL())
            {
                strresult = loRegBLL.ActionByGM(loReq);
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='../Registration/ViewRegApplication.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
    }
}