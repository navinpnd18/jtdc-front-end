using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using proxyHotelBooking;

public partial class WebPortal_Payment_ConfirmAffilation : System.Web.UI.Page
{
    PaymentDetails objPay = new PaymentDetails();
    HotelBooking_BLLClient proxy = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                if (Request.QueryString["ProcessStatus"] == "Y")
                {
                    divMsg.InnerHtml = " <p>Your refund transaction is Sucessful.<br />Click on the following button for your printable voucher.</p>";
                    lblStatus.Text = "Sucess";
                }
                else
                {
                    divMsg.InnerHtml = " <p>Your refund transaction is Canceled.</p>";
                    lblStatus.Text = "Canceled";
                }
                string TranDate = Request.QueryString["TranDate"];
                string Year = TranDate.Substring(0, 4);
                string Month = TranDate.Substring(4, 2);
                string Day = TranDate.Substring(6, 2);
                lblApplicationNo.Text = Request.QueryString["BRefNo"];
                lblAmount.Text = Request.QueryString["Amt"];
                lblRefundAmount.Text = Request.QueryString["RAmt"];
                lblTransactionDate.Text = Day + "-" + Month + "-" + Year;
                lblTranNo.Text = Request.QueryString["TranNo"];
                lblRefundId.Text = Request.QueryString["RefundId"];
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }
    }

}