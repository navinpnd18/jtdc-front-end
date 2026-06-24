#region Page Info
//**********************************************************************************************
// File Name             : MakePayment.aspx.cs
// Description           : This page is for Make Payment of Offline Hotel Booking
// Created by            :  Kunja Bihari Sahoo
// Created on            :  22/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_OFFLINE_HOTELBOOKING_ADD,USP_JTDC_HM_OFFLINE_HOTELBOOKING_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using CommonService;


    public partial class addBillGeneration : System.Web.UI.Page
    {
        OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
        List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
        decimal lgTots = 0;
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string message = string.Empty;

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
            txtCheckInDate.Attributes.Add("readonly", "readonly");
            txtCheckOutDate.Attributes.Add("readonly", "readonly");
            txtActualCheckOutDate.Attributes.Add("readonly", "readonly");
            txtActualCheckinTime.Attributes.Add("readonly", "readonly");
            txtActualCheckOutTime.Attributes.Add("readonly", "readonly");
            txtActualCheckInDate.Attributes.Add("readonly", "readonly");
            txtBillDate.Attributes.Add("readonly", "readonly");
            txtIssueDate.Attributes.Add("readonly", "readonly");
            if (!IsPostBack)
            {
                divDetails.Visible = false;
                lblMsg.Visible = false;
            }
        }
        #endregion
        #region Member Function
        protected void GetDetails()
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {
                objHotelBooking.Action = "GB";

                if (CommonHelper.ValidateTextbox_First_Char(txtORSNo, "O.R.S No. ")!= "PASS")
                {
                    txtORSNo.Focus();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + CommonHelper.ValidateTextbox_First_Char(txtORSNo, "O.R.S No. ") + "');", true);
                    
                }
                objHotelBooking.BookingRefNo = txtORSNo.Text;
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }

                if (lstHotelBooking.Count > 0)
                {
                    lblMsg.Visible = false;
                    divDetails.Visible = true;
                    hdnBookingID.Value = lstHotelBooking[0].BookingID.ToString();
                    txtCheckInDate.Text = lstHotelBooking[0].CheckinDate.ToString();
                    txtCheckOutDate.Text = lstHotelBooking[0].CheckOutDate.ToString();
                    lblTotalAmount.Text = lstHotelBooking[0].TotalAmount.ToString();
                    txtActualCheckinTime.Text = lstHotelBooking[0].CheckinTime.ToString();
                    hdnSubTotal.Value = lstHotelBooking[0].Amount.ToString();
                    hdnRounded.Value = lstHotelBooking[0].ChequeDDNo.ToString();
                    hdnRoundedAmt.Value = lstHotelBooking[0].Discount.ToString();
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "No records found...!";
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objHotelBooking = null;
                lstHotelBooking = null;
            }
        }
        protected void GetCalCulatedAmount()
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {
                if ((strRetval = ValidateDate()) == "1")
                {
                    objHotelBooking.Action = "CA";
                    objHotelBooking.CheckinDate = txtCheckInDate.Text;
                    objHotelBooking.CheckOutDate = txtActualCheckOutDate.Text;
                    objHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                    using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                    {
                        lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                    }

                    if (lstHotelBooking.Count > 0)
                    {
                        lblTotalAmount.Text = lstHotelBooking[0].Amount.ToString();
                        hdnHotelID.Value = lstHotelBooking[0].PropertyID.ToString();
                        //divNote.Visible = true;
                        grdAmountDetails.DataSource = lstHotelBooking;
                        grdAmountDetails.DataBind();
                    }
                }
                else
                {
                    strRetval = ValidateDate();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objHotelBooking = null;
                lstHotelBooking = null;
            }
        }
        protected void GetTaxAmount()
        {
            lblMsg.Visible = true;
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {
                if ((strRetval = ValidateDiscount()) == "1")
                {

                objHotelBooking.Action = "NTA";
                objHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                objHotelBooking.PropertyID = Convert.ToInt32(hdnHotelID.Value);
                objHotelBooking.ExtraPersonRate = Convert.ToDecimal(hdnSubTotal.Value);
                objHotelBooking.ChequeDDNo = hdnRounded.Value;
                objHotelBooking.Discount =Convert.ToDecimal( hdnRoundedAmt.Value);
                
                objHotelBooking.Amount = Convert.ToDecimal(lblTotalAmount.Text)-Convert.ToDecimal(txtDiscount.Text);
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }

                //ViewState["PaymentDetails"] = lstHotelBooking;
                Session["PaymentDetails"] = lstHotelBooking;
                grdPaymentDetails.DataSource = lstHotelBooking;
                grdPaymentDetails.DataBind();
                }
                 else
                 {
                     strRetval = ValidateDiscount();
                     ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                 }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objHotelBooking = null;
                lstHotelBooking = null;
            }
        }
          protected string ValidateDiscount()
        {
            try
            {
                if (ValidateDate() != "1")
                {
                    return ValidateDate();
                }
                strRetval = CommonHelper.ValidateTextbox_NonMandatory_Decimal(txtDiscount, "Discount ", 10);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                return "1";
            }
            catch { return txtActualCheckOutDate.ClientID + ";Sorry ! You can not Payment Details !"; }
        }
        protected string ValidateDate()
        {
            try
            {
                if (txtActualCheckOutDate.Text == string.Empty)
                {
                    txtActualCheckOutDate.Focus();
                   return  strRetval="Actual Check Out Date can not be left blank !";              
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtActualCheckOutDate, "Actual Check Out Date ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                 if (txtActualCheckOutTime.Text == string.Empty)
                {
                    txtActualCheckOutTime.Focus();
                    return strRetval = "Actual Check Out Time can not be left blank !";
                }
                 strRetval = CommonHelper.ValidateTextbox_First_Char(txtActualCheckOutTime, "Actual Check Out Time ");
                 if (strRetval != "PASS")
                 {
                     return strRetval;
                 }
                 if (txtCheckInDate.Text != "" && txtActualCheckOutDate.Text != "")
                 {
                     if (Convert.ToDateTime(txtCheckInDate.Text) > Convert.ToDateTime(txtActualCheckOutDate.Text))
                     {
                         txtActualCheckOutDate.Focus();
                         return strRetval = "Actual Check Out Date cannot before Check In Date ";
                     }
                 }
                 
                return "1";
            }
            catch { return txtActualCheckOutDate.ClientID + ";Sorry ! You can not Payment Details !"; }
        }
        protected string ValidateAll()
        {
            try
            {
                if (txtActualCheckOutDate.Text == string.Empty)
                {
                    txtActualCheckOutDate.Focus();
                    return strRetval = "Actual Check Out Date can not be left blank !";
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtActualCheckOutDate, "Actual Check Out Date ");
                if (strRetval != "PASS")
                {
                    txtActualCheckOutDate.Focus();
                    return strRetval;
                }
                if (txtActualCheckOutTime.Text == string.Empty)
                {
                    txtActualCheckOutTime.Focus();
                    return strRetval = "Actual Check Out Time can not be left blank !";
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtActualCheckOutTime, "Actual Check Out Time ");
                if (strRetval != "PASS")
                {
                    txtActualCheckOutTime.Focus();
                    return strRetval;
                }
                if (txtCheckInDate.Text != "" && txtActualCheckOutDate.Text != "")
                {
                    if (Convert.ToDateTime(txtCheckInDate.Text) > Convert.ToDateTime(txtActualCheckOutDate.Text))
                    {
                        txtActualCheckOutDate.Focus();
                        return strRetval = "Actual Check Out Date cannot before Check In Date ";
                    }

                }
               
                if (hdnHotelID.Value == "")
                {
                    btnGenerate.Focus();
                    return strRetval = "Please Click on Calculate Total AMount button !";
                }

                strRetval = CommonHelper.ValidateTextbox_NonMandatory_Decimal(txtDiscount, "Discount ", 10);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }



                if (txtBillDate.Text == string.Empty)
                {
                    txtBillDate.Focus();
                    return strRetval = "Invoice Date can not be left blank !";
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtBillDate, "Bill Date ");
                if (strRetval != "PASS")
                {
                    txtBillDate.Focus();
                    return strRetval;
                }



                strRetval = CommonHelper.ValidateTextbox_First_Char(txtIssueDate, "Issue Date ");
                if (strRetval != "PASS")
                {
                    txtIssueDate.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtChqDDNo, "Cheque/DD No. ");
                if (strRetval != "PASS")
                {
                    txtChqDDNo.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtRemarks, "Remarks ", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                
                return "1";
            }
            catch { return txtActualCheckOutDate.ClientID + ";Sorry ! You can not Generate Bill !"; }
        }
        protected void AddPaymentDetails()
        {
            
            OfflineHotelBooking objUpdateHotelBooking = new OfflineHotelBooking();
            try
            {

                if ((strRetval = ValidateAll()) == "1")
                {
                    objUpdateHotelBooking.Action = "G";
                    objUpdateHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                    objUpdateHotelBooking.BookingRefNo = txtORSNo.Text;
                    objUpdateHotelBooking.PropertyID = Convert.ToInt32(hdnHotelID.Value);
                    objUpdateHotelBooking.CheckinDate = txtCheckInDate.Text;
                    objUpdateHotelBooking.CheckOutDate = txtActualCheckOutDate.Text;
                    objUpdateHotelBooking.CheckinTime = txtActualCheckinTime.Text;
                    objUpdateHotelBooking.CheckOutTime = txtActualCheckOutTime.Text;
                    objUpdateHotelBooking.Amount = Convert.ToDecimal(lblTotalAmount.Text);
                    objUpdateHotelBooking.Discount = Convert.ToDecimal(txtDiscount.Text);
                    string XMLAmount = Session["PaymentDetails"] == null ? "" : CommonHelper.SerializeToXMLString(Session["PaymentDetails"]);
                    objUpdateHotelBooking.XMLAmountDetails = XMLAmount;
                   
                    objUpdateHotelBooking.ModeOfPayment = Convert.ToInt32(rbnModeOfPayment.SelectedValue);
                    objUpdateHotelBooking.BillDate = txtBillDate.Text;
                    //if (Convert.ToInt32(rbnModeOfPayment.SelectedValue) != 1)
                    //{
                    //    objUpdateHotelBooking.IssueDate = txtIssueDate.Text;
                    //    objUpdateHotelBooking.ChequeDDNo = txtChqDDNo.Text;
                    //}
                    //else
                    //{
                    //    objUpdateHotelBooking.IssueDate = "";
                    //    objUpdateHotelBooking.ChequeDDNo = "";
                    //}

                    if (Convert.ToInt32(rbnModeOfPayment.SelectedValue) == 2 || Convert.ToInt32(rbnModeOfPayment.SelectedValue) == 3)
                    {
                        objUpdateHotelBooking.IssueDate = txtIssueDate.Text;
                        objUpdateHotelBooking.ChequeDDNo = txtChqDDNo.Text;
                    }
                    else if (Convert.ToInt32(rbnModeOfPayment.SelectedValue) == 4)
                    {

                        objUpdateHotelBooking.ChequeDDNo = txtRefNo.Text;
                    }
                    else
                    {
                        objUpdateHotelBooking.IssueDate = "";
                        objUpdateHotelBooking.ChequeDDNo = "";
                    }
                    objUpdateHotelBooking.Remarks = txtRemarks.Text;
                    objUpdateHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objUpdateHotelBooking.ChildAge1 = txtActualCheckInDate.Text;
                    objUpdateHotelBooking.ChildAge2 = txtCheckOutDate.Text;

                    using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                    {
                        RetValue =  proxy.AddOfflineHotelDetails(objUpdateHotelBooking);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    if (rtnVal[0] == "1")
                    {
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='HotelInvoiceDetails.aspx?BID=" + hdnBookingID.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addBillGeneration.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                    }
                }
                else
                {
                    strRetval = ValidateAll();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }

            catch (FaultException ex)
            {
                objUpdateHotelBooking = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            //  catch { objProperty = null; strRetval = null; }
            finally { objUpdateHotelBooking = null; }
        }
        #endregion

        protected void btnShow_Click(object sender, EventArgs e)
        {
            if (CommonHelper.Validate_Regex_Alphanumeric(txtORSNo, "O.R.S No.") == "PASS")
            {
                GetDetails();
            }
            else
            {
                txtORSNo.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtORSNo, " O.R.S No.") + "');", true);
            }
        }
        //protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    List<OfflineHotelBooking> lstPayment = (List<OfflineHotelBooking>)Session["PaymentDetails"];
        //    if (e.Row.RowType == DataControlRowType.Header)
        //    {
        //        GridView HeaderGrid = (GridView)sender;
        //        GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
        //        TableCell HeaderCell = new TableCell();
        //        HeaderCell.Text = "Base Amount (<i class=\"ace-icon fa fa-inr icon-only bigger-110\"></i>)";
        //        //HeaderCell.CssClass = "ace-icon fa fa-inr icon-only bigger-110";
        //        //HeaderCell.
        //        HeaderGridRow.Cells.Add(HeaderCell);

        //        HeaderCell = new TableCell();
        //        HeaderCell.Text = lstPayment[0].TotalAmount.ToString();
        //        HeaderGridRow.Cells.Add(HeaderCell);
        //        //grdPaymentDetails.Controls[0].Controls.AddAt(0, HeaderGridRow);
                
        //        GridViewRow GridRow = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
        //        TableCell Cell = new TableCell();
        //        Cell.Text = "Discount (<i class=\"ace-icon fa fa-inr icon-only bigger-110\"></i>)";

        //        GridRow.Cells.Add(Cell);

        //        Cell = new TableCell();
        //        TextBox txtDiscount = new TextBox();
        //        Cell.Text = "";
        //        Cell.Controls.Add(txtDiscount);
        //        GridRow.Cells.Add(Cell);
        //        //grdPaymentDetails.Controls[0].Controls.AddAt(1, GridRow);
        //    }
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        lgTots += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TaxAmount"));
        //    }
        //    if (e.Row.RowType == DataControlRowType.Footer)
        //    {
        //        Label lblTotalPayable = (Label)e.Row.FindControl("lblTotalPayable");
        //        lblTotalPayable.Text = (lgTots + lstPayment[0].TotalAmount).ToString();
        //        //hdnRemainingPayable.Value = ((lgTots + lstPayment[0].TotalAmount) - lstPayment[0].Amount).ToString();
        //        //if (lblTotalPayable.Text != hdnRemainingPayable.Value)
        //        //{
        //        //    lblRemainingPayable.Visible = true;
        //        //    lblRemainingPayable.Text = "Remaining Payable Amount :" + hdnRemainingPayable.Value;
        //        //}
        //    }
        //}
        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            GetCalCulatedAmount();
            GetTaxAmount();
        }
        protected void btnTaxCalculate_Click(object sender, EventArgs e)
        {
            GetTaxAmount();
        }
        protected void grdAmountDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblAmount = (Label)e.Row.FindControl("lblAmount");
                //Label lblCalculation = (Label)e.Row.FindControl("lblCalculation");
                HiddenField hdnPricePerday = (HiddenField)e.Row.FindControl("hdnPricePerday");
                HiddenField hdnExtraPerson = (HiddenField)e.Row.FindControl("hdnExtraPerson");
                HiddenField hdnExtraPersonRate = (HiddenField)e.Row.FindControl("hdnExtraPersonRate");
                HiddenField hdnNoOfDay = (HiddenField)e.Row.FindControl("hdnNoOfDay");
                //if (hdnExtraPerson.Value == "1")
                //{
                //    lblCalculation.Text = "(" + hdnPricePerday.Value + "+" + hdnExtraPersonRate.Value + ")" + " x " + hdnNoOfDay.Value + " Day(s)";
                //}
                //else
                //{
                //    lblCalculation.Text = hdnPricePerday.Value + " x " + hdnNoOfDay.Value + " Day(s)";
                //}
                lgTots = lgTots + Convert.ToDecimal(lblAmount.Text);

                
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Label lblTotAmount = (Label)e.Row.FindControl("lblTotAmount");
                lblTotAmount.Text = lgTots.ToString();
                lblTotalAmount.Text = lgTots.ToString();
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddPaymentDetails();
        }
}
