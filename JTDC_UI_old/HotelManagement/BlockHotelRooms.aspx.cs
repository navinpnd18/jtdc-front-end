#region Page Info
//**********************************************************************************************
// File Name             : BlockHotelRooms.aspx.cs
// Description           : This page is for block hotel rooms
// Created by            :  Kunja Bihari Sahoo
// Created on            :  26/05/2016
// Modification History  :
//                           <CR no.>         <Date>             <Modified by>                  <Modification Summary>'
//                              1           27-04-2017         Sonasri Tripathy               Get number of Blocked Rooms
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

public partial class HotelManagement_BlockHotelRooms : System.Web.UI.Page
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
        System.Threading.Thread.Sleep(1000);
        if (!Page.IsPostBack)
        {
            FillHotel();

            if (!string.IsNullOrEmpty(Request.QueryString["BId"]))
            {
                hdnId.Value = Server.UrlDecode(Request.QueryString["BId"]);
                GetBlockRoomDetail();
                ButtonText();
            }

        }
        txtBlockFrmDate.Attributes.Add("readonly", "true");
        txtBlockToDate.Attributes.Add("readonly", "true");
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

    protected void GetTotalRoomNo()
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
                lblNoofRooms.Text = lstBlock[0].NoOfRooms.ToString();

                //txtBlockRooms.Text = lstBlock[0].BlockRooms.ToString();
                //if (lstBlock[0].BlockRooms > 0)
                //{
                //    //hdnId.Value = "1";
                //    hdnId.Value = lstBlock[0].BlockRoomID.ToString();
                //    btnSubmit.Text = "Update";
                //}
                //else
                //{
                //    hdnId.Value = "0";
                //    btnSubmit.Text = "Submit";
                //}
                //txtBlockFrmDate.Text = lstBlock[0].BlockFromDate;
                //txtBlockToDate.Text = lstBlock[0].BlockToDate;
            }
            else
            {
                lblNoofRooms.Text = "0";
                txtBlockRooms.Text = "0";
                //txtBlockFrmDate.Text = string.Empty;
                //txtBlockToDate.Text = string.Empty;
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

    protected void GetBlockedRooms()
    {
        objBlock = new BlockHotelRoom();
        lstBlock = new List<BlockHotelRoom>();
        try
        {
            objBlock.Action = "RB";
            objBlock.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
            objBlock.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            objBlock.BlockFromDate = txtBlockFrmDate.Text;
            objBlock.BlockToDate = txtBlockToDate.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBlock = proxy.GetHotelRoomDetails(objBlock);
            }
            if (lstBlock.Count > 0)
            {
                //lblNoofRooms.Text = lstBlock[0].NoOfRooms.ToString();

                txtBlockRooms.Text = lstBlock[0].BlockRooms.ToString();
                //if (lstBlock[0].BlockRooms > 0)
                //{
                //    //hdnId.Value = "1";
                //    hdnId.Value = lstBlock[0].BlockRoomID.ToString();
                //    btnSubmit.Text = "Update";
                //}
                //else
                //{
                //    hdnId.Value = "0";
                //    btnSubmit.Text = "Submit";
                //}
            }
            else
            {
                lblNoofRooms.Text = "0";
                txtBlockRooms.Text = "0";
                //txtBlockFrmDate.Text = string.Empty;
                //txtBlockToDate.Text = string.Empty;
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

    protected void GetBlockRoomDetail()
    {
        objBlock = new BlockHotelRoom();
        lstBlock = new List<BlockHotelRoom>();
        try
        {

            objBlock.Action = "E";
            objBlock.BlockRoomID = Convert.ToInt32(hdnId.Value);

            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstBlock = proxy.GetHotelRoomDetails(objBlock);
            }
            if (lstBlock.Count > 0)
            {

                ddHotelName.SelectedValue = lstBlock[0].PropertyID.ToString();

                FillRoomType();

                ddlRoomType.SelectedValue = lstBlock[0].RoomType.ToString();

                lblNoofRooms.Text = lstBlock[0].ReleaseRooms.ToString();


                txtBlockFrmDate.Text = lstBlock[0].BlockFromDate;
                txtBlockToDate.Text = lstBlock[0].BlockToDate;
                txtBlockRooms.Text = lstBlock[0].BlockRooms.ToString();
                txtRemarks.Text = lstBlock[0].Remarks;
            }
            //else
            //{
            //    lblNoofRooms.Text = "0";
            //    txtBlockRooms.Text = "0";
            //    txtBlockFrmDate.Text = string.Empty;
            //    txtBlockToDate.Text = string.Empty;
            //}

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


    private void AddBlockHotelRooms()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        objBlock = new BlockHotelRoom();
        try
        {

            if (!string.IsNullOrEmpty(Request.QueryString["BId"]))
            {
                objBlock.Action = "UB";
                objBlock.BlockRoomID = Convert.ToInt32(hdnId.Value);
            }
            else
            {
                objBlock.Action = "A";
            }
            objBlock.BlockRoomID = Convert.ToInt32(hdnId.Value);
            objBlock.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
            objBlock.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            objBlock.NoOfRooms = Convert.ToInt32(lblNoofRooms.Text);
            objBlock.BlockRooms = Convert.ToInt32(txtBlockRooms.Text);
            objBlock.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objBlock.BlockFromDate = txtBlockFrmDate.Text;
            objBlock.BlockToDate = txtBlockToDate.Text;
            objBlock.Remarks = txtRemarks.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                RetValue = proxy.AddBlockHotelRooms(objBlock);
            }
            string[] rtnVal = new string[2];
            rtnVal = RetValue.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='BlockHotelRooms.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='BlockHotelRoomsView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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
        //  catch { objProperty = null; strRetval = null; }
        finally { objBlock = null; }
    }

    #endregion

    protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillRoomType();
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0" && txtBlockFrmDate.Text != "" || txtBlockToDate.Text != "")
        {
            GetBlockedRooms();
        }
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0")
        {
            GetTotalRoomNo();
        }
        //txtBlockFrmDate.Text = string.Empty;
        //txtBlockToDate.Text = string.Empty;
    }

    protected void ddlRoomType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0" && txtBlockFrmDate.Text != "" || txtBlockToDate.Text != "")
        {
            GetBlockedRooms();
        }
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0")
        {
            GetTotalRoomNo();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddBlockHotelRooms();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (hdnId.Value == "0")
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='BlockHotelRooms.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='BlockHotelRoomsView.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
    }

    protected void txtBlockFrmDate_TextChanged(object sender, EventArgs e)
    {
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0" && txtBlockFrmDate.Text != "" || txtBlockToDate.Text != "")
        {
            GetBlockedRooms();
        }
        GetTotalRoomNo();
    }

    protected void txtBlockToDate_TextChanged(object sender, EventArgs e)
    {
        if (ddHotelName.SelectedValue != "0" && ddlRoomType.SelectedValue != "0" && txtBlockFrmDate.Text != "" || txtBlockToDate.Text != "")
        {
            GetBlockedRooms();
        }
        GetTotalRoomNo();
    }
}
