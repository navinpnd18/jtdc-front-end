#region Page Info
//**********************************************************************************************
// File Name             : addRootName.aspx.cs
// Description           : This page add Route Name
// Created by            :  Swasti Shashwati Jena
// Created on            :  02/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_ManageBus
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



    public partial class addRootName : System.Web.UI.Page
    {
        ManageBus objManageBus = new ManageBus();
        string message = string.Empty;
        string strRetval = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = txtRouteName.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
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
            txtRouteName.Text = string.Empty;
            txtRouteFrom.Text = string.Empty;
            txtRouteTo.Text = string.Empty;
            txtFromLat.Text = string.Empty;
            txtFromLong.Text = string.Empty;
            txtToLat.Text = string.Empty;
            txtToLong.Text = string.Empty;
            txtDistance.Text = string.Empty;
            txtDescp.Text = string.Empty;
        }
        protected string ValidateAll()
        {
            try
            {

                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtRouteName, "Route Name ",64);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtRouteFrom, "Route From ", 64);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtRouteTo, "Route To ", 64);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

                strRetval = CommonHelper.ValidateTextbox_First_Char(txtFromLat, "Latitude & Longitude ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

                strRetval = CommonHelper.ValidateTextbox_First_Char(txtFromLong, "Latitude & Longitude ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtToLat, "Latitude & Longitude ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

                strRetval = CommonHelper.ValidateTextbox_First_Char(txtToLong, "Latitude & Longitude ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }


                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtDistance, "Distance(in KM) ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtDescp, "Description ", 500);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                //if (txtRouteName.Text == string.Empty)
                //{
                //    return txtRouteName.ClientID + ";Please enter Route Name !";
                //}
                //if (txtRouteFrom.Text == string.Empty)
                //{
                //    return txtRouteFrom.ClientID + ";Please enter Route From !";
                //}
                //if (txtRouteTo.Text == string.Empty)
                //{
                //    return txtRouteTo.ClientID + ";Please enter Route To !";
                //}
                //if (txtDistance.Text == string.Empty)
                //{
                //    return txtDistance.ClientID + ";Please enter Distance !";
                //}
                //if (txtDescp.Text == string.Empty)
                //{
                //    return txtDescp.ClientID + ";Please enter Description !";
                //}
                return "1";
            }
            catch { return txtRouteName.ClientID + ";Sorry ! You can not add Route Name details !"; }
        }
        private void Add()
        {

            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    objManageBus.Action = "A";
                    objManageBus.RouteNameId = Convert.ToInt32( Server.UrlDecode(  Request.QueryString["CId"]));
                    objManageBus.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objManageBus.RouteName = txtRouteName.Text.Trim();
                    objManageBus.RouteFrom = txtRouteFrom.Text.Trim();
                    objManageBus.RouteTo = txtRouteTo.Text.Trim();
                    objManageBus.Distance = txtDistance.Text.Trim();
                    objManageBus.FromLat = txtFromLat.Text.Trim();
                    objManageBus.FromLong = txtFromLong.Text.Trim();
                    objManageBus.ToLat = txtToLat.Text.Trim();
                    objManageBus.ToLong = txtToLong.Text.Trim();
                    objManageBus.Descp = txtDescp.Text.Trim();
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval = proxy.ManageBus(objManageBus);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    if (rtnVal[0] == "259")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('"+message+"');", true);
                        txtRouteName.Focus();
                        return;
                    }
                    if (hdnId.Value == "0")
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addRootName.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&RootId=" +Server.UrlDecode( Request.QueryString["RootId"]) + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewRootName.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&RootId=" +Server.UrlDecode( Request.QueryString["RootId"]) + "';", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }

            catch { objManageBus = null; strRetval = null; }
            finally { objManageBus = null; }
        }
        public void GetData()
        {
            objManageBus.Action = "VR";
            objManageBus.RouteNameId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetRoute(objManageBus);
            }
            foreach (var item in list)
            {
                hdnId.Value = item.RouteNameId.ToString();
                txtRouteName.Text = item.RouteName.Trim();
                txtRouteFrom.Text = item.RouteFrom.Trim();
                txtRouteTo.Text = item.RouteTo.Trim();
                txtFromLat.Text = item.FromLat;
                txtFromLong.Text = item.FromLong;
                txtToLat.Text = item.ToLat;
                txtToLong.Text = item.ToLong;
                txtDistance.Text = item.Distance.Trim();
                txtDescp.Text = item.Descp.Trim();
            }
        }
        #endregion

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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewRootName.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&RootId=" +Server.UrlDecode( Request.QueryString["RootId"]) +  "'</script>", false);
            }
        }
    }
