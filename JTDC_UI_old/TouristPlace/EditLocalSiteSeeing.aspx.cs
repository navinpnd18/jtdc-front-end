#region Page Info
//****************************************************************************************************************
// File Name             :  EditLocalSiteSeeing.aspx.cs
// Description           :  Booking localsightseeing 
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
public partial class TouristPlace_EditLocalSiteSeeing : System.Web.UI.Page
{

    UserRegistration objuser = new UserRegistration();
    ManageProperty objMng = new ManageProperty();
    List<ManageProperty> listP = new List<ManageProperty>();
    LocalSite objlocal = new LocalSite();
    List<LocalSite> listlocal = new List<LocalSite>();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<PickUp> listPick = null;
    PickUp objpick = null;
    char[] chararry = { '<', '>', '\'', '\"', '&', '%', '!', '=' };
    static int rowIndex = -1;
    List<PackageDetail> listPack = null;
    string strRetval = string.Empty;
    PackageDetail objPack = null;
    int busSeat = 0;
    string status;
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!IsPostBack)
        {
            if (Request.QueryString["LocalSightId"] != null)
            {
                objlocal.LocalSitePackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["LocalSightId"]));
                hddnlocalPkgId.Value =Server.UrlDecode(Request.QueryString["LocalSightId"]);
                GetLocalData();
                FillGridviewPrice();
                FillPickUp();
            }
            FillIdentityType();
            FillGSTINState();           
            SetInitialRow();
            trIssueDt.Visible = false;
            trChqDDNo.Visible = false;
            trRef.Visible = false;
            txtPymntDate.Attributes.Add("readonly", "true");
            txtBookingdt.Attributes.Add("readonly", "true");
            txtIssueDate.Attributes.Add("readonly", "true");
            SetInitialRow_Price();
            txtSeat.Attributes.Add("readonly", "readonly");

        }

    }
    protected void FillGridviewPrice()
    {
        List<LocalSite> list = new List<LocalSite>();
        objlocal.Action = "RP";
        objlocal.LocalSitePackageId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["LocalSightId"]));
        using (TourManagementBALClient proxy = new TourManagementBALClient())
        {
            list = proxy.GetPackage(objlocal);
        }
        grdVehicle.DataSource = list;
        grdVehicle.DataBind();
        ddlprice.DataSource = list;
        ddlprice.DataTextField = "CatS";
        ddlprice.DataValueField = "PriceId";
        ddlprice.DataBind();
        ddlprice.Items.Insert(0, new ListItem("--All--", "0"));
        ViewState["Pricedetail"] = list;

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
                objlocal.LocalSitePackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["LocalSightId"]));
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
                    lblFoodPrice.Text = item.numFoodPrice.ToString();
                    lblRecreationPrice.Text = item.numRecreationPrice.ToString();
                   // lbldesc.Text = item.Description;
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

            else if (hdnValidFrm.Value != "0")
            {
                if ((Convert.ToDateTime(hdnValidFrm.Value).Date <= Convert.ToDateTime(txtBookingdt.Text).Date) == true)
                {
                    if ((Convert.ToDateTime(txtBookingdt.Text).Date <= Convert.ToDateTime(hdnValidTo.Value).Date) == false)
                    {
                        txtBookingdt.Text = string.Empty;
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('" + "Local SightSeeing validity date is " + hdnValidFrm.Value + " to " + hdnValidTo.Value + ". Booking date should be with in validity date. " + " ');", true);
                    }

                }
                else
                {
                    txtBookingdt.Text = string.Empty;
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('" + "Local SightSeeing validity date is " + hdnValidFrm.Value + " to " + hdnValidTo.Value + ". Booking date should be with in validity date. " + " ');", true);
                }

            }

        }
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
            if (ddlTitle.SelectedValue == "0")
            {
                return ddlTitle.ClientID + ";Please select Title!";
            }
            if (txtName.Text == string.Empty)
            {
                return txtName.ClientID + ";Please enter  Name!";
            }
            if (txtAge.Text == string.Empty)
            {
                return txtAge.ClientID + ";Please enter Age!";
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
                        if (listlocal.Any(c => c.Title == ddlTitle.SelectedItem.Text && c.Name == txtName.Text && c.Age == Convert.ToInt32(txtAge.Text)))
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
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Traveler details.", true);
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
                lblchk.Text = "Local SightSeeing is not available on  " + txtBookingdt.Text +  " ( " + bookingday[0] + " ) " + "  As its not available on Package Iteration days  " +
                               lblpkgIter.Text;
                lblchk.ForeColor = System.Drawing.Color.Red;
                btnCalPrice.Visible =false;
                return;


            }
            else
            {
                divCkhavl.Visible = true;
                lblchk.Text = "Local SightSeeing is available on  " + txtBookingdt.Text + " ( " + bookingday[0] + " ) " + "  You can proceed for payment  .  " 
                              ;
                lblchk.ForeColor = System.Drawing.Color.Green;
                //FillPaymentDetails();
                btnCalPrice.Visible = true;

            }

        }

        else
        {
            string[] outValues = strRetval.Split(';');
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
            outValues = null;
        }

    }

    List<TourPackage> list = new List<TourPackage>();
    TourPackage objtour = new TourPackage();

    protected void FillPaymentDetails()
    {
        divPay.Visible = true;
        objlocal = new LocalSite();
        List<Vehicle>  listVeh = new List<Vehicle>();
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
            objtour = null;
            list = null;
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
            if (txtVisitorNm.Text == string.Empty)
            {
                return txtVisitorNm.ClientID + ";Please enter Guest name !";

            }
            else
            {
                if (txtVisitorNm.Text[0] == '!' || txtVisitorNm.Text[0] == '@' || txtVisitorNm.Text[0] == '#' || txtVisitorNm.Text[0] == '$' || txtVisitorNm.Text[0] == '%' || txtVisitorNm.Text[0] == '^' || txtVisitorNm.Text[0] == '&' ||
                    txtVisitorNm.Text[0] == '*' || txtVisitorNm.Text[0] == '(' || txtVisitorNm.Text[0] == ')' || txtVisitorNm.Text[0] == '-' || txtVisitorNm.Text[0] == '_' || txtVisitorNm.Text[0] == '+' || txtVisitorNm.Text[0] == '=' ||
                    txtVisitorNm.Text[0] == '{' || txtVisitorNm.Text[0] == '}' || txtVisitorNm.Text[0] == '[' || txtVisitorNm.Text[0] == ']' || txtVisitorNm.Text[0] == '|' || txtVisitorNm.Text[0] == ';' || txtVisitorNm.Text[0] == ':' ||
                    txtVisitorNm.Text[0] == '<' || txtVisitorNm.Text[0] == '>' || txtVisitorNm.Text[0] == '?' || txtVisitorNm.Text[0] == ',' || txtVisitorNm.Text[0] == '.' || txtVisitorNm.Text[0] == '/' || txtVisitorNm.Text[0] == '\\' ||
                    txtVisitorNm.Text[0] == '~' || txtVisitorNm.Text[0] == '`' || txtVisitorNm.Text[0] == '\'' || txtVisitorNm.Text[0] == '\"')
                {

                    return txtVisitorNm.ClientID + ";Cannot allow special characters in 1st place of Guest name !";

                }
               
                if (chararry.Any(c => txtVisitorNm.Text.Contains(c)))
                {
                    return txtVisitorNm.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Guest name !";


                }
            }
            if (txtMobile.Text == string.Empty)
            {
                return txtMobile.ClientID + ";Please enter mobile no.!";
            }
            else
            {
                if (txtMobile.Text[0] == '!' || txtMobile.Text[0] == '@' || txtMobile.Text[0] == '#' || txtMobile.Text[0] == '$' || txtMobile.Text[0] == '%' || txtMobile.Text[0] == '^' || txtMobile.Text[0] == '&' ||
                    txtMobile.Text[0] == '*' || txtMobile.Text[0] == '(' || txtMobile.Text[0] == ')' || txtMobile.Text[0] == '-' || txtMobile.Text[0] == '_' || txtMobile.Text[0] == '+' || txtMobile.Text[0] == '=' ||
                    txtMobile.Text[0] == '{' || txtMobile.Text[0] == '}' || txtMobile.Text[0] == '[' || txtMobile.Text[0] == ']' || txtMobile.Text[0] == '|' || txtMobile.Text[0] == ';' || txtMobile.Text[0] == ':' ||
                    txtMobile.Text[0] == '<' || txtMobile.Text[0] == '>' || txtMobile.Text[0] == '?' || txtMobile.Text[0] == ',' || txtMobile.Text[0] == '.' || txtMobile.Text[0] == '/' || txtMobile.Text[0] == '\\' ||
                    txtMobile.Text[0] == '~' || txtMobile.Text[0] == '`' || txtMobile.Text[0] == '\'' || txtMobile.Text[0] == '\"')
                {

                    return txtMobile.ClientID + ";Cannot allow special characters in 1st place of mobile no. !";

                }

                if (chararry.Any(c => txtMobile.Text.Contains(c)))
                {
                    return txtMobile.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in mobile no. !";


                }
            }
            if (txtEmail.Text == string.Empty)
            {
                return txtEmail.ClientID + ";Please enter email id !";
            }
            else
            {
                if (txtEmail.Text[0] == '!' || txtEmail.Text[0] == '@' || txtEmail.Text[0] == '#' || txtEmail.Text[0] == '$' || txtEmail.Text[0] == '%' || txtEmail.Text[0] == '^' || txtEmail.Text[0] == '&' ||
                    txtEmail.Text[0] == '*' || txtEmail.Text[0] == '(' || txtEmail.Text[0] == ')' || txtEmail.Text[0] == '-' || txtEmail.Text[0] == '_' || txtEmail.Text[0] == '+' || txtEmail.Text[0] == '=' ||
                    txtEmail.Text[0] == '{' || txtEmail.Text[0] == '}' || txtEmail.Text[0] == '[' || txtEmail.Text[0] == ']' || txtEmail.Text[0] == '|' || txtEmail.Text[0] == ';' || txtEmail.Text[0] == ':' ||
                    txtEmail.Text[0] == '<' || txtEmail.Text[0] == '>' || txtEmail.Text[0] == '?' || txtEmail.Text[0] == ',' || txtEmail.Text[0] == '.' || txtEmail.Text[0] == '/' || txtEmail.Text[0] == '\\' ||
                    txtEmail.Text[0] == '~' || txtEmail.Text[0] == '`' || txtEmail.Text[0] == '\'' || txtEmail.Text[0] == '\"')
                {

                    return txtEmail.ClientID + ";Cannot allow special characters in 1st place of Email-Id !";

                }

                if (chararry.Any(c => txtEmail.Text.Contains(c)))
                {
                    return txtEmail.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Email-Id !";


                }
            }
            if (txtAddress.Text == string.Empty)
            {
                return txtAddress.ClientID + ";Please enter address!";
            }
            else
            {
                if (txtAddress.Text[0] == '!' || txtAddress.Text[0] == '@' || txtAddress.Text[0] == '#' || txtAddress.Text[0] == '$' || txtAddress.Text[0] == '%' || txtAddress.Text[0] == '^' || txtAddress.Text[0] == '&' ||
                    txtAddress.Text[0] == '*' || txtAddress.Text[0] == '(' || txtAddress.Text[0] == ')' || txtAddress.Text[0] == '-' || txtAddress.Text[0] == '_' || txtAddress.Text[0] == '+' || txtAddress.Text[0] == '=' ||
                    txtAddress.Text[0] == '{' || txtAddress.Text[0] == '}' || txtAddress.Text[0] == '[' || txtAddress.Text[0] == ']' || txtAddress.Text[0] == '|' || txtAddress.Text[0] == ';' || txtAddress.Text[0] == ':' ||
                    txtAddress.Text[0] == '<' || txtAddress.Text[0] == '>' || txtAddress.Text[0] == '?' || txtAddress.Text[0] == ',' || txtAddress.Text[0] == '.' || txtAddress.Text[0] == '/' || txtAddress.Text[0] == '\\' ||
                    txtAddress.Text[0] == '~' || txtAddress.Text[0] == '`' || txtAddress.Text[0] == '\'' || txtAddress.Text[0] == '\"')
                {

                    return txtAddress.ClientID + ";Cannot allow special characters in 1st place of Address !";

                }

                if (chararry.Any(c => txtAddress.Text.Contains(c)))
                {
                    return txtAddress.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Address !";


                }
            }
          
            //if (txtnoofAdult.Text == string.Empty)
            //{
            //    return txtnoofAdult.ClientID + ";Please enter no of adult!";
            //}
            //if (txtnoofchild.Text == string.Empty)
            //{
            //    return txtnoofchild.ClientID + ";Please enter no of child !";
            //}
            //if (txtnoOfpkg.Text == string.Empty)
            //{
            //    return txtnoOfpkg.ClientID + ";Please enter no of package !";
            //}
            if (txtBookingdt.Text == string.Empty)
            {
                return txtBookingdt.ClientID + ";Please enter Booking Date !";
            }

           
            return "1";
        }
        catch { return txtBookingdt.ClientID + ";Sorry ! You can not add Package Details !"; }
        
    }
    protected string ValidateAtSubmit()
    {
        try
        {
            if (txtVisitorNm.Text == string.Empty)
            {
                return txtVisitorNm.ClientID + ";Please enter Guest name !";

            }
            else
            {
                if (txtVisitorNm.Text[0] == '!' || txtVisitorNm.Text[0] == '@' || txtVisitorNm.Text[0] == '#' || txtVisitorNm.Text[0] == '$' || txtVisitorNm.Text[0] == '%' || txtVisitorNm.Text[0] == '^' || txtVisitorNm.Text[0] == '&' ||
                    txtVisitorNm.Text[0] == '*' || txtVisitorNm.Text[0] == '(' || txtVisitorNm.Text[0] == ')' || txtVisitorNm.Text[0] == '-' || txtVisitorNm.Text[0] == '_' || txtVisitorNm.Text[0] == '+' || txtVisitorNm.Text[0] == '=' ||
                    txtVisitorNm.Text[0] == '{' || txtVisitorNm.Text[0] == '}' || txtVisitorNm.Text[0] == '[' || txtVisitorNm.Text[0] == ']' || txtVisitorNm.Text[0] == '|' || txtVisitorNm.Text[0] == ';' || txtVisitorNm.Text[0] == ':' ||
                    txtVisitorNm.Text[0] == '<' || txtVisitorNm.Text[0] == '>' || txtVisitorNm.Text[0] == '?' || txtVisitorNm.Text[0] == ',' || txtVisitorNm.Text[0] == '.' || txtVisitorNm.Text[0] == '/' || txtVisitorNm.Text[0] == '\\' ||
                    txtVisitorNm.Text[0] == '~' || txtVisitorNm.Text[0] == '`' || txtVisitorNm.Text[0] == '\'' || txtVisitorNm.Text[0] == '\"')
                {

                    return txtVisitorNm.ClientID + ";Cannot allow special characters in 1st place of Guest name !";

                }

                if (chararry.Any(c => txtVisitorNm.Text.Contains(c)))
                {
                    return txtVisitorNm.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Guest name !";


                }
            }
            if (txtMobile.Text == string.Empty)
            {
                return txtMobile.ClientID + ";Please enter mobile no.!";
            }
            else
            {
                if (txtMobile.Text[0] == '!' || txtMobile.Text[0] == '@' || txtMobile.Text[0] == '#' || txtMobile.Text[0] == '$' || txtMobile.Text[0] == '%' || txtMobile.Text[0] == '^' || txtMobile.Text[0] == '&' ||
                    txtMobile.Text[0] == '*' || txtMobile.Text[0] == '(' || txtMobile.Text[0] == ')' || txtMobile.Text[0] == '-' || txtMobile.Text[0] == '_' || txtMobile.Text[0] == '+' || txtMobile.Text[0] == '=' ||
                    txtMobile.Text[0] == '{' || txtMobile.Text[0] == '}' || txtMobile.Text[0] == '[' || txtMobile.Text[0] == ']' || txtMobile.Text[0] == '|' || txtMobile.Text[0] == ';' || txtMobile.Text[0] == ':' ||
                    txtMobile.Text[0] == '<' || txtMobile.Text[0] == '>' || txtMobile.Text[0] == '?' || txtMobile.Text[0] == ',' || txtMobile.Text[0] == '.' || txtMobile.Text[0] == '/' || txtMobile.Text[0] == '\\' ||
                    txtMobile.Text[0] == '~' || txtMobile.Text[0] == '`' || txtMobile.Text[0] == '\'' || txtMobile.Text[0] == '\"')
                {

                    return txtMobile.ClientID + ";Cannot allow special characters in 1st place of mobile no. !";

                }

                if (chararry.Any(c => txtMobile.Text.Contains(c)))
                {
                    return txtMobile.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in mobile no. !";


                }
            }
            if (txtEmail.Text == string.Empty)
            {
                return txtEmail.ClientID + ";Please enter email id !";
            }
            else
            {
                if (txtEmail.Text[0] == '!' || txtEmail.Text[0] == '@' || txtEmail.Text[0] == '#' || txtEmail.Text[0] == '$' || txtEmail.Text[0] == '%' || txtEmail.Text[0] == '^' || txtEmail.Text[0] == '&' ||
                    txtEmail.Text[0] == '*' || txtEmail.Text[0] == '(' || txtEmail.Text[0] == ')' || txtEmail.Text[0] == '-' || txtEmail.Text[0] == '_' || txtEmail.Text[0] == '+' || txtEmail.Text[0] == '=' ||
                    txtEmail.Text[0] == '{' || txtEmail.Text[0] == '}' || txtEmail.Text[0] == '[' || txtEmail.Text[0] == ']' || txtEmail.Text[0] == '|' || txtEmail.Text[0] == ';' || txtEmail.Text[0] == ':' ||
                    txtEmail.Text[0] == '<' || txtEmail.Text[0] == '>' || txtEmail.Text[0] == '?' || txtEmail.Text[0] == ',' || txtEmail.Text[0] == '.' || txtEmail.Text[0] == '/' || txtEmail.Text[0] == '\\' ||
                    txtEmail.Text[0] == '~' || txtEmail.Text[0] == '`' || txtEmail.Text[0] == '\'' || txtEmail.Text[0] == '\"')
                {

                    return txtEmail.ClientID + ";Cannot allow special characters in 1st place of Email-Id !";

                }

                if (chararry.Any(c => txtEmail.Text.Contains(c)))
                {
                    return txtEmail.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Email-Id !";


                }
            }
            if (txtAddress.Text == string.Empty)
            {
                return txtAddress.ClientID + ";Please enter address!";
            }
            else
            {
                if (txtAddress.Text[0] == '!' || txtAddress.Text[0] == '@' || txtAddress.Text[0] == '#' || txtAddress.Text[0] == '$' || txtAddress.Text[0] == '%' || txtAddress.Text[0] == '^' || txtAddress.Text[0] == '&' ||
                    txtAddress.Text[0] == '*' || txtAddress.Text[0] == '(' || txtAddress.Text[0] == ')' || txtAddress.Text[0] == '-' || txtAddress.Text[0] == '_' || txtAddress.Text[0] == '+' || txtAddress.Text[0] == '=' ||
                    txtAddress.Text[0] == '{' || txtAddress.Text[0] == '}' || txtAddress.Text[0] == '[' || txtAddress.Text[0] == ']' || txtAddress.Text[0] == '|' || txtAddress.Text[0] == ';' || txtAddress.Text[0] == ':' ||
                    txtAddress.Text[0] == '<' || txtAddress.Text[0] == '>' || txtAddress.Text[0] == '?' || txtAddress.Text[0] == ',' || txtAddress.Text[0] == '.' || txtAddress.Text[0] == '/' || txtAddress.Text[0] == '\\' ||
                    txtAddress.Text[0] == '~' || txtAddress.Text[0] == '`' || txtAddress.Text[0] == '\'' || txtAddress.Text[0] == '\"')
                {

                    return txtAddress.ClientID + ";Cannot allow special characters in 1st place of Address !";

                }

                if (chararry.Any(c => txtAddress.Text.Contains(c)))
                {
                    return txtAddress.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Address !";


                }
            }

            //if (txtnoofAdult.Text == string.Empty)
            //{
            //    return txtnoofAdult.ClientID + ";Please enter no of adult!";
            //}
            //if (txtnoofchild.Text == string.Empty)
            //{
            //    return txtnoofchild.ClientID + ";Please enter no of child !";
            //}
            //if (txtnoOfpkg.Text == string.Empty)
            //{
            //    return txtnoOfpkg.ClientID + ";Please enter no of package !";
            //}
            if (txtBookingdt.Text == string.Empty)
            {
                return txtBookingdt.ClientID + ";Please enter Booking Date !";
            }

            int adult = ((List<PackageDetail>)ViewState["CurrentListPrice"]).Sum(x => x.intAdult) + ((List<PackageDetail>)ViewState["CurrentListPrice"]).Sum(x => x.intChild);
            if (grvTarif.Rows.Count > adult)
            {

                return grvTarif.ClientID + ";No of passenger detail should not exceed no of adult and child in package !";
            }

            return "1";
        }
        catch { return txtBookingdt.ClientID + ";Sorry ! You can not add Package Details !"; }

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
    protected void rdbModPymnt_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdbModPymnt.SelectedValue != "1" && rdbModPymnt.SelectedValue != "4")
        {
            trIssueDt.Visible = true;
            trChqDDNo.Visible = true;
            trRef.Visible = false;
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


            trIssueDt.Visible = false;
            trChqDDNo.Visible = false;
        }
        txtIssueDate.Text = "";
        txtChqDDNo.Text = "";
        txtRefNo.Text = "";
    }
    /// <summary>
    /// Check Bus Availability
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// 
    public string CheckAvailability()
    {
        listPack = new List<PackageDetail>();
        objPack = new PackageDetail();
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
                    objlocal.dtBookingDt = txtBookingdt.Text;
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
                            
                            status= "1";
                        }
                    }
                    else
                    {
                        //Message Package can not be booked as seats are not available
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('Available seat(s) are not enough. So Package can not be booked.').focus();alert('Please enter Booking Date !');", true);
                        status= "1";
                    }
            }

        }

        return status;
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string message;
        string message2;
       
        try
        {
            
                if ((strRetval = ValidateAtSubmit()) == "1")
                {


                    if (CheckAvailability() == "1")
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Available seat(s) are not enough. So Package can not be booked. Choose another booking date or you may change package.');", true);
                        return;
                    }

                    else
                    {

                        objlocal = new LocalSite();
                        //objlocal.vchTypeId = hdnvchTypeId.Value == "JTDC05" ? "05" : hdnvchTypeId.Value;
                        //For online packaege booking intBookingType=1
                        objlocal.intBookingType = 2;
                        //objlocal.intUserType = Convert.ToInt32(hddnintUserType.Value);
                        //objlocal.intUserId = Convert.ToInt32(hdnUserId.Value);
                        objlocal.intUserType = 20;
                        objlocal.LocalSitePackageId = Convert.ToInt32(hddnlocalPkgId.Value);
                        objlocal.dtBookingDt = txtBookingdt.Text;
                        //objlocal.numbaseAmt = Convert.ToDecimal(lbltotBill.Value);

                        //objlocal.numDiscountedAmt = Convert.ToDecimal(lblAftrDisAmt.Value == "" ? "0.00" : lblAftrDisAmt.Value);
                        //objlocal.numLuxuryTax = Convert.ToDecimal(lblLuxuryTax.Value == "" ? "0.00" : lblLuxuryTax.Value);
                        //objlocal.numServixTaxAmt = Convert.ToDecimal(lblServiceTax.Value == "" ? "0.00" : lblServiceTax.Value);
                        //objlocal.numTotalAmt = Convert.ToDecimal(lblPaybleAmt.Value);
                        objlocal.CreatedBy = Convert.ToInt32(Session["UserId"]);

                        // objlocal.PaymentDetails = ViewState["PaymentDetails"] as List<LocalSite>;
                        objlocal.PackageVehiclePrice = ViewState["PaymentDetails"] as List<Vehicle>;
                        objlocal.PassengerDetails = ViewState["CurrentList"] as List<LocalSite>;

                        objlocal.vchVisitorName = txtVisitorNm.Text;
                        objlocal.vchAddress = txtAddress.Text;
                        objlocal.vchMobile = txtMobile.Text;
                        objlocal.vchEmailId = txtEmail.Text;
                        // objlocal.intNoofAdlt = Convert.ToInt32(txtnoofAdult.Text);
                        //objlocal.intNoofChlid = Convert.ToInt32(txtnoofchild.Text);
                        // objlocal.intNoofPackgSelect = Convert.ToInt32(txtnoOfpkg.Text);
                        objlocal.dtPayment = txtPymntDate.Text;
                        objlocal.dtIssudate = txtIssueDate.Text;
                        objlocal.vchChqueDDNo = txtChqDDNo.Text;
                        objlocal.intPaymentmode = Convert.ToInt32(rdbModPymnt.SelectedValue);
                        if (rdbModPymnt.SelectedValue == "4")
                        {
                            objlocal.vchChqueDDNo = txtRefNo.Text;
                        }
                        objlocal.Action = "LSSB";
                        //-----------------------------  GSTIN Information added on  19-12-2017 ------------------------
                        objlocal.vchReceiverName = txtReceiverName.Text;
                        objlocal.vchRecevierAddress = txtReceAddress.Text;
                        objlocal.vchGSTIN = txtGSTIN.Text;
                        objlocal.vchstatecode = txtReceivStateCode.Text;
                        objlocal.intStateId = Convert.ToInt32(ddlState.SelectedValue);
                        objlocal.intIdentityId = Convert.ToInt32(ddlIdentityType.SelectedValue);
                        objlocal.vchIdentity = ddlIdentityType.SelectedItem.Text;
                        objlocal.vchIdentityNo = txtIdentity.Text;
                        objlocal.intPickUpId = Convert.ToInt32(ddlPickUp.SelectedValue);
                        objlocal.lstPackDtl = (List<PackageDetail>)ViewState["CurrentListPrice"];
                        objlocal.vchTypeId = "05";
                        using (TourManagementBALClient proxy = new TourManagementBALClient())
                        {
                            strRetval = proxy.AddLocalSite(objlocal);
                        }
                        string[] rtnVall = new string[2];
                        rtnVall = strRetval.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVall[0]));
                        if (rtnVall[0] == "155" || rtnVall[0] == "152")
                        {
                            objlocal = new LocalSite();
                            objlocal.Action = "PTM";
                            objlocal.intBookingId = Convert.ToInt32(rtnVall[1]);

                            using (TourManagementBALClient proxy = new TourManagementBALClient())
                            {
                                strRetval = proxy.AddLocalSite(objlocal);
                            }

                            string[] rtnVal = new string[3];
                            rtnVal = strRetval.Split(',');

                            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                            message2 = "Ticket no is " + rtnVal[2];
                            if (rtnVal[0] == "150" || rtnVal[0] == "151" || rtnVal[0] == "152")
                            {

                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + message2 + "');window.location='LocalSiteSeeingInvoice.aspx?Boking=" + rtnVal[1] + "&LocalPkgId=" + hddnlocalPkgId.Value + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='EditLocalSiteSeeing.aspx';", true);
                            }

                        }

                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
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
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='BookLocalSiteSeeing.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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
            objpick.intTourPackageId = Convert.ToInt32(hddnlocalPkgId.Value);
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
        catch {  }
        finally {  }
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
                    // Local site price id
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
                        if (ddlprice.SelectedItem.Text.Contains("Bus") || listlocal[0].CatId == 38)
                        {
                           
                           // txtSeat.Text = listlocal[0].intNoofChlid.ToString();
                            //chkBus.Visible = true;
                            //DivSeat.Visible = true;
                            // trbus.Visible = true;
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
                                    busSeat = Convert.ToInt32(listPack.Where(l => l.intpriceid == Convert.ToInt32(ddlprice.SelectedValue) && (l.slno!=rowIndex)).Sum(l => l.intNoOfNight));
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
                            //lblthSeat.Text = "Seats";
                            //// chkBus.Visible = false;
                            //DivSeat.Visible = false;

                            //trbus.Visible = false;
                        }
                      
                    }
                    else
                    {
                        txtSeat.Text = "";
                        hdnPricee.Value = "0";
                        thAvailble.Visible = false;
                        tdAvail.Visible = false;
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
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            var r = hdnPricee.Value;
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
                        //objPack.intCategory = Convert.ToInt32(ddlprice.SelectedValue);
                        objPack.intCategory = Convert.ToInt32(hdnCatId.Value);
                        objPack.intpriceid = Convert.ToInt32(ddlprice.SelectedValue);
                        objPack.intSeatNo = Convert.ToInt32(txtSeat.Text);
                        objPack.decvehiclePrc = Convert.ToDecimal(hdnPricee.Value);
                        string[] seats = null;
                        if (hdnCatId.Value == "38" || ddlprice.SelectedItem.Text.Contains("Bus"))
                        {

                           // objPack.vchRoomType = Bookseats.Substring(0, Bookseats.Length - 1);
                           // seats = objPack.vchRoomType.Split(',');
                            objPack.intNoOfNight = Convert.ToInt32(ddlAvailableSt.SelectedValue);// for bus
                            objPack.decvehiclePrc = (Convert.ToDecimal(hdnPricee.Value) * Convert.ToInt32(ddlAvailableSt.SelectedValue));
                        }
                        else
                        {
                           // objPack.vchRoomType = string.Empty;
                            objPack.intNoOfNight = 0;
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

                if (Convert.ToInt32(ddlAvailableSt.SelectedValue) != (adult))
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
}