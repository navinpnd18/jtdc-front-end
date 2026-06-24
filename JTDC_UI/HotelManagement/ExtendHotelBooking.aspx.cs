#region Page Info
//**********************************************************************************************
// File Name             : addHotelBooking.aspx.cs
// Description           : This page is for Offline Hotel Booking
// Created by            :  Kunja Bihari Sahoo
// Created on            :  02/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_OFFLINE_HOTELBOOKING_ADD,USP_JTDC_HM_OFFLINE_HOTELBOOKING_VIEW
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


//public partial class ManageOnlineHotelBooking : System.Web.UI.Page
public partial class ExtendHotelBooking : System.Web.UI.Page
{

        OfflineHotelBooking  objHotelBooking = new OfflineHotelBooking();
        List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
        string strRetval = string.Empty;
        string message = string.Empty;
        static int rowIndex = -1;
        static int rowIndex1 = -1;
       

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
            txtChkInDt.Attributes.Add("readonly", "readonly");
            txtChkOutDt.Attributes.Add("readonly", "readonly");
            txtExtendDate.Attributes.Add("readonly", "readonly");
            if (!Page.IsPostBack)
            {
                divBookingDetails.Visible = false;
                divMsg.Visible = false;
                FillHotel();
                FillIdentityType();
                if (!string.IsNullOrEmpty(Request.QueryString["PId"]))
                {
                    ddlHotelName.SelectedValue = Request.QueryString["PId"].ToString();
                    ddlHotelName.Enabled = false;
                    txtChkInDt.Text = Request.QueryString["CheckInDate"].ToString();
                    txtChkOutDt.Text = Request.QueryString["CheckOutDate"].ToString();
                    //FillRoomType();
                    //ddlRoomType.SelectedValue = Request.QueryString["RId"].ToString();
                    //ddlRoomType_SelectedIndexChanged(sender, e);
                }
            }
        }
        #endregion

        #region Member Function
        protected void FillHotel()
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>(); 
            try
            {

                objHotelBooking.Action = "FP";
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }
                ddlHotelName.DataSource = lstHotelBooking;
                ddlHotelName.DataValueField = "PropertyID";
                ddlHotelName.DataTextField = "PropertyName";
                ddlHotelName.DataBind();
                ddlHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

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
        protected void FillIdentityType()
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {

                objHotelBooking.Action = "IT";
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }
                ddlIdentityType.DataSource = lstHotelBooking;
                ddlIdentityType.DataValueField = "IdentityTypeID";
                ddlIdentityType.DataTextField = "IdentityTypeName";
                ddlIdentityType.DataBind();
                ddlIdentityType.Items.Insert(0, new ListItem("--Select--", "0"));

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
        //protected void FillRoomType()
        //{
        //    objHotelBooking = new OfflineHotelBooking();
        //    lstHotelBooking = new List<OfflineHotelBooking>();
        //    try
        //    {

        //        objHotelBooking.Action = "FR";
        //        objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
        //        objHotelBooking.CheckinDate = txtChkInDt.Text;
        //        objHotelBooking.CheckOutDate = txtChkOutDt.Text;
        //        using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
        //        {
        //            lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
        //        }
        //        ddlRoomType.DataSource = lstHotelBooking;
        //        ddlRoomType.DataValueField = "RoomType";
        //        ddlRoomType.DataTextField = "RoomTypeName";
        //        ddlRoomType.DataBind();
        //        ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    finally
        //    {
        //        objHotelBooking = null;
        //        lstHotelBooking = null;
        //    }
        //}

        protected void FillRoomDetails(HiddenField hdnRoomType, RadioButtonList rbnRooms)
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {

                objHotelBooking.Action = "RN";
                objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
                objHotelBooking.RoomType = Convert.ToInt32(hdnRoomType.Value);
                objHotelBooking.CheckinDate = txtChkOutDt.Text;
                objHotelBooking.CheckOutDate = txtExtendDate.Text;
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }
                //ChkRoom.DataSource = lstHotelBooking;
                //ChkRoom.DataValueField = "RoomID";
                //ChkRoom.DataTextField = "RoomNo";
                //ChkRoom.DataBind();

                rbnRooms.DataSource = lstHotelBooking;
                rbnRooms.DataValueField = "RoomID";
                rbnRooms.DataTextField = "RoomNo";
                rbnRooms.DataBind();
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

       
        //private List<OfflineHotelBooking> ConvertToList()
        //{
        //    lstHotelBooking = new List<OfflineHotelBooking>();

        //    foreach (GridViewRow row in this.grdExtendBookingDetails.Rows)
        //    {
        //        CheckBox chkItem = (CheckBox)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("chkSelectSingle");
        //        HiddenField hdnRoomTypeid = (HiddenField)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomTypeid");
        //        RadioButtonList rbnRooms = (RadioButtonList)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("rbnRooms");
        //        HiddenField hdnAdult = (HiddenField)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("hdnAdult");
        //        HiddenField hdnchild = (HiddenField)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("hdnchild");
        //        HiddenField hdnChildAge1 = (HiddenField)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("hdnChildAge1");
        //        HiddenField hdnChildAge2 = (HiddenField)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("hdnChildAge2");
        //        HiddenField hdnExtraPersonAllowed = (HiddenField)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("hdnExtraPersonAllowed");
        //        HiddenField hdnExtraPersonRate = (HiddenField)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("hdnExtraPersonRate");
        //        HiddenField hdnPricePerDay = (HiddenField)grdExtendBookingDetails.Rows[row.RowIndex].FindControl("hdnPricePerDay");
        //        if (chkItem.Checked == true)
        //        {
        //            objHotelBooking = new OfflineHotelBooking();
        //            objHotelBooking.RoomType = Convert.ToInt32(hdnRoomTypeid.Value);
        //            objHotelBooking.RoomID = Convert.ToInt32(rbnRooms.SelectedValue);
        //            objHotelBooking.NoOfAdult = Convert.ToInt32(hdnAdult.Value);
        //            objHotelBooking.NoOfChild = Convert.ToInt32(hdnchild.Value);
        //            objHotelBooking.ChildAge1 = hdnChildAge1.Value;
        //            objHotelBooking.ChildAge2 = hdnChildAge2.Value;
        //            TimeSpan days = Convert.ToDateTime(txtExtendDate.Text) - Convert.ToDateTime(txtChkOutDt.Text);
        //            if (hdnExtraPersonAllowed.Value == "1")
        //            {
        //                objHotelBooking.AllowedExtraPerson = "Yes";
        //                objHotelBooking.ExtraPersonAllowed = 1;
        //                objHotelBooking.Amount = (Convert.ToDecimal(hdnExtraPersonRate.Value) + Convert.ToDecimal(hdnPricePerDay.Value)) * (Convert.ToDecimal(days.TotalDays));
        //            }
        //            else
        //            {
        //                objHotelBooking.AllowedExtraPerson = "No";
        //                objHotelBooking.ExtraPersonAllowed = 0;
        //                objHotelBooking.Amount = Convert.ToDecimal(hdnPricePerDay.Value) * Convert.ToDecimal(days.TotalDays);
        //            }
        //            lstHotelBooking.Add(objHotelBooking);
        //        }
        //    }
        //    return lstHotelBooking;
        //}
       

        protected void UpdateOfflineHotelBooking()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            string MaxID = string.Empty;
            OfflineHotelBooking objUpdateHotelBooking = new OfflineHotelBooking();
            try
            {
            if ((strRetval = ValidateAll()) == "1")
            {
                objUpdateHotelBooking.Action = "E";
                objUpdateHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                objUpdateHotelBooking.CheckinDate = txtExtendDate.Text;
                objUpdateHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    RetValue = proxy.AddOfflineHotelDetails(objUpdateHotelBooking);
                }
                string[] rtnVal = new string[3];
                rtnVal = RetValue.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='BookingHotelDetails.aspx?RefNo=" + rtnVal[1].ToString() + "&Extend=1&BookingId=" + rtnVal[2].ToString() + "& Extend=1&OldRef=" + hdnReferenceNo.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                string[] outValues = strRetval.Split(';');

                outValues = null;
            }
            }

            catch (FaultException ex)
            {
                objUpdateHotelBooking = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            //  catch { objProperty = null; strRetval = null; }
            finally { objUpdateHotelBooking = null; }
        }

        protected string ValidateAll()
        {
            try
            {
                //if (txtUnitName.Text == string.Empty)
                //{
                //    return txtUnitName.ClientID + ";Please enter Unit Name !";
                //}
                //if (ddlPropertyType.SelectedValue == "0" || ddlPropertyType.SelectedValue == " ")
                //{
                //    return ddlPropertyType.ClientID + ";Please Select Property Type !";
                //}
                //if (txtContactPerson.Text == string.Empty)
                //{
                //    return txtContactPerson.ClientID + ";Please enter Contact Person !";
                //}
                //if (txtEmailId.Text == string.Empty)
                //{
                //    return txtEmailId.ClientID + ";Please enter Email Id !";
                //}
                //if (txtAddress.Text == string.Empty)
                //{
                //    return txtAddress.ClientID + ";Please enter Address !";
                //}
                //if (ddlState.SelectedValue == "0" || ddlState.SelectedValue == " ")
                //{
                //    return ddlState.ClientID + ";Please Select State !";
                //}
                //if (ddlDistrict.SelectedValue == "0" || ddlDistrict.SelectedValue == " ")
                //{
                //    return ddlDistrict.ClientID + ";Please Select District !";
                //}
                //if (ddlLocation.SelectedValue == "0" || ddlLocation.SelectedValue == " ")
                //{
                //    return ddlLocation.ClientID + ";Please Select Location !";
                //}
                //if (txtPIN.Text == string.Empty)
                //{
                //    return txtPIN.ClientID + ";Please enter PIN !";
                //}
                //if (txtResistrationNo.Text == string.Empty)
                //{
                //    return txtResistrationNo.ClientID + ";Please enter Registration No. !";
                //}

                //if (txtPanNo.Text == string.Empty)
                //{
                //    return txtPanNo.ClientID + ";Please enter PAN No. !";
                //}
                //if (txtServiceTaxNo.Text == string.Empty)
                //{
                //    return txtServiceTaxNo.ClientID + ";Please enter Service Tax No. !";
                //}
                //if (txtLabourLicenseNo.Text == string.Empty)
                //{
                //    return txtLabourLicenseNo.ClientID + ";Please enter Labour License No. !";
                //}

                return "1";
            }
            catch { return ddlHotelName.ClientID + ";Sorry ! You can not Book Hotel !"; }
        }

        protected void GetBookingDetails()
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {
                objHotelBooking.Action = "EB";
                objHotelBooking.BookingRefNo = txtRefNo.Text;
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }
                if (lstHotelBooking.Count > 0)
                {
                    divBookingDetails.Visible = true;
                    hdnBookingID.Value = lstHotelBooking[0].BookingID.ToString();
                    ddlHotelName.SelectedValue = lstHotelBooking[0].PropertyID.ToString();
                    ddlHotelName.Enabled = false;
                    txtCustomerNm.Text = lstHotelBooking[0].CustomerName.ToString();
                    txtCustomerNm.Enabled = false;
                    txtMobNo.Text = lstHotelBooking[0].MobileNo.ToString();
                    txtMobNo.Enabled = false;
                    txtEmailId.Text = lstHotelBooking[0].EmailID.ToString();
                    txtEmailId.Enabled = false;
                    txtAddress.Text = lstHotelBooking[0].Address.ToString();
                    txtAddress.Enabled = false;
                    ddlIdentityType.SelectedValue = lstHotelBooking[0].IdentityTypeID.ToString();
                    ddlIdentityType.Enabled = false;
                    txtIdentiFicationNo.Text = lstHotelBooking[0].IdentityNo.ToString();
                    txtIdentiFicationNo.Enabled = false;
                    ddlNationality.SelectedValue = lstHotelBooking[0].NationalityType.ToString();
                    ddlNationality.Enabled = false;
                    txtChkInDt.Text = lstHotelBooking[0].CheckinDate.ToString();
                    txtChkInDt.Enabled = false;
                    txtCheckinTime.Text = lstHotelBooking[0].CheckinTime.ToString();
                    txtCheckinTime.Enabled = false;
                    txtChkOutDt.Text = lstHotelBooking[0].CheckOutDate.ToString();
                    txtChkOutDt.Enabled = false;
                    ViewState["BookingDetails"] = lstHotelBooking;
                    grdBookingDetails.DataSource = lstHotelBooking;
                    grdBookingDetails.DataBind();
                    divMsg.Visible = false;
                    hdnReferenceNo.Value = txtRefNo.Text;
                }
                else
                {
                    divBookingDetails.Visible = false;
                    divMsg.Visible = true;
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
        
        protected void CheckAvailability()
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {

                objHotelBooking.Action = "AC";
                objHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                objHotelBooking.CheckinDate = txtExtendDate.Text;
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }
                hdnExtend.Value = "1";
                if (lstHotelBooking[0].PageNo == 0)
                {
                    lblAvailablity.Visible = true;
                    lblAvailablity.Text = "Rooms available for this booking date...!";
                    lblAvailablity.ForeColor = System.Drawing.Color.Green;
                    btnSubmit.Visible = true;
                    //btnSubmit.Enabled = true;
                }
                else
                {
                    lblAvailablity.Visible = true;
                    lblAvailablity.Text = "Rooms not available for this booking date...!";
                    lblAvailablity.ForeColor = System.Drawing.Color.Red;
                    btnSubmit.Visible = false;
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

        protected void btnCheckAvialability_Click(object sender, EventArgs e)
        {
            CheckAvailability();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            UpdateOfflineHotelBooking();
        }

        protected void grdExtendBookingDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnRoomTypeid = (HiddenField)e.Row.FindControl("hdnRoomTypeid");
                RadioButtonList rbnRooms = (RadioButtonList)e.Row.FindControl("rbnRooms");
                FillRoomDetails(hdnRoomTypeid, rbnRooms);
            }
        }
        protected void btnShow_Click(object sender, EventArgs e)
        {
            if (CommonHelper.Validate_Regex_Alphanumeric(txtRefNo, " Reference No.") == "PASS")
            {
                GetBookingDetails();
            }
            else
            {
                txtRefNo.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.Validate_Regex_Alphanumeric(txtRefNo, " Reference No.") + "');", true);

            }
        }
    }
