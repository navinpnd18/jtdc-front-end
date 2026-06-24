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


    public partial class ManageOnlineHotelBooking : System.Web.UI.Page
    {

        OfflineHotelBooking       objHotelBooking = new OfflineHotelBooking();
        List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
        string strRetval = string.Empty;
        string message = string.Empty;
        static int rowIndex = -1;
        static int rowIndex1 = -1;
       

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            txtChkInDt.Attributes.Add("readonly", "readonly");
            txtChkOutDt.Attributes.Add("readonly", "readonly");
            txtCheckinTime.Attributes.Add("readonly", "readonly");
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
                objHotelBooking.CheckinDate = txtChkInDt.Text;
                objHotelBooking.CheckOutDate = txtChkOutDt.Text;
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

        //protected void FillExtraPersonDetails()
        //{
        //    objHotelBooking = new OfflineHotelBooking();
        //    lstHotelBooking = new List<OfflineHotelBooking>();
        //    try
        //    {

        //        objHotelBooking.Action = "P";
        //        objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
        //        objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
        //        using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
        //        {
        //            lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
        //        }
        //        if (lstHotelBooking.Count > 0)
        //        {
        //            hdnPricePerDay.Value = lstHotelBooking[0].PricePerDay.ToString();
        //            hdnExtraPersonRate.Value = lstHotelBooking[0].ExtraPersonRate.ToString();
        //            if (lstHotelBooking[0].ExtraPerson == 1)
        //            {
        //                thExtraPerson.Visible = true;
        //                tdExtraPerson.Visible = true;
        //            }
        //            else
        //            {
        //                thExtraPerson.Visible = false;
        //                tdExtraPerson.Visible = false;
        //            }
        //        }
        //       ddlAdult.Items.Clear();
        //       for(int i=1;i<=lstHotelBooking[0].NoOfPerson;i++)
        //       {
        //           ddlAdult.Items.Add(new ListItem(i.ToString(), i.ToString()));
        //       }
        //       ddlAdult.Items.Insert(0, new ListItem("--Select--", "0"));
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

        //protected void AddBookingDetails()
        //{

        //    lstHotelBooking = new List<OfflineHotelBooking>();
        //    try
        //    {

        //        if (grdBookingDetails.Rows.Count > 0)
        //        {
        //            ConvertToList();
        //        }
        //        objHotelBooking = new OfflineHotelBooking();
        //        objHotelBooking.RoomTypeName = ddlRoomType.SelectedItem.Text;
        //        objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
        //        objHotelBooking.NoOfAdult = Convert.ToInt32(ddlAdult.SelectedValue);
        //        objHotelBooking.NoOfChild = Convert.ToInt32(ddlChild.SelectedValue);
        //        if (ddlChild.SelectedValue == "0")
        //        {
        //            objHotelBooking.ChildAge1 = "0" ;
        //            objHotelBooking.ChildAge2 = "0";
        //        }
        //        else if (ddlChild.SelectedValue == "1")
        //        {
        //            objHotelBooking.ChildAge1 = ddlChildAge1.SelectedValue;
        //            objHotelBooking.ChildAge2 = "0";
        //        }
        //        else
        //        {
        //            objHotelBooking.ChildAge1 = ddlChildAge1.SelectedValue;
        //            objHotelBooking.ChildAge2 = ddlChildAge2.SelectedValue;
        //        }
        //        objHotelBooking.RoomNo = rbnRooms.SelectedItem.Text;
        //        objHotelBooking.RoomID = Convert.ToInt32(rbnRooms.SelectedValue);
        //        if (rbtnExtraPersonAllowed.SelectedValue == "1")
        //        {
        //            objHotelBooking.AllowedExtraPerson = "Yes";
        //            objHotelBooking.ExtraPersonAllowed = Convert.ToInt32(rbtnExtraPersonAllowed.SelectedValue);
        //            objHotelBooking.Amount = Convert.ToDecimal(hdnExtraPersonRate.Value) + Convert.ToDecimal(hdnPricePerDay.Value);
        //        }
        //        else
        //        {
        //            objHotelBooking.AllowedExtraPerson = "No";
        //            objHotelBooking.ExtraPersonAllowed =0;
        //            objHotelBooking.Amount = Convert.ToDecimal(hdnPricePerDay.Value);
        //        }
               

        //        if (btnAddmore.Text == "Add More")
        //        {
        //            lstHotelBooking.Add(objHotelBooking);
        //        }
        //        else
        //        {
        //            lstHotelBooking.RemoveAt(rowIndex);
        //            lstHotelBooking.Insert(rowIndex, objHotelBooking);
        //        }
        //        FillGridView(lstHotelBooking);
          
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

        private List<OfflineHotelBooking> ConvertToList()
        {
            lstHotelBooking = new List<OfflineHotelBooking>();

            foreach (GridViewRow row in this.grdBookingDetails.Rows)
            {
                objHotelBooking = new OfflineHotelBooking();
                objHotelBooking.RoomBookingID = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomBookingID")).Value);
                objHotelBooking.RoomType = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomTypeid")).Value);
                objHotelBooking.RoomID = Convert.ToInt32(((RadioButtonList)grdBookingDetails.Rows[row.RowIndex].FindControl("rbnRooms")).SelectedValue);
                lstHotelBooking.Add(objHotelBooking);
            }
            ViewState["CurrentList"] = lstHotelBooking;
            return lstHotelBooking;
        }
        //private void FillGridView(List<OfflineHotelBooking> listRoomDetails)
        //{
        //    ViewState["CurrentList"] = listRoomDetails;
        //    grdBookingDetails.DataSource = listRoomDetails;
        //    grdBookingDetails.DataBind();
        //    ClearItem();
        //}
        //protected void ClearItem()
        //{
        //    ddlRoomType.SelectedValue = "0";
        //    ddlAdult.SelectedValue = "0";
        //    ddlChild.SelectedValue = "0";
        //    ddlChildAge1.Visible = false;
        //    ddlChildAge2.Visible = false;
        //    rbnRooms.DataSource = null;
        //    rbnRooms.DataBind();
        //    thExtraPerson.Visible = false;
        //    tdExtraPerson.Visible = false;
        //    btnAddmore.Text = "Add More";
        //}
        protected string ValidateAddMore1()
        {
            try
            {

                strRetval = CommonHelper.ValidateTextbox_NonMandatory_Alphabets(txtName, "Name ", 100);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }



                strRetval = CommonHelper.ValidateTextbox_NonMandatory_Numbers(txtAge, "Age ", 4);
                if (strRetval != "PASS")
                {
                    txtIdentiFicationNo.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_NonMandatory_Alphabets(txtRelation, "Relation ", 20);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }



                return "1";
            }
            catch { return ddlHotelName.ClientID + ";Sorry ! You can not Book Hotel !"; }
        }
        protected void AddExtraPersonDetails()
        {

            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {
                if ((strRetval = ValidateAddMore1()) == "1")
                {
                    if (grdExtraPersonDetails.Rows.Count > 0)
                    {
                        ConvertToList1();
                    }
                    objHotelBooking = new OfflineHotelBooking();
                    objHotelBooking.ExtraPersonName = txtName.Text;
                    objHotelBooking.Age = txtAge.Text;
                    objHotelBooking.Relation = txtRelation.Text;
                    if (btnAddmore1.Text == "Add More")
                    {
                        lstHotelBooking.Add(objHotelBooking);
                    }
                    else
                    {
                        lstHotelBooking.RemoveAt(rowIndex1);
                        lstHotelBooking.Insert(rowIndex1, objHotelBooking);
                    }
                    FillGridView1(lstHotelBooking);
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
                objHotelBooking = null;
                lstHotelBooking = null;
            }
        }

        private List<OfflineHotelBooking> ConvertToList1()
        {
            lstHotelBooking = new List<OfflineHotelBooking>();

            foreach (GridViewRow row in this.grdExtraPersonDetails.Rows)
            {
                objHotelBooking = new OfflineHotelBooking();
                objHotelBooking.ExtraPersonName = row.Cells[1].Text;
                objHotelBooking.Age = row.Cells[2].Text;
                objHotelBooking.Relation = row.Cells[3].Text;
                lstHotelBooking.Add(objHotelBooking);
            }
            return lstHotelBooking;
        }
        private void FillGridView1(List<OfflineHotelBooking> listRoomDetails)
        {
            ViewState["CurrentList1"] = listRoomDetails;
            grdExtraPersonDetails.DataSource = listRoomDetails;
            grdExtraPersonDetails.DataBind();
            ClearItem1();
        }
        protected void ClearItem1()
        {
            txtName.Text = string.Empty;
            txtAge.Text = string.Empty;
            txtRelation.Text = string.Empty;
            btnAddmore1.Text = "Add More";
        }

        protected void UpdateOfflineHotelBooking()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            string MaxID = string.Empty;
            OfflineHotelBooking objUpdateHotelBooking = new OfflineHotelBooking();
            try
            {
                //if ((strRetval = ValidateAll()) == "1")
                //{
                    objUpdateHotelBooking.Action = "U";
                    objUpdateHotelBooking.BookingID = Convert.ToInt32(hdnBookingID.Value);
                    objUpdateHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
                    objUpdateHotelBooking.CheckinTime = txtCheckinTime.Text;
                    List<OfflineHotelBooking> lstXML = ConvertToList();
                    objUpdateHotelBooking.XMLHotelBookingDetails = CommonHelper.SerializeToXMLString(lstXML);
                    objUpdateHotelBooking.XMLExtraPersonDetails = ViewState["CurrentList1"] == null ? " " : CommonHelper.SerializeToXMLString(ViewState["CurrentList1"]);
                    objUpdateHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                    {
                        RetValue = proxy.AddOfflineHotelDetails(objUpdateHotelBooking);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ManageOnlineHotelBooking.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                  
                //}
                //else
                //{
                //    string[] outValues = strRetval.Split(';');

                //    outValues = null;
                //}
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
                strRetval = CommonHelper.Validatedropdown(ddlHotelName, "Hotel Name ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtCustomerNm, "Customer Name ", 100);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "Address ", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateMobile(txtMobNo, "Mobile No ", "YES");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                //strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtEmailId, "Email Id ", 200);
                //if (strRetval != "PASS")
                //{
                //    return strRetval;
                //}
                if (txtEmailId.Text !=string.Empty)
                {
                    strRetval = CommonHelper.ValidateEmailTextBox(txtEmailId, "Email Id ", 200);
                    if (strRetval != "PASS")
                    {
                        return strRetval;
                    }
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtIdentiFicationNo, "Identity No. ");
                if (strRetval != "PASS")
                {
                    txtIdentiFicationNo.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlNationality, "Nationallity ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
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
                objHotelBooking.Action = "VD";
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
                    txtChkOutDt.Text = lstHotelBooking[0].CheckOutDate.ToString();
                    txtChkOutDt.Enabled = false;
                    txtCheckinTime.Text = lstHotelBooking[0].CheckinTime.ToString();
                    grdBookingDetails.DataSource = lstHotelBooking;
                    grdBookingDetails.DataBind();
                    divMsg.Visible = false;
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
        #endregion

        protected void ddlRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //FillRoomDetails();
            //FillExtraPersonDetails();
        }

        //protected void ddlChild_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlChild.SelectedValue == "0")
        //    {
        //        ddlChildAge1.Visible = false;
        //        ddlChildAge2.Visible = false;
        //    }
        //    else if (ddlChild.SelectedValue == "1")
        //    {
        //        ddlChildAge1.Visible = true;
        //        ddlChildAge2.Visible = false;
        //    }
        //    else
        //    {
        //        ddlChildAge1.Visible = true;
        //        ddlChildAge2.Visible = true;
        //    }
        //}

        protected void btnCheckAvialability_Click(object sender, EventArgs e)
        {
            //FillRoomType();
        }

        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            //AddBookingDetails();
        }
        protected void btnAddmore1_Click(object sender, EventArgs e)
        {
            AddExtraPersonDetails();
        }

        protected void grdBookingDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            List<OfflineHotelBooking> objList = new List<OfflineHotelBooking>();
            objList = ConvertToList();
            objList.RemoveAt(e.RowIndex);
            //FillGridView(objList);
        }
        
        protected void grdBookingDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            rowIndex = e.RowIndex;
            //FillRoomType();
            //ddlRoomType.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnRoomTypeid")).Value;
            //ddlRoomType_SelectedIndexChanged(sender, e);
            //ddlAdult.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnAdult")).Value;
            //ddlChild.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnchild")).Value;
            //ddlChild_SelectedIndexChanged(sender, e);
            //ddlChildAge1.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnChildAge1")).Value;
            //ddlChildAge2.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnChildAge2")).Value;
            //rbnRooms.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnRoomID")).Value;
            //rbtnExtraPersonAllowed.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnExtraPersonAllowed")).Value;
            //btnAddmore.Text = "Update";
        }

        protected void grdExtraPersonDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            List<OfflineHotelBooking> objList = new List<OfflineHotelBooking>();
            objList = ConvertToList1();
            objList.RemoveAt(e.RowIndex);
            FillGridView1(objList);
        }

        protected void grdExtraPersonDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            rowIndex1 = e.RowIndex;
            txtName.Text = ((HiddenField)grdExtraPersonDetails.Rows[e.RowIndex].FindControl("hdnExtraPersonName")).Value;
            txtAge.Text = ((HiddenField)grdExtraPersonDetails.Rows[e.RowIndex].FindControl("hdnAge")).Value;
            txtRelation.Text = ((HiddenField)grdExtraPersonDetails.Rows[e.RowIndex].FindControl("hdnRelation")).Value;
            btnAddmore1.Text = "Update";
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            UpdateOfflineHotelBooking();
        }

        protected void grdBookingDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnRoomTypeid = (HiddenField)e.Row.FindControl("hdnRoomTypeid");
                RadioButtonList rbnRooms = (RadioButtonList)e.Row.FindControl("rbnRooms");
                FillRoomDetails(hdnRoomTypeid, rbnRooms);
                //lgTots += Convert.ToDecimal(hdnAmount.Value);
                
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                //hdnTotalAmount.Value = lgTots.ToString();
            }
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            if (CommonHelper.Validate_Regex_Alphanumeric(txtRefNo, "Reference No.") == "PASS")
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
