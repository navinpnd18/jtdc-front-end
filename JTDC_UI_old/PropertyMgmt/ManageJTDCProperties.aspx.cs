#region Page Info
//**********************************************************************************************
// File Name             : ManageJTDCProperties.aspx.cs
// Description           : This page is for manage properties
// Created by            :  Kunja Bihari Sahoo
// Created on            :  18/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                               1                       16-May-2016       Gayatri Prasad Das               Code is modified to display Only Tangible Property Type in Property Type DropDown List and  
//                                                                                                          Check In/Out Policy only for Self Run Property,Lease Property and Affiliated Hotel. Registration No.,
//                                                                                                          Pan No.,Service Tax No. and Labour License No. fields are removed from the page. 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_MANAGE_ADD,USP_JTDC_PROPERTY_MANAGE_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



    public partial class ManageJTDCProperties : System.Web.UI.Page
    {
        ManageProperty objProperty = new ManageProperty();
        List<ManageProperty> lstProperty = new List<ManageProperty>();
        string strRetval = string.Empty;
        string message = string.Empty;
        char[] chararry = { '<', '>', '\'', '\"', '&', '%', '!', '=' };
        char[] ck = { '\'', '\"', '&', '%', '!', '=' };
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
            txtChkInTime.Attributes.Add("readonly", "readonly");
            txtChkOutTime.Attributes.Add("readonly", "readonly");
            if (!Page.IsPostBack)
            {
                //SetInitialRow();
                txtUnitName.Focus();
                //btnSubmit.Focus();
                //Form.DefaultButton = btnSubmit.UniqueID;
                FillPropertyType();
                FillState();
                ddlState.SelectedValue = "34";
                ddlState.Enabled = false;
                FillDistrict();
                divURLSection.Visible = false;
                divURL.Visible = false;
                spanURL.Visible = false;
                txtURL.Visible = false;
                //FillTime();
                if (!string.IsNullOrEmpty(Request.QueryString["PId"]))
                {
                    GetData();
                    ButtonText();
                }
                else
                {
                    divChkPolyc.Visible = false;
                }

            }

        }
        #endregion

        #region Member Function
        protected void FillPropertyType()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {

                objProperty.Action = "PT";
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                ddlPropertyType.DataSource = lstProperty;
                ddlPropertyType.DataValueField = "PropertyTypeID";
                ddlPropertyType.DataTextField = "PropertyTypeName";
                ddlPropertyType.DataBind();
                ddlPropertyType.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
            }
        }
        protected void FillState()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {

                objProperty.Action = "S";
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                ddlState.DataSource = lstProperty;
                ddlState.DataValueField = "StateID";
                ddlState.DataTextField = "State";
                ddlState.DataBind();
                ddlState.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
            }
        }
        protected void FillDistrict()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {

                objProperty.Action = "D";
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                ddlDistrict.DataSource = lstProperty;
                ddlDistrict.DataValueField = "DistrictID";
                ddlDistrict.DataTextField = "District";
                ddlDistrict.DataBind();
                ddlDistrict.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
            }
        }

        protected void FillLocation()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {

                objProperty.Action = "L";
                objProperty.LocationID = Convert.ToInt32(ddlDistrict.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                ddlLocation.DataSource = lstProperty;
                ddlLocation.DataValueField = "LocationID";
                ddlLocation.DataTextField = "LocationName";
                ddlLocation.DataBind();
                ddlLocation.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
            }
        }

        
        private void AddProperties()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            objProperty = new ManageProperty();
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                        objProperty.Action = "A";
                        objProperty.PropertyID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["PId"]));
                        objProperty.UnitName = txtUnitName.Text;
                        objProperty.PropertyTypeID = Convert.ToInt32(ddlPropertyType.SelectedValue);
                        objProperty.PropertyTypeName = ddlPropertyType.SelectedItem.Text;
                        objProperty.ContactPerson = txtContactPerson.Text;
                        objProperty.MobileNo = txtMobileNo.Text;
                        objProperty.LandlineSTDCode = txtLandlineSTDCode.Text;
                        objProperty.LandLineNo = txtContactNo.Text;
                        objProperty.FAXSTDCode = txtFaxSTDCode.Text;
                        objProperty.FAXNo = txtFaxNo.Text;
                        objProperty.EmailID = txtEmailId.Text;
                        objProperty.Address = txtAddress.Text;
                        objProperty.StateID = Convert.ToInt32(ddlState.SelectedValue);
                        objProperty.State = ddlState.SelectedItem.Text;
                        objProperty.DistrictID = Convert.ToInt32(ddlDistrict.SelectedValue);
                        objProperty.District = ddlDistrict.SelectedItem.Text;
                        objProperty.LocationID = Convert.ToInt32(ddlLocation.SelectedValue);
                        objProperty.LocationName = ddlLocation.SelectedItem.Text;
                        objProperty.PIN = txtPIN.Text;
                        objProperty.RegistrationNo = "";//txtResistrationNo.Text;
                        objProperty.PANNo = "";//txtPanNo.Text;
                        objProperty.ServiceTAXNo = "";//txtServiceTaxNo.Text;
                        objProperty.LabourLicenseNo = "";//txtLabourLicenseNo.Text;
                        objProperty.Snippet = txtSnippet.Text;
                        objProperty.PropertyDetails = CKEditor1.Text.Trim();
                        objProperty.Latitude = txtLatitude.Text;
                        objProperty.Longitude = txtLongitude.Text;
                        //objProperty.CheckInType = Convert.ToInt32(rbtnType.SelectedValue);
                        //objProperty.CheckInTime = Convert.ToInt32(ddlTime.SelectedValue);
                        //If the Property Type is either Self Run Property or Lease Property or Affiliated Hotel
                        if (ddlPropertyType.SelectedValue == "1" || ddlPropertyType.SelectedValue == "2" || ddlPropertyType.SelectedValue == "9")
                        {
                            objProperty.CheckedInTime = txtChkInTime.Text.Trim();
                            objProperty.CheckedOutTime = txtChkOutTime.Text.Trim();
                        }
                        else
                        {
                            objProperty.CheckedInTime = "";
                            objProperty.CheckedOutTime = "";
                        }
                        
                        //objProperty.XML = CommonHelper.SerializeToXMLString(ViewState["CurrentList"]);
                        objProperty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objProperty.ShowinWeb = Convert.ToInt32(rbtnShowInWebsite.SelectedValue);
                        objProperty.Abbreviation = txtAbbreviation.Text;
                        if (rbtnShowInWebsite.SelectedValue == "0")
                        {
                            objProperty.BookingAvailable = Convert.ToInt32(rbtnBookingAvailable.SelectedValue);
                        }
                        else
                        {
                            objProperty.BookingAvailable = 1;
                        }
                        objProperty.BookingURL = Convert.ToInt32(rbtnBookingURL.SelectedValue);
                        if (rbtnBookingURL.SelectedValue == "1")
                        {
                            objProperty.URL = txtURL.Text;
                        }
                        else
                        {
                            objProperty.URL = "";
                        }
                        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                        {
                            RetValue = proxy.AddPropertyDetails(objProperty);
                        }
                        string[] rtnVal = new string[2];
                        rtnVal = RetValue.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                        if (hdnId.Value == "0")
                        {

                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ManageJTDCProperties.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewJTDCProperties.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        }
                    
                }
                else
                {
                    strRetval = ValidateAll();
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }

            catch (FaultException ex)
            {
                objProperty = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
          //  catch { objProperty = null; strRetval = null; }
            finally { objProperty = null; }
        }

        protected string ValidateAll()
        {

            try
            {
                //strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtUnitName, "Unit Name ", 100);
                //if (strRetval != "PASS")
                //{
                //    return strRetval;
                //}
                strRetval = CommonHelper.Validatedropdown(ddlPropertyType, "Property Type ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtContactPerson, "Contact Person ", 100);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateMobile(txtMobileNo, "Mobile No ","YES");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtEmailId, "Email Id ", 100);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "Address ", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlState, "State ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlDistrict, "District ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlLocation, "Location ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtPIN, "PIN ", 6);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtSnippet, "Snippet ", 200);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
               
                
                if (txtLatitude.Text == string.Empty )
                {
                    txtLatitude.Focus();
                    return "Latitude/Longitude can not be left blank";
                }
                if (CommonHelper.ValidateTextbox_First_Char(txtLatitude, "Latitude/Longitude") != "PASS")
                {
                    txtLatitude.Focus();
                    return CommonHelper.ValidateTextbox_First_Char(txtLatitude, "Latitude/Longitude");
                }

                if (txtLongitude.Text == string.Empty)
                {
                    txtLongitude.Focus();
                    return "Latitude/Longitude can not be left blank";
                }
                if (CommonHelper.ValidateTextbox_First_Char(txtLongitude, "Latitude/Longitude") != "PASS")
                {
                    txtLongitude.Focus();
                    return CommonHelper.ValidateTextbox_First_Char(txtLongitude, "Latitude/Longitude");
                }

                TextBox1.Text = Server.HtmlDecode(CKEditor1.Text);
                if (CommonHelper.ValidateCKEditor(TextBox1, "Property Information Details ") != "PASS")
                {
                    CKEditor1.Focus();
                    return CommonHelper.ValidateCKEditor(TextBox1, "Property Information Details ");
                }
                
                return "1";
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            
        }

        public void GetData()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {
                objProperty.Action = "E";
                objProperty.PropertyID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["PId"]));
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                if (lstProperty.Count > 0)
                {
                    foreach (var item in lstProperty)
                    {
                        hdnId.Value = item.PropertyID.ToString();
                        txtUnitName.Text = item.UnitName;
                        ddlPropertyType.SelectedValue = item.PropertyTypeID.ToString();
                        txtContactPerson.Text = item.ContactPerson;
                        txtMobileNo.Text = item.MobileNo;
                        txtLandlineSTDCode.Text = item.LandlineSTDCode;
                        txtContactNo.Text = item.LandLineNo;
                        txtFaxSTDCode.Text = item.FAXSTDCode;
                        txtFaxNo.Text = item.FAXNo;
                        txtEmailId.Text = item.EmailID;
                        txtAddress.Text = item.Address;
                        ddlState.SelectedValue = item.StateID.ToString();
                        ddlDistrict.SelectedValue = item.DistrictID.ToString();
                        FillLocation();
                        ddlLocation.SelectedValue = item.LocationID.ToString();
                        txtPIN.Text = item.PIN.ToString();
                        //txtResistrationNo.Text = item.RegistrationNo;
                        //txtPanNo.Text = item.PANNo;
                        //txtServiceTaxNo.Text = item.ServiceTAXNo;
                        //txtLabourLicenseNo.Text = item.LabourLicenseNo;
                        txtSnippet.Text = item.Snippet;
                        txtLatitude.Text = item.Latitude;
                        txtLongitude.Text = item.Longitude;
                        rbtnShowInWebsite.SelectedValue = item.ShowinWeb.ToString();
                        txtAbbreviation.Text = item.Abbreviation.ToString();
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
                        //FillTime();
                        //ddlTime.SelectedValue = item.CheckInTime.ToString();
                        if (Convert.ToInt32(ddlPropertyType.SelectedValue) == 1 || Convert.ToInt32(ddlPropertyType.SelectedValue) == 2 || Convert.ToInt32(ddlPropertyType.SelectedValue) == 9)
                        {
                            divChkPolyc.Visible = true;
                        }
                        else
                        {
                            divChkPolyc.Visible = false;
                        }
                        txtChkInTime.Text = item.CheckedInTime;
                        txtChkOutTime.Text = item.CheckedOutTime;
                        CKEditor1.Text = item.PropertyDetails;
                        if (rbtnBookingAvailable.SelectedValue == "0" && (ddlPropertyType.SelectedValue == "2" || ddlPropertyType.SelectedValue == "18"))
                        {
                            divURLSection.Visible = true;
                        }
                        else
                        {
                            divURLSection.Visible = false;
                        }
                        rbtnBookingURL.SelectedValue = item.BookingURL.ToString();
                        if (rbtnBookingURL.SelectedValue == "1")
                        {
                            divURL.Visible = true;
                            spanURL.Visible = true;
                            txtURL.Visible = true;
                            txtURL.Text = item.URL;
                        }
                        else
                        {
                            divURL.Visible = false;
                            spanURL.Visible = false;
                            txtURL.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objProperty = null;
                lstProperty = null;
            }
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
        #endregion

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddProperties();
        }

        protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDistrict.SelectedValue != "0")
            {
                FillLocation();
            }
            else
            {
                ddlLocation.Items.Clear();
                ddlLocation.Items.Insert(0, new ListItem("--Select--", "0"));
            }
        }

      
        #region "Property Type DopDown List Selected Index Changed Event"
        protected void ddlPropertyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(ddlPropertyType.SelectedValue) == 1 || Convert.ToInt32(ddlPropertyType.SelectedValue) == 2 || Convert.ToInt32(ddlPropertyType.SelectedValue) == 9)
                {
                    divChkPolyc.Visible = true;
                }
                else
                {
                    divChkPolyc.Visible = false;
                }

                if ((ddlPropertyType.SelectedValue == "2" || ddlPropertyType.SelectedValue == "18") && rbtnBookingAvailable.SelectedValue == "0")
                {
                    divURLSection.Visible = true;
                }
                else
                {
                    divURLSection.Visible = false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["PId"]))
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ViewJTDCProperties.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ManageJTDCProperties.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
        protected void rbtnShowInWebsite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbtnShowInWebsite.SelectedValue == "0")
            {
                divBookingAvailable.Visible = true;
                rbtnBookingAvailable.Visible=true;
                spanBookingAvailable.Visible = true;
            }
            else
            {
                divBookingAvailable.Visible = false;
                rbtnBookingAvailable.Visible = false;
                spanBookingAvailable.Visible = false;
            }
        }
        protected void rbtnBookingURL_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbtnBookingURL.SelectedValue == "1")
            {
                divURL.Visible = true;
                spanURL.Visible = true;
                txtURL.Visible = true;
            }
            else
            {
                divURL.Visible = false;
                spanURL.Visible = false;
                txtURL.Visible = false;
            }
        }
        protected void rbtnBookingAvailable_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbtnBookingAvailable.SelectedValue == "0" && (ddlPropertyType.SelectedValue == "2" || ddlPropertyType.SelectedValue == "18"))
            {
                divURLSection.Visible = true;
               
            }
            else
            {
                divURLSection.Visible = false;
            }
        }
}
