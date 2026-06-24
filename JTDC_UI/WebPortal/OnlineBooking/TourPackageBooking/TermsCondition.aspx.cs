using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using TaxRevenue;
using PropertyManagement;
using System.ServiceModel;
using System.Reflection;
using System.Configuration;


public partial class TermsCondition : System.Web.UI.Page
{

    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    ManageProperty objMng = new ManageProperty();
    List<ManageProperty> listP = new List<ManageProperty>();
    Accomodation objAcc = new Accomodation();
    List<Accomodation> listA = new List<Accomodation>();
    List<CancellationPolicy> lstCanPolicy = new List<CancellationPolicy>();
    CancellationPolicy objCanPlicy = new CancellationPolicy();
    List<ChildBooking> lstCb;
    string strRetval = string.Empty;
    string returnval = string.Empty;
    string message;
    string status;
    //string strRTNDMFurl = ConfigurationSettings.AppSettings["strRDMFPMS"];
    #region Page load event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
          
            aterms.HRef = ConfigurationManager.AppSettings["TermsCondition"].ToString() + "content/terms";
            aprivate.HRef = ConfigurationManager.AppSettings["TermsCondition"].ToString() + "content/policy";

            FillGridview(); //---------------------------Cancellation policy
            FillGridview1(); //---------------------------Childbooking policy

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
                hdnNoofAdult.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnNoofAdult")).Value;
                hdnNoofChild.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnNoofChild")).Value;
                lblVisitorNm.Text = ((Label)Page.PreviousPage.FindControl("lblVisitorNm")).Text;
                lblAddress.Text = ((Label)Page.PreviousPage.FindControl("lblAddress")).Text;
                txtMobile.Text = ((Label)Page.PreviousPage.FindControl("lblMobile")).Text;
                txtEmail.Text = ((Label)Page.PreviousPage.FindControl("lblEmail")).Text;
                hdnPickUp.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnPickUp")).Value;
                hdnPickUpName.Value = ((Label)Page.PreviousPage.FindControl("lblPick")).Text;
                hdnPackageName.Value = ((Label)Page.PreviousPage.FindControl("lblPackageName")).Text;
                hdnPriceID.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnPriceID")).Value;
                //lblAdult.Text = ((Label)Page.PreviousPage.FindControl("lblAdult")).Text;
                //lblChild.Text = ((Label)Page.PreviousPage.FindControl("lblChild")).Text;

                lblIdentityNM.Text = ((Label)Page.PreviousPage.FindControl("lblIdentityNM")).Text;
                hdnIdentId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnIdentId")).Value;
                lblIdentity.Text = ((Label)Page.PreviousPage.FindControl("lblIdentity")).Text;

                //----------------------Receiver Details----------------------
                lblReceiverName.Text = ((Label)Page.PreviousPage.FindControl("lblReceiverName")).Text;
                lblReceAddress.Text = ((Label)Page.PreviousPage.FindControl("lblReceAddress")).Text;
                lblState.Text = ((Label)Page.PreviousPage.FindControl("lblState")).Text;
                hdnRecvStateId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnRecvStateId")).Value;
                lblReceivStateCode.Text = ((Label)Page.PreviousPage.FindControl("lblReceivStateCode")).Text;
                lblGSTIN.Text = ((Label)Page.PreviousPage.FindControl("lblGSTIN")).Text;


