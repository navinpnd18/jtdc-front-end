using PropertyManagement;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
using Newtonsoft.Json;
using CommonService;

public partial class PropertyMgmt_LeasedPropertyDtl : System.Web.UI.Page
{
        string msQry = String.Empty, fsCondition = String.Empty;
        int rowIndex = 0;
        public int miAppid { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillHotels();
            ViewState["AppId"] = 0;
            if (Request.QueryString["inPropertyId"] != null)
            {
                GetLeaseLicncsDtlsById(Convert.ToInt32(Server.UrlDecode(Request.QueryString["inPropertyId"].ToString())));
                this.btnSubmit.Text = "Update";
                this.btnReset.Text = "Cancel";
            }
            else
            {
                this.btnSubmit.Text = "Submit";
                this.btnReset.Text = "Reset";
            }
        }
    }
    private void GetLeaseLicncsDtlsById(int intDtlsId)
    {

        try
        {
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                var loResult = proxy.GetLeasedPropertyDtlsByPropertyId(Convert.ToInt32(Server.UrlDecode(Request.QueryString["inPropertyId"])));

                if (loResult.LeasedPropertyModel != null)
                {

                    ddlHotel.Items.FindByValue(loResult.LeasedPropertyModel.inProperty.ToString()).Selected = true;
                    ddlHotel.Enabled = false;
                    txtAgreementFrom.Text = Convert.ToDateTime(loResult.LeasedPropertyModel.dtAgreementFrom).ToString("dd-MMM-yyyy");
                    txtAgreementTo.Text = Convert.ToDateTime(loResult.LeasedPropertyModel.dtAgreementTo).ToString("dd-MMM-yyyy");
                    txtLicenseHolder.Text = loResult.LeasedPropertyModel.stLicenceHolder;
                    txtAllotmentYr.Text = loResult.LeasedPropertyModel.inAllotmentYr.ToString();
                    txtAnnualLicenseFee_agreement.Text = loResult.LeasedPropertyModel.dcAnnualLicenseFee_agreement.ToString();
                    ddlFreq.SelectedItem.Text = loResult.LeasedPropertyModel.stFreqPayments;
                    txtPerformanceSecurity.Text = loResult.LeasedPropertyModel.stPerformanceSecurity;
                    ddlAlrtBfrDays.SelectedValue =  loResult.LeasedPropertyModel.inAlertDays.ToString();
                    txtAnnualIncrement.Text = loResult.LeasedPropertyModel.stAnnualIncrement;
                    chkAutoAlert.Checked = loResult.LeasedPropertyModel.bitAutoAlert;
                }
                if (loResult.Schedule != null)
                {
                    gvSchedule.DataSource = loResult.Schedule;
                    ViewState["CurrentList"] = JsonConvert.SerializeObject(loResult.Schedule);
                    gvSchedule.DataBind();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

    }
    protected void FillHotels()
    {
        try
        {
            FillList objFillLst = new FillList();
            objFillLst.FrstConditionId = 2;
            CommonHelper.PopulateList("P", ddlHotel, objFillLst);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        //finally
        //{
        //    //objFillLst = null;
        //}
    }
    protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("/DashBoard.aspx");
        }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string strMsg = null;
            if (ViewState["CurrentList"] == null)
            {
                return;
            }
            using (PropertyManageBLClient loPropertyManageBLClient = new PropertyManageBLClient())
            {
                LeasedPropertyModel loLeasedPropertyModel = new LeasedPropertyModel
                {
                    inProperty = Convert.ToInt16(ddlHotel.SelectedValue),
                    stLicenceHolder = txtLicenseHolder.Text,
                    inAllotmentYr = Convert.ToInt16(txtAllotmentYr.Text),
                    dtAgreementFrom = Convert.ToDateTime(txtAgreementFrom.Text),
                    dtAgreementTo = Convert.ToDateTime(txtAgreementTo.Text),
                    dcAnnualLicenseFee_agreement = Convert.ToDecimal(txtAnnualLicenseFee_agreement.Text),
                    stFreqPayments = ddlFreq.SelectedItem.Text,
                    stAnnualIncrement = txtAnnualIncrement.Text,
                    stPerformanceSecurity = txtPerformanceSecurity.Text,
                    bitAutoAlert = chkAutoAlert.Checked,
                    inAlertDays = Convert.ToInt32(ddlAlrtBfrDays.SelectedValue),
                    inCby = Convert.ToInt32(Session["UserId"].ToString()),
                    foSchedule = JsonConvert.DeserializeObject<List<LeasedPropertyModel.Schedule>>(Convert.ToString(ViewState["CurrentList"]))
                };
                strMsg = loPropertyManageBLClient.SaveLeasedProperty(loLeasedPropertyModel);
                string message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strMsg));
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('" + message + "');window.location.href='LeasedPropertyDtl.aspx?linkm=" + Request.QueryString["linkm"].ToString() + "&linkn=" + Request.QueryString["linkn"].ToString() + "&btn=" + Request.QueryString["btn"].ToString() + "&tab=" + Request.QueryString["tab"].ToString() + "';", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void ClearControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if ((c.GetType() == typeof(TextBox)))  //Clear TextBox
                {
                    ((TextBox)(c)).Text = "";
                }
                if ((c.GetType() == typeof(DropDownList)))  //Clear DropDownList
                {
                    ((DropDownList)(c)).ClearSelection();
                }
                if ((c.GetType() == typeof(CheckBox)))  //Clear CheckBox
                {
                    ((CheckBox)(c)).Checked = false;
                }
                if ((c.GetType() == typeof(CheckBoxList)))  //Clear CheckBoxList
                {
                    ((CheckBoxList)(c)).ClearSelection();
                }
                if ((c.GetType() == typeof(RadioButton)))  //Clear RadioButton
                {
                    ((RadioButton)(c)).Checked = false;
                }
                if ((c.GetType() == typeof(RadioButtonList)))  //Clear RadioButtonList
                {
                    ((RadioButtonList)(c)).ClearSelection();
                }
                if ((c.GetType() == typeof(HiddenField)))  //Clear HiddenField
                {
                    ((HiddenField)(c)).Value = "";
                }
                if ((c.GetType() == typeof(Label)))  //Clear Label
                {
                    ((Label)(c)).Text = "";
                }
                if (c.HasControls())
                {
                    ClearControls(c);
                }
                if (c.GetType() == typeof(GridView))
                {
                    ((GridView)(c)).DataSource = null;
                    ((GridView)(c)).DataBind();
                }
            }
        }
        private void ClearControlValues()
        {
            //hdnId.Value = "0";
            //txtAddBlock.Text = string.Empty;
            //txtAddBlock.Focus();
            //popup.Show();
        }

        #region Add_Update

       
        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            try
            {
                AddSchedule();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    private void AddSchedule()
    {
        string strRetval = String.Empty;
        List<LeasedPropertyModel.Schedule> loListSchedule = new List<LeasedPropertyModel.Schedule>();
        LeasedPropertyModel.Schedule loSchedule = new LeasedPropertyModel.Schedule();

        //Entity.AppLandDtls loApplLandDtls = new Entity.AppLandDtls();
        try
        {
            if (ViewState["CurrentList"] != null)
            {
                loListSchedule = JsonConvert.DeserializeObject<List<LeasedPropertyModel.Schedule>>(Convert.ToString(ViewState["CurrentList"]));
                loSchedule.inPaymentSchedule = 0;
                loSchedule.dtDueDate = Convert.ToDateTime(txtDueDate.Text);
                loSchedule.dcDueAmt = Convert.ToDecimal(txtDueAmt.Text);
                if (btnAddMore.Text == "Add More" || btnAddMore.Text == "Add")
                {
                    if (loListSchedule.Any(c => c.dtDueDate == Convert.ToDateTime(txtDueDate.Text.Trim())))
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "", ";alert('Already exit this record in the list');", true);
                        return;
                    }
                    else
                    {
                        loListSchedule.Add(loSchedule);
                    }
                }
                else
                {
                    if (ViewState["UpdateRowIndex"] != null)
                    {
                        loListSchedule = JsonConvert.DeserializeObject<List<LeasedPropertyModel.Schedule>>(Convert.ToString(ViewState["CurrentList"]));
                    }
                    if (ViewState["CurrentList"] != null)
                    {
                        var loRes = loListSchedule.Where(x => x.dtDueDate != Convert.ToDateTime(txtDueDate.Text)).ToList();
                        if (loRes.Any(c => c.dtDueDate == Convert.ToDateTime(txtDueDate.Text.Trim())))
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "", ";alert('Already exist in the list');", true);
                            return;
                        }
                        else
                        {
                            loListSchedule.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                            loListSchedule.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), loSchedule);
                            btnAddMore.Text = "Add More";
                        }
                    }
                }
                ViewState["CurrentList"] = JsonConvert.SerializeObject(loListSchedule);
                gvSchedule.DataSource = loListSchedule;
                gvSchedule.DataBind();
                if (gvSchedule.Rows.Count > 0 && btnAddMore.Text != "Update")
                {
                    btnAddMore.Text = "Add More";
                    gvSchedule.Focus();
                }
            }
            else
            {
                loSchedule.inPaymentSchedule = 0;
                loSchedule.dtDueDate = Convert.ToDateTime(txtDueDate.Text);
                loSchedule.dcDueAmt = Convert.ToDecimal(txtDueAmt.Text);
                loListSchedule.Add(loSchedule);
                ViewState["CurrentList"] = JsonConvert.SerializeObject(loListSchedule);
                gvSchedule.DataSource = loListSchedule;
                gvSchedule.DataBind();
            }
            ResetSchedlueControls();
        }
        catch (Exception ex)
        {
        }
        finally
        {
            loListSchedule = null; loSchedule = null;
        }
    }
    void ResetSchedlueControls()
    {
        txtDueDate.Text = "";
        txtDueAmt.Text = "";
    }
    #endregion
    protected void grdGeneralMember_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            //loListApplication = new List<Entity.Application>();
            //try
            //{
            //    if (ViewState["CurrentList"] != null)
            //    {
            //        ViewState["UpdateRowIndex"] = e.RowIndex;
            //        rowIndex = Convert.ToInt32(e.RowIndex) + 1;
            //        txtKhataNo.Text = grdLandDtls.Rows[e.RowIndex].Cells[1].Text.Trim().ToString();
            //        txtPlotNo.Text = grdLandDtls.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
            //        txtArea_Decimal.Text = grdLandDtls.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
            //        btnAddmore.Text = "Update";
            //    }
            //}
            //catch (Exception ex)
            //{

            //}
        }
        protected void grdGeneralMember_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            if (ViewState["CurrentList"] != null)
            {
                //ResetLandDtls();
                //loListApplication = new List<Entity.Application>();
                //try
                //{
                //    loListApplication = (List<Entity.Application>)ViewState["CurrentList"];
                //    Dictionary<string, object> loParam = new Dictionary<string, object>();
                //    //loParam.Add("@ActiveMemberId", loListApplication[e.RowIndex].ActiveMemberid);
                //    loParam.Add("@UserId", Convert.ToString(Session["UserId"]));
                //    using (DAL.DAL dal = new DAL.DAL())
                //    {
                //        if (Convert.ToInt32(dal.ExecuteScalarSp("usp_DeleteGeneralMember", loParam)) > 0)
                //        {
                //            ScriptManager.RegisterStartupScript(this, typeof(Page), "", "sweetWarningAlert('You cannot delete it !');", true);
                //            return;
                //        }
                //    }
                //    loListApplication.RemoveAt(e.RowIndex);
                //    ViewState["CurrentList"] = loListApplication;
                //    grdLandDtls.DataSource = loListApplication;
                //    grdLandDtls.DataBind();

                //    if (grdLandDtls.Rows.Count > 0)
                //    {
                //        //btnSubmit.Enabled = true;
                //        btnAddmore.Text = "Add More";
                //        grdLandDtls.Focus();
                //    }
                //    else
                //    {
                //        // btnSubmit.Enabled = false;
                //        btnAddmore.Text = "Add";
                //        grdLandDtls.Focus();
                //    }
                //}
                //catch (Exception ex)
                //{
                //}
            }
        }
        protected void grdGeneralMember_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //if (e.CommandName.Equals("Print"))
            //{
            //    // GridViewRow oItem = (GridViewRow)((TextBox)).NamingContainer;
            //    int index = Convert.ToInt32(e.CommandArgument);
            //    string lsMemberId = gv.Rows[index].Cells[10].Text.Trim().ToString();
            //    string lsMsg = "../Users/PrintReceipt.aspx?MemberId=" + lsMemberId;
            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "", "window.open('" + lsMsg + "','_blank');", true);
            //}
        }


        protected void grdGeneralMember_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //GridViewRow row = e.Row;
                //if (row.Cells[CommonHelper.GetColumnIndexByName(row, "ActiveMemberId")].Text == "0")
                //{
                //    row.FindControl("imgBtnPrint").Visible = false;
                //    row.FindControl("imgbtnDelete").Visible = true;
                //}
                //else
                //{
                //    row.FindControl("imgBtnPrint").Visible = true;
                //    row.FindControl("imgbtnDelete").Visible = false;
                //}
            }
        }
    }
