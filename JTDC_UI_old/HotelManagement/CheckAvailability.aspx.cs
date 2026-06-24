#region Page Info
//**********************************************************************************************
// File Name             : CheckAvailability.aspx.cs
// Description           : This page is for check availability of hotels
// Created by            :  Kunja Bihari Sahoo
// Created on            :  25/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_UPDATEPROFILE_ADD,USP_JTDC_HM_UPDATEPROFILE_VIEW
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



public partial class CheckAvailability : System.Web.UI.Page
	{
        ManageProperty objProperty = new ManageProperty();
        List<ManageProperty> lstProperty = new List<ManageProperty>();
        OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
        List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
        private int pageSize = 10;
        private int pageIndex = 1;

		protected void Page_Load(object sender, EventArgs e)
		{
            System.Threading.Thread.Sleep(1000);
            txtChkIn.Attributes.Add("readonly", "readonly");
            txtChkOut.Attributes.Add("readonly", "readonly");
            if (!Page.IsPostBack)
            {
                divTaxCongfig.Visible = false;
                FillUnit();
            }
		}

        #region Member Function
        protected void FillUnit()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {
                objProperty.Action = "GU";
                objProperty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                ddlHotelName.DataSource = lstProperty;
                ddlHotelName.DataValueField = "PropertyID";
                ddlHotelName.DataTextField = "UnitName";
                ddlHotelName.DataBind();
                ddlHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
            }
        }
        protected void FillGridview()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {
                objProperty.Action = "CA";
                objProperty.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
                objProperty.FromDate = txtChkIn.Text;
                objProperty.ToDate = txtChkOut.Text;
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                grdCheckAvailability.DataSource = lstProperty;
                grdCheckAvailability.DataBind();

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
            }
        }
        protected void CheckTaxConfig()
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {

                objHotelBooking.Action = "CT";
                objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }
                if (lstHotelBooking.ToArray().Length > 0)
                {
                    if (lstHotelBooking[0].PageSize != 0)
                    {
                        divTaxCongfig.Visible = false;
                        btnShow.Enabled = true;
                    }
                    else
                    {
                        divTaxCongfig.Visible = true;
                        btnShow.Enabled = false;
                       
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objHotelBooking = null;
                lstHotelBooking = null;
            }
        }
        #endregion


        #region Grid rowdatabound
        protected void grdCheckAvailability_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                HiddenField hdnAvailableRooms = (HiddenField)e.Row.FindControl("hdnAvailableRooms");
                Label lblRooms = (Label)e.Row.FindControl("lblRooms");
                System.Web.UI.HtmlControls.HtmlControl divBook = (System.Web.UI.HtmlControls.HtmlControl)e.Row.FindControl("divBook");
                if (hdnAvailableRooms.Value == "0")
                {
                    divBook.Visible = false;
                    lblRooms.Visible = true;
                    lblRooms.Text = "All Rooms Booked";
                }
                else
                {
                    divBook.Visible = true;
                    lblRooms.Visible = false;
                }
            }
        }
        #endregion

    protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGridview();
        }

        protected void ddlHotelName_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckTaxConfig();
        }
    }
