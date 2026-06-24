#region Page Info
//****************************************************************************************************************
// File Name             :  EditLocalSightSeeingBooking.aspx.cs
// Description           :  Booking localsughtseeing package
// Created by            :  Subhashree Chinaray
// Created on            :  25/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_LocalSightSeeing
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
using HotelManagement;

public partial class WebPortal_OnlineBooking_Local_Site_Seeing_EditLocalSightSeeingBooking : System.Web.UI.Page
{


    UserRegistration objuser = new UserRegistration();
    ManageProperty objMng = new ManageProperty();
    List<ManageProperty> listP = new List<ManageProperty>();
    LocalSite objlocal = new LocalSite();
    List<LocalSite> listlocal = new List<LocalSite>();
    List<Vehicle> listVeh = null;
    List<PackageDetail> listPack = null;
    PackageDetail objPack = null;
    List<PickUp> listPick = null;
    PickUp objpick = null;
    List<OfflineHotelBooking> lstHotelBooking = null;
    OfflineHotelBooking objHotelBooking = null;

    string strRetval = string.Empty;
    static int rowIndex = -1;
    int busSeat = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

          
            hddnvchBookingTypeId.Value = Request.Form["BookingType"] == "JTDC05" ? "05" : Request.Form["BookingType"];

            hddnUserId.Value = Request.Form["RegistrationId"];
            hddnintUserType.Value = Request.Form["intUserType"];


            if (Request.Form["RegistrationId"] != null)
                {
                    objuser.RegistrationId = Convert.ToInt32(Request.Form["RegistrationId"]);
                    //objuser.LevelDetailId = Convert.ToInt32(Request.Form["intLevelDetailId"]);

                    GetUserData();
                }


