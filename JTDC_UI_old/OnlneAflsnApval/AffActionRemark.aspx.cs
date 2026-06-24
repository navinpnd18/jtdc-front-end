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
        grdRemark.DataSource = list;
        grdRemark.DataBind();



    }
   
    protected void grdRemark_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
}