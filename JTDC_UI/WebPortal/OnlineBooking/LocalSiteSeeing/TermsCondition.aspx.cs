
#region Page Info
//**********************************************************************************************
// File Name             :  TermsCondition.aspx
// Description           :  Terms and Conditions of local site seeing booking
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
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Reflection;
using System.Configuration;
using TourManagementSVC;
using TaxRevenue;
using PropertyManagement;
using System.ServiceModel;


public partial class WebPortal_OnlineBooking_Local_Site_Seeing_TermsCondition : System.Web.UI.Page
{
    LocalSite objlocal = new LocalSite();
    ManageProperty objMng = new ManageProperty();
    List<ManageProperty> listP = new List<ManageProperty>();
    List<CancellationPolicy> lstCanPolicy = new List<CancellationPolicy>();
    CancellationPolicy objCanPlicy = new CancellationPolicy();
    List<ChildBooking> lstCb;
    string strRetval = string.Empty;
    string returnval = string.Empty;
    string message;
    string status;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            aterms.HRef = ConfigurationManager.AppSettings["TermsCondition"].ToString() + "content/terms";
            aprivate.HRef = ConfigurationManager.AppSettings["TermsCondition"].ToString() + "content/policy";

            FillGridview(); //---------------------------Cancellation policy
            FillGridview1(); //---------------------------Childbooking policy


