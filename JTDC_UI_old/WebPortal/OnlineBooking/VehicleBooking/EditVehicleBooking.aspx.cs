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



public partial class Booking_VehicleBooking : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    List<ManageVehicle> NewList = null;
    ManageVehicle newdetails = null;
    string message = string.Empty;
    string strRetval = string.Empty;
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
       

        if (!Page.IsPostBack)
        {
           
             
            txtPickupDate.Attributes.Add("readonly", "");
            txtEndTime.Attributes.Add("readonly", "");
            txtFrom.Attributes.Add("readonly", "");
            txtTo.Attributes.Add("readonly", "");
            txtPickupDate.Enabled = false;
            //txtEndTime.Enabled = false;
           
            GetData();
            GetTaxPrice();
        }

    }
    #endregion
    #region Member Function
    public void GetData()
    {
        if (!string.IsNullOrEmpty(Request.Form["bookingMode"]))
        {
            hdnBookingMode.Value = Request.Form["bookingMode"];

        }
        // Hide show header , footer  for Mobile and Web
        if (hdnBookingMode.Value == "3")
        {
            divFirst.Attributes.Remove("class");

            header1.Visible = false;
            footer1.Visible = false;
            navigation1.Visible = false;
            divUserNm.Visible = true;
            //txtEndTime.Enabled = false;
            divLoading.Visible = false;
            divClearFix.Visible = false;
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
            txtEndTime.Enabled = true;
            divLoading.Visible = true;
            divClearFix.Visible = true;


        }


       
        objMangeVehicle.Action = "S";
        objMangeVehicle.TicketNo = Request.Form["referanceNo"];
        objMangeVehicle.UserTypeId = Convert.ToInt32(Request.Form["userType"]);
        List<ManageVehicle> list = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            list = proxy.GetBookingDtls(objMangeVehicle);
            ViewState["Booking"] = list;
        }

        foreach (var item in list)
        {

           

            hdnBookingId.Value = item.BookingId.ToString();
            if (item.DiscountIn == 1)
            {
                lblDiscountIn.Text = "%";
            }
            else if (item.DiscountIn == 2)
            {
                lblDiscountIn.Text = "Rs";
            }
            else if (item.DiscountIn == 0)
            {
                lblDiscountIn.Text = "%";
            }
            lblDixPer.Text = item.DiscountValue.ToString("0.00");
            //lblTaxPer.Text = item.TaxPer.ToString();
            lblVisitorNm.Text = item.VisitorName;
            txtMobile.Text = item.VisitorMobile;
            txtEmail.Text = item.BookingRemarks;
            lblAddress.Text = item.VisitorAddress;
            txtFrom.Text = item.LocationFrom;
            txtTo.Text = item.LocationTo;
            txtPickupDate.Text = item.PickUpDate;
            txtEndTime.Text = item.PickUpTime;
            txtDuration.Text = item.EstimatedTime;
            txtDistance.Text = item.Distance;
            hdnUser.Value = item.TBookingId.ToString();
            lbltotBill.Text = item.TotAmount.ToString("0.00");
            lblDiscount.Text = item.Discounts.ToString("0.00");
            hdnAmt.Value = item.AfterDiscountAmt.ToString("0.00");
            //lblServiceTax.Text = item.ServiceTax.ToString();
            //lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
            hdnType.Value = item.NoOfSeats;
            hdnUserType.Value = item.UserTypeId.ToString();
            hdnDiscountPer.Value = item.DiscountValue.ToString("0.00");

            //Added by SubhashreeChinaray
            hdnTravelDurType.Value = item.intTrDurationType.ToString();
            if (hdnTravelDurType.Value == "1")
            {
                lblTravelDurType.Text = "Up to 4 hrs";
            }
            else if (hdnTravelDurType.Value == "2")
            {
                lblTravelDurType.Text = "Up to 8 hrs";
            }
            else
            {
                lblTravelDurType.Text = "";
            }

            //-------------------------------------------------
        }
    }
    private void GetTaxPrice()
    {
        objMangeVehicle = new ManageVehicle();
        ObjCat = new List<ManageVehicle>();
        try
        {
            objMangeVehicle.Action = "ZZZ";
            objMangeVehicle.AfterDiscountAmt = Convert.ToDecimal(hdnAmt.Value);
            objMangeVehicle.TotPaidAmt = Convert.ToDecimal(hdnPaid.Value);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjCat = proxy.GetBookingDtls(objMangeVehicle);
            }

            //ViewState["PaymentDetails"] = lstHotelBooking;
            ViewState["PaymentDetails"] = ObjCat;
            grdPaymentDetails.DataSource = ObjCat;
            grdPaymentDetails.DataBind();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objMangeVehicle = null;
            ObjCat = null;
        }
    }
    public StateBag ReturnViewState()
    {
        return ViewState;
    }
    protected string ValidateAll()
    {
        try
        {
            if (txtFrom.Text == string.Empty)
            {
                return txtFrom.ClientID + ";Please enter Location From !";
            }
            if (txtTo.Text == string.Empty)
            {
                return txtTo.ClientID + ";Please enter Location To !";
            }
            if (txtPickupDate.Text == string.Empty)
            {
                return txtPickupDate.ClientID + ";Please enter Pickup Date !";
            }
            if (txtEndTime.Text == string.Empty)
            {
                return txtEndTime.ClientID + ";Please enter Pickup Time !";
            }
            //if (txtDuration.Text == string.Empty)
            //{
            //    return txtDuration.ClientID + ";Please enter Estimated Duration !";
            //}
            //if (txtDistance.Text == string.Empty)
            //{
            //    return txtDistance.ClientID + ";Please enter Estimated Distance !";
            //}
            return "1";
        }
        catch { return txtFrom.ClientID + ";Sorry ! You can not add Booking Details !"; }
    }
    #endregion
    protected void btnNext_Click(object sender, EventArgs e)
    {
        objMangeVehicle.BookingId = Convert.ToInt32(hdnBookingId.Value);
        objMangeVehicle.CreatedBy = Convert.ToInt32(hdnUser.Value);
        objMangeVehicle.LocationFrom = txtFrom.Text;
        objMangeVehicle.LocationTo = txtTo.Text;
        objMangeVehicle.Distance = txtDistance.Text;
        objMangeVehicle.EstimatedTime = txtDuration.Text;
        objMangeVehicle.PickUpDate = txtPickupDate.Text;
        objMangeVehicle.PickUpTime = txtEndTime.Text;
        objMangeVehicle.VisitorMobile = txtMobile.Text;
        objMangeVehicle.VisitorEmail = txtEmail.Text;
        objMangeVehicle.VisitorName = lblVisitorNm.Text;
        objMangeVehicle.VisitorAddress = lblAddress.Text;
        ObjCat.Add(objMangeVehicle);
        ViewState.Add("NewList", ObjCat.ToArray());
        ManageVehicle[] newArray = (ManageVehicle[])ViewState["NewList"];

        List<ManageVehicle> newList = new List<ManageVehicle>(newArray);
        ViewState["NewList"] = newList;
        Server.Transfer("VehicleBooking.aspx", true);


        //string strRetval = string.Empty;
        //string RetValue = string.Empty;

        //try
        //{
        //    if ((strRetval = ValidateAll()) == "1")
        //    {
        //        objMangeVehicle.Action = "UB";
        //        objMangeVehicle.BookingId = Convert.ToInt32(hdnBookingId.Value);
        //        objMangeVehicle.CreatedBy = Convert.ToInt32(hdnUser.Value);
        //        objMangeVehicle.LocationFrom = txtFrom.Text;
        //        objMangeVehicle.LocationTo = txtTo.Text;
        //        objMangeVehicle.Distance = txtDistance.Text;
        //        objMangeVehicle.EstimatedTime = txtDuration.Text;
        //        objMangeVehicle.PickUpDate = txtPickupDate.Text;
        //        objMangeVehicle.PickUpTime = txtEndTime.Text;
        //        objMangeVehicle.TotAmount = Convert.ToDecimal(lbltotBill.Text);
        //        objMangeVehicle.VisitorMobile = txtMobile.Text;
        //        objMangeVehicle.VisitorEmail = txtEmail.Text;
        //        //objMangeVehicle.Discounts = Convert.ToDecimal(0.00);
        //        objMangeVehicle.DiscountAmt = Convert.ToDecimal(lblDiscount.Text);
        //        objMangeVehicle.AfterDiscountAmt = Convert.ToDecimal(lblAftrDisAmt.Text);
        //        objMangeVehicle.ServiceTax = Convert.ToDecimal(lblServiceTax.Text);
        //        objMangeVehicle.AfterServiceTaxAmt = Convert.ToDecimal(lblPaybleAmt.Text);
               
        //        using (TransportManagementClient proxy = new TransportManagementClient())
        //        {
        //            strRetval = proxy.AddBookingDetails(objMangeVehicle);
        //        }
        //        string[] rtnVal = new string[2];
        //        rtnVal = strRetval.Split(',');
        //        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
        //        if (rtnVal[0] == "2")
        //        {
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='VehicleBooking.aspx?Boking=" + hdnBookingId.Value + "&userType=" + Request.QueryString["userType"] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='EditVehicleBooking.aspx';", true);
        //        }

        //    }

        //    else
        //    {
        //        string[] outValues = strRetval.Split(';');
        //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
        //        outValues = null;
        //    }
        //}

        //catch (FaultException ex)
        //{
        //    objMangeVehicle = null; strRetval = null;
        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        //}
        //catch { objMangeVehicle = null; strRetval = null; }
        //finally { objMangeVehicle = null; }
    }

  
}