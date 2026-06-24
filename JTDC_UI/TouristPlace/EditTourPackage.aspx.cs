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
using System.Configuration;
using MailEngine;
using System.IO;
using HotelManagement;


public partial class TouristPlace_EditTourPackagee : System.Web.UI.Page
{
    UserRegistration objuser = new UserRegistration();
    TourPackage objtour = new TourPackage();
    List<TourPackage> list = new List<TourPackage>();
    ManageProperty objMng = new ManageProperty();
    List<ManageProperty> listP = new List<ManageProperty>();
    List<Accomodation> listA = new List<Accomodation>();
    List<PackageDetail> listPack = new List<PackageDetail>();
    Accomodation objAcc = new Accomodation();
    PickUp objpick = null;
    List<PickUp> listPick = null;
    Vehicle objveh = null;
    List<Vehicle> listVeh = null;
    PackageDetail objpack = new PackageDetail();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    string strRetval = string.Empty;
    string returnval = string.Empty;
    string message;
    char[] chararry = { '<', '>', '\'', '\"', '&', '%', '!', '=' };
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    static int rowIndex = -1;
    decimal tadult = 0;
    int busSeat = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!IsPostBack)
        {
            SetInitialRow();
            FillPkg();
            FillIdentityType();
            FillGSTINState();
            if (Request.QueryString["TourPkgId"] != null)
            {
                objtour.TourPackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["TourPkgId"]));
                ddlPackage.SelectedValue =Server.UrlDecode( Request.QueryString["TourPkgId"]);

                GetTourData();
                FillPrice();
                FillPickUp();
            }
            //if(!string.IsNullOrEmpty(Request.QueryString["ValidFrom"]))
            //{
            //    HiddenField1.Value=Request.QueryString["ValidFrom"].ToString();
            //}
            //if (!string.IsNullOrEmpty(Request.QueryString["ValidTo"]))
            //{
            //    HiddenField2.Value = Request.QueryString["ValidTo"].ToString();
            //}
            trIssueDt.Visible = false;
            trChqDDNo.Visible = false;
            trRef.Visible = false;
            txtPymntDate.Attributes.Add("readonly","true");
            txtBookingdt.Attributes.Add("readonly","true");
            txtSeat.Attributes.Add("readonly", "readonly");
        
        }
    }
    protected void FillIdentityType()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "IT";
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            ddlIdentityType.DataSource = lstHotelBooking;
            ddlIdentityType.DataValueField = "IdentityTypeID";
            ddlIdentityType.DataTextField = "IdentityTypeName";
            ddlIdentityType.DataBind();
            ddlIdentityType.Items.Insert(0, new ListItem("--Select--", "0"));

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
   
    public void GetTourData()
    {

        try
        {

            List<TourPackage> list = new List<TourPackage>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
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

                    //for (int i = 1; i <= item.intNoofPpl; i++)
                    //{
                    //    ddlAdult.Items.Add( new ListItem(Convert.ToString(i), Convert.ToString(i)));
                    //}
                    //ddlAdult.Items.RemoveAt(0);
                    //ddlAdult.Items.Insert(0, new ListItem("--Select--", "0"));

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

                objtour.Action = "VP";
                listVeh = proxy.GetVehicle(objtour);
                ViewState["Price"] = listVeh;
                grdVehicle.DataSource = listVeh;
                grdVehicle.DataBind();
                ViewState["Vehicle"] = listVeh;
                if (listVeh.Count == 0)
                {
                    hvehicle.Visible = false;
                }
                else
                {
                    hvehicle.Visible = true;
                }

                //objtour.Action = "RA";
                //list = proxy.GetTourPackage(objtour);
                //grvAccomm.DataSource = list;
                //grvAccomm.DataBind();

                //objtour.Action = "RI";
                //list = proxy.GetTourPackage(objtour);
                //grvItinerary.DataSource = list;
                //grvItinerary.DataBind();

                //objtour.Action = "RP";
                //list = proxy.GetTourPackage(objtour);
                //grdVehicle.DataSource = list;
                //grdVehicle.DataBind();

            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }

    protected void FillPrice()
    {

        try
        {
            objtour.Action = "RP";
            objtour.TourPackageId = Convert.ToInt32(ddlPackage.SelectedValue);
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                list = proxy.GetTourPackage(objtour);
            }
            ddlprice.DataSource = list;
            ddlprice.DataValueField = "PriceId";
            ddlprice.DataTextField = "CatS";
            ddlprice.DataBind();
            ddlprice.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    private void ClearData()
    {
        //lblAftrDisAmt.Text = "0.00";
        //lblPaybleAmt.Text = "0.00";
        //lblServiceTax.Text = "0.00";
        //lblLuxuryTax.Text = "0.00";

    }



    protected void btnChkavl_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string checkoutdate = string.Empty;
        if ((strRetval = ValidateForChkAvl()) == "1")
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
                       // DateTime dt = Convert.ToDateTime(txtBookingdt.Text).AddDays(noOfNights).Date;
                        listP = new List<ManageProperty>();
                        listP = objPro.ViewPropertyManage(objMng);
                        if (listP.Count >= 1)
                        {
                            //if (listP[0].AvailableRooms >= requirdRoom)
                            //{
                            var rm = listP.Where(l => l.RoomConfigID == Convert.ToInt32(RoomConfigID.Value)).Select(l => l.AvailableRooms).FirstOrDefault().ToString();
                            if (Convert.ToInt32(listP.Where(l => l.RoomConfigID == Convert.ToInt32(RoomConfigID.Value)).Select(l => l.AvailableRooms).FirstOrDefault().ToString()) >= requirdRoom)
                            {

                                objAcc = new Accomodation();
                                objAcc.ToDate = objMng.ToDate;
                                objAcc.intHotelName = Convert.ToInt32(PropertyID.Value);

                                objAcc.FromDate = objMng.FromDate;

                                objAcc.intRoomType = Convert.ToInt32(RoomConfigID.Value);
                                listA.Add(objAcc);

                                divCkhavl.Visible = true;
                                lblchk.Text = "Tourpackage is available.You can proceed for Next Process .";
                                lblchk.ForeColor = System.Drawing.Color.Green;
                                checkoutdate = objMng.ToDate;
                                btnCalPrice.Visible = true;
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
            ViewState["listAccomodation"] = listA;
            checkoutdate = string.Empty;
           
            
        }
        else
        {
            string[] outValues = strRetval.Split(';');
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
            outValues = null;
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
            objtour.intTourPackageId = Convert.ToInt32(ddlPackage.SelectedValue);
            objtour.PackageDetail = (List<PackageDetail>)ViewState["CurrentList"];
            //if(Convert.ToInt32(ddlAdult.SelectedValue)>2)
            //    {
            //        objtour.FileId = Convert.ToInt32(ddlAdult.SelectedValue) - 2;
            //    }
            //    else
            //    {
            //        objtour.FileId=0;
            //    }
            //objtour.numDiscountedAmt = (objtour.FileId) * Convert.ToDecimal(hdnExtraPrice.Value);
            //objtour.numbaseAmt = Convert.ToDecimal(ddlprice.SelectedValue)+objtour.numDiscountedAmt;
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listVeh = proxy.GetPaymentDynamicVehicle(objtour);
            }
                
                
            ViewState["PaymentDetails"] = listVeh;
            //txtCustomerName.Text = lstHotelBooking[0].CustomerName;
            //txtCustomerName.Enabled = false;
            grdPaymentDetails.DataSource = listVeh;
            grdPaymentDetails.DataBind();
            if (grdPaymentDetails.Rows.Count > 0)
            {

                trMdPay.Visible = true;
                trPaydt.Visible = true;


            }

            else
            {
                trMdPay.Visible = false;
                trPaydt.Visible = false;
            }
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
  
    protected void ddlPackage_SelectedIndexChanged(object sender, EventArgs e)
    {
        objtour.TourPackageId = Convert.ToInt32(ddlPackage.SelectedValue);

        GetTourData();
        FillPrice();


    }

    protected string ValidateAll()
    {
        try
        {
            if (ddlPackage.SelectedValue == "0")
            {
                return ddlPackage.ClientID + ";Please select Package !";
            }
            //if (ddlprice.SelectedValue == "0")
            //{
            //    return ddlprice.ClientID + ";Please select Price!";
            //}
            if (txtBookingdt.Text == string.Empty)
            {
                return txtBookingdt.ClientID + ";Please enter Booking Date !";
            }
            if (txtNm.Text == string.Empty)
            {
                return txtNm.ClientID + ";Please enter Guest Name !";
            }
            else
            {
                if (txtNm.Text[0] == '!' || txtNm.Text[0] == '@' || txtNm.Text[0] == '#' || txtNm.Text[0] == '$' || txtNm.Text[0] == '%' || txtNm.Text[0] == '^' || txtNm.Text[0] == '&' ||
                    txtNm.Text[0] == '*' || txtNm.Text[0] == '(' || txtNm.Text[0] == ')' || txtNm.Text[0] == '-' || txtNm.Text[0] == '_' || txtNm.Text[0] == '+' || txtNm.Text[0] == '=' ||
                    txtNm.Text[0] == '{' || txtNm.Text[0] == '}' || txtNm.Text[0] == '[' || txtNm.Text[0] == ']' || txtNm.Text[0] == '|' || txtNm.Text[0] == ';' || txtNm.Text[0] == ':' || 
                    txtNm.Text[0] == '<' || txtNm.Text[0] == '>' ||txtNm.Text[0] == '?'  || txtNm.Text[0] == ',' || txtNm.Text[0] == '.' || txtNm.Text[0] == '/' || txtNm.Text[0] == '\\' ||
                    txtNm.Text[0] == '~' || txtNm.Text[0] == '`' || txtNm.Text[0] == '\''|| txtNm.Text[0] == '\"')
                {

                    return txtNm.ClientID + ";Cannot allow special characters in 1st place of Guest Name !";

                }
               
                if (chararry.Any(c => txtNm.Text.Contains(c)))
                {
                    return txtNm.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Guest Name !";


                }
            }
            if (txtMbl.Text == string.Empty)
            {
                return txtMbl.ClientID + ";Please Mobile No. !";
            }
            else
            {
                if (txtMbl.Text[0] == '!' || txtMbl.Text[0] == '@' || txtMbl.Text[0] == '#' || txtMbl.Text[0] == '$' || txtMbl.Text[0] == '%' || txtMbl.Text[0] == '^' || txtMbl.Text[0] == '&' ||
                     txtMbl.Text[0] == '*' || txtMbl.Text[0] == '(' || txtMbl.Text[0] == ')' || txtMbl.Text[0] == '-' || txtMbl.Text[0] == '_' || txtMbl.Text[0] == '+' || txtMbl.Text[0] == '=' ||
                     txtMbl.Text[0] == '{' || txtMbl.Text[0] == '}' || txtMbl.Text[0] == '[' || txtMbl.Text[0] == ']' || txtMbl.Text[0] == '|' || txtMbl.Text[0] == ';' || txtMbl.Text[0] == ':' ||
                     txtMbl.Text[0] == '<' || txtMbl.Text[0] == '>' || txtMbl.Text[0] == '?' || txtMbl.Text[0] == ',' || txtMbl.Text[0] == '.' || txtMbl.Text[0] == '/' || txtMbl.Text[0] == '\\' ||
                     txtMbl.Text[0] == '~' || txtMbl.Text[0] == '`' || txtMbl.Text[0] == '\'' || txtMbl.Text[0] == '\"')
                {

                    return txtMbl.ClientID + ";Cannot allow special characters in 1st place of Mobile No. !";

                }
                if (chararry.Any(c => txtMbl.Text.Contains(c)))
                {
                    return txtMbl.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Mobile No. !";


                }
            }
            if (txtEmailId.Text == string.Empty)
            {
                return txtEmailId.ClientID + ";Please Email-Id !";
            }
            else
            {
                if (txtEmailId.Text[0] == '!' || txtEmailId.Text[0] == '@' || txtEmailId.Text[0] == '#' || txtEmailId.Text[0] == '$' || txtEmailId.Text[0] == '%' || txtEmailId.Text[0] == '^' || txtEmailId.Text[0] == '&' ||
                    txtEmailId.Text[0] == '*' || txtEmailId.Text[0] == '(' || txtEmailId.Text[0] == ')' || txtEmailId.Text[0] == '-' || txtEmailId.Text[0] == '_' || txtEmailId.Text[0] == '+' || txtEmailId.Text[0] == '=' ||
                    txtEmailId.Text[0] == '{' || txtEmailId.Text[0] == '}' || txtEmailId.Text[0] == '[' || txtEmailId.Text[0] == ']' || txtEmailId.Text[0] == '|' || txtEmailId.Text[0] == ';' || txtEmailId.Text[0] == ':' ||
                    txtEmailId.Text[0] == '<' || txtEmailId.Text[0] == '>' || txtEmailId.Text[0] == '?' || txtEmailId.Text[0] == ',' || txtEmailId.Text[0] == '.' || txtEmailId.Text[0] == '/' || txtEmailId.Text[0] == '\\' ||
                    txtEmailId.Text[0] == '~' || txtEmailId.Text[0] == '`' || txtEmailId.Text[0] == '\'' || txtEmailId.Text[0] == '\"')
                {

                    return txtEmailId.ClientID + ";Cannot allow special characters in 1st place of Email-Id !";

                }
                if (chararry.Any(c => txtEmailId.Text.Contains(c)))
                {
                    return txtEmailId.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Email-Id !";


                }
            }

            if (txtAddrss.Text == string.Empty)
            {
                return txtAddrss.ClientID + ";Please enter Address !";
            }
            else
            {
                if (txtAddrss.Text[0] == '!' || txtAddrss.Text[0] == '@' || txtAddrss.Text[0] == '#' || txtAddrss.Text[0] == '$' || txtAddrss.Text[0] == '%' || txtAddrss.Text[0] == '^' || txtAddrss.Text[0] == '&' ||
                    txtAddrss.Text[0] == '*' || txtAddrss.Text[0] == '(' || txtAddrss.Text[0] == ')' || txtAddrss.Text[0] == '-' || txtAddrss.Text[0] == '_' || txtAddrss.Text[0] == '+' || txtAddrss.Text[0] == '=' ||
                    txtAddrss.Text[0] == '{' || txtAddrss.Text[0] == '}' || txtAddrss.Text[0] == '[' || txtAddrss.Text[0] == ']' || txtAddrss.Text[0] == '|' || txtAddrss.Text[0] == ';' || txtAddrss.Text[0] == ':' ||
                    txtAddrss.Text[0] == '<' || txtAddrss.Text[0] == '>' || txtAddrss.Text[0] == '?' || txtAddrss.Text[0] == ',' || txtAddrss.Text[0] == '.' || txtAddrss.Text[0] == '/' || txtAddrss.Text[0] == '\\' ||
                    txtAddrss.Text[0] == '~' || txtAddrss.Text[0] == '`' || txtAddrss.Text[0] == '\''|| txtAddrss.Text[0] == '\"')
                {

                    return txtAddrss.ClientID + ";Cannot allow special characters in 1st place of Address !";

                }
                //if (chararry.Any(c => txtAddrss.Text.Contains(c)))
                //{

                //    return txtAddrss.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Address !";


                //}
            }


            if (rdbModPymnt.SelectedValue != "1" && rdbModPymnt.SelectedValue != "4")
            {
                if (txtIssueDate.Text == string.Empty)
                {
                    return txtIssueDate.ClientID + ";Please enter Issue Date !";
                }
                if (txtChqDDNo.Text == string.Empty)
                {
                    return txtChqDDNo.ClientID + ";Please enter Cheque/DD No. !";
                }

            }

            if (rdbModPymnt.SelectedValue == "4")
            {
                if (txtRefNo.Text == string.Empty)
                {
                    return txtRefNo.ClientID + ";Please enter Reference No. !";
                }
            }
            if (txtPymntDate.Text == string.Empty)
            {
                return txtPymntDate.ClientID + ";Please enter Payment Date !";
            }
            if (ViewState["listAccomodation"] == null)
            {
                return grvAccomm.ClientID + ";Please add accomodation !";
            }





            return "1";
        }
        catch { return ddlPackage.ClientID + ";Sorry ! You can not add Package Details !"; }
    }

    protected string ValidateForChkAvl()
    {
        try
        {
            //if (ddlprice.SelectedValue == "0")
            //{
            //    return ddlprice.ClientID + ";Please select Price !";
            //}
           
            if (txtBookingdt.Text == string.Empty)
            {
                return txtBookingdt.ClientID + ";Please enter Booking Date !";
            }
            //if (ddlAdult.SelectedValue == "0")
            //{
            //    return ddlAdult.ClientID + ";Please select No of Adult !";
            //}
            return "1";
        }
        catch { return ddlPackage.ClientID + ";Sorry ! You can not add Package Details !"; }
    }
    string status;
    /// <summary>
    /// Check Bus Availability
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// 
    public string CheckAvailability()
    {
        listPack = new List<PackageDetail>();
        objpack = new PackageDetail();
        listPack = (List<PackageDetail>)ViewState["CurrentList"];

        foreach (GridViewRow row in grdPrice.Rows)
        {
            HiddenField hdnCatid = (HiddenField)(row.FindControl("hdnCatid"));
            HiddenField hdnPriceId = (HiddenField)(row.FindControl("hdnPriceId"));
            if (hdnCatid.Value == "38")
            {
                list = new List<TourPackage>();
                objtour.Action = "GPRC";
                objtour.TourPackageId = Convert.ToInt32(ddlPackage.SelectedValue);
                // Tour package price id
                objtour.intFileId = Convert.ToInt32(hdnPriceId.Value);
                objtour.bookingDt = txtBookingdt.Text;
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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;

        try
        {

           
                if ((strRetval = ValidateAll()) == "1")
                {


                    if (CheckAvailability() == "1")
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Available seat(s) are not enough. So Package can not be booked. Choose another booking date or you may change package.');", true);
                        return;
                    }

                    else
                    {
                        objtour = new TourPackage();
                        objtour.vchTypeId = Request.QueryString["intTypeId"];
                        objtour.intUserType = Convert.ToInt32(Request.QueryString["intUserType"]);
                        objtour.intUserId = Convert.ToInt32(Request.QueryString["RegistrationId"]);
                        objtour.TourPackageId = Convert.ToInt32(ddlPackage.SelectedValue);
                        //objtour.numbaseAmt = lbltotBill.Text;
                        //objtour.numDiscountedAmt = lblAftrDisAmt.Text == "" ? "0.00" : lblAftrDisAmt.Text;
                        //if (lblAftrDisAmt.Text == "")
                        //{
                        //    objtour.numDiscountedAmt = "0.00";
                        //}
                        //objtour.numLuxuryTax = lblLuxuryTax.Text == "" ? "0.00" : lblLuxuryTax.Text;
                        //objtour.numServixTaxAmt = lblServiceTax.Text == "" ? "0.00" : lblServiceTax.Text;
                        objtour.Vehicle = ViewState["PaymentDetails"] as List<Vehicle>;
                        //objtour.numTotalAmt = lblPaybleAmt.Text;
                        objtour.bookingDt = txtBookingdt.Text;
                        objtour.dtPayment = txtPymntDate.Text;
                        objtour.dtIssudate = txtIssueDate.Text;
                        objtour.vchChqueDDNo = txtChqDDNo.Text;
                        if (rdbModPymnt.SelectedValue == "4")
                        {
                            objtour.vchChqueDDNo = txtRefNo.Text;
                        }
                        objtour.intPaymentmode = Convert.ToInt32(rdbModPymnt.SelectedValue);
                        objtour.vchVisitorName = txtNm.Text;
                        objtour.vchMobile = txtMbl.Text;
                        objtour.vchEmailId = txtEmailId.Text;
                        objtour.vchAddress = txtAddrss.Text;
                        objtour.intUserType = 20;
                        objtour.PaymentSts = 1;
                        objtour.intBookingType = 2;
                        objtour.vchTypeId = "04";
                        objtour.intPickUpId = Convert.ToInt32(ddlPickUp.SelectedValue);
                        // objtour.intNoofChild = Convert.ToInt32(ddlChild.SelectedValue);
                        // objtour.intNoofPpl = Convert.ToInt32(ddlAdult.SelectedValue);
                        // No of Extra Person 
                        //if(Convert.ToInt32(ddlAdult.SelectedValue)>2)
                        //{
                        //    objtour.FileId = Convert.ToInt32(ddlAdult.SelectedValue) - 2;
                        //    objtour.decbaseAmt = Convert.ToDecimal(hdnExtraPrice.Value);
                        //}
                        //else
                        //{
                        //    objtour.FileId=0;
                        //}

                        //foreach (GridViewRow gv in grvAccomm.Rows)
                        //{

                        //    int noOfNights = Convert.ToInt32(gv.Cells[3].Text);
                        //    HiddenField PropertyID = (HiddenField)(grvAccomm.Rows[gv.RowIndex].FindControl("hdnHtlId"));
                        //    HiddenField RoomConfigID = (HiddenField)(gv.FindControl("hdnRmId"));


                        //    DateTime dt = Convert.ToDateTime(txtBookingdt.Text).AddDays(noOfNights).Date;
                        //    objAcc = new Accomodation();
                        //    objAcc.ToDate = dt.ToString("dd-MMM-yyyy");

                        //    objAcc.intHotelName = Convert.ToInt32(PropertyID.Value);
                        //    objAcc.FromDate = txtBookingdt.Text;
                        //    objAcc.intRoomType = Convert.ToInt32(RoomConfigID.Value);
                        //    listA.Add(objAcc);

                        //}

                        objtour.Accomodation = ViewState["listAccomodation"] as List<Accomodation>;
                        objtour.TypeI = Convert.ToInt32(ddlIdentityType.SelectedValue);
                        objtour.TypeS = ddlIdentityType.SelectedItem.Text;
                        objtour.vchTitle = txtIdentity.Text;
                        objtour.vchReceiverName = txtReceiverName.Text;
                        objtour.vchRecevierAddress = txtReceAddress.Text;
                        objtour.intState = Convert.ToInt32(ddlState.SelectedValue);
                        objtour.vchStateCode = txtReceivStateCode.Text;
                        objtour.vchGSTIN = txtGSTIN.Text;
                        objtour.PackageDetail = ViewState["CurrentList"] as List<PackageDetail>;
                        objtour.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        if (Request.QueryString["Boking"] != null)
                        {
                            objtour.Action = "UTB";
                            objtour.intBookingId = Convert.ToInt32(Request.QueryString["Boking"]);
                            using (TourManagementBALClient proxy = new TourManagementBALClient())
                            {
                                strRetval = proxy.AddTourPackage(objtour);
                            }
                        }
                        else
                        {
                            objtour.Action = "ATB";
                            using (TourManagementBALClient proxy = new TourManagementBALClient())
                            {
                                strRetval = proxy.AddTourPackage(objtour);

                            }

                        }


                        string[] rtnVall = new string[2];
                        rtnVall = strRetval.Split(',');

                        if (rtnVall[0] == "159")
                        {
                            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVall[0]));
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                            return;
                        }

                        objtour.Action = "PTM";
                        objtour.intBookingId = Convert.ToInt32(rtnVall[1]);

                        using (TourManagementBALClient proxy = new TourManagementBALClient())
                        {
                            strRetval = proxy.AddTourPackage(objtour);
                        }

                        string[] rtnVal = new string[3];
                        rtnVal = strRetval.Split(',');
                        string message2;
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                        message2 = "Ticket no is " + rtnVal[2];
                        if (rtnVal[0] == "150" || rtnVal[0] == "151" || rtnVal[0] == "152")
                        {


                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + message2 + "');window.location='TourpackageInvoice.aspx?Boking=" + rtnVal[1] + "&TourPkgId=" + ddlPackage.SelectedValue + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='EditTourPackage.aspx';", true);
                        }
                    }

                }

                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }
            
        }

        catch (FaultException ex)
        {
            objtour = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }

    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='BookTourPackage.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }
    protected void rdbModPymnt_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdbModPymnt.SelectedValue != "1" && rdbModPymnt.SelectedValue != "4")
        {
            trIssueDt.Visible = true;
            trChqDDNo.Visible = true;
            trRef.Visible = false;
            txtIssueDate.Attributes.Add("readonly", "readonly");
        }
        else
        {
            if (rdbModPymnt.SelectedValue == "1")
            {
                trIssueDt.Visible = false;
                trChqDDNo.Visible = false;
                trRef.Visible = false;
            }
            else if (rdbModPymnt.SelectedValue == "4")
            {
                trIssueDt.Visible = false;
                trChqDDNo.Visible = false;
                trRef.Visible = true;
            }
           
        }
        txtIssueDate.Text = "";
        txtChqDDNo.Text = "";
        txtRefNo.Text = "";
    }
    protected void txtBookingdt_TextChanged(object sender, EventArgs e)
    {
        if (txtBookingdt.Text == string.Empty)
        {
            txtBookingdt.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Booking date can not left blank');", true);
        }

        else
        {
            if (!(Convert.ToDateTime(txtBookingdt.Text) > DateTime.Now.Date))
            {
                txtBookingdt.Text = string.Empty;
                txtBookingdt.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Booking date should be future date');", true);

            }



            else if (HiddenField1.Value != "0")
            {

                if ((Convert.ToDateTime(HiddenField1.Value).Date <= Convert.ToDateTime(txtBookingdt.Text).Date) == true)
                {
                    if ((Convert.ToDateTime(txtBookingdt.Text).Date <= Convert.ToDateTime(HiddenField2.Value).Date) == false)
                    {
                        txtBookingdt.Text = string.Empty;
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('" + "Package validity date is " + HiddenField1.Value + " to " + HiddenField2.Value + ". Booking date should be with in validity date. " + " ');", true);
                    }

                }
                else
                {
                    txtBookingdt.Text = string.Empty;
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('" + "Package validity date is " + HiddenField1.Value + " to " + HiddenField2.Value + ". Booking date should be with in validity date. " + " ');", true);
                }
            }

        }
        divCkhavl.Visible = false;
        listPack = new List<PackageDetail>();        
        ViewState["CurrentList"] = listPack;
        grdPrice.DataSource = listPack;
        grdPrice.DataBind();
        btnAccomoAddmoreCncle_Click(new object { }, new EventArgs { });

        //grdPrice.Columns.Clear();
        //grdPrice.DataBind();  
    }
    protected void txtPymntDate_TextChanged(object sender, EventArgs e)
    {

        if (txtPymntDate.Text == string.Empty)
        {
            txtPymntDate.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Payment date can not left blank');", true);
        }

        else
        {
            if (!(Convert.ToDateTime(txtPymntDate.Text) == DateTime.Now.Date))
            {
                txtPymntDate.Text = string.Empty;
                txtPymntDate.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Payment date should be current date');", true);

            }

        }

    }
    protected void ddlAdult_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (Convert.ToInt32(ddlAdult.SelectedValue) > 2)
        //{
        //    ddlChild.Enabled = false;
        //}
        //else
        //{
        //    ddlChild.Enabled = true;
        //}
    }
    protected string ValidatePassenger()
    {
        try
        {
            if (hdnCatId.Value == "38" || ddlprice.SelectedItem.Text.Contains("Bus"))
            {
                if(ddlAvailableSt.SelectedValue=="0"){

                    return ddlAvailableSt.ClientID + ";Please select bus seat !";
                }
                //if (chkBus.SelectedValue.Length == 0)
                //{
                //    return chkBus.ClientID + ";Please select seat !";
                //}
            }
            if (txtadult.Text == string.Empty)
            {
                return txtadult.ClientID + ";Please enter Adult !";
            }

            //if (ddlHotelName.SelectedValue == "0" || ddlHotelName.SelectedValue == " ")
            //{
            //    return ddlHotelName.ClientID + ";Please select Hotel Name !";
            //}
            if (txtextpax.Text != "" && txtextpax.Text != "0")
            {
                if (Convert.ToInt32(txtextpax.Text) > 1)
                {
                    return txtextpax.ClientID + ";Extra Pax should not be more than one !";
                }
            }
            int adult = txtadult.Text == "" ? 0 : Convert.ToInt32(txtadult.Text);
            int extpax = txtextpax.Text == "" ? 0 : Convert.ToInt32(txtextpax.Text);
            if (txtSeat.Text != "" && txtSeat.Text != "0")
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

            if (Convert.ToInt32(hdnroomNo.Value) > Convert.ToInt32(txtroom.Text))
            {
                return txtroom.ClientID + ";Check room no !";
            }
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
                if (Convert.ToInt32(ddlAvailableSt.SelectedValue) != (adult + extpax))
                {
                    return ddlAvailableSt.ClientID + ";No of bus seat should be equal to no of Adult (+9) and Extra Pax !";
                }
            }


            return "1";
        }
        catch { return txtadult.ClientID + ";Sorry ! You can not book package !"; }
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

                           // objpack.vchRoomType = Bookseats.Substring(0, Bookseats.Length - 1);
                           // seats = objpack.vchRoomType.Split(',');
                           // objpack.decvehiclePrc = (Convert.ToDecimal(hdnPrice.Value) * seats.Length);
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
        hSeat.Visible = false;
        DivSeat.Visible = false;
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
                    //chkBus.Visible = true;
                    //hSeat.Visible = true;
                    //DivSeat.Visible = true;
                    //seats = ((Label)(grdPrice.Rows[e.RowIndex].FindControl("lblSeatNO"))).Text.Trim().ToString().Split(',');
                    //attr('checked','checked');
                    //for (int i = 0; i < seats.Length; i++)
                    //{
                    //    foreach (ListItem item in chkBus.Items)
                    //    {
                    //        if (item.Value == seats[i])
                    //        {
                    //            item.Selected = true;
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
                //hdnCatId.Value = ((HiddenField)(grdPrice.Rows[e.RowIndex].FindControl("hdnCatid"))).Value.ToString();
                //hdnPrice.Value = ((HiddenField)(grdPrice.Rows[e.RowIndex].FindControl("hdnCatid"))).Value.ToString();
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
            hSeat.Visible = false;
            DivSeat.Visible = false;
            thAvailble.Visible = false;
            tdAvail.Visible = false;
            ddlAvailableSt.Items.Clear();
            hdnCatId.Value = "0";
            hdnPrice.Value = "0";
            
        }
        catch { }
        finally { }

    }

    protected void btnCalPrice_Click(object sender, EventArgs e)
    {
        FillPaymentDetails();
    }
    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetGSTINS();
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
                //hdnGSTIN.Value = string.Empty;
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
                    // Tour package price id
                    objtour.intFileId = Convert.ToInt32(ddlprice.SelectedValue);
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


                            for (int i = 1; i <= (list[0].DiscountId - busSeat); i++)
                            {
                                ddlAvailableSt.Items.Add(new ListItem(i.ToString(), i.ToString()));
                            }
                            ddlAvailableSt.Items.Insert(0, new ListItem("--Select--", "0"));


                            //lblthSeat.Text = "Available Seats";
                            //txtSeat.Text = list[0].DiscountId.ToString();
                            //chkBus.Visible = true;
                            //hSeat.Visible = true;
                            //DivSeat.Visible = true;
                            //// trbus.Visible = true;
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
                            //hSeat.Visible = false;
                            //DivSeat.Visible = false;
                            ////trbus.Visible = false;
                        }

                    }
                    else
                    {
                        txtSeat.Text = "";
                        hdnPrice.Value = "0";
                        chkBus.Visible = false;
                        hSeat.Visible = false;
                        DivSeat.Visible = false;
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
    protected void txtadult_TextChanged(object sender, EventArgs e)
    {

        decimal adult = txtadult.Text == "" ? 0 : Convert.ToDecimal(txtadult.Text);
        decimal extPax = txtextpax.Text == "" ? 0 : Convert.ToDecimal(txtextpax.Text);
        tadult = Math.Ceiling((adult) / 2);
        txtroom.Text = tadult.ToString();
        hdnroomNo.Value = tadult.ToString();

    }
}