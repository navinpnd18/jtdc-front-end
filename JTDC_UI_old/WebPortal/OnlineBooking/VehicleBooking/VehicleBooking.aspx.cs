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
using System.Reflection;
using System.Configuration;
using System.Diagnostics;


public partial class Booking_VehicleBooking : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    string message = string.Empty;
    string strRetval = string.Empty;
    string WebportalUrl = ConfigurationManager.AppSettings["WebportalUrl"];
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        
        //if (!Page.IsPostBack)
        //{
        //    if (!string.IsNullOrEmpty(Request.QueryString["Boking"]))
        //    {
        //        GetData();
        //    }
        //}
        if (PreviousPage != null)
        {
            if (PreviousPageViewState != null)
            {

                //Label1.Text = PreviousPageViewState["Page1"].ToString();

                ViewState["Booking"] = PreviousPageViewState["Booking"];
                ViewState["NewList"] = PreviousPageViewState["NewList"];
                ViewState["PaymentDetails"] = PreviousPageViewState["PaymentDetails"];
                GetData();
            }
        }

    }
    #endregion
    #region Member Function
    public void GetData()
    {
        //objMangeVehicle.Action = "SP";
        //objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["Boking"]);
        //objMangeVehicle.UserTypeId = Convert.ToInt32(Request.QueryString["userType"]);
        //List<ManageVehicle> list = new List<ManageVehicle>();
        //using (TransportManagementClient proxy = new TransportManagementClient())
        //{
        //    list = proxy.GetBookingDtls(objMangeVehicle);
        //}

        //foreach (var item in list)
        //{
            //hdnBookingId.Value = item.BookingId.ToString();
            //lblVisitorNm.Text = item.VisitorName;
            //lblMobile.Text = item.VisitorMobile;
            //lblEmail.Text = item.BookingRemarks;
            //lblAddress.Text = item.Address;
            //lblFrom.Text = item.LocationFrom;
            //lblTo.Text = item.LocationTo;
            //lblPickUpDate.Text = item.PickUpDate;
            //lblPickUpTime.Text = item.PickUpTime;
            //lblDuration.Text = item.EstimatedTime;
            //lblDistance.Text = item.Distance;
            //hdnUser.Value = item.TBookingId.ToString();
            //lblCost.Text = item.TotAmount.ToString();
            //lbltotBill.Text = item.TotAmount.ToString();
            //lblDiscount.Text = item.Discounts.ToString();
            //lblAftrDisAmt.Text = item.AfterDiscountAmt.ToString();
            //lblServiceTax.Text = item.ServiceTax.ToString();
            //lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
            //hdnType.Value = item.NoOfSeats;
        ObjCat = new List<ManageVehicle>();
        //}
        hdnBookingMode.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingMode")).Value;

        if (hdnBookingMode.Value == "3")
        {
            header1.Visible = false;
            footer1.Visible = false;
            navigation1.Visible = false;
            lnkBtn.Visible = false;
            divFirst.Attributes.Remove("class");

        }
        else
        {
            header1.Visible = true;
            footer1.Visible = true;
            navigation1.Visible = true;
            lnkBtn.Visible = true;
           
        }


        hdnBookingId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingId")).Value;
        lblVisitorNm.Text = ((TextBox)Page.PreviousPage.FindControl("lblVisitorNm")).Text;
        lblMobile.Text = ((TextBox)Page.PreviousPage.FindControl("txtMobile")).Text;
        lblEmail.Text = ((TextBox)Page.PreviousPage.FindControl("txtEmail")).Text;
        lblAddress.Text = ((TextBox)Page.PreviousPage.FindControl("lblAddress")).Text;
        lblFrom.Text = ((TextBox)Page.PreviousPage.FindControl("txtFrom")).Text;
        lblTo.Text = ((TextBox)Page.PreviousPage.FindControl("txtTo")).Text;
        lblPickUpDate.Text = ((TextBox)Page.PreviousPage.FindControl("txtPickupDate")).Text;
        lblPickUpTime.Text = ((TextBox)Page.PreviousPage.FindControl("txtEndTime")).Text;
        lblDuration.Text = ((Label)Page.PreviousPage.FindControl("txtDuration")).Text;
        lblDistance.Text = ((Label)Page.PreviousPage.FindControl("txtDistance")).Text;
        //----Added by Subhashree Chinaray
        lblTravelDurType.Text = ((Label)Page.PreviousPage.FindControl("lblTravelDurType")).Text;
        hdnTravelDurType.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnTravelDurType")).Value;

        hdnUser.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUser")).Value;
        //lblCost.Text = ((Label)Page.PreviousPage.FindControl("lblPaybleAmt")).Text;
        lbltotBill.Text = ((Label)Page.PreviousPage.FindControl("lbltotBill")).Text;
        lblDiscount.Text = ((Label)Page.PreviousPage.FindControl("lblDiscount")).Text;
        //lblAftrDisAmt.Text = ((Label)Page.PreviousPage.FindControl("lblAftrDisAmt")).Text;
        //lblServiceTax.Text = ((Label)Page.PreviousPage.FindControl("lblServiceTax")).Text;
        //lblPaybleAmt.Text = ((Label)Page.PreviousPage.FindControl("lblPaybleAmt")).Text;
        hdnType.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnType")).Value;
        lblDiscountIn.Text = ((Label)Page.PreviousPage.FindControl("lblDiscountIn")).Text;
        hdnDiscountPer.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnDiscountPer")).Value;
        hdnUserType.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUserType")).Value;
        //lblTaxPer.Text = ((Label)Page.PreviousPage.FindControl("lblTaxPer")).Text;
        lblDixPer.Text = ((Label)Page.PreviousPage.FindControl("lblDixPer")).Text;
        //ObjCat = ViewState["PaymentDetails"];
        grdPaymentDetails.DataSource = ViewState["PaymentDetails"];
        grdPaymentDetails.DataBind();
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
    #endregion
    protected void btnNext_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;

        try
        {

            //objMangeVehicle.Action = "UB";
            //objMangeVehicle.BookingId = Convert.ToInt32(hdnBookingId.Value);
            //objMangeVehicle.CreatedBy = Convert.ToInt32(hdnUser.Value);
            //using (TransportManagementClient proxy = new TransportManagementClient())
            //{
            //    strRetval = proxy.AddBookingDetails(objMangeVehicle);
            //}
            //string[] rtnVal = new string[2];
            //rtnVal = strRetval.Split(',');
            //message = CustomClass.CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='TermsCondition.aspx?Boking=" + hdnBookingId.Value + "&Type=" + hdnType.Value + "&userType=" + Request.QueryString["userType"] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
            Server.Transfer("TermsCondition.aspx", true);

        }

        catch (FaultException ex)
        {
            objMangeVehicle = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }
    //protected void btnBack_Click(object sender, EventArgs e)
    //{
    //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='EditVehicleBooking.aspx?Boking=" + hdnBookingId.Value + "&userType=" + Request.QueryString["userType"] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
    //}
    protected void lnkBtn_Click(object sender, EventArgs e)
    {
       
            Response.Redirect("http://" + WebportalUrl + "home");
        
    }
}