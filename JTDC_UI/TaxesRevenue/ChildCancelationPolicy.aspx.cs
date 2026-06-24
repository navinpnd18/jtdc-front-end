#region Page Info
//**********************************************************************************************
// File Name             : ChildCancelation.aspx
// Description           : This page Create Child Booking Discount
// Created by            :  Swapan Banerjee
// Created on            :  24-Mar-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TR_CHILD_BOOKING_POL_VIEW,USP_JTDC_TR_CHILD_BOOKING_POL_ADD
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TaxRevenue;
using System.ServiceModel;
using System.Globalization;


    public partial class ChildCancelationPolicy : System.Web.UI.Page
    {
        private void SetIntialValue()
        {
            ViewState["CurrentList"] = new List<ChildBooking>();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Form.DefaultFocus = ddBookingCategory.ClientID;
                Form.DefaultButton = btnSubmit.UniqueID; 
                GetBookingCat();
                SetIntialValue();
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                    ButtonText();
                }
                
            }
        }
        /// <summary>
        /// Validating the main controls before submit
        /// </summary>
        /// <returns></returns>
        private string ValidateMastControls()
        {
            if (ddBookingCategory.SelectedValue == "0")
            {
                return ddBookingCategory.ClientID + ";Please Select Booking Category !";
            }
            if (gvChildBooking.Rows.Count == 0 && hdnId.Value=="0")
            {
                return ddAgeFrom.ClientID + ";Please add at least one detail !";
            }
            if (hdnId.Value != "0")
            {
                return ValidateDtlsControls();
            }
            return "1";
        }
        /// <summary>
        /// Validating controls for Before adding data on grid view
        /// </summary>
        /// <returns></returns>
        private string ValidateDtlsControls()
        {
            string strRetVal=string.Empty;
            if (ddAgeFrom.SelectedValue == "0")
            {
                return ddAgeFrom.ClientID+";Please select Age From !";
            }
            if (ddAgeTo.SelectedValue == "0")
            {
                return ddAgeTo.ClientID+";Please select Age To !";
            }
            if (Convert.ToInt32(ddAgeFrom.SelectedValue) > Convert.ToInt32(ddAgeTo.SelectedValue))
            {
                return ddAgeTo.ClientID + ";From age Cannot be Greater than To Age !";
            }


            if (CommonHelper.ValidateTextbox_Mandatory_Decimal(txtDiscountInPer, "Discount (In %)", 10) != "PASS")
            {
                return txtDiscountInPer.ClientID + ";" + CommonHelper.ValidateTextbox_Mandatory_Decimal(txtDiscountInPer, "Discount (In %)", 10);
            }
            if (txtDescription.Text == string.Empty)
            {
                return txtDescription.ClientID + ";Please Enter Description !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtDescription, "Description") != "PASS")
                {
                    return txtDescription.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescription, "Description");
                }

            }
            if ((strRetVal=ValidateGridview()) != "1")
            {
                return strRetVal;
            }
            return "1";
        }
        /// <summary>
        /// Get Booking Category
        /// </summary>
        private void GetBookingCat()
        {
            ChildBooking objCb = new ChildBooking();
            List<ChildBooking> lstCb = new List<ChildBooking>();
            try
            {

                objCb.Action = "BC";


                using (TaxRevenueClient proxyTr = new TaxRevenueClient())
                {
                    lstCb = proxyTr.ViewChildBookingPol(objCb);
                }
                if (lstCb.Count > 0)
                {


                    ddBookingCategory.DataSource = lstCb;
                    ddBookingCategory.DataTextField = "BookingCat";
                    ddBookingCategory.DataValueField = "BookingCatId";
                    ddBookingCategory.DataBind();
                    ddBookingCategory.Items.Insert(0, new ListItem("-- Select --", "0"));

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objCb = null;
                lstCb = null;
            }
        }
        /// <summary>
        /// Getting data for editing
        /// </summary>
        private void GetData()
        {
            ChildBooking objCb = new ChildBooking();
            List<ChildBooking> lstCb = new List<ChildBooking>();
            try
            {

                objCb.Action = "E";
                objCb.ChildBookingPolId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                objCb.PageNo = 1;
                objCb.PageSize = 10;
                ddAgeFrom.Enabled = false;
                ddAgeTo.Enabled = false;
                using (TaxRevenueClient proxyTr = new TaxRevenueClient())
                {
                    lstCb = proxyTr.ViewChildBookingPol(objCb);

                }
                if (lstCb.Count > 0)
                {

                    hdnId.Value = lstCb[0].ChildBookingPolId.ToString();
                    ddAgeFrom.SelectedValue = lstCb[0].AgeFrom.ToString();
                    ddAgeTo.SelectedValue = lstCb[0].AgeTo.ToString();
                    txtDiscountInPer.Text = lstCb[0].DiscountPercnt.ToString();
                    txtDescription.Text = lstCb[0].Description;
                    ddBookingCategory.SelectedValue = lstCb[0].BookingCatId.ToString();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                objCb = null;
                lstCb = null;
            }
        }
        /// <summary>
        /// validating data before adding on grid view
        /// </summary>
        private string ValidateGridview()
        {
             List<ChildBooking> liCb = (List<ChildBooking>)ViewState["CurrentList"];
            
             var v = liCb.Where(x => Convert.ToInt32(ddAgeFrom.SelectedValue)<x.AgeTo && Convert.ToInt32(ddAgeTo.SelectedValue)> x.AgeFrom).Count();
             if (v > 0 )
             {
                 return ddAgeFrom.ClientID + ";Duplicate value !";
             }
             return "1";
        }
        /// <summary>
        /// Default data
        /// </summary>
        private void ResetDtlsControls()
        {
           
            ddAgeFrom.SelectedValue="0";
            ddAgeTo.SelectedValue = "0";
            txtDiscountInPer.Text = "0.00";
            txtDescription.Text = string.Empty;

        }
        /// <summary>
        /// Adding details in gridview
        /// </summary>
        private void AddMore()
        {
            
            List<ChildBooking> liCb = (List<ChildBooking>)ViewState["CurrentList"];
            ChildBooking objCb= new ChildBooking();
            
            try
            {

                objCb.BookingCatId = Convert.ToInt32(ddBookingCategory.SelectedValue);
                objCb.AgeFrom = Convert.ToInt32(ddAgeFrom.SelectedValue);
                objCb.AgeTo = Convert.ToInt32(ddAgeTo.SelectedValue);
                objCb.DiscountPercnt = Convert.ToDecimal(txtDiscountInPer.Text);
                objCb.Description = txtDescription.Text.Trim();
                liCb.Add(objCb);
                ViewState["CurrentList"] = liCb;
                gvChildBooking.DataSource = liCb;
                gvChildBooking.DataBind();
                ResetDtlsControls();


            }

            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                liCb = null;
                objCb = null;
            }
        }
        /// <summary>
        /// Submit data for insert or edit
        /// </summary>
        private void AddChildBookingPol()
        {
            string strRetVal=string.Empty;
            ChildBooking objCb = new ChildBooking(); ;
            ChildBooking objCb1 = null;
            int intOutP = 0;
            List <ChildBooking> li=new List<ChildBooking>();
            try
            {
                if ((strRetVal = ValidateMastControls()) == "1")
                {
                    if (hdnId.Value == "0")
                    {
                      
                        objCb.Action = "A";

                        objCb.BookingCatId = Convert.ToInt32(ddBookingCategory.SelectedValue);
                        objCb.xmldata = (List<ChildBooking>)ViewState["CurrentList"];
                        using (TaxRevenueClient tc = new TaxRevenueClient())
                        {
                            strRetVal = tc.AddChildBookingPol(objCb);
                        }
                        if (int.TryParse(strRetVal, out intOutP))
                        {
                            strRetVal = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetVal));
                        }
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strRetVal + "');window.location='ChildCancelationPolicy.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }
                    else
                    {
                        objCb1 = new ChildBooking();
                        objCb.Action = "U";
                        objCb1.ChildBookingPolId = Convert.ToInt32(hdnId.Value);
                        objCb1.BookingCatId = Convert.ToInt32(ddBookingCategory.SelectedValue);
                        objCb1.AgeFrom = Convert.ToInt32(ddAgeFrom.SelectedValue);
                        objCb1.AgeTo = Convert.ToInt32(ddAgeTo.SelectedValue);
                        objCb1.DiscountPercnt = Convert.ToDecimal(txtDiscountInPer.Text.Trim());
                        objCb1.Description = txtDescription.Text;
                        li.Add(objCb1);
                        objCb.BookingCatId = Convert.ToInt32(ddBookingCategory.SelectedValue);
                        objCb.xmldata = li;
                        using (TaxRevenueClient tc = new TaxRevenueClient())
                        {
                            strRetVal = tc.AddChildBookingPol(objCb);
                        }
                        if (int.TryParse(strRetVal, out intOutP))
                        {
                            strRetVal = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetVal));
                        }
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strRetVal + "');window.location='viewChildCanlsnPlocy.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

                    }
                   
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strRetVal + "');window.location='viewChildCanlsnPlocy.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            finally
            {
                strRetVal = null;
                objCb = null;
            }
        }
        /// <summary>
        /// Set button text on Edit or Insert
        /// </summary>
        private void ButtonText()
        {

            if (hdnId.Value == "0")
            {

                btnSubmit.Text = "Submit";
                btnReset.Text = "Reset";
                ancAddMore.Visible = true;

            }
            else
            {
                btnSubmit.Text = "Update";
                btnReset.Text = "Cancel";
                ancAddMore.Visible = false;
            }
        }

        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            string strRetVal=string.Empty;
            if ((strRetVal = ValidateDtlsControls()) == "1")
            {
                AddMore();
            }
            else
            {
                string[] outValues = strRetVal.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Are you sure, Want to Reset? '))window.location='ChildCancelationPolicy.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Are you sure, Want to Cancel? '))window.location='viewChildCanlsnPlocy.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddChildBookingPol();
        }

    }
