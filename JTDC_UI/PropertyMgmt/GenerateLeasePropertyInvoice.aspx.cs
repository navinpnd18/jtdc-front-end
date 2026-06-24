#region Page Info
//**********************************************************************************************
// File Name             : GenerateLeasePropertyInvoice.aspx.cs
// Description           : To view Payment Invoice Details

// Created by            : Gaytri Prasad Das
// Created on            : 11-Mar-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       : USP_JTDC_PRO_LEASE_MANAGE_PAYMENTCONFIG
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


    public partial class GenerateLeasePropertyInvoice : System.Web.UI.Page
    {
        LeasePaymentConfig objLeasPymntPrpty = new LeasePaymentConfig();
        List<ClsLeasePropertyDtls> objLst = new List<ClsLeasePropertyDtls>();
        decimal dcmTotalPymnt=0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillData();

            }
        }
        #region "Fill Data"
        protected void FillData()
        {
            
            try
            {
                objLeasPymntPrpty.Action = "IV";
                objLeasPymntPrpty.LeasePropertyId = Convert.ToInt32(Request.QueryString["ProprtyId"].ToString());
                objLeasPymntPrpty.LicenseId = Convert.ToInt32(Request.QueryString["LcnseId"].ToString());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewPaymentConfigDtls(objLeasPymntPrpty);
                }
                if (objLst.Count != 0)
                {

                    lblHotel.Text = objLst[0].ConfigDtls[0].LeasePropertyName;
                    lblLessee.Text = objLst[0].ConfigDtls[0].LesseeName;
                    lblAgrmntPrd.Text = objLst[0].ConfigDtls[0].AgreementPeriod;
                    lblAnulLcnsFee.Text = objLst[0].ConfigDtls[0].AnnualLicenseFee.ToString();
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
                    //lblSrvcTax.Text = objLst[0].ConfigDtls[0].ServiceTax.ToString();
                    lblAnualIncrmnt.Text = objLst[0].ConfigDtls[0].AnnualIncrement.ToString();
                    if (objLst[0].ConfigDtls[0].AutoAlertType == 1)
                    {
                        lblAutoAlrt.Text = "Yes";
                        trAlert.Visible = true;
                        lblAlrtBfrDys.Text = objLst[0].ConfigDtls[0].AlertBeforeDays.ToString();
                    }
                    else
                    {
                        lblAutoAlrt.Text = "No";
                        trAlert.Visible = false;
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
                e.Row.Cells[8].Text = Convert.ToDecimal((e.Row.Cells[8].Text)).ToString("0.00");
                dcmTotalPymnt = dcmTotalPymnt + Convert.ToDecimal(e.Row.Cells[8].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[7].Text = "Total Paid Amount";
                e.Row.Cells[7].Font.Bold = true;
                e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Left;
                

                e.Row.Cells[8].Text = dcmTotalPymnt.ToString("0.00");
                e.Row.Cells[8].Font.Bold = true;
                e.Row.Cells[8].HorizontalAlign = HorizontalAlign.Right;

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
                ApplyGridHeaderCellStyle(HeaderCell, "Amount paid on " + DateTime.Now.ToString("dd-MMM-yyyy") + " (in Rs.) <br/> <br/>(G=D+F)", 1, 2, HorizontalAlign.Left, "#EBEBEB");


                grdInvoiceDtls.Controls[0].Controls.AddAt(0, HeaderGridRow);

                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[8].Visible = false;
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
