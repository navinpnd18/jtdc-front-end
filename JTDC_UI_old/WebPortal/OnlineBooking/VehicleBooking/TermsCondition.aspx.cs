using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Configuration;
using TaxRevenue;
using System.IO;
using System.Security.Cryptography;
using System.Text;



public partial class Booking_TermsCondition : System.Web.UI.Page
{
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCat = new List<ManageVehicle>();
    List<CancellationPolicy> lstCanPolicy = new List<CancellationPolicy>();
    CancellationPolicy objCanPlicy = new CancellationPolicy();
    List<ChildBooking> lstCb;
    string message = string.Empty;
    string strRetval = string.Empty;
    string WebportalUrl = ConfigurationManager.AppSettings["WebportalUrl"];
    //string strRTNDMFurl = ConfigurationSettings.AppSettings["strRDMFPMS"];

    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            aacTerms.HRef = "http://" + WebportalUrl + "content/terms";
            aacPrivecy.HRef = "http://" + WebportalUrl + "content/policy";
            FillGridview();
            FillGridview1();
            if (PreviousPage != null)
            {
                if (PreviousPageViewState != null)
                {
                    ViewState["Booking"] = PreviousPageViewState["Booking"];
                    ViewState["NewList"] = PreviousPageViewState["NewList"];
                    ViewState["PaymentDetails"] = PreviousPageViewState["PaymentDetails"];
                }
            }
            hdnBookingMode.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingMode")).Value;
            if (hdnBookingMode.Value == "3")
            {
                header1.Visible = false;
                footer1.Visible = false;
                navigation1.Visible = false;
                divFirst.Attributes.Remove("class");

            }
            else
            {
                header1.Visible = true;
                footer1.Visible = true;
                navigation1.Visible = true;

            }

