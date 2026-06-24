#region Page Info
//**********************************************************************************************
// File Name             : ManageJTDCProperties.aspx.cs
// Description           : This page is for manage properties
// Created by            :  Kunja Bihari Sahoo
// Created on            :  18/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_CANCELLATION_POLICY_ADD,USP_JTDC_PROPERTY_CANCELLATION_POLICY_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using TaxRevenue;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



    public partial class addCancelationPolicy : System.Web.UI.Page
    {
        CancellationPolicy objPolicy = new CancellationPolicy();
        List<CancellationPolicy> lstPolicy = new List<CancellationPolicy>();
        string strRetval = string.Empty;
        string message = string.Empty;

        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SetInitialRow();
                GetBookingCat();
            }
        }
        #endregion

        #region Member Function
        private void SetInitialRow()
        {
            lstPolicy = new List<CancellationPolicy>();
            try
            {
                ViewState["CurrentList"] = lstPolicy;
                grvCancell.DataSource = lstPolicy;
                grvCancell.DataBind();

            }
            catch { }
            finally { lstPolicy = null; }
        }
        private void GetBookingCat()
        {
            ChildBooking objCb = new ChildBooking();
            List<ChildBooking> lstCb = new List<ChildBooking>();
            try
            {

                objCb.Action = "BC";


                using (TaxRevenueClient proxyTr = new TaxRevenueClient())
                {
                    lstCb = proxyTr.ViewChildBookingPol(objCb);
                }
                if (lstCb.Count > 0)
                {


                    ddlBookingCategory.DataSource = lstCb;
                    ddlBookingCategory.DataTextField = "BookingCat";
                    ddlBookingCategory.DataValueField = "BookingCatId";
                    ddlBookingCategory.DataBind();
                    ddlBookingCategory.Items.Insert(0, new ListItem("-- Select --", "0"));

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objCb = null;
                lstCb = null;
            }
        }
        protected void FillPolicyDetails()
        {
            objPolicy = new CancellationPolicy();
            lstPolicy = new List<CancellationPolicy>();
            try
            {

                objPolicy.Action = "V";
                objPolicy.BookingCategoryID = Convert.ToInt32(ddlBookingCategory.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstPolicy = proxy.ViewCancellationPolicy(objPolicy);
                }
                ViewState["CurrentList"] = lstPolicy;
                grvCancell.DataSource = lstPolicy;
                grvCancell.DataBind();

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objPolicy = null;
                lstPolicy = null;
            }
        }
        protected string ValidatePhoto()
        {
            try
            {
                if (ddlBeforeDays.SelectedValue == "0")
                {
                    return ddlBeforeDays.ClientID + ";Please select Before Days  !";
                }
                if(CommonHelper.ValidateTextbox_Mandatory_Decimal(txtDeduction,"Deduction in (%)",10)!="PASS")
                {
                    return txtDeduction.ClientID+";"+CommonHelper.ValidateTextbox_Mandatory_Decimal(txtDeduction, "Deduction in (%)", 10);
                }
                if (txtDescription.Text == string.Empty)
                {
                    return txtDescription.ClientID + ";Please enter Description !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtDescription, "Description ") != "PASS")
                    {
                        return txtDescription.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescription, "Description");
                    }

                }
                return "1";
            }
            catch { return txtDescription.ClientID + ";Sorry ! You can not add Photo !"; }
        }

        protected void ClearFileds()
        {
            ddlBeforeDays.SelectedValue = "0";
            txtDeduction.Text = string.Empty;
            txtDescription.Text = string.Empty;
        }
        private void AddPolicyDetails()
        {
            objPolicy = new CancellationPolicy();
            lstPolicy = new List<CancellationPolicy>();
            try
            {
                if ((strRetval = ValidatePhoto()) == "1")
                {
                    if (ViewState["CurrentList"] != null)
                    {
                        lstPolicy = (List<CancellationPolicy>)ViewState["CurrentList"];
                        objPolicy.CancellID = Convert.ToInt32(hdnDetailID.Value);
                        objPolicy.BeforeDays = Convert.ToInt32(ddlBeforeDays.SelectedValue);
                        objPolicy.Deduction=Convert.ToDecimal(txtDeduction.Text);
                        objPolicy.Description = txtDescription.Text;

                        if (btnAddmore.Text == "Add More")
                        {
                            lstPolicy.Add(objPolicy);
                            ClearFileds();
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                lstPolicy = (List<CancellationPolicy>)ViewState["CurrentList"];

                                lstPolicy.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                lstPolicy.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objPolicy);
                                ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                                ClearFileds();
                            }
                        }
                        ViewState["CurrentList"] = lstPolicy;
                        grvCancell.DataSource = lstPolicy;
                        grvCancell.DataBind();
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
            catch { lstPolicy = null; objPolicy = null; }
            finally { lstPolicy = null; objPolicy = null; }
        }

        private void AddCancellationPolicy()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            objPolicy = new CancellationPolicy();
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (ViewState["CurrentList"] == null || ((List<CancellationPolicy>)ViewState["CurrentList"]).Count == 0)
                    {
                        strRetval = ddlBeforeDays.ClientID + ";Please Add Policy details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else
                    {
                        objPolicy.Action = "A";
                        objPolicy.BookingCategoryID = Convert.ToInt32(ddlBookingCategory.SelectedValue);
                        objPolicy.BookingCategory = ddlBookingCategory.SelectedItem.Text;
                        objPolicy.XML = CommonHelper.SerializeToXMLString(ViewState["CurrentList"]);
                        objPolicy.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                        {
                            RetValue = proxy.AddCancellationPolicy(objPolicy);
                        }
                        string[] rtnVal = new string[2];
                        rtnVal = RetValue.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                        if (RetValue == "1")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addCancelationPolicy.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                        }
                    }
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }
            }

            catch (FaultException ex)
            {
                objPolicy = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            catch { objPolicy = null; strRetval = null; }
            finally { objPolicy = null; }
        }

        protected string ValidateAll()
        {
            try
            {
                if (ddlBookingCategory.SelectedValue == "0" || ddlBookingCategory.SelectedValue==" ")
                {
                    return ddlBookingCategory.ClientID + ";Please select booking category !";
                }
                if (grvCancell.Rows.Count == 0)
                {
                    return ddlBeforeDays.ClientID + ";Please Add Policy Details !";
                }
                return "1";
            }
            catch { return ddlBookingCategory.ClientID + ";Sorry ! You can not add canellation policy details !"; }
        }
        private string ValidateGrid()
        {
            List<CancellationPolicy> li = (List<CancellationPolicy>)ViewState["CurrentList"];
            var v = li.Where(x => x.BeforeDays == Convert.ToInt32(ddlBeforeDays.SelectedValue) && x.Deduction==Convert.ToDecimal(txtDeduction.Text) && x.Description==txtDescription.Text).Select(x => x.BeforeDays).Count();
            if (v > 0)
            {
                return ddlBeforeDays.ClientID + "; Duplicate Entry !";
            }


            return "1";
        }
        #endregion

        #region Gridview Event
        protected void grvCancell_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentList"] != null)
            {
                ClearFileds();
                lstPolicy = new List<CancellationPolicy>();
                try
                {
                    lstPolicy = (List<CancellationPolicy>)ViewState["CurrentList"];
                    lstPolicy.RemoveAt(e.RowIndex);
                    ViewState["CurrentList"] = lstPolicy;
                    grvCancell.DataSource = lstPolicy;
                    grvCancell.DataBind();
                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Data deleted sucessfully');", true);
                }
                catch { lstPolicy = null; }
                finally { lstPolicy = null; }
            }
        }

        protected void grvCancell_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lstPolicy = new List<CancellationPolicy>();
            try
            {
                ClearFileds();
                if (ViewState["CurrentList"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    lstPolicy = (List<CancellationPolicy>)ViewState["CurrentList"];
                    ddlBeforeDays.SelectedValue = ((HiddenField)(grvCancell.Rows[e.RowIndex].FindControl("hdnBeforeDays"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvCancell.Rows[e.RowIndex].FindControl("hdnBeforeDays"))).Value.ToString();
                    txtDeduction.Text = ((HiddenField)(grvCancell.Rows[e.RowIndex].FindControl("hdnDeduction"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvCancell.Rows[e.RowIndex].FindControl("hdnDeduction"))).Value.ToString();
                    txtDescription.Text = ((HiddenField)(grvCancell.Rows[e.RowIndex].FindControl("hdnDescription"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvCancell.Rows[e.RowIndex].FindControl("hdnDescription"))).Value.ToString();
                    hdnDetailID.Value = ((HiddenField)(grvCancell.Rows[e.RowIndex].FindControl("hdnCancellPolicyID"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvCancell.Rows[e.RowIndex].FindControl("hdnCancellPolicyID"))).Value.ToString();
                    btnAddmore.Text = "Update";
                }
            }
            catch { lstPolicy = null; }
            finally { lstPolicy = null; }
        }
        #endregion

        #region Button click
        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            try
            {
                 string msg = string.Empty;
                 if ((msg = ValidateGrid()) == "1")
                 {
                     AddPolicyDetails();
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
            AddCancellationPolicy();
        }
        #endregion

        protected void ddlBookingCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillPolicyDetails();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset the page?'))window.location='addCancelationPolicy.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        }
}
