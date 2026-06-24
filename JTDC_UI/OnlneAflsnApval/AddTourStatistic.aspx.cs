#region Page Info
//**********************************************************************************************
// File Name             : AddTourCategory.aspx
// Description           : This page is for ADD AND UPDATE TOUR CATEGORY
// Created by            :  Subhashree Chinaray
// Created on            :  20/06/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_CATEGORY
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;

public partial class OnlneAflsnApval_AddTourStatistic : System.Web.UI.Page
{
    AgencyRegistration objAgency = new AgencyRegistration();
    List<AgencyRegistration> lst = new List<AgencyRegistration>();
    string message = string.Empty;
    string strRetval = string.Empty;

    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        if (!Page.IsPostBack)
        {
            FillMonth();
            FillYear();
            //FillTour();
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                hdnCID.Value = Request.QueryString["CId"];
                GetData();
                ButtonText();
            }
            else
            {
                hdnCID.Value = "0";
            }
        }

    }

    #region Member Function
    private void ClearAll()
    {
        txtDomestic.Text = string.Empty;
        txtinter.Text = string.Empty;
        ddlMnth.SelectedValue = "0";
        ddlYr.SelectedValue = "0";
    }
    public void GetData()
    {
        objAgency = new AgencyRegistration();
        lst = new List<AgencyRegistration>();
        objAgency.Action = "V";
        objAgency.intStatisticId = Convert.ToInt32(Request.QueryString["CId"].ToString());
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            lst = proxy.GetTouristStatistic(objAgency);
        }

        foreach (var item in lst)
        {
            hdnId.Value = item.intStatisticId.ToString();
            txtDomestic.Text = item.intDomesticVisitor.ToString();
            txtinter.Text = item.intInterVisitor.ToString();
            ddlMnth.SelectedValue = item.intMonth.ToString();
            ddlYr.SelectedValue = item.intYear.ToString();
           

        }
    }
    private void FillMonth()
    {
        try
        {
            objAgency.Action = "FM";
           lst =new List<AgencyRegistration>() ;
           using (HotelAffiliationBalClient clientobj = new HotelAffiliationBalClient())
            {
                lst = clientobj.GetTouristStatistic(objAgency);

            }

            ddlMnth.DataSource = lst;
            ddlMnth.DataTextField = "BankName";
            ddlMnth.DataValueField = "intMonth";
            ddlMnth.DataBind();
            ddlMnth.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    private void FillYear()
    {
        try
        {
            objAgency.Action = "FY";
            lst = new List<AgencyRegistration>();
            using (HotelAffiliationBalClient clientobj = new HotelAffiliationBalClient())
            {
                lst = clientobj.GetTouristStatistic(objAgency);

            }

            ddlYr.DataSource = lst;
            ddlYr.DataTextField = "intYear";
            ddlYr.DataValueField = "intYear";
            ddlYr.DataBind();
            ddlYr.Items.Insert(0, new ListItem("--Select--", "0"));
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

    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Add();
    }

    protected string ValidateAll()
    {
        try
        {
            if (ddlMnth.SelectedValue == "0")
            {

                return ddlMnth.ClientID + ";Please Select Month !";
            }
           
            if (ddlYr.SelectedValue == "0")
            {
                return ddlYr.ClientID + ";Please Select Year !";
            }
            if (CommonHelper.ValidateTextbox_Mandatory_Numbers(txtDomestic, "Domestic Visitor", 5) != "PASS")
            {
                return txtDomestic.ClientID + ";" + CommonHelper.ValidateTextbox_Mandatory_Numbers(txtDomestic, "Domestic Visitor",5);
            }
            if (CommonHelper.ValidateTextbox_Mandatory_Numbers(txtinter, "International Visitor", 5) != "PASS")
            {
                return txtinter.ClientID + ";" + CommonHelper.ValidateTextbox_Mandatory_Numbers(txtinter, "International Visitor", 5);
            }
            

            return "1";
        }
        catch { return ddlMnth.ClientID + ";Sorry ! You can not add Tourist Statistic !"; }
    }
    private void Add()
    {
        objAgency = new AgencyRegistration();
        lst = new List<AgencyRegistration>();

        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {

                if (hdnCID.Value != "0")
                {

                    objAgency.Action = "U";
                    objAgency.intStatisticId = Convert.ToInt32(hdnCID.Value);

                }
                else
                {
                    objAgency.Action = "A";
                    objAgency.intMonth = Convert.ToInt32(ddlMnth.SelectedValue);
                    objAgency.intYear = Convert.ToInt32(ddlYr.SelectedValue);
                }

               
               
                objAgency.intDomesticVisitor = Convert.ToInt32(txtDomestic.Text);
                objAgency.intInterVisitor = Convert.ToInt32(txtinter.Text);
                
                objAgency.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());


                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    strRetval = proxy.ManageTouristStatistic(objAgency);
                }


                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strRetval));

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewTourStatistic.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }

        }

        catch (Exception ex) { throw ex; }
        finally { objAgency = null; strRetval = null; }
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
            catch (Exception ex)
            {
                throw ex;
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='viewTourStatistic.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "'</script>", false);
        }
    }
}