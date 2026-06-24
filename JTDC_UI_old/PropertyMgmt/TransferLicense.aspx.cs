#region Page Info
//**********************************************************************************************
// File Name             : TransferLicense.aspx.cs
// Description           : Transfer Lessee License details
// Created by            : Gaytri Prasad Das
// Created on            : 08-Feb-2016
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


    public partial class TransferLicense : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        LeaseProperty objLeasPrpty = new LeaseProperty();
        FillList objFillLst = new FillList();
        List<LeaseProperty> objLst = new List<LeaseProperty>();
        string message = string.Empty;
        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
        {
            txtTransferDate.Attributes.Add("readonly", "readonly");
            this.Form.DefaultButton = this.btnTransfer.UniqueID.ToString();
            if (!Page.IsPostBack)
            {
                FillDropDown();
                //lblShowText.Text = "Please Select a Hotel to Transfer";
                ResetControls(0);
            }
        }
        #endregion
        #region "Fill DropDown List"
        protected void FillDropDown()
        {
            objFillLst = new FillList();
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
        #region "Get Lease License information details"
        private void GetLeaseLicncsDtls(int intInfoId)
        {
            objLst = new List<LeaseProperty>();
            try
            {
                objLeasPrpty.Action = "VT";
                objLeasPrpty.LeasePropertyId = intInfoId;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewLesseeDtls(objLeasPrpty);
                }
                if (objLst.Count != 0)
                {
                    lblShowText.Text = "";
                    lblShowText.Visible = false;
                    divCurntLesseeInfo.Visible = true;
                    divTrnsfrLesseeInfo.Visible = true;
                    lblCurntLeseeName.Text = objLst[0].LesseeName;
                    lblCurntLeseeMobile.Text = objLst[0].MobileNo;
                    lblCurntLeseeEmail.Text = objLst[0].EmailId;
                    lblCurntLeseeAdrs.Text = objLst[0].Address;
                    FillState();
                }
                else
                {
                    lblShowText.Visible = true;
                    lblShowText.Text = "Currently no License Holder is tagged against the selected Hotel";
                    lblCurntLeseeName.Text = "";
                    lblCurntLeseeMobile.Text = "";
                    lblCurntLeseeEmail.Text = "";
                    lblCurntLeseeAdrs.Text = "";
                    divCurntLesseeInfo.Visible = false;
                    divTrnsfrLesseeInfo.Visible = false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLst = null;
                objLeasPrpty = null;
            }

        }
        #endregion
        #region "Hotel DropDown List Selected Index Changed Event"
        protected void ddlHotel_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            try
            {
                if (ddlHotel.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(ddlHotel, this.GetType(), "Myalert", "alert('Please select a Hotel ');", true);
                    ResetControls(0);
                    ddlHotel.Focus();
                }
                else
                {
                   
                    GetLeaseLicncsDtls(Convert.ToInt32(ddlHotel.SelectedValue));
                    EnableDisableControls(2);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        #endregion
        #region "State DropDown Selected Index Changed Event"
        protected void ddlState_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlState.SelectedValue);
                CommonHelper.PopulateList("D", ddlDistrict, objFillLst);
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
         #region "Transfer button Click Event"
        protected void btnTransfer_Click(object sender, System.EventArgs e)
        {
            if (SvrSdValidation() == "1")
            {
                try
                {

                    objLeasPrpty.Action = "T";
                    objLeasPrpty.LicenseId = 0;
                    objLeasPrpty.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
                    objLeasPrpty.LesseeName = txtLeaseeName.Text.Trim();
                    objLeasPrpty.MobileNo = txtMobNo.Text.Trim();
                    objLeasPrpty.EmailId = txtEmailId.Text.Trim();
                    objLeasPrpty.StateId = Convert.ToInt32(ddlState.SelectedValue);
                    objLeasPrpty.DistrictId = Convert.ToInt32(ddlDistrict.SelectedValue);
                    objLeasPrpty.Address = txtAddress.Text.Trim();
                    objLeasPrpty.LicenseStatusId = 0;//0-License is Active
                    objLeasPrpty.TransferDate = Convert.ToDateTime(txtTransferDate.Text.Trim());
                    objLeasPrpty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objLeasPrpty.IsNewLessee = Convert.ToInt32(rdblesseeTyp.SelectedValue);//1-New Lessee,2-Existing Lessee
                    if (Convert.ToInt32(rdblesseeTyp.SelectedValue) == 1)
                    {
                        objLeasPrpty.TransferToLesseeId = 0;
                    }
                    else
                    {
                        objLeasPrpty.TransferToLesseeId = Convert.ToInt32(ddlLessee.SelectedValue);
                    }
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        strMsg = proxy.MngLeaseLicense(objLeasPrpty);
                    }
                    string[] strValue = null;
                    if (strMsg.IndexOf("~", StringComparison.CurrentCultureIgnoreCase) != -1)
                    {
                        strValue = strMsg.Split('~');
                        strMsg = strValue[0];
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                        ScriptManager.RegisterStartupScript(btnTransfer, this.GetType(), "Myalert", "alert('" + message + "\\nThe License ID of the new License Holder is " + strValue[1] + "');window.location.href='TransferLicense.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);

                    }
                    else
                    {
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                        ScriptManager.RegisterStartupScript(btnTransfer, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='TransferLicense.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);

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
                ScriptManager.RegisterStartupScript(btnTransfer, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
            }
        }
        #endregion
        #region "Cancel button Click Event"
        protected void btnCancel_Click(object sender, System.EventArgs e)
        {
            Response.Redirect("TransferLicense.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
        #endregion
        #region "Fill DropDown List"
        protected void FillState()
        {
            try
            {
                CommonHelper.PopulateList("S", ddlState);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            
        }
        #endregion
        #region "Reset Controls"
        protected void ResetControls(int intResetTyp)
        {
            if (intResetTyp == 0)
            {
                lblShowText.Visible = true;
                lblShowText.Text = "Please Select a Hotel to Transfer";
                divCurntLesseeInfo.Visible = false;
                divTrnsfrLesseeInfo.Visible = false;
                rdblesseeTyp.ClearSelection();
                rdblesseeTyp.SelectedValue = "1";
                ddlLessee.ClearSelection();
                ddlLessee.SelectedValue = "0";
                txtLeaseeName.Text = "";
                txtMobNo.Text = "";
                txtEmailId.Text = "";
                ddlState.ClearSelection();
                ddlState.SelectedValue="0";
                ddlState_SelectedIndexChanged(ddlState, null);
                txtAddress.Text = "";
                txtTransferDate.Text = "";
                divExistLessee.Visible = false;
            }
        }
        #endregion
        #region "Lessee Type Radio Button Selected Index Change"
        protected void rdblesseeTyp_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdblesseeTyp.SelectedValue == "1")
            {
                ddlLessee.ClearSelection();
                ddlLessee.SelectedValue = "0";
                divExistLessee.Visible = false;
                EnableDisableControls(1);
               
            }
            else
            {
                divExistLessee.Visible = true;
                objFillLst = new FillList();
                try
                {
                    objFillLst.FrstConditionId = Convert.ToInt32(ddlHotel.SelectedValue);
                    CommonHelper.PopulateList("TL", ddlLessee, objFillLst);
                    EnableDisableControls(3);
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
           
        }
        #endregion
        #region "Lessee DropDown Selected Index Changed Event"
        protected void ddlLessee_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableDisableControls(0);
            objLst = new List<LeaseProperty>();
            try
            {
                objLeasPrpty.Action = "P";
                objLeasPrpty.LicenseId = Convert.ToInt32(ddlLessee.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewLesseeDtls(objLeasPrpty);
                }
                if (objLst.Count != 0)
                {
                   
                    txtLeaseeName.Text = objLst[0].LesseeName;
                    txtMobNo.Text = objLst[0].MobileNo;
                    txtEmailId.Text = objLst[0].EmailId;
                    txtAddress.Text = objLst[0].Address;
                    FillState();
                    ddlState.ClearSelection();
                    if (ddlState.Items.FindByValue(objLst[0].StateId.ToString()) != null)
                    {
                        ddlState.SelectedValue = objLst[0].StateId.ToString();
                    }
                    else
                    {
                        ddlState.SelectedValue = "";
                    }
                    ddlState_SelectedIndexChanged(ddlState, null);
                    if (ddlDistrict.Items.FindByValue(objLst[0].DistrictId.ToString()) != null)
                    {
                        ddlDistrict.SelectedValue = objLst[0].DistrictId.ToString();
                    }
                    else
                    {
                        ddlDistrict.SelectedValue = "";
                    }

                }
               
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLst = null;
                objLeasPrpty = null;
            }
        }
        #endregion
        #region "Enable Disable Controls"
        protected void EnableDisableControls(int intEnbleSts)
        {
            if (intEnbleSts == 0)
            {
                txtLeaseeName.Enabled = false;
                txtMobNo.Enabled = false;
                txtEmailId.Enabled = false;
                ddlState.Enabled = false;
                ddlDistrict.Enabled = false;
                txtAddress.Enabled = false;
            }
            else if (intEnbleSts == 1)
            {
                txtLeaseeName.Enabled = true;
                txtMobNo.Enabled = true;
                txtEmailId.Enabled = true;
                ddlState.Enabled = true;
                ddlDistrict.Enabled = true;
                txtAddress.Enabled = true;
                txtLeaseeName.Text = "";
                txtMobNo.Text = "";
                txtEmailId.Text = "";
                ddlState.ClearSelection();
                ddlState.SelectedValue = "0";
                ddlState_SelectedIndexChanged(ddlState, null);
                txtAddress.Text = "";

            }
            else if (intEnbleSts == 3)
            {
                txtLeaseeName.Text = "";
                txtMobNo.Text = "";
                txtEmailId.Text = "";
                ddlState.ClearSelection();
                ddlState.SelectedValue = "0";
                ddlState_SelectedIndexChanged(ddlState, null);
                txtAddress.Text = "";
                txtLeaseeName.Enabled = false;
                txtMobNo.Enabled = false;
                txtEmailId.Enabled = false;
                ddlState.Enabled = false;
                ddlDistrict.Enabled = false;
                txtAddress.Enabled = false;

            }
            else
            {
                
                rdblesseeTyp.ClearSelection();
                rdblesseeTyp.SelectedValue = "1";
                rdblesseeTyp_SelectedIndexChanged(rdblesseeTyp, null);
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
                strMsg = CommonHelper.CheckDate(txtTransferDate, "Transfer Date");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.ValidDateCurrentdate(txtTransferDate, "Transfer Date");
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
