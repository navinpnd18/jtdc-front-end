#region Page Info
//**********************************************************************************************
// File Name             : VhcleCmpRegistsn.aspx.cs
// Description           : This page add Trasporter Registration
// Created by            :  Swasti Shashwati Jena
// Created on            :  21/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_TransporterRegd
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.IO;



    public partial class VehicleCompanyRegistration : System.Web.UI.Page
    {
        TransporterRegd objTransporterRegd = new TransporterRegd();
        List<TransporterRegd> ObjList = new List<TransporterRegd>();
        string message = string.Empty;
        string strRetval = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = txtTransporter.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
                FillState();
                FillBank();
                txtFrom.Attributes.Add("readonly", "");
                txtTo.Attributes.Add("readonly", "");
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                    ButtonText();
                }
            }
        }
        #endregion
        #region Member Function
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
            txtTransporter.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtContactPerson.Text = string.Empty;
            txtMobileNo.Text = string.Empty;
            txtLandlineSTDCode.Text = string.Empty;
            txtContactNo.Text = string.Empty;
            txtFaxSTDCode.Text = string.Empty;
            txtFaxNo.Text = string.Empty;
            txtEmailId.Text = string.Empty;
            txtAgrmntNo.Text = string.Empty;
            txtFrom.Text = string.Empty;
            txtTo.Text = string.Empty;
            ddlState.SelectedValue = "0";
            ddlCity.SelectedValue = "0";
            txtPIN.Text = string.Empty;
            txtDescp.Text = string.Empty;
            txtAccountNo.Text = string.Empty;
            ddlBankName.SelectedValue = "0";
            txtBranch.Text = string.Empty;
            txtIFSCCode.Text = string.Empty;
        }
        protected void FillState()
        {

            try
            {

                objTransporterRegd.Action = "FS";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetStateCity(objTransporterRegd);
                }
                ddlState.DataSource = ObjList;
                ddlState.DataValueField = "State";
                ddlState.DataTextField = "StateNm";
                ddlState.DataBind();
                ddlState.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected void FillCity()
        {

            try
            {

                objTransporterRegd.Action = "CC";
                objTransporterRegd.State = Convert.ToInt32(ddlState.SelectedValue);
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetStateCity(objTransporterRegd);
                }
                ddlCity.DataSource = ObjList;
                ddlCity.DataValueField = "City";
                ddlCity.DataTextField = "CityNm";
                ddlCity.DataBind();
                ddlCity.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected void FillBank()
        {

            try
            {

                objTransporterRegd.Action = "FB";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetStateCity(objTransporterRegd);
                }
                ddlBankName.DataSource = ObjList;
                ddlBankName.DataValueField = "BankNm";
                ddlBankName.DataTextField = "BankName";
                ddlBankName.DataBind();
                ddlBankName.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected string ValidateAll()
        {
            try
            {
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtTransporter, "Transport Name ", 100);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "Address ", 200);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtContactPerson, "Contact Person ", 100);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateMobile(txtMobileNo, "Mobile ", "YES");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtLandlineSTDCode, "Landline Number ");
                if (strRetval != "PASS")
                {
                    txtLandlineSTDCode.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtContactNo, "Landline Number ");
                if (strRetval != "PASS")
                {
                    txtContactNo.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtFaxSTDCode, "Fax ");
                if (strRetval != "PASS")
                {
                    txtFaxSTDCode.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtFaxNo, "Fax ");
                if (strRetval != "PASS")
                {
                    txtFaxNo.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtEmailId, "Email Id ", 50);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateEmailTextBox(txtEmailId, "Email Id ", 50);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAgrmntNo, "Aggrement No ", 20);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                if (txtFrom.Text == string.Empty)
                {
                    txtFrom.Focus();
                    return strRetval = "Please choose Contract From !";
                }
                if (txtTo.Text == string.Empty)
                {
                    txtTo.Focus();
                    return strRetval = "Please choose Contract To !";
                }
                if (Convert.ToDateTime(txtFrom.Text) > Convert.ToDateTime(txtTo.Text))
                {
                    txtTo.Focus();
                    return strRetval = "Contract To cannot before Contract From ";
                }
                strRetval = CommonHelper.Validatedropdown(ddlState, "State ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlCity, "City ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtPIN, "PIN ", 6);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_NonMandatory_AlphaNumeric(txtDescp, "Description ", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                if (txtAccountNo.Text == string.Empty)
                {
                    txtAccountNo.Focus();
                    return strRetval = "Account No. canot be left blank";
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtAccountNo, "Account No. ");
                if (strRetval != "PASS")
                {
                    txtAccountNo.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlBankName, "Bank Name ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtBranch, "Branch Name ", 64);
                if (strRetval != "PASS")
                {

                    return strRetval;

                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtIFSCCode, "IFSC Code ", 15);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                else
                {
                    strRetval = CommonHelper.ValidateTextbox_First_Char(txtIFSCCode, "IFSC Code ");
                    if (strRetval != "PASS")
                    {
                        txtIFSCCode.Focus();
                        return strRetval;
                    }

                }

                
                return "1";
            }
            catch { return txtTransporter.ClientID + ";Sorry ! You can not add Transporter details !"; }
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
                        objTransporterRegd.TransporterId = 0;
                    }
                    else
                    {
                        objTransporterRegd.TransporterId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                    }
                    objTransporterRegd.Action = "A";
                    objTransporterRegd.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objTransporterRegd.TransporterName = txtTransporter.Text;
                    objTransporterRegd.Address = txtAddress.Text;
                    objTransporterRegd.ContactPerson = txtContactPerson.Text;
                    objTransporterRegd.Mobile = txtMobileNo.Text.Trim();
                    objTransporterRegd.STDPhone = txtLandlineSTDCode.Text;
                    objTransporterRegd.Phone = txtContactNo.Text;
                    objTransporterRegd.STDF = txtFaxSTDCode.Text;
                    objTransporterRegd.Fax = txtFaxNo.Text;
                    objTransporterRegd.EmailId = txtEmailId.Text;
                    objTransporterRegd.AggrementNo = txtAgrmntNo.Text;
                    objTransporterRegd.ContractFrom = txtFrom.Text;
                    objTransporterRegd.ContractTo = txtTo.Text;
                    objTransporterRegd.State = Convert.ToInt32(ddlState.SelectedValue);
                    objTransporterRegd.City = Convert.ToInt32(ddlCity.SelectedValue);
                    objTransporterRegd.Pin = Convert.ToInt32(txtPIN.Text);
                    objTransporterRegd.Description = txtDescp.Text;
                    if (radioGPF.Checked == true)
                    {
                        objTransporterRegd.OperationStatus = 1;
                    }
                    else
                    {
                        objTransporterRegd.OperationStatus = 0;
                    }

                    objTransporterRegd.AccountNo = txtAccountNo.Text;
                    objTransporterRegd.BankNm = Convert.ToInt32(ddlBankName.SelectedValue);
                    objTransporterRegd.BranchNm = txtBranch.Text;
                    objTransporterRegd.IFSC = txtIFSCCode.Text;
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval = proxy.AddTransportRegd(objTransporterRegd);
                    }
                    string[] rtnVal = new string[4];
                    rtnVal = strRetval.Split('/');

                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                    if (rtnVal[0] == "265")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                        txtFaxNo.Focus();
                        //return;

                    }
                    else if (rtnVal[0] == "267")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                        txtEmailId.Focus();
                        //return;

                    }
                    else if (rtnVal[0] == "264")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                        txtAgrmntNo.Focus();
                        //return;

                    }
                    else if (rtnVal[0] == "268")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                        txtAccountNo.Focus();
                        //return;

                    }
                    else if (rtnVal[0] == "266")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                        txtIFSCCode.Focus();
                        //return;

                    }


                    else
                    {

                        ClearAll();
                        if (hdnId.Value == "0")
                        {
                            string message2 = "!Your Registration No is" + " " + rtnVal[1] + "!Keep this no for future reference";
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + message2 + "');window.location='VhcleCmpRegistsn.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVehicleCompRegistrn.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "';", true);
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
                objTransporterRegd = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch { objTransporterRegd = null; strRetval = null; }
            finally { objTransporterRegd = null; }
        }
        public void GetData()
        {
            objTransporterRegd.Action = "E";
            objTransporterRegd.TransporterId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
            objTransporterRegd.PageNo = 0;
            objTransporterRegd.PageSize = 0;
            List<TransporterRegd> list = new List<TransporterRegd>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetAllTransporter(objTransporterRegd);
            }

            foreach (var item in list)
            {
                hdnId.Value = item.TransporterId.ToString();
                txtTransporter.Text = item.TransporterName;
                txtAddress.Text = item.Address;
                txtContactPerson.Text = item.ContactPerson;
                txtMobileNo.Text = item.Mobile;
                txtLandlineSTDCode.Text = item.STDPhone;
                txtContactNo.Text = item.Phone;
                txtFaxSTDCode.Text = item.STDF;
                txtFaxNo.Text = item.Fax;
                txtEmailId.Text = item.EmailId;
                txtAgrmntNo.Text = item.AggrementNo;
                txtFrom.Text = item.ContractFrom;
                txtTo.Text = item.ContractTo;
                ddlState.SelectedValue = item.State.ToString();
                FillCity();
                ddlCity.SelectedValue = item.City.ToString();
                txtPIN.Text = item.Pin.ToString();
                txtDescp.Text = item.Description;
                if (item.OperationStatus == 1)
                {
                    radioGPF.Checked = true;
                }
                else     
                {
                    radioCPS.Checked = true;
                }
                txtAccountNo.Text = item.AccountNo;
                ddlBankName.SelectedValue = item.BankNm.ToString();
                txtBranch.Text = item.BranchNm;
                txtIFSCCode.Text = item.IFSC;
            }
        }
        #endregion
        #region Selected Index Changed
        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlState.SelectedValue != "0")
            {
                FillCity();
            }
            else
            {
                ddlCity.Items.Clear();
                ddlCity.Items.Insert(0, new ListItem("--Select--", "0"));
            }
        }
        #endregion
       
        #region Button click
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
                    ButtonText();
                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewVehicleCompRegistrn.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "'</script>", false);
            }
        }
        #endregion
    }
