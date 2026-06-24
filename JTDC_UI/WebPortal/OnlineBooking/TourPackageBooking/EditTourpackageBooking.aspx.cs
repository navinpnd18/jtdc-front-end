#region Page Info
//***************************************************************************************************************
// File Name             :  EditTourpackageBooking.aspx.cs
// Description           :  Booking tour package
// Created by            :  Subhashree Chinaray
// Created on            :  19/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_TourPackage,USP_JTDC_TOUR_PACKAGEDETAILS
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using UserRegistrationSVC;
using PropertyManagement;
using System.ServiceModel;
using System.Reflection;
using System.Web.UI.HtmlControls;
using System.Globalization;
using HotelManagement;



public partial class EditTourpackageBooking : System.Web.UI.Page
{
    UserRegistration objuser = new UserRegistration();
    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    List<TourPackage> listPrice = new List<TourPackage>();
    ManageProperty objMng = new ManageProperty();
    List<ManageProperty> listP = new List<ManageProperty>();
    List<Accomodation> listA = new List<Accomodation>();
    List<Itinerary> listIti = null;
    List<Vehicle> listVeh = null;
    List<SiteSeeing> listSeen = null;
    PickUp objpick = null;
    List<PickUp> listPick = null;
    Accomodation objAcc = new Accomodation();
    PackageDetail objpack = new PackageDetail();
    List<PackageDetail> listPack = new List<PackageDetail>();
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    string strRetval = string.Empty;
    string returnval = string.Empty;
    string message;
    static int rowIndex = -1;
    decimal tadult = 0;
    int busSeat = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Back"] != "1")
            {
                SetInitialRow();
                FillPkg();
                hdnvchTypeId.Value = Request.Form["intTypeId"] == "JTDC04" ? "04" : Request.Form["intTypeId"];
                hddnintLevelDetailId.Value = Request.Form["intLevelDetailId"];
                hddnUserId.Value = Request.Form["RegistrationId"];

                //Request.Form["validTo"] = "20-Jul-2016";
                //HiddenField1.Value = Request.Form["validFrom"];
                //HiddenField2.Value = Request.Form["validTo"];
                if (Request.Form["intLevelDetailId"].ToString() != null)
                {

                    if (Request.Form["RegistrationId"] != null)
                    {

                        objuser.RegistrationId = Convert.ToInt32(Request.Form["RegistrationId"]);
                        objuser.LevelDetailId = Convert.ToInt32(Request.Form["intLevelDetailId"]);

                        GetUserData();

                    }

                }
                if (Request.Form["TourPkgId"] != null)
                {
                    objtour.TourPackageId = Convert.ToInt32(Request.Form["TourPkgId"]);
                    ddlPackage.SelectedValue = Request.Form["TourPkgId"];
                    GetTourData();
                    FillPrice();
                    FillPickUp();
                }


                //if (Request.Form["Boking"] != null)
                //{

                //    GetData();
                //}
                //string script = "$(document).ready(function () { $('[id*=btnNext]').click(); });";
                //ClientScript.RegisterStartupScript(this.GetType(), "load", script, true);
            }
            else
            {
                GetBackButtonDetails();
            }
            FillGSTINState();
            chkGST_CheckedChanged(new object { }, new EventArgs { });
        }
        txtSeat.Attributes.Add("readonly","readonly");
       // txtroom.Attributes.Add("readonly", "readonly");
        txtBookingdt.Attributes.Add("readonly", "readonly");
       
    }
    protected void FillGSTINState()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "FG";

            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            ddlState.DataSource = lstHotelBooking;
            ddlState.DataValueField = "NationalityType";
            ddlState.DataTextField = "Nationality";
            ddlState.DataBind();
            ddlState.Items.Insert(0, new ListItem("--Select--", "0"));


        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }
    protected void GetGSTINS()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "FG";
            objHotelBooking.RoomType = Convert.ToInt32(ddlState.SelectedValue);
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }

            if (ddlState.SelectedValue != "0")
            {
                txtReceivStateCode.Text = lstHotelBooking[0].vchGSTIN;
                txtGSTIN.Text = lstHotelBooking[0].vchGSTIN;
            }
            else
            {
                txtReceivStateCode.Text = string.Empty;
                txtGSTIN.Text = string.Empty;
                hdnGSTIN.Value = string.Empty;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }

    protected void GetBackButtonDetails()
    {
        if (PreviousPage != null)
        {
            if (PreviousPageBackViewState != null)
            {
                txtVisitorNm.Text = ((Label)Page.PreviousPage.FindControl("lblVisitorNm")).Text;
                txtMobile.Text = ((Label)Page.PreviousPage.FindControl("lblMobile")).Text;
                txtEmail.Text = ((Label)Page.PreviousPage.FindControl("lblEmail")).Text;
                txtAddress.Text = ((Label)Page.PreviousPage.FindControl("lblAddress")).Text;

                hdnNoofAdult.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnNoofAdult")).Value;
                hdnNoofChild.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnNoofChild")).Value;

                //for (int i = 1; i <= Convert.ToInt32(hdnNoofAdult.Value); i++)
                //{
                //    ddlAdult.Items.Add(new ListItem(Convert.ToString(i), Convert.ToString(i)));
                //}
                //ddlAdult.Items.RemoveAt(0);
                //ddlAdult.Items.Insert(0, new ListItem("--Select--", "0"));

                //for (int i = 1; i <= Convert.ToInt32(hdnNoofChild.Value); i++)
                //{
                //    ddlChild.Items.Add(new ListItem(Convert.ToString(i), Convert.ToString(i)));
                //}
                //ddlChild.Items.RemoveAt(0);
                //ddlChild.Items.Insert(0, new ListItem("--Select--", "0"));

                //ddlAdult.SelectedValue = ((Label)Page.PreviousPage.FindControl("lblAdult")).Text;
                //ddlChild.SelectedValue = ((Label)Page.PreviousPage.FindControl("lblChild")).Text;
                hdnExtraPrice.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnExtraPrice")).Value;
                hdnvchTypeId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnvchTypeId")).Value;
                //if (Convert.ToInt32(ddlAdult.SelectedValue) > 2)
                //{
                //    ddlChild.Enabled = false;
                //}
                //else
                //{
                //    ddlChild.Enabled = true;
                //}
                //ddlPackage.Text = ((DropDownList)Page.PreviousPage.FindControl("lblPackageName")).SelectedItem.Text;
                ViewState["Accomo"] = PreviousPageBackViewState["Accomo"];
                grvAccomm.DataSource = ViewState["Accomo"] as List<Accomodation>;
                grvAccomm.DataBind();

                //ViewState["Iternary"] = PreviousPageBackViewState["Iternary"];
                //grvItinerary.DataSource = ViewState["Iternary"] as List<Itinerary>;
                //grvItinerary.DataBind();

                ViewState["Vehicle"] = PreviousPageBackViewState["Vehicle"];
                grdVehicle.DataSource = ViewState["Vehicle"] as List<Vehicle>;
                grdVehicle.DataBind();

                ViewState["PaymentDetails"] = PreviousPageBackViewState["PaymentDetails"];
                grdPaymentDetails.DataSource = ViewState["PaymentDetails"] as List<Vehicle>;
                grdPaymentDetails.DataBind();

                txtBookingdt.Text = ((HiddenField)Page.PreviousPage.FindControl("hdnBookingdt")).Value;
                hddnUserId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnUserId")).Value;
                FillPkg();
                ddlPackage.SelectedValue = ((HiddenField)Page.PreviousPage.FindControl("hdnTourPkgId")).Value;
                hddnintLevelDetailId.Value = ((HiddenField)Page.PreviousPage.FindControl("hdnLevelDetlId")).Value;
                FillPickUp();
                ddlPickUp.SelectedValue = ((HiddenField)Page.PreviousPage.FindControl("hdnPickUp")).Value;
                FillPrice();
                ddlprice.SelectedValue = ((HiddenField)Page.PreviousPage.FindControl("hdnPriceID")).Value;
            }
        }
    }

    private StateBag PreviousPageBackViewState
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
    public void GetUserData()
    {

        try
        {

            objuser.Action = "LD";

            List<UserRegistration> list = new List<UserRegistration>();
            using (UserRegistrationBALClient proxy = new UserRegistrationBALClient())
            {
                list = proxy.ListUser(objuser);
            }
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    txtVisitorNm.Text = item.VisitorName;
                    txtMobile.Text = item.Mobile;
                    txtEmail.Text = item.EmailId;
                    txtAddress.Text = item.Addresss;
                    ddlIdentity.SelectedValue = item.IdentityId.ToString();
                    txtIdentity.Text = item.IdentityNo;
                   
                }
            }
        }
        catch (Exception ex)
        {
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
         
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('"+ex.Message+"');", true);
           
        }
    }

    public void GetTourData()
    {

        try
        {

            List<TourPackage> list = new List<TourPackage>();
            listA = new List<Accomodation>();
            listIti = new List<Itinerary>();
            listVeh = new List<Vehicle>();
            listSeen = new List<SiteSeeing>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                //For getting Validate date from and Validate date to.
                objtour.Action = "V";
                list = proxy.GetTourPackage(objtour);
                foreach (var item in list)
                {
                    HiddenField1.Value = item.ValidFrom;
                    HiddenField2.Value = item.ValidTo;
                    hdnExtraPrice.Value = item.numbaseAmt.ToString();
                    if (item.FileId == 1)
                    {
                        item.intNoofPpl = item.intNoofPpl + 1;
                        
                    }

                    hdnNoofAdult.Value = item.intNoofPpl.ToString();
                    hdnNoofChild.Value = item.intNoofChild.ToString();

                    //if (ddlAdult.Items.Count > 1)
                    //{
                    //    ddlAdult.Items.Clear();
                    //    ddlAdult.Items.Add(new ListItem("--Select--", "0"));
                    //}
                    //for (int i = 1; i <= item.intNoofPpl; i++)
                    //{
                    //    ddlAdult.Items.Add(new ListItem(Convert.ToString(i), Convert.ToString(i)));
                    //}
                    //ddlAdult.Items.RemoveAt(0);
                    //ddlAdult.Items.Insert(0, new ListItem("--Select--", "0"));


                    //if (ddlChild.Items.Count > 1)
                    //{
                    //    ddlChild.Items.Clear();
                    //    ddlChild.Items.Add(new ListItem("--Select--", "0"));
                    //}
                    //for (int i = 1; i <= item.intNoofChild; i++)
                    //{
                    //    ddlChild.Items.Add(new ListItem(Convert.ToString(i), Convert.ToString(i)));
                    //}
                    //ddlChild.Items.RemoveAt(0);
                    //ddlChild.Items.Insert(0, new ListItem("--Select--", "0"));


                }

                objtour.Action = "VA";
                listA = proxy.GetAccomodation(objtour);
                grvAccomm.DataSource = listA;
                grvAccomm.DataBind();
                ViewState["Accomo"] = listA;

                //objtour.Action = "VI";
                //listIti = proxy.GetItinerary(objtour);
                //grvItinerary.DataSource = listIti;
                //grvItinerary.DataBind();
                //ViewState["Iternary"] = listIti;

                objtour.Action = "VP";
                listVeh = proxy.GetVehicle(objtour);
                ViewState["Price"] = listVeh;

                if (listVeh.Count == 0)
                {
                    hVehicle.Visible = false;

                }
                else
                {
                    hVehicle.Visible = true;
                }
                grdVehicle.DataSource = listVeh;
                grdVehicle.DataBind();
                ViewState["Vehicle"] = listVeh;
            }

        }
        catch (Exception ex)
        {
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);

            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('"+ ex.Message +"');", true);
        }
    }

    protected void FillPkg()
    {

        try
        {
            objtour.Action = "FP";
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackage(objtour);
            }
            ddlPackage.DataSource = list;
            ddlPackage.DataValueField = "TourPackageId";
            ddlPackage.DataTextField = "PackageName";
            ddlPackage.DataBind();
            ddlPackage.Items.Insert(0, new ListItem("--All--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    protected void FillPrice()
    {

        try
        {
            objtour.Action = "RP";
            objtour.TourPackageId =Convert.ToInt32(ddlPackage.SelectedValue);
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listPrice = proxy.GetTourPackage(objtour);
            }
            //if (listPrice.Count >= 1)
            //{
            //    thvehicle.Visible = true;
            //    thseat.Visible = true;
            //    tdseat.Visible = true;
            //    tdvehicle.Visible = true;
            //}
            //else
            //{
            //    thvehicle.Visible = false;
            //    thseat.Visible = false;
            //    tdseat.Visible = false;
            //    tdvehicle.Visible = false;
            //}
            ddlprice.DataSource = listPrice;
            ddlprice.DataValueField = "PriceId";
            ddlprice.DataTextField = "CatS";
            ddlprice.DataBind();
            ddlprice.Items.Insert(0, new ListItem("--All--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    protected void FillPickUp()
    {

        try
        {
            listPick = new List<PickUp>();
            objpick = new PickUp();
            objpick.Action = "VP";
            objpick.intTourPackageId = Convert.ToInt32(ddlPackage.SelectedValue);
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listPick = proxy.GetPickUpPoint(objpick);
            }
            ddlPickUp.DataSource = listPick;
            ddlPickUp.DataValueField = "intPickUpId";
            ddlPickUp.DataTextField = "vchPickUpPtNm";
            ddlPickUp.DataBind();
            ddlPickUp.Items.Insert(0, new ListItem("--Select--", "0"));
            if (listPick.Count > 0)
            {
                divtagPick.Visible = false;
            }
            else
            {
                divtagPick.Visible = true;
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
  
    string checkoutdate=string.Empty;
    protected void btnChkavl_Click(object sender, EventArgs e)
    {
        try
        {

            
            // if (ddlprice.SelectedValue == "0")
            //{
            //     ddlprice.Focus() ;
            //     ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Please select Price');", true);
            //}
            //else if (ddlAdult.SelectedValue == "0")
            //{
            //    ddlAdult.Focus();
            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Please select No of Adult');", true);
            //}

            if (ddlIdentity.SelectedValue == "0")
            {
                ddlIdentity.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Please Identity Type');", true);
            }
            else if (txtIdentity.Text == string.Empty)
            {
                txtIdentity.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Identity No can not left blank ');", true);
            }
            else if (txtBookingdt.Text == string.Empty)
            {
                txtBookingdt.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Booking date can not left blank');", true);
            }
            else
            {

                int requirdRoom = ((List<PackageDetail>)ViewState["CurrentList"]).Sum(x => x.intRoomNo);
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
                        if (checkoutdate != string.Empty)
                        {
                            objMng.FromDate = checkoutdate;
                        }
                        else
                        {
                            objMng.FromDate = txtBookingdt.Text;
                        }
                        objMng.ToDate = Convert.ToDateTime(objMng.FromDate).AddDays(noOfNights).Date.ToString("dd-MMM-yyyy");
                        //dt.ToString("dd-MMM-yyyy");
                        DateTime dt = Convert.ToDateTime(txtBookingdt.Text).AddDays(noOfNights).Date;
                        listP = new List<ManageProperty>();
                        listP = objPro.ViewPropertyManage(objMng);
                        // add required rooms
                        if (listP.Count >= 1)
                        {
                            //(ViewState["TaxDetails"] as List<TaxDetails>).Where(l => l.TaxID == 4).Select(l => l.TaxAmount).FirstOrDefault().ToString();

                            //listP.Where(l => l.RoomConfigID ==Convert.ToInt32(RoomConfigID.Value)).Select(l => l.AvailableRooms).FirstOrDefault().ToString();

                            //if (listP[0].AvailableRooms >= requirdRoom)

                            if (Convert.ToInt32(listP.Where(l => l.RoomConfigID == Convert.ToInt32(RoomConfigID.Value)).Select(l => l.AvailableRooms).FirstOrDefault().ToString()) >= requirdRoom)
                            {

                                divCkhavl.Visible = true;
                                lblchk.Text = "Tourpackage is available.You can proceed for payment .";
                                lblchk.ForeColor = System.Drawing.Color.Green;
                                checkoutdate = objMng.ToDate;
                            }

                            else
                            {
                                divCkhavl.Visible = true;
                                lblchk.Text = "Sorry you can not book this Package. Choose another package. ";
                                lblchk.ForeColor = System.Drawing.Color.Red;
                                return;

                            }
                        }
                        else
                        {
                            divCkhavl.Visible = true;
                            lblchk.Text = "Package is not available on " + txtBookingdt.Text + ". Please choose another date";
                            lblchk.ForeColor = System.Drawing.Color.Red;
                            return;

                        }

                    }

                }
                btnCalPrice.Visible = true;
               // FillPaymentDetails();
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }



    protected void FillPaymentDetails()
    {
        divPay.Visible = true;
        objtour = new TourPackage();
        listVeh = new List<Vehicle>();
        try
        {

            objtour.Action = "PDD";
           
            objtour.bookingDt = DateTime.Now.Date.ToString("dd-MMM-yyyy");

            //if (Convert.ToInt32(ddlAdult.SelectedValue) > 2)
            //{
            //    objtour.FileId = Convert.ToInt32(ddlAdult.SelectedValue) - 2;
            //}
            //else
            //{
            //    objtour.FileId = 0;
            //}

            //objtour.numDiscountedAmt = (objtour.FileId) * Convert.ToDecimal(hdnExtraPrice.Value);
            //objtour.numbaseAmt = Convert.ToDecimal(ddlprice.SelectedValue) + objtour.numDiscountedAmt;

            objtour.intTourPackageId = Convert.ToInt32(ddlPackage.SelectedValue);
            objtour.PackageDetail = (List<PackageDetail>)ViewState["CurrentList"];

            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listVeh = proxy.GetPaymentDynamicVehicle(objtour);
            }
            ViewState["PaymentDetails"] = listVeh;
            //txtCustomerName.Text = lstHotelBooking[0].CustomerName;
            //txtCustomerName.Enabled = false;
            grdPaymentDetails.DataSource = listVeh;
            grdPaymentDetails.DataBind();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objtour = null;
            list = null;
        }
    }


    protected void grdPaymentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
            //List<TourPackage> lstPayment = (List<TourPackage>)ViewState["PaymentDetails"];
      
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
               Label  lblTaxType=(Label)e.Row.FindControl("lblTaxType");
               if (lblTaxType.Text == "Total Payable")
               {
                   ViewState["TotalPayble"] = lblTaxType.Text;
                   
               }
            }
           
    }
    protected void ddlPackage_SelectedIndexChanged(object sender, EventArgs e)
    {
        objtour.TourPackageId = Convert.ToInt32(ddlPackage.SelectedValue);

        GetTourData();
        FillPrice();
        FillPickUp();
    }

    protected string ValidateAll()
    {
        try
        {
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtVisitorNm, "Guest Name ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateMobile(txtMobile, "Mobile ", "YES");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtEmail, "Email Id ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateEmailTextBox(txtEmail, "Email id ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "Address ", 500);
            if (strRetval != "PASS")
            {
                return strRetval;
            }

            strRetval = CommonHelper.Validatedropdown(ddlPackage, "Select Package ");
            if (strRetval != "PASS")
            {
                return strRetval;
            }

            //strRetval = CommonHelper.Validatedropdown(ddlprice, "Select Vehicle ");
            //if (strRetval != "PASS")
            //{
            //    return strRetval;
            //}
           

            if (txtBookingdt.Text == string.Empty)
            {
                txtBookingdt.Focus();
                return strRetval = "Booking Date can not be left blank ";
            }
            else
            {

                if (CommonHelper.ValidateTextbox_First_Char(txtBookingdt, "Booking Date") != "PASS")
                {
                    txtBookingdt.Focus();
                    return strRetval = CommonHelper.ValidateTextbox_First_Char(txtBookingdt, "Booking Date");
                }


            }

            if (grdPaymentDetails.Rows.Count == 0)
            {
                btnCalPrice.Focus();
                return strRetval = "Please calculate package price ";
            }
          
                
            return "1";
        }
        catch { return ddlPackage.ClientID + ";Sorry ! You can not add Package Details !"; }
    }
    protected void btnNext_Click(object sender, EventArgs e)
    {
        //System.Threading.Thread.Sleep(1000);
        string strRetval = string.Empty;
        string RetValue = string.Empty;

        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {
               
                Server.Transfer("TourpackageBooking.aspx", true);

            }

            else
            {
                strRetval = ValidateAll();
                ScriptManager.RegisterStartupScript(btnNext, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            }
        }

        catch (FaultException ex)
        {
            objtour = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }

    }

    public StateBag ReturnViewState()
    {
        return ViewState;
    }
    protected void txtBookingdt_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //if (txtBookingdt.Text == string.Empty)
            //{
            //    txtBookingdt.Focus();
            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Booking date can not left blank');", true);
            //}

            //else
            //{
            //    if (!(Convert.ToDateTime(txtBookingdt.Text) > DateTime.Now.Date))
            //    {
            //        txtBookingdt.Text = string.Empty;
            //        txtBookingdt.Focus();
            //        ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Booking date should be future date');", true);

            //    }

            //    else if ((Convert.ToDateTime(HiddenField1.Value).Date <= Convert.ToDateTime(txtBookingdt.Text).Date) == true)
            //    {
            //        if ((Convert.ToDateTime(txtBookingdt.Text).Date <= Convert.ToDateTime(HiddenField2.Value).Date) == false)
            //        {

            //            txtBookingdt.Text = string.Empty;
            //            txtBookingdt.Focus();
            //            ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('" + "Package validity date is " + HiddenField1.Value + " to " + HiddenField2.Value + ". Booking date should be with in validity date. " + " ');", true);

            //        }

            //    }
            //    else
            //    {
            //        txtBookingdt.Text = string.Empty;
            //        txtBookingdt.Focus();
            //        ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('" + "Package validity date is " + HiddenField1.Value + " to " + HiddenField2.Value + ". Booking date should be with in validity date. " + " ');", true);

            //    }

            //}
            divCkhavl.Visible = false;
            listPack = new List<PackageDetail>();
            ViewState["CurrentList"] = listPack;
            grdPrice.DataSource = listPack;
            grdPrice.DataBind();
            btnAccomoAddmoreCncle_Click(new object { }, new EventArgs { });
        }
        catch (Exception ex)
        {
            throw ex;
        }
        
    }
    protected string ValidatePassenger()
    {
        try
        {
            if (hdnCatId.Value == "38" || ddlprice.SelectedItem.Text.Contains("Bus"))
            {
                if (ddlAvailableSt.SelectedValue == "0")
                {

                    return ddlAvailableSt.ClientID + ";Please select bus seat !";
                }
            }
            if (txtadult.Text == string.Empty)
            {
                return txtadult.ClientID + ";Please enter Adult !";
            }

            //if (ddlHotelName.SelectedValue == "0" || ddlHotelName.SelectedValue == " ")
            //{
            //    return ddlHotelName.ClientID + ";Please select Hotel Name !";
            //}
            if (txtextpax.Text != "" && txtextpax.Text!="0")
            {
                if (Convert.ToInt32(txtextpax.Text) > 1)
                {
                    return txtextpax.ClientID + ";Extra Pax should not be more than one !";
                }
            }
            int adult = txtadult.Text == "" ? 0 : Convert.ToInt32(txtadult.Text);
            int extpax = txtextpax.Text == "" ? 0 : Convert.ToInt32(txtextpax.Text);
            if (txtSeat.Text != "" && txtSeat.Text!="0")
            {
                if ((adult + extpax) > Convert.ToInt32(txtSeat.Text))
                {
                    return txtadult.ClientID + ";Adult and Extra Pax no can not be more than total seat !";
                }
            }

            if (txtroom.Text == string.Empty)
            {
                return txtroom.ClientID + ";Please enter Room !";
            }

            //if (chkBus.SelectedValue.Length > (adult + extpax))
            //{
            //    return txtadult.ClientID + ";Selected seat should be equal to no of person !";
            //}

            if (hdnCatId.Value == "38" || ddlprice.SelectedItem.Text.Contains("Bus"))
            {

                //int numSelected = 0;
                //foreach (ListItem li in chkBus.Items)
                //{
                //    if (li.Selected)
                //    {
                //        numSelected = numSelected + 1;
                //    }
                //}
                //if (numSelected != (adult + extpax))
                //{
                //    return chkBus.ClientID + ";No of seat should be equal to no of Adult (+9) and Extra Pax !";
                //}

                if (Convert.ToInt32(ddlAvailableSt.SelectedValue) != (adult + extpax))
                {
                    return ddlAvailableSt.ClientID + ";No of bus seat should be equal to no of Adult (+9) and Extra Pax !";
                }

            }



            if (Convert.ToInt32(hdnroomNo.Value) > Convert.ToInt32(txtroom.Text))
            {
                return txtroom.ClientID + ";Check room no !";
            }


            return "1";
        }
        catch { return txtadult.ClientID + ";Sorry ! You can not book package !"; }
    }
    private void SetInitialRow()
    {

        listPack = new List<PackageDetail>();
        try
        {
            ViewState["CurrentList"] = listPack;
            grvAccomm.DataSource = listPack;
            grvAccomm.DataBind();
            if (grvAccomm.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddmore.Text = "Add More";
                grvAccomm.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddmore.Text = "Add";
                grvAccomm.Focus();
            }

        }
        catch { }
        finally { listPack = null; }
    }
    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        try
        {
            Addpackage();


        }
        catch { }
        finally { }
    }
    protected void ClearPackage()
    {
        try
        {
          
            ddlprice.SelectedValue = "0";
            //ddlRoomType.SelectedValue = "0";
            txtSeat.Text = string.Empty;
            txtadult.Text = string.Empty;
            txtchild.Text = string.Empty;
            txtextpax.Text = string.Empty;
            txtroom.Text = string.Empty;
            chkBus.Visible = false;
            thAvailble.Visible = false;
            tdAvail.Visible = false;
            ddlAvailableSt.Items.Clear();
            hdnCatId.Value = "0";
            hdnPrice.Value = "0";

           
        }
        catch { }
        finally { }

    }
    string Bookseats = string.Empty;
    private void Addpackage()
    {
        divPay.Visible = false;
        grdPaymentDetails.DataSource = null;
        grdPaymentDetails.DataBind();
        divCkhavl.Visible = false;
        btnCalPrice.Visible = false;
        List<PackageDetail> listPack = new List<PackageDetail>();
        objpack = new PackageDetail();
        try
        {
            if ((strRetval = ValidatePassenger()) == "1")
            {
                if (ViewState["CurrentList"] != null)
                {
                    listPack = (List<PackageDetail>)ViewState["CurrentList"];
                    if (ddlprice.SelectedValue != "0")
                    {
                        objpack.vchCategory = ddlprice.SelectedItem.Text;
                        objpack.intCategory = Convert.ToInt32(hdnCatId.Value); 
                        objpack.intpriceid = Convert.ToInt32(ddlprice.SelectedValue);       
                        objpack.intSeatNo = Convert.ToInt32(txtSeat.Text);
                        objpack.decvehiclePrc = Convert.ToDecimal(hdnPrice.Value);
                        string[] seats = null;
                        if (hdnCatId.Value == "38" || ddlprice.SelectedItem.Text.Contains("Bus"))
                        {
                          
                            //foreach (ListItem item in chkBus.Items)
                            //{
                            //    if (item.Selected)
                            //    {
                            //        Bookseats = item.Value + "," + Bookseats;
                            //    }
                            //    //else
                            //    //{
                            //    //    Bookseats = " ";
                            //    //}
                            //}
                           
                            //objpack.vchRoomType = Bookseats.Substring(0, Bookseats.Length - 1);
                            //seats = objpack.vchRoomType.Split(',');
                            objpack.intNoOfNight = Convert.ToInt32(ddlAvailableSt.SelectedValue);// for bus
                            objpack.decvehiclePrc = (Convert.ToDecimal(hdnPrice.Value) * Convert.ToInt32(ddlAvailableSt.SelectedValue));
                        }
                        else
                        {
                            objpack.vchRoomType = string.Empty;
                        }
                   
                       
                    }
                    
                    objpack.intAdult = Convert.ToInt32(txtadult.Text);
                    if (txtchild.Text != "")
                    {
                        objpack.intChild = Convert.ToInt32(txtchild.Text);
                    }
                    if (txtextpax.Text != "")
                    {
                        objpack.intExtPax = Convert.ToInt32(txtextpax.Text);
                    }
                    objpack.intRoomNo = Convert.ToInt32(txtroom.Text);

                   // objpack.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objpack.slno = listPack.Count + 1;
                   



                    if (btnAddmore.Text == "Add More" || btnAddmore.Text == "Add")
                    {
                        //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
                        //if (listItem.Any(c=>c.intSqNo==Convert.ToInt32( txtsqno.Text) && c.HotelName==Convert.ToInt32(ddlHotelName.SelectedValue) && c.NoOfNight==Convert.ToInt32(txtNoNights.Text) && c.NoOfDays==Convert.ToInt32(txtNoDays.Text)))
                        //{
                        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Detail is not allowed !');", true);
                        //}
                        //if (listAcc.Any(c => c.intHotelName == Convert.ToInt32(ddlHotelName.SelectedValue)))
                        //{
                        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Detail is not allowed !');", true);
                        //    return;
                        //}

                        //else
                        //{
                            listPack.Add(objpack);
                            ClearPackage();
                        //}
                    }
                    else
                    {
                        if (ViewState["UpdateRowIndex"] != null)
                        {
                            listPack = (List<PackageDetail>)ViewState["CurrentList"];




                            //if (hdnAcc1.Value == "0")
                            //{

                                //if (listAcc.Any(c => c.intHotelName == Convert.ToInt32(ddlHotelName.SelectedValue) && c.SlNo != rowIndex))
                                //{
                                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Detail is not allowed !');", true);
                                //    return;
                                //}



                                //else
                                //{
                                    listPack.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                    objpack.slno = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                    listPack.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objpack);
                                    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                    ClearPackage();
                                    btnAddmore.Text = "Add More";
                                //}


                            //}


                            //else
                            //{


                            //    if (listAcc.Any(c => c.intHotelName == Convert.ToInt32(ddlHotelName.SelectedValue) && c.intAccomodationId != Convert.ToInt32(hdnAcc1.Value)))
                            //    {
                            //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Detail is not allowed !');$('#" + ddlHotelName.ClientID + "').scrollView();", true);
                            //        return;
                            //    }



                            //    else
                            //    {
                            //        listAcc.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                            //        objacc.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                            //        listAcc.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objacc);
                            //        //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                            //        ClearAccommodation();
                            //        btnAddmore.Text = "Add More";
                            //    }


                            //}


                        }
                    }
                    ViewState["CurrentList"] = listPack;
                    grdPrice.DataSource = listPack;
                    grdPrice.DataBind();
                    //if (listPrice.Count >= 1)
                    //{
                    //    grdPrice.Columns[1].Visible = true;
                    //    grdPrice.Columns[2].Visible = true;
                    //}
                    //else
                    //{
                    //    grdPrice.Columns[1].Visible = false;
                    //    grdPrice.Columns[2].Visible = false;
                    //}

                    rowIndex = -1;
                    if (grdPrice.Rows.Count > 0 && btnAddmore.Text != "Update")
                    {
                        //btnSubmit.Enabled = true;
                        btnAddmore.Text = "Add More";
                        grdPrice.Focus();
                    }
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", " document.getElementById("mainContent_ancAddMore").focus();", true);
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not book package.", true);
                }
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
            }
        }
        catch { listPack = null; objpack = null; }
        finally { listPack = null; objpack = null; }
    }

    protected void btnAccomoAddmoreCncle_Click(object sender, EventArgs e)
    {
        if (thvehicle.Visible == true)
        {
            ddlprice.SelectedValue = "0";
            txtSeat.Text = string.Empty;
        }
        
        txtadult.Text = string.Empty;
        txtchild.Text = string.Empty;
        txtextpax.Text = string.Empty;
        txtroom.Text = string.Empty;
        chkBus.Visible = false;
        if (grdPrice.Rows.Count > 0)
        {
            btnAddmore.Text = "Add More";
        }
        else
        {

            btnAddmore.Text = "Add";

        }
        thAvailble.Visible = false;
        tdAvail.Visible = false;
        ddlAvailableSt.Items.Clear();
        hdnCatId.Value = "0";
        hdnPrice.Value = "0";
        rowIndex = -1;

    }
    protected void grdPrice_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        string[] seats = null;
        divPay.Visible = false;
        grdPaymentDetails.DataSource = null;
        grdPaymentDetails.DataBind();
        divCkhavl.Visible = false;
        btnCalPrice.Visible = false;
        listPack = new List<PackageDetail>();
        try
        {
            //ClearAccommodation();
            if (ViewState["CurrentList"] != null)
            {
                ViewState["UpdateRowIndex"] = e.RowIndex;
                rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                // listItem = (List<TourPackage>)ViewState["CurrentList"];
                ddlprice.SelectedValue = ((HiddenField)(grdPrice.Rows[e.RowIndex].FindControl("hdnPriceId"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdPrice.Rows[e.RowIndex].FindControl("hdnPriceId"))).Value.ToString();
                ddlprice_SelectedIndexChanged(new object { }, new EventArgs { });
                if (((Label)(grdPrice.Rows[e.RowIndex].FindControl("lblSeatNO"))).Text != "")
                {
                    //seats = ((Label)(grdPrice.Rows[e.RowIndex].FindControl("lblSeatNO"))).Text.Trim().ToString().Split(',');
                    ////attr('checked','checked');
                    //for (int i = 0; i < seats.Length; i++)
                    //{
                    //    foreach (ListItem item in chkBus.Items)
                    //    {
                    //        if (item.Value==seats[i])
                    //        {
                    //            item.Selected=true;
                    //        }
                    //        //else
                    //        //{
                    //        //    Bookseats = " ";
                    //        //}
                    //    }
                    //}
                }

                txtSeat.Text = grdPrice.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                if (((HiddenField)(grdPrice.Rows[e.RowIndex].FindControl("hdnCatid"))).Value.ToString() == "38")
                {
                    thAvailble.Visible = true;
                    tdAvail.Visible = true;
                    ddlAvailableSt.SelectedValue = ((Label)(grdPrice.Rows[e.RowIndex].FindControl("lblSeatNO"))).Text.ToString() == "" ? "0" : ((Label)(grdPrice.Rows[e.RowIndex].FindControl("lblSeatNO"))).Text.ToString();
                }
                else
                {
                    thAvailble.Visible = false;
                    tdAvail.Visible = false;
                }
                txtadult.Text = grdPrice.Rows[e.RowIndex].Cells[4].Text.Trim().ToString();
                txtchild.Text = grdPrice.Rows[e.RowIndex].Cells[5].Text.Trim().ToString();
                txtextpax.Text = grdPrice.Rows[e.RowIndex].Cells[6].Text.Trim().ToString();
                txtroom.Text = grdPrice.Rows[e.RowIndex].Cells[7].Text.Trim().ToString();
               

                //hdnAcc1.Value = ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString();
               // ddlRoomType.SelectedValue = ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnR"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnR"))).Value.ToString();
              
                btnAddmore.Text = "Update";
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
            }
        }
        catch { listPack = null; }
        finally { listPack = null; }
    }
    protected void grdPrice_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        if (ViewState["CurrentList"] != null)
        {
            divPay.Visible = false;
            grdPaymentDetails.DataSource = null;
            grdPaymentDetails.DataBind();
            divCkhavl.Visible = false;
            btnCalPrice.Visible = false;
            ClearPackage();
            listPack = new List<PackageDetail>();
            try
            {
                listPack = (List<PackageDetail>)ViewState["CurrentList"];
                listPack.RemoveAt(e.RowIndex);
                ViewState["CurrentList"] = listPack;
                grdPrice.DataSource = listPack;
                grdPrice.DataBind();
                //if (listPrice.Count >= 1)
                //{
                //    grdPrice.Columns[1].Visible = true;
                //    grdPrice.Columns[2].Visible = true;
                //}
                //else
                //{
                //    grdPrice.Columns[1].Visible = false;
                //    grdPrice.Columns[2].Visible = false;
                //}
                //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";


                if (grdPrice.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddmore.Text = "Add More";
                    grdPrice.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddmore.Text = "Add";
                    grdPrice.Focus();
                }


            }
            catch { listPack = null; }
            finally { listPack = null; }
        }
    }
    protected void ddlVehiclCat_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (ddlVehiclCat.SelectedValue == "38" || ddlVehiclCat.SelectedItem.Text.Contains("Bus"))
        //{
        //    trSeatNo.Visible = true;
        //    thSeatNo.Visible = true;
        //    thbus.Visible = true;
        //    Tdbusname.Visible = true;

        //}
        //else
        //{
        //    trSeatNo.Visible = false;
        //    thSeatNo.Visible = false;
        //    thbus.Visible = false;
        //    Tdbusname.Visible = false;
        //    txtSeatNo.Text = string.Empty;
        //    txtbusName.Text = string.Empty;
        //}

    }
    //protected void ddlAdult_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (Convert.ToInt32(ddlAdult.SelectedValue) > 2)
    //    {
    //        ddlChild.Enabled = false;
    //    }
    //    else
    //    {
    //        ddlChild.Enabled = true;
    //    }
    //}
    protected void txtadult_TextChanged(object sender, EventArgs e)
    {
       
        decimal adult = txtadult.Text == "" ? 0 : Convert.ToDecimal(txtadult.Text);
        decimal extPax = txtextpax.Text == "" ? 0 : Convert.ToDecimal(txtextpax.Text);
        tadult = Math.Ceiling((adult) / 2);
        txtroom.Text = tadult.ToString();
        hdnroomNo.Value = tadult.ToString(); 
        
    }
    protected void txtextpax_TextChanged(object sender, EventArgs e)
    {
        decimal adult = txtadult.Text == "" ? 0 : Convert.ToDecimal(txtadult.Text);
        decimal extPax = txtextpax.Text == "" ? 0 : Convert.ToDecimal(txtextpax.Text);
        tadult = Math.Ceiling((adult + extPax) / 2);
        txtroom.Text = tadult.ToString(); ;
    }
    private void bindseats(int seatno, CheckBoxList chlkist)
    {

        System.Data.DataTable seats = new System.Data.DataTable();
        System.Data.DataColumn id = new System.Data.DataColumn("id");
        seats.Columns.Add(id);
        System.Data.DataRow r = null;
        for (int i = 1; i <= seatno; i++)
        {
            r = seats.NewRow();
            r["id"] = i.ToString();
            seats.Rows.Add(r);
        }
        chlkist.DataTextField = "id";
        chlkist.DataValueField = "id";
        chlkist.DataSource = seats;
        chlkist.DataBind();
    }
    protected void ddlprice_SelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
            if (ddlprice.SelectedValue != "0")
            {
                if (txtBookingdt.Text == string.Empty)
                {
                    //txtBookingdt.Focus();
                    ddlprice.SelectedValue = "0";
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtBookingdt.ClientID + "').focus();alert('Please enter Booking Date !');", true);


                }
                else
                {
                    list = new List<TourPackage>();
                    objtour.Action = "GPRC";
                    objtour.TourPackageId = Convert.ToInt32(ddlPackage.SelectedValue);
                    objtour.intFileId = Convert.ToInt32(ddlprice.SelectedValue);//Price Id
                    objtour.bookingDt = txtBookingdt.Text;
                    using (TourManagementBALClient proxy = new TourManagementBALClient())
                    {
                        list = proxy.GetTourPackage(objtour);
                    }

                    if (list.Count > 0)
                    {
                        txtSeat.Text = list[0].intDefault.ToString();
                        hdnPrice.Value = list[0].Price;
                        hdnCatId.Value = list[0].CatId.ToString();
                        if (ddlprice.SelectedItem.Text.Contains("Bus") || list[0].CatId == 38)
                        {
                            thAvailble.Visible = true;
                            tdAvail.Visible = true;
                            ddlAvailableSt.Items.Clear();
                            if (ViewState["CurrentList"] != null)
                            {
                                listPack = new List<PackageDetail>();
                                listPack = (List<PackageDetail>)ViewState["CurrentList"];
                                if (rowIndex == -1)
                                {
                                    busSeat = Convert.ToInt32(listPack.Where(l => l.intpriceid == Convert.ToInt32(ddlprice.SelectedValue)).Sum(l => l.intNoOfNight));
                                }
                                else
                                {
                                    busSeat = Convert.ToInt32(listPack.Where(l => l.intpriceid == Convert.ToInt32(ddlprice.SelectedValue) && (l.slno!=rowIndex)).Sum(l => l.intNoOfNight));
                                }

                            }

                            for (int i = 1; i <= list[0].DiscountId - busSeat; i++)
                            {
                                ddlAvailableSt.Items.Add(new ListItem(i.ToString(), i.ToString()));
                            }
                            ddlAvailableSt.Items.Insert(0, new ListItem("--Select--", "0"));

                            //bindseats(list[0].intDefault, chkBus);
                            //string[] seats = null;
                            //if (list[0].CatS != "")
                            //{
                            //    seats = list[0].CatS.Split(',');
                            //    for (int i = 0; i < seats.Length; i++)
                            //    {
                            //        if (seats[i].ToString() != "0")
                            //        {
                            //            chkBus.Items.FindByValue(seats[i].ToString()).Enabled = false;
                            //        }
                            //    }
                            //}


                        }
                        else
                        {
                            thAvailble.Visible = false;
                            tdAvail.Visible = false;
                            //lblthSeat.Text = "Seats";
                            //chkBus.Visible = false;
                            //trbus.Visible = false;
                        }

                    }
                    else
                    {
                        txtSeat.Text = "";
                        hdnPrice.Value = "0";
                        chkBus.Visible = false;

                    }

                }
            }
            else
            {
                hdnCatId.Value = "0";
                hdnPrice.Value = "0";
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    protected void btnCalPrice_Click(object sender, EventArgs e)
    {
        FillPaymentDetails();
    }
    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetGSTINS();
    }
    protected void chkGST_CheckedChanged(object sender, EventArgs e)
    {
        if (chkGST.Checked)
        {
            divGst.Visible = true;
        }
        else
        {
            divGst.Visible = false;
            txtReceiverName.Text = string.Empty;
            txtReceAddress.Text = string.Empty;
            ddlState.SelectedIndex = 0;
            txtReceivStateCode.Text = string.Empty;
            txtGSTIN.Text = string.Empty;
        }
    }
}
