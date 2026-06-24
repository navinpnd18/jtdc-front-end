using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using TaxRevenue;
using PropertyManagement;
using System.Configuration;



public partial class Booking_BusTermsCondition : System.Web.UI.Page
{
    ManageBus objMangeBus = new ManageBus();
    List<ManageBus> ObjCat = new List<ManageBus>();
    ManageVehicle objMangeVehicle = new ManageVehicle();
    List<ManageVehicle> ObjCatt = new List<ManageVehicle>();
    List<CancellationPolicy> lstCanPolicy = new List<CancellationPolicy>();
    CancellationPolicy objCanPlicy = new CancellationPolicy();
    List<ChildBooking> lstCb;
    string message = string.Empty;
    string strRetval = string.Empty;
    string WebportalUrl = ConfigurationManager.AppSettings["WebportalUrl"];
   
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
                    ViewState["CurrentList"] = PreviousPageViewState["CurrentList"];
                }
            }
            hdnBookingId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingId")).Value;
            hdnUser.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUser")).Value;
            hdnUserType.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUserType")).Value;
            hdnType.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnType")).Value;
            hdnDiscountIn.Value = ((Label)Page.PreviousPage.FindControl("lblDiscountIn")).Text;
            hdnDiscountPer.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnDiscountPer")).Value;
            hdnMobile.Value = ((Label)Page.PreviousPage.FindControl("lblMobile")).Text;
            hdnEmail.Value = ((Label)Page.PreviousPage.FindControl("lblEmail")).Text;
            hdnFare.Value = ((Label)Page.PreviousPage.FindControl("lblFare")).Text;
            hdnDiscount.Value = ((Label)Page.PreviousPage.FindControl("lblDiscount")).Text;
            hdnAftrDisAmt.Value = ((Label)Page.PreviousPage.FindControl("lblAftrDisAmt")).Text;
            hdnServiceTax.Value = ((Label)Page.PreviousPage.FindControl("lblServiceTax")).Text;
            hdnPaybleAmt.Value = ((Label)Page.PreviousPage.FindControl("lblPaybleAmt")).Text;
            hdnbookedSeat.Value = ((Label)Page.PreviousPage.FindControl("lblNoOfPerson")).Text;
            hdnTaxValue.Value = ((Label)Page.PreviousPage.FindControl("lblTaxPer")).Text;
            hdnNm.Value = ((Label)Page.PreviousPage.FindControl("lblVisitorNm")).Text;
            hdnAddress.Value = ((Label)Page.PreviousPage.FindControl("lblAddress")).Text;
            hdnSS.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnSS")).Value;
            hdndateJourney.Value = ((Label)Page.PreviousPage.FindControl("lblDateJourny")).Text;
        }

    }
    #endregion
    #region Member Function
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
    protected void FillGridview()
    {
        objCanPlicy.Action = "V";
        objCanPlicy.BookingCategoryID = 3;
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
            enCb.BookingCatId = 3;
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



    //private string PopulateBody(string RQNo)
    //{
    //    string body = string.Empty;
    //    using (StreamReader reader = new StreamReader(Server.MapPath("~/Quality/EmailTemplate.htm")))
    //    {
    //        body = reader.ReadToEnd();
    //    }

    //    body = body.Replace("{Header}", "IT Item Request !");
    //    body = body.Replace("{Message1}", "Request No. " + RQNo + " has been generated for IT Item Request.");
    //    body = body.Replace("{Message2}", "");
    //    body = body.Replace("{Grid}", null);
    //    //body = body.Replace("{Url}", "http://server27/ITA-HPCSC_PL/");
    //    body = body.Replace("{Url}",null);
    //    return body;
    //}

    //protected void ConfigureMailAndSMS(string RQNo, string FromMail, string ToMail, string subject)
    //{
    //    //string subject = "Supply Order";
    //    string from = FromMail;
    //    string to = ToMail;
    //    //string from = "ticjtdclranchi@gmail.com ";
    //    //string to = "subhashree.chinaray@csmpl.com";
    //    //string body = this.PopulateBody(RQNo);
    //    string body = "Thank you for using our online bus booking";
    //    CommonMail objMail = new CommonMail();
    //    SMSGateway objGateway = new SMSGateway();
    //    try
    //    {
    //        // method for sending bulk SMS            
    //        //string status = objGateway.sendBulkSMS(MobileNos, "IT Item Request from " + LocationName + " By User " + UserName + "," + Designation + ".Login to the system for Take Action,HPSCSC");
    //        //Sending the email
    //        int x = objMail.SendMail(subject, from, to, body);
    //    }
    //    //catch (FaultException<CustomFault> ex)
    //    //{
    //    //    ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", HtmlHelper.FormarMessage(ex.Detail.ErrorMsg), true);
    //    //}
    //    catch (FaultException ex)
    //    {
    //        ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", HtmlHelper.FormarMessage(ex.Message.ToString()), true);
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", HtmlHelper.FormarMessage(ex.Message.ToString()), true);
    //    }
    //    finally
    //    {
    //        objMail = null;
    //        objGateway = null;
    //    }
    //    //
    //}




    #endregion
    protected void btnNext_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;

        try
        {

            objMangeBus.Action = "UO";
            objMangeBus.BookingId = Convert.ToInt32(hdnBookingId.Value);
            objMangeBus.CreatedBy = Convert.ToInt32(hdnUser.Value);
            objMangeBus.CustomerMailId = hdnEmail.Value;
            objMangeBus.CustomerMob = hdnMobile.Value;
            objMangeBus.CustomerName = hdnNm.Value;
            objMangeBus.CustomerAddress = hdnAddress.Value;
            objMangeBus.UserType = Convert.ToInt32(hdnUserType.Value);
            objMangeBus.bookedSeat = hdnbookedSeat.Value;
            objMangeBus.BusFare = Convert.ToDecimal(hdnFare.Value);
            objMangeBus.DiscountValue = Convert.ToDecimal(hdnDiscountPer.Value);
            objMangeBus.Discount = Convert.ToDecimal(hdnDiscount.Value);
            objMangeBus.AfterDiscountAmt = Convert.ToDecimal(hdnAftrDisAmt.Value);
            objMangeBus.ServiceTax = Convert.ToDecimal(hdnServiceTax.Value);
            objMangeBus.AfterServiceTaxAmt = Convert.ToDecimal(hdnPaybleAmt.Value);
            objMangeBus.StreamStatus = Convert.ToInt32(hdnSS.Value);
            objMangeBus.XMlSeat = (List<ManageBus>)ViewState["CurrentList"];
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                strRetval = proxy.AddBusBooking(objMangeBus);
            }
            string[] rtnVal = new string[5];
            rtnVal = strRetval.Split('/');
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            hdnNewBooking.Value = rtnVal[1];
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);

            //ConfigureMailAndSMS("","ticjtdclranchi@gmail.com","subhashree.chinaray@gmail.com" , "Bus Booking");


            //Hashtable verbs = new Hashtable();
            //MailTemplate template = new MailTemplate();
            //verbs.Add("Thank you for using our online bus booking system. Your ticket number is",rtnVal[1] );
            //verbs.Add(" . Your seat no is 4 and date of journey is ", "18 oct 2016 . You are requested to keep ticket detail and show it at the time of journey. We wish you a comfortable and joyful journey");
            //template.Verbs = verbs;
            //template.TemplatePath = Server.MapPath("~/MessageAlert/Template/LeasePropertyPaymentNotification.htm");

           

            //mail.SendMail("Test mail", "subhashree.chinaray@csmpl.com", "subhashreechinaray@gmail.com", "Thank you for using online bus booking");
            //mail.SendMail("Test mail", "subhashree.chinaray@csmpl.com", "subhashreechinaray@gmail.com", mailbody);


          
            
           

            //string mailbody =PopulateBody( rtnVal[1], "18 oct 2016");

            // mail.SendMail("Test mail", "subhashree.chinaray@gmail.com", "subhashreechinaray@gmail.com", "You have done booking ", mailbody);
            Server.Transfer("BusPrintReceipt.aspx", true);
        }

        catch (FaultException ex)
        {
            objMangeVehicle = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch { objMangeVehicle = null; strRetval = null; }
        finally { objMangeVehicle = null; }
    }


  
}