            if (Request.Form["LocalSightId"] != null)
                {                    
                    objlocal.LocalSitePackageId = Convert.ToInt32(Request.Form["LocalSightId"]);
                    hddnlocalPkgId.Value = Request.Form["LocalSightId"];
                    GetLocalData();
                    FillGridviewPrice();
                    FillPickUp();
                }
            SetInitialRow();
            SetInitialRow_Price();
            txtSeat.Attributes.Add("readonly", "readonly");
            txtBookingdt.Attributes.Add("readonly", "true");
            FillGSTINState();
            chkGST_CheckedChanged(new object { }, new EventArgs { });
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
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }


    public void GetLocalData()
    {

        try
        {

            List<LocalSite> list = new List<LocalSite>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                //For getting Validate date from and Validate date to.
                objlocal.Action = "VP";
                objlocal.LocalSitePackageId = Convert.ToInt32(Request.Form["LocalSightId"]);
                list = proxy.GetPackage(objlocal);
                foreach (var item in list)
                {
                    hdnValidFrm.Value = item.VFromDate;
                    hdnValidTo.Value = item.VToDate;
                    lblvalidFrm.Text = item.VFromDate;
                    lblvalidTo.Text = item.VToDate;
                    lbldeptime.Text = item.Dptime;
                    lblaritime.Text = item.Artime;
                    lblPkgNm.Text = item.PackageName;
                    lblpkgIter.Text = item.Iteration;
                    lblsnpt.Text = item.vchSnippet;
                  //lbldesc.Text = item.Description;
                    //hdnPrice.Value = item.Price.ToString();
                    lblFoodPrice.Text = item.numFoodPrice.ToString();
                    lblRecreationPrice.Text = item.numRecreationPrice.ToString();
                }


            }

        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
            //ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Error in page');", true);
        }
    }
    protected void FillGridviewPrice()
    {
       List<LocalSite> list = new List<LocalSite>();
        objlocal.Action = "RP";
        objlocal.LocalSitePackageId = Convert.ToInt32(Request.Form["LocalSightId"]);
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            list = proxy.GetPackage(objlocal);
        }
        grdVehicle.DataSource = list;
        grdVehicle.DataBind();
        ViewState["VehicleDetail"] = list;


        ddlprice.DataSource = list;
        ddlprice.DataTextField = "CatS";
        ddlprice.DataValueField = "PriceId";
        ddlprice.DataBind();
        ddlprice.Items.Insert(0, new ListItem("--All--", "0"));
        //ViewState["Pricedetail"] = list;

    }

    protected void txtBookingdt_TextChanged(object sender, EventArgs e)
    {
        //if ((Convert.ToDateTime(hdnValidFrm.Value).Date <= Convert.ToDateTime(txtBookingdt.Text).Date) == true)
        //{
        //    if ((Convert.ToDateTime(txtBookingdt.Text).Date <= Convert.ToDateTime(hdnValidTo.Value).Date) == false)
        //    {
        //        txtBookingdt.Text = string.Empty;
        //        ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('" + "Local SightSeeing validity date is " + hdnValidFrm.Value + " to " + hdnValidTo.Value + ". Booking date should be with in validity date. " + " ');", true);
        //    }

        //}
        //else
        //{
        //    txtBookingdt.Text = string.Empty;
        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('" + "Local SightSeeing validity date is " + hdnValidFrm.Value + " to " + hdnValidTo.Value + ". Booking date should be with in validity date. " + " ');", true);
        //}
        divCkhavl.Visible = false;
        listPack = new List<PackageDetail>();
        ViewState["CurrentListPrice"] = listPack;
        grdPrice.DataSource = listPack;
        grdPrice.DataBind();
        btnAccomoAddmoreCncle_Click(new object { }, new EventArgs { });
    }

    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        try
        {
            AddMore();

        }
        catch { }
        finally { }
    }
    protected string ValidatePassenger()
    {
        try
        {
            strRetval = CommonHelper.Validatedropdown(ddlTitle, "Title ");
            if (strRetval != "PASS")
            {
                return strRetval;
            }

            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtName, "Name ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }

            strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtAge, "Age ", 2);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
           

            return "1";
        }
        catch { return ddlTitle.ClientID + ";Sorry ! You can not add Traveler details !"; }
    }
    private void SetInitialRow()
    {
        listlocal = new List<LocalSite>();
        try
        {
            ViewState["CurrentList"] = listlocal;
            grvTarif.DataSource = listlocal;
            grvTarif.DataBind();
        }
        catch { }
        finally { listlocal = null; }
    }
    protected void ClearAll()
    {
        try
        {
            ddlTitle.SelectedValue = "0";
            txtName.Text = string.Empty;
            txtAge.Text = string.Empty;
            hdnAcc1.Value = "0";

        }
        catch { }
        finally { }

    }
    private void AddMore()
    {
        string strRetval = string.Empty;
        objlocal = new LocalSite();
        try
        {
            if ((strRetval = ValidatePassenger()) == "1")
            {
                if (ViewState["CurrentList"] != null)
                {
                    listlocal = (List<LocalSite>)ViewState["CurrentList"];

                    //objlocal.TBookingId = Convert.ToInt32(hdnAcc1.Value);
                    //objlocal.BookingId = Convert.ToInt32(hdnBookingId.Value);
                    objlocal.Title = ddlTitle.SelectedValue;
                    objlocal.Name = txtName.Text;
                    objlocal.Age = Convert.ToInt32(txtAge.Text);
                    if (btnAddmore.Text == "Add More")
                    {
                        //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);

                        //var LncNumber = listlocal.Where((LncNumb, index) => LncNumb.AddValue == ddlTitle.SelectedValue && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));

                        //var q = from x in listlocal
                        //        group x by x.Title into g
                        //        let count = g.Count()
                        //        orderby count descending
                        //        select new { Name = g.Key, Count = count, ID = g.First().Title };
                        //foreach (var x in q)
                        //{
                        //    TotalCnt = TotalCnt + x.Count;
                        //}

                        //if (LncNumber.Count<LocalSite>() > 0)
                        //{
                        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Passenger Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                        //}
                        //else if (TotalCnt > Convert.ToInt32(hdnCount.Value))
                        //{
                        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Total " + hdnCount.Value + " Passenger detail you can add !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                        //}
                        //else if (ddlTitle.SelectedValue == "0")
                        //{
                        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Passenger Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                        //}
                        if (listlocal.Any(c => c.Title == ddlTitle.SelectedItem.Text && c.Name==txtName.Text && c.Age ==Convert.ToInt32( txtAge.Text)))
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Passenger Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                        }
                        else
                        {
                            listlocal.Add(objlocal);
                            ClearAll();
                        }
                    }
                    else
                    {
                        if (ViewState["UpdateRowIndex"] != null)
                        {
                            listlocal = (List<LocalSite>)ViewState["CurrentList"];
                            var LncNumber = listlocal.Where((LncNumb, index) => LncNumb.Title == ddlTitle.SelectedValue && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                            //var q = from x in ObjCat
                            //        group x by x.Title into g
                            //        let count = g.Count()
                            //        orderby count descending
                            //        select new { Name = g.Key, Count = count, ID = g.First().Title };
                            //foreach (var x in q)
                            //{
                            //    TotalCnt = TotalCnt + x.Count;
                            //}

                            //if (LncNumber.Count<ManageBus>() > 0)
                            //{
                            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Passenger Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                            //}
                            //else if (TotalCnt > Convert.ToInt32(hdnCount.Value))
                            //{
                            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Total " + hdnCount.Value + " Passenger detail you can add !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                            //}
                            if (listlocal.Any(c => c.Title == ddlTitle.SelectedItem.Text && c.Name == txtName.Text && c.Age == Convert.ToInt32(txtAge.Text)))
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlTitle.ClientID + "').focus();alert('Duplicate Passenger Details is not allowed !');$('#" + ddlTitle.ClientID + "').scrollView();", true);
                            }
                            else
                            {
                                listlocal.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                listlocal.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objlocal);
                                ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                ClearAll();

                            }
                        }
                    }
                    ViewState["CurrentList"] = listlocal;
                    grvTarif.DataSource = listlocal;
                    grvTarif.DataBind();
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Passenger details.", true);
                }
            }
            else
            {
                strRetval = ValidatePassenger();
                ScriptManager.RegisterStartupScript(btnAddmore, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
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
            listlocal = null; objlocal = null; 
        }
    }

    #region Gridview Events
    protected void grvTarif_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        listlocal = new List<LocalSite>();
        try
        {
            if (ViewState["CurrentList"] != null)
            {
                ViewState["UpdateRowIndex"] = e.RowIndex;
                listlocal = (List<LocalSite>)ViewState["CurrentList"];
                ddlTitle.SelectedValue = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("HiddenField1"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("HiddenField1"))).Value.ToString();
                txtName.Text = grvTarif.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                txtAge.Text = grvTarif.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                hdnAcc1.Value = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString();
                btnAddmore.Text = "Update";
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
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
            objlocal = null;
        }
    }

    #endregion



    protected void btnChkavl_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;

        if ((strRetval = ValidateAll()) == "1")
        {

            string[] bookingday = Convert.ToDateTime(txtBookingdt.Text).ToString("ddd-MMM-yyyy").Split('-');
            string[] days = lblpkgIter.Text.Split(',');


            if (!days.Contains(bookingday[0]))
            {

                divCkhavl.Visible = true;
                lblchk.Text = "Local SightSeeing is not available on  " + txtBookingdt.Text + " ( " + bookingday[0] + " ) " + "  As its not available on Package Iteration days  " +
                               lblpkgIter.Text;
                lblchk.ForeColor = System.Drawing.Color.Red;
                btnCalPrice.Visible = false;
                return;

            }
            else
            {

                divCkhavl.Visible = true;
                lblchk.Text = "Local SightSeeing is available on  " + txtBookingdt.Text + " ( " + bookingday[0] + " ) " + "  You can proceed for payment  .  ";
                lblchk.ForeColor = System.Drawing.Color.Green;
                btnCalPrice.Visible = true;
                //FillPaymentDetails();


            }

        }

        else
        {
          
            ScriptManager.RegisterStartupScript(btnNext, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            
        }

    }
     
    protected void FillPaymentDetails()
    {
        divPay.Visible = true;
        objlocal = new LocalSite();
        listVeh = new List<Vehicle>();
        try
        {

            objlocal.Action = "DPFL";
            objlocal.lstPackDtl = (List<PackageDetail>)ViewState["CurrentListPrice"];
            objlocal.LocalSitePackageId = Convert.ToInt32(hddnlocalPkgId.Value);
            objlocal.dtBookingDt = DateTime.Now.Date.ToString("dd-MMM-yyyy");
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listVeh = proxy.GetPaymentDynamicVehicle_LSS(objlocal);
            }
            ViewState["PaymentDetails"] = listVeh;
            //txtCustomerName.Text = lstHotelBooking[0].CustomerName;
            //txtCustomerName.Enabled = false;
            grdPaymentDetails.DataSource = listVeh;
            grdPaymentDetails.DataBind();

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
            
        }
    }

    public StateBag ReturnViewState()
    {
        return ViewState;
    }
    protected string ValidateAll()
    {
        try
        {

            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtVisitorNm, "Guest name ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateMobile(txtMobile, "mobile no. ", "YES");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateEmailTextBox(txtEmail, "email id ",50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "address ", 500);
            if (strRetval != "PASS")
            {
                return strRetval;
            }

            //strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoofAdult, "no of adult ", 2);
            //if (strRetval != "PASS")
            //{
            //    return strRetval;
            //}

            //strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoofchild, "no of child ", 2);
            //if (strRetval != "PASS")
            //{
            //    return strRetval;
            //}

            //strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoOfpkg, "no of package ", 1);
            //if (strRetval != "PASS")
            //{
            //    return strRetval;
            //}
            if (ddlIdentity.SelectedValue == "0")
            {
                ddlIdentity.Focus();
                return strRetval = "Please select Identity Type ";
              
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Please select Identity Type');", true);
            }
            if (txtIdentity.Text == string.Empty)
            {
                txtIdentity.Focus();
                return strRetval = "Identity No can not be left blank";
                
               // ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Identity No can not left blank ');", true);
            }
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
          
            return "1";
        }
        catch
        {
            txtVisitorNm.Focus();
            return  "Sorry ! You can not add Package Details !"; }
    }


    protected string ValidateAtSubmit()
    {
        try
        {

            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtVisitorNm, "Guest name ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateMobile(txtMobile, "mobile no. ", "YES");
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateEmailTextBox(txtEmail, "email id ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "address ", 500);
            if (strRetval != "PASS")
            {
                return strRetval;
            }

            //strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoofAdult, "no of adult ", 2);
            //if (strRetval != "PASS")
            //{
            //    return strRetval;
            //}

            //strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoofchild, "no of child ", 2);
            //if (strRetval != "PASS")
            //{
            //    return strRetval;
            //}

            //strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtnoOfpkg, "no of package ", 1);
            //if (strRetval != "PASS")
            //{
            //    return strRetval;
            //}
            if (ddlIdentity.SelectedValue == "0")
            {
                ddlIdentity.Focus();
                return strRetval = "Please select Identity Type ";

                //ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Please select Identity Type');", true);
            }
            if (txtIdentity.Text == string.Empty)
            {
                txtIdentity.Focus();
                return strRetval = "Identity No can not be left blank";

                // ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Identity No can not left blank ');", true);
            }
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

            int adult = ((List<PackageDetail>)ViewState["CurrentListPrice"]).Sum(x => x.intAdult) + ((List<PackageDetail>)ViewState["CurrentListPrice"]).Sum(x => x.intChild);
            if (grvTarif.Rows.Count > adult)
            {

                return strRetval= "No of passenger detail should not exceed no of adult and child in package !";
            }

            return "1";
        }
        catch
        {
            txtVisitorNm.Focus();
            return "Sorry ! You can not add Package Details !";
        }
    }


    protected void btnNext_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;

        try
        {
            if ((strRetval = ValidateAtSubmit()) == "1")
            {
                if (grdPaymentDetails.Rows.Count == 0)
                {

                    strRetval = btnCalPrice.ClientID + ";Please calculate package price !";
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;


                }
                else if (ViewState["CurrentList"] == null || ((List<LocalSite>)ViewState["CurrentList"]).Count == 0)
                {



                    strRetval = ddlTitle.ClientID + ";Please enter Passenger details !";
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;

                }
                else
                {

                    Server.Transfer("LocalSiteSeeingBooking.aspx", true);

                }

            }

           
                else
            {
                strRetval = ValidateAtSubmit();
                ScriptManager.RegisterStartupScript(btnNext, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
            }
            
        }

        catch (FaultException ex)
        {
            
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
           strRetval = null;
        }
    }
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

    protected void btnAccomoAddmoreCncle_Click(object sender, EventArgs e)
    {
        if (thvehicle.Visible == true)
        {
            ddlprice.SelectedValue = "0";
            txtSeat.Text = string.Empty;
        }

        txtadult.Text = string.Empty;
        txtchild.Text = string.Empty;
        //txtextpax.Text = string.Empty;
      
        //chkBus.Visible = false;
        DivSeat.Visible = false;
        if (grdPrice.Rows.Count > 0)
        {
            btnAdd.Text = "Add More";
        }
        else
        {

            btnAdd.Text = "Add";

        }
        thAvailble.Visible = false;
        tdAvail.Visible = false;
        ddlAvailableSt.Items.Clear();
        hdnCatId.Value = "0";
        hdnPricee.Value = "0";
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
        //listPack = new List<PackageDetail>();
        try
        {
            //ClearAccommodation();
            if (ViewState["CurrentListPrice"] != null)
            {
                ViewState["UpdateRowIndexPrice"] = e.RowIndex;
                rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                // listItem = (List<TourPackage>)ViewState["CurrentList"];
                ddlprice.SelectedValue = ((HiddenField)(grdPrice.Rows[e.RowIndex].FindControl("hdnPriceId"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdPrice.Rows[e.RowIndex].FindControl("hdnPriceId"))).Value.ToString();
                ddlprice_SelectedIndexChanged(new object { }, new EventArgs { });
                //if (((Label)(grdPrice.Rows[e.RowIndex].FindControl("lblSeatNO"))).Text != "")
                //{
                //    seats = ((Label)(grdPrice.Rows[e.RowIndex].FindControl("lblSeatNO"))).Text.Trim().ToString().Split(',');
                //    //attr('checked','checked');
                //    for (int i = 0; i < seats.Length; i++)
                //    {
                //        foreach (ListItem item in chkBus.Items)
                //        {
                //            if (item.Value == seats[i])
                //            {
                //                item.Selected = true;
                //            }
                //            //else
                //            //{
                //            //    Bookseats = " ";
                //            //}
                //        }
                //    }
                //}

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
                //txtextpax.Text = grdPrice.Rows[e.RowIndex].Cells[6].Text.Trim().ToString();
                


                //hdnAcc1.Value = ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString();
                // ddlRoomType.SelectedValue = ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnR"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvAccomm.Rows[e.RowIndex].FindControl("hdnR"))).Value.ToString();

                btnAdd.Text = "Update";
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
            }
        }
        catch { listPack = null; }
        finally { listPack = null; }
    }
    protected void grdPrice_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        if (ViewState["CurrentListPrice"] != null)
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
                listPack = (List<PackageDetail>)ViewState["CurrentListPrice"];
                listPack.RemoveAt(e.RowIndex);
                ViewState["CurrentListPrice"] = listPack;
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
                    btnAdd.Text = "Add More";
                    grdPrice.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAdd.Text = "Add";
                    grdPrice.Focus();
                }


            }
            catch { listPack = null; }
            finally { listPack = null; }
        }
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

                    listlocal = new List<LocalSite>();
                    objlocal = new LocalSite();
                    objlocal.Action = "GPRC";
                    objlocal.LocalSitePackageId = Convert.ToInt32(hddnlocalPkgId.Value);
                    objlocal.intNoofAdlt = Convert.ToInt32(ddlprice.SelectedValue);
                    objlocal.dtBookingDt = txtBookingdt.Text;
                    using (TourManagementBALClient proxy = new TourManagementBALClient())
                    {
                        listlocal = proxy.GetPackage(objlocal);
                    }

                    if (listlocal.Count > 0)
                    {
                        txtSeat.Text = listlocal[0].intNoofAdlt.ToString();
                        hdnPricee.Value = listlocal[0].dcmPrice.ToString();
                        hdnCatId.Value = listlocal[0].CatId.ToString();
                        if (ddlprice.SelectedItem.Text.Contains("Bus") || hdnCatId.Value == "38")
                        {

                            thAvailble.Visible = true;
                            tdAvail.Visible = true;
                            ddlAvailableSt.Items.Clear();
                            if (ViewState["CurrentListPrice"] != null)
                            {
                                listPack = new List<PackageDetail>();
                                listPack = (List<PackageDetail>)ViewState["CurrentListPrice"];
                                if (rowIndex == -1)
                                {
                                    busSeat = Convert.ToInt32(listPack.Where(l => l.intpriceid == Convert.ToInt32(ddlprice.SelectedValue)).Sum(l => l.intNoOfNight));
                                }
                                else
                                {
                                    busSeat = Convert.ToInt32(listPack.Where(l => l.intpriceid == Convert.ToInt32(ddlprice.SelectedValue) && (l.slno != rowIndex)).Sum(l => l.intNoOfNight));
                                }

                            }
                            for (int i = 1; i <= listlocal[0].intNoofChlid - busSeat; i++)
                            {
                                ddlAvailableSt.Items.Add(new ListItem(i.ToString(), i.ToString()));
                            }
                            ddlAvailableSt.Items.Insert(0, new ListItem("--Select--", "0"));

                        }
                        else
                        {
                            thAvailble.Visible = false;
                            tdAvail.Visible = false;
                        }
                        //var r = hdnPricee.Value;
                    }
                    else
                    {
                        txtSeat.Text = "";
                        hdnPricee.Value = "0";
                        hdnCatId.Value = "0";
                    }

                }
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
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


    protected void btnCalPrice_Click(object sender, EventArgs e)
    {
        FillPaymentDetails();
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
    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetGSTINS();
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

    protected void FillPickUp()
    {

        try
        {
            listPick = new List<PickUp>();
            objpick = new PickUp();
            objpick.Action = "VP";
            objpick.intTourPackageId = Convert.ToInt32(Request.Form["LocalSightId"]);
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listPick = proxy.GetLSSPickUpPoint(objpick);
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
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            //var r = hdnPricee.Value;
            Addpackage();


        }
        catch { }
        finally { }
    }
    private void SetInitialRow_Price()
    {

        listPack = new List<PackageDetail>();
        try
        {
            ViewState["CurrentListPrice"] = listPack;
            grdPrice.DataSource = listPack;
            grdPrice.DataBind();
            if (grdPrice.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAdd.Text = "Add More";
                grdPrice.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAdd.Text = "Add";
                grdPrice.Focus();
            }

        }
        catch { }
        finally { listPack = null; }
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
            //txtextpax.Text = string.Empty;         
            //chkBus.Visible = false;
            DivSeat.Visible = false;
            ddlAvailableSt.Items.Clear();
            thAvailble.Visible = false;
            tdAvail.Visible = false;
            hdnCatId.Value = "0";
            hdnPricee.Value = "0";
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
        objPack = new PackageDetail();
        try
        {
            if ((strRetval = ValidatePrice()) == "1")
            {
                if (ViewState["CurrentListPrice"] != null)
                {
                    listPack = (List<PackageDetail>)ViewState["CurrentListPrice"];
                    if (ddlprice.SelectedValue != "0")
                    {
                        objPack.vchCategory = ddlprice.SelectedItem.Text;
                        objPack.intCategory = Convert.ToInt32(hdnCatId.Value);
                        objPack.intSeatNo = Convert.ToInt32(txtSeat.Text);
                        objPack.decvehiclePrc = Convert.ToDecimal(hdnPricee.Value);
                        objPack.intpriceid = Convert.ToInt32(ddlprice.SelectedValue);   
                        string[] seats = null;
                        if (hdnCatId.Value == "38" || ddlprice.SelectedItem.Text.Contains("Bus"))
                        {

                           
                            //objPack.vchRoomType = Bookseats.Substring(0, Bookseats.Length - 1);
                            //seats = objPack.vchRoomType.Split(',');
                            objPack.intNoOfNight = Convert.ToInt32(ddlAvailableSt.SelectedValue);// for bus
                            objPack.decvehiclePrc = (Convert.ToDecimal(hdnPricee.Value) * Convert.ToInt32(ddlAvailableSt.SelectedValue));
                        }
                        else
                        {
                            objPack.vchRoomType = string.Empty;
                        }


                    }

                    objPack.intAdult = Convert.ToInt32(txtadult.Text);
                    if (txtchild.Text != "")
                    {
                        objPack.intChild = Convert.ToInt32(txtchild.Text);
                    }
                                    

                    // objpack.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objPack.slno = listPack.Count + 1;




                    if (btnAdd.Text == "Add More" || btnAdd.Text == "Add")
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
                        listPack.Add(objPack);
                        ClearPackage();
                        //}
                    }
                    else
                    {
                        if (ViewState["UpdateRowIndexPrice"] != null)
                        {
                            listPack = (List<PackageDetail>)ViewState["CurrentListPrice"];




                            //if (hdnAcc1.Value == "0")
                            //{

                            //if (listAcc.Any(c => c.intHotelName == Convert.ToInt32(ddlHotelName.SelectedValue) && c.SlNo != rowIndex))
                            //{
                            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHotelName.ClientID + "').focus();alert('Duplicate Accommodation Detail is not allowed !');", true);
                            //    return;
                            //}



                            //else
                            //{
                            listPack.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndexPrice"].ToString()));
                            objPack.slno = Convert.ToInt32(ViewState["UpdateRowIndexPrice"].ToString()) + 1;
                            listPack.Insert(Convert.ToInt32(ViewState["UpdateRowIndexPrice"].ToString()), objPack);
                            //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                            ClearPackage();
                            btnAdd.Text = "Add More";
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
                    ViewState["CurrentListPrice"] = listPack;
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
                    if (grdPrice.Rows.Count > 0 && btnAdd.Text != "Update")
                    {
                        //btnSubmit.Enabled = true;
                        btnAdd.Text = "Add More";
                        grdPrice.Focus();
                    }
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", " document.getElementById("mainContent_ancAddMore").focus();", true);
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not book Local Sightseeing.", true);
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
        catch { listPack = null; objPack = null; }
        finally { listPack = null; objPack = null; }
    }
    protected string ValidatePrice()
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
            int adult = txtadult.Text == "" ? 0 : Convert.ToInt32(txtadult.Text);
           // int extpax = txtextpax.Text == "" ? 0 : Convert.ToInt32(txtextpax.Text);
            if (txtSeat.Text != "" && txtSeat.Text != "0")
            {
                if ((adult) > Convert.ToInt32(txtSeat.Text))
                {
                    return txtadult.ClientID + ";Adult no can not be more than total seat !";
                }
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
                //if (numSelected != (adult ))
                //{
                //    return chkBus.ClientID + ";No of seat should be equal to no of Adult (+9) !";
                //}

                if (Convert.ToInt32(ddlAvailableSt.SelectedValue) != (adult ))
                {
                    return ddlAvailableSt.ClientID + ";No of bus seat should be equal to no of Adult (+9) !";
                }
            }

           
            return "1";
        }
        catch { return txtadult.ClientID + ";Sorry ! You can not book package !"; }
    }

    protected void grvTarif_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        if (ViewState["CurrentList"] != null)
        {

            listlocal = new List<LocalSite>();
            try
            {
                listlocal = (List<LocalSite>)ViewState["CurrentList"];
                listlocal.RemoveAt(e.RowIndex);
                ViewState["CurrentList"] = listlocal;
                grvTarif.DataSource = listlocal;
                grvTarif.DataBind();

                //if (grvTarif.Rows.Count > 0)
                //{
                //    //btnSubmit.Enabled = true;
                //    btnAdd.Text = "Add More";
                //    grvTarif.Focus();
                //}
                //else
                //{
                //    // btnSubmit.Enabled = false;
                //    btnAdd.Text = "Add";
                //    grvTarif.Focus();
                //}


            }
            catch { listPack = null; }
            finally { listPack = null; }
        }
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