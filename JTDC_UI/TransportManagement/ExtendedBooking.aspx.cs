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



public partial class ExtendedBooking : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        TransporterRegd objTransporterRegd = new TransporterRegd();
        List<TransporterRegd> ObjList = new List<TransporterRegd>();
        string message = string.Empty;
        string message2 = string.Empty;
        string strRetval = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //this.Form.DefaultFocus = txtIssueDate.ClientID;
                this.Form.DefaultButton = btnCancel.UniqueID;
                div1.Visible = false;
                txtIssueDate.Attributes.Add("readonly", "");
                txtPickUpTime.Attributes.Add("readonly", "");
                int dept = Convert.ToInt32(Session["DeptId"]);
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                }
            }
        }
        #endregion
        #region Member Function
        
        public void GetData()
        {
            
            objMangeVehicle.Action = "LLL";
            //objMangeVehicle.TicketNo = txtTickt.Text;
            objMangeVehicle.BookingId =Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            List<ManageVehicle> list = new List<ManageVehicle>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetBookingDtls(objMangeVehicle);
            }

            foreach (var item in list)
            {
                div1.Visible = true;
                hdnId.Value = item.BookingId.ToString();
                lblVisitorName.Text = item.VisitorName;
                lblAddress.Text = item.VisitorAddress;
                lblMob.Text = item.VisitorMobile;
                lblFrom.Text = item.LocationFrom;
                lblTo.Text = item.LocationTo;
                lblPickUpDate.Text = item.PickUpDate;
                lblTime.Text = item.PickUpTime;
                lblTicketNo.Text = item.TicketNo;
                hdnPickUpDate.Value = item.PickUpDate;
                hdnType.Value = item.VehicleTariffType.ToString();
                lblTrns.Text = item.TransporterName;
                lblContact.Text = item.ContactPerson;
                lblMbl.Text = item.MobileNo;
                lblAdds.Text = item.Address;
            }
        }
        private void Add()
        {
            try
            {
                objMangeVehicle.Action = "EEE";
                objMangeVehicle.BookingId = Convert.ToInt32(hdnId.Value);
                objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objMangeVehicle.PickUpDate = txtIssueDate.Text;
                objMangeVehicle.PickUpTime = txtPickUpTime.Text;
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    strRetval = proxy.AddBookingDetails(objMangeVehicle);
                }
                string[] rtnVal1 = new string[5];
                rtnVal1 = strRetval.Split('/');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal1[0])) + "Your Ticket No. is " + rtnVal1[1];
                string id = hdnId.Value;

                if (rtnVal1[2] == "2")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ExtendedPrintTicket.aspx?SId=" + rtnVal1[1] + "&OldTicketNo=" + lblTicketNo.Text + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');OpenPopupNew1('" + HttpUtility.UrlEncode(id) + "');", true);//;
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='MakePayment.aspx?TKT=" + rtnVal1[1] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                }
            }


            catch { objMangeVehicle = null; strRetval = null; }
            finally { objMangeVehicle = null; }
          
        }
        #endregion
        protected void Submit_Click(object sender, EventArgs e)
        {
            GetData(); 
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
           Add();
        }
    }
