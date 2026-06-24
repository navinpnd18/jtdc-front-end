#region Page Info
//**********************************************************************************************
// File Name             :  TourpackageBooking.aspx
// Description           :  Preview of tour package booking
// Created by            :  Subhashree Chinaray
// Created on            :  21/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_TourPackage,USP_JTDC_TOUR_PACKAGEDETAILS
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using UserRegistrationSVC;
using PropertyManagement;
using System.ServiceModel;
using System.Reflection;
using System.Configuration;


public partial class TourpackageBooking : System.Web.UI.Page
{
    UserRegistration objuser = new UserRegistration();
    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    ManageProperty objMng = new ManageProperty();
    List<ManageProperty> listP = new List<ManageProperty>();
    string strRetval = string.Empty;
    string returnval = string.Empty;
    string message;
    string WebportalUrl = ConfigurationManager.AppSettings["PHPWebsiteUrl"];


    protected void Page_Init(object sender, EventArgs e)
    {

        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
        Response.Cache.SetNoStore();

        Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
        Response.Expires = -1500;
        Response.CacheControl = "no-cache";
        Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //Session.Abandon();

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Backcnd"] != "1")
            {

                if (PreviousPage != null)
                {


                    if (PreviousPageViewState != null)
                    {

                        ViewState["Accomo"] = PreviousPageViewState["Accomo"];
                        ViewState["Iternary"] = PreviousPageViewState["Iternary"];
                        ViewState["Price"] = PreviousPageViewState["Price"];
                        ViewState["Vehicle"] = PreviousPageViewState["Vehicle"];
                        ViewState["PaymentDetails"] = PreviousPageViewState["PaymentDetails"];
                        ViewState["CurrentList"] = PreviousPageViewState["CurrentList"];
                        hdnTourPkgId.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlPackage")).SelectedValue;
                        GetUserData();
                        GetTourData();
                        GetData();

                    }
                }
            }
            else
            {
                GetBackButtonDetails();
            }

        }

    }

    protected void GetBackButtonDetails()
    {
        if (PreviousPage != null)
        {
            if (PreviousPageViewState != null)
            {
                hdnBookingId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingId")).Value;
                hdnLevelDetlId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnLevelDetlId")).Value;
                hdnUserId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUserId")).Value;
                hdnTourPkgId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnTourPkgId")).Value;
                hdnBookingdt.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingdt")).Value;
                hdnvchTypeId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnvchTypeId")).Value;
              
                lblVisitorNm.Text = ((Label)Page.PreviousPage.FindControl("lblVisitorNm")).Text;
                lblAddress.Text = ((Label)Page.PreviousPage.FindControl("lblAddress")).Text;
                lblMobile.Text = ((TextBox)Page.PreviousPage.FindControl("txtMobile")).Text;
                lblEmail.Text = ((TextBox)Page.PreviousPage.FindControl("txtEmail")).Text;
                hdnPickUp.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnPickUp")).Value;
                lblPick.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnPickUpName")).Value;
                lblbkgdt.Text = hdnBookingdt.Value;
                lblPackageName.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnPackageName")).Value;
                hdnPriceID.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnPriceID")).Value;
                //lblAdult.Text = ((Label)Page.PreviousPage.FindControl("lblAdult")).Text;
                //lblChild.Text = ((Label)Page.PreviousPage.FindControl("lblChild")).Text;
                hdnExtraPrice.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnExtraPrice")).Value;
                hdnNoofAdult.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnNoofAdult")).Value;
                hdnNoofChild.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnNoofChild")).Value;


                lblIdentityNM.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlIdentity")).SelectedItem.Text;
                hdnIdentId.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlIdentity")).SelectedValue;
                lblIdentity.Text = ((TextBox)Page.PreviousPage.FindControl("txtIdentity")).Text;

                ViewState["Accomo"] = PreviousPageViewState["Accomo"];
                ViewState["Iternary"] = PreviousPageViewState["Iternary"];
                ViewState["Price"] = PreviousPageViewState["Price"];
                ViewState["Vehicle"] = PreviousPageViewState["Vehicle"];
                ViewState["PaymentDetails"] = PreviousPageViewState["PaymentDetails"];
                ViewState["CurrentList"] = PreviousPageViewState["CurrentList"];
                grvAccomm.DataSource = ViewState["Accomo"] as List<Accomodation>;
                grvAccomm.DataBind();

                //grvItinerary.DataSource = ViewState["Iternary"] as List<Itinerary>;
                //grvItinerary.DataBind();
                grdPrice.DataSource = ViewState["CurrentList"] as List<PackageDetail>;
                grdPrice.DataBind();



                grdVehicle.DataSource = ViewState["Vehicle"] as List<Vehicle>;
                grdVehicle.DataBind();

                grdPaymentDetails.DataSource = ViewState["PaymentDetails"] as List<Vehicle>;
                grdPaymentDetails.DataBind();
            }
        }
    }
    public void GetData()
    {

        try
        {
            //lbltotBill.Text = ((Label)Page.PreviousPage.FindControl("lbltotBill")).Text;
            //lblDicPer.Text = ((Label)Page.PreviousPage.FindControl("lblDicPer")).Text;
            //lblDiscount.Text = ((Label)Page.PreviousPage.FindControl("lblDiscount")).Text;
            //lblAftrDisAmt.Text = ((Label)Page.PreviousPage.FindControl("lblAftrDisAmt")).Text;
            //lblLuxuryTax.Text = ((Label)Page.PreviousPage.FindControl("lblLuxuryTax")).Text;
            //lblServiceTax.Text = ((Label)Page.PreviousPage.FindControl("lblServiceTax")).Text;
            //lblPaybleAmt.Text = ((Label)Page.PreviousPage.FindControl("lblPaybleAmt")).Text;

            hdnBookingdt.Value = ((TextBox)Page.PreviousPage.FindControl("txtBookingdt")).Text;
            hdnUserId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnUserId")).Value;
            hdnTourPkgId.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlPackage")).SelectedValue;
            hdnLevelDetlId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnintLevelDetailId")).Value;
            lblbkgdt.Text = hdnBookingdt.Value;
            lblPick.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlPickUp")).SelectedItem.Text;
            hdnPickUp.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlPickUp")).SelectedValue;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }

    public void GetUserData()
    {

        try
        {

            lblVisitorNm.Text = ((TextBox)Page.PreviousPage.FindControl("txtVisitorNm")).Text;
            lblMobile.Text = ((TextBox)Page.PreviousPage.FindControl("txtMobile")).Text;
            lblEmail.Text = ((TextBox)Page.PreviousPage.FindControl("txtEmail")).Text;
            lblAddress.Text = ((TextBox)Page.PreviousPage.FindControl("txtAddress")).Text;

            //----------------------Receiver Details----------------------
            lblReceiverName.Text = ((TextBox)Page.PreviousPage.FindControl("txtReceiverName")).Text;
            lblReceAddress.Text = ((TextBox)Page.PreviousPage.FindControl("txtReceAddress")).Text;
            if (((DropDownList)Page.PreviousPage.FindControl("ddlState")).SelectedValue == "0")
            {
                lblState.Text = string.Empty;
            }
            else
            {
                lblState.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlState")).SelectedItem.Text;
            }
            
            hdnRecvStateId.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlState")).SelectedValue;
            lblReceivStateCode.Text = ((TextBox)Page.PreviousPage.FindControl("txtReceivStateCode")).Text;
            lblGSTIN.Text = ((TextBox)Page.PreviousPage.FindControl("txtGSTIN")).Text;
            if (((CheckBox)Page.PreviousPage.FindControl("chkGST")).Checked)
            {
                divGst.Visible = true;
                hdnGst.Value = "1";// Use in case of bus
            }
            else
            {
                divGst.Visible = false;
                hdnGst.Value = "0";// Use in case of bus
            }


        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }

    public void GetTourData()
    {

        try
        {
            hdnvchTypeId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnvchTypeId")).Value;
            lblPackageName.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlPackage")).SelectedItem.Text;
            hdnPriceID.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlprice")).SelectedValue;
            //lblAdult.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlAdult")).SelectedValue;
            //lblChild.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlChild")).SelectedValue;
            hdnExtraPrice.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnExtraPrice")).Value;
            hdnNoofAdult.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnNoofAdult")).Value;
            hdnNoofChild.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnNoofChild")).Value;

            lblIdentityNM.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlIdentity")).SelectedItem.Text;
            hdnIdentId.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlIdentity")).SelectedValue;
            lblIdentity.Text = ((TextBox)Page.PreviousPage.FindControl("txtIdentity")).Text;

            grvAccomm.DataSource = ViewState["Accomo"] as List<Accomodation>;
            grvAccomm.DataBind();

            //grvItinerary.DataSource = ViewState["Iternary"] as List<Itinerary>;
            //grvItinerary.DataBind();

            grdPrice.DataSource = ViewState["CurrentList"] as List<PackageDetail>;
            grdPrice.DataBind();
           
            grdVehicle.DataSource = ViewState["Vehicle"] as List<Vehicle>;
            grdVehicle.DataBind();

            if (grdVehicle.Rows.Count ==0)
            {
                hVehicle.Visible = false;

            }
            else
            {
                hVehicle.Visible = true;
            }
            

            grdPaymentDetails.DataSource = ViewState["PaymentDetails"] as List<Vehicle>;
            grdPaymentDetails.DataBind();

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }


    protected void btnBack_Click(object sender, EventArgs e)
    {
        Server.Transfer("EditTourpackageBooking.aspx?Back=1", true);
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;

        try
        {
            Server.Transfer("TermsCondition.aspx", true);
        }

        catch (FaultException ex)
        {
            objtour = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch { objtour = null; strRetval = null; }
        finally { objtour = null; }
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
    protected void lnkBtn_Click(object sender, EventArgs e)
    {
        Response.Redirect(WebportalUrl); 
    }
    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //List<TourPackage> lstPayment = (List<TourPackage>)ViewState["PaymentDetails"];

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblTaxType = (Label)e.Row.FindControl("lblTaxType");
            if (lblTaxType.Text == "Total Payable")
            {
                ViewState["TotalPayble"] = lblTaxType.Text;

            }
        }
    }
}
