#region Page Info
//**********************************************************************************************
// File Name             : ViewShopPaymentDtls.aspx.cs
// Description           : View Payment details of Shop 
// Created by            : Gaytri Prasad Das
// Created on            :  17-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//
// Procedures Used       : USP_JTDC_PRO_SHOP_MANAGE_PAYMENTCONFIG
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



    public partial class ViewShopPaymentDtls : System.Web.UI.Page
    {
        #region "Declaration"
        decimal dcmTotPymntAmt;
        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = ddlShopCmplx.ClientID;
                this.Form.DefaultButton = btnShow.UniqueID;
                FillDropDown();
                lblShowText.Text = "Please Select a Shopping Complex,Shop No. and Shop Owner to view Payment History";
                divViewPymntHist.Visible = false;
                lblheading.Text = "";
                FillGridview();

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
                CommonHelper.PopulateList("P", ddlShopCmplx, objFillLst);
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
        protected void ddlShopCmplx_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlShopCmplx.SelectedValue);
                CommonHelper.PopulateList("LS", ddlShop, objFillLst);
                ddlShop_SelectedIndexChanged(ddlShop, null);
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
        #region "Fill Shop Owner"
        protected void ddlShop_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlShopCmplx.SelectedValue);
                objFillLst.ScndConditionId = Convert.ToInt32(ddlShop.SelectedValue);
                CommonHelper.PopulateList("SO", ddlShopOwner, objFillLst);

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
        #region "GridView Row DataBound"
        protected void grdPymntHistDtls_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                dcmTotPymntAmt = dcmTotPymntAmt + Convert.ToDecimal(e.Row.Cells[3].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[2].Text = "Total";
                e.Row.Cells[2].Font.Bold = true;
                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Left;

                e.Row.Cells[3].Text = dcmTotPymntAmt.ToString();
                e.Row.Cells[3].Font.Bold = true;
                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
            }
        }
        #endregion
        #region "Show button click event"
        protected void btnShow_Click(object sender, EventArgs e)
        {
            lblShowText.Visible = false;
            divViewPymntHist.Visible = true;
            lblheading.Text = "Payment details of the Shop Owner <strong>" + ddlShopOwner.SelectedItem.Text + "</strong> for the shop <strong>" + ddlShop.SelectedItem.Text + "</strong> of the Shopping Complex <strong>" + ddlShopCmplx.SelectedItem.Text + "</strong>";
            FillGridview();
        }
        #endregion
        #region "FillGridView"
        protected void FillGridview()
        {
            ShoppingComplex objLeasPrpty = new ShoppingComplex();
            List<ShoppingComplex> objLst = new List<ShoppingComplex>();
            try
            {
                objLeasPrpty.Action = "PH";
                objLeasPrpty.ShoppingComplexId = Convert.ToInt32(ddlShopCmplx.SelectedValue);
                objLeasPrpty.ShopId = Convert.ToInt32(ddlShop.SelectedValue);
                objLeasPrpty.ShopOwnerShipId = Convert.ToInt32(ddlShopOwner.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewShopDtls(objLeasPrpty);
                }
                grdPymntHistDtls.DataSource = objLst;
                grdPymntHistDtls.DataBind();

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLeasPrpty = null;
                objLst = null;
            }
        }
        #endregion
    }
