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
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.ServiceModel;
using CommonService;
using PropertyManagement;
using proxyHotelBooking;


public partial class addHotelBooking : System.Web.UI.Page
{

    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    OfflineHotelBooking objHotel = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstroomBooking = new List<OfflineHotelBooking>();
    RoomDetails objRoomDetails = new RoomDetails();
    List<RoomDetails> lstroomdetail = new List<RoomDetails>();


    string strRetval = string.Empty;
    string message = string.Empty;
    static int rowIndex = -1;
    static int rowIndex1 = -1;
    private int pageSize = 10;
    private int pageIndex = 1;
    decimal lgTots = 0;
    string msg = string.Empty;
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        txtChkInDt.Attributes.Add("readonly", "readonly");
        txtChkOutDt.Attributes.Add("readonly", "readonly");

        if (!Page.IsPostBack)
        {
            FillHotel();
            FillIdentityType();
            thExtraPerson.Visible = false;
            tdExtraPerson.Visible = false;
            thNoOfExtraPerson.Visible = false;
            tdNoOfExtraPerson.Visible = false;
            ddlChildAge1.Visible = false;
            ddlChildAge2.Visible = false;
            divPaymentDetails.Visible = false;
            if (!string.IsNullOrEmpty(Request.QueryString["PId"]))
            {
                ddlHotelName.SelectedValue = Request.QueryString["PId"].ToString();
                ddlHotelName.Enabled = false;
                txtChkInDt.Text = Request.QueryString["CheckInDate"].ToString();
                txtChkOutDt.Text = Request.QueryString["CheckOutDate"].ToString();
                FillRoomType();
                ddlRoomType.SelectedValue = Request.QueryString["RId"].ToString();
                ddlRoomType_SelectedIndexChanged(sender, e);
                rbtnExtraPersonAllowed_SelectedIndexChanged(sender, e);
            }
            FillGSTINState();
            divGST.Visible = false;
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
    protected void FillRoomType()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "FR";
            objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            objHotelBooking.CheckinDate = txtChkInDt.Text;
            objHotelBooking.CheckOutDate = txtChkOutDt.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }


