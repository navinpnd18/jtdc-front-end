using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Reflection;
using proxyHotelBooking;
using HotelManagement;
using System.Globalization;
using System.Threading;

namespace JTDC_UI.WebPortal.OnlineBooking.HotelBooking
{
    public partial class Hotel_Booking_Preview : System.Web.UI.Page
    {
        #region Objects and Variables

        List<RoomDetails> gridRoom = null;
        List<PaymentSummary> summary = null;
        List<TaxDetails> objTax = null;
        List<OfflineHotelBooking> lstHotelBooking = null;
        #endregion


        protected void Page_Init(object sender, EventArgs e)
        {

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();

            Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
            Response.Expires = -1500;
            Response.CacheControl = "no-cache";
            Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
         

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            
                if (PreviousPage != null)
                {
                    if (Request.QueryString["BackCnd"] != "1")
                    {
                        if (PreviousPageViewState != null)
                        {

                            //Label1.Text = PreviousPageViewState["Page1"].ToString();

                            ViewState["AddRoom"] = PreviousPageViewState["AddRoom"];
                            ViewState["RoomTypeList"] = PreviousPageViewState["RoomTypeList"];
                            ViewState["TaxDetails"] = PreviousPageViewState["TaxDetails"];
                            ViewState["RoomTariff"] = PreviousPageViewState["RoomTariff"];
                            ViewState["Summary"] = PreviousPageViewState["Summary"];
                            ViewState["bookingId"] = PreviousPageViewState["bookingId"];
                            ViewState["userId"] = PreviousPageViewState["userId"];
                            ViewState["userType"] = PreviousPageViewState["userType"];
                           
                            GetPreviousData();
                        }
                    }
                    else
                    {
                        GetBackData();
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
                       
                    }
                    else
                    {
                        header1.Visible = true;
                        footer1.Visible = true;
                        navigation1.Visible = true;
                    }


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
                        e.Row.Cells[0].ColumnSpan = 2;
                        e.Row.Cells.RemoveAt(1);
                        //e.Row.Cells[1].Text =Convert.ToDouble( hiddenDiscAmt.Value).ToString("C");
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

                    //if (((ViewState["TaxDetails"] as List<TaxDetails>).Count - 3) == e.Row.RowIndex)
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
                    }
                }
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                if ((sender as GridView).ID == "grdAmountCalc")
                {
                    Label SubTotalAmount = e.Row.FindControl("lblTotalAmount") as Label;
                    SubTotalAmount.Text = (ViewState["Summary"] as List<PaymentSummary>).Sum(x => x.Price).ToString("C");
                    lblAmount.Text = SubTotalAmount.Text;
                    e.Row.Cells[0].ColumnSpan = 2;
                    e.Row.Cells.RemoveAt(1);
                }
                //else if ((sender as GridView).ID == "grdTaxDetails")//ViewState["TaxDetails"]
                //{
                //    var am = (ViewState["Summary"] as List<PaymentSummary>).Sum(x => x.Price);
                //    var tx = (double)((ViewState["TaxDetails"] as List<TaxDetails>).Sum(x => x.TaxAmount));

