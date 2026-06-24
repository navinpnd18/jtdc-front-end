#region Page Info
//**********************************************************************************************
// File Name             : bookTransport.aspx.cs
// Description           : This page Book Transport
// Created by            :  Swasti Shashwati Jena
// Created on            :  10/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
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
using System.Globalization;
using esms_client;
using System.Configuration;
using MailEngine;


    public partial class bookTransport : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        TransporterRegd objTransporterRegd = new TransporterRegd();
        List<TransporterRegd> ObjList = new List<TransporterRegd>();
        string message = string.Empty;
        string message2 = string.Empty;
        string strRetval = string.Empty;
        string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
        string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
        string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
               this.Form.DefaultFocus = ddlTransporter.ClientID;
                this.Form.DefaultButton = btnBook.UniqueID;
                FillTransporter();
                GetEntityId();
                ddlTransporter.SelectedValue = hdnEntity.Value;
                txtPickUpDate.Attributes.Add("readonly", "");
                txtPickUpTime.Attributes.Add("readonly", "");
                DateTime now = DateTime.Now;
                var startDate = new DateTime(now.Year, now.Month,now.Day);
                txtPickUpDate.Text = startDate.ToString("dd-MMM-yyyy");
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    //GetData();
                    //ButtonText();
                }
                if (!string.IsNullOrEmpty(Request.QueryString["CategoryNm"]))
                {
                    lblCatNm.Text =Server.UrlDecode( Request.QueryString["CategoryNm"]);
                }

                if (!string.IsNullOrEmpty(Request.QueryString["VehicleType"]))
                {
                    lblVehicleType.Text =Server.UrlDecode( Request.QueryString["VehicleType"]);
                }
                if (!string.IsNullOrEmpty(Request.QueryString["OutStnConfig"]))
                {
                    hdnOutStnConfig.Value =Server.UrlDecode( Request.QueryString["OutStnConfig"]);
                }

            }
        }
        #endregion
        #region Member Function
        public void GetEntityId()
        {
            objTransporterRegd.Action = "UE";
            objTransporterRegd.User = Convert.ToInt32(Session["UserId"].ToString());
            //objTransporterRegd.User = 3;
            List<TransporterRegd> list = new List<TransporterRegd>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetAllTransporter(objTransporterRegd);

            }
            foreach (var item in list)
            {
                hdnEntity.Value = item.EntityId.ToString();

            }
        }
        protected void FillTransporter()
        {

            try
            {

                objTransporterRegd.Action = "VT";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetStateCity(objTransporterRegd);
                }
                ddlTransporter.DataSource = ObjList;
                ddlTransporter.DataValueField = "TransporterId";
                ddlTransporter.DataTextField = "TransporterName";
                ddlTransporter.DataBind();
                ddlTransporter.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private void ClearAll()
        {
            txtPickUpDate.Text = string.Empty;
            txtPickUpTime.Text = string.Empty;
            txtPickUpFrom.Text = string.Empty;
            txtPickUpTo.Text = string.Empty;
            txtKM.Text = string.Empty;
            ddlHRS.SelectedValue = "0";
            txtVisitorNm.Text = string.Empty;
            txtMobile.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtRemarks.Text = string.Empty;
        }
        protected string ValidateAll()
        {
            try
            {
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtPickUpDate, "Pickup Date ");
                if (strRetval != "PASS")
                {
                    txtPickUpDate.Focus();
                    return strRetval;
                }
                DateTime dDate;
               
                if (DateTime.TryParse(txtPickUpDate.Text, out dDate))
                {
                    txtPickUpDate.Text = String.Format("{0:dd-MMM-yyyy}", dDate);
                }
                else
                {
                    txtPickUpDate.Focus();
                    return strRetval="Please Select Valid Pickup Date";
                   
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtPickUpTime, "Pickup Time ");
                if (strRetval != "PASS")
                {
                    txtPickUpDate.Focus();
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtPickUpFrom, "Pickup From ",64);
                if (strRetval != "PASS")
                {
                   
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtPickUpTo, "Pickup To ", 64);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtKM, "KM ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlHRS, "Duration ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtVisitorNm, "Visitor Name ",50);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateMobile(txtMobile, "Mobile No. ","YES");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "Address ", 100);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtRemarks, "Remarks ", 100);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
               
                return "1";
            }
            catch { return txtPickUpDate.ClientID + ";Sorry ! You can not add Booking details !"; }
        }
        private void AddVehicleDtails()
        {
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (radioCPS.Checked)
                    {
                        if (hdnOutStnConfig.Value == "0")
                        {

                            string alertmsg = "Configure out station tariff for vehicle category " + lblCatNm.Text + " - " + lblVehicleType.Text;
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + alertmsg + "' );", true); 
                            return;
                        }
                    }

                    if (Convert.ToDateTime(txtPickUpDate.Text).Date == DateTime.Now.Date)
                    {
                        if (DateTime.Parse(DateTime.Now.AddHours(4.00).ToString("t")) >= DateTime.Parse((txtPickUpTime.Text)))
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('PickUp time should be 4 hr greater from current time');", true);
                            txtPickUpTime.Focus();
                            return;
                        }


                    }

                   

                    objMangeVehicle.Action = "A";
                    objMangeVehicle.BookingId = 0;
                    objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objMangeVehicle.TransporterId =Convert.ToInt32(ddlTransporter.SelectedValue);
                    objMangeVehicle.CategoryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                    objMangeVehicle.SubCategoryId = Convert.ToInt32( Server.UrlDecode( Request.QueryString["SId"]));
                    objMangeVehicle.VehicleDtlId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["VId"]));
                    objMangeVehicle.City = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CIId"]));
                    if (radioGPF.Checked == true)
                    {
                        objMangeVehicle.VehicleTariffType = 1;
                    }
                    else
                    {
                        objMangeVehicle.VehicleTariffType = 0;
                    }
                    objMangeVehicle.PickUpDate = txtPickUpDate.Text;
                    objMangeVehicle.PickUpTime = txtPickUpTime.Text;
                    objMangeVehicle.LocationFrom = txtPickUpFrom.Text;
                    objMangeVehicle.LocationTo = txtPickUpTo.Text;
                    objMangeVehicle.Distance = txtKM.Text;
                    objMangeVehicle.EstimatedTime=ddlHRS.SelectedValue;
                    objMangeVehicle.VisitorName = txtVisitorNm.Text;
                    objMangeVehicle.VisitorMobile = txtMobile.Text;
                    objMangeVehicle.Address = txtAddress.Text;
                    objMangeVehicle.BookingRemarks = txtRemarks.Text;
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval =proxy.AddBookingDetails(objMangeVehicle);
                    }
                    string[] rtnVal = new string[5];
                    rtnVal = strRetval.Split('/');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    message2 ="!Your Ticket No is" + " " + rtnVal[1];




                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------

                    ConfigureSMSForBooking(rtnVal[1]);

                    ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



                    




                    if (hdnId.Value == "0")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + message2 + "');window.location='MakePayment.aspx?BookId=" + rtnVal[2] + "&TKT=" + rtnVal[1] + "&Cat=" +Server.UrlDecode( Request.QueryString["CId"]) + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='bookTransport.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                    }
                }
                 
                else
                {
                    ScriptManager.RegisterStartupScript(btnBook, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }

            catch { objMangeVehicle = null; strRetval = null; }
            finally { objMangeVehicle = null; }
        }


        protected void ConfigureSMSForBooking(string BookingNo)
        {

            //var values = Cast(obj, new { FromSms = "", ToSms = "" });

            SMSGateway objGateway = new SMSGateway();

            try
            {

                // string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value );
                //string status = objGateway.sendBulkSMS(HddnTransprtMob.Value, "You have assigned one vehicle. From " + HddnFrom.Value + " To " + HddnTo.Value + " PickUp date is " + hddnPickUpDate.Value + " and PickUpTime is " + HddnPickUpTime.Value + " Contact Visitor " + HddnVisitorNm.Value + " with mobile No. " + HddnVisitorMob.Value);
                SMSGetwayTour.sendSingleSMS(txtMobile.Text, "Thank you for vehicle booking . Your booking number is " + BookingNo + "  from "+txtPickUpFrom.Text+" to "+txtPickUpTo.Text+" on date and time "+txtPickUpDate.Text+" - "+txtPickUpTime.Text+" .");
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
            }
            finally
            {
                objGateway = null;
            }

        }



        #endregion
        #region Button Click
        protected void btnBook_Click(object sender, EventArgs e)
        {
            AddVehicleDtails();
            //Response.Redirect("MakePayment.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString());
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        #endregion

        protected void radioCPS_CheckedChanged(object sender, EventArgs e)
        {
            if (radioCPS.Checked)
            {
                if (hdnOutStnConfig.Value == "0")
                {
                    string alertmsg = "Configure out station tariff for vehicle category " + lblCatNm.Text + " - "+lblVehicleType.Text;
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + alertmsg + "' );", true);
                    return;
                }
            }
        }
}
