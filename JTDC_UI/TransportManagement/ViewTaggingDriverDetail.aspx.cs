#region Page Info
//**********************************************************************************************
// File Name             : ViewTaggingDriverDetail.aspx.cs
// Description           : This page used View Driver Tagging detail
// Created by            : Subhashree Chinaray
// Created on            :  04/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// **********************************************************************************************'*****************
#endregion


using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;

public partial class TransportManagement_ViewTaggingDriverDetail : System.Web.UI.Page
{
    #region MemberFunction

    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region PageLoad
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
        objMangeVehicle.Action = "DT";
        objMangeVehicle.TicketNo = Request.QueryString["SId"].ToString();
       
        ObjCat = new List<ManageVehicle>();
        using (TransportManagementClient proxy = new TransportManagementClient())
        {
            ObjCat = proxy.ExploreVehicle(objMangeVehicle);
        }

        foreach (var item in ObjCat)
        {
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
            lblTicketNo.Text = item.TicketNo;
            //lblInvoiceNo.Text = item.TicketNo;
            lbltotBill.Text = item.TotAmount.ToString();
            lblDiscounts.Text = item.AfterDiscountAmt.ToString();
            lblServiceTax.Text = item.ServiceTax.ToString();
            lblPaybleAmt.Text = item.AfterServiceTaxAmt.ToString();
            lblDriverNm.Text = item.vchDriverName;
            lblMobile.Text = item.vchMob;
            lblVehicleNo.Text = item.vchVehicleNo;
        }
    }
    #endregion
}