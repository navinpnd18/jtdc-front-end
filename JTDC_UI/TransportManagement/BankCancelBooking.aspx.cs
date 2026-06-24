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



    public partial class BankCancelBooking : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        TransporterRegd objTransporterRegd = new TransporterRegd();
        List<TransporterRegd> ObjList = new List<TransporterRegd>();
        string message = string.Empty;
        string message2 = string.Empty;
        string strRetval = string.Empty;
        string strRetval1 = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                FillBank();
            }
        }
        #endregion
        #region Member Function
        private void ClearAll()
        {
            txtName.Text = string.Empty;
            ddlBank.SelectedValue="0";
            txtBrnch.Text = string.Empty;
            txtIFSC.Text = string.Empty;
            txtAccnt.Text = string.Empty;
            txtRemarks.Text = string.Empty;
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
                ddlBank.DataSource = ObjList;
                ddlBank.DataValueField = "BankNm";
                ddlBank.DataTextField = "BankName";
                ddlBank.DataBind();
                ddlBank.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private void Add()
        {
            try
            {

                objMangeVehicle.Action = "Y";
                objMangeVehicle.BookingId = Convert.ToInt32(Request.QueryString["Tid"]);
                objMangeVehicle.VisitorBankNm = txtName.Text;
                objMangeVehicle.BankId =Convert.ToInt32(ddlBank.SelectedValue);
                objMangeVehicle.BranchName = txtBrnch.Text;
                objMangeVehicle.IFSCCode = txtIFSC.Text;
                objMangeVehicle.AccountNo = txtAccnt.Text;
                objMangeVehicle.BankRemarks = txtRemarks.Text;
                objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    strRetval = proxy.AddBookingDetails(objMangeVehicle);
                }
                string[] rtnVal = new string[5];
                rtnVal = strRetval.Split('/');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                string id = Request.QueryString["Tid"];
               
               
                /////////////////////////////////////////////
                objMangeVehicle.Action = "X";
                objMangeVehicle.BookingId = Convert.ToInt32(hdnId.Value);
                objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    strRetval1 = proxy.AddBookingDetails(objMangeVehicle);
                }
                string[] rtnVal1 = new string[5];
                rtnVal1 = strRetval1.Split('/');
                message2 = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal1[0]));
                string id1 = hdnId.Value;
               
                //if (rtnVal[0] == "252")
                //{
                //    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');OpenPopupNew1('" + HttpUtility.UrlEncode(id) + "');", true);//;

                //    Response.Redirect("BankCancelBooking.aspx?Tid=" + id + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString());
                //}
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);//;

                //}
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');OpenPopupNew1('" + HttpUtility.UrlEncode(id) + "');", true);//;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message2 + "');", true);//;
                ClearAll();
            }


            catch { objMangeVehicle = null; strRetval = null; }
            finally { objMangeVehicle = null; }
        }
        #endregion
       
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Add();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
    }
