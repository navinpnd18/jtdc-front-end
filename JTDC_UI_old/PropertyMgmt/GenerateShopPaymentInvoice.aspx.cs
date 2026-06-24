#region Page Info
//**********************************************************************************************
// File Name             : GenerateShopPaymentInvoice.aspx.cs
// Description           : To view Payment Invoice Details

// Created by            : Gaytri Prasad Das
// Created on            : 14-Mar-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       : USP_JTDC_PRO_SHOP_MANAGE_PAYMENTCONFIG
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
//Inherits="

    public partial class GenerateShopPaymentInvoice : System.Web.UI.Page
    {
        ShopPaymentConfig objLeasPymntPrpty = new ShopPaymentConfig();
        List<ClsShopPropertyDtls> objLst = new List<ClsShopPropertyDtls>();
        decimal dcmTotalPymnt = 0;
        #region "Page Load Event"
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillData();
            }
        }
        #endregion
        #region "Fill Data"
        protected void FillData()
        {

            try
            {
                objLeasPymntPrpty.Action = "IV";
                objLeasPymntPrpty.ShoppingComplexId = Convert.ToInt32(Request.QueryString["ShpCmplxId"].ToString());
                objLeasPymntPrpty.ShopId = Convert.ToInt32(Request.QueryString["ShpId"].ToString());
                objLeasPymntPrpty.ShopOwnerShipId = Convert.ToInt32(Request.QueryString["ShpOwnerId"].ToString());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewShopPaymentConfigDtls(objLeasPymntPrpty);
                }
                if (objLst.Count != 0)
                {

                    lblShopComplx.Text = objLst[0].ConfigDtls[0].ShoppingComplexName;
                    lblShopNo.Text = objLst[0].ConfigDtls[0].ShopNo;
                    lblShopOwner.Text = objLst[0].ConfigDtls[0].ShopOwnerName;
                    lblAgrmntPrd.Text = objLst[0].ConfigDtls[0].AgreementPeriod;
                    lblShopArea.Text = objLst[0].ConfigDtls[0].ShopArea.ToString();
                    lblRntPerSqrFt.Text = objLst[0].ConfigDtls[0].RentPerSqrFeet.ToString();
                    lblPymntFrqncy.Text = objLst[0].ConfigDtls[0].PaymentFrequency;
                    if (objLst[0].ConfigDtls[0].LatePaymentInterestType == 1)
                    {
                        lblLatePymntIntrstTyp.Text = "Monthly";
                    }
                    else
                    {
                        lblLatePymntIntrstTyp.Text = "Yearly";
                    }
                    lblLatePymntIntrst.Text = objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString();
                    lblSrvcTax.Text = objLst[0].ConfigDtls[0].ServiceTax.ToString();
                    lblAnualIncrmnt.Text = objLst[0].ConfigDtls[0].AnnualIncrement.ToString();
                    if (objLst[0].ConfigDtls[0].AutoAlertType == 1)
                    {
                        lblAutoAlrt.Text = "Yes";
                        DaysAlrtMsg.Visible = true;
                        MsgColon.Visible = true;
                        tdDaysAlrt.Visible = true;
                        lblAlrtBfrDys.Text = objLst[0].ConfigDtls[0].AlertBeforeDays.ToString();
                    }
                    else
                    {
                        lblAutoAlrt.Text = "No";
                        DaysAlrtMsg.Visible = false;
                        MsgColon.Visible = false;
                        tdDaysAlrt.Visible = false;
                        lblAlrtBfrDys.Text = "";
                    }
                    lblheading.Text = "Payment details on " + DateTime.Now.ToString("dd-MMM-yyyy");
                    grdInvoiceDtls.DataSource = objLst[0].ConfigDtls;
                    grdInvoiceDtls.DataBind();
                }
                else
                {
                    grdInvoiceDtls.DataSource = null;
                    grdInvoiceDtls.DataBind();

                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLeasPymntPrpty = null;
                objLst = null;
            }
        }
        #endregion
        #region "GridView RowData Bound Event "
        protected void grdInvoiceDtls_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {

                switch (objLst[0].ConfigDtls[0].LatePaymentInterestType)
                {
                    //if Late paymnet Interest is calculated on month basis
                    case 1:
                        e.Row.Cells[4].Text = "Int. @ " + objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString() + "% per month <br/><br/> (C=A*B*" + objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString() + "/100)";
                        break;
                    //if Late paymnet Interest is calculated on year basis
                    case 2:
                        e.Row.Cells[4].Text = "Int. @ " + objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString() + "% per year <br/><br/> (C=A*B*(" + objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString() + "/12)/100)";
                        break;
                }

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();
                e.Row.Cells[4].Text = Convert.ToDecimal(e.Row.Cells[4].Text).ToString("0.00");
                //Label lblAmtWithInt = (Label)e.Row.FindControl("lblAmtWithInt");
                //lblAmtWithInt.Text = String.Format("{0:0.00}", lblAmtWithInt.Text.Trim());//(lblAmtWithInt.Text).ToString(String.Format("{0=0.00}"));

                //e.Row.Cells[5].Text = Convert.ToDecimal(e.Row.Cells[5].Text).ToString("0.00");
                //e.Row.Cells[7].Text = Convert.ToDecimal(e.Row.Cells[7].Text).ToString("0.00");
                e.Row.Cells[10].Text = Convert.ToDecimal((e.Row.Cells[10].Text)).ToString("0.00");
                dcmTotalPymnt = dcmTotalPymnt + Convert.ToDecimal(e.Row.Cells[10].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[9].Text = "Total Paid Amount";
                e.Row.Cells[9].Font.Bold = true;
                e.Row.Cells[9].HorizontalAlign = HorizontalAlign.Left;


                e.Row.Cells[10].Text = dcmTotalPymnt.ToString("0.00");
                e.Row.Cells[10].Font.Bold = true;
                e.Row.Cells[10].HorizontalAlign = HorizontalAlign.Right;

            }
        }
        #endregion
        #region "GridView Row Created Event"
        protected void grdInvoiceDtls_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
                TableCell HeaderCell = default(TableCell);

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "SL #", 1, 2, HorizontalAlign.Left, "#EBEBEB");

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Month", 1, 2, HorizontalAlign.Left, "#EBEBEB");

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Due Amount (in Rs.) <br/> <br/> (A)", 1, 2, HorizontalAlign.Left, "#EBEBEB");

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Interest Details", 3, 1, HorizontalAlign.Center, "#EBEBEB");


                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Tax Details", 2, 1, HorizontalAlign.Center, "#EBEBEB");
                
                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Maintainance Charges(Including Tax)<br/> <br/>(G)", 1, 2, HorizontalAlign.Left, "#EBEBEB");

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Corporation Tax <br/> <br/>(H)", 1, 2, HorizontalAlign.Left, "#EBEBEB");
                
                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Amount paid on " + DateTime.Now.ToString("dd-MMM-yyyy") + " (in Rs.) <br/> <br/>(I=(D+F+G+H))", 1, 2, HorizontalAlign.Left, "#EBEBEB");


                grdInvoiceDtls.Controls[0].Controls.AddAt(0, HeaderGridRow);

                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = false;
                e.Row.Cells[10].Visible = false;
            }
        }
        #endregion
        #region "Apply For GridHeaderCell Style"
        public static void ApplyGridHeaderCellStyle(TableCell HeaderCell, string strText, Int16 intColSpan, Int16 intRowSpan, HorizontalAlign hAlign, string ColorCode)
        {
            HeaderCell.Text = strText;
            HeaderCell.ColumnSpan = intColSpan;
            HeaderCell.RowSpan = intRowSpan;
            HeaderCell.ForeColor = System.Drawing.Color.Black;
            HeaderCell.HorizontalAlign = hAlign;
            HeaderCell.VerticalAlign = VerticalAlign.Bottom;
            HeaderCell.Style.Add("font-weight", "bold");
            HeaderCell.Style.Add("background-color", ColorCode);
            HeaderCell.Style.Add("color", "black");
            HeaderCell.Style.Add("background-repeat", "repeat-x");
            HeaderCell.Style.Add("background-position", "top");
            HeaderCell.Style.Add("vertical-align", "middle");
        }
        #endregion
    }
