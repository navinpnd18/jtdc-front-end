#region Page Info
//**********************************************************************************************
// File Name             : ViewLicensee.aspx.cs
// Description           : View Payment Due Of Lease Property
// Created by            : Gaytri Prasad Das
// Created on            :  08-Feb-2016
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
//Inherits="

    public partial class PaymentDue : System.Web.UI.Page
    {
        #region "Declaration"
        LeasePaymentConfig objLeasPymntPrpty = new LeasePaymentConfig();
        List<ClsLeasePropertyDtls> objLst = new List<ClsLeasePropertyDtls>();
        List<GenerateXMLDetails> objGnrtXMLDtls = new List<GenerateXMLDetails>();
        GenerateXMLDetails objGnrtXML = new GenerateXMLDetails();
        string strMsg = string.Empty;
        string message = string.Empty;
        Decimal dcmPaidAmount;
        //decimal decRentDue;
        //decimal decLateIntWithRentDue;
        //decimal decTotalDue;
        #endregion
        #region "Page load event"
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Form.DefaultFocus = this.ddlHotel.ClientID.ToString();
            this.Form.DefaultButton = this.btnShow.UniqueID.ToString();
            txtIssueDate.Attributes.Add("readonly", "readonly");
            txtPymntDate.Attributes.Add("readonly", "readonly");
            txtPymntDate.Enabled = false;
            if (!Page.IsPostBack)
            {
                FillDropDown();
                lblShowText.Text = "Please Select a Hotel and Licence Holder to view Payment Due";
                divViewPymntHist.Visible = false;
                //FillGridview();
                divPaymentDetails.Visible = false;
                trIssueDt.Visible = false;
                trChqDDNo.Visible = false;
                txtPymntDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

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
        #region "FillGridView"
        protected void FillGridview()
        {

            try
            {
                objLeasPymntPrpty.Action = "PD";
                objLeasPymntPrpty.LeasePropertyId = Convert.ToInt32(hdnHotelId.Value);//Convert.ToInt32(ddlHotel.SelectedValue);
                objLeasPymntPrpty.LicenseId = Convert.ToInt32(hdnLesseeId.Value);//Convert.ToInt32(ddlLessee.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewPaymentConfigDtls(objLeasPymntPrpty);//proxy.ViewPaymentConfigDtls(objLeasPrpty);
                }
                lblAmt.Text = "0.00";
                ChkToPay.Checked = false;
                rdbModPymnt.ClearSelection();
                rdbModPymnt.SelectedValue = "1";
                rdbModPymnt_SelectedIndexChanged(rdbModPymnt, null);
                divPaymentDetails.Visible = false;
                trIssueDt.Visible = false;
                trChqDDNo.Visible = false;
                txtIssueDate.Text = "";
                //txtPymntDate.Text = "";
                if (objLst.Count != 0)
                {
                    grdPymntDue.DataSource = objLst[0].ConfigDtls;
                    grdPymntDue.DataBind();
                }
                else
                {
                    grdPymntDue.DataSource = null;
                    grdPymntDue.DataBind();
                }
                if (grdPymntDue.Rows.Count != 0)
                {
                    divAmtHeading.Visible = true;
                    divToPay.Visible = true;
                }
                else
                {
                    divAmtHeading.Visible = false;
                    divToPay.Visible = false;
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
        #region "Show button click event"
        protected void btnShow_Click(object sender, EventArgs e)
        {
            lblShowText.Visible = false;
            divViewPymntHist.Visible = true;
            hdnHotelId.Value = ddlHotel.SelectedValue;
            hdnLesseeId.Value = ddlLessee.SelectedValue;
            FillGridview();
        }
        #endregion
        #region "GridView RowData Bound event"
        protected void grdPymntDue_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                switch (objLst[0].ConfigDtls[0].LatePaymentInterestType)
                {
                    //if Late paymnet Interest is calculated on month basis
                    case 1:
                        e.Row.Cells[5].Text = "Int. @ " + objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString() + "% per month <br/><br/> (C=A*B*" + objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString() + "/100)";
                        break;
                    //if Late paymnet Interest is calculated on year basis
                    case 2:
                        e.Row.Cells[5].Text = "Int. @ " + objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString() + "% per year <br/><br/> (C=A*B*(" + objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString() + "/12)/100)";
                        break;
                }

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //CheckBox gridCheckBox = (CheckBox)e.Row.FindControl("chkSelectSingle");
                //gridCheckBox.CheckedChanged += new EventHandler(gridCheckBox_CheckedChanged);
            }
            
        }
        #endregion
        #region "Gridview Row Create event"
        protected void grdPymntDue_RowCreated(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.Header)
            {
                GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
                TableCell HeaderCell = default(TableCell);

                HeaderCell = new TableCell();
                HeaderGridRow.Cells.Add(HeaderCell);
                ApplyGridHeaderCellStyle(HeaderCell, "", 1, 2, HorizontalAlign.Left, "#EBEBEB");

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
                ApplyGridHeaderCellStyle(HeaderCell, "Amount To be paid Till " + DateTime.Now.ToString("dd-MMM-yyyy") + " (in Rs.) <br/> <br/>(G=(D+F))", 1, 2, HorizontalAlign.Left, "#EBEBEB");


                grdPymntDue.Controls[0].Controls.AddAt(0, HeaderGridRow);

                e.Row.Cells[0].Visible = false;
                e.Row.Cells[1].Visible = false;
                e.Row.Cells[2].Visible = false;
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[9].Visible = false;
            }
        }
        #endregion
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
        protected void rdbModPymnt_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdbModPymnt.SelectedValue != "1")
            {
                trIssueDt.Visible = true;
                trChqDDNo.Visible = true;
            }
            else
            {
                trIssueDt.Visible = false;
                trChqDDNo.Visible = false;
            }
            txtIssueDate.Text = "";
            txtChqDDNo.Text = "";
        }

        protected void ChkToPay_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkToPay.Checked)
            {
                ShowPaymentdetails();
            }
            else
            {
                HidePaymentdetails();
            }
            lblAmt.Text = dcmPaidAmount.ToString("0.00");
            
        }
        protected void HidePaymentdetails()
        {
            divPaymentDetails.Visible = false;
            //ddlHotel.Enabled = true;
            //ddlLessee.Enabled = true;
            EnableGrid(1);
            rdbModPymnt.ClearSelection();
            rdbModPymnt.SelectedValue = "1";
            rdbModPymnt_SelectedIndexChanged(rdbModPymnt, null);
        }
        protected void ShowPaymentdetails()
        {
            divPaymentDetails.Visible = true;
            //ddlHotel.Enabled = false;
            //ddlLessee.Enabled = false;
            EnableGrid(0);
        }
        #region "Enabling Grid"
        protected void EnableGrid(int intEnblCondition)
        {
            foreach (GridViewRow row in grdPymntDue.Rows)
            {
                CheckBox chkSelectSingle = (CheckBox)row.FindControl("chkSelectSingle");
                Label lblTotalAmountWithTax = (Label)row.FindControl("lblTotalAmountWithTax");

                if (intEnblCondition == 0)
                {
                    chkSelectSingle.Enabled = false;
                    
                }
                else
                {
                    chkSelectSingle.Enabled = true;
                   
                }
                if (chkSelectSingle.Checked == true)
                {
                    dcmPaidAmount = dcmPaidAmount + Convert.ToDecimal(lblTotalAmountWithTax.Text.Trim());
                }

            }

        }
        #endregion
        #region "Payment button click event"
        protected void btnPay_Click(object sender, EventArgs e)
        {
            if (SvrSdValidation() == "1")
            {
                //LeasePaymentConfig objLeasPymntPrpty = new LeasePaymentConfig();
                try
                {
                    GetPaidAmount();
                    if ((lblAmt.Text.Trim() == "0.00") || (lblAmt.Text.Trim() == ""))
                    {
                        ScriptManager.RegisterStartupScript(btnPay, this.GetType(), "Myalert", "alert('Please select month(s) to Pay');", true);
                        //HidePaymentdetails();
                        //ChkToPay.Checked = false;
                        EnableGrid(1);
                    }
                    else
                    {


                        objLeasPymntPrpty.Action = "SP";
                        // objLeasPymntPrpty.AlertBeforeDays = Convert.ToInt32(Request.QueryString["PymntDtlId"].ToString());
                        objLeasPymntPrpty.PaymentConfigId = 1;//Convert.ToInt32(Request.QueryString["PymntConfigId"].ToString());Though this value is not required I have just pass a value.
                        objLeasPymntPrpty.LeasePropertyId = Convert.ToInt32(hdnHotelId.Value);//Convert.ToInt32(ddlHotel.SelectedValue);
                        objLeasPymntPrpty.LicenseId = Convert.ToInt32(hdnLesseeId.Value);//Convert.ToInt32(ddlLessee.SelectedValue);
                        objLeasPymntPrpty.FrequencyOfPayment = Convert.ToInt32(rdbModPymnt.SelectedValue);
                        if (Convert.ToInt32(rdbModPymnt.SelectedValue) != 1)
                        {

                            objLeasPymntPrpty.AgreementFromDate = txtIssueDate.Text.Trim() == "" ? Convert.ToDateTime("01-Jan-1900") : Convert.ToDateTime(txtIssueDate.Text.Trim());
                            objLeasPymntPrpty.ChqueDDNo = txtChqDDNo.Text.Trim();
                        }
                        else
                        {
                            objLeasPymntPrpty.AgreementFromDate = Convert.ToDateTime("01-Jan-1900");
                            objLeasPymntPrpty.ChqueDDNo = "";
                        }
                        objLeasPymntPrpty.LatePaymentInterestType = 1;//1-For Full payment
                        objLeasPymntPrpty.AnnualLicenseFee = Convert.ToDecimal(lblAmt.Text.Trim());//Convert.ToDecimal(txtAmount.Text.Trim());
                        objLeasPymntPrpty.AgreementToDate = Convert.ToDateTime(txtPymntDate.Text.Trim());
                        objLeasPymntPrpty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objLeasPymntPrpty.LicenseIds = CommonHelper.SerializeToXMLString(ConvertToList());
                        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                        {
                            strMsg = proxy.MngLeasePaymentConfig(objLeasPymntPrpty);
                        }
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                        if (strMsg == "1")
                        {
                            ScriptManager.RegisterStartupScript(btnPay, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='GenerateLeasePropertyInvoice.aspx?ProprtyId=" + hdnHotelId.Value.ToString() + "&LcnseId=" + hdnLesseeId.Value.ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btnPay, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='PaymentDue.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);

                        }
                    }
                }
                catch (FaultException ex)
                {
                    //objProperty = null; strRetval = null;
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                }

                finally
                {
                    objLeasPymntPrpty = null;
                }
            }
            else
            {
                strMsg = SvrSdValidation();
                ScriptManager.RegisterStartupScript(btnPay, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
            }
        }
        #endregion
        #region "Cancel button Click event"
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("PaymentDue.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
        #endregion
        #region "Convert To List function"
        private List<GenerateXMLDetails> ConvertToList()
        {
            foreach (GridViewRow rw in grdPymntDue.Rows)
            {
                CheckBox chkSelectSingle = (CheckBox)rw.FindControl("chkSelectSingle");
                Label lblTotalAmountWithTax = (Label)rw.FindControl("lblTotalAmountWithTax");
                if (chkSelectSingle.Checked == true)
                {
                    objGnrtXML = new GenerateXMLDetails();
                    objGnrtXML.DetailsId = Convert.ToInt32(grdPymntDue.DataKeys[rw.RowIndex].Values[0].ToString());
                    objGnrtXML.ToalAmount = Convert.ToDecimal(lblTotalAmountWithTax.Text.Trim());
                    objGnrtXMLDtls.Add(objGnrtXML);
                }
            }
            return objGnrtXMLDtls;
        }
        #endregion
        #region "Get Paid Amount"
        protected void GetPaidAmount()
        {
            Decimal dcmlSelectAmount = 0;
            foreach (GridViewRow rw in grdPymntDue.Rows)
            {
                CheckBox chkSelectSingle = (CheckBox)rw.FindControl("chkSelectSingle");
                Label lblTotalAmountWithTax = (Label)rw.FindControl("lblTotalAmountWithTax");
                if (chkSelectSingle.Checked == true)
                {
                    dcmlSelectAmount = dcmlSelectAmount+ Convert.ToDecimal(lblTotalAmountWithTax.Text.Trim());
                }
            }
            lblAmt.Text = dcmlSelectAmount.ToString("0.00");

        }
        #endregion
        #region "Function for Serverside validation"
        public string SvrSdValidation()
        {
            try
            {
                strMsg = CommonHelper.CheckDate(txtPymntDate, "Payment Date");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.CheckTodaysDate(txtPymntDate, "Payment Date");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                return "1";
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
