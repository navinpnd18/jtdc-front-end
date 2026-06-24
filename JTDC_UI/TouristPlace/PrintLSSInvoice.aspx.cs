#region Page Info
//**********************************************************************************************
// File Name             : PrintLSSInvoice.aspx
// Description           : Local Site Seeing Invoice Print
// Created by            :  Subhashree Chinaray
// Created on            :  19/12/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_LSS_PICKUPPOINT,USP_JTDC_Tour_LocalSitePackage
// *********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using System.Configuration;
using System.ServiceModel;
public partial class TouristPlace_PrintLSSInvoice : System.Web.UI.Page
{
    LocalSite objlocal = new LocalSite();
    List<LocalSite> list = new List<LocalSite>();
    string StateNM = ConfigurationManager.AppSettings["StateNM"];
    string StateCode = ConfigurationManager.AppSettings["StateCode"];
    string JTDCGSTIN = ConfigurationManager.AppSettings["JTDCGSTIN"];
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Boking"] != null)
            {
                lblServicetaxNo.Text = "GST Identification Number (GSTIN): " + JTDCGSTIN;
                GetData();
                hdnBokingId.Value = Request.QueryString["Boking"];
                FillVehicleDetail();
                FillPassengerDetail();
                FillPaymentDetails();
            
            }


        }

    }


    public void GetData()
    {

        try
        {
            objlocal = new LocalSite();
            list = new List<LocalSite>();
            objlocal.Action = "INV";
            objlocal.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetPackage(objlocal);
            }
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    lblName.Text = item.vchVisitorName;
                    hdnMobile.Value = item.vchMobile;
                    hdnEmail.Value = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    lblInvNo.Text = item.vchInvoiceNo;
                    lblpackgNm.Text = item.PackageName;
                    //lblbookingdt.Text = item.dtBookingDt;
                    hdnbasicAmt.Value = item.numbaseAmt.ToString();
                    hdnCreatedOn.Value = item.vchcreatedOn;
                    lblMRNO.Text = item.vchMRNumber;
                    lblMRDt.Text = item.dtMRDt;
                    lblstate.Text = StateNM;
                    lblStateCode.Text = StateCode;
                    //******************************** Receiver  GSTIN Information ***********************************
                    lblRecvName.Text = item.vchReceiverName;
                    lblRecvAddress.Text = item.vchRecevierAddress;
                    lblGSTIN.Text = item.vchGSTIN;
                    lblRecvState.Text = item.BookingAvail;
                    lblRecvStateCode.Text = item.vchstatecode;
                    lblPickUp.Text = item.vchInclusion;
                    lblBookeddt.Text = item.dtBookingDt;
                    lblbkgdt.Text = item.ToDate;
                    lblModePay.Text = item.Iteration;
                    lblCardNo.Text = item.vchChqueDDNo;
                    lblBkgType.Text = item.Title;
                    lblBookingSts.Text = item.Name;
                    if (item.intCancelStatus == 1)
                    {
                        trCancel.Visible = true;
                    }
                    else
                    {
                        trCancel.Visible = false;
                    }

                }
                //SendMail(list[0].vchEmailId,list[0].vchInvoiceNo,list[0].PackageName);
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
    protected void FillVehicleDetail()
    {
        objlocal = new LocalSite();

        List<PackageDetail> listPkgDtl = new List<PackageDetail>();
        try
        {

            objlocal.Action = "VPD";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listPkgDtl = proxy.GetLSSVehiclePrice(objlocal);
            }

            grdVehicleDetails.DataSource = listPkgDtl;
            grdVehicleDetails.DataBind();
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }

        finally
        {
            objlocal = null;
            listPkgDtl = null;
        }
    }
    protected void FillPaymentDetails()
    {
        objlocal = new LocalSite();
        List<TaxDetail> listt = new List<TaxDetail>();
        try
        {

            objlocal.Action = "PLSS";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listt = proxy.GetLSSPrice(objlocal);
            }

            grdPaymentDetails.DataSource = listt;
            grdPaymentDetails.DataBind();
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }

        finally
        {
            objlocal = null;
            listt = null;
        }
    }

    protected void FillPassengerDetail()
    {
        objlocal = new LocalSite();
        list = new List<LocalSite>();
        try
        {

            objlocal.Action = "PSG";
            objlocal.intBookingId = Convert.ToInt32(hdnBokingId.Value);

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetPackage(objlocal);
            }

            grvTarif.DataSource = list;
            grvTarif.DataBind();
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }

        finally
        {
            objlocal = null;
            list = null;
        }
    }
    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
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