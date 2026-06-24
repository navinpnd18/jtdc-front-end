using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using TaxRevenue;

public partial class entryConfigTaxPercentage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {


        if (!Page.IsPostBack)
        {
            Form.DefaultFocus = ddRevenueHead.ClientID;
            Form.DefaultButton = btnSubmit.UniqueID;
            txtEffectiveFrom.Attributes.Add("readonly", "readonly");
            SetInitialRow();
            GetRevenueHead();
            if (gvTaxValue.Rows.Count == 0)
            {
                chkViewHistory.Enabled = false;
            }
            else
            {
                chkViewHistory.Enabled = true;
            }

        }

    }
    private string ValidateControls()
    {
        if (ddRevenueHead.SelectedIndex == 0)
        {
            return ddRevenueHead.ClientID + ";Please select Revenue Head!";
        }
        else if (ddRevenueitem.SelectedIndex == 0 && ddRevenueitem.Items.Count > 1)
        {
            return ddRevenueitem.ClientID + ";Please select Revenue Item !";
        }
        else if (gvTaxValue.Rows.Count == 0)
        {
            return gvTaxValue.ClientID + ";Please enter at least one Detail !";
        }
        return "1";
    }
    double outVar;
    private string ValidateTaxDtls()
    {


        if (ddTaxType.SelectedValue == "0")
        {
            return ddTaxType.ClientID + ";Please select tax type!";
        }
        if (txtPriceFrom.Text.Trim() == string.Empty)
        {
            return txtPriceFrom.ClientID + ";Please enter Price From!";
        }
        if (txtPriceTo.Text.Trim() == string.Empty)
        {
            return txtPriceTo.ClientID + ";Please enter Price To!";
        }
        if (txtPriceFrom.Text.Trim() == "0.00")
        {
            return txtPriceFrom.ClientID + ";Please enter Price From!";
        }
        if (txtPriceTo.Text.Trim() == "0.00")
        {
            return txtPriceTo.ClientID + ";Please enter Price To!";
        }
        if (double.TryParse(txtPriceFrom.Text, out outVar) == false)
        {
            return txtPriceFrom.ClientID + ";Price From is not a valid price!";
        }
        if (double.TryParse(txtPriceTo.Text, out outVar) == false)
        {
            return txtPriceTo.ClientID + ";Price To is not a valid price!";
        }
        if (decimal.Parse(txtPriceFrom.Text) > decimal.Parse(txtPriceFrom.Text))
        {
            return txtPriceFrom.ClientID + ";Please enter valid price range!";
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
            return txtEffectiveFrom.ClientID + ";Please enter effective time!";
        }

        else
        {
            if (CommonHelper.ValidateTextbox_First_Char(txtEffectiveFrom, "effective time") != "PASS")
            {
                return txtEffectiveFrom.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtEffectiveFrom, "effective time");
            }

        }






        return "1";
    }




    protected void ClearFileds()
    {
        ddTaxType.SelectedIndex = 0;
        txtPriceFrom.Text = "0.00";
        txtPriceTo.Text = "0.00";
        txtTax.Text = "0.00";
        txtEffectiveFrom.Text = string.Empty;
    }

    private void SetInitialRow()
    {
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {

            ViewState["CurrentList"] = lstTaxVal;
            gvTaxValue.DataSource = lstTaxVal;
            gvTaxValue.DataBind();

        }
        catch { }
        finally { lstTaxVal = null; }
    }



    private List<ConfigTaxVal> GetTaxDetails()
    {
        List<ConfigTaxVal> lstTaxDtls = new List<ConfigTaxVal>();
        ConfigTaxVal ct = null;
        try
        {
            foreach (GridViewRow gr in gvTaxValue.Rows)
            {
                ct = new ConfigTaxVal();
                if (Convert.ToInt32(((HiddenField)gr.FindControl("hdnTaxValDtlsId")).Value) == 0)
                {
                    //ct.TaxValMastId = Convert.ToInt32(((HiddenField)gr.FindControl("hdnTaxValMastId")).Value);
                    ct.TaxValDtlsId = Convert.ToInt32(((HiddenField)gr.FindControl("hdnTaxValDtlsId")).Value);
                    ct.TaxConfigId = Convert.ToInt32(((HiddenField)gr.FindControl("hdnTaxConfigID")).Value);
                    ct.TaxType = ((HiddenField)gr.FindControl("hdnTaxType")).Value;
                    ct.TaxTypeId = Convert.ToInt32(((HiddenField)gr.FindControl("hdnTaxTypeId")).Value);
                    ct.PriceFrom = Convert.ToDecimal(((HiddenField)gr.FindControl("hdnPriceFrom")).Value);
                    ct.PriceTo = Convert.ToDecimal(((HiddenField)gr.FindControl("hdnPriceTo")).Value);
                    ct.TaxInPercnt = Convert.ToDecimal(((HiddenField)gr.FindControl("hdnTaxInPercnt")).Value);
                    ct.EffectiveFrom = ((TextBox)gr.FindControl("txtEffectiveFrom")).Text;
                    ct.TaxValDtlsId = Convert.ToInt32(((HiddenField)gr.FindControl("hdnTaxValDtlsId")).Value);
                    lstTaxDtls.Add(ct);
                }
            }

        }
        catch (Exception ex)
        {
        }
        finally
        {
            ct = null;
        }
        return lstTaxDtls;

    }

    private void GetTaxConfig()
    {
        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {

            objTaxVal.Action = "TT";
            objTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);


            objTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                lstTaxVal = proxy.ViewConfigTaxValue(objTaxVal);
            }
            if (lstTaxVal.Count > 0)
            {

                ddTaxType.DataSource = lstTaxVal;
                ddTaxType.DataTextField = "TaxType";
                ddTaxType.DataValueField = "TaxTypeId";
                ddTaxType.DataBind();
                ddTaxType.Items.Insert(0, new ListItem("--Select", "0"));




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
    /// <summary>
    /// Filling History
    /// </summary>
    protected void FillHistory()
    {
        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {

            objTaxVal.Action = "HI";
            objTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);

            objTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);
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
    protected void FillTaxDetails()
    {
        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {

            objTaxVal.Action = "TD";
            objTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);

            objTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);
            gvTaxValue.DataSource = null;
            gvTaxValue.DataBind();
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                lstTaxVal = proxy.ViewConfigTaxValue(objTaxVal);
            }

            if (lstTaxVal.Count > 0)
            {
                if (lstTaxVal[0].Status > 0)
                {
                    ViewState["CurrentList"] = lstTaxVal;
                    gvTaxValue.DataSource = lstTaxVal;
                    gvTaxValue.DataBind();

                }
                else if (lstTaxVal[0].Status == 0)
                {
                    ddRevenueitem.DataSource = lstTaxVal;
                    ddRevenueitem.DataTextField = "RevHeadItem";
                    ddRevenueitem.DataValueField = "RevHeadItemId";
                    ddRevenueitem.DataBind();
                    ddRevenueitem.Items.Insert(0, new ListItem("--Select", "0"));
                    ddRevenueitem.Enabled = true;


                }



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
    private string ValidateGrid()
    {
        List<ConfigTaxVal> li = (List<ConfigTaxVal>)ViewState["CurrentList"];
        var v = li.Where(x => x.TaxTypeId == Convert.ToInt32(ddTaxType.SelectedValue) && x.PriceFrom == Convert.ToDecimal(txtPriceFrom.Text) && x.PriceTo == Convert.ToDecimal(txtPriceTo.Text) && x.TaxInPercnt == Convert.ToDecimal(txtTax.Text) && x.EffectiveFrom == txtEffectiveFrom.Text).Select(x => x.TaxTypeId).Count();
        if (v > 0)
        {
            return ddRevenueitem.ClientID + "; Duplicate Entry !";
        }


        return "1";
    }

    private void AddTaxValDtls()
    {
        string strRetval = string.Empty;
        string message = string.Empty;
        ConfigTaxVal objTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {
            if ((strRetval = ValidateTaxDtls()) == "1")
            {
                if (ViewState["CurrentList"] != null)
                {
                    lstTaxVal = (List<ConfigTaxVal>)ViewState["CurrentList"];
                    //objTaxVal.TaxTypeId= Convert.ToInt32(hdnDetailID.Value);
                    objTaxVal.EffectiveFrom = txtEffectiveFrom.Text;
                    objTaxVal.TaxTypeId = Convert.ToInt32(ddTaxType.SelectedValue);
                    objTaxVal.TaxType = ddTaxType.SelectedItem.Text;
                    objTaxVal.PriceFrom = Convert.ToDecimal(txtPriceFrom.Text);
                    objTaxVal.PriceTo = Convert.ToDecimal(txtPriceTo.Text);
                    objTaxVal.TaxInPercnt = Convert.ToDecimal(txtTax.Text);

                    if (btnAddmore.Text == "Add More")
                    {
                        lstTaxVal.Add(objTaxVal);
                        ClearFileds();
                    }
                    else
                    {
                        if (ViewState["UpdateRowIndex"] != null)
                        {
                            lstTaxVal = (List<ConfigTaxVal>)ViewState["CurrentList"];

                            lstTaxVal.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                            lstTaxVal.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objTaxVal);
                            ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                            ClearFileds();
                        }
                    }
                    ViewState["CurrentList"] = lstTaxVal;
                    gvTaxValue.DataSource = lstTaxVal;
                    gvTaxValue.DataBind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Photo.", true);
                }
            }
            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }
        }
        catch { lstTaxVal = null; objTaxVal = null; }
        finally { lstTaxVal = null; objTaxVal = null; }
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
    public void AddConfigTaxValue()
    {
        List<ConfigTaxVal> lstConfigTaxVal = new List<ConfigTaxVal>();
        ConfigTaxVal enObjConfigTaxVal = new ConfigTaxVal();
        string strMessage = string.Empty;


        try
        {
            if ((strMessage = ValidateControls()) == "1")
            {
                using (TaxRevenueClient loTaxRevenueClient = new TaxRevenueClient())
                {
                    if (hdnId.Value == "0")
                    {
                        enObjConfigTaxVal.Action = "A";
                        //enObjConfigComm.AuthorityType = Convert.ToInt32(ddAuthorityType.SelectedValue);
                        enObjConfigTaxVal.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        enObjConfigTaxVal.RevHeadId = Convert.ToInt32(ddRevenueHead.SelectedValue);
                        enObjConfigTaxVal.RevHeadItemId = Convert.ToInt32(ddRevenueitem.SelectedValue);
                        enObjConfigTaxVal.EffectiveFrom = txtEffectiveFrom.Text;

                        lstConfigTaxVal = GetTaxDetails();
                        enObjConfigTaxVal.Tax_Val_XML = lstConfigTaxVal;
                        strMessage = loTaxRevenueClient.AddConfigTaxValue(enObjConfigTaxVal);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMessage));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='entryConfigTaxValue.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);


                    }
                    else
                    {
                        enObjConfigTaxVal.Action = "U";
                        //enObjConfigComm.AuthorityType = Convert.ToInt32(ddAuthorityType.SelectedValue);
                        enObjConfigTaxVal.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        enObjConfigTaxVal.TaxTypeId = Convert.ToInt32(ddTaxType.SelectedValue);
                        enObjConfigTaxVal.PriceFrom = decimal.Parse(txtPriceFrom.Text);
                        enObjConfigTaxVal.PriceTo = decimal.Parse(txtPriceTo.Text);
                        enObjConfigTaxVal.TaxInPercnt = decimal.Parse(txtPriceTo.Text);
                        lstConfigTaxVal.Add(enObjConfigTaxVal);
                        enObjConfigTaxVal.Tax_Val_XML = lstConfigTaxVal;
                        strMessage = loTaxRevenueClient.AddConfigTaxValue(enObjConfigTaxVal);
                        strMessage = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMessage));
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strMessage + "');window.location='entryConfigTaxValue.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        //ResetControls();

                    }
                }
            }
            else
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", strMessage.Split(';')[0] + ".focus();alert('" + strMessage.Split(';')[1] + "');window.location='entryConfigTaxValue.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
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

            strMessage = null;

        }

    }


    public void GridViewCellMerge()
    {
        for (int i = gvHistory.Rows.Count - 1; i > 0; i--)
        {
            GridViewRow row = gvHistory.Rows[i];
            GridViewRow previousRow = gvHistory.Rows[i - 1];
            for (int j = 0; j < 3; j++)
            {
                if (row.Cells[j].Text == previousRow.Cells[j].Text && j == 1)
                {
                    if (previousRow.Cells[j].RowSpan == 0)
                    {
                        if (row.Cells[j].RowSpan == 0)
                        {
                            previousRow.Cells[j].RowSpan += 2;
                        }
                        else
                        {
                            previousRow.Cells[j].RowSpan = row.Cells[j].RowSpan + 1;
                        }
                        row.Cells[j].Visible = false;
                    }
                }

                if (j > 1)
                {
                    if (row.Cells[j].Text == previousRow.Cells[j].Text && row.Cells[j - 1].Text == previousRow.Cells[j - 1].Text && j == 2)
                    {
                        if (previousRow.Cells[j].RowSpan == 0)
                        {
                            if (row.Cells[j].RowSpan == 0)
                            {
                                previousRow.Cells[j].RowSpan += 2;
                            }
                            else
                            {
                                previousRow.Cells[j].RowSpan = row.Cells[j].RowSpan + 1;
                            }
                            row.Cells[j].Visible = false;
                        }
                    }
                }
            }

        }

    }

    protected void gvTaxValue_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        if (ViewState["CurrentList"] != null)
        {
            ClearFileds();


            List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
            try
            {
                lstTaxVal = (List<ConfigTaxVal>)ViewState["CurrentList"];
                lstTaxVal.RemoveAt(e.RowIndex);
                ViewState["CurrentList"] = lstTaxVal;
                gvTaxValue.DataSource = lstTaxVal;
                gvTaxValue.DataBind();
                ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
            }
            catch { }
            finally { lstTaxVal = null; }
        }
    }

    protected void gvTaxValue_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {

        ConfigTaxVal enObjTaxVal = new ConfigTaxVal();
        List<ConfigTaxVal> lstTaxVal = new List<ConfigTaxVal>();
        try
        {
            ClearFileds();
            if (ViewState["CurrentList"] != null)
            {
                ViewState["UpdateRowIndex"] = e.RowIndex;
                lstTaxVal = (List<ConfigTaxVal>)ViewState["CurrentList"];
                ddTaxType.SelectedValue = ((HiddenField)(gvTaxValue.Rows[e.RowIndex].FindControl("hdnBeforeDays"))).Value.ToString() == "0" ? "0" : ((HiddenField)(gvTaxValue.Rows[e.RowIndex].FindControl("hdnBeforeDays"))).Value.ToString();

            }
        }
        catch { lstTaxVal = null; }
        finally { lstTaxVal = null; }
    }

    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        try
        {
            string msg = string.Empty;
            if ((msg = ValidateGrid()) == "1")
            {
                AddTaxValDtls();
            }
            else
            {
                string[] outValues = msg.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }

        }
        catch { }
        finally { }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddConfigTaxValue();
    }

    protected void ddRevenueHead_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddRevenueitem.Items.Clear();
        chkViewHistory.Checked = false;
        ddRevenueitem.Enabled = false;

        ddRevenueitem.Items.Insert(0, new ListItem("--Select", "0"));
        gvTaxValue.DataSource = null;
        gvTaxValue.DataBind();
        GetTaxConfig();
        FillTaxDetails();

        if (chkViewHistory.Checked)
        {
            FillHistory();
            gvHistory.Visible = true;
            lblViewHistory.Visible = true;
            GridViewCellMerge();
        }
        else
        {

            gvHistory.DataSource = null;
            gvHistory.DataBind();
            gvHistory.Visible = false;

            lblViewHistory.Visible = false;
        }
        if (gvTaxValue.Rows.Count == 0)
        {
            chkViewHistory.Enabled = false;
        }
        else
        {
            chkViewHistory.Enabled = true;
        }
    }

    protected void ddRevenueitem_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkViewHistory.Checked = false;


        FillTaxDetails();
        if (chkViewHistory.Checked)
        {
            FillHistory();
            gvHistory.Visible = true;
            lblViewHistory.Visible = true;
            GridViewCellMerge();
        }
        else
        {

            gvHistory.DataSource = null;
            gvHistory.DataBind();
            gvHistory.Visible = false;

            lblViewHistory.Visible = false;
        }
        if (gvTaxValue.Rows.Count == 0)
        {
            chkViewHistory.Enabled = false;
        }
        else
        {
            chkViewHistory.Enabled = true;
        }

    }

    protected void ddTaxType_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void gvTaxValue_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (Convert.ToInt32(((HiddenField)e.Row.FindControl("hdnTaxValDtlsId")).Value) == 0)
            {
                e.Row.BackColor = System.Drawing.Color.AliceBlue;
                ((LinkButton)e.Row.FindControl("imgbtnDelete")).Visible = true;


            }
            else
            {
                ((LinkButton)e.Row.FindControl("imgbtnDelete")).Visible = false;
            }


            ((TextBox)e.Row.FindControl("txtEffectiveFrom")).Enabled = false;


            ((TextBox)e.Row.FindControl("txtEffectiveFrom")).Attributes.Add("readonly", "readonly");

        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset the page?'))window.location='entryConfigTaxValue.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }

    protected void chkViewHistory_CheckedChanged(object sender, EventArgs e)
    {
        if (chkViewHistory.Checked)
        {
            FillHistory();
            gvHistory.Visible = true;
            lblViewHistory.Visible = true;
            GridViewCellMerge();
        }
        else
        {

            gvHistory.DataSource = null;
            gvHistory.DataBind();
            gvHistory.Visible = false;

            lblViewHistory.Visible = false;
        }
    }


}
