#region Page Info
//**********************************************************************************************
// File Name             : ConfigureHotelRooms.aspx.cs
// Description           : This page is for Configure Hotel Rooms
// Created by            :  Kunja Bihari Sahoo
// Created on            :  21/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_HOTEL_ROOM_CONFIG_ADD,USP_JTDC_PROPERTY_HOTEL_ROOM_CONFIG_VIEW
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



    public partial class ManageHotelRoom : System.Web.UI.Page
    {
        HotelRoomConfig objHotelRoomConfig = new HotelRoomConfig();
        List<HotelRoomConfig> lstHotelRoomConfig = new List<HotelRoomConfig>();
        string strRetval = string.Empty;
        string message = string.Empty;

        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
            if (!Page.IsPostBack)
            {
                txtRoomType.Focus();
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                    ButtonText();
                }
            }

        }
        #endregion

        #region Member Function
        protected string ValidateAll()
        {
            try
            {
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtRoomType, "Room Type ", 100);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtDescription, "Description ", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }

                //if (txtNoOfPerson.Text == string.Empty)
                //{
                //    return txtNoOfPerson.ClientID + ";Please enter No. Of Person Allowed !";
                //}

                return "1";
            }
            catch { return txtRoomType.ClientID + ";Sorry ! You can not Configure Hotel Details !"; }
        }
        private void AddRoomConfig()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            objHotelRoomConfig = new HotelRoomConfig();
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {

                    objHotelRoomConfig.Action = "A";
                    objHotelRoomConfig.HotelRoomConfigID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                    objHotelRoomConfig.RoomType = txtRoomType.Text;
                    objHotelRoomConfig.Description = txtDescription.Text;
                    ////objHotelRoomConfig.NoOfPersonAllowed = txtNoOfPerson.Text;
                    ////objHotelRoomConfig.ExtraBedAvailable =Convert.ToInt32(rbnExtraBed.SelectedValue);
                    objHotelRoomConfig.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        RetValue = proxy.AddRoomConfig(objHotelRoomConfig);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    if (hdnId.Value == "0")
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ConfigureHotelRooms.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewConfigureHotelRoms.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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
                objHotelRoomConfig = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            //  catch { objProperty = null; strRetval = null; }
            finally { objHotelRoomConfig = null; }
        }
        public void GetData()
        {
            objHotelRoomConfig = new HotelRoomConfig();
            lstHotelRoomConfig = new List<HotelRoomConfig>();
            try
            {
                objHotelRoomConfig.Action = "E";
                objHotelRoomConfig.HotelRoomConfigID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstHotelRoomConfig = proxy.ViewHotelRoomConfig(objHotelRoomConfig);
                }
                if (lstHotelRoomConfig.Count > 0)
                {
                    foreach (var item in lstHotelRoomConfig)
                    {
                        hdnId.Value = item.HotelRoomConfigID.ToString();
                        txtRoomType.Text = item.RoomType;
                        txtDescription.Text = item.Description;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objHotelRoomConfig = null;
                lstHotelRoomConfig = null;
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

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddRoomConfig();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ViewConfigureHotelRoms.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ConfigureHotelRooms.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
}
