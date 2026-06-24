
#region Page Info
//**********************************************************************************************
// File Name             : RptOnHotelRevenue.aspx.cs
// Description           : This page View Hotel Booking Revenue Details date wise
// Created by            :  Subhashree Chinaray
// Created on            :  05/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  [USP_JTDC_Rpt_RevenueCollectionView] 
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.ServiceModel;
using System.Globalization;
using System.IO;
using TaxRevenue;
using System.Web.UI.WebControls;

public partial class TaxesRevenue_RptOnRevenueDetail : System.Web.UI.Page
{
    #region MemberVariable
    ReportRavenue objReportRavenue = new ReportRavenue();
    List<ReportRavenue> ObjList = new List<ReportRavenue>();
    DateTime FromDt;
    DateTime Todt;
    #endregion

    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            if (!string.IsNullOrEmpty(Request.QueryString["Fromdate"]))
            {
                hdnFromDt.Value = Request.QueryString["Fromdate"].ToString();
            }
            if (!string.IsNullOrEmpty(Request.QueryString["Todate"]))
            {
                hdnToDt.Value = Request.QueryString["Todate"].ToString();
            }
            if (!string.IsNullOrEmpty(Request.QueryString["Year"]))
            {
                hdnYr.Value = Request.QueryString["Year"];
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PropertyId"]))
            {
                hdnProId.Value = Request.QueryString["PropertyId"];
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PropertyTypeId"]))
            {
                hdnProTypeId.Value = Request.QueryString["PropertyTypeId"];
            }

            FillGridview();

        }
    }
    #endregion 

    #region MemberFunction
    protected void FillGridview()
    {

        objReportRavenue.Action = "VW";
        objReportRavenue.PropertyTypeID = Convert.ToInt32(hdnProTypeId.Value);
        objReportRavenue.FromDate = hdnFromDt.Value;
        objReportRavenue.FromTo = hdnToDt.Value;
        objReportRavenue.PropertyID = Convert.ToInt32(hdnProId.Value);
        objReportRavenue.FinYearId = Convert.ToInt32(hdnYr.Value);
       
       
        using (TaxRevenueClient proxy = new TaxRevenueClient())
        {
            ObjList = proxy.GetRevenueRptDetail(objReportRavenue);
        }
        grdTransport.DataSource = ObjList;
        grdTransport.DataBind();




        if (grdTransport.Rows.Count > 0)
        {
           Label lblDateHeader =(Label)grdTransport.HeaderRow.FindControl("lblDateHeader");
           if (hdnProTypeId.Value == "1" || hdnProTypeId.Value == "2")
           {
               lblDateHeader.Text = "Invoice Generate Date";
           }
           else if (hdnProTypeId.Value == "4" || hdnProTypeId.Value == "9")
           {
               lblDateHeader.Text = "Booking Date";
           }
           List<ReportRavenue> result = ObjList.GroupBy(l => l.TaxType).Select(cl => new ReportRavenue { 
                                          TaxType = cl.First().TaxType, TaxAmount = cl.Sum(c => c.TaxAmount), }).ToList();
           string TotalTax = string.Empty;
           foreach (ReportRavenue item in result)
           {
               TotalTax = "Total " + item.TaxType + "-" + item.TaxAmount + "</br>" + TotalTax;
           }
           Label lblTTaxAmount = (Label)grdTransport.FooterRow.FindControl("lblTTaxAmount");
           lblTTaxAmount.Text = TotalTax;

           List<ReportRavenue> lstresult = ObjList.GroupBy(l => l.BookingRefNo).Select(cl => new ReportRavenue
           {
               Revenue = cl.First().Revenue,
               AgentComision = cl.First().AgentComision,
               Tax = cl.First().Tax
           }).ToList();

           decimal totalRevenue = lstresult.AsEnumerable().Sum(row => row.Revenue);
            Label lblTRevenue = (Label)grdTransport.FooterRow.FindControl("lblTRevenue");
            lblTRevenue.Text = totalRevenue.ToString();

            decimal totalAgentCommi = lstresult.AsEnumerable().Sum(row => row.AgentComision);
            Label lblTAgentComm = (Label)grdTransport.FooterRow.FindControl("lblTAgentComm");
            lblTAgentComm.Text = totalAgentCommi.ToString();

            decimal totalTax = lstresult.AsEnumerable().Sum(row => row.Tax);
            Label lblTTax = (Label)grdTransport.FooterRow.FindControl("lblTTax");
            lblTTax.Text = totalTax.ToString();
        }

    }
    #endregion
}