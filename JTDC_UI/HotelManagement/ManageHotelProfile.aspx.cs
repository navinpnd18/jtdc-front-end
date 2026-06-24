#region Page Info
//**********************************************************************************************
// File Name             : ManageHotelProfile.aspx.cs
// Description           : This page is for manage properties
// Created by            :  Kunja Bihari Sahoo
// Created on            :  22/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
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


    public partial class ManageHotelProfile : System.Web.UI.Page
    {
        ManageProperty objProperty = new ManageProperty();
        List<ManageProperty> lstProperty = new List<ManageProperty>();
        string strRetval = string.Empty;
        string message = string.Empty;

        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
            txtChkInTime.Attributes.Add("readonly", "readonly");
            txtChkOutTime.Attributes.Add("readonly", "readonly");
            if (!Page.IsPostBack)
            {
                ddlUnitName.Focus();
                Form.DefaultButton = btnUpdate.UniqueID;
                FillUnit();
                FillPropertyType();
                FillState();
                FillDistrict();
                //FillTime();
            }
        }
        #endregion

        #region Member Function
        protected void FillUnit()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {
                objProperty.Action = "GU";
                objProperty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                ddlUnitName.DataSource = lstProperty;
                ddlUnitName.DataValueField = "PropertyID";
                ddlUnitName.DataTextField = "UnitName";
                ddlUnitName.DataBind();
                ddlUnitName.Items.Insert(0, new ListItem("--Select--", "0"));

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
        //protected void FillTime()
        //{
        //    ddlTime.Items.Clear();
        //    if (rbtnType.SelectedValue == "1")
        //    {
        //        ddlTime.Items.Insert(0, new ListItem("--Select--", "0"));
        //        ddlTime.Items.Insert(1, new ListItem("12", "12"));
        //        ddlTime.Items.Insert(2, new ListItem("24", "24"));
        //    }
        //    else
        //    {
        //        ddlTime.Items.Insert(0, new ListItem("--Select--", "0"));
        //        ddlTime.Items.Insert(1, new ListItem("01", "1"));
        //        ddlTime.Items.Insert(2, new ListItem("02", "2"));
        //        ddlTime.Items.Insert(3, new ListItem("03", "3"));
        //        ddlTime.Items.Insert(4, new ListItem("04", "4"));
        //        ddlTime.Items.Insert(5, new ListItem("05", "5"));
        //        ddlTime.Items.Insert(6, new ListItem("06", "6"));
        //        ddlTime.Items.Insert(7, new ListItem("07", "7"));
        //        ddlTime.Items.Insert(8, new ListItem("08", "8"));
        //        ddlTime.Items.Insert(9, new ListItem("09", "9"));
        //        ddlTime.Items.Insert(10, new ListItem("10", "10"));
        //        ddlTime.Items.Insert(11, new ListItem("11", "11"));
        //        ddlTime.Items.Insert(12, new ListItem("12", "12"));
        //        ddlTime.Items.Insert(13, new ListItem("13", "13"));
        //        ddlTime.Items.Insert(14, new ListItem("14", "14"));
        //        ddlTime.Items.Insert(15, new ListItem("15", "15"));
        //        ddlTime.Items.Insert(16, new ListItem("16", "16"));
        //        ddlTime.Items.Insert(17, new ListItem("17", "17"));
        //        ddlTime.Items.Insert(18, new ListItem("18", "18"));
        //        ddlTime.Items.Insert(19, new ListItem("19", "19"));
        //        ddlTime.Items.Insert(20, new ListItem("20", "20"));
        //        ddlTime.Items.Insert(21, new ListItem("21", "21"));
        //        ddlTime.Items.Insert(22, new ListItem("22", "22"));
        //        ddlTime.Items.Insert(23, new ListItem("23", "23"));
        //        ddlTime.Items.Insert(24, new ListItem("24", "24"));
        //    }
        //}
        private void AddProperties()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            objProperty = new ManageProperty();
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    objProperty.Action = "U";
                    objProperty.PropertyID = Convert.ToInt32(ddlUnitName.SelectedValue);
                    objProperty.UnitName = ddlUnitName.SelectedItem.Text;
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
                    //objProperty.RegistrationNo = txtResistrationNo.Text;
                    //objProperty.PANNo = txtPanNo.Text;
                    //objProperty.ServiceTAXNo = txtServiceTaxNo.Text;
                    //objProperty.LabourLicenseNo = txtLabourLicenseNo.Text;
                    objProperty.Snippet = txtSnippet.Text;
                    objProperty.PropertyDetails = CKEditor1.Text.Trim();
                    objProperty.Latitude = txtLatitude.Text;
                    objProperty.Longitude = txtLongitude.Text;
                    objProperty.CheckedInTime = txtChkInTime.Text;
                    objProperty.CheckedOutTime = txtChkOutTime.Text;
                    objProperty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        RetValue = proxy.ManageUpdateHotelProfile(objProperty);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    if (rtnVal[0] == "2")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ManageHotelProfile.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                    }
                }
                else
                {
                    strRetval = ValidateAll();
                    ScriptManager.RegisterStartupScript(btnUpdate, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
           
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

                strRetval = CommonHelper.Validatedropdown(ddlUnitName, "Unit Name ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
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
                strRetval = CommonHelper.ValidateMobile(txtMobileNo, "Mobile No ", "YES");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }

                if (txtLandlineSTDCode.Text != string.Empty)
                {

                    strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtLandlineSTDCode, "Landline Number ", 5);
                    if (strRetval != "PASS")
                    {
                        return strRetval;
                    }
                    strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtContactNo, "Landline Number ", 7);
                    if (strRetval != "PASS")
                    {
                        return strRetval;
                    }
                }

                if (txtFaxSTDCode.Text != string.Empty)
                {

                    strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtFaxSTDCode, "Fax ", 5);
                    if (strRetval != "PASS")
                    {
                        return strRetval;
                    }
                    strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtFaxNo, "Fax ", 7);
                    if (strRetval != "PASS")
                    {
                        return strRetval;
                    }

                }

                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtEmailId, "Email Id ", 200);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateEmailTextBox(txtEmailId, "Email Id ", 200);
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
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtPIN, "PIN ", 10);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
               
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtSnippet, "Snippet ", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }


                if (txtLatitude.Text == string.Empty)
                {
                    txtLatitude.Focus();
                    return "Latitude can not be left blank";
                }
                if (CommonHelper.ValidateTextbox_First_Char(txtLatitude, "Latitude") != "PASS")
                {
                    txtLatitude.Focus();
                    return CommonHelper.ValidateTextbox_First_Char(txtLatitude, "Latitude");
                }

                if (txtLongitude.Text == string.Empty)
                {
                    txtLongitude.Focus();
                    return "Longitude can not be left blank";
                }
                if (CommonHelper.ValidateTextbox_First_Char(txtLongitude, "Longitude") != "PASS")
                {
                    txtLongitude.Focus();
                    return CommonHelper.ValidateTextbox_First_Char(txtLongitude, "Longitude");
                }
                TextBox1.Text = Server.HtmlDecode(CKEditor1.Text);
                if (CommonHelper.ValidateCKEditor(TextBox1, "Property Information Details ") != "PASS")
                {
                    CKEditor1.Focus();
                    return CommonHelper.ValidateCKEditor(TextBox1, "Property Information Details ");
                }

                return "1";
            }
            catch { return ddlUnitName.ClientID + ";Sorry ! You can not update Property details !"; }
        }
        public void GetData()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {
                objProperty.Action = "E";
                objProperty.PropertyID = Convert.ToInt32(ddlUnitName.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.ViewPropertyManage(objProperty);
                }
                if (lstProperty.Count > 0)
                {
                    foreach (var item in lstProperty)
                    {
                        hdnId.Value = item.PropertyID.ToString();
                        //txtUnitName.Text = item.UnitName;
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
                        ddlState.Enabled = false;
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
                        //rbtnType.SelectedValue = item.CheckInType.ToString();
                        //FillTime();
                        //ddlTime.SelectedValue = item.CheckInTime.ToString();
                        ddlPropertyType_SelectedIndexChanged(ddlPropertyType, null);
                        txtChkInTime.Text = item.CheckedInTime;
                        txtChkOutTime.Text = item.CheckedOutTime;
                        CKEditor1.Text = item.PropertyDetails;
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
        
        #endregion

        protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillLocation();
        }

        protected void rbtnType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //FillTime();
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            AddProperties();
        }

        protected void ddlUnitName_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetData();
        }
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

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?')) window.location='ManageHotelProfile.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
}
