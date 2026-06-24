#region Page Info
//**********************************************************************************************
// File Name             : addRestaurantInvoice.aspx.cs
// Description           : This page is for Make Payment of resturant bill
// Created by            :  Kunja Bihari Sahoo
// Created on            :  06/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_RESTAURANTBILL_ADD,USP_JTDC_HM_RESTAURANTBILL_VIEW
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


    public partial class AddRestaurantInvoice : System.Web.UI.Page
    {
        #region
        RestaurantBillDetils objBill = new RestaurantBillDetils();
        List<RestaurantBillDetils> lstBill = new List<RestaurantBillDetils>();
        decimal lgTots = 0;
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            txtBillDate.Attributes.Add("readonly", "readonly");
            txtIssueDate.Attributes.Add("readonly", "readonly");
            if (!IsPostBack)
            {
                divDetails.Visible = false;
            }
        }
        #endregion

        #region Member Function
        protected void GetDetails()
        {
            objBill = new RestaurantBillDetils();
            lstBill = new List<RestaurantBillDetils>();
            try
            {
                objBill.Action = "ID";
                objBill.ReferenceNo = txtORSNo.Text;
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstBill = proxy.GetRestaurantBillDetails(objBill);
                }

                if (lstBill.Count > 0)
                {
                    lblMsg.Visible = false;
                    divDetails.Visible = true;
                    hdnBookingID.Value = lstBill[0].BookingID.ToString();
                    hdnHotelID.Value = lstBill[0].PropertyID.ToString();
                    lblCheckinDate.Text = lstBill[0].CheckinDate.ToString();
                    lblCheckOutDate.Text = lstBill[0].CheckOutDate.ToString();
                    lblTotalAmount.Text = lstBill[0].TotalAmount.ToString();

                }
                else
                {
                    divDetails.Visible = false;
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
                objBill = null;
                lstBill = null;
            }
        }

        protected void GetTaxAmount()
        {
            objBill = new RestaurantBillDetils();
            lstBill = new List<RestaurantBillDetils>();
            try
            {
                objBill.Action = "TA";
                objBill.PropertyID = Convert.ToInt32(hdnHotelID.Value);
                objBill.TotalAmount = Convert.ToDecimal(lblTotalAmount.Text) + Convert.ToDecimal(txtMiscllaneous.Text);
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstBill = proxy.GetRestaurantBillDetails(objBill);
                }

                //ViewState["PaymentDetails"] = lstHotelBooking;
                Session["PaymentDetails"] = lstBill;
                grdPaymentDetails.DataSource = lstBill;
                grdPaymentDetails.DataBind();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objBill = null;
                lstBill = null;
            }
        }
        protected void AddPaymentDetails()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            string message = string.Empty;
            RestaurantBillDetils objBillDetails = new RestaurantBillDetils();
            try
            {
                objBillDetails.Action = "G";
                objBillDetails.BookingID = Convert.ToInt32(hdnBookingID.Value);
                objBillDetails.ReferenceNo = txtORSNo.Text;
                objBillDetails.PropertyID = Convert.ToInt32(hdnHotelID.Value);
                objBillDetails.CheckinDate = lblCheckinDate.Text;
                objBillDetails.CheckOutDate = lblCheckOutDate.Text;
                objBillDetails.TotalAmount = Convert.ToDecimal(lblTotalAmount.Text);
                objBillDetails.MiscllaneousAmount = Convert.ToDecimal(txtMiscllaneous.Text);
                objBillDetails.XMLData = Session["PaymentDetails"] == null ? "" : CommonHelper.SerializeToXMLString(Session["PaymentDetails"]);
                objBillDetails.ModeOfPayment = Convert.ToInt32(rbnModeOfPayment.SelectedValue);
                objBillDetails.BillDate = txtBillDate.Text;
                if (Convert.ToInt32(rbnModeOfPayment.SelectedValue) != 1)
                {
                    objBillDetails.IssueDate = txtIssueDate.Text;
                    objBillDetails.ChequeDDNo = txtChqDDNo.Text;
                }
                else
                {
                    objBillDetails.IssueDate = "";
                    objBillDetails.ChequeDDNo = "";
                }
                objBillDetails.Remarks = txtRemarks.Text;
                objBillDetails.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    RetValue = proxy.GenerateRestaurantBill(objBillDetails);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                if (rtnVal[0] == "504")
                {
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='PrintResturantInvoice.aspx?BID=" + hdnBookingID.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addRestaurantInvoice.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                }

            }

            catch (FaultException ex)
            {
                objBillDetails = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            //  catch { objProperty = null; strRetval = null; }
            finally { objBillDetails = null; }
        }
        #endregion
        protected void btnShow_Click(object sender, EventArgs e)
        {
            GetDetails();
        }
        protected void btnCalculateTax_Click(object sender, EventArgs e)
        {
            GetTaxAmount();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddPaymentDetails();
        }
}
