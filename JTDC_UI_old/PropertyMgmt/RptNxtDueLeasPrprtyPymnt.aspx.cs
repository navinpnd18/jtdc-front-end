#region Page Info
//**********************************************************************************************
// File Name             : RptNxtDueLeasPrprtyPymnt.aspx.cs
// Description           : Report for Next Payment Due Date of Lease Property 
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

public partial class PropertyMgmt_RptNxtDueLeasPrprtyPymnt : System.Web.UI.Page
{
    #region "Page Load event"
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            FillProperty();
            FillGridview();
        }
    }
    #endregion
    #region "Fill Property DropDown List"
    protected void FillProperty()
    {
        FillList objFillLst = new FillList();
        try
        {
            objFillLst.FrstConditionId = 2;
            CommonHelper.PopulateList("P", ddlLeasePrpty, objFillLst);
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
    #region "Fill GridView"
    protected void FillGridview()
    {
        ManageProperty objMngPrpty = new ManageProperty();
        List<ManageProperty> objLst = new List<ManageProperty>();
        try
        {
            objMngPrpty.Action = "DL";
            objMngPrpty.PropertyID = Convert.ToInt32(ddlLeasePrpty.SelectedValue);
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
        FillGridview();
    }
    #endregion
}