#region Page Info
//**********************************************************************************************
// File Name             : AddShopOwner.aspx.cs
// Description           : Manage Shop Owner information details
// Created by            : Gaytri Prasad Das
// Created on            : 11-Feb-2016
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
//using System.f
//Inherits="


    public partial class AddShopOwner : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        
        List<GenerateShopXMLDetails> objShopDtls = new List<GenerateShopXMLDetails>();
        GenerateShopXMLDetails objShop = new GenerateShopXMLDetails();
        string message = string.Empty;
        string[] strValue = null;
        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
        {

            
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = this.txtOwnerName.ClientID.ToString();
                this.Form.DefaultButton = this.btnSubmit.UniqueID.ToString();
                FillDropDown();
                if (Request.QueryString["OwnerShipGrpId"] != null)
                {
                    GetShopOwnerDtlsById(Convert.ToInt32(Request.QueryString["OwnerShipGrpId"].ToString()));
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
        #region "Fill DropDown List"
        protected void FillDropDown()
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = 3;
                CommonHelper.PopulateList("P", ddlShoppingComplx, objFillLst);
                CommonHelper.PopulateList("S", ddlState);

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
        #region "Fill District"
        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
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
        #region "Fill Shop ListBox"
        protected void ddlShoppingComplx_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlShoppingComplx.SelectedValue);
                CommonHelper.PopulateList("LS", lstBoxShop, objFillLst);
                lstBoxShop.Items.Insert(0, new ListItem("--Select--", "0"));
                lstBoxFinalTagShop.Items.Clear();
                lstBoxFinalTagShop.Items.Insert(0, new ListItem("--Select--", "0"));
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
        #region "Add Item in Listbox"
        protected void btnAdd_Click(object sender, EventArgs e)
        {


             for (int i = lstBoxShop.Items.Count - 1; i >= 0; i--)
               {
                   if (lstBoxShop.Items[i].Selected)
                   {
                       lstBoxFinalTagShop.Items.Add(lstBoxShop.Items[i]);
                       lstBoxShop.ClearSelection();
                       lstBoxShop.Items.Remove(lstBoxShop.Items[i]);
                   }
               }
        }
        #endregion
        #region "Remove Item from ListBox"
        protected void btnRemove_Click(object sender, EventArgs e)
        {
            for (int i = lstBoxFinalTagShop.Items.Count - 1; i >= 0; i--)
            {
                if (lstBoxFinalTagShop.Items[i].Selected)
                {
                    lstBoxShop.Items.Add(lstBoxFinalTagShop.Items[i]);
                    lstBoxShop.ClearSelection();
                    lstBoxFinalTagShop.Items.Remove(lstBoxFinalTagShop.Items[i]);
                }
            }
        }
        #endregion
        #region "Submit Button Click Event"
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (SvrSdValidation() == "1")
            {
                ShoppingComplex objShopComplx = new ShoppingComplex();
                try
                {
                    if (Request.QueryString["OwnerShipGrpId"] != null)
                    {
                        objShopComplx.Action = "OU";
                        objShopComplx.ShopLesseeGroupId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["OwnerShipGrpId"].ToString()));
                    }
                    else
                    {
                        objShopComplx.Action = "OA";
                        objShopComplx.ShopLesseeGroupId = 0;
                    }
                    objShopComplx.ShopOwnerName = txtOwnerName.Text.Trim();
                    objShopComplx.MobileNo = txtMobNo.Text.Trim();
                    objShopComplx.EmailId = txtEmailId.Text.Trim();
                    objShopComplx.StateId = Convert.ToInt32(ddlState.SelectedValue);
                    objShopComplx.DistrictId = Convert.ToInt32(ddlDistrict.SelectedValue);
                    objShopComplx.Address = txtAddress.Text.Trim();
                    //objShopComplx.AgreementFrom = Convert.ToDateTime(txtAgrmntFromDate.Text.Trim());
                    //objShopComplx.AgreementTo = Convert.ToDateTime(txtAgrmntToDate.Text.Trim());
                    objShopComplx.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objShopComplx.ShoppingComplexId = Convert.ToInt32(ddlShoppingComplx.SelectedValue);
                    objShopComplx.ShopIds = CommonHelper.SerializeToXMLString(ConvertToList());

                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        strMsg = proxy.MngShopOwnerShip(objShopComplx);
                    }
                    if (strMsg.IndexOf("~", StringComparison.CurrentCultureIgnoreCase) != -1)
                    {
                        strValue = strMsg.Split('~');
                        strMsg = strValue[0];
                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                    if ((strMsg == "4") || (strMsg == "5"))
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
                    }
                    else if (strMsg == "1")
                    {

                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "\\nThe License ID of the new Owner is " + strValue[1] + "');window.location.href='AddShopOwner.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else if (strMsg == "2")
                    {
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewShopOwner.aspx?OwnerShipGrpId=" +Server.UrlDecode( Request.QueryString["OwnerShipGrpId"].ToString() )+ "&ddlSCmplxVal=" + Server.UrlDecode(Request.QueryString["ddlSCmplxVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                    }
                    else
                    {
                        if (Request.QueryString["OwnerShipGrpId"] != null)
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewShopOwner.aspx?OwnerShipGrpId=" +Server.UrlDecode( Request.QueryString["OwnerShipGrpId"].ToString()) + "&ddlSCmplxVal=" +Server.UrlDecode( Request.QueryString["ddlSCmplxVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddShopOwner.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                        }
                    }

                }
                catch (FaultException ex)
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
                }

                finally
                {
                    objShopComplx = null;
                }
            }
            else
            {
                strMsg = SvrSdValidation();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
            }
        }
        #endregion
        #region "Reset Button Click Event"
        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["OwnerShipGrpId"] != null)
            {
                Response.Redirect("ViewShopOwner.aspx?OwnerShipGrpId=" + Server.UrlDecode(Request.QueryString["OwnerShipGrpId"].ToString()) + "&ddlSCmplxVal=" + Server.UrlDecode(Request.QueryString["ddlSCmplxVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
            }
            else 
            {
                Response.Redirect("AddShopOwner.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
            }

        }
        #endregion
        #region "Convert To List"
        private List<GenerateShopXMLDetails> ConvertToList()
        {
            foreach (ListItem lstItem in lstBoxFinalTagShop.Items)
            {

                if (lstBoxFinalTagShop.Items.IndexOf(lstItem) != 0)
                {
                    objShop = new GenerateShopXMLDetails();
                    objShop.DetailsId = Convert.ToInt32(lstItem.Value);
                    objShopDtls.Add(objShop);
                }
            }
            return objShopDtls;
        }
        #endregion
        #region "Get Shop Owner information details"
        private void GetShopOwnerDtlsById(int intDtlsId)
        {
            ShoppingComplex objShopComplx = new ShoppingComplex();
            List<ShoppingComplex> objLst = new List<ShoppingComplex>();
            try
            {
                objShopComplx.Action = "PO";
                objShopComplx.ShopId = Convert.ToInt32(Request.QueryString["OwnerShipGrpId"].ToString());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewShopDtls(objShopComplx);
                }
                if (objLst.Count != 0)
                {

                    txtOwnerName.Text = objLst[0].ShopOwnerName;
                    txtMobNo.Text = objLst[0].MobileNo;
                    txtEmailId.Text = objLst[0].EmailId;
                    FillDropDown();
                    ddlState.ClearSelection();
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
                    ddlShoppingComplx.ClearSelection();
                    if (ddlShoppingComplx.Items.FindByValue(objLst[0].ShoppingComplexId.ToString()) == null)
                    {
                        ddlShoppingComplx.SelectedValue = "0";
                    }
                    else
                    {
                        ddlShoppingComplx.Items.FindByValue(objLst[0].ShoppingComplexId.ToString()).Selected = true;
                    }
                    lstBoxShop.ClearSelection();
                    lstBoxFinalTagShop.ClearSelection();
                    FillListBox(1, lstBoxShop);
                    FillListBox(2, lstBoxFinalTagShop);

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLst = null;
                objShopComplx = null;
            }

        }
        #endregion
        #region "Fill List Box"
        protected void FillListBox(int intFillType,ListBox lstboxId)
        {
            FillList objFillLst = new FillList();
            try
            {

                objFillLst.FrstConditionId = Convert.ToInt32(ddlShoppingComplx.SelectedValue);
                objFillLst.ScndConditionId = Convert.ToInt32(Request.QueryString["OwnerShipGrpId"].ToString());
                if (intFillType == 1)
                {
                    CommonHelper.PopulateList("UAS", lstboxId, objFillLst);
                }
                else
                {
                    CommonHelper.PopulateList("AS", lstboxId, objFillLst);
                }
                lstboxId.Items.Insert(0, new ListItem("--Select--", "0"));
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
        #region "Function for Serverside validation"
        public string SvrSdValidation()
        {
            try
            {
                strMsg = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtOwnerName, "Name", 100);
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
                strMsg = CommonHelper.Validatedropdown(ddlShoppingComplx, "Shopping Complex");
                if (strMsg != "PASS")
                {
                    return strMsg;
                }
                strMsg = CommonHelper.ValidateListbox(lstBoxFinalTagShop, "No. Shop No. is added in the List !", 1);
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
