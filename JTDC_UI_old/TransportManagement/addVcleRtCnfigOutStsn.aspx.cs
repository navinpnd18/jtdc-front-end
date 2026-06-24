#region Page Info
//**********************************************************************************************
// File Name             : addVcleRtCnfigOutStsn.aspx.cs
// Description           : This page add Vehicle Tariff
// Created by            :  Swasti Shashwati Jena
// Created on            :  27/01/2016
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



    public partial class addVcleRtCnfigOutStsn : System.Web.UI.Page
    {
        ManageVehicle objManageVehicle = new ManageVehicle();
        List<ManageVehicle> ObjList = new List<ManageVehicle>();
        string message = string.Empty;
        string strRetval = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = ddlCategory.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
                FillCategory();
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                    ButtonText();
                }
            }
        }
        #endregion
        #region Member Function
        protected void FillCategory()
        {

            try
            {

                objManageVehicle.Action = "FC";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetCategory(objManageVehicle);
                }
                ddlCategory.DataSource = ObjList;
                ddlCategory.DataValueField = "CategoryId";
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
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
        private void ClearAll()
        {
            ddlCategory.SelectedValue = "0";
            ddlVehicleType.SelectedValue = "0";
            txtRateKmAmt.Text = string.Empty;
            txtNeighthalt.Text = string.Empty;
            txtDescp.Text = string.Empty;
        }
        protected string ValidateAll()
        {
            try
            {
                strRetval = CommonHelper.Validatedropdown(ddlCategory, "Category Name ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlVehicleType, "Vehicle Type ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtRateKmAmt, "Rate Per KM ", 15);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtNeighthalt, "Neight halt Charges ", 15);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtDescp, "Description ", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
               
                return "1";
            }
            catch { return ddlCategory.ClientID + ";Sorry ! You can not add Vehicle Tariff !"; }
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
                    objManageVehicle.Action = "AL";
                    objManageVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objManageVehicle.CategoryId = Convert.ToInt32(ddlCategory.SelectedValue);
                    objManageVehicle.VehicleType = Convert.ToInt32(ddlVehicleType.SelectedValue);
                    objManageVehicle.RateAmt = txtRateKmAmt.Text;
                    objManageVehicle.NeightHalt = txtNeighthalt.Text;
                    objManageVehicle.DESC = txtDescp.Text;
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval = proxy.AddVehicleTariff(objManageVehicle);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                    if (rtnVal[0] == "269")
                    {
                       
                        message ="Out Station Rate is already exists for Category " + ddlCategory.SelectedItem.Text + " ("+ddlVehicleType.SelectedItem.Text+") " ;
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                        return;

                    }


                    if (hdnId.Value == "0")
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addVcleRtCnfigOutStsn.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"] )+ "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVcleleRtCnfigOuttStsn.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "';", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }

            catch { objManageVehicle = null; strRetval = null; }
            finally { objManageVehicle = null; }
        }
        public void GetData()
        {
            objManageVehicle.Action = "VO";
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
                ddlCategory.SelectedValue = item.CategoryId.ToString();
                ddlVehicleType.SelectedValue = item.VehicleType.ToString();
                txtRateKmAmt.Text = item.RateAmt;
                txtNeighthalt.Text = item.NeightHalt;
                txtDescp.Text = item.DESC;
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewVcleleRtCnfigOuttStsn.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "'</script>", false);
            }
        }
        #endregion
    }