                //    Label SubTotalAmount = e.Row.FindControl("lblTotalAmount") as Label;
                //    SubTotalAmount.Text = (am + tx).ToString("C");
                //    lblAmount.Text = SubTotalAmount.Text;
                //    e.Row.Cells[0].ColumnSpan = 2;
                //    e.Row.Cells.RemoveAt(1);
                //}

            }
        }

        /// <summary>
        /// Transfer All the form the page to next page Using Server.Transfer with "ReturnViewState()"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnNext_Click(object sender, EventArgs e)
        {
            Server.Transfer("BookingPrivacy.aspx", true);
        }

        /// <summary>
        /// Get Previous Page Data using "PreviousPageViewState" property
        /// </summary>
        private void GetPreviousData()
        {
            ltrlHotelName.Text = ((Literal)Page.PreviousPage.FindControl("ltrlHotelName")).Text;
            ltrlAddress.Text = ((Literal)Page.PreviousPage.FindControl("ltrlAddress")).Text;
            ltrlPhoneNo.Text = ((Literal)Page.PreviousPage.FindControl("ltrlPhoneNo")).Text;
            ltrlEmail.Text = ((Literal)Page.PreviousPage.FindControl("ltrlEmail")).Text;

            lblname.Text = ((TextBox)Page.PreviousPage.FindControl("lblname")).Text;
            txtMobileNo.Text = ((TextBox)Page.PreviousPage.FindControl("txtMobileNo")).Text;
            txtCustAddress.Text = ((TextBox)Page.PreviousPage.FindControl("txtCustAddress")).Text;
            txtEmailId.Text = ((TextBox)Page.PreviousPage.FindControl("txtEmailId")).Text;
            txtIdentity.Text = ((TextBox)Page.PreviousPage.FindControl("txtIdentity")).Text;//txtIdentityType
            txtIdentityType.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlIdentity")).SelectedItem.Text;
            lblCheckInDate.Text = ((Label)Page.PreviousPage.FindControl("txtCheckInDate")).Text;
            lblCheckOutDate.Text = ((Label)Page.PreviousPage.FindControl("txtCheckOutDate")).Text;
            hdnDiscount.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnDiscount")).Value;
            hiddenDiscAmt.Value = ((HiddenField)Page.PreviousPage.FindControl("hiddenDiscAmt")).Value;
            TotalAmt.Value = ((HiddenField)Page.PreviousPage.FindControl("TotalAmt")).Value;
            hdnIdentityTypeId.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlIdentity")).SelectedValue;
            hdnGST.Value = ((CheckBox)Page.PreviousPage.FindControl("chkGST")).Checked.ToString();
            if (hdnGST.Value == "True")
            {
                txtReceiverName.Text = ((TextBox)Page.PreviousPage.FindControl("txtReceiverName")).Text;
                txtReceiverAddress.Text = ((TextBox)Page.PreviousPage.FindControl("txtReceiverAddress")).Text;
                txtState.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlState")).SelectedItem.Text;
                txtStateCode.Text = ((TextBox)Page.PreviousPage.FindControl("txtStateCode")).Text;
                hdnState.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlState")).SelectedValue;
                if (hdnState.Value == "0")
                {
                    txtState.Text = string.Empty;
                }
                txtGSTIN.Text = ((TextBox)Page.PreviousPage.FindControl("txtGSTIN")).Text;
            }
            else
            {
                txtReceiverName.Text = "";
                txtReceiverAddress.Text = "";
                txtState.Text = "";
                txtStateCode.Text = "";
                hdnState.Value = "0";
                txtState.Text = string.Empty;
                txtGSTIN.Text = "";
            }
            hdnBookingMode.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingMode")).Value;
            BindGrid();
        }

        /// <summary>
        /// Get Back Page Data using "PreviousPageBackViewState" property
        /// </summary>
        private void GetBackData()
        {
            ltrlHotelName.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnHotelName")).Value;
            ltrlAddress.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnHotelAddress")).Value;
            ltrlPhoneNo.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnHotelPhoneNo")).Value;
            ltrlEmail.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnHotelEmail")).Value;

            lblname.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnname")).Value;
            txtMobileNo.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnMobileNo")).Value;
            txtCustAddress.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnCustAddress")).Value;
            txtEmailId.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnEmailId")).Value;
            txtIdentity.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnIdentity")).Value;//txtIdentityType
            txtIdentityType.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnIdentityType")).Value;
            lblCheckInDate.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnCheckInDate")).Value;
            lblCheckOutDate.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnCheckOutDate")).Value;
            hdnDiscount.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnDiscount")).Value;
            hiddenDiscAmt.Value = ((HiddenField)Page.PreviousPage.FindControl("hiddenDiscAmt")).Value;
            TotalAmt.Value = ((HiddenField)Page.PreviousPage.FindControl("TotalAmt")).Value;
            hdnIdentityTypeId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnIdentityTypeID")).Value;
            hdnGST.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnGST")).Value;
            if (hdnGST.Value == "True")
            {
                txtReceiverName.Text = ((Label)Page.PreviousPage.FindControl("txtReceiverName")).Text;
                txtReceiverAddress.Text = ((Label)Page.PreviousPage.FindControl("txtReceiverAddress")).Text;
                txtState.Text = ((Label)Page.PreviousPage.FindControl("txtState")).Text;
                txtStateCode.Text = ((Label)Page.PreviousPage.FindControl("txtStateCode")).Text;
                txtGSTIN.Text = ((Label)Page.PreviousPage.FindControl("txtGSTIN")).Text;
                hdnState.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnState")).Value;
                if (hdnState.Value == "0")
                {
                    txtState.Text = string.Empty;
                }
            }
            else
            {
                txtReceiverName.Text = "";
                txtReceiverAddress.Text = "";
                txtState.Text = "";
                txtStateCode.Text = "";
                txtGSTIN.Text = "";
                hdnState.Value = "0";
                txtState.Text = "";
            }
            hdnBookingMode.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingMode")).Value;
            ViewState["RoomTypeList"] = PreviousBackPageViewState["RoomTypeList"];
            ViewState["RoomTariff"] = PreviousBackPageViewState["RoomTariff"];
            ViewState["bookingId"] = PreviousBackPageViewState["bookingId"];
            ViewState["userId"] = PreviousBackPageViewState["userId"];
            ViewState["userType"] = PreviousBackPageViewState["userType"];

            ViewState["AddRoom"] = PreviousBackPageViewState["AddRoom"];
            gridRoom = ViewState["AddRoom"] as List<RoomDetails>;
            grdRoomDtls.DataSource = gridRoom;
            grdRoomDtls.DataBind();
            //========================Payment Summary Calculation ==========================================================

            ViewState["Summary"] = PreviousBackPageViewState["Summary"];
            summary = ViewState["Summary"] as List<PaymentSummary>;

            //========================Payment Summary Calculation ==========================================================
            grdAmountCalc.DataSource = summary;
            grdAmountCalc.DataBind();

            //========================Tax Calculation ==========================================================
            ViewState["TaxDetails"] = PreviousBackPageViewState["TaxDetails"];
            objTax = ViewState["TaxDetails"] as List<TaxDetails>;
            grdTaxDetails.DataSource = objTax;
            grdTaxDetails.DataBind();

            //========================Tax Calculation ==========================================================

            //========================rate BreakUp ==========================================================

            ViewState["RateBreakUp"] = PreviousPageViewState["RateBreakUp"];
           
            lstHotelBooking = new List<OfflineHotelBooking>();
            lstHotelBooking = ViewState["RateBreakUp"] as List<OfflineHotelBooking>;
            GrdRateBreakUp.DataSource = ViewState["RateBreakUp"] as List<OfflineHotelBooking>;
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
            //========================rate BreakUp ==========================================================
        }

        /// <summary>
        /// Bind Grid data of previous page
        /// </summary>
        private void BindGrid()
        {
            gridRoom = ViewState["AddRoom"] as List<RoomDetails>;
            grdRoomDtls.DataSource = gridRoom;
            grdRoomDtls.DataBind();
            //========================Payment Summary Calculation ==========================================================

            summary = ViewState["Summary"] as List<PaymentSummary>;

            //========================Payment Summary Calculation ==========================================================
            grdAmountCalc.DataSource = summary;
            grdAmountCalc.DataBind();

            //========================Tax Calculation ==========================================================
           objTax = ViewState["TaxDetails"] as List<TaxDetails>;
            grdTaxDetails.DataSource = objTax;
            grdTaxDetails.DataBind();

            //========================Tax Calculation ==========================================================


            //========================rate BreakUp ==========================================================

            ViewState["RateBreakUp"] = PreviousPageViewState["RateBreakUp"];

            lstHotelBooking = new List<OfflineHotelBooking>();
            lstHotelBooking = ViewState["RateBreakUp"] as List<OfflineHotelBooking>;
            GrdRateBreakUp.DataSource = ViewState["RateBreakUp"] as List<OfflineHotelBooking>;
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
            //========================rate BreakUp ==========================================================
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
        /// initialize rupees symbol
        /// </summary>
        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo("en-IN");
            ci.NumberFormat.CurrencySymbol = "₹";
            Thread.CurrentThread.CurrentCulture = ci;

            base.InitializeCulture();
        }

        /// <summary>
        /// Return Current viewstate to nextpage
        /// </summary>
        /// <returns></returns>
        public StateBag ReturnViewState()
        {
            return ViewState;
        }

        /// <summary>
        /// get previous page state 
        /// </summary>
        private StateBag PreviousPageViewState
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
        /// <summary>
        /// get previous page state 
        /// </summary>
        private StateBag PreviousBackPageViewState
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
        protected void btnBack_Click(object sender, EventArgs e)
        {
          Server.Transfer("BookHotel.aspx?Back=1", true);
        }
}
}