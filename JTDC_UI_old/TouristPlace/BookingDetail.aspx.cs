#region Page Info
//**********************************************************************************************
// File Name             : BookingDetail.aspx
// Description           : This page is displaying booking detail 
// Created by            : Subhashree Chinaray
// Created on            :  11/05/2016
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
using TourManagementSVC;
using System.ServiceModel;

public partial class TouristPlace_BookingDetail : System.Web.UI.Page
{
    #region Member Variable
    TourPackage objTourPackage = new TourPackage();
    List<TourPackage> ListTourPackage = new List<TourPackage>();
    List<Accomodation> listAcc = null;
   #endregion
#region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
                {
                    GetData();
                    FillPaymentDetails();
                    FillGridviewAccomo();
                }
    }

#endregion


    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblTaxType = (Label)e.Row.FindControl("lblTaxType");
            if (lblTaxType.Text == "Total Payable")
            {

                lblTaxType.Text = "Total Paid Amt.";

            }
        }


    }
    #region MemberFunction



    protected void FillPaymentDetails()
    {
        objTourPackage = new TourPackage();
        //ListTourPackage = new List<TourPackage>();
        List<TaxDetail> list = new List<TaxDetail>();
        try
        {

            objTourPackage.Action = "PD";
            objTourPackage.intBookingId = Convert.ToInt32(Request.QueryString["SId"]);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackageAmountDetail(objTourPackage);
            }
            ViewState["PaymentDetails"] = list;
            //txtCustomerName.Text = lstHotelBooking[0].CustomerName;
            //txtCustomerName.Enabled = false;
            grdPaymentDetails.DataSource = list;
            grdPaymentDetails.DataBind();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objTourPackage = null;
            ListTourPackage = null;
        }
    }



    protected void FillGridviewAccomo()
    {
        listAcc =new List<Accomodation>();
        objTourPackage = new TourPackage();
        objTourPackage.Action = "VBH";
        objTourPackage.intBookingId = Convert.ToInt32(Request.QueryString["SId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            listAcc = proxy.GetAccomodation(objTourPackage);
        }
        grvAccomm.DataSource = listAcc;
        grvAccomm.DataBind();

    }


    public void GetData()
    {

        try
        {

            objTourPackage.Action = "INV";
            objTourPackage.intBookingId = Convert.ToInt32(Request.QueryString["SId"]);
            List<TourPackage> list = new List<TourPackage>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackage(objTourPackage);
            }
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    lblInvNo.Text = item.vchInvoiceNo;
                    lblPkgNm.Text = item.PackageName;
                    lblBillAmnt.Value = item.numbaseAmt.ToString();

                    //lblFromTo.Text = item.FromDate + "    -To-    " + item.ToDate;
                    lblBilldt.Text = item.vchUpdatedOn;
                    lblbkgdt.Text = item.bookingDt;
                    lblName.Text = item.vchVisitorName;
                    lblMbl.Text = item.vchMobile;
                    lblEmailId.Text = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    lblcouple.Text = (item.CouplePackage == 1 ? "Yes" : "No");
                    lblAdult.Text = item.Inclusions;
                    lblChild.Text = item.Exclusions;
                    if (item.CouplePackage == 1)
                    {
                        lblChild.Visible = false;

                    }

                    else
                    {
                        lblChild.Visible = true;
                    }
                    if (item.FileId == 1)
                    {
                        lblExtraperson.Text = "Yes";
                        lblExtraPrice.Text = item.numbaseAmt.ToString();
                    }
                    else
                    {
                        lblExtraperson.Text = "No";
                    }
                    if (item.intCancelStatus == 1)
                    {
                        divCancl.Visible = true;
                        lblcancelsts.Text = "Cancelled";
                    }
                    else
                    {

                        divCancl.Visible = false;

                    }
                    lblpickup.Text = item.Location;
                    lblTransPorterNm.Text = item.HotelNm;
                    lblTrContactPrsn.Text = item.Destination;
                    lblTransporterAdd.Text = item.Departure;
                    lblTrMoble.Text = item.Particulars;
                    lblDriverNm.Text = item.vchDriverName;
                    lblDriverMbl.Text = item.vchMob;
                    lblVehicleNo.Text = item.vchVehicleNo;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }
    #endregion
}