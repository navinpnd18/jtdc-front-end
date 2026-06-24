#region Page Info
//**********************************************************************************************
// File Name             : PaymentDetls.aspx.cs
// Description           : View Payment Status of the Lease Property
// Created by            : Gaytri Prasad Das
// Created on            :  04-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//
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

    public partial class PaymentDetls : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        List<ClsLeasePropertyDtls> objLst = new List<ClsLeasePropertyDtls>();
        LeasePaymentConfig objLeasPymntPrpty = new LeasePaymentConfig();
        string message = string.Empty;
        decimal dcmTotDueAmt;
        decimal dcmTotIntrstAmt;
        decimal dcmTotDueWithIntrstAmt;
        decimal dcmTotSrvcTaxAmt;
        decimal dcmTotPaidAmt;
        decimal dcmTotToBePaidAmt;

        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Form.DefaultButton = this.btnShow.UniqueID.ToString();
            if (!Page.IsPostBack)
            {
                FillDropDown();
                lblShowText.Text = "Please Select a Hotel and License Holder to view Payment Status";
                divViewPymntSts.Visible = false;
                lblheading.Text = "";
            }
        }
        #endregion
        #region "Fill DropDown List"
        protected void FillDropDown()
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = 2;
                CommonHelper.PopulateList("P", ddlHotel, objFillLst);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objFillLst = null;
            }
        }
        #endregion
        #region "Show button click event"
        protected void btnShow_Click(object sender, EventArgs e)
        {
            lblShowText.Visible = false;
            divViewPymntSts.Visible = true;
            lblheading.Text = "Payment Status of the License Holder <strong>"+ ddlLessee.SelectedItem.Text+"</strong> for the property <strong>"+ddlHotel.SelectedItem.Text+"</strong> ";
            FillGridview();
        }
        #endregion
        #region "GridView Row DataBound"
        protected void grdPaymentStatusDtls_RowDataBound(object sender, GridViewRowEventArgs e)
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
                dcmTotDueAmt = dcmTotDueAmt + Convert.ToDecimal(e.Row.Cells[2].Text);
                dcmTotIntrstAmt = dcmTotIntrstAmt + Convert.ToDecimal(e.Row.Cells[4].Text);
                Label lblAmtWithInt = (Label)e.Row.FindControl("lblAmtWithInt");
                Label lblSrvcTaxAmt = (Label)e.Row.FindControl("lblSrvcTaxAmt");
                dcmTotDueWithIntrstAmt = dcmTotDueWithIntrstAmt + Convert.ToDecimal(lblAmtWithInt.Text.Trim());
                dcmTotSrvcTaxAmt = dcmTotSrvcTaxAmt + Convert.ToDecimal(lblSrvcTaxAmt.Text.Trim());
                dcmTotPaidAmt = dcmTotPaidAmt + Convert.ToDecimal(e.Row.Cells[10].Text);
                dcmTotToBePaidAmt = dcmTotToBePaidAmt + Convert.ToDecimal(e.Row.Cells[11].Text);
                               

                //e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                Label lblMonthDiff = (Label)e.Row.FindControl("lblMonthDiff");
                if (lblMonthDiff.Text == "999999999")
                {
                    lblMonthDiff.Text = "-";
                }
                if (e.Row.Cells[10].Text == "0.00")
                {
                    e.Row.Cells[10].Text = "-";
                }
                if (e.Row.Cells[11].Text == "0.00")
                {
                    e.Row.Cells[11].Text = "-";
                }
                
              
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[1].Text = "Total";
                e.Row.Cells[1].Font.Bold = true;
                e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                //e.Row.Cells[0].CssClass = "noPrint";
                //e.Row.Cells[6].CssClass = "noPrint";

                e.Row.Cells[2].Text = dcmTotDueAmt.ToString();
                e.Row.Cells[2].Font.Bold = true;
                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Right;

                e.Row.Cells[4].Text = dcmTotIntrstAmt.ToString();
                e.Row.Cells[4].Font.Bold = true;
                e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Right;

                e.Row.Cells[5].Text = dcmTotDueWithIntrstAmt.ToString();
                e.Row.Cells[5].Font.Bold = true;
                e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;

                e.Row.Cells[7].Text = dcmTotSrvcTaxAmt.ToString();
                e.Row.Cells[7].Font.Bold = true;
                e.Row.Cells[7].HorizontalAlign = HorizontalAlign.Right;

                e.Row.Cells[10].Text = dcmTotPaidAmt.ToString();
                e.Row.Cells[10].Font.Bold = true;
                e.Row.Cells[10].HorizontalAlign = HorizontalAlign.Right;

                e.Row.Cells[11].Text = dcmTotToBePaidAmt.ToString();
                e.Row.Cells[11].Font.Bold = true;
                e.Row.Cells[11].HorizontalAlign = HorizontalAlign.Right;

            }
        }
        #endregion
        #region "Fill GridView"
        protected void FillGridview()
        {
           
            try
            {
                objLeasPymntPrpty.Action = "PS";
                objLeasPymntPrpty.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
                objLeasPymntPrpty.LicenseId = Convert.ToInt32(ddlLessee.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewPaymentConfigDtls(objLeasPymntPrpty);
                }
                if (objLst.Count != 0)
                {
                    
                    grdPaymentStatusDtls.DataSource = objLst[0].ConfigDtls;
                    grdPaymentStatusDtls.DataBind();


                    if (grdPaymentStatusDtls.Rows.Count > 0)
                    {

                    }
                    else
                    {
                        grdPaymentStatusDtls.DataSource = null;
                        grdPaymentStatusDtls.DataBind();
                    }
                }
                else
                {
                    grdPaymentStatusDtls.DataSource = null;
                    grdPaymentStatusDtls.DataBind();
                    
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
        #region "Fill Lessee DropDown List"
        protected void ddlHotel_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlHotel.SelectedValue);
                CommonHelper.PopulateList("L", ddlLessee, objFillLst);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objFillLst = null;
            }
        }
        #endregion

        protected void grdPaymentStatusDtls_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
                TableCell HeaderCell = default(TableCell);

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Sl#", 1, 2, HorizontalAlign.Left, "#EBEBEB");

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Due Date", 1, 2, HorizontalAlign.Left, "#EBEBEB");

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
                ApplyGridHeaderCellStyle(HeaderCell, "Payment Status", 1, 2, HorizontalAlign.Left, "#EBEBEB");

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Payment Date", 1, 2, HorizontalAlign.Left, "#EBEBEB");

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Total paid Amount (in Rs.)", 1, 2, HorizontalAlign.Left, "#EBEBEB");

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "Amount To be paid Till (" + DateTime.Now.ToString("dd-MMM-yyyy") + ")  <br/> <br/>(G=(F+D))", 1, 2, HorizontalAlign.Left, "#EBEBEB");


                grdPaymentStatusDtls.Controls[0].Controls.AddAt(0, HeaderGridRow);

                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[8].Visible = false;
                e.Row.Cells[9].Visible = false;
                e.Row.Cells[10].Visible = false;
                e.Row.Cells[11].Visible = false;
            }
        }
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
    }