                hdnExtraPrice.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnExtraPrice")).Value;
                ViewState["Accomo"] = PreviousPageViewState["Accomo"];
                ViewState["Iternary"] = PreviousPageViewState["Iternary"];
                ViewState["Price"] = PreviousPageViewState["Price"];
                ViewState["Vehicle"] = PreviousPageViewState["Vehicle"];
                ViewState["PaymentDetails"] = PreviousPageViewState["PaymentDetails"];
                ViewState["CurrentList"] = PreviousPageViewState["CurrentList"];
                grvAccomm.DataSource = ViewState["Accomo"] as List<Accomodation>;
                grvAccomm.DataBind();
                grdPaymentDetails.DataSource = ViewState["PaymentDetails"];
                grdPaymentDetails.DataBind();
                grdPrice.DataSource = ViewState["CurrentList"] as List<PackageDetail>;
                grdPrice.DataBind();
                }
            }
        }

    }
    #endregion
    #region Member Function
    protected void FillGridview()
    {
        objCanPlicy.Action = "V";
        objCanPlicy.BookingCategoryID = 4;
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
            enCb.BookingCatId = 4;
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
    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //List<TourPackage> lstPayment = (List<TourPackage>)ViewState["PaymentDetails"];
        
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblTaxType = (Label)e.Row.FindControl("lblTaxType");
            Label lblTaxAmount = (Label)e.Row.FindControl("lblTaxAmount");
            if (lblTaxType.Text.Contains("Base"))
            {
                lbltotBill.Value = lblTaxAmount.Text;
            }
            else
            {
                lbltotBill.Value = "0.00";
            }
            if (lblTaxType.Text.Contains("After"))
            {
                lblAftrDisAmt.Value = lblTaxAmount.Text;
            }
            else
            {
                lblAftrDisAmt.Value = "0.00";
            }
            if (lblTaxType.Text.Contains("Service"))
            {
                lblServiceTax.Value = lblTaxAmount.Text;
            }
            else
            {
                lblServiceTax.Value = "0.00";
            }
            if (lblTaxType.Text.Contains("Luxury"))
            {
                lblLuxuryTax.Value = lblTaxAmount.Text;
            }
            else
            {

                lblLuxuryTax.Value = "0.00";

                 }
            if (lblTaxType.Text.Contains("Payable"))
            {
                lblPaybleAmt.Value = lblTaxAmount.Text;
            }
           
            //Base Amount
            //    Total Amount After Discount
            //        Total Payable
            //            Service tax
            //                Luxury tax
            //objtour.numbaseAmt = lbltotBill.Text;
            //objtour.numDiscountedAmt = lblAftrDisAmt.Text == "" ? "0.00" : lblAftrDisAmt.Text;
            //objtour.numLuxuryTax = lblLuxuryTax.Text == "" ? "0.00" : lblLuxuryTax.Text;
            //objtour.numServixTaxAmt = lblServiceTax.Text == "" ? "0.00" : lblServiceTax.Text;
            //objtour.numTotalAmt = lblPaybleAmt.Text;
        }
       
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Server.Transfer("TourpackageBooking.aspx?Backcnd=1", true);
    }

    public string CheckAvailability()
    {
        List<PackageDetail> listPack = new List<PackageDetail>();
        PackageDetail objpack = new PackageDetail();
        listPack = (List<PackageDetail>)ViewState["CurrentList"];

        foreach (GridViewRow row in grdPrice.Rows)
        {
            HiddenField hdnCatid = (HiddenField)(row.FindControl("hdnCatid"));
            HiddenField hdnPriceId = (HiddenField)(row.FindControl("hdnPriceId"));
            if (hdnCatid.Value == "38")
            {
                list = new List<TourPackage>();
                objtour.Action = "GPRC";
                objtour.TourPackageId = Convert.ToInt32(hdnTourPkgId.Value);
                // Tour package price id
                objtour.intFileId = Convert.ToInt32(hdnPriceId.Value);
                objtour.bookingDt = hdnBookingdt.Value;
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    list = proxy.GetTourPackage(objtour);
                }

                if (list.Count > 0)
                {
                    int busSeatAvail = list[0].DiscountId;
                    int bookBusSeat = Convert.ToInt32(listPack.Where(l => l.intpriceid == Convert.ToInt32(hdnPriceId.Value)).Sum(l => l.intNoOfNight));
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


    protected void btnNext_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string checkoutDt = string.Empty;
        try
        {
              //--------------------------------------------------------Check Bus Seat availability-------------------------------------------------
            if (CheckAvailability() == "1")
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Available seat(s) are not enough. So Package can not be booked. Choose another booking date or you may change package.');", true);
               
            }
            else
            {
                //--------------------------------------------------------Check hotel availability-------------------------------------------------

                foreach (GridViewRow gv in grvAccomm.Rows)
                {
                    int noOfNights = Convert.ToInt32(gv.Cells[3].Text);

                    HiddenField PropertyID = (HiddenField)(grvAccomm.Rows[gv.RowIndex].FindControl("hdnHtlId"));
                    HiddenField RoomConfigID = (HiddenField)(gv.FindControl("hdnRmId"));


                    using (PropertyManageBLClient objPro = new PropertyManageBLClient())
                    {
                        objMng.Action = "CR";
                        objMng.PropertyID = Convert.ToInt32(PropertyID.Value);
                        objMng.RoomConfigID = Convert.ToInt32(RoomConfigID.Value);
                        if (checkoutDt != string.Empty)
                        {
                            objMng.FromDate = checkoutDt;
                        }
                        else
                        {
                            objMng.FromDate = hdnBookingdt.Value;
                        }
                        objMng.ToDate = Convert.ToDateTime(objMng.FromDate).AddDays(noOfNights).Date.ToString("dd-MMM-yyyy");
                        //dt.ToString("dd-MMM-yyyy");
                        DateTime dt = Convert.ToDateTime(objMng.FromDate).AddDays(noOfNights).Date;
                        listP = new List<ManageProperty>();
                        listP = objPro.ViewPropertyManage(objMng);
                        int requirdRoom = ((List<PackageDetail>)ViewState["CurrentList"]).Sum(x => x.intRoomNo);
                        if (listP.Count >= 1)
                        {
                            //if (listP[0].AvailableRooms >= requirdRoom)
                            //{

                            if (Convert.ToInt32(listP.Where(l => l.RoomConfigID == Convert.ToInt32(RoomConfigID.Value)).Select(l => l.AvailableRooms).FirstOrDefault().ToString()) >= requirdRoom)
                            {
                                objAcc = new Accomodation();
                                objAcc.ToDate = objMng.ToDate;
                                objAcc.intHotelName = Convert.ToInt32(PropertyID.Value);

                                objAcc.FromDate = objMng.FromDate;

                                objAcc.intRoomType = Convert.ToInt32(RoomConfigID.Value);
                                listA.Add(objAcc);

                                checkoutDt = objMng.ToDate;
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('TouPackage is not available.Do you want to choose another package?');window.location='EditTourpackageBooking.aspx?intLevelDetailId=" + Session["intLevelDetailId"] + "&RegistrationId=" + Session["RegistrationId"] + "&TourPkgId=" + Session["TourPkgId"] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                                return;
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('TourPackage is not available.Do you want to choose another package?');window.location='EditTourpackageBooking.aspx?intLevelDetailId=" + Session["intLevelDetailId"] + "&RegistrationId=" + Session["RegistrationId"] + "&TourPkgId=" + Session["TourPkgId"] + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                            return;
                        }
                    }

                }
                checkoutDt = string.Empty;
                objtour = new TourPackage();
                objtour.Accomodation = listA;

                if (listA.Count > 0)
                {

                    objtour.vchTypeId = hdnvchTypeId.Value == "JTDC04" ? "04" : hdnvchTypeId.Value;
                    objtour.intUserType = Convert.ToInt32(hdnLevelDetlId.Value);
                    objtour.intUserId = Convert.ToInt32(hdnUserId.Value);
                    objtour.TourPackageId = Convert.ToInt32(hdnTourPkgId.Value);
                    objtour.numbaseAmt = Convert.ToDecimal(lbltotBill.Value);
                    objtour.numDiscountedAmt = Convert.ToDecimal(lblAftrDisAmt.Value == "" ? "0.00" : lblAftrDisAmt.Value);
                    objtour.numLuxuryTax = Convert.ToDecimal(lblLuxuryTax.Value == "" ? "0.00" : lblLuxuryTax.Value);
                    objtour.numServixTaxAmt = Convert.ToDecimal(lblServiceTax.Value == "" ? "0.00" : lblServiceTax.Value);
                    objtour.numTotalAmt = Convert.ToDecimal(lblPaybleAmt.Value);
                    //objtour.PackagePrice = ViewState["PaymentDetails"] as List<TourPackage>;
                    objtour.Vehicle = ViewState["PaymentDetails"] as List<Vehicle>;
                    objtour.bookingDt = hdnBookingdt.Value;
                    objtour.vchVisitorName = lblVisitorNm.Text;
                    objtour.vchAddress = lblAddress.Text;
                    objtour.vchMobile = txtMobile.Text;
                    objtour.vchEmailId = txtEmail.Text;
                    objtour.intPickUpId = Convert.ToInt32(hdnPickUp.Value);
                    //For online packaege booking intBookingType=1
                    objtour.intBookingType = 1;

                    //objtour.intNoofChild = Convert.ToInt32(lblChild.Text);
                    //objtour.intNoofPpl = Convert.ToInt32(lblAdult.Text);
                    objtour.TypeI = Convert.ToInt32(hdnIdentId.Value);
                    objtour.TypeS = lblIdentityNM.Text;
                    objtour.vchTitle = lblIdentity.Text;
                    objtour.PackageDetail = ViewState["CurrentList"] as List<PackageDetail>;

                    // No of Extra Person 
                    //if (Convert.ToInt32(lblAdult.Text) > 2)
                    //{
                    //    objtour.FileId = Convert.ToInt32(lblAdult.Text) - 2;
                    //    objtour.decbaseAmt = Convert.ToDecimal(hdnExtraPrice.Value);
                    //}
                    //else
                    //{
                    //    objtour.FileId = 0;
                    //}


                    //----------------------Receiver Details ----------------------------------------
                    objtour.vchReceiverName = lblReceiverName.Text;
                    objtour.vchRecevierAddress = lblReceAddress.Text;
                    objtour.intState = Convert.ToInt32(hdnRecvStateId.Value);
                    objtour.vchStateCode = lblReceivStateCode.Text;
                    objtour.vchGSTIN = lblGSTIN.Text;
                    objtour.CreatedBy = Convert.ToInt32(hdnUserId.Value);
                    objtour.Action = "ATB";
                    using (TourManagementBALClient proxy = new TourManagementBALClient())
                    {
                        strRetval = proxy.AddTourPackage(objtour);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                   
                    if (rtnVal[0] == "150" || rtnVal[0] == "151")
                    {
                        hdnBookingId.Value = rtnVal[1].ToString();
                        objtour.Action = "PTM";
                        if (hdnBookingId.Value != null)
                        {
                            objtour.intBookingId = Convert.ToInt32(hdnBookingId.Value);
                        }

                        objtour.CreatedBy = Convert.ToInt32(hdnUserId.Value);
                        objtour.vchPaymentStatus = "Success";
                        objtour.vchFailedStatus = "";
                        objtour.vchFailureCause = "";

                        using (TourManagementBALClient proxy = new TourManagementBALClient())
                        {
                            strRetval = proxy.AddTourPackage(objtour);
                        }
                        string[] rtnVall = new string[3];
                        rtnVall = strRetval.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVall[0]));
                        hdnBookingId.Value = rtnVall[1];
                        //////ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ConfirmationTourPackageBooking.aspx?BookingID=6335&intLevelDetailId=0&RegistrationId=1229&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                        Session["bookingID"] = hdnBookingId.Value;

                        //string strMerchantId = "XNSJHTURSM"; // Given by BillDesk 
                        //string strCheckSumKey = "JUjycAsB6PYk"; // Given by BillDesk
                        //string strSecurityID = "xnsjhtursm"; //  Given by BillDesk
                        string strCustomerID = hdnBookingId.Value;//BookingID
                        string strTXNAmt = lblPaybleAmt.Value;
                        string strAdditionalInfo1 = rtnVall[2]; // BookingRefNo Unique Code
                        string strAdditionalInfo2 = "NA";  // PaymentID
                        string strAdditionalInfo3 = "4"; //Service ID
                        string strAdditionalInfo4 = "NA";
                        string ServiceType = "Tour Package Booking";
                        Server.Transfer("~/WebPortal/Payment/PaymentRequest.aspx?TType=B&CustomerID=" + strCustomerID + "&TXNAmt=" + strTXNAmt + "&AdditionalInfo1=" + strAdditionalInfo1 + "&AdditionalInfo2=" + strAdditionalInfo2 + "&AdditionalInfo3=" + strAdditionalInfo3 + "&AdditionalInfo4=" + strAdditionalInfo4 + "&ServiceType=" + ServiceType);
                        ////ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ConfirmationTourPackageBooking.aspx?BookingID=" + strCustomerID + "&intLevelDetailId=0&RegistrationId=1229&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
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
                        ////System.IO.File.WriteAllText(Server.MapPath(".") + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strData);
                        ////HttpContext _context = HttpContext.Current;
                        ////this.Context.Items["msg"] = strData;
                        ////Server.Transfer("MakePayment.aspx?msg=" + strData);
                        //Server.Transfer("~/WebPortal/Payment/MakePayment.aspx?msg=" + strData);

                        //Server.Transfer("PaymentGateway.aspx", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                        return;
                    }
                }
            }
        }

        catch (FaultException ex)
        {
            objtour = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch { objtour = null; strRetval = null; }
        finally { objtour = null; }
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
}
