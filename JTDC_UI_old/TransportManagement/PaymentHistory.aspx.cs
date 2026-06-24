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


    public partial class PaymentHistory : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        string message = string.Empty;
        string message2 = string.Empty;
        string strRetval = string.Empty;
        decimal totalAmount = 0;
        decimal Amount = 0;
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
                    GetData1();
                    FillGridview();
                }
            }
        }
        #endregion
        #region Member Function
        public void GetData1()
        {
            objMangeVehicle.Action = "VH";
            objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["SId"]);
            List<ManageVehicle> list = new List<ManageVehicle>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetBookingDtls(objMangeVehicle);
            }

            foreach (var item in list)
            {
                lblVisitorName.Text = item.VisitorName;
                lblMob.Text = item.VisitorMobile;
                lblAmt.Text = item.TotAmount.ToString();
                lbltkt.Text = item.TicketNo;

            }
        }
        protected void FillGridview()
        {
            objMangeVehicle.Action = "VH";
            objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["SId"]);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetBookingDtls(objMangeVehicle);
            }
            grdTransport.DataSource = ObjCat;
            grdTransport.DataBind();
        }
        #endregion
        protected void grdTransport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
           
            
             if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lbldebit = (Label)e.Row.FindControl("lblamt");
            if (lbldebit.Text.ToString().Trim() != "")
            {
                Amount = Decimal.Parse(lbldebit.Text);
                lbldebit.Text = Decimal.Parse(lbldebit.Text).ToString("N", new System.Globalization.CultureInfo("hi-IN", false));
            }
            totalAmount += Amount;
              }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Label lblTotaldebit = (Label)e.Row.FindControl("lbltotAmt");
                    lblTotaldebit.Text = totalAmount.ToString("N", new System.Globalization.CultureInfo("hi-IN", false));
                    lblTotaldebit.Font.Bold = true;
                }


               
          
        }
    }
