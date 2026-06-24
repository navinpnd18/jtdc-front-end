using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using proxyHotelBooking;
using HotelManagement;
public partial class WebPortal_OnlineBooking_HotelBooking_HotelConfirmationPrintReceipt : System.Web.UI.Page
{
    #region Objects and Variables

    List<PaymentDetails> objPayment = null;
    HotelBooking_BLLClient proxy = null;
    HotelBook objBooking = null;

    string msg = null;
    decimal lgTots = 0;
    bool smsFlag = true;
    bool mailFlag = true;
    private int pageSize = 10;
    private int pageIndex = 1;
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {

                objBooking = new HotelBook();
                //objBooking.intPaymentId = Convert.ToInt16(((HiddenField)Page.PreviousPage.FindControl("HiddenField1")).Value);
                //objBooking.BookingRefNo = ((HiddenField)Page.PreviousPage.FindControl("HiddenField2")).Value;
                objBooking.intPaymentId = Convert.ToInt16(Request.Form["PaymentId"]);
                objBooking.BookingRefNo = Request.Form["BrefNo"];
                lblBookingNo.Text = objBooking.BookingRefNo;

                using (proxy = new HotelBooking_BLLClient())
                {

                    objPayment = proxy.GetPaymentDetails(Convert.ToInt32(objBooking.intPaymentId));
                }
                hdnPropertyID.Value = objPayment[0].intPaymentId.ToString();
                hdnBookingId.Value = objPayment[0].intBookingId.ToString();
                lblCustomerAddress.Text = objPayment[0].Addresss;
                lblCustomerNm.Text = objPayment[0].VisitorName;
                lblIdentityType.Text = objPayment[0].additionalInfo1;
                lblIdentityNo.Text = objPayment[0].IdentityNo;
                lblEmailID.Text = objPayment[0].userEMailID;
                lblMobNo.Text = objPayment[0].userMobileNumber;
                lblStatus.Text = objPayment[0].strPaymentStatus;
                lblTranNo.Text = objPayment[0].strTransactinNo;
                lblBankRefNo.Text = objPayment[0].strReferenceNo;
                lblHotelName.Text = objPayment[0].strAttribute2;
                lblHotelMobileNo.Text = objPayment[0].Mobile;
                lblBookingDt.Text = objPayment[0].TxnDate;
                lblCheckIndt.Text = objPayment[0].strAttribute3.ToString();
                lblCheckOutdt.Text = objPayment[0].strAttribute4.ToString();
                HdnNoofRoom.Value = objPayment[0].strAttribute5.ToString();
                hdnRoomType.Value = objPayment[0].strAttribute1.ToString();
                hdnHtlManagerMail.Value = objPayment[0].additionalInfo4.ToString();
                grdRoomDetails.DataSource = objPayment;
                grdRoomDetails.DataBind();
                 if (objPayment.Count > 0)
                {
                    List<PaymentDetails> lstresult = objPayment.GroupBy(l => l.RoomID).Select(cl => new PaymentDetails
                    {
                        //NoofBooking = cl.First().NoofBooking,
                        //TotalNoOfRoom = cl.First().TotalNoOfRoom,
                        TotalAmt = cl.First().TotalAmt
                    }).ToList();

                    lgTots = lstresult.AsEnumerable().Sum(row => row.TotalAmt);
                    Label lblTotAmount = (Label)grdRoomDetails.FooterRow.FindControl("lblTotAmount");
                    lblTotAmount.Text = lgTots.ToString("0.00");
                    hdnAmount.Value = lgTots.ToString("0.00");

                }
                GetTaxAmount();
                hdnAmountPaid.Value = (Convert.ToDecimal(hdnAmount.Value) + objPayment[0].Amount).ToString();
                //if (Request.QueryString["AuthStatus"] == "0300")
                //{
                //    divMsg.InnerHtml = " <p>Thank you for your booking.<br />Your booking is CONFIRMED and is subject to the booking terms and conditions.<br />Click on the following button for your printable voucher.</p>";
                //}
                //else if (Request.QueryString["AuthStatus"] == "0399")
                //{
                //    divMsg.InnerHtml = " <p>Your Transaction is Canceled.</p>";
                //}
                //else if (Request.QueryString["AuthStatus"] == "NA")
                //{
                //    divMsg.InnerHtml = " <p>Your Transaction is Canceled.</p>";
                //}
                //else if (Request.QueryString["AuthStatus"] == "0002")
                //{
                //    divMsg.InnerHtml = " <p>Thank you for your booking.<br />Your Transaction is Pending.</p>";
                //}
                //else if (Request.QueryString["AuthStatus"] == "0001")
                //{
                //    divMsg.InnerHtml = "<p>Your Transaction is Canceled.</p>";
                //}
                if (msg == "59")
                    throw new Exception("Error Occured from DB.");


            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }

        }

    }
    #endregion

    #region Member Function
    protected void GetTaxAmount()
    {
       OfflineHotelBooking  objHotelBooking = new OfflineHotelBooking();
       List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.Action = "OBH";
            objHotelBooking.BookingID = Convert.ToInt32(hdnBookingId.Value);
            //objHotelBooking.PropertyID = Convert.ToInt32(hdnPropertyID.Value);
            objHotelBooking.Amount = Convert.ToDecimal(hdnAmount.Value == "" ? "0.00" : hdnAmount.Value);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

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

    #region Grid Row dataBound
    protected void grdRoomDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
    //        Label lblAmount = (Label)e.Row.FindControl("lblAmount");

    //        lgTots = lgTots + Convert.ToDecimal(lblAmount.Text);

    //    }
    //    if (e.Row.RowType == DataControlRowType.Footer)
    //    {
    //        Label lblTotAmount = (Label)e.Row.FindControl("lblTotAmount");
    //        lblTotAmount.Text = lgTots.ToString("0.00");
    //        hdnAmount.Value = lgTots.ToString("0.00");
    //    }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[10].Text == "0" || e.Row.Cells[10].Text == "")
            {
                grdRoomDetails.Columns[9].Visible = false;
                grdRoomDetails.Columns[10].Visible = false;
                grdRoomDetails.Columns[11].Visible = false;

            }
            else
            {
                grdRoomDetails.Columns[9].Visible = true;
                grdRoomDetails.Columns[10].Visible = true;
                grdRoomDetails.Columns[11].Visible = true;
            }
        }
    }
    #endregion
}