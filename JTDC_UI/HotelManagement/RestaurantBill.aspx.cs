#region Page Info
//**********************************************************************************************
// File Name             : MakePayment.aspx.cs
// Description           : This page is for Make Payment of Offline Hotel Booking
// Created by            :  Kunja Bihari Sahoo
// Created on            :  22/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_RESTAURANTBILL_ADD,USP_JTDC_HM_RESTAURANTBILL_VIEW
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using CommonService;


public partial class RestaurantBill : System.Web.UI.Page
{
    #region Member Variables
    RestaurantBillDetils objBill = new RestaurantBillDetils();
    List<RestaurantBillDetils> lstBill = new List<RestaurantBillDetils>();
    string strRetval = string.Empty;
    string message = string.Empty;
    static int rowIndex = -1;
    decimal lgTots = 0;
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        txtBillDate.Attributes.Add("readonly", "readonly");
        txtCustomerName.Attributes.Add("readonly", "readonly");
        if (!Page.IsPostBack)
        {
            FillBookingNo();
        }
    }
    #endregion

    #region Member Function
    protected void FillBookingNo()
    {
        objBill = new RestaurantBillDetils();
        lstBill = new List<RestaurantBillDetils>();
        try
        {
            objBill.Action = "BR";
            objBill.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBill = proxy.GetRestaurantBillDetails(objBill);
            }
            ddlBookingORSNo.DataSource = lstBill;
            ddlBookingORSNo.DataValueField = "BookingID";
            ddlBookingORSNo.DataTextField = "ReferenceNo";
            ddlBookingORSNo.DataBind();
            ddlBookingORSNo.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBill = null;
            lstBill = null;
        }
    }
    protected void GetCustomerName()
    {
        objBill = new RestaurantBillDetils();
        lstBill = new List<RestaurantBillDetils>();
        try
        {
            objBill.Action = "CN";
            objBill.BookingID = Convert.ToInt32(ddlBookingORSNo.SelectedValue);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBill = proxy.GetRestaurantBillDetails(objBill);
            }
            txtCustomerName.Text = lstBill[0].CustomerName;
            hdnPropertyID.Value = lstBill[0].PropertyID.ToString();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBill = null;
            lstBill = null;
        }
    }

    protected void GetFoodItemName()
    {
        objBill = new RestaurantBillDetils();
        lstBill = new List<RestaurantBillDetils>();
        try
        {
            objBill.Action = "FI";
            objBill.PropertyID = Convert.ToInt32(hdnPropertyID.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBill = proxy.GetRestaurantBillDetails(objBill);
            }

            ddlItemType.DataSource = lstBill;
            ddlItemType.DataValueField = "FoodItemCatId";
            ddlItemType.DataTextField = "FoodItem";
            ddlItemType.DataBind();
            ddlItemType.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBill = null;
            lstBill = null;
        }
    }
    protected void GetFoodItemRate()
    {
        objBill = new RestaurantBillDetils();
        lstBill = new List<RestaurantBillDetils>();
        try
        {
            objBill.Action = "FR";
            objBill.PropertyID = Convert.ToInt32(hdnPropertyID.Value);
            objBill.FoodItemCatId = Convert.ToInt32(ddlItemType.SelectedValue);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBill = proxy.GetRestaurantBillDetails(objBill);
            }

            lblItemRate.Text = lstBill[0].FoodItemRate.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBill = null;
            lstBill = null;
        }
    }

    protected string ValidateAddMore1()
    {
        try
        {

            strRetval = CommonHelper.Validatedropdown(ddlItemType, "Food Item ");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtNoOfItems, "No. Of Items ", 20);
            if (strRetval != "PASS")
            {
                return strRetval;
            }

            strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtTotalAmount, "Total Amount ", 50);
            if (strRetval != "PASS")
            {

                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_NonMandatory_AlphaNumeric(txtRemarks, "Remarks ", 500);
            if (strRetval != "PASS")
            {
                return strRetval;
            }



            return "1";
        }
        catch { return ddlItemType.ClientID + ";Sorry ! You can not Add FoodItem !"; }
    }

    protected void AddFoodItemDetails()
    {

        lstBill = new List<RestaurantBillDetils>();
        try
        {
            if ((strRetval = ValidateAddMore1()) == "1")
            {

                if (grdFoodDetails.Rows.Count > 0)
                {
                    ConvertToList();
                }
                objBill = new RestaurantBillDetils();
                objBill.FoodItem = ddlItemType.SelectedItem.Text;
                objBill.FoodItemCatId = Convert.ToInt32(ddlItemType.SelectedValue);
                objBill.FoodItemRate = Convert.ToDecimal(lblItemRate.Text);
                objBill.NoOfItem = Convert.ToInt32(txtNoOfItems.Text);
                objBill.TotalAmount = Convert.ToDecimal(txtTotalAmount.Text);
                objBill.BillDate = txtBillDate.Text;
                objBill.Remarks = txtRemarks.Text;

                if (btnAddmore.Text == "Add Food Details")
                {
                    lstBill.Add(objBill);
                }
                else
                {
                    lstBill.RemoveAt(rowIndex);
                    lstBill.Insert(rowIndex, objBill);
                }
                FillGridView(lstBill);
            }
            else
            {

                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBill = null;
            lstBill = null;
        }
    }

    private List<RestaurantBillDetils> ConvertToList()
    {
        lstBill = new List<RestaurantBillDetils>();

        foreach (GridViewRow row in this.grdFoodDetails.Rows)
        {
            objBill = new RestaurantBillDetils();
            objBill.FoodItemCatId = Convert.ToInt32(((HiddenField)grdFoodDetails.Rows[row.RowIndex].FindControl("hdnFoodItemid")).Value);
            objBill.FoodItem = ((HiddenField)grdFoodDetails.Rows[row.RowIndex].FindControl("hdnFoodItem")).Value;
            objBill.FoodItemRate = Convert.ToDecimal(((HiddenField)grdFoodDetails.Rows[row.RowIndex].FindControl("hdnFoodItemRate")).Value);
            objBill.NoOfItem = Convert.ToInt32(((HiddenField)grdFoodDetails.Rows[row.RowIndex].FindControl("hdnNoOfItem")).Value);
            objBill.TotalAmount = Convert.ToDecimal(((HiddenField)grdFoodDetails.Rows[row.RowIndex].FindControl("hdnTotalAmount")).Value);
            objBill.BillDate = ((HiddenField)grdFoodDetails.Rows[row.RowIndex].FindControl("hdnBillDate")).Value;
            objBill.Remarks = ((HiddenField)grdFoodDetails.Rows[row.RowIndex].FindControl("hdnRemarks")).Value;

            lstBill.Add(objBill);
        }
        return lstBill;
    }
    private void FillGridView(List<RestaurantBillDetils> lstBillDetails)
    {
        ViewState["CurrentList"] = lstBillDetails;
        grdFoodDetails.DataSource = lstBillDetails;
        grdFoodDetails.DataBind();
        ClearItem();
    }
    protected void ClearItem()
    {
        ddlItemType.SelectedValue = "0";
        lblItemRate.Text = string.Empty;
        txtNoOfItems.Text = string.Empty;
        txtTotalAmount.Text = string.Empty;
        txtBillDate.Text = string.Empty;
        txtRemarks.Text = string.Empty;
        btnAddmore.Text = "Add Food Details";
    }

    protected void AddResturantBill()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        RestaurantBillDetils objBillDetails = new RestaurantBillDetils();
        try
        {
            objBillDetails.Action = "A";
            objBillDetails.BookingID = Convert.ToInt32(ddlBookingORSNo.SelectedValue);
            objBillDetails.PropertyID = Convert.ToInt32(hdnPropertyID.Value);

            if (CommonHelper.ValidateTextbox_First_Char(txtCustomerName, "Customer Name") != "PASS")
            {
                txtCustomerName.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.ValidateTextbox_First_Char(txtCustomerName, "Customer Name") + "');", true);
                return;
            }
            objBillDetails.CustomerName = txtCustomerName.Text;
            objBillDetails.ReferenceNo = ddlBookingORSNo.SelectedItem.Text;
            List<RestaurantBillDetils> lstXMLData = ConvertToList();
            objBillDetails.XMLData = CommonHelper.SerializeToXMLString(lstXMLData);
            objBillDetails.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                RetValue = proxy.GenerateRestaurantBill(objBillDetails);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='RestaurantBill.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }

        catch (FaultException ex)
        {
            objBillDetails = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objBillDetails = null; }
    }
    #endregion
    protected void ddlBookingORSNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetCustomerName();
        GetFoodItemName();
    }
    protected void ddlItemType_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFoodItemRate();
    }
    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        AddFoodItemDetails();
    }
    protected void grdFoodDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        List<RestaurantBillDetils> objList = new List<RestaurantBillDetils>();
        objList = ConvertToList();
        objList.RemoveAt(e.RowIndex);
        FillGridView(objList);
    }
    protected void grdFoodDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        rowIndex = e.RowIndex;
        ddlItemType.SelectedValue = ((HiddenField)grdFoodDetails.Rows[e.RowIndex].FindControl("hdnFoodItemid")).Value;
        ddlItemType_SelectedIndexChanged(sender, e);
        txtNoOfItems.Text = ((HiddenField)grdFoodDetails.Rows[e.RowIndex].FindControl("hdnNoOfItem")).Value;
        txtTotalAmount.Text = ((HiddenField)grdFoodDetails.Rows[e.RowIndex].FindControl("hdnTotalAmount")).Value;
        txtBillDate.Text = ((HiddenField)grdFoodDetails.Rows[e.RowIndex].FindControl("hdnBillDate")).Value;
        txtRemarks.Text = ((HiddenField)grdFoodDetails.Rows[e.RowIndex].FindControl("hdnRemarks")).Value;
        btnAddmore.Text = "Update";
    }
    protected void txtNoOfItems_TextChanged(object sender, EventArgs e)
    {
        txtTotalAmount.Text = (Convert.ToDecimal(txtNoOfItems.Text) * Convert.ToDecimal(lblItemRate.Text)).ToString("0.00");
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddResturantBill();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?')) window.location='RestaurantBill.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }
}
