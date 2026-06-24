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
                if (Request.QueryString["AuthStatus"] == "0300")
                {
                    divMsg.InnerHtml = " <p>Your Transaction is Successful and is subject to the JTDC terms and conditions.<br />Click on the following button for your printable voucher.</p>";
                    lblStatus.Text = "Success";
                }
                else if (Request.QueryString["AuthStatus"] == "0399")
                {
                    divMsg.InnerHtml = " <p>Your Transaction is Canceled.</p>";
                    lblStatus.Text = "Canceled";
                }
                else if (Request.QueryString["AuthStatus"] == "NA")
                {
                    divMsg.InnerHtml = " <p>Your Transaction is Canceled.</p>";
                    lblStatus.Text = "Canceled";
                }
                else if (Request.QueryString["AuthStatus"] == "0002")
                {
                    divMsg.InnerHtml = " <p>Your Transaction is Pending.</p>";
                    lblStatus.Text = "Pending";
                }
                else if (Request.QueryString["AuthStatus"] == "0001")
                {
                    divMsg.InnerHtml = "<p>Your Transaction is Canceled.</p>";
                    lblStatus.Text = "Canceled";
                }
                lblApplicationNo.Text = Request.QueryString["AppNo"];
                lblAmount.Text = Request.QueryString["Amt"];
                lblTransactionDate.Text = Request.QueryString["TxnDate"];
                lblTranNo.Text = Request.QueryString["TranNo"];
                lblBankRefNo.Text = Request.QueryString["BankRefNo"];
                if (Request.QueryString["ServiceID"] == "5")
                {
                    tblDetails.Visible = false;
                }
                else
                {
                    tblDetails.Visible = true;
                    GetAffilationDetails();
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
                Response.End();
            }
        }
    }
    public void GetAffilationDetails()
    {
        objPay = new PaymentDetails();
        try
        {
            objPay.Action = "V";
            objPay.additionalInfo1=Request.QueryString["AppNo"].ToString();
            objPay.additionalInfo3 = Request.QueryString["ServiceID"].ToString();
            List<PaymentDetails> lstDetails = new List<PaymentDetails>();
            using (proxy = new HotelBooking_BLLClient())
            {
                lstDetails = proxy.GetAffilationUserDetails(objPay);
            }
            if (lstDetails.Count > 0)
            {
                if (Request.QueryString["ServiceID"] == "6")
                {
                    lblUnitName.Text = "Unit Name";
                }
                if (Request.QueryString["ServiceID"] == "7")
                {
                    lblUnitName.Text = "Transport  Name";
                }
                if (Request.QueryString["ServiceID"] == "8")
                {
                    lblUnitName.Text = "Agent Name";
                }
                lblName.Text = lstDetails[0].additionalInfo4;
                lblContactPerson.Text=lstDetails[0].additionalInfo5;
                lblMobile.Text=lstDetails[0].AdditionalInfo6;
                lblEmailId.Text = lstDetails[0].AdditionalInfo7;
                
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            Response.End();
        }
    }
}