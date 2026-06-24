#region Page Info
//**********************************************************************************************
// File Name             : ReleaseHotelRooms.aspx.cs
// Description           : This page is for release block hotel rooms
// Created by            :  Kunja Bihari Sahoo
// Created on            :  27/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using HotelManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class HotelManagement_ReleaseHotelRooms : System.Web.UI.Page
{
    FacilityMaster objFacility = new FacilityMaster();
    List<FacilityMaster> lstFacility = new List<FacilityMaster>();
    HotelTariffConfig objConfig = new HotelTariffConfig();
    List<HotelTariffConfig> lstConfig = new List<HotelTariffConfig>();
    BlockHotelRoom objBlock = new BlockHotelRoom();
    List<BlockHotelRoom> lstBlock = new List<BlockHotelRoom>();
    string strRetval = string.Empty;
    string message = string.Empty;

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        txtReleaseDate.Attributes.Add("readonly", "readonly");
        if (!Page.IsPostBack)
        {
            FillHotel();

            if (!string.IsNullOrEmpty(Request.QueryString["RId"]))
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

    protected void GetBlockRoom()
    {
        objBlock = new BlockHotelRoom();
        lstBlock = new List<BlockHotelRoom>();
        try
        {

            objBlock.Action = "RN";
            objBlock.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
            objBlock.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBlock = proxy.GetHotelRoomDetails(objBlock);
            }
            if (lstBlock.Count > 0)
            {
                lblBlockRooms.Text = lstBlock[0].BlockRooms.ToString();
                
            }
            else
            {
                lblBlockRooms.Text = "0";
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBlock = null;
            lstBlock = null;
        }
    }

    private void ReleaseHotelRooms()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        objBlock = new BlockHotelRoom();
        try
        {
            if (!string.IsNullOrEmpty(Request.QueryString["RId"]))
            {
                objBlock.Action = "UR";
                objBlock.ReleaseID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["RId"]));
            }
            else
            {
                objBlock.Action = "R";
                objBlock.ReleaseID = 0;
            }
            objBlock.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
            objBlock.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            objBlock.BlockRooms = Convert.ToInt32(lblBlockRooms.Text);
            objBlock.ReleaseDate = txtReleaseDate.Text;
            objBlock.ReleaseRooms = Convert.ToInt32(txtReleaseRooms.Text);
            objBlock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                RetValue = proxy.AddBlockHotelRooms(objBlock);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ReleaseHotelRooms.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ReleaseHotelRoomsView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }

        }

        catch (FaultException ex)
        {
            objBlock = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //catch { objProperty = null; strRetval = null; }
        finally { objBlock = null; }
    }
    public void GetData()
    {
         objBlock = new BlockHotelRoom();
         lstBlock = new List<BlockHotelRoom>();
        try
        {
            objBlock.Action = "GD";
            objBlock.ReleaseID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["RId"]));
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBlock = proxy.GetHotelRoomDetails(objBlock);
            }
            if (lstBlock.Count > 0)
            {
                foreach (var item in lstBlock)
                {
                    hdnId.Value =Server.UrlDecode( Request.QueryString["RId"]);
                    ddHotelName.SelectedValue = item.PropertyID.ToString();
                    ddHotelName_SelectedIndexChanged(ddHotelName,null);
                    ddlRoomType.SelectedValue = item.RoomType.ToString();
                    ddlRoomType_SelectedIndexChanged(ddlRoomType, null);
                    txtReleaseDate.Text = item.ReleaseDate.ToString();
                    txtReleaseRooms.Text = item.ReleaseRooms.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objBlock = null;
            lstBlock = null;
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
    #endregion

    protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillRoomType();
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0")
        {
            GetBlockRoom();
        }
    }
    protected void ddlRoomType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0")
        {
            GetBlockRoom();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        ReleaseHotelRooms();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (hdnId.Value == "0")
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ReleaseHotelRooms.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ReleaseHotelRoomsView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
    }
}