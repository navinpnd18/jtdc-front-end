#region Page Info
//**********************************************************************************************
// File Name             : addAffiFeeConfig.aspx
// Description           : This page add Affiliation Fee Configuration
// Created by            :  Subhashree Chinaray
// Created on            :  07/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_Aff_ManageAffFeeConfig]
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;

public partial class TaxesRevenue_addAffiFeeConfig : System.Web.UI.Page
{

    #region Member Variable
    HotelAffiliationE objAff =null;
    List<HotelAffiliationE> ListAff = null;
    string message = string.Empty;
    string strRetval = string.Empty;
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!IsPostBack)
        {
            FillAffiliation();
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                GetData();
            }
            ButtonText();
        }
        txtEffectFrm.Attributes.Add("readonly", "true");
    }
    #endregion


    #region Member Function
    protected void FillAffiliation()
    {

        try
        {
            objAff = new HotelAffiliationE();
            objAff.Action = "AT";
            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                ListAff = new List<HotelAffiliationE>();
                ListAff = proxy.GetAffiliationConfiguration(objAff);
            }
            ddlAffil.DataSource = ListAff;
            ddlAffil.DataValueField = "intDocumentType";
            ddlAffil.DataTextField = "vchDocumentType";
            ddlAffil.DataBind();
            ddlAffil.Items.Insert(0, new ListItem("--Select--", "0"));
            
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }



    private void ManageConfiguration()
    {
        objAff = new HotelAffiliationE();
        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {
                 
                if (Request.QueryString["CId"] == null)
                
                {
                    objAff.Action = "A";
                    objAff.intaffilid = 0;
                }
                else
                {
                    objAff.Action = "U";
                    objAff.intaffilid = Convert.ToInt32(Request.QueryString["CId"]);
                }

                objAff.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objAff.intDocumentType = Convert.ToInt32(ddlAffil.SelectedValue);
                objAff.dtmcontractstarteddt = txtEffectFrm.Text.Trim();
                objAff.amount = Convert.ToDecimal(txtPayable.Text);
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    strRetval = proxy.ManageAffiliationConfiguration(objAff);
                }
                string[] rtnVal = new string[2];
                rtnVal = strRetval.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                if (hdnId.Value == "0")
                {

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addAffiFeeConfig.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&PageSize=" + Request.QueryString["PageSize"] + "';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewAffiFeeConfig.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&PageSize=" + Request.QueryString["PageSize"] + "';", true);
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

        catch { objAff = null; strRetval = null; }
        finally { objAff = null; }
    }
    private void ClearAll()
    {
        ddlAffil.SelectedIndex=0;
        txtEffectFrm.Text = string.Empty;
        txtPayable.Text = string.Empty;
    }
    public void GetData()
    {
        objAff = new HotelAffiliationE();
        objAff.Action = "V";
        objAff.intaffilid = Convert.ToInt32(Request.QueryString["CId"].ToString());

        ListAff = new List<HotelAffiliationE>();
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            ListAff = proxy.GetAffiliationConfiguration(objAff);
        }

        foreach (var item in ListAff)
        {
            hdnId.Value = item.intaffilid.ToString();
            ddlAffil.SelectedValue = item.intDocumentType.ToString();
            txtEffectFrm.Text = item.dtmcontractstarteddt.Trim();
            txtPayable.Text = item.amount.ToString();
           

        }
    }
    protected string ValidateAll()
    {
        try
        {
            if (ddlAffil.SelectedValue == "0")
            {
                return ddlAffil.ClientID + ";Please Select Affiliation !";
            }
            if (txtEffectFrm.Text == string.Empty)
            {
                return txtEffectFrm.ClientID + ";Please enter Effective From !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtEffectFrm, "Effective From") != "PASS")
                {
                    return txtEffectFrm.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtEffectFrm, "Driver Name");
                }

            }

            if (CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPayable, "Affiliation Fee",18) != "PASS")
            {
                return txtPayable.ClientID + ";" + CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPayable, "Affiliation Fee", 18);
            }
 
           
            return "1";
        }
        catch { return txtEffectFrm.ClientID + ";Sorry ! You can not configure affiliation fee!"; }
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



    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        ManageConfiguration();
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='viewAffiFeeConfig.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "&PageSize=" + Request.QueryString["PageSize"] + "'</script>", false);
        }
    }
}