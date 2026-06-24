#region Page Info
//**********************************************************************************************
// File Name             : HotelProfileApprove.aspx.cs
// Description           : This page is for approve hotel profile
// Created by            :  Kunja Bihari Sahoo
// Created on            :  24/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_MANAGE_ADD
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



    public partial class HotelProfileApprove : System.Web.UI.Page
    {
        ManageProperty objProperty = new ManageProperty();
        List<ManageProperty> lstProperty = new List<ManageProperty>();
        string strRetval = string.Empty;
        string message = string.Empty;
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {                
                hdnlinkm.Value = Request.QueryString["linkm"].ToString();
                hdnlinkn.Value = Request.QueryString["linkn"].ToString();
                hdnbtn.Value = Request.QueryString["btn"].ToString();
                hdntab.Value = Request.QueryString["tab"].ToString();
                //hdnranNum.Value = Request.QueryString["ranNum"].ToString();
            }
        }
        #region Member Function
        private void ApproveHotelProfile()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            objProperty = new ManageProperty();
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    objProperty.Action = "A";
                    objProperty.UpdateProfileID = Convert.ToInt32(Request.QueryString["PId"]);
                    objProperty.Snippet = txtRemarks.Text;
                    objProperty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                    {
                        RetValue = proxy.ManageUpdateHotelProfile(objProperty);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');$('#pageModal').modal('toggle');window.location='ApproveHotelProfile.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    string myscript = "alert('" + message + "');top.hidePageModal({reload:true});";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", myscript, true);
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    outValues = null;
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
                if (txtRemarks.Text == string.Empty)
                {
                    return txtRemarks.ClientID + ";Please enter Remarks !";
                }
                return "1";
            }
            catch { return txtRemarks.ClientID + ";Sorry ! You can not approve profile details !"; }
        }
        #endregion
        protected void btnApprove_Click(object sender, EventArgs e)
        {
            ApproveHotelProfile();
        }
    }
