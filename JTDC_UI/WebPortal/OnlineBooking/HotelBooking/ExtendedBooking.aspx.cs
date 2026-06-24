using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using proxyHotelBooking;
using System.Reflection;

using System.Web.UI.HtmlControls;

using System.Globalization;
using System.Threading;

public partial class WebPortal_OnlineBooking_HotelBooking_ExtendedBooking : System.Web.UI.Page
{
    #region Objects and Variables

    List<RoomDetails> gridRoom = null;
    List<ManageProperty> mngProperty = null;
    List<PaymentSummary> summary = null;
    List<UserRegistration> user = null;
    List<HotelRoomType> RoomType = null;
    HotelRoomType objRoomTyp = null;
    ManageProperty objProperty = null;
    List<ManageProperty> lstProperty = null;
    RoomDetails roomDtls = null;
    HotelBooking_BLLClient proxy = null;
    List<HoteTarrif> objTariff = null;
    int pageIndex = 0;
    int pageSize = 0;
    List<TaxDetails> objTax = null;
    int id = 0;

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            //initialize required viewstate with null value
            LoadViewStates();

            if (!String.IsNullOrEmpty(Request.QueryString["bookingId"]))
            {
                id = Convert.ToInt32(Request.QueryString["bookingId"].ToString());
                GetRoomType(id);
                GetHotelDetails(id);
            }

            if (!String.IsNullOrEmpty(Request.QueryString["userId"]))
            {
                getCustomerDetails(Convert.ToInt32(Request.QueryString["userId"].ToString()));
            }

