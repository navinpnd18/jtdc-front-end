#region Page Info
//**********************************************************************************************
// File Name             : addVehicleCategory.aspx.cs
// Description           : This page add Category
// Created by            :  Swasti Shashwati Jena
// Created on            :  06/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_TM_Category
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





    public partial class addVehicleCategory : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        string message = string.Empty;
        string strRetval = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = txtCategoryNm.ClientID;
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
        private void AddCategory()
        {
           
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (Request.QueryString["CId"] == null)
                    {
                        objMangeVehicle.Action = "A";
                        objMangeVehicle.CategoryId = 0;
                    }
                    else
                    {
                        objMangeVehicle.Action = "U";
                        objMangeVehicle.CategoryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                    }

                    objMangeVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objMangeVehicle.CategoryName = txtCategoryNm.Text.Trim();
                    objMangeVehicle.CategoryDesc = txtDescp.Text.Trim();
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval = proxy.AddCategory(objMangeVehicle);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    if (rtnVal[0] == "4")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                        txtCategoryNm.Focus();
                        return;
                    }
                    if (hdnId.Value == "0")
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addVehicleCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewVehicleCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "';", true);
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

            catch { objMangeVehicle = null; strRetval = null; }
            finally { objMangeVehicle = null;  }
        }
        private void ClearAll()
        {
            txtCategoryNm.Text = string.Empty;
            txtDescp.Text = string.Empty;
        }
        public void GetData()
        {
            objMangeVehicle.Action = "V";
            objMangeVehicle.CategoryId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));

            List<ManageVehicle> list = new List<ManageVehicle>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetCategory(objMangeVehicle);
            }
            
            foreach (var item in list)
            {
                hdnId.Value = item.CategoryId.ToString();
                txtCategoryNm.Text = item.CategoryName.Trim();
                txtDescp.Text = item.CategoryDesc.Trim();
                
            }
        }
        protected string ValidateAll()
        {
            try
            {
                if (txtCategoryNm.Text == string.Empty)
                {
                    return txtCategoryNm.ClientID + ";Please enter Category Name !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtCategoryNm, "Category Name") != "PASS")
                    {
                        return txtCategoryNm.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtCategoryNm, "Category Name");
                    }

                }

                if (txtDescp.Text == string.Empty)
                {
                    return txtDescp.ClientID + ";Please enter Description !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtDescp, "Description") != "PASS")
                    {
                        return txtDescp.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescp, "Description");
                    }

                }
                return "1";
            }
            catch { return txtCategoryNm.ClientID + ";Sorry ! You can not add Category details !"; }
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
        #region Button Click event
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddCategory();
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewVehicleCategory.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"] )+ "'</script>", false);
            }
        }
        #endregion
    }


