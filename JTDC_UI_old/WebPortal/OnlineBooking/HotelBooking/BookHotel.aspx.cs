using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using proxyHotelBooking;
using HotelManagement;
using System.Reflection;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Threading;

namespace JTDC_UI.WebPortal.OnlineBooking.HotelBooking
{
    public partial class BookHotel : System.Web.UI.Page
    {
        #region Objects and Variables

        double? AmountE = null;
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
        OfflineHotelBooking objHotel = null;
        int pageIndex = 0;
        int pageSize = 0;
        List<TaxDetails> objTax = null;
        int id = 0;
        OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
        List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
        string RoomXmlData = string.Empty;
        #endregion

        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                if (Request["bookingId"] != null && Request["userId"] != null && Request["fromDate"] != null && Request["toDate"] != null && Request["userType"] != null && Request["bookingType"] != null)
                {
                    if (!string.IsNullOrEmpty(Request.Form["bookingMode"]))
                    {
                        Response.Write(Request.Form.AllKeys);
                        hdnBookingMode.Value = Request.Form["bookingMode"];

                    }



                    //initialize required viewstate with null value
                    //Request["bookingId"],Request["userId"],Request["fromDate"],Request["toDate"],Request["userType"],Request["bookingType"]
                    txtCheckInDate.Attributes.Add("readonly", "readonly");
                    txtCheckOutDate.Attributes.Add("readonly", "readonly");
                    //check availability 
                    txtCheckInSearch.Attributes.Add("readonly", "readonly");
                    txtCheckOutSearch.Attributes.Add("readonly", "readonly");

                    thNoOfExtraPerson.Visible = false;
                    tdNoOfExtraPerson.Visible = false;
                    //FillGSTINState();
                    divGST.Visible = false;
                    if (Request.QueryString["Back"] != "1")
                    {
                        LoadViewStates();

                        if (!String.IsNullOrEmpty(ViewState["bookingId"].ToString()))
                        {
                            id = Convert.ToInt32(ViewState["bookingId"].ToString());
                            GetRoomType(id);
                            GetHotelDetails(id);
                        }
                        FillGridview();
                        if (!String.IsNullOrEmpty(ViewState["userId"].ToString()))
                        {
                            getCustomerDetails(Convert.ToInt32(ViewState["userId"].ToString()));
                        }

                        grdCheckAvailability.DataSource = null;
                        grdCheckAvailability.DataBind();
                        using (proxy = new HotelBooking_BLLClient())
                        {
                            ViewState["RoomTariff"] = proxy.GetHotelTarrif(id);

                        }
                    }
                    else
                    {
                        GetBackButtonDetails();
                    }


                    // Show hide header , footer for mobile and web

                    if (hdnBookingMode.Value == "3")
                    {
                        divFirst.Attributes.Remove("class");

                        Pem.Attributes.Remove("class");
                        Pem.Attributes.Add("class", "text-center");

                        header1.Visible = false;
                        footer1.Visible = false;
                        navigation1.Visible = false;
                        divUserNm.Visible = true;


                        if (Request["dispalyUserName"] != null)
                        {
                            lbluserNm.Text = Request["dispalyUserName"].ToString();
                            Session["dispalyUserName"] = Request["dispalyUserName"];

                        }
                        else
                        {
                            lbluserNm.Text = Session["dispalyUserName"].ToString();

                        }

                    }
                    else
                    {
                        header1.Visible = true;
                        footer1.Visible = true;
                        navigation1.Visible = true;
                        divUserNm.Visible = false;

                    }


                }
            }
        }

        /// <summary>
        /// Fill GSTIN State
        /// </summary>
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

        /// <summary>
        /// Get GSTIN State Code
        /// </summary>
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
                    txtStateCode.Text = lstHotelBooking[0].vchGSTIN;
                    txtGSTIN.Text = lstHotelBooking[0].vchGSTIN;
                }
                else
                {
                    txtStateCode.Text = string.Empty;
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


        /// <summary>
        /// Addition of multiple room details in a grid by using "BindRoomDetails()"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            // TotalAmt.Value = (ViewState["TaxDetails"] as List<TaxDetails>).Where(l => l.TaxID == 4).Select(l => l.TaxAmount).FirstOrDefault().ToString();
            //< Convert.ToInt32(hdnGridAvailableRooms.Value)

            int roomcount = ViewState["AddRoom"] == null ? 0 : (ViewState["AddRoom"] as List<RoomDetails>).Where(l => l.RoomTypeId == Convert.ToInt32(ddlRoomType.SelectedValue)).Count();

            try
            {
                if (ValidateRoom())
                {

                    if (grdRoomDtls.Rows.Count < 2)
                    {
                        if (roomcount < Convert.ToInt32(hdnGridAvailableRooms.Value))
                        {
                            objProperty = new ManageProperty();
                            lstProperty = new List<ManageProperty>();

                            objProperty.Action = "CR";
                            objProperty.PropertyID = Convert.ToInt32(ViewState["bookingId"].ToString());
                            objProperty.FromDate = txtCheckInSearch.Text;
                            objProperty.ToDate = txtCheckOutSearch.Text;
                            objProperty.RoomConfigID = Convert.ToInt32(ddlRoomType.SelectedValue);
                            using (proxy = new HotelBooking_BLLClient())
                            {
                                lstProperty = proxy.CheckAvailability(objProperty);
                            }
                            if (lstProperty[0].AvailableRooms > 0)
                            {
                                grdRoomDtls.Visible = true;
                                grdAmountCalc.Visible = true;
                                grdTaxDetails.Visible = true;
                                grdCheckAvailability.DataSource = lstProperty;
                                grdCheckAvailability.DataBind();
                                grdRoomDtls.DataSource = BindRoomDetails();
                                grdRoomDtls.DataBind();
                                txtCheckInDate.Enabled = !(grdRoomDtls.Rows.Count > 0);
                                txtCheckOutDate.Enabled = !(grdRoomDtls.Rows.Count > 0);
                                divNote.Visible = grdRoomDtls.Rows.Count > 0;
                                btnNext.Enabled = true;
                                lblMsgAvalability.Visible = false;
                            }
                            else
                            {
                                grdRoomDtls.Visible = false;
                                grdAmountCalc.Visible = false;
                                grdTaxDetails.Visible = false;
                                divNote.Visible = false;
                                btnNext.Enabled = false;
                                lblMsgAvalability.Visible = true;
                                lblMsgAvalability.Text = "There is no room available for " + ddlRoomType.SelectedItem.ToString() + ". Please click on Check Availability link.";
                            }

                            RateBreakUp();
                        }
                        else throw new Exception("Available room for " + hdnGridRoomType.Value + " is " + hdnGridAvailableRooms.Value + " which you have already added .You can not add more room .");

                        //Exception("You can not add more " + hdnGridRoomType.Value + " . Available Room for " + hdnGridRoomType.Value + " is " + hdnGridAvailableRooms.Value + " which is already Added.");
                    }
                    else throw new Exception("Only Two Rooms are allowed to Book.");

                }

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
                //System.Threading.Thread.Sleep(400);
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
            txtCheckInDate.Text = txtCheckInSearch.Text;
            txtCheckOutDate.Text = txtCheckOutSearch.Text;
            GridViewRow gvr = (GridViewRow)((LinkButton)sender).NamingContainer;
            HiddenField hdnRoomId = gvr.FindControl("hdnRoomId") as HiddenField;
            ddlRoomType.SelectedValue = hdnRoomId.Value;
            GetRoomType(Convert.ToInt32(ViewState["bookingId"].ToString()));
            ddlRoomType_SelectedIndexChanged(sender, e);

            if (Request.QueryString["Back"] == "1")
            {
                grdRoomDtls.DataSource = null;
                grdRoomDtls.DataBind();
                ViewState["AddRoom"] = null;
                grdAmountCalc.DataSource = null;
                grdAmountCalc.DataBind();
                ViewState["Summary"] = null;
                grdTaxDetails.DataSource = null;
                grdTaxDetails.DataBind();
                ViewState["TaxDetails"] = null;
                divNote.Visible = false;
            }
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

                if ((sender as GridView).ID == "grdTaxDetails")
                {
                    //if (((ViewState["TaxDetails"] as List<TaxDetails>).Count - 4) == e.Row.RowIndex)
                    //{

                    //    e.Row.Cells[0].ColumnSpan = 2;
                    //    e.Row.Cells.RemoveAt(1);
                    //}

                    // if (((ViewState["TaxDetails"] as List<TaxDetails>).Count - 3) == e.Row.RowIndex)
                    //{

                    //    e.Row.Cells[0].ColumnSpan = 2;
                    //    e.Row.Cells.RemoveAt(1);
                    //}

                    //if (((ViewState["TaxDetails"] as List<TaxDetails>).Count - 2) == e.Row.RowIndex)
                    //{

                    //    e.Row.Cells[0].ColumnSpan = 2;
                    //    e.Row.Cells.RemoveAt(1);
                    //}

                    if (((ViewState["TaxDetails"] as List<TaxDetails>).Count - 1) == e.Row.RowIndex)
                    {

                        //e.Row.Cells[0].ColumnSpan = 2;
                        //e.Row.Cells.RemoveAt(1);
                        e.Row.Cells[0].HorizontalAlign = HorizontalAlign.Right;
                        e.Row.Cells[0].Font.Bold = true;
                        TotalAmt.Value = (ViewState["TaxDetails"] as List<TaxDetails>).Where(l => l.TaxID == 4).Select(l => l.TaxAmount).FirstOrDefault().ToString();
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
                //else if ((sender as GridView).ID == "grdTaxDetails")//ViewState["TaxDetails"]
                //{
                //    var am = (ViewState["Summary"] as List<PaymentSummary>).Sum(x => x.Price);
                //    var tx = (double)((ViewState["TaxDetails"] as List<TaxDetails>).Sum(x => x.TaxAmount));

                //    Label SubTotalAmount = e.Row.FindControl("lblTotalAmount") as Label;
                //    SubTotalAmount.Text = (am + tx).ToString("00.00");
                //    e.Row.Cells[0].ColumnSpan = 2;
                //    e.Row.Cells.RemoveAt(1);
                //    TotalAmt.Value = SubTotalAmount.Text;
                //}
            }
        }
        protected void grdAmountCalc_RowDataBound(object sender, GridViewRowEventArgs e)
        {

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
                objTax = summary != null ? GetTaxDetails(summary.Sum(x => x.Price), gridRoom) : null;
                ViewState["TaxDetails"] = objTax;
                grdAmountCalc.DataSource = summary;
                grdAmountCalc.DataBind();
                grdTaxDetails.DataSource = objTax;
                grdTaxDetails.DataBind();
                //========================Tax Calculation ==========================================================
                divNote.Visible = grdRoomDtls.Rows.Count > 0;
                RateBreakUp();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "msg", "<script>alert('" + ex.Message + "');</script>", false);
            }
        }

        /// <summary>
        /// Transfer All the form the page to next page Using Server.Transfer with "ReturnViewState()"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnNext_Click(object sender, EventArgs e)
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            try
            {
                objHotelBooking.Action = "CT";
                objHotelBooking.PropertyID = Convert.ToInt32(ViewState["bookingId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }
                if (lstHotelBooking.ToArray().Length > 0)
                {
                    if (lstHotelBooking[0].PageSize != 0)
                    {
                        lblMsg.Visible = false;
                        if (ValidateData())
                            Server.Transfer("Hotel_Booking_Preview.aspx", true);
                        //HttpContext.Current.RewritePath("Hotel_Booking_Preview.aspx");
                    }
                    else
                    {
                        lblMsg.Visible = true;
                        lblMsg.Text = "Tax is not cofigured for the hotel.Please contact customer care";
                    }
                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "msg", "<script>alert('" + ex.Message + "');</script>", false);
            }
        }
        /// <summary>
        /// --------------------------------Rate Break Up -------------------------------------
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void RateBreakUp()
        {
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            List<OfflineHotelBooking> lstHotel = new List<OfflineHotelBooking>();
            try
            {
                objHotelBooking.Action = "R";
                objHotelBooking.PropertyID = Convert.ToInt32(ViewState["bookingId"].ToString());
                objHotelBooking.CheckinDate = txtCheckInDate.Text;
                objHotelBooking.CheckOutDate = txtCheckOutDate.Text;
                lstHotel = ConvertToList();
                objHotelBooking.XMLHotelBookingDetails = lstHotel == null ? "" : lstHotel.SerializeToXMLString();
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetRateBreakUp(objHotelBooking);
                }

                GrdRateBreakUp.DataSource = lstHotelBooking;
                GrdRateBreakUp.DataBind();
                ViewState["RateBreakUp"] = lstHotelBooking;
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
            finally
            {
                lstHotel = null;
            }
        }


        /// <summary>
        /// Rate BreakUp Grid Row DataBound
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void GrdRateBreakUp_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label slNo = (Label)e.Row.FindControl("lblRoomId");
                e.Row.Cells[0].Text = (Convert.ToInt32(slNo.Text) + 1).ToString();

            }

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
                HiddenField hdnAvailableRooms = (HiddenField)e.Row.FindControl("hdnAvailableRooms");
                LinkButton lnkSelect = (LinkButton)e.Row.FindControl("lnkSelect");
                if (hdnAvailableRooms.Value == "0")
                {
                    lnkSelect.Visible = false;
                }
                else
                {
                    lnkSelect.Visible = true;
                }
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

                //**************** check availability of room ***************************

                objProperty = new ManageProperty();
                lstProperty = new List<ManageProperty>();

                objProperty.Action = "E";
                objProperty.PropertyID = Convert.ToInt32(ViewState["bookingId"].ToString());
                objProperty.FromDate = txtCheckInSearch.Text;
                objProperty.ToDate = txtCheckOutSearch.Text;
                using (proxy = new HotelBooking_BLLClient())
                {
                    lstProperty = proxy.CheckAvailability(objProperty);
                }


                hdnGridAvailableRooms.Value = lstProperty.Where(r => r.RoomConfigID == Convert.ToInt32(ddlRoomType.SelectedValue)).Select(r => r.AvailableRooms).FirstOrDefault().ToString();
                hdnGridRoomType.Value = ddlRoomType.SelectedItem.Text;

                //************************************************************************


                RoomType = ViewState["RoomTypeList"] as List<HotelRoomType>;
                id = Convert.ToInt32(ViewState["bookingId"].ToString());
                objRoomTyp = (RoomType.Select(x => x).Where(x => x.RoomTypeId == Convert.ToInt32(ddlRoomType.SelectedValue)).ToList() as List<HotelRoomType>)[0];
                int count = Convert.ToInt32(objRoomTyp.PersonAllowed);
                hdnExtraBed.Value = ddlRoomType.SelectedIndex == 0 ? "" : objRoomTyp.ExtraBed.ToString();
                hdnExtraPerson.Value = ddlRoomType.SelectedIndex == 0 ? "" : objRoomTyp.ExtraPerson.ToString();
                imgUpload.Visible = true;
                imgUpload.ImageUrl = "~/Files/PropertyManagement/" + objRoomTyp.vchRoomType.ToString();
                ddlAdult.Items.Clear();
                ddlAdult.Items.AddRange(Enumerable.Range(1, count).Select(x => new ListItem(x.ToString())).ToArray());//
                ddlNoOfExtraPerson.Items.Clear();
                for (int i = 1; i <= objRoomTyp.NoOfExtraPerson; i++)
                {
                    ddlNoOfExtraPerson.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
                ddlNoOfExtraPerson.Items.Insert(0, new ListItem("--Select--", "0"));
                rdoExtraPerson_SelectedIndexChanged(sender, e);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "my1Modal", "ExtraFieldChange();", true);
            }
            catch (Exception ex)
            {

            }
        }

        #endregion

        #region Helping Methods
        private StateBag PreviousPageBackViewState
        {
            get
            {
                StateBag returnValue = null;
                if (PreviousPage != null)
                {
                    Object objPreviousPage = (Object)PreviousPage;
                    MethodInfo objMethod = objPreviousPage.GetType().GetMethod("ReturnViewState");
                    return (StateBag)objMethod.Invoke(objPreviousPage, null);
                }
                return returnValue;
            }
        }
        protected void GetBackButtonDetails()
        {
            if (PreviousPage != null)
            {
                if (PreviousPageBackViewState != null)
                {
                    ViewState["bookingId"] = PreviousPageBackViewState["bookingId"];
                    ViewState["userId"] = PreviousPageBackViewState["userId"];
                    ViewState["fromDate"] = ((Label)Page.PreviousPage.FindControl("lblCheckInDate")).Text;
                    ViewState["toDate"] = ((Label)Page.PreviousPage.FindControl("lblCheckOutDate")).Text;
                    txtCheckInDate.Text = !String.IsNullOrEmpty(ViewState["fromDate"].ToString()) ? ViewState["fromDate"].ToString() : "";
                    txtCheckOutDate.Text = !String.IsNullOrEmpty(ViewState["toDate"].ToString()) ? ViewState["toDate"].ToString() : "";
                    txtCheckInSearch.Text = !String.IsNullOrEmpty(ViewState["fromDate"].ToString()) ? ViewState["fromDate"].ToString() : "";
                    txtCheckOutSearch.Text = !String.IsNullOrEmpty(ViewState["toDate"].ToString()) ? ViewState["toDate"].ToString() : "";
                    txtCheckInSearch.Text = !String.IsNullOrEmpty(ViewState["fromDate"].ToString()) ? ViewState["fromDate"].ToString() : "";
                    txtCheckOutSearch.Text = !String.IsNullOrEmpty(ViewState["toDate"].ToString()) ? ViewState["toDate"].ToString() : "";

                    ViewState["userType"] = PreviousPageBackViewState["userType"];

                    if (!String.IsNullOrEmpty(PreviousPageBackViewState["bookingId"].ToString()))
                    {
                        id = Convert.ToInt32(PreviousPageBackViewState["bookingId"].ToString());
                        GetRoomType(id);
                        GetHotelDetails(id);
                    }

                    if (!String.IsNullOrEmpty(PreviousPageBackViewState["userId"].ToString()))
                    {
                        getCustomerDetails(Convert.ToInt32(PreviousPageBackViewState["userId"].ToString()));
                    }
                    using (proxy = new HotelBooking_BLLClient())
                    {
                        ViewState["RoomTariff"] = proxy.GetHotelTarrif(id);

                    }
                    lblname.Text = ((Label)Page.PreviousPage.FindControl("lblname")).Text;
                    txtCustAddress.Text = ((Label)Page.PreviousPage.FindControl("txtCustAddress")).Text;
                    txtMobileNo.Text = ((Label)Page.PreviousPage.FindControl("txtMobileNo")).Text;
                    txtEmailId.Text = ((Label)Page.PreviousPage.FindControl("txtEmailId")).Text;
                    ddlIdentity.SelectedValue = ((HiddenField)Page.PreviousPage.FindControl("hdnIdentityTypeId")).Value;
                    txtIdentity.Text = ((Label)Page.PreviousPage.FindControl("txtIdentity")).Text;
                    hdnDiscount.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnDiscount")).Value;
                    hiddenDiscAmt.Value = ((HiddenField)Page.PreviousPage.FindControl("hiddenDiscAmt")).Value;
                    TotalAmt.Value = ((HiddenField)Page.PreviousPage.FindControl("TotalAmt")).Value;
                    grdRoomDtls.Visible = true;
                    grdAmountCalc.Visible = true;
                    grdTaxDetails.Visible = true;
                    divNote.Visible = true;
                    btnNext.Enabled = true;
                    lblMsgAvalability.Visible = false;

                    hdnGST.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnGST")).Value;
                    if (hdnGST.Value == "True")
                    {
                        chkGST.Checked = true;
                        divGST.Visible = true;
                        txtReceiverName.Text = ((Label)Page.PreviousPage.FindControl("txtReceiverName")).Text;
                        txtReceiverAddress.Text = ((Label)Page.PreviousPage.FindControl("txtReceiverAddress")).Text;
                        FillGSTINState();
                        ddlState.SelectedValue = ((HiddenField)Page.PreviousPage.FindControl("hdnState")).Value;
                        txtStateCode.Text = ((Label)Page.PreviousPage.FindControl("txtStateCode")).Text;
                        txtGSTIN.Text = ((Label)Page.PreviousPage.FindControl("txtGSTIN")).Text;
                    }
                    else
                    {
                        chkGST.Checked = false;
                        divGST.Visible = false;
                    }

                    hdnBookingMode.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingMode")).Value;
                    FillGridview();

                    ViewState["AddRoom"] = PreviousPageBackViewState["AddRoom"];
                    List<RoomDetails> lstBackRoom = new List<RoomDetails>();
                    lstBackRoom = PreviousPageBackViewState["AddRoom"] as List<RoomDetails>;
                    grdRoomDtls.DataSource = lstBackRoom;
                    grdRoomDtls.DataBind();

                    ViewState["Summary"] = PreviousPageBackViewState["Summary"];
                    List<PaymentSummary> lstBackSummary = new List<PaymentSummary>();
                    lstBackSummary = PreviousPageBackViewState["Summary"] as List<PaymentSummary>;
                    grdAmountCalc.DataSource = lstBackSummary;
                    grdAmountCalc.DataBind();

                    ViewState["TaxDetails"] = PreviousPageBackViewState["TaxDetails"];
                    List<TaxDetails> lstBackTaxDetails = new List<TaxDetails>();
                    lstBackTaxDetails = PreviousPageBackViewState["TaxDetails"] as List<TaxDetails>;
                    grdTaxDetails.DataSource = lstBackTaxDetails;
                    grdTaxDetails.DataBind();

                    //========================rate BreakUp ==========================================================

                    ViewState["RateBreakUp"] = PreviousPageBackViewState["RateBreakUp"];
                    List<OfflineHotelBooking> LstsBookg = new List<OfflineHotelBooking>();
                    LstsBookg = PreviousPageBackViewState["RateBreakUp"] as List<OfflineHotelBooking>;
                    GrdRateBreakUp.DataSource = LstsBookg;
                    GrdRateBreakUp.DataBind();
                    if (GrdRateBreakUp.Rows.Count > 0)
                    {
                        List<OfflineHotelBooking> result = LstsBookg.GroupBy(l => l.Relation).Select(cl => new OfflineHotelBooking { Relation = cl.First().Relation, TotalAmount = cl.Sum(c => c.TotalAmount), }).ToList();
                        string TotalTax = string.Empty;
                        foreach (OfflineHotelBooking item in result)
                        {
                            TotalTax = item.Relation + "-" + item.TotalAmount + "</br>" + TotalTax;
                        }
                        Label lblTTotalAmount = (Label)GrdRateBreakUp.FooterRow.FindControl("lblTTotalAmount");

                        lblTTotalAmount.Text = TotalTax;
                    }
                    //========================rate BreakUp ==========================================================
                }
            }
        }


        /// <summary>
        /// Get Tax Details
        /// </summary>
        /// <param name="Amount"></param>
        /// <returns></returns>
        protected List<TaxDetails> GetTaxDetails(double Amount, List<RoomDetails> lstRoom)
        {
            lstHotelBooking = new List<OfflineHotelBooking>();
            lstHotelBooking = RoomPriceConvertToList(lstRoom);
            id = Convert.ToInt32(ViewState["bookingId"].ToString());
            proxy = new HotelBooking_BLLClient();
            TaxDetails objTax = new TaxDetails()
            {
                PropertyId = id,
                BoatokingDate = DateTime.Now,
                Amount = Amount,
                TaxType = lstHotelBooking == null ? "" : CommonHelper.SerializeToXMLString(lstHotelBooking)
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
                dtmCheckIn = string.IsNullOrEmpty(txtCheckInDate.Text) ? (DateTime?)null : DateTime.ParseExact(txtCheckInDate.Text, "dd-MMM-yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-US")),
                dtmCheckOut = string.IsNullOrEmpty(txtCheckOutDate.Text) ? (DateTime?)null : DateTime.ParseExact(txtCheckOutDate.Text, "dd-MMM-yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-US")),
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
                NoOfExtraPerson = Convert.ToInt32(ddlNoOfExtraPerson.SelectedValue),
                ExtraBed = rdoExtraBed.SelectedItem.Text,
                intExtraBed = Convert.ToInt16(rdoExtraBed.SelectedValue),
                Price = Amount(Convert.ToInt32(ddlRoomType.SelectedValue)),
                TotalPrice = rdoExtraPerson.SelectedValue == "1" ? (Amount(Convert.ToInt32(ddlRoomType.SelectedValue)) + (ExtraPersAmt(Convert.ToInt32(ddlRoomType.SelectedValue)) * Convert.ToDouble(ddlNoOfExtraPerson.SelectedValue))) * GetNightsFromDates() : Amount(Convert.ToInt32(ddlRoomType.SelectedValue)) * GetNightsFromDates()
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
            psummery.NoOfRoom = "(" + roomDtls.Price.ToString() + " + (" + roomDtls.ExtraPersonRate.ToString() + "x" + ddlNoOfExtraPerson.SelectedValue + "))" + " x " + GetNightsFromDates().ToString() + " Night(s)"; // Summary Clarification
            psummery.Price = roomDtls.TotalPrice;
            psummery.Discount = (gridRoom.Sum(x => x.TotalPrice) * Convert.ToInt16(hdnDiscount.Value)) / 100;
            summary.Add(psummery);

            //========================Payment Discount Calculation ==========================================================

            ViewState["Summary"] = summary;

            summary.Add(new PaymentSummary()
            {
                Price = -(gridRoom.Sum(x => x.TotalPrice) * Convert.ToInt16(hdnDiscount.Value)) / 100
            });

            grdAmountCalc.DataSource = summary;
            grdAmountCalc.DataBind();

            //========================Tax Calculation ==========================================================

            List<TaxDetails> objTax = GetTaxDetails(summary.Sum(x => x.Price), gridRoom);

            ViewState["TaxDetails"] = objTax;
            grdTaxDetails.DataSource = objTax;
            grdTaxDetails.DataBind();

            //========================Tax Calculation ==========================================================

            return gridRoom;
        }


        private List<OfflineHotelBooking> ConvertToList()
        {
            OfflineHotelBooking objBooking = null;
            lstHotelBooking = new List<OfflineHotelBooking>();

            foreach (GridViewRow row in grdRoomDtls.Rows)
            {
                objBooking = new OfflineHotelBooking();
                objBooking.RoomTypeName = row.Cells[1].Text;
                objBooking.PricePerDay = Convert.ToDecimal(row.Cells[10].Text);
                objBooking.ExtraPersonRate = Convert.ToDecimal(row.Cells[9].Text);
                ////objHotelBooking.RoomType = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomTypeid")).Value);
                ////objHotelBooking.NoOfAdult = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnAdult")).Value);
                ////objHotelBooking.NoOfChild = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnchild")).Value);
                ////objHotelBooking.ChildAge1 = ((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnChildAge1")).Value;
                ////objHotelBooking.ChildAge2 = ((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnChildAge2")).Value;
                //objHotelBooking.RoomNo = row.Cells[4].Text;
                ////objHotelBooking.RoomID = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomID")).Value);
                objBooking.SlNo = Convert.ToInt32(row.RowIndex);
                objBooking.AllowedExtraPerson = row.Cells[6].Text;
                objBooking.TotalCount = Convert.ToInt32(row.Cells[7].Text);
                ////objHotelBooking.Amount = Convert.ToDecimal(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnAmount")).Value);
                ////objHotelBooking.TotalCount = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnNoOfExtraPerson")).Value);
                lstHotelBooking.Add(objBooking);
            }
            return lstHotelBooking;
        }
        private List<OfflineHotelBooking> RoomPriceConvertToList(List<RoomDetails> lstRoom)
        {

            lstHotelBooking = new List<OfflineHotelBooking>();

            foreach (var row in lstRoom)
            {

                objHotel = new OfflineHotelBooking();
                objHotel.PricePerDay = Convert.ToDecimal(row.Price);
                objHotel.ExtraPersonRate = Convert.ToDecimal(row.ExtraPersonRate) * Convert.ToInt32(row.NoOfExtraPerson);
                // objHotel.Amount = objHotel.PricePerDay + objHotel.ExtraPersonRate;
                objHotel.Amount = Convert.ToDecimal(objHotel.PricePerDay) + (objHotel.ExtraPersonRate);

                TimeSpan days = (Convert.ToDateTime(txtCheckOutDate.Text) - Convert.ToDateTime(txtCheckInDate.Text));
                objHotel.NoOfDay = (days.Days == 0 ? 1 : days.Days);
                lstHotelBooking.Add(objHotel);
            }
            return lstHotelBooking;
        }



        /// <summary>
        /// Calculate Nights between CheckInDate and CheckOutDate
        /// </summary>
        /// <returns></returns>
        private double GetNightsFromDates()
        {
            objTariff = ViewState["RoomTariff"] as List<HoteTarrif>;
            var Frmdt = Convert.ToDateTime(txtCheckInDate.Text.Trim());
            var Todt = Convert.ToDateTime(txtCheckOutDate.Text.Trim());

            var tm = objTariff[0].CheckInTime;
            var FromDate = Frmdt + tm;
            var ToDate = Todt + tm;
            double TotalDay = (ToDate - FromDate).TotalDays;
            if (TotalDay == 0)
            {
                TotalDay = 1;
            }

            return TotalDay;
        }

        /// <summary>
        /// Find Amount per-night of the selected Room.
        /// </summary>
        /// <param name="roomType"></param>
        /// <returns></returns>
        private double Amount(int roomType)
        {
            objTariff = ViewState["RoomTariff"] as List<HoteTarrif>;
            var data = (objTariff.Select(x => x).Where(x => x.HotelTariffConfigID == roomType));
            if (data.ToList().Count > 0)
                AmountE = Convert.ToDouble(data.ToList()[0].PricePerDay);
            else
                throw new Exception("Tarrif has not been configured for the Room Type.");
            return (double)AmountE;
        }

        /// <summary>
        /// Find extra person amuount room wise
        /// </summary>
        /// <param name="roomType"></param>
        /// <returns></returns>
        private double ExtraPersAmt(int roomType)
        {
            objTariff = ViewState["RoomTariff"] as List<HoteTarrif>;
            var data = (objTariff.Select(x => x).Where(x => x.HotelTariffConfigID == roomType));
            if (data.ToList().Count > 0)
                AmountE = (double)(objTariff.Select(x => x).Where(x => x.HotelTariffConfigID == roomType).ToList())[0].ExtraPersonRate;
            else
                throw new Exception("Tarrif has not been configured for the Room Type.");
            return (double)AmountE;
        }

        /// <summary>
        /// Fill check room availability grid in popup
        /// </summary>
        protected void FillGridview()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();

            objProperty.Action = "E";
            objProperty.PropertyID = Convert.ToInt32(ViewState["bookingId"].ToString());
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
                hdnDiscount.Value = mngProperty[0].DiscountPercentage.ToString();
            }
        }

        /// <summary>
        /// Get Customer Details to bind Customer Name , identity etc.
        /// </summary>
        /// <param name="CustomerID"></param>
        private void getCustomerDetails(int CustomerID)
        {
            if (Convert.ToString(Request.Form["userType"]) == "1")
            {
                using (proxy = new HotelBooking_BLLClient())
                {
                    user = proxy.ViewCustomerDetails(CustomerID, "C");
                }
                if (user.Count == 1)
                {
                    lblname.Text = user[0].VisitorName;
                    txtMobileNo.Text = user[0].Mobile;
                    txtCustAddress.Text = user[0].Addresss;
                    txtEmailId.Text = user[0].EmailId;
                    txtIdentity.Text = user[0].IdentityNo;
                    ddlIdentity.SelectedValue = user[0].IdentityId.ToString();
                }
            }

        }

        private void LoadViewStates()
        {
            if (Request["bookingId"]!=null && Request["userId"]!=null && Request["fromDate"]!=null && Request["toDate"]!=null && Request["userType"]!=null && Request["bookingType"]!=null)
            {
                ViewState["bookingId"] = Request["bookingId"];
                ViewState["userId"] = Request["userId"];
                ViewState["fromDate"] = Request["fromDate"];
                ViewState["toDate"] = Request["toDate"];
                ViewState["userType"] = Request["userType"];
                ViewState["bookingType"] = Request["bookingType"];
                //lblUserType.Text = "User Type :"+ViewState["userType"].ToString();
                //ViewState["bookingId"] = 1;
                //ViewState["userId"] = 1;
                //ViewState["fromDate"] = "19-Apr-2016";
                //ViewState["toDate"] = "21-Apr-2016";
                //ViewState["userType"] = 1;
                //ViewState["bookingType"] = 1;

                txtCheckInDate.Text = !String.IsNullOrEmpty(ViewState["fromDate"].ToString()) ? ViewState["fromDate"].ToString() : "";
                txtCheckOutDate.Text = !String.IsNullOrEmpty(ViewState["toDate"].ToString()) ? ViewState["toDate"].ToString() : "";
                txtCheckInSearch.Text = !String.IsNullOrEmpty(ViewState["fromDate"].ToString()) ? ViewState["fromDate"].ToString() : "";
                txtCheckOutSearch.Text = !String.IsNullOrEmpty(ViewState["toDate"].ToString()) ? ViewState["toDate"].ToString() : "";

                if (!string.IsNullOrEmpty(txtCheckInSearch.Text) && (!string.IsNullOrEmpty(txtCheckOutSearch.Text)))
                   ScriptManager.RegisterStartupScript(Page, Page.GetType(), "msg", "<script>checkAvailability();</script>", false);

                ViewState["AddRoom"] = null;
                ViewState["RoomTypeList"] = null;
                ViewState["TaxDetails"] = null;
                ViewState["RoomTariff"] = null;
                ViewState["Summary"] = null;
            }
            
          
        }

        public StateBag ReturnViewState()
        {
            return ViewState;
        }

        public bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtCustAddress.Text))
            {
                throw new Exception("Please Enter Customer Address.");
            }
            if (string.IsNullOrEmpty(txtMobileNo.Text))
            {
                throw new Exception("Please Enter Customer Mobile No.");
            }
            if (string.IsNullOrEmpty(txtEmailId.Text))
            {
                throw new Exception("Please Enter Customer Email.");
            }
            if (ddlIdentity.SelectedIndex==0)
            {
                throw new Exception("Please Select Customer Identity.");
            }
            if (string.IsNullOrEmpty(txtIdentity.Text))
            {
                throw new Exception("Please Enter Customer Identity No.");
            }
            if (!string.IsNullOrEmpty(txtReceiverName.Text))
            {
                if (string.IsNullOrEmpty(txtReceiverAddress.Text))
                {
                    throw new Exception("Please Enter Address.");
                }
                if (ddlState.SelectedIndex==0)
                {
                    throw new Exception("Please Select State.");
                }
                if (string.IsNullOrEmpty(txtStateCode.Text))
                {
                    throw new Exception("Please Enter State Code.");
                }
                if (string.IsNullOrEmpty(txtGSTIN.Text))
                {
                    throw new Exception("Please Select GSTIN.");
                }
            }
            if(grdRoomDtls.Rows.Count==0)
                throw new Exception("Please Choose Room for booking.");
            return true;
        }

        public bool ValidateRoom()
        {
            if (string.IsNullOrEmpty(txtCheckInDate.Text) && (string.IsNullOrEmpty(txtCheckOutDate.Text)))
            {
                throw new Exception("Please Enter Checkin Date and CheckOut Date.");
            }
            if (ddlRoomType.SelectedIndex==0 )
            {
                throw new Exception("Please Select Room Type.");
            }
            if(ddlChild.SelectedIndex==1)
                if(ddlChild1.SelectedIndex==0)
                    throw new Exception("Please Select Child1 Age.");
            if (ddlChild.SelectedIndex == 2)
            {
                if (ddlChild1.SelectedIndex == 0)
                    throw new Exception("Please Select Child1 Age.");
                if (ddlChild2.SelectedIndex == 0)
                    throw new Exception("Please Select Child2 Age.");
            }
            return true;
        }

        #endregion
        protected void rdoExtraPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdoExtraPerson.SelectedValue == "0")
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
                txtReceiverAddress.Text = "";
                ddlState.SelectedValue = "0";
                txtStateCode.Text = "";
                txtGSTIN.Text = "";
            }
            else
            {
                divGST.Visible = false;
            }
        }
}
}