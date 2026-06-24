using HotelManagement;
using PropertyManagement;
using proxyHotelBooking;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.ServiceModel;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UpdateHotelBooking : System.Web.UI.Page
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
        txtNewCheckOutDate.Attributes.Add("readonly", "readonly");
        if (!Page.IsPostBack)
        {
            thExtraPerson.Visible = false;
            tdExtraPerson.Visible = false;
            thNoOfExtraPerson.Visible = false;
            tdNoOfExtraPerson.Visible = false;
            ddlChildAge1.Visible = false;
            ddlChildAge2.Visible = false;
            divPaymentDetails.Visible = false;
            divExtraPersonInformation.Visible = false;
            if (!string.IsNullOrEmpty(Request.QueryString["PId"]))
            {
                FillRoomType();
                chkGST.Checked = false;
                chkGST_CheckedChanged(sender, e);
                divGST.Visible = false;
                //ddlRoomType.SelectedValue = Request.QueryString["RId"].ToString();
                //ddlRoomType_SelectedIndexChanged(sender, e);
                //rbtnExtraPersonAllowed_SelectedIndexChanged(sender, e);
            }
        }
    }
    #endregion

    #region Member Function
    protected void FillRoomType()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "FR";
            objHotelBooking.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objHotelBooking.CheckinDate = hfCheckOutDate.Value;
            objHotelBooking.CheckOutDate = txtOldCheckOutDate.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            ddlRoomType.DataSource = lstHotelBooking;
            ddlRoomType.DataValueField = "RoomType";
            ddlRoomType.DataTextField = "RoomTypeName";
            ddlRoomType.DataBind();
            ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));
            //txtCheckinTime.Text = lstHotelBooking[0].CheckinTime;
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
        //try
        //{
        //    ////BookingRequest loBookingRequest = new BookingRequest
        //    ////{
        //    ////    Action = "FR",
        //    ////    PropertyID = Convert.ToInt32(hfPropertyID.Value),
        //    ////    CheckinDate = txtChkIn.Text,
        //    ////    CheckOutDate = txtChkOut.Text
        //    ////};
        //    ////List<BookingResp> loBookingResp = new List<BookingResp>();
        //    ////loBookingResp = GetOfflineHotelBooking(loBookingRequest);

        //    //ddlRoomType.DataSource = loBookingResp;
        //    //ddlRoomType.DataValueField = "RoomType";
        //    //ddlRoomType.DataTextField = "RoomTypeName";
        //    //ddlRoomType.DataBind();
        //    //ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));
        //    //txtCheckinTime.Text = IsValidTimeFormat(loBookingResp[0].CheckinTime);
        //}
        //catch (Exception ex)
        //{
        //}
    }
    protected void FillExtraPersonDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "P";
            objHotelBooking.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            objHotelBooking.CheckinDate = txtOldCheckOutDate.Text;
            objHotelBooking.CheckOutDate = txtNewCheckOutDate.Text;
            objHotelBooking.BookingRefNo = txtBookingRefNo.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            if (lstHotelBooking.Count > 0)
            {
                ddlNoOfExtraPerson.Items.Clear();
                if (lstHotelBooking[0].NoOfPerson > 0)
                {
                    hdnPricePerDay.Value = lstHotelBooking[0].PricePerDay.ToString();
                    hdnExtraPersonRate.Value = lstHotelBooking[0].ExtraPersonRate.ToString();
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


                    for (int i = 1; i <= lstHotelBooking[0].ExtraPersonAllowed; i++)
                    {
                        ddlNoOfExtraPerson.Items.Add(new ListItem(i.ToString(), i.ToString()));
                    }
                    ddlNoOfExtraPerson.Items.Insert(0, new ListItem("--Select--", "0"));
                    tdNoOfExtraPerson.Visible = true;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnAddmore, this.GetType(), "", "alert('already taken extra person');", true);
                    tdNoOfExtraPerson.Visible = false;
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
        try
        {
            //BookingRequest loBookingRequest = new BookingRequest
            //{
            //    Action = "P",
            //    PropertyID = Convert.ToInt32(hfPropertyID.Value),
            //    RoomType = Convert.ToInt32(ddlRoomType.SelectedValue),
            //    CheckinDate =txtChkIn.Text
            //};
            //var loBookingResp = GetOfflineHotelBooking(loBookingRequest);
            //if (loBookingResp != null && loBookingResp.Count > 0)
            //{
            //    hdnPricePerDay.Value = loBookingResp[0].PricePerDay.ToString();
            //    hdnExtraPersonRate.Value = loBookingResp[0].ExtraPersonRate.ToString();
            //    if (loBookingResp[0].ExtraPerson == 1)
            //    {
            //        thExtraPerson.Visible = true;
            //        tdExtraPerson.Visible = true;
            //    }
            //    else
            //    {
            //        thExtraPerson.Visible = false;
            //        tdExtraPerson.Visible = false;
            //        rbtnExtraPersonAllowed.SelectedValue = "0";
            //    }
            //    ddlAdult.Items.Clear();
            //    for (int i = 1; i <= loBookingResp[0].NoOfPerson; i++)
            //    {
            //        ddlAdult.Items.Add(new ListItem(i.ToString(), i.ToString()));
            //    }
            //    ddlAdult.Items.Insert(0, new ListItem("--Select--", "0"));

            //    ddlNoOfExtraPerson.Items.Clear();
            //    for (int i = 1; i <= loBookingResp[0].ExtraPersonAllowed; i++)
            //    {
            //        ddlNoOfExtraPerson.Items.Add(new ListItem(i.ToString(), i.ToString()));
            //    }
            //    ddlNoOfExtraPerson.Items.Insert(0, new ListItem("--Select--", "0"));
            //}

        }
        catch (Exception ex)
        {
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
        TimeSpan days = (Convert.ToDateTime(txtNewCheckOutDate.Text) - Convert.ToDateTime(txtOldCheckOutDate.Text));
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
            objHotel.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            TimeSpan days = (Convert.ToDateTime(txtNewCheckOutDate.Text) - Convert.ToDateTime(txtOldCheckOutDate.Text));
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

            // objRoomDetails.RoomTypeId = Convert.ToInt32(hfPropertyID.Value);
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
            objProperty.PropertyID = Convert.ToInt32(hfPropertyID.Value);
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
                //if ((strRetval = ValidateAll()) == "1")
                //{


                objHotelBooking.Action = "A";
                objHotelBooking.PropertyID = Convert.ToInt32(hfPropertyID.Value);
                objHotelBooking.CheckinDate = txtOldCheckOutDate.Text;
                objHotelBooking.CheckinTime = hfCheckinTime.Value;
                objHotelBooking.CheckOutDate = txtNewCheckOutDate.Text;
                objHotelBooking.CustomerName = txtCustomerNm.Text;
                objHotelBooking.MobileNo = txtMobNo.Text;
                objHotelBooking.Address = txtAddress.Text;
                objHotelBooking.EmailID = txtEmailId.Text;
                objHotelBooking.BookingRefNo = txtBookingRefNo.Text;
                objHotelBooking.TotalAmount = Convert.ToDecimal(hdnTotalAmount.Value);
                objHotelBooking.ExtraPersonRate = Convert.ToDecimal(hdnSubTotalAmount.Value);
                objHotelBooking.XMLHotelBookingDetails = ViewState["CurrentList"] == null ? "" : CommonHelper.SerializeToXMLString(ViewState["CurrentList"]);
                objHotelBooking.XMLExtraPersonDetails = ViewState["CurrentList1"] == null ? "" : CommonHelper.SerializeToXMLString(ViewState["CurrentList1"]);
                objHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objHotelBooking.vchReceiverName = txtReceiverName.Text;
                objHotelBooking.vchRecevierAddress = txtReceAddress.Text;
                objHotelBooking.vchGSTIN = txtGSTIN.Text;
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
                        //  FluIdentityUpld.SaveAs(Server.MapPath("~/Files/HotelManagement/" + ViewState["PicName"].ToString()));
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
                //strRetval = ValidateAll();
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            }
            //}
            //}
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
                // txtIdentiFicationNo.Focus();
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_NonMandatory_Alphabets(txtRelation, "Relation ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }



            return "1";
        }
        catch
        {
            return "";// ddlHotelName.ClientID + ";Sorry ! You can not Book Hotel !";
        }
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
            //hdnTotalAmount.Value = objHotelBooking.Amount.ToString();
            //hdnSubTotalAmount.Value = objHotelBooking.ExtraPersonRate.ToString();
            objHotelBooking.Action = "RT";
            objHotelBooking.PropertyID = Convert.ToInt32(hfPropertyID.Value);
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
            objProperty.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objProperty.FromDate = txtOldCheckOutDate.Text;
            objProperty.ToDate = txtNewCheckOutDate.Text;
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
        try
        {
            if (String.IsNullOrEmpty(txtNewCheckOutDate.Text))
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(New check out date cannot be empty');", true);
                return;
            }
            else if (txtOldCheckOutDate.Text == txtNewCheckOutDate.Text)
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('" + txtOldCheckOutDate.Text + " Check out date cannot be the same of previous check out date');", true);
                return;
            }
            grdCheckAvailability.DataSource = null;
            grdCheckAvailability.DataBind();
            viewCheckAvailability.Visible = false;
            divAddRoomDetails.Visible = false;
            ddlRoomType.Items.Clear();

            PropertyManagement.ManageProperty objProperty = new PropertyManagement.ManageProperty();
            List<PropertyManagement.ManageProperty> lstProperty = new List<PropertyManagement.ManageProperty>();
            objProperty.Action = "CA";
            objProperty.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objProperty.FromDate = txtOldCheckOutDate.Text;
            objProperty.ToDate = txtNewCheckOutDate.Text;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstProperty = proxy.ViewPropertyManage(objProperty);
            }
            if (lstProperty != null && lstProperty.Count > 0)
            {
                grdCheckAvailability.DataSource = lstProperty;
                grdCheckAvailability.DataBind();
                divAddRoomDetails.Visible = viewCheckAvailability.Visible = true;
                ClickFunction.Visible = true;
                BindRoomTypes();
            }

            //if (loResult != null && loResult.Count > 0)
            //{
            //    grdCheckAvailability.DataSource = loResult;
            //    grdCheckAvailability.DataBind();
            //    divAddRoomDetails.Visible = viewCheckAvailability.Visible= true;
            //    BindRoomTypes();
            //}

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        //FillRoomType();
    }
    private void AddRoomDetails()
    {


        //ViewPropertyManageReq loViewPropertyManageReq = new ViewPropertyManageReq
        //{
        //    Action = "CA",
        //    PropertyID = Convert.ToInt32(hfPropertyID.Value),
        //    FromDate = hfCheckOutDate.Value,
        //    ToDate = txtChkOut.Text
        //};
        //var loResult = ViewPropertyManage(loViewPropertyManageReq);

    }
    protected void BindRoomTypes()
    {
        try
        {
            //BookingRequest loBookingRequest = new BookingRequest
            //{
            //    Action = "FR",
            //    PropertyID = Convert.ToInt32(hfPropertyID.Value),
            //    CheckinDate = hfCheckOutDate.Value,
            //    CheckOutDate = txtChkOut.Text
            //};
            //var loResult = GetOfflineHotelBooking(loBookingRequest);
            objHotelBooking.Action = "FR";
            objHotelBooking.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objHotelBooking.CheckinDate = txtOldCheckOutDate.Text;
            objHotelBooking.CheckOutDate = txtNewCheckOutDate.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            foreach (var loItem in lstHotelBooking)
            {
                ddlRoomType.Items.Add(new ListItem(loItem.RoomTypeName.ToString(), loItem.RoomType.ToString()));
            }
            ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlRoomType.Enabled = true;
            //if (chkExtraPerson.Checked)
            //{
            //    ddlRoomType.Items.FindByValue(hfRoomType.Value).Selected = true;
            //    ddlRoomType.Enabled = false;
            //}
            //loResult.Where(x=>x.RoomType)
            //ddlRoomType.DataSource = loResult;
            //ddlRoomType.DataValueField = "RoomType";
            //ddlRoomType.DataTextField = "RoomTypeName";
            //ddlRoomType.DataBind();

        }
        catch (Exception ex)
        {
           // CommonHelper.ErrorLogs(ex);
        }
    }
    protected void grdCheckAvailability_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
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
    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "P";
            objHotelBooking.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            objHotelBooking.CheckinDate = txtOldCheckOutDate.Text;
            objHotelBooking.CheckOutDate = txtNewCheckOutDate.Text;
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
                    if (grdBookingDetails.Rows.Count > 0)
                    {
                        divExtraPersonInformation.Visible = true;
                    }
                    else
                    {
                        divExtraPersonInformation.Visible = false;
                    }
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
            objHotel.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objHotel.CheckinDate = hfCheckOutDate.Value;
            objHotel.CheckOutDate = txtOldCheckOutDate.Text;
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
        //try
        //{
        //    BookingRequest loBookingRequest = new BookingRequest
        //    {
        //        Action = "R",
        //       // PropertyID = Convert.ToInt32(hfPropertyID.Value),
        //       // RoomType = Convert.ToInt32(ddlState.SelectedValue),
        //        CheckinDate = txtChkIn.Text,
        //        CheckOutDate = txtChkOut.Text,
        //        XMLHotelBookingDetails = lstroomBooking == null ? "" : lstroomBooking.SerializeToXMLString()
        //    };
        //    var loBookingResp = GetOfflineHotelBooking(loBookingRequest);

        //    GrdRateBreakUp.DataSource = loBookingResp;
        //    GrdRateBreakUp.DataBind();

        //    if (GrdRateBreakUp.Rows.Count > 0)
        //    {
        //        List<OfflineHotelBooking> result = loBookingResp.GroupBy(l => l.Relation).Select(cl => new OfflineHotelBooking { Relation = cl.First().Relation, TotalAmount = cl.Sum(c => c.TotalAmount), }).ToList();
        //        string TotalTax = string.Empty;
        //        foreach (OfflineHotelBooking item in result)
        //        {
        //            TotalTax = item.Relation + "-" + item.TotalAmount + "</br>" + TotalTax;
        //        }
        //        Label lblTTotalAmount = (Label)GrdRateBreakUp.FooterRow.FindControl("lblTTotalAmount");

        //        lblTTotalAmount.Text = TotalTax;
        //    }

        //}
        //catch (Exception ex)
        //{
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "msg", "<script>alert('" + ex.Message + "');</script>", false);
        //}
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

    protected void btnSubmit_Click(object sender, EventArgs e)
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
        //if (ddlIdentityType.SelectedValue == "8")
        //{
        //    txtOtherIdentityType.Visible = true;
        //}
        //else
        //{
        //    txtOtherIdentityType.Visible = false;
        //}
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
    //public List<MISHotelBookingMaster> GetOfflineHotelBooking(BookingRequest foBookingRequest)
    //{
    //    List<MISHotelBookingMaster> loBookingResp = null;
    //    try
    //    {
    //        HttpResponseMessage loHttpResponseMessage = moClient.PostAsync("GetOfflineHotelBooking", new StringContent(
    //            new JavaScriptSerializer().Serialize(foBookingRequest), Encoding.UTF8, "application/json")).Result;
    //        if (loHttpResponseMessage.IsSuccessStatusCode)
    //        {
    //            loBookingResp = new List<MISHotelBookingMaster>();
    //            loBookingResp = JsonConvert.DeserializeObject<List<MISHotelBookingMaster>>(loHttpResponseMessage.Content.ReadAsStringAsync().Result);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        UIPage lo = new UIPage();
    //        lo.ErrorLogs(ex);
    //    }
    //    return loBookingResp;
    //}
    //[WebMethod]
    //public static List<CommonResponse.OutputParamResp> SaveOfflineHotelBookings(OfflineHotelBookingReq foOfflineHotelBookingReq)
    //{
    //    // string[] loOutpput;
    //    List<CommonResponse.OutputParamResp> loOutputParamResp = null;
    //    HttpResponseMessage loHttpResponseMessage = moClient.PostAsync("SaveOfflineHotelBookings", new StringContent(
    //        new JavaScriptSerializer().Serialize(foOfflineHotelBookingReq), Encoding.UTF8, "application/json")).Result;
    //    if (loHttpResponseMessage.IsSuccessStatusCode)
    //    {
    //        loOutputParamResp = new List<CommonResponse.OutputParamResp>();
    //        loOutputParamResp = JsonConvert.DeserializeObject<List<CommonResponse.OutputParamResp>>(loHttpResponseMessage.Content.ReadAsStringAsync().Result);
    //    }
    //    return loOutputParamResp;
    //}

    //[WebMethod]
    //public static List<ManagePropertyResp> ViewRoomAvailability(ViewPropertyManageReq foViewPropertyManageReq)
    //{
    //    List<ManagePropertyResp> loManagePropertyResp = null;
    //    HttpResponseMessage loHttpResponseMessage = moClient.PostAsync("ViewRoomAvailability", new StringContent(
    //        new JavaScriptSerializer().Serialize(foViewPropertyManageReq), Encoding.UTF8, "application/json")).Result;
    //    if (loHttpResponseMessage.IsSuccessStatusCode)
    //    {
    //        loManagePropertyResp = new List<ManagePropertyResp>();
    //        loManagePropertyResp = JsonConvert.DeserializeObject<List<ManagePropertyResp>>(loHttpResponseMessage.Content.ReadAsStringAsync().Result);
    //    }
    //    return loManagePropertyResp;
    //}
    //public  List<ManagePropertyResp> ViewPropertyManage(ViewPropertyManageReq foViewPropertyManageReq)
    //{
    //    List<ManagePropertyResp> loManagePropertyResp = null;
    //    HttpResponseMessage loHttpResponseMessage = moClient.PostAsync("ViewPropertyManage", new StringContent(
    //        new JavaScriptSerializer().Serialize(foViewPropertyManageReq), Encoding.UTF8, "application/json")).Result;
    //    if (loHttpResponseMessage.IsSuccessStatusCode)
    //    {
    //        loManagePropertyResp = new List<ManagePropertyResp>();
    //        loManagePropertyResp = JsonConvert.DeserializeObject<List<ManagePropertyResp>>(loHttpResponseMessage.Content.ReadAsStringAsync().Result);
    //    }
    //    return loManagePropertyResp;
    //}
    //[WebMethod]
    //public static string GetMaxUploadId(CommonReq foCommonReq)
    //{
    //    string lsResult = string.Empty;
    //    HttpResponseMessage loHttpResponseMessage = moClient.PostAsync("GetMaxUploadId", new StringContent(
    //        new JavaScriptSerializer().Serialize(foCommonReq), Encoding.UTF8, "application/json")).Result;
    //    if (loHttpResponseMessage.IsSuccessStatusCode)
    //    {
    //        lsResult = Convert.ToString(loHttpResponseMessage.Content.ReadAsStringAsync().Result);
    //    }
    //    return lsResult;
    //}

    protected void btnShow_Click(object sender, EventArgs e)
    {
        SqlConnection loSqlConnection = null;
        if (!String.IsNullOrEmpty(txtBookingRefNo.Text.Trim()))
        {
            try
            {
                using (loSqlConnection = new SqlConnection())
                {
                    loSqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
                    using (SqlCommand loSqlCommand = new SqlCommand())
                    {
                        loSqlCommand.CommandType = System.Data.CommandType.Text;
                        loSqlCommand.Connection = loSqlConnection;
                        loSqlCommand.CommandText = "select COUNT(*) from Invoice where stBookingRefNo='" + txtBookingRefNo.Text.Trim() + "'";
                        loSqlConnection.Open();
                        if (Convert.ToInt16(loSqlCommand.ExecuteScalar()) > 0)
                        {
                            loSqlConnection.Close();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Sorry you cannot extend booking of this customer which has already check out from the hotel');", true);
                            return;

                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            
            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.Action = "HPD";
            objHotelBooking.BookingRefNo = txtBookingRefNo.Text.Trim();
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            if (lstHotelBooking != null && lstHotelBooking.Count > 0)
            {
                var r = lstHotelBooking[0];
                txtCustomerNm.Text = r.CustomerName;
                txtMobNo.Text = r.MobileNo;
                txtAddress.Text = r.Address;
                txtHotelName.Text = r.PropertyName;
                txtOldCheckInDate.Text = r.CheckinDate;
                txtOldCheckOutDate.Text = r.CheckOutDate;
                hfCheckOutDate.Value = r.CheckOutDate;
                txtCheckinTime.Text = r.CheckinTime;
                txtEmailId.Text = r.EmailID;
                txtBookingRefNo.Text = r.BookingRefNo;
                hfPropertyID.Value = Convert.ToString(r.PropertyID);
                hfRoomType.Value = Convert.ToString(r.RoomType);
                hfCheckinTime.Value = r.CheckinTime;
                FillGSTINState();
                divGST.Visible = false;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Not a Valid Booking Refrence No');", true);
            }

        }
        else
        {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Enter Booking Refrence No');", true);
        }
    }
    //public static List<MISHotelBookingMaster> GetBookingDetails(OfflineHotelBookingReq foHotelBookingReqReq)
    //{

    //    List<MISHotelBookingMaster> loMISHotelBookingResp = null;
    //    HttpResponseMessage loHttpResponseMessage = moClient.PostAsync("GetOfflineHotelBooking", new StringContent(
    //        new JavaScriptSerializer().Serialize(foHotelBookingReqReq), Encoding.UTF8, "application/json")).Result;
    //    if (loHttpResponseMessage.IsSuccessStatusCode)
    //    {
    //        loMISHotelBookingResp = new List<MISHotelBookingMaster>();
    //        loMISHotelBookingResp = JsonConvert.DeserializeObject<List<MISHotelBookingMaster>>(loHttpResponseMessage.Content.ReadAsStringAsync().Result);
    //    }
    //    return loMISHotelBookingResp;
    //}

    protected void chkSelectSingle_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdBookingDetails.Rows.Count; i++)
        {
            CheckBox chk = (CheckBox)grdBookingDetails.Rows[i].Cells[0].FindControl("chkSelectSingle");
            if (chk.Checked)
            {
                divAddRoomDetails.Visible = true;
                break;
            }
            else
            {
                divAddRoomDetails.Visible = false;
                break;
            }
        }
    }
}
