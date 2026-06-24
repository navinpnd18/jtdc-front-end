#region Page Info
//**********************************************************************************************
// File Name             : TagFacility.aspx.cs
// Description           : This page is for tag hotel to facility
// Created by            :  Kunja Bihari Sahoo
// Created on            :  28/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_HOTEL_FACILITY_ADD,USP_JTDC_PROPERTY_HOTEL_FACILITY_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



public partial class TagDhabaFood : System.Web.UI.Page
{
    DhabaFoodItemTag objDhabaFood = new DhabaFoodItemTag();
    List<DhabaFoodItemTag> lstDhabaFood = new List<DhabaFoodItemTag>();
    string strRetval = string.Empty;
    string message = string.Empty;
    private int pageSize = 10;
    private int pageIndex = 1;

    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!Page.IsPostBack)
        {
            FillDhaba();
        }
    }

    #region Member Function
    protected void FillDhaba()
    {
        objDhabaFood = new DhabaFoodItemTag();
        lstDhabaFood = new List<DhabaFoodItemTag>();
        try
        {

            objDhabaFood.Action = "U";
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstDhabaFood = proxy.ViewDhabaFoodItem(objDhabaFood);
            }
            ddHotelName.DataSource = lstDhabaFood;
            ddHotelName.DataValueField = "DhabaID";
            ddHotelName.DataTextField = "DhabaName";
            ddHotelName.DataBind();
            ddHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objDhabaFood = null;
            lstDhabaFood = null;
        }
    }

    protected void FillFoodItemDetails()
    {
        objDhabaFood = new DhabaFoodItemTag();
        lstDhabaFood = new List<DhabaFoodItemTag>();
        try
        {

            objDhabaFood.Action = "T";
            objDhabaFood.DhabaID = Convert.ToInt32(ddHotelName.SelectedValue);
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstDhabaFood = proxy.ViewDhabaFoodItem(objDhabaFood);
            }
            if (lstDhabaFood.Count > 0)
            {
                grdTag.DataSource = lstDhabaFood;
                grdTag.DataBind();
                btnSubmit.Visible = true;
            }
            else
            {
                btnSubmit.Visible = false;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objDhabaFood = null;
            lstDhabaFood = null;
        }
    }

    private void AddTagFacility()
    {
        try
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            objDhabaFood = new DhabaFoodItemTag();
            objDhabaFood.Action = "TF";
            objDhabaFood.DhabaID = Convert.ToInt32(ddHotelName.SelectedValue);
            objDhabaFood.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objDhabaFood.XML = CommonHelper.SerializeToXMLString(GetXMLData());
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                RetValue = proxy.AddDhabaFoodItem(objDhabaFood);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            if (rtnVal[0] == "1")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='TagDhabaFood.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        finally
        {
            objDhabaFood = null;
        }
    }
    protected List<DhabaFoodItemTag> GetXMLData()
    {
        List<DhabaFoodItemTag> lstFaclty = new List<DhabaFoodItemTag>();
        DhabaFoodItemTag objXML = new DhabaFoodItemTag();
        for (int i = 0; i <= grdTag.Rows.Count - 1; i++)
        {
            CheckBox chkItem = (CheckBox)grdTag.Rows[i].FindControl("chkSelectSingle");
            HiddenField hdnFoodID = (HiddenField)grdTag.Rows[i].FindControl("hdnFoodID");
            HiddenField hdnTagID = (HiddenField)grdTag.Rows[i].FindControl("hdnTagID");
            if (chkItem.Checked == true)
            {
                objXML = new DhabaFoodItemTag();
                objXML.FoodTagID = Convert.ToInt32(hdnTagID.Value);
                objXML.FoodID = Convert.ToInt32(hdnFoodID.Value);
                lstFaclty.Add(objXML);
            }
        }
        return lstFaclty;
    }
    #endregion

    protected void grdTag_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnStatus");
            CheckBox chkSelectSingle = (CheckBox)e.Row.FindControl("chkSelectSingle");
            if (hdnStatus.Value == "1")
            {
                chkSelectSingle.Checked = true;
            }
            else
            {
                chkSelectSingle.Checked = false;
            }
        }
    }

    protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillFoodItemDetails();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddTagFacility();
    }
}
