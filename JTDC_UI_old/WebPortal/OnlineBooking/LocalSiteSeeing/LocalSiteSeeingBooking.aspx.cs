#region Page Info
//**********************************************************************************************
// File Name             :  LocalSiteSeeingBooking.aspx.cs
// Description           :  Preview of local site seeing booking
// Created by            :  Subhashree Chinaray
// Created on            :  26/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion



using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using System.Reflection;
using System.Configuration;
using TourManagementSVC;

public partial class WebPortal_OnlineBooking_Local_Site_Seeing_LocalSiteSeeingBooking : System.Web.UI.Page
{
    LocalSite objlocal = new LocalSite();
    string strRetval = string.Empty;
    string returnval = string.Empty;
    string message;

    string WebportalUrl = ConfigurationManager.AppSettings["WebportalHome"];


    protected void Page_Init(object sender, EventArgs e)
    {

        //Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
        //Response.Cache.SetNoStore();

        //Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
        //Response.Expires = -1500;
        //Response.CacheControl = "no-cache";
        //Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //Session.Abandon();

    }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {


            if (PreviousPage != null)
            {


                if (PreviousPageViewState != null)
                {

                    ViewState["PaymentDetails"] = PreviousPageViewState["PaymentDetails"];

                    ViewState["CurrentList"] = PreviousPageViewState["CurrentList"];
                    ViewState["Pricedetail"] = PreviousPageViewState["Pricedetail"];
                    hddnlocalPkgId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnlocalPkgId")).Value;
                    hddnintUserType.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnintUserType")).Value;
                    hddnintLevelDetailId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnintLevelDetailId")).Value;
                    hddnUserId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnUserId")).Value;
                    hddnvchBookingTypeId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnvchBookingTypeId")).Value;
                    //hdnPrice.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnPrice")).Value;
                    ViewState["VehicleDetail"] = PreviousPageViewState["VehicleDetail"];
                    ViewState["CurrentListPrice"] = PreviousPageViewState["CurrentListPrice"];
                    GetUserData();
                    GetLocalSiteSeeingData();
                    

                }

            }

        }
    }
    public void GetUserData()
    {

        try
        {

            lblVisitorNm.Text = ((TextBox)Page.PreviousPage.FindControl("txtVisitorNm")).Text;
            lblMbl.Text = ((TextBox)Page.PreviousPage.FindControl("txtMobile")).Text;
            lblEmailid.Text = ((TextBox)Page.PreviousPage.FindControl("txtEmail")).Text;
            lbladdress.Text = ((TextBox)Page.PreviousPage.FindControl("txtAddress")).Text;
            lblIdentityNm.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlIdentity")).SelectedItem.Text;
            lblIdentityNo.Text = ((TextBox)Page.PreviousPage.FindControl("txtIdentity")).Text;
            hdnIdentityId.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlIdentity")).SelectedValue;


            //lblnoofAdlt.Text = ((TextBox)Page.PreviousPage.FindControl("txtnoofAdult")).Text;
            //lblnoOfchild.Text = ((TextBox)Page.PreviousPage.FindControl("txtnoofchild")).Text;




        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }

    public void GetLocalSiteSeeingData()
    {

        try
        {

            lblPkgNm.Text = ((Label)Page.PreviousPage.FindControl("lblPkgNm")).Text;
            lblpkgIter.Text = ((Label)Page.PreviousPage.FindControl("lblpkgIter")).Text;
            lblvalidFrm.Text = ((Label)Page.PreviousPage.FindControl("lblvalidFrm")).Text;
            lblvalidTo.Text = ((Label)Page.PreviousPage.FindControl("lblvalidTo")).Text;
            lbldeptime.Text = ((Label)Page.PreviousPage.FindControl("lbldeptime")).Text;
            lblaritime.Text = ((Label)Page.PreviousPage.FindControl("lblaritime")).Text;
            lblbookingdt.Text = ((TextBox)Page.PreviousPage.FindControl("txtBookingdt")).Text;
            lblsnpt.Text = ((Label)Page.PreviousPage.FindControl("lblsnpt")).Text;
            //lbldesc.Text = ((Label)Page.PreviousPage.FindControl("lbldesc")).Text;
            //lblNoofPackage.Text = ((TextBox)Page.PreviousPage.FindControl("txtnoOfpkg")).Text;
  
            grdPaymentDetails.DataSource = ViewState["PaymentDetails"] as List<Vehicle>;
            grdPaymentDetails.DataBind();
            grvTarif.DataSource = ViewState["CurrentList"] as List<LocalSite>;
            grvTarif.DataBind();

            lblFoodPrice.Text = ((Label)Page.PreviousPage.FindControl("lblFoodPrice")).Text;
            lblRecreationPrice.Text = ((Label)Page.PreviousPage.FindControl("lblRecreationPrice")).Text;

            grdVehicle.DataSource = ViewState["VehicleDetail"] as List<LocalSite>;
            grdVehicle.DataBind();

            grdPrice.DataSource = (List<PackageDetail>)ViewState["CurrentListPrice"];
            grdPrice.DataBind();

            lblReceiverName.Text = ((TextBox)Page.PreviousPage.FindControl("txtReceiverName")).Text;
            lblReceAddress.Text = ((TextBox)Page.PreviousPage.FindControl("txtReceAddress")).Text;
            
            hdnStateId.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlState")).SelectedValue;
            if (hdnStateId.Value == "0")
            {
                lblStateNm.Text = "";
            }
            else
            {
                lblStateNm.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlState")).SelectedItem.Text;
            }
            lblReceivStateCode.Text = ((TextBox)Page.PreviousPage.FindControl("txtReceivStateCode")).Text;
            lblGSTIN.Text = ((TextBox)Page.PreviousPage.FindControl("txtGSTIN")).Text;
            lblPickUpId.Text = ((DropDownList)Page.PreviousPage.FindControl("ddlPickUp")).SelectedItem.Text;
            hdnPickUpId.Value = ((DropDownList)Page.PreviousPage.FindControl("ddlPickUp")).SelectedValue;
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
        catch (FaultException ex)
        {

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
       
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
            
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally 
        { 
            objlocal = null;
            strRetval = null;
        }

    }
    public StateBag ReturnViewState()
    {
        return ViewState;  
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
   

    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
       // List<LocalSite> lstPayment = (List<LocalSite>)ViewState["PaymentDetails"];

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblTaxType = (Label)e.Row.FindControl("lblTaxType");
            if (lblTaxType.Text == "Total Payable")
            {
                ViewState["TotalPayble"] = lblTaxType.Text;

            }
        }
    }

    protected void lnkBtn_Click(object sender, EventArgs e)
    {
        Response.Redirect(WebportalUrl);
    }
}