#region Page Info
//**********************************************************************************************
// File Name             :  PaymentGateway.aspx
// Description           :  Intermediate page for payment getway
// Created by            :  Subhashree Chinaray
// Created on            :  10/04/2016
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

public partial class WebPortal_OnlineBooking_TourPackageBooking_PaymentGateway : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hdnBoking.Value = Session["bookingID"].ToString();
            hdnintLevelDetailId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnLevelDetlId")).Value;
            hdnRegistrationId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUserId")).Value;
            hdnTourPkgId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnTourPkgId")).Value;
            hdnPickUp.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnPickUp")).Value;
            hdnBoking.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingId")).Value;
            string script = "$(document).ready(function () { $('[id*=btnSubmit]').click(); });";
            ClientScript.RegisterStartupScript(this.GetType(), "load", script, true);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        // Add Fake Delay to simulate long running process.
        System.Threading.Thread.Sleep(6000);
        Server.Transfer("ConfirmationTourPackageBooking.aspx", true);
    }
    public StateBag ReturnViewState()
    {
        return ViewState;
    }
}