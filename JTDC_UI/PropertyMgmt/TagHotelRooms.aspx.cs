#region Page Info
//**********************************************************************************************
// File Name             : TagHotelRooms.aspx.cs
// Description           : This page is for tag hotel to room type
// Created by            :  Kunja Bihari Sahoo
// Created on            :  29/01/2016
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



    public partial class TagHotelRooms : System.Web.UI.Page
    {
        FacilityMaster objFacility = new FacilityMaster();
        List<FacilityMaster> lstFacility = new List<FacilityMaster>();
        HotelRoomConfig objConfig = new HotelRoomConfig();
        List<HotelRoomConfig> lstConfig = new List<HotelRoomConfig>();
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
                FillHotel();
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

        protected void FillRoomConfigDetails()
        {
            objConfig = new HotelRoomConfig();
            lstConfig = new List<HotelRoomConfig>();
            try
            {

                objConfig.Action = "T";
                objConfig.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstConfig = proxy.ViewHotelRoomConfig(objConfig);
                }
                if (lstConfig.Count > 0)
                {
                    grdTag.DataSource = lstConfig;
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
                objConfig = null;
                lstConfig = null;
            }
        }

        private void AddTagFacility()
        {
            try
            {
                string strRetval = string.Empty;
                string RetValue = string.Empty;
                objConfig = new HotelRoomConfig();
                objConfig.Action = "TC";
                objConfig.PropertyID = Convert.ToInt32(ddHotelName.SelectedValue);
                objConfig.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objConfig.XML = CommonHelper.SerializeToXMLString(GetXMLData());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    RetValue = proxy.AddRoomConfig(objConfig);
                }
                string[] rtnVal = new string[2];
                rtnVal = RetValue.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                if (rtnVal[0] == "1")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='TagHotelRooms.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            finally
            {
                objConfig = null;
            }
        }
        protected List<HotelRoomConfig> GetXMLData()
        {
            List<HotelRoomConfig> lstconfg = new List<HotelRoomConfig>();
            HotelRoomConfig objXML = new HotelRoomConfig();
            for (int i = 0; i <= grdTag.Rows.Count - 1; i++)
            {
                CheckBox chkItem = (CheckBox)grdTag.Rows[i].FindControl("chkSelectSingle");
                HiddenField hdnConfigDetailID = (HiddenField)grdTag.Rows[i].FindControl("hdnConfigDetailID");
                HiddenField hdnRoomConfigID = (HiddenField)grdTag.Rows[i].FindControl("hdnRoomConfigID");
                TextBox txtNoOfPersonAllowed = (TextBox)grdTag.Rows[i].FindControl("txtNoOfPersonAllowed");
                RadioButtonList rbnExtraPerson = (RadioButtonList)grdTag.Rows[i].FindControl("rbnExtraPerson");
                RadioButtonList rbnExtraBed = (RadioButtonList)grdTag.Rows[i].FindControl("rbnExtraBed");
                TextBox txtNoOfExtraPersonAllowed = (TextBox)grdTag.Rows[i].FindControl("txtNoOfExtraPersonAllowed");
                if (chkItem.Checked == true)
                {
                    objXML = new HotelRoomConfig();
                    objXML.HotelRoomConfigDetailID = Convert.ToInt32(hdnConfigDetailID.Value);
                    objXML.HotelRoomConfigID = Convert.ToInt32(hdnRoomConfigID.Value);
                    objXML.NoOfPersonAllowed = txtNoOfPersonAllowed.Text;
                    objXML.ExtraPeson = Convert.ToInt32(rbnExtraPerson.SelectedValue);
                    if (rbnExtraPerson.SelectedValue == "1")
                    {
                        objXML.NoOfExtraPerson = Convert.ToInt32(txtNoOfExtraPersonAllowed.Text);
                    }
                    else
                    {
                        objXML.NoOfExtraPerson = 0;
                    }
                    objXML.ExtraBedAvailable = Convert.ToInt32(rbnExtraBed.SelectedValue);
                    lstconfg.Add(objXML);
                }
            }
            return lstconfg;
        }
        #endregion

        protected void grdTag_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnStatus");
                HiddenField hdnExtraPeson = (HiddenField)e.Row.FindControl("hdnExtraPeson");
                HiddenField hdnExtraBedAvailable = (HiddenField)e.Row.FindControl("hdnExtraBedAvailable");
                CheckBox chkSelectSingle = (CheckBox)e.Row.FindControl("chkSelectSingle");
                RadioButtonList rbnExtraPerson = (RadioButtonList)e.Row.FindControl("rbnExtraPerson");
                RadioButtonList rbnExtraBed = (RadioButtonList)e.Row.FindControl("rbnExtraBed");
                TextBox txtNoOfExtraPersonAllowed = (TextBox)e.Row.FindControl("txtNoOfExtraPersonAllowed");
                if (hdnStatus.Value == "1")
                {
                    chkSelectSingle.Checked = true;
                }
                else
                {
                    chkSelectSingle.Checked = false;
                }
                if (hdnExtraPeson.Value != "0")
                {
                    rbnExtraPerson.SelectedValue = hdnExtraPeson.Value;
                }
                if (rbnExtraPerson.SelectedValue == "1")
                {
                    txtNoOfExtraPersonAllowed.Visible = true;
                }
                else
                {
                    txtNoOfExtraPersonAllowed.Visible = false;
                }
                if (hdnExtraBedAvailable.Value != "0")
                {
                    rbnExtraBed.SelectedValue = hdnExtraBedAvailable.Value;
                }
            }
        }

        protected void ddHotelName_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillRoomConfigDetails();
        }

        protected void rbnExtraPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioButtonList rbnExtraPerson = ((RadioButtonList)sender);
            GridViewRow gvr = (GridViewRow)rbnExtraPerson.Parent.Parent;
            TextBox txtNoOfExtraPersonAllowed = (TextBox)gvr.FindControl("txtNoOfExtraPersonAllowed");
            if (rbnExtraPerson.SelectedValue == "1")
            {
                txtNoOfExtraPersonAllowed.Visible = true;
            }
            else
            {
                txtNoOfExtraPersonAllowed.Visible = false;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddTagFacility();
        }
    }
