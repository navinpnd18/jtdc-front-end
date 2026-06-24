#region Page Info
//**********************************************************************************************
// File Name             : RptNxtDueShopCmplxPymnt.aspx.cs
// Description           : Report for Next Payment Due Date of Shopping Complex 
// Created by            : Gaytri Prasad Das
// Created on            : 09-Jun-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//
// Procedures Used       : USP_JTDC_PRO_MIS_REPORT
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

public partial class PropertyMgmt_RptNxtDueShopCmplxPymnt : System.Web.UI.Page
{
    #region "Page Load event"
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillShoppingComplex();
            //FillGridview();
            lblShowText.Text = "Please Select a Shopping Complex to view details";
            divViewPymntSts.Visible = false;
        }
    }
    #endregion
    #region "Fill Shopping Complex"
    protected void FillShoppingComplex()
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
    #region "Fill Shop DropDown List"
    protected void ddlShopingComplx_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillList objFillLst = new FillList();
        try
        {
            objFillLst.FrstConditionId = Convert.ToInt32(ddlShopingComplx.SelectedValue);
            CommonHelper.PopulateList("LS", ddlShop, objFillLst);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Fill GridView"
    protected void FillGridview()
    {
        ManageProperty objMngPrpty = new ManageProperty();
        List<ManageProperty> objLst = new List<ManageProperty>();
        try
        {
            objMngPrpty.Action = "DS";
            objMngPrpty.PropertyTypeID = Convert.ToInt32(ddlShopingComplx.SelectedValue);
            objMngPrpty.PropertyID = Convert.ToInt32(ddlShop.SelectedValue);
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                objLst = proxy.ViewPropertyMisDtls(objMngPrpty);
            }
            if (objLst.Count > 0)
            {

                grdLesPrptyDtls.DataSource = objLst;
                grdLesPrptyDtls.DataBind();

            }
            else
            {
                grdLesPrptyDtls.DataSource = null;
                grdLesPrptyDtls.DataBind();
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objMngPrpty = null;
            objLst = null;
        }
    }
    #endregion
    #region "Show button click event"
    protected void btnShow_Click(object sender, EventArgs e)
    {
        lblShowText.Visible = false;
        divViewPymntSts.Visible = true;
        FillGridview();
    }
    #endregion
}