            hdnBookingId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingId")).Value;
            hdnUser.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUser")).Value;
            hdnLocationFrom.Value = ((Label)Page.PreviousPage.FindControl("lblFrom")).Text;
            hdnLocationTo.Value = ((Label)Page.PreviousPage.FindControl("lblTo")).Text;
            hdnDistance.Value = ((Label)Page.PreviousPage.FindControl("lblDistance")).Text;
            hdnEstimatedTime.Value = ((Label)Page.PreviousPage.FindControl("lblDuration")).Text;
            hdnPickUpDate.Value = ((Label)Page.PreviousPage.FindControl("lblPickUpDate")).Text;
            hdnPickUpTime.Value = ((Label)Page.PreviousPage.FindControl("lblPickUpTime")).Text;
            hdnVisitorMobile.Value = ((Label)Page.PreviousPage.FindControl("lblMobile")).Text;
            hdnVisitorEmail.Value = ((Label)Page.PreviousPage.FindControl("lblEmail")).Text;
            hdnTotAmount.Value = ((Label)Page.PreviousPage.FindControl("lbltotBill")).Text;
            hdnDiscountAmt.Value = ((Label)Page.PreviousPage.FindControl("lblDiscount")).Text;
            //hdnAfterDiscountAmt.Value = ((Label)Page.PreviousPage.FindControl("lblAftrDisAmt")).Text;
            //hdnServiceTax.Value = ((Label)Page.PreviousPage.FindControl("lblServiceTax")).Text;
            //hdnAfterServiceTaxAmt.Value = ((Label)Page.PreviousPage.FindControl("lblPaybleAmt")).Text;
            hdnDiscountIn.Value = ((Label)Page.PreviousPage.FindControl("lblDiscountIn")).Text;
            hdnDiscountPer.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnDiscountPer")).Value;
            hdnUserType.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUserType")).Value;
            hdnVisitorNm.Value = ((Label)Page.PreviousPage.FindControl("lblVisitorNm")).Text;
            hdnAddrs.Value = ((Label)Page.PreviousPage.FindControl("lblAddress")).Text;
            hdnTravelDurType.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnTravelDurType")).Value;

        }

    }
    #endregion
    #region Member Function
    protected void FillGridview()
    {
        objCanPlicy.Action = "V";
        objCanPlicy.BookingCategoryID = 2;
        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        {
            lstCanPolicy = proxy.ViewCancellationPolicy(objCanPlicy);
        }
        grdTransport.DataSource = lstCanPolicy;
        grdTransport.DataBind();
    }
    protected void FillGridview1()
    {
        ChildBooking enCb = new ChildBooking();
        lstCb = new List<ChildBooking>();
        try
        {
            enCb.Action = "V";
            enCb.BookingCatId = 2;
            using (TaxRevenueClient tc = new TaxRevenueClient())
            {
                lstCb = tc.ViewChildBookingPol(enCb);
            }
            gvChildPol.DataSource = lstCb;
            gvChildPol.DataBind();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            enCb = null;
            lstCb = null;
        }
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
            objMangeVehicle.Action = "AB";
            objMangeVehicle.BookingId = Convert.ToInt32(hdnBookingId.Value);
            objMangeVehicle.CreatedBy = Convert.ToInt32(hdnUser.Value);
            objMangeVehicle.LocationFrom = hdnLocationFrom.Value;
            objMangeVehicle.LocationTo = hdnLocationTo.Value;
            objMangeVehicle.Distance = hdnDistance.Value;
            objMangeVehicle.EstimatedTime = hdnEstimatedTime.Value;
            objMangeVehicle.PickUpDate = hdnPickUpDate.Value;
            objMangeVehicle.PickUpTime = hdnPickUpTime.Value;
            objMangeVehicle.TotAmount = Convert.ToDecimal(hdnTotAmount.Value);
            objMangeVehicle.VisitorMobile = hdnVisitorMobile.Value;
            objMangeVehicle.VisitorEmail = hdnVisitorEmail.Value;
            objMangeVehicle.VisitorName = hdnVisitorNm.Value;
            objMangeVehicle.Address = hdnAddrs.Value;
            objMangeVehicle.Discounts = Convert.ToDecimal(hdnDiscountPer.Value);
            objMangeVehicle.DiscountAmt = Convert.ToDecimal(hdnDiscountAmt.Value);
            objMangeVehicle.AfterDiscountAmt = Convert.ToDecimal(hdnAfterDiscountAmt.Value);
            objMangeVehicle.ServiceTax = Convert.ToDecimal(hdnServiceTax.Value);
            objMangeVehicle.AfterServiceTaxAmt = Convert.ToDecimal(hdnAfterServiceTaxAmt.Value);
            objMangeVehicle.XMLTariff = (List<ManageVehicle>)ViewState["PaymentDetails"];
            objMangeVehicle.intTrDurationType = Convert.ToInt32(hdnTravelDurType.Value);
            objMangeVehicle.intDriverId = Convert.ToInt32(hdnBookingMode.Value);
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                strRetval = proxy.AddBookingDetails(objMangeVehicle);
            }
            string[] rtnVal = new string[3];
            rtnVal = strRetval.Split(',');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
            //string strMerchantId = "XNSJHTURSM"; // Given by BillDesk 
            //string strCheckSumKey = "JUjycAsB6PYk"; // Given by BillDesk
            //string strSecurityID = "xnsjhtursm"; //  Given by BillDesk
            string strCustomerID = hdnBookingId.Value;//BookingID
            string strTXNAmt = hdnTotAmount.Value;
            string strAdditionalInfo1 = rtnVal[1]; // BookingRefNo Unique Code
            string strAdditionalInfo2 = rtnVal[2];  // PaymentID
            string strAdditionalInfo3 = "2"; //Service ID
            string strAdditionalInfo4 = hdnUserType.Value;
            string ServiceType = "Vehicle Booking";
            Server.Transfer("~/WebPortal/Payment/PaymentRequest.aspx?TType=B&CustomerID=" + strCustomerID + "&TXNAmt=" + strTXNAmt + "&AdditionalInfo1=" + strAdditionalInfo1 + "&AdditionalInfo2=" + strAdditionalInfo2 + "&AdditionalInfo3=" + strAdditionalInfo3 + "&AdditionalInfo4=" + strAdditionalInfo4 + "&ServiceType=" + ServiceType + "&Mode=" + hdnBookingMode.Value);
            //Server.Transfer("~/WebPortal/OnlineBooking/VehicleBooking/ConfirmationBooking.aspx?TBookingID=" + strCustomerID + "&MBookingID=" + strAdditionalInfo2 + "&UserType=" + strAdditionalInfo4);
            ////Sending request to selected gateway.
            //string strData = strMerchantId +
            //                "|" + strCustomerID +
            //                "|NA" +
            //                "|" + strTXNAmt +
            //                "|NA" +
            //                "|NA" +
            //                "|NA" +
            //                "|INR" +
            //                "|NA" +
            //                "|R" +
            //                "|" + strSecurityID +
            //                "|NA" +
            //                "|NA" +
            //                "|F" +
            //                "|" + strAdditionalInfo1 +
            //                "|" + strAdditionalInfo2 +
            //                "|" + strAdditionalInfo3 +
            //                "|" + strAdditionalInfo4 +
            //                "|NA" +
            //                "|NA" +
            //                "|NA" +
            //                "|" + strRTNDMFurl.Trim();


            //SHASample dataprg = new SHASample();
            //String hash = String.Empty;
            //hash = dataprg.GetHMACSHA256(strData, strCheckSumKey);
            //hash = hash.ToUpper();
            //strData = strData + "|" + hash;
            //Server.Transfer("~/WebPortal/Payment/MakePayment.aspx?msg=" + strData);

            //Server.Transfer("ConfirmationBooking.aspx", true);
        }

        catch (FaultException ex)
        {
            objMangeVehicle = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }

    //public class SHASample
    //{
    //    public SHASample() { }
    //    public string GetHMACSHA256(string text, string key)
    //    {
    //        UTF8Encoding encoder = new UTF8Encoding();

    //        byte[] hashValue;
    //        byte[] keybyt = encoder.GetBytes(key);
    //        byte[] message = encoder.GetBytes(text);

    //        HMACSHA256 hashString = new HMACSHA256(keybyt);
    //        string hex = "";

    //        hashValue = hashString.ComputeHash(message);
    //        foreach (byte x in hashValue)
    //        {
    //            hex += String.Format("{0:x2}", x);
    //        }
    //        return hex;
    //    }
    //}

}