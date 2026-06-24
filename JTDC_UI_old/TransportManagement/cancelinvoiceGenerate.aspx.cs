using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;


    public partial class cancelinvoiceGenerate : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
                {
                  GetData();
                }
            }
        }
        #endregion
        #region Member Function
      
        public void GetData()
        {
            objMangeVehicle.Action = "NN";
            objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["SId"].ToString());
            //objMangeVehicle.BookingId = 2770;
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetBookingDtls(objMangeVehicle);
            }

            foreach (var item in ObjCat)
            {
                //lblTicketNo.Text = item.TicketNo;
                //lblInvoiceNo.Text = item.ReceiptNo;
                lblVisitorNm.Text = item.VisitorName;
                lblAddress.Text = item.VisitorAddress;
                lblMob.Text = item.VisitorMobile;
                lblFrom.Text = item.LocationFrom;
                lblTo.Text = item.LocationTo;
                lblPickUpDate.Text = item.PickUpDate;
                lblTime.Text = item.PickUpTime;
                lblTransporterNm.Text = item.TransporterName;
                lblContact.Text = item.ContactPerson;
                lbladds.Text = item.Address;
                lblContactNo.Text = item.MobileNo;
                //lblTotBillAmt.Text = item.TotAmount.ToString();
                //lblPaidAmt.Text = item.PayAmt;
                //lblDeductedAmt.Text = item.DiscountAmt.ToString();
                //lblRefundAmt.Text = item.AfterServiceTaxAmt.ToString();
                lblTotBillAmt.Text = item.TotAmount.ToString();
                lblDeductedAmt.Text = item.TaxPer.ToString();  //Deducted Amt
                lblPaidAmt.Text = item.Discounts.ToString(); //Paid Amount
                lblRefundAmt.Text = (item.TotAmount - (item.TaxPer + item.Discounts)).ToString();
            }
        }
        #endregion
    }
