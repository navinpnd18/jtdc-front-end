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


public partial class BookPayment_BusBooking : System.Web.UI.Page
{
    ManageBus objMangeBus = new ManageBus();
    List<ManageBus> ObjCat = new List<ManageBus>();
    string message = string.Empty;
    string strRetval = string.Empty;
    string WebportalUrl = ConfigurationManager.AppSettings["WebportalUrl"];
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!Page.IsPostBack)
        //{
        //    GetData();
        //    BindGrid();
        //}
        if (PreviousPage != null)
        {
            if (PreviousPageViewState != null)
            {

                //Label1.Text = PreviousPageViewState["Page1"].ToString();

                ViewState["Booking"] = PreviousPageViewState["Booking"];
                ViewState["NewList"] = PreviousPageViewState["NewList"];
                ViewState["CurrentList"] = PreviousPageViewState["CurrentList"];
                GetData();
                BindGrid();
            }
        }

    }
    #endregion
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
    public void GetData()
    {
        hdnBookingId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingId")).Value;
        lblVisitorNm.Text = ((TextBox)Page.PreviousPage.FindControl("txtVisitorNm")).Text;
        lblMobile.Text = ((TextBox)Page.PreviousPage.FindControl("txtMobile")).Text;
        lblEmail.Text = ((TextBox)Page.PreviousPage.FindControl("txtEmail")).Text;
        lblAddress.Text = ((TextBox)Page.PreviousPage.FindControl("txtAddress")).Text;
        lblFrom.Text = ((Label)Page.PreviousPage.FindControl("lblFrom")).Text;
        lblTo.Text = ((Label)Page.PreviousPage.FindControl("lblTo")).Text;
        txtDeparture.Text = ((Label)Page.PreviousPage.FindControl("txtDeparture")).Text;
        txtArrival.Text = ((Label)Page.PreviousPage.FindControl("txtArrival")).Text;
        lblBusNm.Text = ((Label)Page.PreviousPage.FindControl("lblBusNm")).Text;
        lblFare.Text = ((Label)Page.PreviousPage.FindControl("lblFare")).Text;
        lblDateJourny.Text = ((Label)Page.PreviousPage.FindControl("lblDateJourny")).Text;
        lblNoOfPerson.Text = ((Label)Page.PreviousPage.FindControl("lblNoOfPerson")).Text;
        lblDiscount.Text = ((Label)Page.PreviousPage.FindControl("lblDiscount")).Text;
        lblAftrDisAmt.Text = ((Label)Page.PreviousPage.FindControl("lblAftrDisAmt")).Text;
        lblServiceTax.Text = ((Label)Page.PreviousPage.FindControl("lblServiceTax")).Text;
        lblPaybleAmt.Text = ((Label)Page.PreviousPage.FindControl("lblPaybleAmt")).Text;
        hdnType.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnType")).Value;
        hdnUserType.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUserType")).Value;
        hdnDiscountPer.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnDiscountPer")).Value;
        hdnUser.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUser")).Value;
        lblDiscountIn.Text = ((Label)Page.PreviousPage.FindControl("lblDiscountIn")).Text;
        lblTaxPer.Text = ((Label)Page.PreviousPage.FindControl("lblTaxPer")).Text;
        lblDixPer.Text = ((Label)Page.PreviousPage.FindControl("lblDixPer")).Text;
        hdnSS.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnSS")).Value;
        //objMangeBus.Action = "BB";
        //objMangeBus.BookingId = Convert.ToInt32(Request.QueryString["Boking"]);
        //objMangeBus.UserType = Convert.ToInt32(Request.QueryString["userType"]);
        //List<ManageBus> list = new List<ManageBus>();
        //using (TransportManagementClient proxy = new TransportManagementClient())
        //{
        //    list = proxy.ViewBusBooking(objMangeBus);
        //}
        //foreach (var item in list)
        //{
        //    hdnBookingId.Value = item.BookingId.ToString();
        //    lblVisitorNm.Text = item.CustomerName;
        //    lblMobile.Text = item.CustomerMob;
        //    lblEmail.Text = item.CustomerMailId;
        //    lblAddress.Text = item.CustomerAddress;
        //    lblFrom.Text = item.RouteFrom;
        //    lblTo.Text = item.RouteTo;
        //    txtDeparture.Text = item.StartDeparture;
        //    txtArrival.Text = item.EndingArival;
        //    lblBusNm.Text = item.BusName;
        //    lblFare.Text = item.BusFare.ToString();
        //    lblDateJourny.Text = item.BookingDate;
        //    lblNoOfPerson.Text = item.SeatNos;
        //    lblDiscount.Text = item.Discount.ToString();
        //    lblAftrDisAmt.Text = item.AfterDiscountAmt.ToString();
        //    lblServiceTax.Text = item.ServiceTax.ToString();
        //    lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
        //}
    }
    public void BindGrid()
    {
        
        //objMangeBus.Action = "TT";
        //objMangeBus.BookingId = Convert.ToInt32(Request.QueryString["Boking"]);
        //List<ManageBus> list = new List<ManageBus>();
        //using (TransportManagementClient proxy = new TransportManagementClient())
        //{
        //    list = proxy.ViewBusBooking(objMangeBus);
        //}
        grvTarif.DataSource = ViewState["CurrentList"];
        grvTarif.DataBind();
    }
    protected void btnNext_Click(object sender, EventArgs e)
    {


        Server.Transfer("BusTermsCondition.aspx", true);
        //string strRetval = string.Empty;
        //string RetValue = string.Empty;

        //try
        //{
            //objMangeBus.BookingId = Convert.ToInt32(hdnBookingId.Value);
            //objMangeBus.Action = "UO";
            //objMangeBus.XMLSeat = (List<ManageBus>)ViewState["CurrentList"];
            //using (TransportManagementClient proxy = new TransportManagementClient())
            //{
            //    strRetval = proxy.AddBusBooking(objMangeBus);
            //}
            //string[] rtnVal = new string[2];
            //rtnVal = strRetval.Split(',');
            //message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

            //if (rtnVal[0] == "2")
            //{
            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='BusBooking.aspx?Boking=" + hdnBookingId.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='EditBusBooking.aspx';", true);
            //}
        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='BusTermsCondition.aspx?Boking=" + hdnBookingId.Value + "&Type=" + hdnType.Value + "&userType=" + Request.QueryString["userType"] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        //}

        //catch (FaultException ex)
        //{
        //    objMangeBus = null; strRetval = null;
        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        //}
        //catch { objMangeBus = null; strRetval = null; }
        //finally { objMangeBus = null; }
    }
    //protected void btnBack_Click(object sender, EventArgs e)
    //{
    //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='EditBusBooking.aspx?Boking=" + hdnBookingId.Value + "&userType=" + Request.QueryString["userType"] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
    //}
    protected void lnkBtn_Click(object sender, EventArgs e)
    {
        Response.Redirect("http://" + WebportalUrl + "home");
    }
}