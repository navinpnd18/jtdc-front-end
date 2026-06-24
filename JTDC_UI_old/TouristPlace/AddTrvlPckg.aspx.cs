#region Page Info
//**********************************************************************************************
// File Name             : AddTrvlPckg.aspx.cs
// Description           : This page adds Localsite Package
// Created by            : Abhishek Behera
// Created on            : 13/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                              1                           23/05/2016          Subhashree Chinaray             Removed arrival,departure date,added snippet
//                                                                                                              did changes in service implementation for successful build the page
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_LocalSitePackage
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
using System.IO;
using System.Text;
using Transport;
using CommonService;
using System.Drawing;
using System.Configuration;
    public partial class AddTrvlPckg : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        LocalSite objLocalSite = new LocalSite();
        Destination objDesti = new Destination();
        List<LocalSite> ObjList = new List<LocalSite>();
        List<Destination> listDesti = new List<Destination>();
        string message = string.Empty;
        string strRetval = string.Empty;
        char[] chararry = { '<', '>', '\'', '\"', '&', '%', '!', '=' };
        char[] ck = {  '\'', '\"', '&', '%', '!', '=' };
        string MaxID = string.Empty;
        List<LocalSite> listItem = new List<LocalSite>();
        static int rowIndex = -1;
        string UpldHotlPhotDimnson = ConfigurationManager.AppSettings["UpldHotlPhotDimnson"];
        string[] strDimensonVal = null;

        protected void Page_Load(object sender, EventArgs e)
        {

            this.Form.DefaultButton = btnSubmit.UniqueID;
            System.Threading.Thread.Sleep(900);
            //txtarrivaldate.Attributes.Add("readonly", "readonly");
            //txtdepartdate.Attributes.Add("readonly", "readonly");
            txtvalidfrom.Attributes.Add("readonly", "readonly");
            txtvalidto.Attributes.Add("readonly", "readonly");
            txtartime.Attributes.Add("readonly", "readonly");
            txtdptime.Attributes.Add("readonly", "readonly");
            strDimensonVal = UpldHotlPhotDimnson.Split('*');
            if (!Page.IsPostBack)
            {
                SetInitialRowDestina();
                SetInitialRow();
                FillCategory();

                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                    //FillGridview();
                    FillGridviewPrice();
                    FillGridviewDestination();
                    ButtonText();
                }
            }
        }
        protected void FillCategory()
        {

            try
            {

                objMangeVehicle.Action = "FC";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjCat = proxy.GetCategory(objMangeVehicle);
                }
                ddlVehiclCat.DataSource = ObjCat;
                ddlVehiclCat.DataValueField = "CategoryId";
                ddlVehiclCat.DataTextField = "CategoryName";
                ddlVehiclCat.DataBind();
                ddlVehiclCat.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected string ValidatePrice()
        {
            try
            {

                strRetval = CommonHelper.Validatedropdown(ddlVehiclCat, "Vehicle category ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }

                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPrice, "Price(including all Tax) ", 9);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }

               
                return "1";
            }
            catch 
            {
                ddlVehiclCat.Focus();

                return "Sorry ! You can not add Vehicle Price details !"; 
            
            }
        }
        private void AddPrice()
        {
            List<LocalSite> listItem = new List<LocalSite>();
            try
            {
                if ((strRetval = ValidatePrice()) == "1")
                {
                    if (ViewState["CurrentListPrice"] != null)
                    {
                        listItem = (List<LocalSite>)ViewState["CurrentListPrice"];
                        objLocalSite.PriceId = Convert.ToInt32(hdnPrice1.Value);
                        objLocalSite.LocalSitePackageId = Convert.ToInt32(hdnId.Value);
                        objLocalSite.CatId = Convert.ToInt32(ddlVehiclCat.SelectedValue);
                        objLocalSite.CatS = ddlVehiclCat.SelectedItem.Text;
                        objLocalSite.dcmPrice =Convert.ToDecimal( txtPrice.Text);
                        objLocalSite.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objLocalSite.SlNo = listItem.Count + 1;
                        if (txtTotSeat.Text != "")
                        {
                            objLocalSite.intNoofAdlt = Convert.ToInt32(txtTotSeat.Text);
                        }
                        if (txtSeatNo.Text != "")
                        {
                            objLocalSite.intNoofChlid = Convert.ToInt32(txtSeatNo.Text);
                        }
                        objLocalSite.vchChqueDDNo = txtbusName.Text;
                        if (btnAddMoreVehicle.Text == "Add More" || btnAddMoreVehicle.Text == "Add")
                        {
                            if (ddlVehiclCat.SelectedValue == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Details is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                            }
                            else
                            {

                                if (listItem.Any(c => c.CatId == Convert.ToInt32(ddlVehiclCat.SelectedValue) && c.vchChqueDDNo == txtbusName.Text && c.vchChqueDDNo!=""))
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Details is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                                }
                                else
                                {
                                    listItem.Add(objLocalSite);
                                    ClearPrice();
                                }

                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                listItem = (List<LocalSite>)ViewState["CurrentListPrice"];


                                if (hdnPriceId.Value == "0")
                                {


                                    if (listItem.Any(c => c.CatId == Convert.ToInt32(ddlVehiclCat.SelectedValue) && c.vchChqueDDNo == txtbusName.Text && c.vchChqueDDNo != "" && c.SlNo != rowIndex))
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                                        return;
                                    }

                                    else
                                    {
                                        listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objLocalSite.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objLocalSite);

                                        ClearPrice();
                                        btnAddMoreVehicle.Text = "Add More";
                                    }



                                }


                                else
                                {

                                    if (listItem.Any(c => c.CatId == Convert.ToInt32(ddlVehiclCat.SelectedValue) && c.vchChqueDDNo == txtbusName.Text && c.vchChqueDDNo != "" && c.PriceId != Convert.ToInt32(hdnPriceId.Value)))
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                                    }

                                    else
                                    {
                                        listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objLocalSite.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objLocalSite);
                                        //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                        ClearPrice();
                                        btnAddMoreVehicle.Text = "Add More";
                                    }


                                }


                                //if (listItem.Any(c => c.CatId == Convert.ToInt32(ddlVehiclCat.SelectedValue) && c.PriceId != Convert.ToInt32(hdnPriceId.Value)))
                                //{
                                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Details is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                                //}


                                ////var LncNumber = listItem.Where((LncNumb, index) => LncNumb.CatId == Convert.ToInt32(ddlVehiclCat.SelectedValue) && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));

                                ////if (listItem.Any(c => c.CatId == Convert.ToInt32(ddlVehiclCat.SelectedValue)))
                                ////{
                                ////    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Details is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                                ////}


                                //else
                                //{
                                //    listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                //    listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objLocalSite);
                                //    //accAddMoreVehicle.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                //    ClearPrice();

                                //}
                            }
                        }
                        ViewState["CurrentListPrice"] = listItem;
                        grdVehicle.DataSource = listItem;
                        grdVehicle.DataBind();
                        rowIndex = -1;

                        if (grdVehicle.Rows.Count > 0 && btnAddMoreVehicle.Text != "Update")
                        {
                            //btnSubmit.Enabled = true;
                            btnAddMoreVehicle.Text = "Add More";
                            grdVehicle.Focus();
                        }
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Vehicle Price details.", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }
            catch { listItem = null; objLocalSite = null; }
            finally { listItem = null; objLocalSite = null; }
        }
        protected void btnAddMoreVehicle_Click(object sender, EventArgs e)
        {
            try
            {
                AddPrice();

            }
            catch { }
            finally { }
        }
        protected void ClearPrice()
        {
            try
            {
                ddlVehiclCat.SelectedValue = "0";
                txtPrice.Text = string.Empty;
                txtSeatNo.Text = string.Empty;
                txtbusName.Text = string.Empty;
                txtTotSeat.Text = string.Empty;
            }
            catch { }
            finally { }

        }
        private void SetInitialRow()
        {
            listItem = new List<LocalSite>();
            try
            {
                ViewState["CurrentListPrice"] = listItem;
                grdVehicle.DataSource = listItem;
                grdVehicle.DataBind();

                if (grdVehicle.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddMoreVehicle.Text = "Add More";
                    grdVehicle.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddMoreVehicle.Text = "Add";
                    grdVehicle.Focus();
                }

            }
            catch   {        }
            finally { listItem = null; }
        }   


        protected void grdVehicle_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            listItem = new List<LocalSite>();
            try
            {
                //ClearPrice();
                if (ViewState["CurrentListPrice"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                    listItem = (List<LocalSite>)ViewState["CurrentListPrice"];
                    ddlVehiclCat.SelectedValue = ((HiddenField)(grdVehicle.Rows[e.RowIndex].FindControl("hdnV"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdVehicle.Rows[e.RowIndex].FindControl("hdnV"))).Value.ToString();
                    txtPrice.Text = grdVehicle.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                    hdnPriceId.Value = ((HiddenField)grdVehicle.Rows[e.RowIndex].FindControl("hdnPrice")).Value;
                    txtTotSeat.Text = grdVehicle.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                    if (ddlVehiclCat.SelectedValue == "38" || ddlVehiclCat.SelectedItem.Text.Contains("Bus"))
                    {
                        thSeatNo.Visible = true;
                        trSeatNo.Visible = true;
                        thbus.Visible = true;
                        Tdbusname.Visible = true;
                        txtSeatNo.Text = grdVehicle.Rows[e.RowIndex].Cells[4].Text.Trim().ToString();
                        txtbusName.Text = grdVehicle.Rows[e.RowIndex].Cells[5].Text.Trim().ToString();

                    }
                    else
                    {
                        thSeatNo.Visible = false;
                        trSeatNo.Visible = false;
                        thbus.Visible = false;
                        Tdbusname.Visible = false;
                        txtSeatNo.Text = string.Empty;
                        txtbusName.Text = string.Empty;
                    }

                    btnAddMoreVehicle.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { listItem = null; }
            finally { listItem = null; }
        }


        protected void grdVehicle_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentListPrice"] != null)
            {
                ClearPrice();
                listItem = new List<LocalSite>();
                try
                {
                    listItem = (List<LocalSite>)ViewState["CurrentListPrice"];
                    listItem.RemoveAt(e.RowIndex);
                    ViewState["CurrentListPrice"] = listItem;
                    grdVehicle.DataSource = listItem;
                    grdVehicle.DataBind();
                    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";

                    if (grdVehicle.Rows.Count > 0)
                    {
                        //btnSubmit.Enabled = true;
                        btnAddMoreVehicle.Text = "Add More";
                        grdVehicle.Focus();
                    }
                    else
                    {
                        // btnSubmit.Enabled = false;
                        btnAddMoreVehicle.Text = "Add";
                        grdVehicle.Focus();
                    }

                }
                catch { listItem = null; }
                finally { listItem = null; }
            }
        }

        protected void FillGridviewPrice()
        {
            objLocalSite.Action = "RP";
            objLocalSite.LocalSitePackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listItem = proxy.GetPackage(objLocalSite);
            }
            grdVehicle.DataSource = listItem;
            grdVehicle.DataBind();
            ViewState["CurrentListPrice"] = listItem;

            if (grdVehicle.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddMoreVehicle.Text = "Add More";
                grdVehicle.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddMoreVehicle.Text = "Add";
                grdVehicle.Focus();
            }
        }

        protected void FillGridviewDestination()
        {
            objLocalSite.Action = "LD";
            objLocalSite.LocalSitePackageId = Convert.ToInt32(Server.UrlDecode(Request.QueryString["CId"]));
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listDesti = proxy.GetDestination(objLocalSite);
            }
            grdSite.DataSource = listDesti;
            grdSite.DataBind();

            for (int i = 0; i < listDesti.Count(); i++)
            {
                Destination item = listDesti[i];
                listDesti[i].vchPlace = HttpUtility.HtmlDecode(item.vchPlace).ToString();
            }

            ViewState["CurrentListSite"] = listDesti;

            if (grdVehicle.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddMoreVehicle.Text = "Add More";
                grdVehicle.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddMoreVehicle.Text = "Add";
                grdVehicle.Focus();
            }
        }

     
        private void Add()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;

            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {

                    if (Request.QueryString["CId"] == null)
                    {
                        objLocalSite.LocalSitePackageId = 0;

                    }
                    else
                    {
                        objLocalSite.LocalSitePackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));

                    }


                    if (ViewState["CurrentListPrice"] == null || ((List<LocalSite>)ViewState["CurrentListPrice"]).Count == 0)
                    {
                        strRetval = ddlVehiclCat.ClientID + ";Please enter Vehicle Price details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else
                    {
                        objLocalSite.Action = "A";
                        //objLocalSite.LocalSitePackageId = Convert.ToInt32(Request.QueryString["CId"]);
                        objLocalSite.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objLocalSite.PackageName = txtpackagename.Text.Trim();
                        //objLocalSite.Price = Convert.ToDecimal(txtprice.Text.Trim());
                        //objLocalSite.Depart = Convert.ToDateTime(txtdepartdate.Text.Trim());
                        objLocalSite.Dptime = txtdptime.Text.Trim();
                        //objLocalSite.Arrival = Convert.ToDateTime(txtarrivaldate.Text.Trim());
                        objLocalSite.Artime = txtartime.Text.Trim();
                        objLocalSite.ValidFrom = txtvalidfrom.Text.Trim();
                        objLocalSite.ValidTo = txtvalidto.Text.Trim();
                        objLocalSite.Description = CKEditor1.Text.Trim();
                        objLocalSite.vchSnippet = txtContactDtls.Text;
                        objLocalSite.ShowinWeb = Convert.ToInt32(rbtnShowInWebsite.SelectedValue);
                        if (rbtnShowInWebsite.SelectedValue == "0")
                        {
                            objLocalSite.BookingAvailable = Convert.ToInt32(rbtnBookingAvailable.SelectedValue);
                        }
                        else
                        {
                            objLocalSite.BookingAvailable = 1;
                        }
                        if (CheckBox1.Checked == true)
                        {
                            objLocalSite.Monday = 1;
                        }
                        if (CheckBox2.Checked == true)
                        {
                            objLocalSite.Tuesday = 1;
                        }
                        if (CheckBox3.Checked == true)
                        {
                            objLocalSite.Wednesday = 1;
                        }
                        if (CheckBox4.Checked == true)
                        {
                            objLocalSite.Thursday = 1;
                        }
                        if (CheckBox5.Checked == true)
                        {
                            objLocalSite.Friday = 1;
                        }
                        if (CheckBox6.Checked == true)
                        {
                            objLocalSite.Saturday = 1;
                        }
                        if (CheckBox7.Checked == true)
                        {
                            objLocalSite.Sunday = 1;
                        }
                        objLocalSite.PackagePrice = (List<LocalSite>)ViewState["CurrentListPrice"];
                        objLocalSite.lstDesti = (List<Destination>)ViewState["CurrentListSite"];
                        if (txtfoodprice.Text != "")
                        {
                            objLocalSite.numFoodPrice = Convert.ToDecimal(txtfoodprice.Text);
                        }
                        if (txtRecreprice.Text != "")
                        {
                            objLocalSite.numRecreationPrice = Convert.ToDecimal(txtRecreprice.Text);
                        }
                        objLocalSite.vchFoodDesc = txtFoodDesc.Text;
                        objLocalSite.vchRecreationDesc = txtRecreDesc.Text;
                        objLocalSite.vchItinerary = CKEItinerary.Text;
                        objLocalSite.vchInclusion = txtInclusions.Text;
                        objLocalSite.vchExclusion = txtExclusions.Text;
                        objLocalSite.vchMobile = txtmob.Text;
                        using (TourManagementBALClient proxy = new TourManagementBALClient())
                        {
                            strRetval = proxy.AddLocalSite(objLocalSite);
                        }
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                        //If Duplicate record is exist
                        if (strRetval == "4")
                        {
                            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
                        }
                        else
                        {
                            if (hdnId.Value == "0")
                            {

                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AddTrvlPckg.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='VwTvlPckg.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&PkgNm=" + Request.QueryString["PkgNm"] + "';", true);
                            }
                        }

                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }

            catch (FaultException ex)
            {
                objLocalSite = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch { objLocalSite = null; strRetval = null; }
            finally { objLocalSite = null; }
        }
        private void ButtonText()
        {
            if (hdnId.Value == "0")
            {
                btnSubmit.Text = "Submit";
                btnReset.Text = "Reset";
            }
            else
            {
                btnSubmit.Text = "Update";
                btnReset.Text = "Cancel";
            }
        }

        private void ClearAll()
        {
            txtpackagename.Text = string.Empty;
           
            CheckBox1.Checked = false;
            CheckBox2.Checked = false;
            CheckBox3.Checked = false;
            CheckBox4.Checked = false;
            CheckBox5.Checked = false;
            CheckBox6.Checked = false;
            CheckBox7.Checked = false;

            //txtdepartdate.Text = string.Empty;
           // txtarrivaldate.Text = string.Empty;
            txtvalidfrom.Text = string.Empty;
            txtvalidto.Text = string.Empty;
            txtContactDtls.Text = string.Empty;
            CKEItinerary.Text = string.Empty;
            txtInclusions.Text = string.Empty;
            txtExclusions.Text = string.Empty;
            CKEditor1.Text = string.Empty;

        }
        protected string ValidateAll()
        {
            try
            {

                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtpackagename, "Package Name ", 200);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                if (CheckBox1.Checked == false)
                {
                    if (CheckBox2.Checked == false)
                    {

                        if (CheckBox3.Checked == false)
                        {
                            if (CheckBox4.Checked == false)
                            {
                                if (CheckBox5.Checked == false)
                                {
                                    if (CheckBox6.Checked == false)
                                    {
                                        if (CheckBox7.Checked == false)
                                        {
                                            CheckBox1.Focus();
                                            return "Please Select CheckBox !";
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (txtdptime.Text == string.Empty)
                {
                    txtdptime.Focus();
                    return "Departure Time can not be left blank ";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtdptime, "Departure Time") != "PASS")
                    {
                        txtdptime.Focus();
                        return CommonHelper.ValidateTextbox_First_Char(txtdptime, "Departure Time");

                    }
                }

                if (txtartime.Text == string.Empty)
                {
                    txtartime.Focus();
                    return strRetval = "Return Arrival Time can not be left blank ";
                }

                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtartime, "Return Arrival Time") != "PASS")
                    {
                        txtartime.Focus();
                        return CommonHelper.ValidateTextbox_First_Char(txtartime, "Return Arrival Time");

                    }
                }

                if (txtdptime.Text != string.Empty && txtartime.Text != string.Empty)
                {
                    if (txtdptime.Text == txtartime.Text)
                    {
                        txtartime.Focus();
                        return strRetval = "Departure Time can not be same with Return Arrival Time ";

                    }

                }



                if (txtvalidfrom.Text == string.Empty)
                {
                    txtvalidfrom.Focus();
                    return "Valid From can not be left blank ";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtvalidfrom, "Valid From") != "PASS")
                    {
                        txtvalidfrom.Focus();
                        return CommonHelper.ValidateTextbox_First_Char(txtvalidfrom, "Valid From");

                    }
                }


                if (txtvalidto.Text == string.Empty)
                {
                    txtvalidto.Focus();
                    return "Valid To can not be left blank ";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtvalidto, "Valid To") != "PASS")
                    {
                        txtvalidto.Focus();
                        return CommonHelper.ValidateTextbox_First_Char(txtvalidto, "Valid To");

                    }

                }

                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtContactDtls, "Snippet ", 500);

                if (strRetval != "PASS")
                {
                    return strRetval;
                }

                //if (CKEditor1.Text == string.Empty)
                //{
                //    CKEditor1.Focus();
                //    return "Please Enter Description !";
                //}

                TextBox2.Text = Server.HtmlDecode(CKEItinerary.Text);
                if (CommonHelper.ValidateCKEditor(TextBox2, "Itinerary ") != "PASS")
                {
                    CKEItinerary.Focus();
                    return CommonHelper.ValidateCKEditor(TextBox2, "Itinerary ");
                }


                TextBox3.Text = Server.HtmlDecode(txtInclusions.Text);
                if (CommonHelper.ValidateCKEditor(TextBox3, "Inclusions ") != "PASS")
                {
                    txtInclusions.Focus();
                    return CommonHelper.ValidateCKEditor(TextBox3, "Inclusions ");
                }


                TextBox4.Text = Server.HtmlDecode(txtExclusions.Text);
                if (CommonHelper.ValidateCKEditor(TextBox4, "Exclusions ") != "PASS")
                {
                    txtExclusions.Focus();
                    return CommonHelper.ValidateCKEditor(TextBox4, "Exclusions ");
                }

                TextBox1.Text = Server.HtmlDecode(CKEditor1.Text);
                if (CommonHelper.ValidateCKEditor(TextBox1, "Description ") != "PASS")
                {
                    CKEditor1.Focus();
                    return CommonHelper.ValidateCKEditor(TextBox1, "Description ");
                }


                //if (txtpackagename.Text == string.Empty)
                //{
                //    return txtpackagename.ClientID + ";Please Enter Package Name !";
                //}
                //else
                //{
                //    if (txtpackagename.Text[0] == '!' || txtpackagename.Text[0] == '@' || txtpackagename.Text[0] == '#' || txtpackagename.Text[0] == '$' || txtpackagename.Text[0] == '%' || txtpackagename.Text[0] == '^' || txtpackagename.Text[0] == '&' ||
                //     txtpackagename.Text[0] == '*' || txtpackagename.Text[0] == '(' || txtpackagename.Text[0] == ')' || txtpackagename.Text[0] == '-' || txtpackagename.Text[0] == '_' || txtpackagename.Text[0] == '+' || txtpackagename.Text[0] == '=' ||
                //     txtpackagename.Text[0] == '{' || txtpackagename.Text[0] == '}' || txtpackagename.Text[0] == '[' || txtpackagename.Text[0] == ']' || txtpackagename.Text[0] == '|' || txtpackagename.Text[0] == ';' || txtpackagename.Text[0] == ':' ||
                //     txtpackagename.Text[0] == '<' || txtpackagename.Text[0] == '>' || txtpackagename.Text[0] == '?' || txtpackagename.Text[0] == ',' || txtpackagename.Text[0] == '.' || txtpackagename.Text[0] == '/' || txtpackagename.Text[0] == '\\' ||
                //     txtpackagename.Text[0] == '~' || txtpackagename.Text[0] == '`' || txtpackagename.Text[0] == '\'' || txtpackagename.Text[0] == '\"')
                //    {

                //        return txtpackagename.ClientID + ";Cannot allow special characters in 1st place of Enter Package Name !";

                //    }
                //    if (chararry.Any(c => txtpackagename.Text.Contains(c)))
                //    {
                //        return txtpackagename.ClientID + ";Cannot allow <,>,\",%,!,= and single quote characters in Enter Package Name !";


                //    }

                //}
                ////if (txtprice.Text == string.Empty)
                ////{
                ////    return txtprice.ClientID + ";Please Enter Price !";
                ////}
                //if (CheckBox1.Checked == false)
                //{
                //    if (CheckBox2.Checked == false)
                //    {

                //        if (CheckBox3.Checked == false)
                //        {
                //            if (CheckBox4.Checked == false)
                //            {
                //                if (CheckBox5.Checked == false)
                //                {
                //                    if (CheckBox6.Checked == false)
                //                    {
                //                        if (CheckBox7.Checked == false)
                //                        {
                //                            return CheckBox1.ClientID + ";Please Select CheckBox !";
                //                        }
                //                    }
                //                }
                //            }
                //        }
                //    }
                //}

                //if (txtContactDtls.Text == string.Empty)
                //{
                //    return txtContactDtls.ClientID + ";Please Enter Snippet !";
                //}
                //else
                //{
                //    if (txtContactDtls.Text[0] == '!' || txtContactDtls.Text[0] == '@' || txtContactDtls.Text[0] == '#' || txtContactDtls.Text[0] == '$' || txtContactDtls.Text[0] == '%' || txtContactDtls.Text[0] == '^' || txtContactDtls.Text[0] == '&' ||
                //     txtContactDtls.Text[0] == '*' || txtContactDtls.Text[0] == '(' || txtContactDtls.Text[0] == ')' || txtContactDtls.Text[0] == '-' || txtContactDtls.Text[0] == '_' || txtContactDtls.Text[0] == '+' || txtContactDtls.Text[0] == '=' ||
                //     txtContactDtls.Text[0] == '{' || txtContactDtls.Text[0] == '}' || txtContactDtls.Text[0] == '[' || txtContactDtls.Text[0] == ']' || txtContactDtls.Text[0] == '|' || txtContactDtls.Text[0] == ';' || txtContactDtls.Text[0] == ':' ||
                //     txtContactDtls.Text[0] == '<' || txtContactDtls.Text[0] == '>' || txtContactDtls.Text[0] == '?' || txtContactDtls.Text[0] == ',' || txtContactDtls.Text[0] == '.' || txtContactDtls.Text[0] == '/' || txtContactDtls.Text[0] == '\\' ||
                //     txtContactDtls.Text[0] == '~' || txtContactDtls.Text[0] == '`' || txtContactDtls.Text[0] == '\'' || txtContactDtls.Text[0] == '\"')
                //    {

                //        return txtContactDtls.ClientID + ";Cannot allow special characters in 1st place of Enter Snippet !";

                //    }
                //    if (chararry.Any(c => txtContactDtls.Text.Contains(c)))
                //    {
                //        return txtContactDtls.ClientID + ";Cannot allow \",%,!,= and single quote characters in Enter Snippet !";


                //    }

                //}

                //if (txtvalidfrom.Text == string.Empty)
                //{
                //    return txtvalidfrom.ClientID + ";Please Enter Valid From !";
                //}
                //if (txtvalidto.Text == string.Empty)
                //{
                //    return txtvalidto.ClientID + ";Please Enter Valid To !";
                //}

                //if (txtContactDtls.Text == string.Empty)
                //{
                //    return txtvalidto.ClientID + ";Please Enter Snippet !";
                //}
                //if (grdVehicle.Rows.Count ==0)
                //{
                //    return txtvalidto.ClientID + ";Please add Price As per Vehicle Category !";
                   
                //}

                //if (CKEditor1.Text == string.Empty)
                //{
                //    return CKEditor1.ClientID + ";Please Enter Description !";
                //}
               
                return "1";
            }
            catch 
            
            {
                txtpackagename.Focus();
                return "Sorry ! You can not Add Package !"; 
            
            }
        }
        public void GetData()
        {
            objLocalSite.Action = "VB";
            objLocalSite.LocalSitePackageId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
            ObjList = new List<LocalSite>();
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                ObjList = proxy.GetPackage(objLocalSite);
            }
            foreach (var item in ObjList)
            {
                hdnId.Value = item.LocalSitePackageId.ToString();
                //ddlRouteName.SelectedValue = item.RouteNameId.ToString();
                txtpackagename.Text = item.PackageName;
                //txtprice.Text = item.Price.ToString();
                CheckBox1.Checked = Convert.ToBoolean(item.Monday);
                CheckBox2.Checked = Convert.ToBoolean(item.Tuesday);
                CheckBox3.Checked = Convert.ToBoolean(item.Wednesday);
                CheckBox4.Checked = Convert.ToBoolean(item.Thursday);
                CheckBox5.Checked = Convert.ToBoolean(item.Friday);
                CheckBox6.Checked = Convert.ToBoolean(item.Saturday);
                CheckBox7.Checked = Convert.ToBoolean(item.Sunday);
                //txtdepartdate.Text = DateTime.Parse(item.Depart.ToString()).ToString("dd-MMM-yyyy");
                txtdptime.Text = item.Dptime;
               // txtarrivaldate.Text =  DateTime.Parse(item.Arrival.ToString()).ToString("dd-MMM-yyyy"); 
                txtartime.Text = item.Artime;
                txtvalidfrom.Text = item.VFromDate.ToString();
                txtvalidto.Text = item.VToDate.ToString();
                CKEditor1.Text = item.Description;
                txtContactDtls.Text = item.vchSnippet;
                rbtnShowInWebsite.SelectedValue = item.ShowinWeb.ToString();
                if (rbtnShowInWebsite.SelectedValue == "0")
                {
                    divBookingAvailable.Visible = true;
                    rbtnBookingAvailable.Visible = true;
                    spanBookingAvailable.Visible = true;
                    rbtnBookingAvailable.SelectedValue = item.BookingAvailable.ToString();
                }
                else
                {
                    divBookingAvailable.Visible = false;
                    rbtnBookingAvailable.Visible = false;
                    spanBookingAvailable.Visible = false;
                }
                //if (item.Iteration.Contains("1"))
                //{
                //    CheckBox1.Checked = true;
                //}
                //if (item.Iteration.Contains("1"))
                //{
                //    CheckBox2.Checked = true;
                //}
                //if (item.Iteration.Contains("1"))
                //{
                //    CheckBox3.Checked = true;
                //}
                //if (item.Iteration.Contains("1"))
                //{
                //    CheckBox4.Checked = true;
                //}
                //if (item.Iteration.Contains("1"))
                //{
                //    CheckBox5.Checked = true;
                //}
                //if (item.Iteration.Contains("1"))
                //{
                //    CheckBox6.Checked = true;
                //}
                //if (item.Iteration.Contains("1"))
                //{
                //    CheckBox7.Checked = true;
                //}
                //if (item.Iteration.Contains("8"))
                //{
                //    chkBox8.Checked = true;
                //}
                //if (item.Iteration.Contains("9"))
                //{
                //    chkBox9.Checked = true;
                //}
                //if (item.BlockSIterationeats.Contains("10"))
                //{
                //    chkBox10.Checked = true;
                //}
                txtfoodprice.Text = item.numFoodPrice.ToString();
                txtFoodDesc.Text = item.vchFoodDesc;
                txtRecreprice.Text = item.numRecreationPrice.ToString();
                txtRecreDesc.Text = item.vchRecreationDesc;
                CKEItinerary.Text = item.vchItinerary;
                txtInclusions.Text = item.vchInclusion;
                txtExclusions.Text = item.vchExclusion;
                txtmob.Text = item.vchMobile;
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                try
                {
                    ClearAll();
                    ClearPrice();
                    SetInitialRow();
                    ButtonText();

                    ClearDesti();
                    SetInitialRowDestina();

                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='VwTvlPckg.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&PkgNm=" + Request.QueryString["PkgNm"] + "'</script>", false);
            }
        }
        protected void btnVehicleAMcncle_Click1(object sender, EventArgs e)
        {
            ddlVehiclCat.SelectedValue = "0";
            txtPrice.Text = string.Empty;
            txtSeatNo.Text = string.Empty;
            txtbusName.Text = string.Empty;
            txtTotSeat.Text = string.Empty;
            if (grdVehicle.Rows.Count > 0)
            {
                btnAddMoreVehicle.Text = "Add More";
            }
            else
            {

                btnAddMoreVehicle.Text = "Add";

            }
        }
        protected void rbtnShowInWebsite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbtnShowInWebsite.SelectedValue == "0")
            {
                divBookingAvailable.Visible = true;
                rbtnBookingAvailable.Visible = true;
                spanBookingAvailable.Visible = true;
            }
            else
            {
                divBookingAvailable.Visible = false;
                rbtnBookingAvailable.Visible = false;
                spanBookingAvailable.Visible = false;
            }
        }

        protected void btnAddmoreSite_Click(object sender, EventArgs e)
        {
            try
            {
                AddSite();

            }
            catch { }
            finally { }
        }
        protected string ValidateSite()
        {
            try
            {
                if (txtloc.Text == "")
                {
                    return txtloc.ClientID + ";Please enter Location !";
                }
                else
                {


                    if (txtloc.Text[0] == '!' || txtloc.Text[0] == '@' || txtloc.Text[0] == '#' || txtloc.Text[0] == '$' || txtloc.Text[0] == '%' || txtloc.Text[0] == '^' || txtloc.Text[0] == '&' ||
                    txtloc.Text[0] == '*' || txtloc.Text[0] == '(' || txtloc.Text[0] == ')' || txtloc.Text[0] == '-' || txtloc.Text[0] == '_' || txtloc.Text[0] == '+' || txtloc.Text[0] == '=' ||
                    txtloc.Text[0] == '{' || txtloc.Text[0] == '}' || txtloc.Text[0] == '[' || txtloc.Text[0] == ']' || txtloc.Text[0] == '|' || txtloc.Text[0] == ';' || txtloc.Text[0] == ':' ||
                    txtloc.Text[0] == '<' || txtloc.Text[0] == '>' || txtloc.Text[0] == '?' || txtloc.Text[0] == ',' || txtloc.Text[0] == '.' || txtloc.Text[0] == '/' || txtloc.Text[0] == '\\' ||
                    txtloc.Text[0] == '~' || txtloc.Text[0] == '`' || txtloc.Text[0] == '\'' || txtloc.Text[0] == '\"')
                    {

                        return txtloc.ClientID + ";Cannot allow special characters in 1st place of Location !";

                    }
                    if (chararry.Any(c => txtloc.Text.Contains(c)))
                    {
                        return txtloc.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Location !";


                    }

                }
                if (txtPlace.Text == string.Empty)
                {
                    return txtPlace.ClientID + ";Please enter Destinations  !";
                }
                //else
                //{
                //    if (txtPlace.Text[0] == '!' || txtPlace.Text[0] == '@' || txtPlace.Text[0] == '#' || txtPlace.Text[0] == '$' || txtPlace.Text[0] == '%' || txtPlace.Text[0] == '^' || txtPlace.Text[0] == '&' ||
                //    txtPlace.Text[0] == '*' || txtPlace.Text[0] == '(' || txtPlace.Text[0] == ')' || txtPlace.Text[0] == '-' || txtPlace.Text[0] == '_' || txtPlace.Text[0] == '+' || txtPlace.Text[0] == '=' ||
                //    txtPlace.Text[0] == '{' || txtPlace.Text[0] == '}' || txtPlace.Text[0] == '[' || txtPlace.Text[0] == ']' || txtPlace.Text[0] == '|' || txtPlace.Text[0] == ';' || txtPlace.Text[0] == ':' ||
                //    txtPlace.Text[0] == '<' || txtPlace.Text[0] == '>' || txtPlace.Text[0] == '?' || txtPlace.Text[0] == ',' || txtPlace.Text[0] == '.' || txtPlace.Text[0] == '/' || txtPlace.Text[0] == '\\' ||
                //    txtPlace.Text[0] == '~' || txtPlace.Text[0] == '`' || txtPlace.Text[0] == '\'' || txtPlace.Text[0] == '\"')
                //    {

                //        return txtPlace.ClientID + ";Cannot allow special characters in 1st place of Place !";

                //    }
                //    if (chararry.Any(c => txtPlace.Text.Contains(c)))
                //    {
                //        return txtPlace.ClientID + ";Cannot allow <,>,\",%,!,=,& and single quote characters in Place !";


                //    }

                //}
                return "1";
            }
            catch { return txtloc.ClientID + ";Sorry ! You can not add Destinations !"; }
        }
        private void ImageCrop(FileUpload fup_photo, string FilePath, string File_Name = null, string File_extenson = null, int max_width = 200, int max_Height = 180)
        {
            string strImageName = "";
            try
            {
                if (!string.IsNullOrEmpty(fup_photo.PostedFile.FileName))
                {

                    strImageName = File_Name;

                    System.Drawing.Image imageToBeResized = System.Drawing.Image.FromStream(fup_photo.PostedFile.InputStream);
                    int imageHeight = imageToBeResized.Height;
                    int imageWidth = imageToBeResized.Width;
                    int maxHeight = max_Height;
                    int maxWidth = max_width;
                    imageHeight = (imageHeight * maxWidth) / imageWidth;
                    imageWidth = maxWidth;

                    if (imageHeight > maxHeight)
                    {
                        imageWidth = (imageWidth * maxHeight) / imageHeight;
                        imageHeight = maxHeight;
                    }

                    var path = FilePath;
                    var directory = new DirectoryInfo(path);

                    if (directory.Exists == false)
                    {
                        directory.Create();
                    }
                    var file = Path.Combine(path, FilePath + "\\" + strImageName);
                    if (File.Exists(file))
                    {
                        File.Delete(file);
                    }

                    Bitmap bitmap = new Bitmap(imageToBeResized, imageWidth, imageHeight);
                    //switch case
                    switch (File_extenson.ToLower())
                    {
                        // If upload file extension is "png"
                        case ".png":
                            bitmap.Save(file, System.Drawing.Imaging.ImageFormat.Png);
                            break;
                        //For default case
                        default:
                            bitmap.Save(file, System.Drawing.Imaging.ImageFormat.Jpeg);
                            break;
                    }

                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
        }
        private void AddSite()
        {
            List<Destination> listDesti = new List<Destination>();
            objDesti = new Destination();
            try
            {
                if ((strRetval = ValidateSite()) == "1")
                {
                    if (ViewState["CurrentListSite"] != null)
                    {
                        listDesti = (List<Destination>)ViewState["CurrentListSite"];
                        objDesti.intDestId = Convert.ToInt32(hdnDesti1.Value);
                        objDesti.intLocalSitePackageId = Convert.ToInt32(hdnId.Value);
                        objDesti.vchLocation = txtloc.Text;
                        objDesti.vchPlace = txtPlace.Text;
                        objDesti.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objDesti.SlNo = listDesti.Count + 1;

                        if (fupDesti.HasFile)
                        {
                            using (CommonBLClient proxy = new CommonBLClient())
                            {
                                MaxID = proxy.GetMaxUploadId("A").ToString();
                            }
                            var FileExtension = System.IO.Path.GetExtension(fupDesti.PostedFile.FileName);

                            string NewFileName = MaxID + Convert.ToString(FileExtension);
                            ViewState["PicSiteName"] = NewFileName;
                            objDesti.varDestiImageNM = NewFileName;
                            objDesti.varDestiImagePath = "~/Files/LocalSite/" + NewFileName;
                            //~/Files/TourPackage/20008.jpg.jpg
                            //image crop and save in folder
                            ImageCrop(fupDesti, Server.MapPath("~/Files/LocalSite/"), ViewState["PicSiteName"].ToString(), System.IO.Path.GetExtension(fupDesti.PostedFile.FileName), Convert.ToInt32(strDimensonVal[0]), Convert.ToInt32(strDimensonVal[1]));

                        }
                        else
                        {
                            objDesti.varDestiImageNM = hdnDestiImg.Value;
                            objDesti.varDestiImagePath = hdnDestiImgPath.Value;
                        }

                        if (btnAddmoreSite.Text == "Add More" || btnAddmoreSite.Text == "Add")
                        {
                            if (listDesti.Any(c => c.vchLocation == txtloc.Text && c.vchPlace == txtPlace.Text))
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtloc.ClientID + "').focus();alert('Duplicate Destinations is not allowed !');$('#" + txtloc.ClientID + "').scrollView();", true);
                                return;
                            }
                            else
                            {
                                listDesti.Add(objDesti);
                                ClearDesti();
                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                listDesti = (List<Destination>)ViewState["CurrentListSite"];

                                //if (listItem.Any(c => c.LocationNm == txtloc.Text && c.Place == txtPlace.Text))
                                //{
                                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtloc.ClientID + "').focus();alert('Duplicate Site seen Detail is not allowed !');$('#" + txtloc.ClientID + "').scrollView();", true);
                                //}
                                //else
                                //{
                                //    listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                //    listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objTourPkg);
                                //    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                //    ClearSite();
                                //    btnAddmoreSite.Text = "Add More";

                                //}




                                if (hdnDesti1.Value == "0")
                                {



                                    if (listDesti.Any(c => c.vchLocation == txtloc.Text && c.vchPlace == txtPlace.Text && c.SlNo != rowIndex))
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtloc.ClientID + "').focus();alert('Duplicate Destinations is not allowed !');$('#" + txtloc.ClientID + "').scrollView();", true);
                                        return;
                                    }



                                    else
                                    {
                                        listDesti.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objDesti.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listDesti.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objDesti);

                                        ClearDesti();
                                        btnAddmoreSite.Text = "Add More";
                                    }


                                }



                                else
                                {



                                    if (listDesti.Any(c => c.vchLocation == txtloc.Text && c.vchPlace == txtPlace.Text && c.intDestId != Convert.ToInt32(hdnDesti1.Value)))
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtloc.ClientID + "').focus();alert('Duplicate Destinations is not allowed !');$('#" + txtloc.ClientID + "').scrollView();", true);
                                        return;
                                    }



                                    else
                                    {
                                        listDesti.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objDesti.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listDesti.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objDesti);
                                        //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                        ClearDesti();
                                        btnAddmoreSite.Text = "Add More";
                                    }



                                }




                            }
                        }
                        ViewState["CurrentListSite"] = listDesti;
                        grdSite.DataSource = listDesti;
                        grdSite.DataBind();
                        rowIndex = -1;
                        if (grdSite.Rows.Count > 0 && btnAddmoreSite.Text != "Update")
                        {
                            //btnSubmit.Enabled = true;
                            btnAddmoreSite.Text = "Add More";
                            grdSite.Focus();
                        }

                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Destinations.", true);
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
            catch { listDesti = null; objDesti = null; }
            finally { listDesti = null; objDesti = null; }
        }
        protected void ClearDesti()
        {
            try
            {
                txtloc.Text = "";
                txtPlace.Text = string.Empty;
                hdnDestiImg.Value = string.Empty;
                hdnDestiImgPath.Value = string.Empty;
            }
            catch { }
            finally { }

        }
        private void SetInitialRowDestina()
        {
            listDesti = new List<Destination>();
            try
            {
                ViewState["CurrentListSite"] = listDesti;
                grdSite.DataSource = listDesti;
                grdSite.DataBind();


                if (grdSite.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddmoreSite.Text = "Add More";
                    grdSite.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddmoreSite.Text = "Add";
                    grdSite.Focus();
                }

            }
            catch { }
            finally { listDesti = null; }
        }
        protected void btnSiteAddMoreCncl_Click(object sender, EventArgs e)
        {
            txtloc.Text = string.Empty;
            txtPlace.Text = string.Empty;
            hdnDestiImg.Value = string.Empty;
            hdnDestiImgPath.Value = string.Empty;
            if (grdSite.Rows.Count > 0)
            {
                btnAddmoreSite.Text = "Add More";
            }
            else
            {

                btnAddmoreSite.Text = "Add";

            }
        }

        protected void grdSite_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                if (ViewState["CurrentListSite"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                    listDesti = (List<Destination>)ViewState["CurrentListSite"];
                    txtloc.Text = grdSite.Rows[e.RowIndex].Cells[1].Text.Trim().ToString();
                    hdnDesti1.Value = ((HiddenField)(grdSite.Rows[e.RowIndex].FindControl("hdnDesti"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdSite.Rows[e.RowIndex].FindControl("hdnDesti"))).Value.ToString();
                    //txtPlace.Text = grdSite.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                    txtPlace.Text = ((Literal)(grdSite.Rows[e.RowIndex].FindControl("litPlace"))).Text.ToString();
                    hdnDestiImg.Value = ((HiddenField)(grdSite.Rows[e.RowIndex].FindControl("hdnDestiImg"))).Value.ToString();
                    hdnDestiImgPath.Value = ((System.Web.UI.WebControls.Image)(grdSite.Rows[e.RowIndex].FindControl("imDestiimg"))).ImageUrl.ToString();
                    btnAddmoreSite.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { listDesti = null; }
            finally { listDesti = null; }
        }
        protected void grdSite_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentListSite"] != null)
            {
                ClearDesti();
                listDesti = new List<Destination>();
                try
                {
                    listDesti = (List<Destination>)ViewState["CurrentListSite"];
                    string completePath = Server.MapPath("~/Files/LocalSite/") + listDesti[e.RowIndex].varDestiImageNM;
                    if (System.IO.File.Exists(completePath))
                    {

                        System.IO.File.Delete(completePath);

                    }
                    listDesti.RemoveAt(e.RowIndex);
                    ViewState["CurrentListSite"] = listDesti;
                    grdSite.DataSource = listDesti;
                    grdSite.DataBind();
                    //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";


                    if (grdSite.Rows.Count > 0)
                    {
                        //btnSubmit.Enabled = true;
                        btnAddmoreSite.Text = "Add More";
                        grdSite.Focus();
                    }
                    else
                    {
                        // btnSubmit.Enabled = false;
                        btnAddmoreSite.Text = "Add";
                        grdSite.Focus();
                    }
                }
                catch { listDesti = null; }
                finally { listDesti = null; }
            }
        }
       
        protected void ddlVehiclCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlVehiclCat.SelectedValue == "38" || ddlVehiclCat.SelectedItem.Text.Contains("Bus"))
            {
                trSeatNo.Visible = true;
                thSeatNo.Visible = true;
                thbus.Visible = true;
                Tdbusname.Visible = true;

            }
            else
            {
                trSeatNo.Visible = false;
                thSeatNo.Visible = false;
                thbus.Visible = false;
                Tdbusname.Visible = false;
                txtSeatNo.Text = string.Empty;
                txtbusName.Text = string.Empty;
            }

        }
        protected void grdSite_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //System.Web.UI.HtmlControls.HtmlContainerControl dvPlace = (System.Web.UI.HtmlControls.HtmlContainerControl)e.Row.FindControl("dvPlace");
                Literal litPlace = (Literal)e.Row.FindControl("litPlace");
                litPlace.Text = HttpUtility.HtmlDecode(litPlace.Text).ToString();
                // dvPlace.InnerHtml = HttpUtility.HtmlDecode(litPlace.Text).ToString();
            }
        }
}

