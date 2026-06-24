#region Page Info
//**********************************************************************************************
// File Name             : AddConfigShop.aspx.cs
// Description           : Manage Shop information details For Shopping Complex Property
// Created by            : Gaytri Prasad Das
// Created on            :  09-Feb-2016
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


    public partial class AddConfigShop : System.Web.UI.Page
    {
        #region "Declaration"
        string strMsg = string.Empty;
        FillList objFillLst = new FillList();
        List<GenerateShopXMLDetails> objShopDtls = new List<GenerateShopXMLDetails>();
        GenerateShopXMLDetails objShop = new GenerateShopXMLDetails();
        string message = string.Empty;
        static int rowIndex = -1;
        #endregion
        #region "PageLoad Event"
        protected void Page_Load(object sender, EventArgs e)
        {
           
            this.Form.DefaultButton = this.btnSubmit.UniqueID.ToString();
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = ddlShoppingComplx.ClientID;
                FillDropDown();
                if (Request.QueryString["ShopId"] != null)
                {
                    GetShopDtlsById(Convert.ToInt32(Server.UrlDecode( Request.QueryString["ShopId"].ToString())));
                    this.btnSubmit.Text = "Update";
                    this.btnReset.Text = "Cancel";
                    this.btnCancelMore.Visible = false;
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
            objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = 3;
                CommonHelper.PopulateList("P", ddlShoppingComplx, objFillLst);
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
        #region "Add More button Click event"
        protected void btnAddMore_Click(object sender, EventArgs e)
        {
            AddNewRowToGrid();
        }
        #endregion
        #region "Function for add new row to Grid"
        private void AddNewRowToGrid()
        {
            if (txtArea.Text.Trim() == "0.000" || txtFloorNo.Text.Trim()=="")
            { 
            
            }
            else if (CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtShopNo, "Shop No.", 50) != "PASS")
            {
                txtShopNo.Focus();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtShopNo, "Shop No.", 50) + "');", true);
            }
            else if (CommonHelper.ValidateTextbox_Mandatory_Numbers(txtArea, "Area (in Square Feet)", 7) != "PASS")

            {
                txtArea.Focus();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + CommonHelper.ValidateTextbox_Mandatory_Numbers(txtArea, "Area (in Square Feet)", 7) + "');", true);
           
            }
            else if (CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtFloorNo, "Floor No.", 50) != "PASS")
            {
                txtFloorNo.Focus();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtFloorNo, "Floor No.", 50) + "');", true);
            }
            else
            {

                objShopDtls = new List<GenerateShopXMLDetails>();
                string retmsg = string.Empty;


                if (grdShopDtls.Rows.Count > 0)
                {
                    List<GenerateShopXMLDetails> objList = new List<GenerateShopXMLDetails>();
                    ConvertToList();
                }

                if (btnAddMore.Text == "Add" || btnAddMore.Text == "Add More")
                {
                    if (objShopDtls.Any(d => d.Shop == txtShopNo.Text.Trim()))
                    {
                        ScriptManager.RegisterStartupScript(btnAddMore, Page.GetType(), "", "alert('Duplicate Shop No.');", true);
                        return;
                    }
                    else
                    {
                        objShop = new GenerateShopXMLDetails();
                        objShop.DetailsId = Convert.ToInt32(hdnKey.Value);
                        objShop.Shop = txtShopNo.Text.Trim();
                        objShop.Area = Convert.ToDecimal(txtArea.Text.Trim());
                        objShop.Floor = txtFloorNo.Text.Trim();
                        objShop.SlNo = objShopDtls.Count + 1;
                        objShopDtls.Add(objShop);
                    }
                }
                else if (btnAddMore.Text == "Update")
                {
                    if (objShopDtls.Any(d => d.Shop == txtShopNo.Text.Trim() && d.SlNo != rowIndex))
                    {
                        ScriptManager.RegisterStartupScript(btnAddMore, Page.GetType(), "", "alert('Duplicate Shop No.');", true);
                        return;
                    }
                    else
                    {
                        GenerateShopXMLDetails Shp = objShopDtls.Where(i => i.SlNo == rowIndex).SingleOrDefault();
                        if (Shp != null)
                        {
                            Shp.DetailsId = Convert.ToInt32(hdnKey.Value);
                            Shp.Shop = txtShopNo.Text.Trim();
                            Shp.Area = Convert.ToDecimal(txtArea.Text.Trim());
                            Shp.Floor = txtFloorNo.Text.Trim();
                        }
                    }
                }
                FillGridView(objShopDtls);
                rowIndex = -1;
                if (Request.QueryString["ShopId"] != null)
                {
                    HideDeleteOption();
                    btnAddMore.Enabled = false;
                }
            }
        }
        #endregion
        #region "Fill Shop details grid"
        private void FillGridView(List<GenerateShopXMLDetails> objDetails)
        {
            grdShopDtls.DataSource = objDetails;
            grdShopDtls.DataBind();
            if (grdShopDtls.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddMore.Text = "Add More";
                grdShopDtls.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddMore.Text = "Add";
                txtShopNo.Focus();
            }
            ClearControls();
        }
        #endregion
        #region "Reset Controls"
        protected void ClearControls()
        {
            txtShopNo.Text = "";
            txtArea.Text = "";
            txtFloorNo.Text = "";
            if (grdShopDtls.Rows.Count > 0)
            {
                btnAddMore.Text = "Add More";
            }
            else
            {
                btnAddMore.Text = "Add";
            }
            rowIndex = -1;
        }
        #endregion
        #region "Convert To List"
        private List<GenerateShopXMLDetails> ConvertToList()
        {
            foreach (GridViewRow rw in this.grdShopDtls.Rows)
            {
                objShop = new GenerateShopXMLDetails();
                objShop.SlNo = Convert.ToInt32(rw.RowIndex + 1);
                objShop.DetailsId = Convert.ToInt32(grdShopDtls.DataKeys[rw.RowIndex].Values[0].ToString());
                objShop.Shop = rw.Cells[1].Text.Trim();
                objShop.Area = Convert.ToDecimal(rw.Cells[2].Text.Trim());
                objShop.Floor = rw.Cells[3].Text.Trim();
                objShopDtls.Add(objShop);
            }
            return objShopDtls;
        }
        #endregion
        #region "Submit button Click Event"
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            ShoppingComplex objShopComplx = new ShoppingComplex();
            try
            {
                if (Convert.ToInt32(ddlShoppingComplx.SelectedValue) != 0)
                {
                    if (Request.QueryString["ShopId"] != null)
                    {
                        objShopComplx.Action = "U";
                        objShopComplx.ShopId = Convert.ToInt32( Server.UrlDecode( Request.QueryString["ShopId"].ToString()));
                    }
                    else
                    {
                        objShopComplx.Action = "A";
                        objShopComplx.ShopId = 0;
                    }
                    objShopComplx.ShoppingComplexId = Convert.ToInt32(ddlShoppingComplx.SelectedValue);
                    objShopComplx.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objShopComplx.ShopIds = CommonHelper.SerializeToXMLString(ConvertToList());
                    if (objShopDtls.Count == 0)
                    {
                        message = "Please add record to Submit";
                        ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
                    }
                    else
                    {
                        //********************************************************************************************
                        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                        {
                            strMsg = proxy.MngShop(objShopComplx);
                        }
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                        if (strMsg == "4")
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
                        }
                        else if (strMsg == "1")
                        {

                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddConfigShop.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                        }
                        else if (strMsg == "2")
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewConfigShop.aspx?ShopId=" +Server.UrlDecode( Request.QueryString["ShopId"].ToString()) + "&ddlSCmplxVal=" +Server.UrlDecode( Request.QueryString["ddlSCmplxVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                        }
                        else
                        {
                            if (Request.QueryString["ShopId"] != null)
                            {
                                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='ViewConfigShop.aspx?ShopId=" +Server.UrlDecode( Request.QueryString["ShopId"].ToString()) + "&ddlSCmplxVal=" +Server.UrlDecode( Request.QueryString["ddlSCmplxVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='AddConfigShop.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                            }
                        }
                    }
                    //*********************************************************************************************************
                }
                else
                {
                    strMsg = "Please select Shopping Complex";
                    ddlShoppingComplx.Focus();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strMsg + "');", true);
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
                objShopComplx = null;
            } 
        }
        #endregion
        #region "Reset Button Click Event"
        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["ShopId"] != null)
            {
                Response.Redirect("ViewConfigShop.aspx?ShopId=" +Server.UrlDecode( Request.QueryString["ShopId"].ToString()) + "&ddlSCmplxVal=" +Server.UrlDecode( Request.QueryString["ddlSCmplxVal"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
            }
            else 
            {
                Response.Redirect("AddConfigShop.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
            }
        }
        #endregion
        #region "GridView RowCommand Event"
        protected void grdShopDtls_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Dlt")
            {
                List<GenerateShopXMLDetails> objList = new List<GenerateShopXMLDetails>();
                objList = ConvertToList();
                objList.RemoveAt(Convert.ToInt32(e.CommandArgument.ToString()));
                FillGridView(objList);
                ClearControls();
            }
            if (e.CommandName == "Edt")
            {
                ClearControls();
                List<GenerateShopXMLDetails> objList = new List<GenerateShopXMLDetails>();
                objList = ConvertToList();
                rowIndex = Convert.ToInt32(e.CommandArgument.ToString()) + 1;
                hdnKey.Value = grdShopDtls.DataKeys[Convert.ToInt32(e.CommandArgument.ToString())].Values[0].ToString();
                txtShopNo.Text = grdShopDtls.Rows[Convert.ToInt32(e.CommandArgument.ToString())].Cells[1].Text;
                txtArea.Text = grdShopDtls.Rows[Convert.ToInt32(e.CommandArgument.ToString())].Cells[2].Text;
                txtFloorNo.Text = grdShopDtls.Rows[Convert.ToInt32(e.CommandArgument.ToString())].Cells[3].Text;
                if (Request.QueryString["ShopId"] != null)
                {
                    btnAddMore.Enabled = true;
                }
                btnAddMore.Text = "Update";
            }
        }
        #endregion
        #region "Get Shop Details"
        private void GetShopDtlsById(int intDtlsId)
        {
            ShoppingComplex objShopComplx = new ShoppingComplex();
            List<ShoppingComplex> objLst = new List<ShoppingComplex>();
            objShopDtls = new List<GenerateShopXMLDetails>();
            try
            {
                objShopComplx.Action = "P";
                objShopComplx.ShopId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["ShopId"].ToString()));
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewShopDtls(objShopComplx);
                }
                if (objLst.Count != 0)
                {
                    if (ddlShoppingComplx.Items.FindByValue(objLst[0].ShoppingComplexId.ToString()) == null)
                    {
                        ddlShoppingComplx.SelectedValue = "0";
                    }
                    else
                    {
                        ddlShoppingComplx.Items.FindByValue(objLst[0].ShoppingComplexId.ToString()).Selected = true;
                    }
                    objShop = new GenerateShopXMLDetails();
                    objShop.SlNo = 1;
                    objShop.DetailsId = objLst[0].ShopId;
                    objShop.Shop = objLst[0].ShopNo;
                    objShop.Area = objLst[0].ShopArea;
                    objShop.Floor = objLst[0].FloorNo;
                    objShopDtls.Add(objShop);
                    grdShopDtls.DataSource = objShopDtls;
                    grdShopDtls.DataBind();
                    HideDeleteOption();
                }
                else
                {
                    grdShopDtls.DataSource = null;
                    grdShopDtls.DataBind();
                }
                btnAddMore.Enabled = false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objShopComplx = null;
                objShopDtls = null;
                objLst = null;
                objShop = null;
            }

        }
        #endregion
        #region "Hide Delete option from the Shop Details Grid during edit case"
        protected void HideDeleteOption()
        {
            foreach (GridViewRow rw in this.grdShopDtls.Rows)
            {
                LinkButton lbtnDelete = (LinkButton)rw.FindControl("lbtnDelete");
                lbtnDelete.Visible = false;
            }
        }
        #endregion
        #region "Cancel Event For AddMore Action"
        protected void btnCancelMore_Click(object sender, EventArgs e)
        {
            txtShopNo.Text = "";
            txtArea.Text = "";
            txtFloorNo.Text = "";
            rowIndex = -1;
            hdnKey.Value = "0";
            if (grdShopDtls.Rows.Count > 0)
            {
                btnAddMore.Text = "Add More";
            }
            else
            {
                btnAddMore.Text = "Add";
            }
        }
        #endregion
    }
