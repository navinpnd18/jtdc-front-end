#region Page Info
//**********************************************************************************************
// File Name             : ConfigureHotelTariff.aspx.cs
// Description           : This page is for Configure Hotel Tariff
// Created by            :  Kunja Bihari Sahoo
// Created on            :  29/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_HOTEL_TARIFF_CONFIG_ADD,USP_JTDC_PROPERTY_HOTEL_TARIFF_CONFIG_VIEW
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



public partial class ConfigureHotelTariff : System.Web.UI.Page
{
    FacilityMaster objFacility = new FacilityMaster();
    List<FacilityMaster> lstFacility = new List<FacilityMaster>();
    HotelTariffConfig objConfig = new HotelTariffConfig();
    
    List<HotelTariffConfig> lstConfig = new List<HotelTariffConfig>();
    string strRetval = string.Empty;
    string message = string.Empty;
    private int pageSize = 10;
    private int pageIndex = 1;

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        
        System.Threading.Thread.Sleep(1000);
        if (!Page.IsPostBack)
        {
            this.Form.DefaultFocus = ddHotelName.ClientID;
            this.Form.DefaultButton = btnSubmit.UniqueID;
            FillHotel();
            divExtraPerson.Visible = false;
            if (!string.IsNullOrEmpty(Request.QueryString["TId"]))
            {
                GetData();
                ButtonText();
            }
        }
    }
    #endregion

    #region Member Function
    protected void FillHotel()
    {
        objFacility = new FacilityMaster();
        lstFacility = new List<FacilityMaster>();
        try
        {

            objFacility.Action = "H";
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstFacility = proxy.ViewFacilityMaster(objFacility);
            }
            ddHotelName.DataSource = lstFacility;
            ddHotelName.DataValueField = "HotelID";
            ddHotelName.DataTextField = "HotelName";
            ddHotelName.DataBind();
            ddHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objFacility = null;
            lstFacility = null;
        }
    }

    protected void FillRoomType()
    {
        objConfig = new HotelTariffConfig();
        lstConfig = new List<HotelTariffConfig>();
        try
        {

            objConfig.Action = "RT";
            objConfig.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstConfig = proxy.ViewHotelTariffConfig(objConfig);
            }
            ddlRoomType.DataSource = lstConfig;
            ddlRoomType.DataValueField = "HotelRoomConfigID";
            ddlRoomType.DataTextField = "HotelRoomConfigType";
            ddlRoomType.DataBind();
            ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objConfig = null;
            lstConfig = null;
        }
    }
    public void GetDetails()
    {
        objConfig = new HotelTariffConfig();
        lstConfig = new List<HotelTariffConfig>();
        try
        {
            objConfig.Action = "F";
            objConfig.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
            objConfig.HotelRoomConfigID = Convert.ToInt32(ddlRoomType.SelectedValue);
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstConfig = proxy.ViewHotelTariffConfig(objConfig);
            }
            if (lstConfig.Count > 0)
            {
                ViewState["HotelTariffConfig"] = lstConfig;
                foreach (var item in lstConfig)
                {
                    hdnId.Value = item.HotelTariffConfigID.ToString();
                    //ddHotelName.SelectedValue = item.PropertyID.ToString();
                    //FillRoomType();
                    //ddlRoomType.SelectedValue = item.HotelRoomConfigID.ToString();
                    txtNoOfRooms.Text = item.NoOfRoomsAvailable;
                    txtPricePerDay.Text = item.PricePerDay.ToString();
                    if (item.Status == 1)
                    {
                        divExtraPerson.Visible = true;
                        txtExtraPersonRate.Text = item.ExtraPersonRate.ToString();
                        hdnExtraPerson.Value = "1";
                    }
                    else
                    {
                        divExtraPerson.Visible = false;
                        hdnExtraPerson.Value = "0";
                    }
                    txtEffectiveDate.Text = !String.IsNullOrEmpty(item.EffectiveDate)? item.EffectiveDate.Replace(' ','-').ToString():"";
                }
                AddDynamicRow();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objConfig = null;
            lstConfig = null;
        }
    }
    protected string ValidateAll()
    {
        try
        {
            strRetval = CommonHelper.Validatedropdown(ddHotelName, "Hotel Name ");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.Validatedropdown(ddlRoomType, "Room Type ");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtNoOfRooms, "No. Of Rooms Available ", 10);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPricePerDay, "Price Per Day ", 11);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            if (hdnExtraPerson.Value == "1")
            {
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtExtraPersonRate, "Extra person Rate ", 11);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
            }
            strRetval = CommonHelper.CheckDate(txtEffectiveDate, "Effective Date");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            for (int i = 0; i <= grdRoomDetails.Rows.Count - 1; i++)
            {
                TextBox txtRoomNo = (TextBox)grdRoomDetails.Rows[i].FindControl("txtRoomNo");
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtRoomNo, "Room Details ", 12);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }

            }

            return "1";
        }
        catch { return ddHotelName.ClientID + ";Sorry ! You can not Configure Hotel Tariff !"; }
    }
    private void AddRoomConfig()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        objConfig = new HotelTariffConfig();
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {

                objConfig.Action = "A";
                //objConfig.HotelTariffConfigID = Convert.ToInt32(Request.QueryString["TId"]);
                objConfig.HotelTariffConfigID = Convert.ToInt32(hdnId.Value);
                objConfig.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
                objConfig.HotelRoomConfigID = Convert.ToInt32(ddlRoomType.SelectedValue);
                objConfig.NoOfRoomsAvailable = txtNoOfRooms.Text;
                objConfig.PricePerDay = Convert.ToDecimal(txtPricePerDay.Text);
                objConfig.EffectiveDate = txtEffectiveDate.Text;
                objConfig.ExtraPersonRate = Convert.ToDecimal(txtExtraPersonRate.Text);
                objConfig.RoomDetails = CommonHelper.SerializeToXMLString(GetXMLData());
                objConfig.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    RetValue = proxy.AddTariffConfig(objConfig);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                if (hdnId.Value == "0")
                {

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ConfigureHotelTariff.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewConfigureHotelTariff.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }

            }
            else
            {
                strRetval = ValidateAll();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);

            }
        }

        catch (FaultException ex)
        {
            objConfig = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objConfig = null; }
    }
    protected List<HotelTariffConfig> GetXMLData()
    {
        List<HotelTariffConfig> lstRoomDetails = new List<HotelTariffConfig>();
        HotelTariffConfig objXML = new HotelTariffConfig();
        for (int i = 0; i <= grdRoomDetails.Rows.Count - 1; i++)
        {
            HiddenField hdnRoomID = (HiddenField)grdRoomDetails.Rows[i].FindControl("hdnRoomID");
            TextBox txtRoomNo = (TextBox)grdRoomDetails.Rows[i].FindControl("txtRoomNo");
            objXML = new HotelTariffConfig();
            objXML.RoomID = Convert.ToInt32(hdnRoomID.Value);
            objXML.RoomNo = txtRoomNo.Text;
            lstRoomDetails.Add(objXML);

        }
        return lstRoomDetails;
    }
    public void GetData()
    {
        objConfig = new HotelTariffConfig();
        lstConfig = new List<HotelTariffConfig>();
        try
        {
            objConfig.Action = "E";
            objConfig.HotelTariffConfigID = Convert.ToInt32(Server.UrlDecode(Request.QueryString["TId"]));
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstConfig = proxy.ViewHotelTariffConfig(objConfig);
            }
            if (lstConfig.Count > 0)
            {
                foreach (var item in lstConfig)
                {
                    hdnId.Value = item.HotelTariffConfigID.ToString();
                    ddHotelName.SelectedValue = item.PropertyID.ToString();
                    // FillRoomType();
                    ddHotelName_SelectedIndexChanged(ddHotelName, null);
                    ddlRoomType.SelectedValue = item.HotelRoomConfigID.ToString();
                    // GetDetails();
                    ddlRoomType_SelectedIndexChanged(ddHotelName, null);
                    txtNoOfRooms.Text = item.NoOfRoomsAvailable;
                    txtPricePerDay.Text = item.PricePerDay.ToString();
                    txtEffectiveDate.Text = item.EffectiveDate.Replace(' ', '-').ToString();
                    //txtExtraPersonRate.Text = item.ExtraPersonRate.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objConfig = null;
            lstConfig = null;
        }
    }
    private void ButtonText()
    {
        if (hdnId.Value == "0")
        {
            btnSubmit.Text = "Submit";
            btnReset.Text = "Reset";
        }
        else
        {
            btnSubmit.Text = "Update";
            btnReset.Text = "Cancel";
        }
    }

    public void AddDynamicRow()
    {
        List<HotelTariffConfig> lstDynamic = new List<HotelTariffConfig>();
        objConfig = new HotelTariffConfig();
        lstDynamic = (List<HotelTariffConfig>)ViewState["HotelTariffConfig"];
        lstDynamic=lstDynamic.Where(c => c.HotelTariffConfigID == Convert.ToInt32( hdnId.Value)).ToList();
        int Count = lstDynamic.Count;
        try
        {
            if (lstDynamic[0].NoOfRoomsAvailable != null)
            {
                if (lstDynamic.Count == Convert.ToInt32(txtNoOfRooms.Text))
                {
                    grdRoomDetails.DataSource = lstDynamic;
                    grdRoomDetails.DataBind();
                }
                else if (lstDynamic.Count < Convert.ToInt32(txtNoOfRooms.Text))
                {

                    for (int i = 0; i < (Convert.ToInt32(txtNoOfRooms.Text) - Count); i++)
                    {
                        objConfig = new HotelTariffConfig();
                        objConfig.RoomID = 0;
                        objConfig.RoomNo = "";
                        lstDynamic.Add(objConfig);
                    }
                    grdRoomDetails.DataSource = lstDynamic;
                    grdRoomDetails.DataBind();
                }
                else
                {

                    for (int i = 1; i <= (Count - Convert.ToInt32(txtNoOfRooms.Text)); i++)
                    {
                        lstDynamic.RemoveAt(Count - i);
                    }
                    grdRoomDetails.DataSource = lstDynamic;
                    grdRoomDetails.DataBind();
                }
            }
            else
            {
                List<HotelTariffConfig> lstDynamic1 = new List<HotelTariffConfig>();
                for (int i = 0; i < Convert.ToInt32(txtNoOfRooms.Text == "" ? "0" : txtNoOfRooms.Text); i++)
                {
                    objConfig = new HotelTariffConfig();
                    objConfig.RoomID = 0;
                    objConfig.RoomNo = "";
                    lstDynamic1.Add(objConfig);
                }
                grdRoomDetails.DataSource = lstDynamic1;
                grdRoomDetails.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objConfig = null;
            lstDynamic = null;

        }
    }


    #endregion

    protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillRoomType();
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0")
        {
            GetDetails();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddRoomConfig();
    }

    protected void ddlRoomType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0")
        {
            GetDetails();
        }
    }

    #region Grid rowdatabound
    protected void grdRoomDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }
    #endregion

    protected void btnRoomDetails_Click(object sender, EventArgs e)
    {
        //lstConfig=new List<HotelTariffConfig>();
        //lstConfig=null;
        AddDynamicRow();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (hdnId.Value == "0")
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ConfigureHotelTariff.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ViewConfigureHotelTariff.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
    }
}