            ddlRoomType.DataSource = lstHotelBooking;
            ddlRoomType.DataValueField = "RoomType";
            ddlRoomType.DataTextField = "RoomTypeName";
            ddlRoomType.DataBind();
            ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));
            txtCheckinTime.Text = lstHotelBooking[0].CheckinTime;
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
    protected void FillGSTINState()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "FG";
           
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            ddlState.DataSource = lstHotelBooking;
            ddlState.DataValueField = "NationalityType";
            ddlState.DataTextField = "Nationality";
            ddlState.DataBind();
            ddlState.Items.Insert(0, new ListItem("--Select--", "0"));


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
    protected void GetGSTINS()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "FG";
            objHotelBooking.RoomType = Convert.ToInt32(ddlState.SelectedValue);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            if (ddlState.SelectedValue != "0")
            {
                txtReceivStateCode.Text = lstHotelBooking[0].vchGSTIN;
                txtGSTIN.Text = lstHotelBooking[0].vchGSTIN;
            }
            else
            {
                txtReceivStateCode.Text = string.Empty;
                hdnGSTIN.Value = string.Empty;
                txtGSTIN.Text = string.Empty;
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
    //protected void FillRoomDetails()
    //{
    //    objHotelBooking = new OfflineHotelBooking();
    //    lstHotelBooking = new List<OfflineHotelBooking>();
    //    try
    //    {

    //        objHotelBooking.Action = "RN";
    //        objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
    //        objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
    //        objHotelBooking.CheckinDate = txtChkInDt.Text;
    //        objHotelBooking.CheckOutDate = txtChkOutDt.Text;
    //        using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
    //        {
    //            lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
    //        }
    //        rbnRooms.DataSource = lstHotelBooking;
    //        rbnRooms.DataValueField = "RoomID";
    //        rbnRooms.DataTextField = "RoomNo";
    //        rbnRooms.DataBind();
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

    protected void FillExtraPersonDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "P";
            objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            objHotelBooking.CheckinDate = txtChkInDt.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            if (lstHotelBooking.Count > 0)
            {
                hdnPricePerDay.Value = lstHotelBooking[0].PricePerDay.ToString();
                hdnExtraPersonRate.Value = lstHotelBooking[0].ExtraPersonRate.ToString();
                imgUpload.Visible = true;
                imgUpload.ImageUrl = "~/Files/PropertyManagement/" + lstHotelBooking[0].RoomNo.ToString();
                if (lstHotelBooking[0].ExtraPerson == 1)
                {
                    thExtraPerson.Visible = true;
                    tdExtraPerson.Visible = true;
                }
                else
                {
                    thExtraPerson.Visible = false;
                    tdExtraPerson.Visible = false;
                    rbtnExtraPersonAllowed.SelectedValue = "0";
                }
                ddlAdult.Items.Clear();
                for (int i = 1; i <= lstHotelBooking[0].NoOfPerson; i++)
                {
                    ddlAdult.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
                ddlAdult.Items.Insert(0, new ListItem("--Select--", "0"));

                ddlNoOfExtraPerson.Items.Clear();
                for (int i = 1; i <= lstHotelBooking[0].ExtraPersonAllowed; i++)
                {
                    ddlNoOfExtraPerson.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
                ddlNoOfExtraPerson.Items.Insert(0, new ListItem("--Select--", "0"));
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
    protected void AddBookingDetails()
    {

        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            //if (grdBookingDetails.Rows.Count < 2)
            //{


            if (grdBookingDetails.Rows.Count > 0)
            {
                ConvertToList();
            }

            int roomcount = lstHotelBooking == null ? 0 : lstHotelBooking.Where(l => l.RoomType == Convert.ToInt32(ddlRoomType.SelectedValue)).Count();

            if (btnAddmore.Text == "Add More")
            {
                if (roomcount < Convert.ToInt32(hdnGridAvailableRooms.Value))
                {
                    AddBookingDetails1();
                    //}
                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(btnAddmore, this.GetType(), "Myalert", "alert('Only Two Rooms are allowed to Book.');", true);
                    //}
                }
                else
                {

                    msg = "Available room for " + hdnGridRoomType.Value + " is " + hdnGridAvailableRooms.Value + " which you have already added .You can not add more room ."; //"Available room for "+hdnGridRoomType.Value+ " is " + hdnGridAvailableRooms.Value + " which you have already Added.You can not add more room";"You can not add more " + hdnGridRoomType.Value + " . Available Room for " + hdnGridRoomType.Value + " is " + hdnGridAvailableRooms.Value + " which is already Added.";
                    ScriptManager.RegisterStartupScript(btnAddmore, this.GetType(), "Myalert", "alert('" + msg + "');", true);
                }
            }
            else 
            {
                AddBookingDetails1();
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

    protected void AddBookingDetails1()
    {
        objHotelBooking = new OfflineHotelBooking();
        objHotelBooking.RoomTypeName = ddlRoomType.SelectedItem.Text;
        objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
        objHotelBooking.NoOfAdult = Convert.ToInt32(ddlAdult.SelectedValue);
        objHotelBooking.NoOfChild = Convert.ToInt32(ddlChild.SelectedValue);
        objHotelBooking.PricePerDay = Convert.ToDecimal(hdnPricePerDay.Value);

        objHotelBooking.TotalCount = Convert.ToInt32(ddlNoOfExtraPerson.SelectedValue);
        if (ddlChild.SelectedValue == "0")
        {
            objHotelBooking.ChildAge1 = "0";
            objHotelBooking.ChildAge2 = "0";
        }
        else if (ddlChild.SelectedValue == "1")
        {
            objHotelBooking.ChildAge1 = ddlChildAge1.SelectedValue;
            objHotelBooking.ChildAge2 = "0";
        }
        else
        {
            objHotelBooking.ChildAge1 = ddlChildAge1.SelectedValue;
            objHotelBooking.ChildAge2 = ddlChildAge2.SelectedValue;
        }
        //objHotelBooking.RoomNo = rbnRooms.SelectedItem.Text;
        //objHotelBooking.RoomID = Convert.ToInt32(rbnRooms.SelectedValue);
        TimeSpan days = (Convert.ToDateTime(txtChkOutDt.Text) - Convert.ToDateTime(txtChkInDt.Text));
        objHotelBooking.NoOfDay = (days.Days == 0 ? 1 : days.Days);
        if (rbtnExtraPersonAllowed.SelectedValue == "1")
        {
            objHotelBooking.AllowedExtraPerson = "Yes";
            objHotelBooking.ExtraPersonAllowed = Convert.ToInt32(rbtnExtraPersonAllowed.SelectedValue);
            objHotelBooking.Amount = ((Convert.ToDecimal(hdnExtraPersonRate.Value) * Convert.ToDecimal(ddlNoOfExtraPerson.SelectedValue)) + Convert.ToDecimal(hdnPricePerDay.Value)) * (Convert.ToDecimal(days.TotalDays == 0 ? 1 : days.TotalDays));
            objHotelBooking.ExtraPersonRate = Convert.ToDecimal(hdnExtraPersonRate.Value);
        }
        else
        {
            objHotelBooking.AllowedExtraPerson = "No";
            objHotelBooking.ExtraPersonAllowed = 0;
            objHotelBooking.Amount = Convert.ToDecimal(hdnPricePerDay.Value) * Convert.ToDecimal(days.TotalDays == 0 ? 1 : days.TotalDays);
            objHotelBooking.ExtraPersonRate = 0;
        }


        if (btnAddmore.Text == "Add More")
        {
            lstHotelBooking.Add(objHotelBooking);
        }
        else
        {
            lstHotelBooking.RemoveAt(rowIndex);
            lstHotelBooking.Insert(rowIndex, objHotelBooking);
        }
        FillGridView(lstHotelBooking);
    }

    private List<OfflineHotelBooking> ConvertToList()
    {
        lstHotelBooking = new List<OfflineHotelBooking>();

        foreach (GridViewRow row in this.grdBookingDetails.Rows)
        {
            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.RoomTypeName = row.Cells[1].Text;
            objHotelBooking.PricePerDay = Convert.ToDecimal(row.Cells[2].Text);
            objHotelBooking.ExtraPersonRate = Convert.ToDecimal(row.Cells[3].Text);
            objHotelBooking.RoomType = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomTypeid")).Value);
            objHotelBooking.NoOfAdult = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnAdult")).Value);
            objHotelBooking.NoOfChild = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnchild")).Value);
            objHotelBooking.ChildAge1 = ((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnChildAge1")).Value;
            objHotelBooking.ChildAge2 = ((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnChildAge2")).Value;
            //objHotelBooking.RoomNo = row.Cells[4].Text;
            objHotelBooking.RoomID = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomID")).Value);
            objHotelBooking.SlNo = Convert.ToInt32(row.RowIndex);
            objHotelBooking.AllowedExtraPerson = row.Cells[6].Text;
            objHotelBooking.ExtraPersonAllowed = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnExtraPersonAllowed")).Value);
            objHotelBooking.Amount = Convert.ToDecimal(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnAmount")).Value);
            objHotelBooking.TotalCount = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnNoOfExtraPerson")).Value);
            lstHotelBooking.Add(objHotelBooking);
        }
        return lstHotelBooking;
    }
    private List<OfflineHotelBooking> RoomPriceConvertToList()
    {

        lstroomBooking = new List<OfflineHotelBooking>();

        foreach (GridViewRow row in this.grdBookingDetails.Rows)
        {

            objHotel = new OfflineHotelBooking();
            objHotel.PricePerDay = Convert.ToDecimal(row.Cells[2].Text);
            objHotel.ExtraPersonRate = Convert.ToDecimal(row.Cells[3].Text) * Convert.ToInt32(row.Cells[7].Text);
            // objHotel.Amount = objHotel.PricePerDay + objHotel.ExtraPersonRate;
            objHotel.Amount = Convert.ToDecimal(row.Cells[2].Text) + (Convert.ToDecimal(row.Cells[3].Text) * Convert.ToInt32(row.Cells[7].Text));
            objHotel.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            TimeSpan days = (Convert.ToDateTime(txtChkOutDt.Text) - Convert.ToDateTime(txtChkInDt.Text));
            objHotel.NoOfDay = (days.Days == 0 ? 1 : days.Days);
            lstroomBooking.Add(objHotel);
        }
        return lstroomBooking;
    }
    private string ConvertToRoomDetailsToXML()
    {

        lstroomdetail = new List<RoomDetails>();

        foreach (GridViewRow row in this.grdBookingDetails.Rows)
        {

            objRoomDetails = new RoomDetails();

            // objRoomDetails.RoomTypeId = Convert.ToInt32(ddlHotelName.SelectedValue);
            objRoomDetails.RoomTypeId = Convert.ToInt32(((HiddenField)row.FindControl("hdnRoomTypeid")).Value);

            lstroomdetail.Add(objRoomDetails);
        }
        return lstroomdetail.SerializeToXMLString();
    }
    private void FillGridView(List<OfflineHotelBooking> listRoomDetails)
    {
        ClearItem();
        ViewState["CurrentList"] = listRoomDetails;
        grdBookingDetails.DataSource = listRoomDetails;
        grdBookingDetails.DataBind();
        if (grdBookingDetails.Rows.Count > 0)
        {
            divPaymentDetails.Visible = true;
        }
        else
        {
            divPaymentDetails.Visible = false;
        }

    }
    protected void ClearItem()
    {
        ddlRoomType.SelectedValue = "0";
        ddlAdult.SelectedValue = "0";
        ddlChild.SelectedValue = "0";
        ddlChildAge1.Visible = false;
        ddlChildAge2.Visible = false;
        //rbnRooms.DataSource = null;
        //rbnRooms.DataBind();
        thExtraPerson.Visible = false;
        tdExtraPerson.Visible = false;
        btnAddmore.Text = "Add More";
        hdnTotalAmount.Value = "0";
        ddlNoOfExtraPerson.SelectedValue = "0";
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

                ScriptManager.RegisterStartupScript(btnSubmit1, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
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

    protected void AddOfflineHotelBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        objHotelBooking = new OfflineHotelBooking();
        try
        {
            proxyHotelBooking.ManageProperty objProperty = new proxyHotelBooking.ManageProperty();
            List<proxyHotelBooking.ManageProperty> lstProperty = new List<proxyHotelBooking.ManageProperty>();

            objProperty.Action = "RMA";
            objProperty.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            objProperty.XML = ConvertToRoomDetailsToXML();
            using (HotelBooking_BLLClient proxy = new HotelBooking_BLLClient())
            {
                lstProperty = proxy.CheckAvailability(objProperty);
            }

            if (lstProperty.ToArray().Length > 0)
            {
                //if (lstProperty[0].TotalRooms == 0)
                //{
                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Confirm", " alert('Due to unavailable of hotel rooms you can not proceed further . ');", true);
                //    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Confirm", " alert('Due to unavailable of hotel rooms you can not proceed further . ');window.location='" + ConfigurationManager.AppSettings["WebportalHotelBooking"] + "';", true);

                //}
                //else
                //{
                //It Will Be Modified when needed a/c to condition (Suggested By Abhishek on dated 17 July 2019)
                    if ((strRetval = ValidateAll()) == "1")
                    {


                        objHotelBooking.Action = "A";
                        objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
                        objHotelBooking.CustomerName = txtCustomerNm.Text;
                        objHotelBooking.MobileNo = txtMobNo.Text;
                        objHotelBooking.Address = txtAddress.Text;
                        objHotelBooking.EmailID = txtEmailId.Text;
                        objHotelBooking.IdentityTypeID = Convert.ToInt32(ddlIdentityType.SelectedValue);
                        if (ddlIdentityType.SelectedValue == "8")
                        {
                            objHotelBooking.IdentityTypeName = txtOtherIdentityType.Text;
                        }
                        else
                        {
                            objHotelBooking.IdentityTypeName = ddlIdentityType.SelectedItem.Text;
                        }
                        objHotelBooking.IdentityNo = txtIdentiFicationNo.Text;

                        using (CommonBLClient proxy = new CommonBLClient())
                        {
                            MaxID = proxy.GetMaxUploadId("A").ToString();
                        }
                        //if (FluIdentityUpld.HasFile)
                        //{
                        //    string a = FluIdentityUpld.PostedFile.FileName;
                        //    var FileExtension = System.IO.Path.GetExtension(FluIdentityUpld.PostedFile.FileName);

                        //    string NewFileName = MaxID + Convert.ToString(FileExtension);
                        //    ViewState["PicName"] = NewFileName;
                        //    objHotelBooking.IdentityFile = NewFileName;
                        //}
                        //else
                        //{
                        //    objHotelBooking.IdentityFile = "";
                        //}

                        objHotelBooking.NationalityType = Convert.ToInt32(ddlNationality.SelectedValue);
                        objHotelBooking.CheckinDate = txtChkInDt.Text;
                        objHotelBooking.CheckinTime = txtCheckinTime.Text;
                        objHotelBooking.CheckOutDate = txtChkOutDt.Text;
                        objHotelBooking.TotalAmount = Convert.ToDecimal(hdnTotalAmount.Value);
                        objHotelBooking.ExtraPersonRate = Convert.ToDecimal(hdnSubTotalAmount.Value);
                        objHotelBooking.XMLHotelBookingDetails = ViewState["CurrentList"] == null ? "" : CommonHelper.SerializeToXMLString(ViewState["CurrentList"]);
                        objHotelBooking.XMLExtraPersonDetails = ViewState["CurrentList1"] == null ? "" : CommonHelper.SerializeToXMLString(ViewState["CurrentList1"]);
                        objHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objHotelBooking.vchReceiverName = txtReceiverName.Text;
                        objHotelBooking.vchRecevierAddress = txtReceAddress.Text;
                        objHotelBooking.vchGSTIN = txtGSTIN.Text;
                        //objHotelBooking.vchState = ddlState.SelectedItem.Text ;
                        //objHotelBooking.intStateCode = txtReceivStateCode.Text==""?0: Convert.ToInt32(txtReceivStateCode.Text);
                        objHotelBooking.vchStateCode = txtReceivStateCode.Text;
                        objHotelBooking.intStateID = Convert.ToInt32(ddlState.SelectedValue);
                        using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                        {
                             RetValue = proxy.AddOfflineHotelDetails(objHotelBooking);
                        }
                        string[] rtnVal = new string[2];
                        rtnVal = RetValue.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                        if (rtnVal[0] == "1")
                        {
                            try
                            {
                                FluIdentityUpld.SaveAs(Server.MapPath("~/Files/HotelManagement/" + ViewState["PicName"].ToString()));
                            }
                            catch { }

                        }
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='BookingHotelDetails.aspx?RefNo=" + rtnVal[1].ToString() + "&Amount=" + hdnTotalAmount.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='MakePayment.aspx?RefNo=" + rtnVal[1].ToString() + "&Amount=" + hdnTotalAmount.Value + "&BookingId=" + rtnVal[2].ToString() + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);

                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');$('#pageModal').modal('show');", true);

                        //window.location='CheckAvailability.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';
                    }
                    else
                    {
                        strRetval = ValidateAll();
                        ScriptManager.RegisterStartupScript(btnSubmit1, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                    }
                //}
            }
        }

        catch (FaultException ex)
        {
            objHotelBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        //  catch { objProperty = null; strRetval = null; }
        finally { objHotelBooking = null; }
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
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtCustomerNm, "Customer Name ", 150);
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
            //strRetval = CommonHelper.ValidateEmailTextBox(txtEmailId, "Email Id ", 200);
            //if (strRetval != "PASS")
            //{z
            //    return strRetval;
            //}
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
            if (txtReceiverName.Text != string.Empty)
            {
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtReceiverName, "Name ", 150);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtReceAddress, "Address ", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtReceivStateCode, "State Code ", 10);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtGSTIN, "GSTIN ", 20);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                //strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtRecevState, "State ", 50);
                //if (strRetval != "PASS")
                //{
                //    return strRetval;
                //}
                if (txtGSTIN.Text.Substring(0, 2) != txtReceivStateCode.Text)
                {
                    txtGSTIN.Focus();
                    return " Invalid GSTIN No. !";
                }

            }



            return "1";
        }
        catch { return ddlHotelName.ClientID + ";Sorry ! You can not Book Hotel !"; }
    }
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
            strRetval = CommonHelper.ValidateTextbox_NonMandatory_Alphabets(txtRelation, "Relation ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }



            return "1";
        }
        catch { return ddlHotelName.ClientID + ";Sorry ! You can not Book Hotel !"; }
    }

    protected void GetTaxAmount()
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {


            //objHotelBooking.ExtraPersonRate = Convert.ToDecimal(hdnTotalAmount.Value == "" ? "0.00" : hdnTotalAmount.Value);

            //string[] splitStr = objHotelBooking.ExtraPersonRate.ToString().Split('.');
            //if (Convert.ToInt32(splitStr[1]) < 50)
            //{

            //    objHotelBooking.Amount = objHotelBooking.ExtraPersonRate - Convert.ToDecimal("." + splitStr[1]);
            //}
            //else
            //{

            //    objHotelBooking.Amount = objHotelBooking.ExtraPersonRate + Convert.ToDecimal("." + (100 - Convert.ToInt32(splitStr[1])).ToString());
            //}

            //hdnTotalAmount.Value = objHotelBooking.Amount.ToString();//it uncomment by bipin 14/11/21
            //hdnSubTotalAmount.Value = objHotelBooking.ExtraPersonRate.ToString();
            objHotelBooking.Action = "RT";
            objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            objHotelBooking.Amount = Convert.ToDecimal(hdnTotalAmount.Value == "" ? "0.00" : hdnTotalAmount.Value);
            lstHotelBooking = RoomPriceConvertToList();
            objHotelBooking.XMLHotelBookingDetails = lstHotelBooking == null ? "" : CommonHelper.SerializeToXMLString(lstHotelBooking);

            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            //ViewState["PaymentDetails"] = lstHotelBooking;
            Session["PaymentDetails"] = lstHotelBooking;
            hdnSubTotalAmount.Value = lstHotelBooking.Where(l => l.SlNo == 2).Select(l => l.TaxAmount).FirstOrDefault().ToString();
            grdPaymentDetails.DataSource = lstHotelBooking;
            grdPaymentDetails.DataBind();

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


        PropertyManagement.ManageProperty objProperty = new PropertyManagement.ManageProperty();
        List<PropertyManagement.ManageProperty> lstProperty = new List<PropertyManagement.ManageProperty>();
        try
        {
            objProperty.Action = "CA";
            objProperty.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            objProperty.FromDate = txtChkInDt.Text;
            objProperty.ToDate = txtChkOutDt.Text;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstProperty = proxy.ViewPropertyManage(objProperty);
            }

            hdnGridAvailableRooms.Value = lstProperty.Where(r => r.RoomConfigID == Convert.ToInt32(ddlRoomType.SelectedValue)).Select(r => r.AvailableRooms).FirstOrDefault().ToString();
            hdnGridRoomType.Value = ddlRoomType.SelectedItem.Text;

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

        FillExtraPersonDetails();
    }

    protected void ddlChild_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlChild.SelectedValue == "0")
        {
            ddlChildAge1.Visible = false;
            ddlChildAge2.Visible = false;
        }
        else if (ddlChild.SelectedValue == "1")
        {
            ddlChildAge1.Visible = true;
            ddlChildAge2.Visible = false;
        }
        else
        {
            ddlChildAge1.Visible = true;
            ddlChildAge2.Visible = true;
        }
    }

    protected void btnCheckAvialability_Click(object sender, EventArgs e)
    {
        FillRoomType();
    }

    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "P";
            objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            objHotelBooking.CheckinDate = txtChkInDt.Text;
            objHotelBooking.CheckOutDate = txtChkOutDt.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            if (lstHotelBooking.Count > 0)
            {
                if (hdnPricePerDay.Value == lstHotelBooking[0].PricePerDay.ToString() && hdnExtraPersonRate.Value == lstHotelBooking[0].ExtraPersonRate.ToString())
                {
                    AddBookingDetails();

                    GetTaxAmount();
                    RateBreakUp();
                }

                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Some Error Occured .You can not proceed further . Go back and Try booking again .');", true);
                }
            }

            else
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Some Error Occured .You can not proceed further .Go back and Try booking again .');", true);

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

    /// <summary>
    /// --------------------------------Rate Break Up -------------------------------------
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

    private void RateBreakUp()
    {
        objHotel = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        lstroomBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotel.Action = "R";
            objHotel.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            objHotel.CheckinDate = txtChkInDt.Text;
            objHotel.CheckOutDate = txtChkOutDt.Text;
            lstroomBooking = ConvertToList();
            objHotel.XMLHotelBookingDetails = lstroomBooking == null ? "" : lstroomBooking.SerializeToXMLString();

            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetRateBreakUp(objHotel);
            }

            GrdRateBreakUp.DataSource = lstHotelBooking;
            GrdRateBreakUp.DataBind();

            if (GrdRateBreakUp.Rows.Count > 0)
            {
                List<OfflineHotelBooking> result = lstHotelBooking.GroupBy(l => l.Relation).Select(cl => new OfflineHotelBooking { Relation = cl.First().Relation, TotalAmount = cl.Sum(c => c.TotalAmount), }).ToList();
                string TotalTax = string.Empty;
                foreach (OfflineHotelBooking item in result)
                {
                    TotalTax = item.Relation + "-" + item.TotalAmount + "</br>" + TotalTax;
                }
                Label lblTTotalAmount = (Label)GrdRateBreakUp.FooterRow.FindControl("lblTTotalAmount");

                lblTTotalAmount.Text = TotalTax;
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "msg", "<script>alert('" + ex.Message + "');</script>", false);
        }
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
        FillGridView(objList);
        GetTaxAmount();
        RateBreakUp();
    }

    protected void grdBookingDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        rowIndex = e.RowIndex;
        FillRoomType();
        ddlRoomType.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnRoomTypeid")).Value;
        ddlRoomType_SelectedIndexChanged(sender, e);
        ddlAdult.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnAdult")).Value;
        ddlChild.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnchild")).Value;
        ddlChild_SelectedIndexChanged(sender, e);
        ddlChildAge1.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnChildAge1")).Value;
        ddlChildAge2.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnChildAge2")).Value;
        //rbnRooms.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnRoomID")).Value;
        rbtnExtraPersonAllowed.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnExtraPersonAllowed")).Value;
        ddlNoOfExtraPerson.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnNoOfExtraPerson")).Value;
        btnAddmore.Text = "Update";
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

    protected void btnSubmit1_Click(object sender, EventArgs e)
    {
        AddOfflineHotelBooking();
    }

    protected void grdBookingDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnAmount = (HiddenField)e.Row.FindControl("hdnAmount");
            lgTots += Convert.ToDecimal(hdnAmount.Value);

        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            hdnTotalAmount.Value = lgTots.ToString();
        }
    }

    protected void ddlIdentityType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlIdentityType.SelectedValue == "8")
        {
            txtOtherIdentityType.Visible = true;
        }
        else
        {
            txtOtherIdentityType.Visible = false;
        }
    }
    protected void rbtnExtraPersonAllowed_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtnExtraPersonAllowed.SelectedValue == "0")
        {
            thNoOfExtraPerson.Visible = false;
            tdNoOfExtraPerson.Visible = false;
            ddlNoOfExtraPerson.SelectedValue = "0";
        }
        else
        {
            thNoOfExtraPerson.Visible = true;
            tdNoOfExtraPerson.Visible = true;
        }
    }

    protected void btnRateBreakUp_Click(object sender, EventArgs e)
    {

    }
    protected void GrdRateBreakUp_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label slNo = (Label)e.Row.FindControl("lblRoomId");
            e.Row.Cells[0].Text = (Convert.ToInt32(slNo.Text) + 1).ToString();

        }

    }
    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetGSTINS();
    }
    protected void chkGST_CheckedChanged(object sender, EventArgs e)
    {
        if (chkGST.Checked)
        {
            divGST.Visible = true;
            txtReceiverName.Text = "";
            txtReceAddress.Text = "";
            ddlState.SelectedValue = "0";
            txtReceivStateCode.Text = "";
            txtGSTIN.Text = "";
        }
        else
        {
            divGST.Visible = false;
        }
    }
}
