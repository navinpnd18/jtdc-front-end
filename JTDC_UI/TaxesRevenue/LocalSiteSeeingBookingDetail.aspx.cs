
#region Page Info
//****************************************************************************************************************
// File Name             : LocalSiteSeeingInvoice.aspx.cs
// Description           : This page View Local site seeing receipt
// Created by            :  Subhashree Chinaray
// Created on            :  01/06/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_Tour_LocalSitePackage,USP_JTDC_Tour_DynamicPayment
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
public partial class TaxesRevenue_LocalSiteSeeingBookingDetail : System.Web.UI.Page
{
    LocalSite objlocal = new LocalSite();
    List<LocalSite> list = new List<LocalSite>();
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Boking"] != null)
        {
            GetData();
            FillPaymentDetails();
            hdnBokingId.Value = Request.QueryString["Boking"];
            FillPassengerDetail();
        }

    }

    public void GetData()
    {

        try
        {
            objlocal = new LocalSite();
            list = new List<LocalSite>();
            objlocal.Action = "INVP";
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
                    lblMbl.Text = item.vchMobile;
                    lblEmailId.Text = item.vchEmailId;
                    lblAddress.Text = item.vchAddress;
                    lblnoofAdlt.Text = item.intNoofAdlt.ToString();
                    lblnoOfchild.Text = item.intNoofChlid.ToString();

                    lblInvNo.Text = item.vchInvoiceNo;
                    lblpackgNm.Text = item.PackageName;
                    lblbookingdt.Text = item.dtBookingDt;
                    lblNoofPackage.Text = item.intNoofPackgSelect.ToString();
                    lblpkgIter.Text = item.PackageName;
                    lbldeptime.Text = item.Dptime;
                    lblaritime.Text = item.Artime;
                    lblsnpt.Text = item.vchSnippet;
                    hdnbasicAmt.Value = item.numbaseAmt.ToString();
                    hdnCreatedOn.Value = item.vchcreatedOn;
                    lblTdate.Text = item.dtPayment;
                    lblTmessage.Text = item.vchFailedStatus;
                    lblTref.Text = item.vchbookingRef;
                    lblBnkRef.Text = item.vchChqueDDNo;
                    

                }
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
    protected void FillPaymentDetails()
    {
        TourPackage objtour = new TourPackage();
        List<TourPackage> listt = new List<TourPackage>();
        try
        {

            objtour.Action = "PDL";
            objtour.numbaseAmt = Convert.ToDecimal(hdnbasicAmt.Value);
            objtour.bookingDt = hdnCreatedOn.Value;
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listt = proxy.GetPaymentDynamic(objtour);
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
            objtour = null;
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
        List<TourPackage> lstPayment = (List<TourPackage>)ViewState["PaymentDetails"];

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