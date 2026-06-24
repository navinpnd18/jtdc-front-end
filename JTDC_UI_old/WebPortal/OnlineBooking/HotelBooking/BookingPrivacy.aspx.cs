using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Reflection;
using System.Globalization;
using System.Threading;
using System.Configuration;
using TaxRevenue;
using proxyHotelBooking;
using PropertyManagement;
using HotelManagement;


namespace JTDC_UI.WebPortal.OnlineBooking.HotelBooking
{
    public partial class BookingPrivacy : System.Web.UI.Page
    {
        #region Objects and Variables

        List<proxyHotelBooking.RoomDetails> gridRoom = null;
        List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
        List<PaymentSummary> summary = null;
        HotelBooking_BLLClient proxy = null;
        HotelBook objBooking = null;
        string msg = null;
        List<CancellationPolicy> lstCanPolicy = new List<CancellationPolicy>();
        CancellationPolicy objCanPlicy = new CancellationPolicy();
        List<ChildBooking> lstCb;
        string WebportalUrl = ConfigurationManager.AppSettings["WebportalUrl"];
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
            //Response.Clear();
            //Response.Flush();

        }


        protected void Page_Load(object sender, EventArgs e)
        {
            //Convert.ToInt32(Request.QueryString["userId"].ToString())
            if (!Page.IsPostBack)
            {
                aacTerms.HRef = "http://" + WebportalUrl + "content/terms";
                aacPrivecy.HRef = "http://" + WebportalUrl + "content/policy";
                FillGridview();
                FillGridview1();
                if (PreviousPage != null)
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

                        // Show hide header , footer for mobile and web
                        if (hdnBookingMode.Value == "3")
                        {
                            divFirst.Attributes.Remove("class");
                            Pem.Attributes.Remove("class");
                            Pem.Attributes.Add("class", "text-center");
                            //divchk.Visible = false;
                            //btnNext.Enabled = true;
                            header1.Visible = false;
                            footer1.Visible = false;
                            navigation1.Visible = false;
                        }
                        else
                        {
                           // divchk.Visible = true;
                            header1.Visible = true;
                            footer1.Visible = true;
                            navigation1.Visible = true;
                        }

                    }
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

                    if (((ViewState["TaxDetails"] as List<TaxDetails>).Count - 3) == e.Row.RowIndex)
                    {

                        e.Row.Cells[0].ColumnSpan = 2;
                        e.Row.Cells.RemoveAt(1);
                    }

                    if (((ViewState["TaxDetails"] as List<TaxDetails>).Count - 2) == e.Row.RowIndex)
                    {

                        e.Row.Cells[0].ColumnSpan = 2;
                        e.Row.Cells.RemoveAt(1);
                    }

                    if (((ViewState["TaxDetails"] as List<TaxDetails>).Count - 1) == e.Row.RowIndex)
                    {

                        e.Row.Cells[0].ColumnSpan = 2;
                        e.Row.Cells.RemoveAt(1);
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
                    hdnNumTotalValue.Value = SubTotalAmount.Text;
                    e.Row.Cells[0].ColumnSpan = 2;
                    e.Row.Cells.RemoveAt(1);
                }
                //else if ((sender as GridView).ID == "grdTaxDetails")//ViewState["TaxDetails"]
                //{
                //    var am = (ViewState["Summary"] as List<PaymentSummary>).Sum(x => x.Price);
                //    var tx = (double)((ViewState["TaxDetails"] as List<TaxDetails>).Sum(x => x.TaxAmount));

                //    Label SubTotalAmount = e.Row.FindControl("lblTotalAmount") as Label;
                //    SubTotalAmount.Text = (am + tx).ToString("C");
                //    e.Row.Cells[0].ColumnSpan = 2;
                //    e.Row.Cells.RemoveAt(1);
                //}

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
        protected void btnNext_Click(object sender, EventArgs e)
        {
            //try
            //{



            proxyHotelBooking.ManageProperty objProperty = new proxyHotelBooking.ManageProperty();
            List<proxyHotelBooking.ManageProperty> lstProperty = new List<proxyHotelBooking.ManageProperty>();

            objProperty.Action = "RMA";
            objProperty.PropertyID = Convert.ToInt32(ViewState["bookingId"].ToString());
            objProperty.FromDate = lblCheckInDate.Text;
            objProperty.ToDate = lblCheckOutDate.Text;
            objProperty.XML = (ViewState["AddRoom"] as List<proxyHotelBooking.RoomDetails>).SerializeToXMLString();
            using (proxy = new HotelBooking_BLLClient())
            {
                lstProperty = proxy.CheckAvailability(objProperty);
            }

            if (lstProperty.ToArray().Length > 0)
            {
                if (lstProperty[0].TotalRooms == 0)
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Confirm", " alert('Due to unavailable of hotel rooms you can not proceed further . ');", true);
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Confirm", " alert('Due to unavailable of hotel rooms you can not proceed further . ');window.location='" + ConfigurationManager.AppSettings["WebportalHotelBooking"] + "';", true);

                }
                else
                {


                    objBooking = new HotelBook();

                    if (hdnBookingMode.Value != "3")
                    {
                        hdnBookingMode.Value = "1";
                    }

                    objBooking.BookingType =Convert.ToInt32(hdnBookingMode.Value);//1;
                    objBooking.BookingRefNo = null;
                    objBooking.HotelID = ViewState["bookingId"].ToString();
                    objBooking.checkInDate = string.IsNullOrEmpty(lblCheckInDate.Text) ? (DateTime?)null : DateTime.ParseExact(lblCheckInDate.Text, "dd-MMM-yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-US"));

                    objBooking.checkOutDate = string.IsNullOrEmpty(lblCheckOutDate.Text) ? (DateTime?)null : DateTime.ParseExact(lblCheckOutDate.Text, "dd-MMM-yyyy", System.Globalization.CultureInfo.GetCultureInfo("en-US"));

                    objBooking.NoOfRoom = grdRoomDtls.Rows.Count;
                    objBooking.VisitorName = lblname.Text.Trim();
                    objBooking.Addresss = txtCustAddress.Text.Trim();
                    objBooking.Mobile = txtMobileNo.Text.Trim();
                    objBooking.IdentityId = Convert.ToInt16(hdnIdentityTypeID.Value);
                    objBooking.IdentityName = hdnIdentityType.Value;
                    objBooking.IdentityNo = txtIdentity.Text.Trim();
                    objBooking.EmailId = txtEmailId.Text.Trim();
                    objBooking.UserType = Convert.ToInt32(ViewState["userType"].ToString());
                    objBooking.RegistrationId = Convert.ToInt32(ViewState["userId"].ToString());
                    objBooking.DiscountPer = Convert.ToDouble(hdnDiscount.Value);
                    objBooking.DiscAmount = Convert.ToDouble(hiddenDiscAmt.Value);
                    //objBooking.TotalAmt = decimal.Parse(TotalAmt.Value, System.Globalization.NumberStyles.Currency);
                    objBooking.TotalAmt = decimal.Parse(hdnNumTotalValue.Value.Substring(1, hdnNumTotalValue.Value.Length - 1));
                    objBooking.RoomXML = (ViewState["AddRoom"] as List<proxyHotelBooking.RoomDetails>);
                    objBooking.TaxXML = (ViewState["TaxDetails"] as List<TaxDetails>);
                    objBooking.vchReceiverName = txtReceiverName.Text;
                    objBooking.vchRecevierAddress = txtReceiverAddress.Text;
                    objBooking.vchGSTIN = txtGSTIN.Text;
                    objBooking.StateID = Convert.ToInt32(hdnState.Value);
                    objBooking.vchstatecode = txtStateCode.Text;

                    using (proxy = new HotelBooking_BLLClient())
                    {
                        msg = proxy.BookHotel(objBooking);
                    }

                    if (msg == "59")
                        throw new Exception("Error Occured from DB.");
                    else
                    {
                        //Logic For Payment GateWay
                        if ((msg.Split('-')).Count() == 3)
                        {
                            ViewState.Clear();
                            Session["BookingRefNo"] = (msg.Split('-'))[0];
                            Session["BookingID"] = (msg.Split('-'))[1];
                            Session["PaymentID"] = (msg.Split('-'))[2];
                            //Server.Transfer("PaymentGateway.aspx");

                            //string strMerchantId = "XNSJHTURSM"; // Given by BillDesk 
                            //string strCheckSumKey = "JUjycAsB6PYk"; // Given by BillDesk
                            //string strSecurityID = "xnsjhtursm"; //  Given by BillDesk
                            string strCustomerID = (msg.Split('-'))[1];//BookingID
                            string strTXNAmt = TotalAmt.Value;
                            string strAdditionalInfo1 = (msg.Split('-'))[0]; // BookingRefNo Unique Code
                            string strAdditionalInfo2 = (msg.Split('-'))[2];  // PaymentID
                            string strAdditionalInfo3 = "1"; //Service ID
                            string strAdditionalInfo4 = "NA";
                            string ServiceType = "Hotel Booking";
                            Server.Transfer("~/WebPortal/Payment/PaymentRequest.aspx?TType=B&CustomerID=" + strCustomerID + "&TXNAmt=" + strTXNAmt + "&AdditionalInfo1=" + strAdditionalInfo1 + "&AdditionalInfo2=" + strAdditionalInfo2 + "&AdditionalInfo3=" + strAdditionalInfo3 + "&AdditionalInfo4=" + strAdditionalInfo4 + "&ServiceType=" + ServiceType, true);
                            //server.transfer("~/webportal/payment/paymentrequest.aspx?ttype=b&customerid=" + strcustomerid + "&txnamt=" + strtxnamt + "&additionalinfo1=" + stradditionalinfo1 + "&additionalinfo2=" + stradditionalinfo2 + "&additionalinfo3=" + stradditionalinfo3 + "&additionalinfo4=" + stradditionalinfo4 + "&servicetype=" + servicetype, true);
                            //end

                            //server.execute("~/webportal/payment/paymentrequest.aspx?customerid=" + strcustomerid + "&txnamt=" + strtxnamt + "&additionalinfo1=" + stradditionalinfo1 + "&additionalinfo2=" + stradditionalinfo2 + "&additionalinfo3=" + stradditionalinfo3 + "&additionalinfo4=" + stradditionalinfo4 + "&servicetype=" + servicetype,true);

                            //response.redirect("~/webportal/onlinebooking/hotelbooking/hotelprintreceipt.aspx?paymentid=" + stradditionalinfo2 + "&brefno=" + stradditionalinfo1 + "&authstatus=0300");
                            //response.redirect("~/webportal/onlinebooking/hotelbooking/hotelprintreceipt.aspx?paymentid=20610&brefno=012017000253&authstatus=0300");
                            ////sending request to selected gateway.
                            //string strdata = strmerchantid +
                            //                "|" + strcustomerid +
                            //                "|na" +
                            //                "|" + strtxnamt +
                            //                "|na" +
                            //                "|na" +
                            //                "|na" +
                            //                "|inr" +
                            //                "|na" +
                            //                "|r" +
                            //                "|" + strsecurityid +
                            //                "|na" +
                            //                "|na" +
                            //                "|f" +
                            //                "|" + stradditionalinfo1 +
                            //                "|" + stradditionalinfo2 +
                            //                "|" + stradditionalinfo3 +
                            //                "|" + stradditionalinfo4 +
                            //                "|na" +
                            //                "|na" +
                            //                "|na" +
                            //                "|" + strrtndmfurl.trim();


                            //shasample dataprg = new shasample();
                            //string hash = string.empty;
                            //hash = dataprg.gethmacsha256(strdata, strchecksumkey);
                            //hash = hash.toupper();

                            //strdata = strdata + "|" + hash;
                            ////system.io.file.writealltext(server.mappath(".") + datetime.now.tostring("dd-mmm-yyyy-hh-mm-ss-tt") + ".txt", strdata);
                            ////httpcontext _context = httpcontext.current;
                            ////this.context.items["msg"] = strdata;
                            ////server.transfer("makepayment.aspx?msg=" + strdata);
                            //server.transfer("~/webportal/payment/makepayment.aspx?msg=" + strdata);
                            ////httpcontext.current.rewritepath("~/onlinebooking/payment/makepayment.aspx?msg=" + strdata);
                        }
                    }
                    //}
                    //catch (exception ex)
                    //{
                    //    response.write(ex.message);
                    //    response.end();
                    //}

                }
            }


        }
        private void Payment()
        {
            try
            {
                // For JHARSUGUDA District




            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "<script>alert('An error has occurred. Please try later." + ex.Message.ToString() + "');</script>", false);
            }
        }

        protected void FillGridview()
        {
            objCanPlicy.Action = "V";
            objCanPlicy.BookingCategoryID = 2;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstCanPolicy = proxy.ViewCancellationPolicy(objCanPlicy);
            }
            grdTransport.DataSource = lstCanPolicy;
            grdTransport.DataBind();
        }
        protected void FillGridview1()
        {
            ChildBooking enCb = new ChildBooking();
            lstCb = new List<ChildBooking>();
            try
            {
                enCb.Action = "V";
                enCb.BookingCatId = 1;
                using (TaxRevenueClient tc = new TaxRevenueClient())
                {
                    lstCb = tc.ViewChildBookingPol(enCb);
                }
                gvChildPol.DataSource = lstCb;
                gvChildPol.DataBind();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                enCb = null;
                lstCb = null;
            }
        }

        private void GetPreviousData()
        {
            ltrlHotelName.Text = ((Literal)Page.PreviousPage.FindControl("ltrlHotelName")).Text;
            ltrlAddress.Text = ((Literal)Page.PreviousPage.FindControl("ltrlAddress")).Text;
            ltrlPhoneNo.Text = ((Literal)Page.PreviousPage.FindControl("ltrlPhoneNo")).Text;
            ltrlEmail.Text = ((Literal)Page.PreviousPage.FindControl("ltrlEmail")).Text;

            lblname.Text = ((Label)Page.PreviousPage.FindControl("lblname")).Text;
            txtMobileNo.Text = ((Label)Page.PreviousPage.FindControl("txtMobileNo")).Text;
            txtCustAddress.Text = ((Label)Page.PreviousPage.FindControl("txtCustAddress")).Text;
            txtEmailId.Text = ((Label)Page.PreviousPage.FindControl("txtEmailId")).Text;
            txtIdentity.Text = ((Label)Page.PreviousPage.FindControl("txtIdentity")).Text;//txtIdentityType
            txtIdentityType.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnIdentityTypeId")).Value;
            lblCheckInDate.Text = ((Label)Page.PreviousPage.FindControl("lblCheckInDate")).Text;
            lblCheckOutDate.Text = ((Label)Page.PreviousPage.FindControl("lblCheckOutDate")).Text;
            hdnDiscount.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnDiscount")).Value;
            hiddenDiscAmt.Value = ((HiddenField)Page.PreviousPage.FindControl("hiddenDiscAmt")).Value;
            TotalAmt.Value = ((HiddenField)Page.PreviousPage.FindControl("TotalAmt")).Value;

            hdnHotelName.Value = ((Literal)Page.PreviousPage.FindControl("ltrlHotelName")).Text;
            hdnHotelAddress.Value = ((Literal)Page.PreviousPage.FindControl("ltrlAddress")).Text;
            hdnHotelPhoneNo.Value = ((Literal)Page.PreviousPage.FindControl("ltrlPhoneNo")).Text;
            hdnHotelEmail.Value = ((Literal)Page.PreviousPage.FindControl("ltrlEmail")).Text;

            hdnname.Value = ((Label)Page.PreviousPage.FindControl("lblname")).Text;
            hdnMobileNo.Value = ((Label)Page.PreviousPage.FindControl("txtMobileNo")).Text;
            hdnCustAddress.Value = ((Label)Page.PreviousPage.FindControl("txtCustAddress")).Text;
            hdnEmailId.Value = ((Label)Page.PreviousPage.FindControl("txtEmailId")).Text;
            hdnIdentity.Value = ((Label)Page.PreviousPage.FindControl("txtIdentity")).Text;
            hdnIdentityType.Value = ((Label)Page.PreviousPage.FindControl("txtIdentityType")).Text;
            hdnIdentityTypeID.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnIdentityTypeId")).Value; ;
            hdnCheckInDate.Value = ((Label)Page.PreviousPage.FindControl("lblCheckInDate")).Text;
            hdnCheckOutDate.Value = ((Label)Page.PreviousPage.FindControl("lblCheckOutDate")).Text;
            hdnGST.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnGST")).Value;
            txtReceiverName.Text = ((Label)Page.PreviousPage.FindControl("txtReceiverName")).Text;
            txtReceiverAddress.Text = ((Label)Page.PreviousPage.FindControl("txtReceiverAddress")).Text;
            txtState.Text = ((Label)Page.PreviousPage.FindControl("txtState")).Text;
            txtStateCode.Text = ((Label)Page.PreviousPage.FindControl("txtStateCode")).Text;
            txtGSTIN.Text = ((Label)Page.PreviousPage.FindControl("txtGSTIN")).Text;
            hdnBookingMode.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingMode")).Value;
            hdnState.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnState")).Value;
            BindGrid();
        }

        private void BindGrid()
        {
            gridRoom = ViewState["AddRoom"] as List<proxyHotelBooking.RoomDetails>;
            grdRoomDtls.DataSource = gridRoom;
            grdRoomDtls.DataBind();
            //========================Payment Summary Calculation ==========================================================

            summary = ViewState["Summary"] as List<PaymentSummary>;

            //========================Payment Summary Calculation ==========================================================
            grdAmountCalc.DataSource = summary;
            grdAmountCalc.DataBind();

            //========================Tax Calculation ==========================================================
            List<TaxDetails> objTax = ViewState["TaxDetails"] as List<TaxDetails>;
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

        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo("en-IN");
            ci.NumberFormat.CurrencySymbol = "₹";
            Thread.CurrentThread.CurrentCulture = ci;

            base.InitializeCulture();
        }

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
        public StateBag ReturnViewState()
        {
            return ViewState;
        }
        //public class SHASample
        //{
        //    public SHASample() { }
        //    public string GetHMACSHA256(string text, string key)
        //    {
        //        UTF8Encoding encoder = new UTF8Encoding();

        //        byte[] hashValue;
        //        byte[] keybyt = encoder.GetBytes(key);
        //        byte[] message = encoder.GetBytes(text);

        //        HMACSHA256 hashString = new HMACSHA256(keybyt);
        //        string hex = "";

        //        hashValue = hashString.ComputeHash(message);
        //        foreach (byte x in hashValue)
        //        {
        //            hex += String.Format("{0:x2}", x);
        //        }
        //        return hex;
        //    }
        //}
        protected void chkTerms_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTerms.Checked)
            {
                btnNext.Enabled = chkTerms.Checked;
            }
            else
            {
                btnNext.Enabled = false;
            }
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("Hotel_Booking_Preview.aspx?BackCnd=1", true);
        }
    }
}