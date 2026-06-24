#region Page Info
//**********************************************************************************************
// File Name             : AddRuleRegulation.aspx.cs
// Description           : This page add Rules & Regulation
// Created by            :  Swasti Shashwati Jena
// Created on            :  28/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleTariff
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



    public partial class AddRuleRegulation : System.Web.UI.Page
    {
        ManageVehicle objManageVehicle = new ManageVehicle();
        List<ManageVehicle> ObjList = new List<ManageVehicle>();
        string message = string.Empty;
        string strRetval = string.Empty;
        char[] chararry = {  '\'',  '&', '%', '!', '=' };
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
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

        protected string ValidateAll()
        {
            try
            {
                TextBox1.Text = Server.HtmlDecode(CKEditor1.Text);
                if (CommonHelper.ValidateCKEditor(TextBox1, "Rules & Regulation ") != "PASS")
                {

                    return CKEditor1.ClientID + ";" + CommonHelper.ValidateCKEditor(TextBox1, "Rules & Regulation ");
                }
                
                return "1";
            }
            catch { return CKEditor1.ClientID + ";Sorry ! You can not add  Rules and Regulation !"; }
        }
        private void Add()
        {

            try
            {

                if ((strRetval = ValidateAll()) == "1")
                {

                    if (Request.QueryString["CId"] == null)
                    {
                        objManageVehicle.LocalTarifId = 0;
                    }
                    else
                    {
                        objManageVehicle.LocalTarifId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                    }
                    objManageVehicle.Action = "AR";


                    objManageVehicle.RulesRegulation = CKEditor1.Text;
                    objManageVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval = proxy.AddVehicleTariff(objManageVehicle);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    if (hdnId.Value == "0")
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AddRuleRegulation.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='VwRulesRegulation.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }
            }

            catch { objManageVehicle = null; strRetval = null; }
            finally { objManageVehicle = null; }
        }
        public void GetData()
        {
            objManageVehicle.Action = "RU";
            objManageVehicle.LocalTarifId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
            objManageVehicle.PageNo = 0;
            objManageVehicle.PageSize = 0;
            List<ManageVehicle> list = new List<ManageVehicle>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetVehicleTariff(objManageVehicle);
            }

            foreach (var item in list)
            {
                hdnId.Value = item.LocalTarifId.ToString();
                CKEditor1.Text = item.RulesRegulation;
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
                    CKEditor1.Text = string.Empty;
                    ButtonText();
                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='VwRulesRegulation.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "'</script>", false);
            }
        }
    }