            if (PreviousPage != null)
            {


                if (PreviousPageViewState != null)
                {

                    ViewState["PaymentDetails"] = PreviousPageViewState["PaymentDetails"];
                    ViewState["CurrentList"] = PreviousPageViewState["CurrentList"];
                    hddnlocalPkgId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnlocalPkgId")).Value;
                    hddnintUserType.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnintUserType")).Value;
                    hddnintLevelDetailId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnintLevelDetailId")).Value;
                    hddnUserId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnUserId")).Value;
                    hddnvchBookingTypeId.Value = ((HiddenField)Page.PreviousPage.FindControl("hddnvchBookingTypeId")).Value;
                    hdnPrice.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnPrice")).Value;
                    ViewState["VehicleDetail"] = PreviousPageViewState["VehicleDetail"];
                    ViewState["CurrentListPrice"] = PreviousPageViewState["CurrentListPrice"];
                    GetUserData();
                    GetLocalSiteSeeingData();
                }

            }

        }
    }

    #region Member Function
    protected void FillGridview()
    {
        objCanPlicy.Action = "V";
        objCanPlicy.BookingCategoryID = 5;
        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        {
            lstCanPolicy = proxy.ViewCancellationPolicy(objCanPlicy);
        }
        grdCancellationPolicy.DataSource = lstCanPolicy;
        grdCancellationPolicy.DataBind();
    }
    protected void FillGridview1()
    {
        ChildBooking enCb = new ChildBooking();
        lstCb = new List<ChildBooking>();
        try
        {
            enCb.Action = "V";
            enCb.BookingCatId = 5;
            using (TaxRevenueClient tc = new TaxRevenueClient())
            {
                lstCb = tc.ViewChildBookingPol(enCb);
            }
            grdChildPolicy.DataSource = lstCb;
            grdChildPolicy.DataBind();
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
    #endregion
    public void GetUserData()
    {

        try
        {
            lblVisitorNm.Text = ((Label)Page.PreviousPage.FindControl("lblVisitorNm")).Text;
            lblMbl.Text = ((Label)Page.PreviousPage.FindControl("lblMbl")).Text;
            lblEmailid.Text = ((Label)Page.PreviousPage.FindControl("lblEmailid")).Text;
            lbladdress.Text = ((Label)Page.PreviousPage.FindControl("lbladdress")).Text;
            lblIdentityNm.Text = ((Label)Page.PreviousPage.FindControl("lblIdentityNm")).Text;
            hdnIdentityId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnIdentityId")).Value;
            lblIdentityNo.Text = ((Label)Page.PreviousPage.FindControl("lblIdentityNo")).Text;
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
            lblbookingdt.Text = ((Label)Page.PreviousPage.FindControl("lblbookingdt")).Text;
            lblsnpt.Text = ((Label)Page.PreviousPage.FindControl("lblsnpt")).Text;
           
            grdPaymentDetails.DataSource = ViewState["PaymentDetails"] as List<Vehicle>;
            grdPaymentDetails.DataBind();
            grvTarif.DataSource = ViewState["CurrentList"] as List<LocalSite>;
            grvTarif.DataBind();

            lblFoodPrice.Text = ((Label)Page.PreviousPage.FindControl("lblFoodPrice")).Text;
            lblRecreationPrice.Text = ((Label)Page.PreviousPage.FindControl("lblRecreationPrice")).Text;
            grdPrice.DataSource = (List<PackageDetail>)ViewState["CurrentListPrice"];
            grdPrice.DataBind();

            lblReceiverName.Text = ((Label)Page.PreviousPage.FindControl("lblReceiverName")).Text;
            lblReceAddress.Text = ((Label)Page.PreviousPage.FindControl("lblReceAddress")).Text;
            lblStateNm.Text = ((Label)Page.PreviousPage.FindControl("lblStateNm")).Text;
            hdnStateId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnStateId")).Value;
            lblReceivStateCode.Text = ((Label)Page.PreviousPage.FindControl("lblReceivStateCode")).Text;
            lblGSTIN.Text = ((Label)Page.PreviousPage.FindControl("lblGSTIN")).Text;
            lblPickUpId.Text = ((Label)Page.PreviousPage.FindControl("lblPickUpId")).Text;
            hdnPickUpId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnPickUpId")).Value;
            List<Vehicle> lstPay = ViewState["PaymentDetails"] as List<Vehicle>;
            var payment = (from x in lstPay where x.intCategory == 7 select x.numbaseAmt).FirstOrDefault(); //(from c in lstPay where c.vchInvoiceNo == "Total Payable" select new { c.numbaseAmt }).Single();
            lblPaybleAmt.Value = payment.ToString();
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
    /// <summary>
    /// Check Bus Availability
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// 
    public string CheckAvailability()
    {
        
        List<PackageDetail>  listPack = new List<PackageDetail>();
        PackageDetail objPack = new PackageDetail();
        List<LocalSite> listlocal = new List<LocalSite>();
        listPack = (List<PackageDetail>)ViewState["CurrentListPrice"];

        foreach (GridViewRow row in grdPrice.Rows)
        {
            HiddenField hdnCatid = (HiddenField)(row.FindControl("hdnCatid"));
            HiddenField hdnPriceId = (HiddenField)(row.FindControl("hdnPriceId"));
            if (hdnCatid.Value == "38")
            {
                listlocal = new List<LocalSite>();
                objlocal = new LocalSite();
                objlocal.Action = "GPRC";
                objlocal.LocalSitePackageId = Convert.ToInt32(hddnlocalPkgId.Value);
                // Local site price id
                objlocal.intNoofAdlt = Convert.ToInt32(hdnPriceId.Value);
                objlocal.dtBookingDt = lblbookingdt.Text;
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    listlocal = proxy.GetPackage(objlocal);
                }

                if (listlocal.Count > 0)
                {
                    int busSeatAvail = listlocal[0].intNoofChlid;
                    int bookBusSeat = listPack.Where(b => b.intpriceid == Convert.ToInt32(hdnPriceId.Value)).Sum(b => b.intNoOfNight);
                    if (bookBusSeat > busSeatAvail)
                    {
                        //Message Package can not be booked as seats are not available

                        status = "1";
                    }
                }
                else
                {
                    //Message Package can not be booked as seats are not available
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('Available seat(s) are not enough. So Package can not be booked.').focus();alert('Please enter Booking Date !');", true);
                    status = "1";
                }
            }

        }

        return status;
    }

    //--------------------Add in booking table----------------------------------------------------------------------------------

    protected void btnNext_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string checkoutDt = string.Empty;
        try
        {

            // *************************************************** Check bus seat availability **********************************************

            if (CheckAvailability() == "1")
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Available seat(s) are not enough. So Package can not be booked. Choose another booking date or you may change package.');", true);
                return;
            }

            else
            {

                objlocal = new LocalSite();

                objlocal.vchTypeId = hddnvchBookingTypeId.Value == "JTDC05" ? "05" : hddnvchBookingTypeId.Value;
                //For online packaege booking intBookingType=1
                objlocal.intBookingType = 1;
                objlocal.intUserType = Convert.ToInt32(hddnintUserType.Value);
                objlocal.intUserId = Convert.ToInt32(hddnUserId.Value);
                objlocal.LocalSitePackageId = Convert.ToInt32(hddnlocalPkgId.Value);
                objlocal.dtBookingDt = lblbookingdt.Text;
                //objlocal.numbaseAmt = Convert.ToDecimal(lbltotBill.Value);

                //objlocal.numDiscountedAmt = Convert.ToDecimal(lblAftrDisAmt.Value == "" ? "0.00" : lblAftrDisAmt.Value);
                //objlocal.numLuxuryTax = Convert.ToDecimal(lblLuxuryTax.Value == "" ? "0.00" : lblLuxuryTax.Value);
                //objlocal.numServixTaxAmt = Convert.ToDecimal(lblServiceTax.Value == "" ? "0.00" : lblServiceTax.Value);
                //objlocal.numTotalAmt = Convert.ToDecimal(lblPaybleAmt.Value);
                objlocal.CreatedBy = Convert.ToInt32(hdnUserId.Value);

                objlocal.PackageVehiclePrice = ViewState["PaymentDetails"] as List<Vehicle>;
                objlocal.PassengerDetails = ViewState["CurrentList"] as List<LocalSite>;
                objlocal.lstPackDtl = (List<PackageDetail>)ViewState["CurrentListPrice"];

                objlocal.vchVisitorName = lblVisitorNm.Text;
                objlocal.vchAddress = lbladdress.Text;
                objlocal.vchMobile = lblMbl.Text;
                objlocal.vchEmailId = lblEmailid.Text;
                objlocal.vchReceiverName = lblReceiverName.Text;
                objlocal.vchRecevierAddress = lblReceAddress.Text;
                objlocal.intStateId = Convert.ToInt32(hdnStateId.Value);
                objlocal.vchstatecode = lblReceivStateCode.Text;
                objlocal.vchGSTIN = lblGSTIN.Text;
                objlocal.intIdentityId = Convert.ToInt32(hdnIdentityId.Value);
                objlocal.vchIdentityNo = lblIdentityNo.Text;
                objlocal.vchIdentity = lblIdentityNm.Text;
                objlocal.intPickUpId = Convert.ToInt32(hdnPickUpId.Value);
                //objlocal.intNoofAdlt = Convert.ToInt32(lblnoofAdlt.Text);
                //objlocal.intNoofChlid = Convert.ToInt32(lblnoOfchild.Text);
                //objlocal.intNoofPackgSelect = Convert.ToInt32(lblNoofPackage.Text);
                objlocal.Action = "LSSB";
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    strRetval = proxy.AddLocalSite(objlocal);
                }
                string[] rtnVal = new string[2];
                rtnVal = strRetval.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                if (rtnVal[0] == "155" || rtnVal[0] == "152")
                {
                    hdnBookingId.Value = rtnVal[1].ToString();
                    objlocal.Action = "PTM";
                    if (hdnBookingId.Value != null)
                    {
                        objlocal.intBookingId = Convert.ToInt32(hdnBookingId.Value);
                    }

                    objlocal.CreatedBy = Convert.ToInt32(hddnUserId.Value);
                    objlocal.vchPaymentStatus = "Success";
                    objlocal.vchFailedStatus = "";
                    objlocal.vchFailureCause = "";

                    using (TourManagementBALClient proxy = new TourManagementBALClient())
                    {
                        strRetval = proxy.AddLocalSite(objlocal);
                    }
                    string[] rtnVall = new string[3];
                    rtnVall = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVall[0]));
                    hdnBookingId.Value = rtnVall[1];


                    Session["LocalbookingID"] = hdnBookingId.Value;
                    Session["LSSTKTNo"] = rtnVall[2].ToString();

                    //string strMerchantId = "XNSJHTURSM"; // Given by BillDesk 
                    //string strCheckSumKey = "JUjycAsB6PYk"; // Given by BillDesk
                    //string strSecurityID = "xnsjhtursm"; //  Given by BillDesk
                    string strCustomerID = hdnBookingId.Value;//BookingID
                    string strTXNAmt = lblPaybleAmt.Value;
                    string strAdditionalInfo1 = rtnVall[2]; // BookingRefNo Unique Code
                    string strAdditionalInfo2 = "NA";  // PaymentID
                    string strAdditionalInfo3 = "9"; //Service ID
                    string strAdditionalInfo4 = "NA";
                    string ServiceType = "Sightseeing";
                    //Sending request to selected gateway.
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
                    //System.IO.File.WriteAllText(Server.MapPath(".") + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strData);
                    //HttpContext _context = HttpContext.Current;
                    //this.Context.Items["msg"] = strData;
                    //Server.Transfer("MakePayment.aspx?msg=" + strData);
                    Server.Transfer("~/WebPortal/Payment/PaymentRequest.aspx?TType=B&CustomerID=" + strCustomerID + "&TXNAmt=" + strTXNAmt + "&AdditionalInfo1=" + strAdditionalInfo1 + "&AdditionalInfo2=" + strAdditionalInfo2 + "&AdditionalInfo3=" + strAdditionalInfo3 + "&AdditionalInfo4=" + strAdditionalInfo4 + "&ServiceType=" + ServiceType);
                    ////ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ConfirmationLocalSiteBooking.aspx?BookingID=" + hdnBookingId.Value + "&intLevelDetailId=" + Request.QueryString["intLevelDetailId"] + "&RegistrationId=" + Request.QueryString["RegistrationId"] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                    //Server.Transfer("~/WebPortal/Payment/MakePayment.aspx?msg=" + strData);
                    // Server.Transfer("LocalSitePaymentGateway.aspx", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                    return;
                }

            }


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

            objlocal = null; strRetval = null;

        }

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

    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //List<LocalSite> lstPayment = (List<LocalSite>)ViewState["PaymentDetails"];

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