            grdCheckAvailability.DataSource = null;
            grdCheckAvailability.DataBind();
            using (proxy = new HotelBooking_BLLClient())
            {
                ViewState["RoomTariff"] = proxy.GetHotelTarrif(id);

            }
        }
    }

    /// <summary>
    /// Addition of multiple room details in a grid by using "BindRoomDetails()"
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            if (grdRoomDtls.Rows.Count < 2)
            {
                grdRoomDtls.DataSource = BindRoomDetails();
                grdRoomDtls.DataBind();
                txtECheckIn.Enabled = !(grdRoomDtls.Rows.Count > 0);
                txtECheckOut.Enabled = !(grdRoomDtls.Rows.Count > 0);
                divNote.Visible = grdRoomDtls.Rows.Count > 0;
            }
            else throw new Exception("Only Two Rooms are allowed to Book.");
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "msg", "<script>alert('" + ex.Message + "');</script>", false);
        }
    }

    /// <summary>
    /// This is hidden button the trigger from jquery at the time of CheckIn/Checkout date change to binding popup grid for room availability 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnHide_Click(object sender, EventArgs e)
    {
        try
        {
            System.Threading.Thread.Sleep(400);
            FillGridview();
        }
        finally
        {
            objProperty = null;
            lstProperty = null;
        }
    }

    /// <summary>
    /// Show Availibility of Room in Popup
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnShow_Click(object sender, EventArgs e)
    {
        try
        {
            FillGridview();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "myModal", "$('#pageModal').modal('show');", true);
        }
        catch (Exception ex)
        {

        }
        finally
        {
            objProperty = null;
            lstProperty = null;
        }
    }

    /// <summary>
    /// Select particular room for Popup Grid
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void lnkSelect_Click(object sender, EventArgs e)
    {
        txtECheckIn.Text = txtCheckInSearch.Text;
        txtECheckOut.Text = txtCheckOutSearch.Text;
        GridViewRow gvr = (GridViewRow)((LinkButton)sender).NamingContainer;
        HiddenField hdnRoomId = gvr.FindControl("hdnRoomId") as HiddenField;
        ddlRoomType.SelectedValue = hdnRoomId.Value;
        GetRoomType(Convert.ToInt32(Request.QueryString["bookingId"].ToString()));
        ddlRoomType_SelectedIndexChanged(sender, e);

    }

    /// <summary>
    /// RowCreated Event Used for Caculation of SubTotal Amount With discount and Grand Total Amount
    /// Subtotal(displayed in FooterRow ) and Discount(displayed in additional GridRow ) amount for "grdAmountCalc" and GrandTotal(FooterRow) Amount for grdTaxDetails
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void grdRoomDtls_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if ((sender as GridView).ID == "grdAmountCalc")
            {
                if (((ViewState["Summary"] as List<PaymentSummary>).Count - 1) == e.Row.RowIndex)
                {
                    summary = (ViewState["Summary"] as List<PaymentSummary>);
                    e.Row.Cells[0].ColumnSpan = 2;
                    e.Row.Cells.RemoveAt(1);
                    hiddenDiscAmt.Value = summary[summary.Count - 1].Price.ToString();
                    e.Row.Cells[0].Text = "Discount(" + hdnDiscount.Value + "%)";
                    e.Row.Cells[0].HorizontalAlign = HorizontalAlign.Right;
                    e.Row.Cells[0].Font.Bold = true;
                }
            }
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            if ((sender as GridView).ID == "grdAmountCalc")
            {
                Label SubTotalAmount = e.Row.FindControl("lblTotalAmount") as Label;
                SubTotalAmount.Text = (ViewState["Summary"] as List<PaymentSummary>).Sum(x => x.Price).ToString("00.00");
                e.Row.Cells[0].ColumnSpan = 2;
                e.Row.Cells.RemoveAt(1);
            }
            else if ((sender as GridView).ID == "grdTaxDetails")//ViewState["TaxDetails"]
            {
                var am = (ViewState["Summary"] as List<PaymentSummary>).Sum(x => x.Price);
                var tx = (double)((ViewState["TaxDetails"] as List<TaxDetails>).Sum(x => x.TaxAmount));

                Label SubTotalAmount = e.Row.FindControl("lblTotalAmount") as Label;
                SubTotalAmount.Text = (am + tx).ToString("00.00");
                e.Row.Cells[0].ColumnSpan = 2;
                e.Row.Cells.RemoveAt(1);
                TotalAmt.Value = SubTotalAmount.Text;

            }

        }
    }

    /// <summary>
    /// Remove row from roomdetails grid
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnRemove_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewRow gvr = (sender as Button).NamingContainer as GridViewRow;
            int SlNo = Convert.ToInt16((gvr.FindControl("hdnSlno") as HiddenField).Value);
            gridRoom = ViewState["AddRoom"] as List<RoomDetails>;
            summary = ViewState["Summary"] as List<PaymentSummary>;
            gridRoom.RemoveAt(gvr.RowIndex);

            grdRoomDtls.DataSource = gridRoom;
            grdRoomDtls.DataBind();

            summary.Remove(((summary.Select(x => x).Where(x => x.ID == SlNo)).ToList() as List<PaymentSummary>)[0]);
            summary = summary.Count == 1 ? null : summary;
            //========================Tax Calculation ==========================================================
            objTax = summary != null ? GetTaxDetails(summary.Sum(x => x.Price)) : null;
            ViewState["TaxDetails"] = objTax;
            grdAmountCalc.DataSource = summary;
            grdAmountCalc.DataBind();
            grdTaxDetails.DataSource = objTax;
            grdTaxDetails.DataBind();
            //========================Tax Calculation ==========================================================
            divNote.Visible = grdRoomDtls.Rows.Count > 0;
        }
        catch (Exception ex)
        {

        }
    }






    /// <summary>
    /// Transfer All the form the page to next page Using Server.Transfer with "ReturnViewState()"
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnNext_Click(object sender, EventArgs e)
    {
        Server.Transfer("Hotel_Booking_Preview.aspx", true);
    }

    /// <summary>
    /// Row DataBound Event for Paging
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void grdCheckAvailability_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }

    /// <summary>
    /// RoomType Selected Index Changed to get ExtraPerson and ExtraBed
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void ddlRoomType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            RoomType = ViewState["RoomTypeList"] as List<HotelRoomType>;
            id = Convert.ToInt32(Request.QueryString["bookingId"].ToString());
            objRoomTyp = ((RoomType.Select(x => x).Where(x => x.RoomTypeId == id)).ToList() as List<HotelRoomType>)[0];
            int count = Convert.ToInt32(objRoomTyp.PersonAllowed);
            hdnExtraBed.Value = ddlRoomType.SelectedIndex == 0 ? "" : objRoomTyp.ExtraBed.ToString();
            hdnExtraPerson.Value = ddlRoomType.SelectedIndex == 0 ? "" : objRoomTyp.ExtraPerson.ToString();

            ddlAdult.Items.Clear();
            ddlAdult.Items.AddRange(Enumerable.Range(1, count).Select(x => new ListItem(x.ToString())).ToArray());//
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "my1Modal", "ExtraFieldChange();", true);
        }
        catch (Exception ex)
        {

        }
    }

    #endregion

    #region Helping Methods


    private void BindPreviousBooking()
    {

    }


    /// <summary>
    /// Get Tax Details
    /// </summary>
    /// <param name="Amount"></param>
    /// <returns></returns>
    protected List<TaxDetails> GetTaxDetails(double Amount)
    {
        id = Convert.ToInt32(Request.QueryString["bookingId"].ToString());
        proxy = new HotelBooking_BLLClient();
        TaxDetails objTax = new TaxDetails()
        {
            PropertyId = id,
            BoatokingDate = DateTime.Now,
            Amount = Amount

        };
        return proxy.GetTaxDetils(objTax);
    }

    /// <summary>
    /// Bind Room Type Dropdown List from DB
    /// </summary>
    /// <param name="HotelId"></param>
    private void GetRoomType(int HotelId)
    {
        objRoomTyp = new HotelRoomType()
        {
            intHoteId = HotelId,
            dtmCheckIn = string.IsNullOrEmpty(txtECheckIn.Text) ? (DateTime?)null : DateTime.ParseExact(txtECheckIn.Text, "dd-MMM-yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-US")),
            dtmCheckOut = string.IsNullOrEmpty(txtECheckOut.Text) ? (DateTime?)null : DateTime.ParseExact(txtECheckOut.Text, "dd-MMM-yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-US")),

        };
        using (proxy = new HotelBooking_BLLClient())
        {

            RoomType = proxy.GetRoomType(objRoomTyp);
            ViewState["RoomTypeList"] = RoomType;
            ddlRoomType.DataSource = RoomType;
            ddlRoomType.DataTextField = "RoomType";
            ddlRoomType.DataValueField = "RoomTypeId";
            ddlRoomType.DataBind();
        }
        ddlRoomType.Items.Insert(0, new ListItem("-Select-", "0"));

    }

    /// <summary>
    /// Add Room Details with Calculate Payment Details and Tax Details
    /// </summary>
    /// <returns></returns>
    private List<RoomDetails> BindRoomDetails()
    {
        gridRoom = ViewState["AddRoom"] != null ? ViewState["AddRoom"] as List<RoomDetails> : new List<RoomDetails>();
        roomDtls = new RoomDetails()
        {
            SlNo = (gridRoom.Count + 1),
            RoomType = ddlRoomType.SelectedItem.Text,
            RoomTypeId = Convert.ToInt32(ddlRoomType.SelectedValue),
            Adult = Convert.ToInt32(ddlAdult.SelectedValue),
            child = Convert.ToInt32(ddlChild.SelectedValue),
            age1 = Convert.ToInt32(ddlChild1.SelectedValue),
            age2 = Convert.ToInt32(ddlChild2.SelectedValue),
            ExtraPerson = rdoExtraPerson.SelectedItem.Text,
            intExtraPerson = Convert.ToInt16(rdoExtraPerson.SelectedValue),
            ExtraPersonRate = rdoExtraPerson.SelectedValue == "0" ? 0d : ExtraPersAmt(Convert.ToInt32(ddlRoomType.SelectedValue)),
            ExtraBed = rdoExtraBed.SelectedItem.Text,
            intExtraBed = Convert.ToInt16(rdoExtraBed.SelectedValue),
            Price = Amount(Convert.ToInt32(ddlRoomType.SelectedValue)),
            TotalPrice = rdoExtraPerson.SelectedValue == "1" ? (Amount(Convert.ToInt32(ddlRoomType.SelectedValue)) + ExtraPersAmt(Convert.ToInt32(ddlRoomType.SelectedValue))) * GetNightsFromDates() : Amount(Convert.ToInt32(ddlRoomType.SelectedValue)) * GetNightsFromDates()
        };

        gridRoom.Add(roomDtls);

        ViewState["AddRoom"] = gridRoom;
        //========================Payment Summary Calculation ==========================================================

        if (ViewState["Summary"] == null)
            summary = new List<PaymentSummary>();
        else
        {
            summary = ViewState["Summary"] as List<PaymentSummary>;
            summary.RemoveAt(summary.Count - 1);
        }
        PaymentSummary psummery = new PaymentSummary();
        psummery.ID = roomDtls.SlNo;
        psummery.RoomType = roomDtls.RoomType;
        psummery.NoOfRoom = "(" + roomDtls.Price.ToString() + " + " + roomDtls.ExtraPersonRate.ToString() + ")" + " x " + GetNightsFromDates().ToString() + " Night(s)"; // Summary Clarification
        psummery.Price = roomDtls.TotalPrice;
        psummery.Discount = (gridRoom.Sum(x => x.TotalPrice) * Convert.ToInt16(hdnDiscount.Value)) / 100;
        summary.Add(psummery);

        //========================Payment Discount Calculation ==========================================================

        ViewState["Summary"] = summary;
        hdnDiscount.Value = "12";
        summary.Add(new PaymentSummary()
        {
            Price = -(gridRoom.Sum(x => x.TotalPrice) * Convert.ToInt16(hdnDiscount.Value)) / 100

        });

        grdAmountCalc.DataSource = summary;
        grdAmountCalc.DataBind();

        //========================Tax Calculation ==========================================================
        List<TaxDetails> objTax = GetTaxDetails(summary.Sum(x => x.Price));
        ViewState["TaxDetails"] = objTax;
        grdTaxDetails.DataSource = objTax;
        grdTaxDetails.DataBind();

        //========================Tax Calculation ==========================================================


        return gridRoom;
    }

    /// <summary>
    /// Calculate Nights between CheckInDate and CheckOutDate
    /// </summary>
    /// <returns></returns>
    private double GetNightsFromDates()
    {
        objTariff = ViewState["RoomTariff"] as List<HoteTarrif>;
        var Frmdt = Convert.ToDateTime(txtECheckIn.Text.Trim());
        var Todt = Convert.ToDateTime(txtECheckOut.Text.Trim());

        var tm = objTariff[0].CheckInTime;
        var FromDate = Frmdt + tm;
        var ToDate = Todt + tm;

        return (ToDate - FromDate).TotalDays;
    }

    /// <summary>
    /// Find Amount per-night of the selected Room.
    /// </summary>
    /// <param name="roomType"></param>
    /// <returns></returns>
    private double Amount(int roomType)
    {
        objTariff = ViewState["RoomTariff"] as List<HoteTarrif>;

        double Amount = (double)(objTariff.Select(x => x).Where(x => x.HotelTariffConfigID == roomType).ToList())[0].PricePerDay;
        return Amount;
    }

    /// <summary>
    /// Find extra person amuount room wise
    /// </summary>
    /// <param name="roomType"></param>
    /// <returns></returns>
    private double ExtraPersAmt(int roomType)
    {
        List<HoteTarrif> objTariff = ViewState["RoomTariff"] as List<HoteTarrif>;

        double Amount = (double)(objTariff.Select(x => x).Where(x => x.HotelTariffConfigID == roomType).ToList())[0].ExtraPersonRate;
        return Amount;
    }

    /// <summary>
    /// Fill check room availability grid in popup
    /// </summary>
    protected void FillGridview()
    {
        objProperty = new ManageProperty();
        lstProperty = new List<ManageProperty>();

        objProperty.Action = "E";
        objProperty.PropertyID = Convert.ToInt32(Request.QueryString["bookingId"].ToString());
        objProperty.FromDate = txtCheckInSearch.Text;
        objProperty.ToDate = txtCheckOutSearch.Text;
        using (proxy = new HotelBooking_BLLClient())
        {
            lstProperty = proxy.CheckAvailability(objProperty);
        }
        grdCheckAvailability.DataSource = lstProperty;
        grdCheckAvailability.DataBind();
    }

    /// <summary>
    /// Get Hotel Details to bind Hotel Name , address etc.
    /// </summary>
    /// <param name="HotelId"></param>
    private void GetHotelDetails(int HotelId)
    {
        mngProperty = new List<ManageProperty>();
        ManageProperty prop = new ManageProperty();
        prop.Action = "V";
        prop.PropertyID = HotelId;

        using (proxy = new HotelBooking_BLLClient())
        {
            mngProperty = proxy.ViewHotelDetails(prop);
        }
        if (mngProperty.Count == 1)
        {
            ltrlHotelName.Text = mngProperty[0].UnitName;
            ltrlAddress.Text = mngProperty[0].Address;
            ltrlPhoneNo.Text = mngProperty[0].LandLineNo + ", " + mngProperty[0].MobileNo;
            ltrlEmail.Text = mngProperty[0].EmailID;
        }
    }

    /// <summary>
    /// Get Customer Details to bind Customer Name , identity etc.
    /// </summary>
    /// <param name="CustomerID"></param>
    private void getCustomerDetails(int CustomerID)
    {
        using (proxy = new HotelBooking_BLLClient())
        {
            user = proxy.ViewCustomerDetails(CustomerID,"C");
        }
        if (mngProperty.Count == 1)
        {
            lblname.Text = user[0].VisitorName;
            txtMobileNo.Text = user[0].Mobile;
            txtCustAddress.Text = user[0].Addresss;
            txtEmailId.Text = user[0].EmailId;
            txtIdentity.Text = user[0].IdentityNo;
            ddlIdentity.SelectedValue = user[0].IdentityId.ToString();
        }
    }


    private void LoadViewStates()
    {

        txtECheckIn.Text = !String.IsNullOrEmpty(Request.QueryString["fromDate"]) ? Request.QueryString["fromDate"].ToString() : "";
        txtECheckOut.Text = !String.IsNullOrEmpty(Request.QueryString["toDate"]) ? Request.QueryString["toDate"].ToString() : "";
        txtCheckInSearch.Text = !String.IsNullOrEmpty(Request.QueryString["fromDate"]) ? Request.QueryString["fromDate"].ToString() : "";
        txtCheckOutSearch.Text = !String.IsNullOrEmpty(Request.QueryString["toDate"]) ? Request.QueryString["toDate"].ToString() : "";

        if (!string.IsNullOrEmpty(txtCheckInSearch.Text) && (!string.IsNullOrEmpty(txtCheckOutSearch.Text)))
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "msg", "<script>checkAvailability();</script>", false);

        ViewState["AddRoom"] = null;
        ViewState["RoomTypeList"] = null;
        ViewState["TaxDetails"] = null;
        ViewState["RoomTariff"] = null;
        ViewState["Summary"] = null;
    }

    public StateBag ReturnViewState()
    {
        return ViewState;
    }



    #endregion
}
