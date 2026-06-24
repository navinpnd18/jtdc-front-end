#region Page Info
//**********************************************************************************************
// File Name             : TransferShop.aspx.cs
// Description           : Transfer Shop Owner details
// Created by            : Gaytri Prasad Das
// Created on            : 16-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_JTDC_PRO_SHOPPINGCOMPLEX_MANAGE_SHOP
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

    public partial class TransferShop : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        ShoppingComplex objShopPrpty = new ShoppingComplex();
        //FillList objFillLst = new FillList();
        List<ShoppingComplex> objLst = new List<ShoppingComplex>();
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
                //lblShowText.Text = "Please Select a Shopping Complex and Shop to Transfer";
                //divCurntLesseeInfo.Visible = false;
                //divTrnsfrLesseeInfo.Visible = false;
                ResetControls(0);

            }
        }
        #endregion
        #region "Fill DropDown List"
        protected void FillDropDown()
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = 3;
                CommonHelper.PopulateList("P", ddlShopingComplx, objFillLst);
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
        #region "Fill Shop"
        protected void ddlShopingComplx_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                CommonHelper.PopulateList("LS", ddlShop, objFillLst);
                //ddlShop_SelectedIndexChanged(ddlShop, null);
                lblShowText.Visible = true;
                lblShowText.Text = "Please Select a Shopping Complex and Shop to Transfer";
                divCurntLesseeInfo.Visible = false;
                divTrnsfrLesseeInfo.Visible = false;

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
        #region "Shop DropDown List Selected Index Changed Event"
        protected void ddlShop_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlShop.SelectedValue == "0")
                {
                    //lblShowText.Text = "Please Select a Shopping Complex and Shop to Transfer";
                    //divCurntLesseeInfo.Visible = false;
                    //divTrnsfrLesseeInfo.Visible = false;
                    ScriptManager.RegisterStartupScript(ddlShop, this.GetType(), "Myalert", "alert('Please select a Shop ');", true);
                    ResetControls(0);
                    ddlShop.Focus();
                }
                else
                {
                    GetShopOwnerDtls(Convert.ToInt32(ddlShopingComplx.SelectedValue), Convert.ToInt32(ddlShop.SelectedValue));
                    EnableDisableControls(2);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        #region "Get Current Shop Owner information details"
        private void GetShopOwnerDtls(int intInfoId,int intLesseeShopId)
        {
         
                objLst = new List<ShoppingComplex>();
                try
                {
                    objShopPrpty.Action = "VT";
                    objShopPrpty.ShoppingComplexId = intInfoId;
                    objShopPrpty.ShopId = intLesseeShopId;
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        objLst = proxy.ViewShopDtls(objShopPrpty);
                    }
                    if (objLst.Count != 0)
                    {
                        lblShowText.Text = "";
                        lblShowText.Visible = false;
                        divCurntLesseeInfo.Visible = true;
                        divTrnsfrLesseeInfo.Visible = true;
                        lblCurntLeseeName.Text = objLst[0].ShopOwnerName;
                        lblCurntLeseeMobile.Text = objLst[0].MobileNo;
                        lblCurntLeseeEmail.Text = objLst[0].EmailId;
                        lblCurntLeseeAdrs.Text = objLst[0].Address;
                        FillState();
                    }
                    else
                    {
                        lblShowText.Visible = true;
                        lblShowText.Text = "Currently no Owner is tagged against the selected Shop";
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
                    //objShopPrpty = null;
                }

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
        #region "State DropDown Selected Index Changed Event"
        protected void ddlState_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            FillList objFillLst = new FillList();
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
                objShopPrpty = new ShoppingComplex();
                try
                {

                    objShopPrpty.Action = "T";
                    objShopPrpty.ShoppingComplexId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                    objShopPrpty.ShopId = Convert.ToInt32(ddlShop.SelectedValue);
                    objShopPrpty.ShopOwnerName = txtLeaseeName.Text.Trim();
                    objShopPrpty.MobileNo = txtMobNo.Text.Trim();
                    objShopPrpty.EmailId = txtEmailId.Text.Trim();
                    objShopPrpty.StateId = Convert.ToInt32(ddlState.SelectedValue);
                    objShopPrpty.DistrictId = Convert.ToInt32(ddlDistrict.SelectedValue);
                    objShopPrpty.Address = txtAddress.Text.Trim();
                    objShopPrpty.OwnerShipStatus = 0;//0-License is Active
                    objShopPrpty.TransferDate = Convert.ToDateTime(txtTransferDate.Text.Trim());
                    objShopPrpty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objShopPrpty.IsNewOwner = Convert.ToInt32(rdblesseeTyp.SelectedValue);//1-New Lessee,2-Existing Lessee
                    if (Convert.ToInt32(rdblesseeTyp.SelectedValue) == 1)
                    {
                        objShopPrpty.TransferToOwnerId = 0;
                    }
                    else
                    {
                        objShopPrpty.TransferToOwnerId = Convert.ToInt32(ddlLessee.SelectedValue);
                    }
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        strMsg = proxy.MngShopOwnerShip(objShopPrpty);
                    }
                    string[] strValue = null;
                    if (strMsg.IndexOf("~", StringComparison.CurrentCultureIgnoreCase) != -1)
                    {
                        strValue = strMsg.Split('~');
                        strMsg = strValue[0];
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                        ScriptManager.RegisterStartupScript(btnTransfer, this.GetType(), "Myalert", "alert('" + message + "\\nThe License ID of the new Owner is " + strValue[1] + "');window.location.href='TransferShop.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else
                    {
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                        ScriptManager.RegisterStartupScript(btnTransfer, this.GetType(), "Myalert", "alert('" + message + "');", true);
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
                    objShopPrpty = null;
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
            Response.Redirect("TransferShop.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
        #endregion
        #region "Reset Controls"
        protected void ResetControls(int intResetTyp)
        {
            if (intResetTyp == 0)
            {
                lblShowText.Visible = true;
                lblShowText.Text = "Please Select a Shopping Complex and Shop to Transfer";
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
                ddlState.SelectedValue = "0";
                ddlState_SelectedIndexChanged(ddlState, null);
                txtAddress.Text = "";
                txtTransferDate.Text = "";
                divExistLessee.Visible = false;
            }
        }
        #endregion
        #region "Owner Type Radio Button Selected Index Change"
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
                FillList objFillLst = new FillList();
                try
                {
                    objFillLst.FrstConditionId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
                    objFillLst.ScndConditionId = Convert.ToInt32(ddlShop.SelectedValue);
                    CommonHelper.PopulateList("TO", ddlLessee, objFillLst);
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
        #region "Owner DropDown Selected Index Changed Event"
        protected void ddlLessee_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableDisableControls(0);
            objLst = new List<ShoppingComplex>();
            try
            {
                objShopPrpty.Action = "PT";
                objShopPrpty.ShopId = Convert.ToInt32(ddlLessee.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewShopDtls(objShopPrpty);
                }
                if (objLst.Count != 0)
                {

                    txtLeaseeName.Text = objLst[0].ShopOwnerName;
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

                strMsg = CommonHelper.Validatedropdown(ddlShopingComplx, "Shopping Complex");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.Validatedropdown(ddlShop, "Shop");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.ValidateRadioButtonList(rdblesseeTyp, "Owner Type");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                if (rdblesseeTyp.SelectedValue == "2")
                {
                    strMsg = CommonHelper.Validatedropdown(ddlLessee, " Owner Name");
                    if (strMsg != "PASS")
                    {
                        return strMsg;
                    }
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
