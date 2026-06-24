#region Page Info
//**********************************************************************************************
// File Name             : AddLicensee.aspx.cs
// Description           : Manage Lessee information details
// Created by            : Gaytri Prasad Das
// Created on            :  01-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_PRO_LEASE_MANAGE_LICENSE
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

    public partial class AddLicensee : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        LeaseProperty objLeasPrpty = new LeaseProperty();
        FillList objFillLst = new FillList();
        List<LeaseProperty> objLst = new List<LeaseProperty>();
        string message = string.Empty;
        string[] strValue = null;
        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //ddlHotel.Focus();
                this.Form.DefaultFocus = ddlHotel.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;

                FillDropDown();
                if (Request.QueryString["inPropertyId"] != null)
                {
                    GetLeaseLicncsDtlsById(Convert.ToInt32(Server.UrlDecode( Request.QueryString["inPropertyId"].ToString())));
                    this.btnSubmit.Text = "Update";
                    this.btnReset.Text = "Cancel";
                }
                else 
                {
                    this.btnSubmit.Text = "Submit";
                    this.btnReset.Text = "Reset";
                }

            }
        }
        #endregion
        #region "Submit button click event"
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (SvrSdValidation() == "1")
            {
                try
                {
                    if (Request.QueryString["LcnsId"] != null)
                    {
                        objLeasPrpty.Action = "U";
                        objLeasPrpty.LicenseId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["LcnsId"].ToString()));
                    }
                    else
                    {
                        objLeasPrpty.Action = "A";
                        objLeasPrpty.LicenseId = 0;
                    }
                    objLeasPrpty.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
                    objLeasPrpty.LesseeName = txtLeaseeName.Text.Trim();
                    objLeasPrpty.MobileNo = txtMobNo.Text.Trim();
                    objLeasPrpty.EmailId = txtEmailId.Text.Trim();
                    objLeasPrpty.StateId = Convert.ToInt32(ddlState.SelectedValue);
                    objLeasPrpty.DistrictId = Convert.ToInt32(ddlDistrict.SelectedValue);
                    objLeasPrpty.Address = txtAddress.Text.Trim();
                    objLeasPrpty.LicenseStatusId = 0;//0-License is Active 
                    objLeasPrpty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        strMsg = proxy.MngLeaseLicense(objLeasPrpty);
                    }
                    if (strMsg.IndexOf("~", StringComparison.CurrentCultureIgnoreCase) != -1)
                    {
                        strValue = strMsg.Split('~');
                        strMsg = strValue[0];
                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    if (strMsg == "4")
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
                    }
                    else if (strMsg == "1")
                    {

                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "\\nThe License ID of the new License Holder is " + strValue[1] + "');window.location.href='AddLicensee.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else if (strMsg == "2")
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewLicensee.aspx?LcnsId=" +Server.UrlDecode( Request.QueryString["LcnsId"].ToString()) + "&ddlHVal=" +Server.UrlDecode( Request.QueryString["ddlHVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else
                    {
                        if (Request.QueryString["LcnsId"] != null)
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewLicensee.aspx?LcnsId=" +Server.UrlDecode( Request.QueryString["LcnsId"].ToString()) + "&ddlHVal=" +Server.UrlDecode( Request.QueryString["ddlHVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddLicensee.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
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
                    objLeasPrpty = null;
                }
            }
            else
            {
                strMsg = SvrSdValidation();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
            }
        }
        #endregion
        #region "Fill DropDown List"
        protected void FillDropDown()
        {
            try
            {
                objFillLst.FrstConditionId = 2;
                CommonHelper.PopulateList("P", ddlHotel, objFillLst);
                CommonHelper.PopulateList("S", ddlState);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            //finally
            //{
            //    //objFillLst = null;
            //}
        }
        #endregion
        #region "Fill District DropDown List"
        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlState.SelectedValue);
                CommonHelper.PopulateList("D", ddlDistrict, objFillLst);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            //finally
            //{
            //    objFillLst = null;
            //}
        }
        #endregion
        #region "Get Lease License information details"
        private void GetLeaseLicncsDtlsById(int intDtlsId)
        {

            try
            {
                objLeasPrpty.Action = "P";
                objLeasPrpty.LicenseId = intDtlsId;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewLesseeDtls(objLeasPrpty);
                }
                if (objLst.Count != 0)
                {
                    if (ddlHotel.Items.FindByValue(objLst[0].LeasePropertyId.ToString()) == null)
                    {
                        ddlHotel.SelectedValue = "0";
                    }
                    else
                    {
                        ddlHotel.Items.FindByValue(objLst[0].LeasePropertyId.ToString()).Selected = true;
                    }
                    txtLeaseeName.Text = objLst[0].LesseeName;
                    txtMobNo.Text = objLst[0].MobileNo;
                    txtEmailId.Text = objLst[0].EmailId;
                    if (ddlState.Items.FindByValue(objLst[0].StateId.ToString()) == null)
                    {
                        ddlState.SelectedValue = "0";
                    }
                    else
                    {
                        ddlState.Items.FindByValue(objLst[0].StateId.ToString()).Selected = true;
                    }
                    ddlState_SelectedIndexChanged(ddlState, null);
                    if (ddlDistrict.Items.FindByValue(objLst[0].DistrictId.ToString()) == null)
                    {
                        ddlDistrict.SelectedValue = "0";
                    }
                    else
                    {
                        ddlDistrict.Items.FindByValue(objLst[0].DistrictId.ToString()).Selected = true;
                    }
                    txtAddress.Text = objLst[0].Address;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLst=null;
                objLeasPrpty = null;
            }

        }
        #endregion
        #region "Reset button click event"
        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["LcnsId"] != null)
            {
                Response.Redirect("ViewLicensee.aspx?LcnsId=" +Server.UrlDecode( Request.QueryString["LcnsId"].ToString()) + "&ddlHVal=" +Server.UrlDecode( Request.QueryString["ddlHVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
            }
            else
            {
                Response.Redirect("AddLicensee.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
            }
        }
        #endregion
        #region "Function for Serverside validation"
        public string SvrSdValidation()
        {
            try
            {
                strMsg = CommonHelper.Validatedropdown(ddlHotel, "Select Hotel");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtLeaseeName, "Name", 100);
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.ValidateMobile(txtMobNo, "Mobile No.", "Yes");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.ValidateEmailTextBox(txtEmailId, "Email Id", 100);
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.Validatedropdown(ddlState, "State");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.Validatedropdown(ddlDistrict, "District");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "Address", 250);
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
