#region Page Info
//**********************************************************************************************
// File Name             : entryConfigSubTaxValue.aspx
// Description           : This page configure sub tax value
// Created by            :  Subhashree Chinaray
// Created on            :  04-07-2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TR_CONFIG_TAX_VAL,USP_JTDC_TR_CONFIG_TAX_VAL_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using TaxRevenue;
public partial class TaxesRevenue_entryConfigSubTaxValuee : System.Web.UI.Page
{
    #region Member Variable
    TaxRevenueClient trc = null;
    #endregion
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Form.DefaultFocus = ddRevenueHead.ClientID;
            Form.DefaultButton = btnSubmit.UniqueID;
            SetInitialRowPrice();
            GetRevenueHead();

            txtEffectiveFrom.Attributes.Add("readonly", "");
            //if (gvTaxValue.Rows.Count == 0)
            //{
            //    chkViewHistory.Enabled = false;
            //}
            //else
            //{
            //    chkViewHistory.Enabled = true;
            //}

        }
    }
    #endregion

    #region Member Function


    private void SetInitialRowPrice()
    {
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {
            ViewState["CurrentListPrice"] = lstTaxVal;
            grdTaxType.DataSource = lstTaxVal;
            grdTaxType.DataBind();
            if (grdTaxType.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddmore.Text = "Add More";
                grdTaxType.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddmore.Text = "Add";
                grdTaxType.Focus();
            }




        }
        catch { }
        finally { lstTaxVal = null; }
    }

    protected void ClearFileds()
    {
        txtSubTaxTypeNm.Text = "";
        txtTax.Text = "0.00";
        txtEffectiveFrom.Text = string.Empty;
    }
    double outVar;
    private string ValidateTaxDtls()
    {
        if (ddRevenueHead.SelectedValue == "0")
        {
            return ddRevenueHead.ClientID + ";Please select Revenue Head!";
        }
        //else if (ddRevenueitem.SelectedValue == "0")
        //{
        //    return ddRevenueitem.ClientID + ";Please select Revenue Item !";
        //}
        else if (ddlTaxType.SelectedValue == "0")
        {
            return ddlTaxType.ClientID + ";Please select Tax Type !";
        }
        if (txtSubTaxTypeNm.Text.Trim() == string.Empty)
        {
            return txtSubTaxTypeNm.ClientID + ";Please enter Sub Tax Type !";
        }

        if (txtTax.Text.Trim() == string.Empty)
        {
            return txtTax.ClientID + ";Please enter Tax in(%)!";
        }
        if (txtTax.Text.Trim() == "0.00")
        {
            return txtTax.ClientID + ";Please enter Tax in(%)!";
        }
        if (double.TryParse(txtTax.Text, out outVar) == false)
        {
            return txtTax.ClientID + ";Tax in(%) is not a valid Tax!";
        }
        if (txtEffectiveFrom.Text.Trim() == string.Empty)
        {
            return txtEffectiveFrom.ClientID + ";Please enter Effective From !";
        }

        return "1";
    }

    private void AddPrice()
    {
        string strRetval = string.Empty;
        string message = string.Empty;
        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {
            if ((strRetval = ValidateTaxDtls()) == "1")
            {
                if (ViewState["CurrentListPrice"] != null)
                {
                    lstTaxVal = (List<ConfigTaxVal>)ViewState["CurrentListPrice"];

                    //objTaxVal.TaxTypeId = Convert.ToInt32(ddTaxType.SelectedValue);
                    objTaxVal.TaxType = txtSubTaxTypeNm.Text;
                    objTaxVal.TaxInPercnt = Convert.ToDecimal(txtTax.Text);
                    objTaxVal.EffectiveFrom = txtEffectiveFrom.Text;
                    objTaxVal.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    //objVeh.SlNo = listveh.Count + 1;

                    if (btnAddmore.Text == "Add More" || btnAddmore.Text == "Add")
                    {
                        //if (ddlVehiclCat.SelectedValue == "0")
                        //{
                        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                        //}
                        //else
                        //{



                        if (lstTaxVal.Any(c => c.TaxType == txtSubTaxTypeNm.Text))
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtSubTaxTypeNm.ClientID + "').focus();alert('Duplicate Sub tax type is not allowed !');", true);
                        }
                        else
                        {
                            lstTaxVal.Add(objTaxVal);
                            ClearFileds();
                        }

                        //}
                    }
                    else
                    {
                        //if (ViewState["UpdateRowIndex"] != null)
                        //{
                        //    listveh = (List<Vehicle>)ViewState["CurrentListPrice"];

                        //    if (hdnPriceId.Value == "0")
                        //    {



                        //        if (listveh.Any(c => c.intCategory == Convert.ToInt32(ddlVehiclCat.SelectedValue) && c.SlNo != rowIndex))
                        //        {
                        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                        //            return;
                        //        }



                        //        else
                        //        {
                        //            listveh.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                        //            objVeh.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                        //            listveh.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objVeh);

                        //            ClearPrice();
                        //            btnAddMoreVehicle.Text = "Add More";
                        //        }


                        //    }



                        //    else
                        //    {

                        //        var LncNumber = listveh.Where((LncNumb, index) => LncNumb.intCategory == Convert.ToInt32(ddlVehiclCat.SelectedValue) && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));

                        //        if (listveh.Any(c => c.intCategory == Convert.ToInt32(ddlVehiclCat.SelectedValue) && c.intPriceId != Convert.ToInt32(hdnPriceId.Value)))
                        //        {
                        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                        //        }



                        //        else
                        //        {
                        //            listveh.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                        //            objVeh.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                        //            listveh.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objVeh);
                        //            //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                        //            ClearPrice();
                        //            btnAddMoreVehicle.Text = "Add More";
                        //        }



                        //    }

                        //}
                    }
                    ViewState["CurrentListPrice"] = lstTaxVal;
                    grdTaxType.DataSource = lstTaxVal;
                    grdTaxType.DataBind();
                    //rowIndex = -1;
                    if (grdTaxType.Rows.Count > 0 && btnAddmore.Text != "Update")
                    {
                        //btnSubmit.Enabled = true;
                        btnAddmore.Text = "Add More";
                        grdTaxType.Focus();
                    }
                    //else
                    //{
                    //    // btnSubmit.Enabled = false;
                    //    btnAddMoreVehicle.Text = "Add";
                    //    grdVehicle.Focus();
                    //}
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Sub tax type details.", true);
                }
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');", true);
                outValues = null;
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
            }
        }
        catch { lstTaxVal = null; objTaxVal = null; }
        finally { lstTaxVal = null; objTaxVal = null; }
    }




    protected void ddRevenueHead_SelectedIndexChanged(object sender, EventArgs e)
    
    
    {


        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {

            objTaxVal.Action = "TD";
            objTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);
            //objTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);

            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                lstTaxVal = proxy.ViewConfigTaxValue(objTaxVal);
            }

            if (lstTaxVal.Count > 0)
            {

                //ViewState["CurrentList"] = lstTaxVal;
                //gvTaxValue.DataSource = lstTaxVal;
                //gvTaxValue.DataBind();

                //}
                //else if (lstTaxVal[0].Status == 0)
                //{
                ddRevenueitem.DataSource = lstTaxVal;
                ddRevenueitem.DataTextField = "RevHeadItem";
                ddRevenueitem.DataValueField = "RevHeadItemId";
                ddRevenueitem.DataBind();
                ddRevenueitem.Items.Insert(0, new ListItem("--Select--", "0"));
                ddRevenueitem.Enabled = true;


                //}

            }
           
            
             if (ddRevenueHead.SelectedValue == "6")
            {
                ddRevenueitem.Enabled = false;
            }
             else if (ddRevenueHead.SelectedValue == "11")
             {
                 ddRevenueitem.Enabled = false;
             }
             else if (ddRevenueHead.SelectedValue == "12")
             {
                 ddRevenueitem.Enabled = false;
             }
            else if (ddRevenueHead.SelectedValue == "14")
            {
                ddRevenueitem.Enabled = false;
            }
            else if (ddRevenueHead.SelectedValue == "15")
            {
                ddRevenueitem.Enabled = false;
            }
             else if (ddRevenueHead.SelectedValue == "16")
             {
                 ddRevenueitem.Enabled = false;
             }
             else if (ddRevenueHead.SelectedValue == "17")
             {
                 ddRevenueitem.Enabled = false;
             }

            ddRevenueitem_SelectedIndexChanged(ddRevenueitem, e);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objTaxVal = null;
            lstTaxVal = null;
        }




        //ddRevenueitem.Items.Clear();
        //chkViewHistory.Checked = false;
        //ddRevenueitem.Enabled = false;

        // ddRevenueitem.Items.Insert(0, new ListItem("--Select--", "0"));
        //gvTaxValue.DataSource = null;
        //gvTaxValue.DataBind();
        // GetTaxConfig();
        //FillTaxDetails();

        //if (chkViewHistory.Checked)
        //{
        //    FillHistory();
        //    gvHistory.Visible = true;
        //    lblViewHistory.Visible = true;
        //    //GridViewCellMerge();
        //}
        //else
        //{

        //    gvHistory.DataSource = null;
        //    gvHistory.DataBind();
        //    gvHistory.Visible = false;

        //    lblViewHistory.Visible = false;
        //}
        //if (gvTaxValue.Rows.Count == 0)
        //{
        //    chkViewHistory.Enabled = false;
        //}
        //else
        //{
        //    chkViewHistory.Enabled = true;
        //}
    }


    protected void FillTaxDetails()
    {
        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {

            objTaxVal.Action = "CST";
            objTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);
            objTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);
            objTaxVal.TaxValDtlsId = Convert.ToInt32(ddlTaxType.SelectedValue);

            //gvTaxValue.DataSource = null;
            //gvTaxValue.DataBind();
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                lstTaxVal = proxy.ViewConfigTaxValue(objTaxVal);
            }


            if (lstTaxVal.Count > 0)
            {
                chkViewHistory.Enabled = true;
            }
            else
            {
                chkViewHistory.Enabled = false;
                chkViewHistory.Checked = false;
            }
            ViewState["CurrentList"] = lstTaxVal;
            gvTaxValue.DataSource = lstTaxVal;
            gvTaxValue.DataBind();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objTaxVal = null;
            lstTaxVal = null;
        }
    }
    private void GetRevenueHead()
    {
        List<ConfigTaxVal> lstCongifTaxVal = new List<ConfigTaxVal>();
        ConfigTaxVal enObjConfigTaxVal = new ConfigTaxVal();
        TaxRevenueClient trc = null;
        try
        {
            enObjConfigTaxVal.Action = "RH";
            using (trc = new TaxRevenueClient())
            {
                lstCongifTaxVal = trc.ViewConfigTaxValue(enObjConfigTaxVal);
                ddRevenueHead.DataSource = lstCongifTaxVal;
                ddRevenueHead.DataTextField = "RevenueHead";
                ddRevenueHead.DataValueField = "RevHeadId";
                ddRevenueHead.DataBind();
                ddRevenueHead.Items.Insert(0, new ListItem("--Select--", "0"));
            }
        }
        catch (FaultException ex)
        {

        }
        catch (Exception ex)
        {
        }
        finally
        {
            lstCongifTaxVal = null;
            enObjConfigTaxVal = null;
            trc = null;
        }
    }


    #endregion


    protected void GetTaxPer()
    {
        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {


            objTaxVal.Action = "TXT";
            objTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);

            objTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);
            objTaxVal.TaxValDtlsId = Convert.ToInt32(ddlTaxType.SelectedValue);
            //gvTaxValue.DataSource = null;
            //gvTaxValue.DataBind();
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                lstTaxVal = proxy.ViewConfigTaxValue(objTaxVal);
            }

            if (lstTaxVal.Count > 0)
            {
                hdnTaxInPer.Value = lstTaxVal[0].TaxInPercnt.ToString();
            }
        }
        catch (Exception ex)
        {

        }
        finally
        {
            objTaxVal = null;
            lstTaxVal = null;
        }
    }
    protected void ddlTaxType_SelectedIndexChanged(object sender, EventArgs e)
    {

        GetTaxPer();

        if (ddlTaxType.SelectedValue != "0")
        {
            FillTaxDetails();
            gvTaxValue.Visible = true;

            if (chkViewHistory.Checked)
            {
                FillHistory();
                gvHistory.Visible = true;
                lblViewHistory.Visible = true;
                // GridViewCellMerge();
            }
            else
            {

                gvHistory.DataSource = null;
                gvHistory.DataBind();
                gvHistory.Visible = false;
                lblViewHistory.Visible = false;
            }
        }
        else
        {
            gvTaxValue.Visible = false;
            gvHistory.Visible = false;
            lblViewHistory.Visible = false;
            chkViewHistory.Checked = false;
        }
    }
    /// <summary>
    /// Filling History
    /// </summary>
    protected void FillHistory()
    {
        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {

            objTaxVal.Action = "HST";
            objTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);
            objTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);
            objTaxVal.TaxValDtlsId = Convert.ToInt32(ddlTaxType.SelectedValue);

            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                lstTaxVal = proxy.ViewConfigTaxValue(objTaxVal);
            }

            gvHistory.DataSource = lstTaxVal;
            gvHistory.DataBind();

            if (gvHistory.Rows.Count == 0)
            {
                chkViewHistory.Enabled = false;
            }
            else
            {
                chkViewHistory.Enabled = true;
            }





        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objTaxVal = null;
            lstTaxVal = null;
        }


    }
    protected void ddRevenueitem_SelectedIndexChanged(object sender, EventArgs e)
    {




        //FillTaxDetails();
        FillSubTax();
        ddlTaxType_SelectedIndexChanged(ddlTaxType, e);

        //if (gvTaxValue.Rows.Count == 0)
        //{
        //    chkViewHistory.Enabled = false;
        //}
        //else
        //{
        //    chkViewHistory.Enabled = true;
        //}

    }

    protected void grdTaxType_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        if (ViewState["CurrentListPrice"] != null)
        {
            ClearFileds();
            List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
            try
            {
                lstTaxVal = (List<ConfigTaxVal>)ViewState["CurrentListPrice"];
                lstTaxVal.RemoveAt(e.RowIndex);
                ViewState["CurrentListPrice"] = lstTaxVal;
                grdTaxType.DataSource = lstTaxVal;
                grdTaxType.DataBind();

                if (grdTaxType.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddmore.Text = "Add More";
                    grdTaxType.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddmore.Text = "Add";
                    grdTaxType.Focus();
                }
                //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
            }
            catch { lstTaxVal = null; }
            finally { lstTaxVal = null; }
        }
    }

    protected void FillSubTax()
    {
        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {

            objTaxVal.Action = "TXT";
            objTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);

            objTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);
            //gvTaxValue.DataSource = null;
            //gvTaxValue.DataBind();
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                lstTaxVal = proxy.ViewConfigTaxValue(objTaxVal);
            }

            if (lstTaxVal.Count > 0)
            {

                ddlTaxType.DataSource = lstTaxVal;
                ddlTaxType.DataTextField = "TaxType";
                ddlTaxType.DataValueField = "TaxValDtlsId";
                ddlTaxType.DataBind();
                ddlTaxType.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlTaxType.Enabled = true;


            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objTaxVal = null;
            lstTaxVal = null;
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset the page?'))window.location='entryConfigSubTaxValuee.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }

    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        try
        {
            AddPrice();

        }
        catch { }
        finally { }
    }
    protected void chkViewHistory_CheckedChanged(object sender, EventArgs e)
    {
        if (chkViewHistory.Checked)
        {
            FillHistory();
            gvHistory.Visible = true;
            lblViewHistory.Visible = true;
            //GridViewCellMerge();
        }
        else
        {

            gvHistory.DataSource = null;
            gvHistory.DataBind();
            gvHistory.Visible = false;

            lblViewHistory.Visible = false;
        }
    }
    private string ValidateControls()
    {
        if (ddRevenueHead.SelectedValue == "0")
        {
            return ddRevenueHead.ClientID + ";Please select Revenue Head!";
        }
        //else if (ddRevenueitem.SelectedValue == "0")
        //{
        //    return ddRevenueitem.ClientID + ";Please select Revenue Item !";
        //}
        else if (ddlTaxType.SelectedValue == "0")
        {
            return ddlTaxType.ClientID + ";Please select Tax Type !";
        }
        else if (grdTaxType.Rows.Count == 0)
        {
            return grdTaxType.ClientID + ";Please enter at least one Sub Tax Type !";
        }
        return "1";
    }
    public void AddConfigTaxValue()
    {
        List<ConfigTaxVal> lstConfigTaxVal = new List<ConfigTaxVal>();
        ConfigTaxVal enObjConfigTaxVal = new ConfigTaxVal();
        string strMessage = string.Empty;


        try
        {
            if ((strMessage = ValidateControls()) == "1")
            {
                using (trc = new TaxRevenueClient())
                {
                    if (hdnId.Value == "0")
                    {
                        enObjConfigTaxVal.Action = "SA";
                        //enObjConfigComm.AuthorityType = Convert.ToInt32(ddAuthorityType.SelectedValue);
                        enObjConfigTaxVal.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        enObjConfigTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);
                        enObjConfigTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);
                        enObjConfigTaxVal.TaxValDtlsId = Convert.ToInt32(ddlTaxType.SelectedValue);
                        lstConfigTaxVal = (List<ConfigTaxVal>)ViewState["CurrentListPrice"];
                        enObjConfigTaxVal.Tax_Val_XML = lstConfigTaxVal;
                        strMessage = trc.AddConfigTaxValue(enObjConfigTaxVal);

                        if (Convert.ToDecimal(hdnTaxInPer.Value) == Convert.ToDecimal(lstConfigTaxVal.Sum(x => x.TaxInPercnt)))
                        {
                            strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMessage));
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='entryConfigSubTaxValuee.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                            grdTaxType.DataSource = null;
                            grdTaxType.DataBind();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Sub tax type tax summation should be equal to selected tax type tax');", true);
                            return;
                        }

                    }
                    //else
                    //{
                    //    enObjConfigTaxVal.Action = "U";
                    //    //enObjConfigComm.AuthorityType = Convert.ToInt32(ddAuthorityType.SelectedValue);
                    //    enObjConfigTaxVal.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    //    enObjConfigTaxVal.TaxTypeId = Convert.ToInt32(ddTaxType.SelectedValue);
                    //    enObjConfigTaxVal.PriceFrom = decimal.Parse(txtPriceFrom.Text);
                    //    enObjConfigTaxVal.PriceTo = decimal.Parse(txtPriceTo.Text);
                    //    enObjConfigTaxVal.TaxInPercnt = decimal.Parse(txtPriceTo.Text);
                    //    lstConfigTaxVal.Add(enObjConfigTaxVal);
                    //    enObjConfigTaxVal.Tax_Val_XML = lstConfigTaxVal;
                    //    strMessage = trc.AddConfigTaxValue(enObjConfigTaxVal);
                    //    strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMessage));
                    //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='entryConfigTaxValue.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    //    //ResetControls();

                    //}
                }
            }
            else
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", strMessage.Split(';')[0] + ".focus();alert('" + strMessage.Split(';')[1] + "');window.location='entryConfigSubTaxValuee.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            lstConfigTaxVal = null;
            enObjConfigTaxVal = null;

            trc = null;
            strMessage = null;

        }

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddConfigTaxValue();
    }
}