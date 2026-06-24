using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using TaxRevenue;

public partial class configCommission : System.Web.UI.Page
{
    #region "Declaration"
    string strMsg = string.Empty;
    string message = string.Empty;
    List<GenerateCommissionXMLDetails> objGnrtConfigXMLDtls = new List<GenerateCommissionXMLDetails>();
    GenerateCommissionXMLDetails objGnrtConfigXML = new GenerateCommissionXMLDetails();
    #endregion
    #region "Page Load Event"
    protected void Page_Load(object sender, EventArgs e)
    {
        // ManageGrid();
        if (!IsPostBack)
        {
            FillDropDown();
            if (Request.QueryString["ddlAgntTyp"] != null)
            {
                if (ddlProperty.Items.FindByValue(Server.UrlDecode(Request.QueryString["ddlAgntTyp"].ToString())) == null)
                {
                    ddlProperty.SelectedValue = "0";
                }
                else
                {
                    ddlProperty.Items.FindByValue(Server.UrlDecode(Request.QueryString["ddlAgntTyp"].ToString())).Selected = true;
                }
                ddlProperty.Enabled = false;
                lblShowText.Visible = false;
                //FillGridview(0);
                btnSubmit.Text = "Update";
                btnReset.Text = "Cancel";
            }
            else
            {
                lblShowText.Text = "Please Select a Authority Type to View Commission/Share Details ";
                divViewSrvcDtls.Visible = false;
            }

        }
    }
    #endregion
    #region "Fill DropDown List"
    protected void FillDropDown()
    {
        try
        {
            FillList loFillList = new FillList
            {
                FrstConditionId = 1
            };
            CommonHelper.PopulateList("P", ddlProperty, loFillList);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Authority Type DropDown Selected Index Changed Event"
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
            if (ddlProperty.SelectedValue == "0")
            {
                lblShowText.Visible = true;
                divViewSrvcDtls.Visible = false;
                grdConfigComison.DataSource = null;
                grdConfigComison.DataBind();
            }
            else
            {
                lblShowText.Visible = false;
                divViewSrvcDtls.Visible = true;
                FillGridview(false);
                //if (Request.QueryString["ComsnConfigId"] != null)
                //{
                //    FillGridview(true);
                //}
                //else
                //{
                //    FillGridview(false);
                //}
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Fill Service Information Details"
    protected void FillGridview(bool fbIsUpdate)
    {
        grdConfigComison.DataSource = null;
        grdConfigComison.DataBind();
        btnSubmit.Visible = false;
        btnReset.Visible = false;
        if (Convert.ToInt16(ddlProperty.SelectedValue) > 0 && ddlFinacialYr.SelectedIndex > 0)
        {
            List<ConfigCommission> objLst = new List<ConfigCommission>();
            ConfigCommission objConfigComs = new ConfigCommission();
            try
            {
                if (fbIsUpdate)
                {
                    objConfigComs.Action = "V";
                    objConfigComs.CommissionEntityTypeId = Convert.ToInt32(ddlProperty.SelectedValue);
                }
                else
                {
                    objConfigComs.Action = "V";
                    objConfigComs.CommissionEntityTypeId = Convert.ToInt32(ddlProperty.SelectedValue);
                    objConfigComs.CommissionConfigId = 0;
                    objConfigComs.Year = Convert.ToInt32(ddlFinacialYr.SelectedValue); ;
                }
                //objConfigComs.CommissionEntityTypeId = Convert.ToInt32(ddlProperty.SelectedValue);
                using (TaxRevenueClient proxy = new TaxRevenueClient())
                {
                    objLst = proxy.ViewConfigCommission(objConfigComs);
                }
                grdConfigComison.DataSource = objLst;
                grdConfigComison.DataBind();
                // ManageGrid();
                if (grdConfigComison.Rows.Count > 0)
                {
                    for (int i = 0; i < grdConfigComison.Rows.Count; i++)
                    {
                        int liConfgId = Convert.ToInt32(grdConfigComison.DataKeys[i].Value.ToString());
                        if (liConfgId > 0)
                        {
                            btnSubmit.Visible = false;
                            btnReset.Visible = false;
                        }
                        else
                        {
                            btnSubmit.Visible = true;
                            btnReset.Visible = true;
                        }
                        break;
                    }
                }
                else
                {
                    btnSubmit.Visible = false;
                    btnReset.Visible = false;
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLst = null;
                objConfigComs = null;
            }
        }
    }
    #endregion
    #region "GridView RowData Bound Event"
    protected void grdConfigComison_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            CheckBox chkSelectAll = (CheckBox)e.Row.FindControl("chkSelectAll");
            chkSelectAll.CheckedChanged += new EventHandler(chkSelectAll_CheckedChanged);
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chkSelectSingle = (CheckBox)e.Row.FindControl("chkSelectSingle");
            chkSelectSingle.CheckedChanged += new EventHandler(chkSelectSingle_CheckedChanged);
        }
    }
    #endregion
    #region "Manage GridView"
    protected void ManageGrid()
    {
        foreach (GridViewRow rw in grdConfigComison.Rows)
        {
            TextBox txtEffectiveFrom = (TextBox)rw.FindControl("txtEffectiveFrom");
            CheckBox chkSelectSingle = (CheckBox)rw.FindControl("chkSelectSingle");
            //txtEffectiveFrom.Attributes.Add("readonly", "readonly");
            //if (Request.QueryString["ComsnConfigId"] != null)
            //{
            //    //txtEffectiveFrom.Enabled = false;
            //}
            //else
            //{
            if (chkSelectSingle.Checked)
            {
                txtEffectiveFrom.Enabled = true;
            }
            else
            {
                txtEffectiveFrom.Enabled = false;
            }
            //}

        }
    }
    #endregion
    #region "GridView Row CheckBox CheckedChange Event"
    protected void chkSelectSingle_CheckedChanged(object sender, EventArgs e)
    {
        ManageGrid();
    }
    #endregion
    #region "GridView Header CheckBox CheckedChange Event"
    protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        ManageGrid();
    }
    #endregion
    #region "Submit Button Click Event"
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        ConfigCommission objConfigComs = new ConfigCommission();
        try
        {
            if (Request.QueryString["ComsnConfigId"] != null)
            {
                objConfigComs.Action = "U";
                objConfigComs.CommissionConfigId = Convert.ToInt32(Request.QueryString["ComsnConfigId"].ToString());
            }
            else
            {
                objConfigComs.Action = "A";
                objConfigComs.CommissionConfigId = 0;
            }
            objConfigComs.CommissionEntityTypeId = Convert.ToInt32(ddlProperty.SelectedValue);
            objConfigComs.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            objConfigComs.CommissionConfigDetails = CommonHelper.SerializeToXMLString(ConvertToList());
            using (TaxRevenueClient proxy = new TaxRevenueClient())
            {
                strMsg = proxy.MngConfigCommission(objConfigComs);
            }
            message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
            if (strMsg == "650" || strMsg == "651" || strMsg == "652" || strMsg == "9")
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');", true);
            }
            else if (strMsg == "1")
            {

                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='configCommission.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
            }
            else if (strMsg == "2")
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='viewConfigCommission.aspx?ComsnConfigId=" + Server.UrlDecode(Request.QueryString["ComsnConfigId"].ToString()) + "&ddlAgntTyp=" + Server.UrlDecode(Request.QueryString["ddlAgntTyp"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
            }
            else
            {
                if (Request.QueryString["ComsnConfigId"] != null)
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='viewConfigCommission.aspx?ComsnConfigId=" + Server.UrlDecode(Request.QueryString["ComsnConfigId"].ToString()) + "&ddlAgntTyp=" + Server.UrlDecode(Request.QueryString["ddlAgntTyp"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + message + "');window.location.href='configCommission.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
                }
            }

        }
        catch (FaultException ex)
        {
            //objProperty = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }

        finally
        {
            objConfigComs = null;
        }
    }
    #endregion
    #region "Reset Button Click Event"
    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["ComsnConfigId"] != null)
        {
            Response.Redirect("viewConfigCommission.aspx?ComsnConfigId=" + Server.UrlDecode(Request.QueryString["ComsnConfigId"].ToString()) + "&ddlAgntTyp=" + Server.UrlDecode(Request.QueryString["ddlAgntTyp"].ToString()) + "&PgIndx=" + Request.QueryString["PgIndx"].ToString() + "&PgSize=" + Request.QueryString["PgSize"].ToString() + "&linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
        else
        {
            Response.Redirect("configCommission.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "");
        }
    }
    #endregion
    #region "Convert To List function"
    private List<GenerateCommissionXMLDetails> ConvertToList()
    {
        foreach (GridViewRow rw in grdConfigComison.Rows)
        {
            TextBox txtComison = (TextBox)rw.FindControl("txtComison");
            TextBox txtEffectiveFrom = (TextBox)rw.FindControl("txtEffectiveFrom");
            TextBox EffectTo = (TextBox)rw.FindControl("txtEffectTo");
            Label lblServiceId = (Label)rw.FindControl("lblServiceId");
            //CheckBox chkSelectSingle = (CheckBox)rw.FindControl("chkSelectSingle");
            //if (chkSelectSingle.Checked)
            //{
            objGnrtConfigXML = new GenerateCommissionXMLDetails();
            objGnrtConfigXML.ServiceTypId = Convert.ToInt32(lblServiceId.Text);
            objGnrtConfigXML.CommissionPercentage = Convert.ToDecimal(txtComison.Text.Trim());
            objGnrtConfigXML.EffectFromDate = Convert.ToDateTime(txtEffectiveFrom.Text.Trim());
            objGnrtConfigXML.EffectFrom = Convert.ToString(EffectTo.Text.Trim());
            objGnrtConfigXML.DetailsId = Convert.ToInt32(ddlFinacialYr.SelectedValue);
            objGnrtConfigXMLDtls.Add(objGnrtConfigXML);
            //}

        }
        return objGnrtConfigXMLDtls;
    }
    #endregion
}
