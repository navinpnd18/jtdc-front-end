#region Page Info
//**********************************************************************************************
// File Name             : AddComponent.aspx
// Description           : This page creates component
// Created by            :  Subhashree Chinaray
// Created on            :  16/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_VIEWLINK,USP_JTDC_VIEWLINK,USP_JTDC_SETAPPROVAL
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;



    public partial class AddComponent : System.Web.UI.Page
    {
        RTIE objRTI = new RTIE();
        List<RTIE> list;
        string strRetval;
        string message;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillGLink();
                if (Request.QueryString["ComId"] != null)
                {
                    GetData();
                    ButtonText();
                }

            }
        }
        private void ButtonText()
        {
            if (hdnId.Value == "0")
            {
                btnSubmit.Text = "Submit";
                btnCancel.Text = "Reset";
            }
            else
            {
                btnSubmit.Text = "Update";
                btnCancel.Text = "Cancel";
            }
        }
        private void GetData()
        {

            
            
                objRTI.Action = "E";
                objRTI.ComponentId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["ComId"].ToString()));
                hdnId.Value =Server.UrlDecode( Request.QueryString["ComId"].ToString());


          
            
            List<RTIE> list = new List<RTIE>();
            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                list = proxy.GetComponentList(objRTI);
            }
           
            foreach (var item in list)
            {
                ddlGlink.SelectedValue =(item.GLinkId.ToString());
                FillPLink();
                ddlPLink.SelectedValue = (item.PLinkId.ToString());
                txtComponent.Text = item.Component;



            }
        }
        protected void FillGLink()
        {

            List<GlobalLink> list = new List<GlobalLink>();

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                objRTI.Action = "G";
                list = proxy.GetGLink(objRTI);
            }
            ddlGlink.DataSource = list;
            ddlGlink.DataValueField = "GLinkId";
            ddlGlink.DataTextField = "GLinkName";
            ddlGlink.DataBind();
            ddlGlink.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        protected void FillPLink()
        {

            List<PrimaryLink> list = new List<PrimaryLink>();

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                objRTI.Action = "P";
                objRTI.GLinkId =Convert.ToInt32(ddlGlink.SelectedItem.Value);
                list = proxy.GetPLink(objRTI);
            }
            ddlPLink.DataSource = list;
            ddlPLink.DataValueField = "PLinkId";
            ddlPLink.DataTextField = "PLinkName";
            ddlPLink.DataBind();
           ddlPLink.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        protected void ddlGlink_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillPLink();
        }

        protected string ValidateAll()
        {
            try
            {

                if (ddlGlink.SelectedValue == "0")
                {
                    return ddlGlink.ClientID + ";Please Select Global Link ! !";
                }

                if (ddlPLink.Items.Count > 1)
                {
                    if (ddlPLink.SelectedValue == "0")
                    {
                        return ddlPLink.ClientID + ";Please Select Primary Link !";
                    }
                }

                if (txtComponent.Text == "")
                {
                    return txtComponent.ClientID + ";Please Enter Component!";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtComponent, "Component ") != "PASS")
                    {
                        return txtComponent.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtComponent, "Component");
                    }
                }

                return "1";
            }
            catch { return ddlGlink.ClientID + ";Sorry ! You can not add Component !"; }



        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {

                    ManageComponent();
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }
            }
            catch (Exception ex)
            {

                 objRTI= null;
                strRetval = string .Empty;
                throw new Exception(ex.Message);
            }
            finally
            {
                objRTI = null;
            }
        }




        private void  ManageComponent()
        {
            try
            {
                if (Request.QueryString["ComId"] == null)
                {
                    objRTI.Action = "I";
                    objRTI.RTIId = 0;
                }
                else
                {
                    objRTI.Action = "U";
                    objRTI.ComponentId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["ComId"]));
                }
               
                objRTI.GLinkId =Convert.ToInt32(ddlGlink.SelectedValue);
                objRTI.PLinkId = Convert.ToInt32(ddlPLink.SelectedValue);
                objRTI.Component = txtComponent.Text;
                
                objRTI.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
               


                using (CustomerCareBLLClient clientobj = new CustomerCareBLLClient())
                {
                    strRetval = clientobj.ManageComponent(objRTI);
                    
                }
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewComponent.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
 //window.location='takeactionAdminRTI.aspx?linkm=G6&linkn=40&btn=56&tab=77&ranNum=FEBEFE1CC5C87748EA02036DBE9E3D67
               // ClientScript.RegisterStartupScript(this.GetType(), "Success", "alert('" + message + "');window.location='ViewComponent.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';';", true);
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AddComponent.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';'", true);
               
                

            }
            catch (Exception ex)
            {
                objRTI = null;
                strRetval = string.Empty;
                throw new Exception(ex.Message);
            }
            finally
            {
                objRTI = null;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewComponent.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "'</script>", false);
            }

           
        }

        private void ClearAll()
        {
            ddlGlink.SelectedValue = "0";
            ddlPLink.SelectedValue = "0";
            txtComponent.Text = "";
        }
    }
