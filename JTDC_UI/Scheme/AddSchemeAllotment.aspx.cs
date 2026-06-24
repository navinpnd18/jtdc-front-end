#region Page Info
//**********************************************************************************************
// File Name             : AddSchemeAllotment.aspx
// Description           : This page Add the scheme allotment
// Created by            :  Swapan Banerjee
// Created on            :  24-May-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_SM_SCHEME_ALLOTMENT_ADD,USP_JTDC_SM_SCHEME_ALLOTMENT_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SchemeMonitor;
using System.ServiceModel;
using CommonService;

public partial class SchemeMonitoring_AddSchemeAllotment : System.Web.UI.Page
{
   
    string message = string.Empty;
    string strRetval = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
           
           
            SetInitialRow();

            txtAllotmentDate.Attributes.Add("readonly", "");
            GetSchemeName();

        }
    }
    private void GetTotalAmount()
    {
        try
        {
            SchemeAllotment objSA = new SchemeAllotment();
            IList<SchemeAllotment> listSA = new List<SchemeAllotment>();
            try
            {

                objSA.Action = "SU";
                objSA.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);

                using (SchemeMonitorBLLClient proxy = new SchemeMonitorBLLClient())
                {
                    listSA = proxy.ViewSchemeAllotment(objSA);
                }

                var sum = listSA.Sum(x => x.AllotmentAmount);
                lblTotalAmt.Text = listSA[0].SanctionAmount.ToString();
                lblRestAmt.Text = (listSA[0].SanctionAmount - sum).ToString();

                gvSchmAllot.DataSource = listSA;
                gvSchmAllot.DataBind();
                ViewState["CurrentList"] = listSA;

            }
            catch (FaultException ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Fault Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            finally
            {
                listSA = null;
                objSA = null;
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {

        }
    }
    /// <summary>
    /// Fill Scheme Allotment in Grid
    /// </summary>
    protected void FillSchemeAllotment()
    {
         SchemeAllotment objSA = new SchemeAllotment();
          IList<SchemeAllotment> listSA = new List<SchemeAllotment>();
          try
          {

              objSA.Action = "V";
              objSA.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);

              using (SchemeMonitorBLLClient proxy = new SchemeMonitorBLLClient())
              {
                  listSA = proxy.ViewSchemeAllotment(objSA);
              }
              ViewState["CurrentList"] = listSA;
              gvSchmAllot.DataSource = listSA;
              gvSchmAllot.DataBind();
              if (listSA.Count > 0)
              {
                  var sum = listSA.Sum(x => x.AllotmentAmount);
                  lblTotalAmt.Text = listSA[0].SanctionAmount.ToString();
                  lblRestAmt.Text = (listSA[0].SanctionAmount - sum).ToString();

               
                 
              }
                   
              else
              {
                  using (SchemeMonitorBLLClient proxy = new SchemeMonitorBLLClient())
                  {

                      objSA.Action = "SU";
                      listSA = proxy.ViewSchemeAllotment(objSA);
                      lblTotalAmt.Text = listSA[0].SanctionAmount.ToString();
                      lblRestAmt.Text = listSA[0].SanctionAmount.ToString();
                  }
              }

          }
          catch (FaultException ex)
          {
              ScriptManager.RegisterStartupScript(this, typeof(Page), "Fault Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
          }
          catch (Exception ex)
          {
              ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
          }
        finally
        {
            listSA = null;
            objSA = null;
        }
    }
    /// <summary>
    /// Validating controls before adding 
    /// </summary>
    /// <returns></returns>
    protected string ValidateDetails()
    {
        try
        {
            if (ddSchemeName.SelectedIndex == 0)
            {
                return ddSchemeName.ClientID + ";Please select Scheme Name !";
            }
            if (txtAllotmentOrderNo.Text == string.Empty)
            {
                return txtAllotmentOrderNo.ClientID + ";Please enter Allotment Order No !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtAllotmentOrderNo, "Allotment Order No.") != "PASS")
                {
                    return txtAllotmentOrderNo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtAllotmentOrderNo, "Allotment Order No.");
                }

            }

            if (txtAllotmentDate.Text == string.Empty)
            {
                return txtAllotmentDate.ClientID + ";Please enter Allotment Date !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtAllotmentDate, "Allotment Date ") != "PASS")
                {
                    return txtAllotmentDate.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtAllotmentDate, "Allotment Date ");
                }

            }
            if (txtAmount.Text == string.Empty)
            {
                return txtAmount.ClientID + ";Please enter Allotment Amount !";
            }
           
            if (txtOfficer.Text == string.Empty)
            {
                return txtOfficer.ClientID + ";Please enter Allotment Officer !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtOfficer, "Allotment Officer ") != "PASS")
                {
                    return txtOfficer.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtOfficer, "Allotment Officer ");
                }

            }
            if (txtRemarks.Text == string.Empty)
            {
                return txtRemarks.ClientID + ";Please enter Remarks !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtRemarks, "Remarks  ") != "PASS")
                {
                    return txtRemarks.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRemarks, "Remarks  ");
                }

            }
            if (rbtBoth.Checked)
            {
                
                if (txtCentralGov.Text == "" || txtCentralGov.Text == "0.00")
                {
                    
                    return txtCentralGov.ClientID + ";Please enter Source of Fund for Central Goverment!";
                }
                if (txtStateGov.Text == "" || txtStateGov.Text == "0.00")
                {
                    return txtCentralGov.ClientID + ";Please enter Source of Fund for State Goverment!";
                }

            }
            return "1";
        }
        catch { return txtAllotmentOrderNo.ClientID + ";Sorry ! You can not add Allotment details !"; }
    }
    /// <summary>
    /// Get scheme Name
    /// </summary>
    protected void GetSchemeName()
    {
        IList<SchemeAllotment> liSA = null;
        SchemeAllotment enSA = null;
        try
        {
            enSA = new SchemeAllotment();
            enSA.Action = "SN";
        
            using (SchemeMonitorBLLClient proxySA = new SchemeMonitorBLLClient())
            {
                liSA = proxySA.ViewSchemeAllotment(enSA);
            }
            
            ddSchemeName.DataSource = liSA;
            ddSchemeName.DataTextField = "SchmName";
            ddSchemeName.DataValueField = "SchmMastId";
            ddSchemeName.DataBind();
            ddSchemeName.Items.Insert(0, new ListItem("-- Select --", "0"));
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('There is an Error in Getscheme Name')", true);
            // throw new Exception(ex.Message);
        }
        finally
        {
            liSA = null;
            enSA = null;
        }
    }
    private void SetInitialRow()
    {
        SchemeAllotment objSA = new SchemeAllotment();
        IList<SchemeAllotment> listSA = new List<SchemeAllotment>();
       
        try
        {
            ViewState["CurrentList"] = listSA;
            gvSchmAllot.DataSource = listSA;
            gvSchmAllot.DataBind();

        }
        catch { }
        finally 
        { 
            listSA = null;
            objSA = null;
        }
    }
    /// <summary>
    /// Inserting the data to Database
    /// </summary>
    private void AddAllotment()
    {
        SchemeAllotment objSA = null;
        IList<SchemeAllotment> listSA = new List<SchemeAllotment>();
        int intOut = 0;
        try
        {
            objSA = new SchemeAllotment();
            objSA.Action = "A";
            objSA.XML = (List<SchemeAllotment>)ViewState["CurrentList"];
            objSA.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);
            using (SchemeMonitorBLLClient proxySA = new SchemeMonitorBLLClient())
            {
                message = proxySA.AddSchemeAllotment(objSA);
            }
            if (int.TryParse(message, out intOut))
            {
                message = CommonHelper.GetEnumDescription((CommonMessages)intOut);
            }
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AddSchemeAllotment.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        }
        catch (FaultException ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Fault Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            // throw new Exception(ex.Message);
        }
        finally
        {
            objSA = null;
            listSA = null;
        }

    }
    private void ClearField()
    {
        hdnId.Value = "0";
        txtAllotmentOrderNo.Text = string.Empty;
        txtAllotmentDate.Text = string.Empty;
        txtAmount.Text = string.Empty;
        txtOfficer.Text = string.Empty;
        txtRemarks.Text = string.Empty;
        txtCentralGov.Text = string.Empty;
        txtStateGov.Text = string.Empty;
        rbtStateGov.Checked = true;
        rbtBoth.Checked = false;
        rbtCentralGov.Checked = false;
        txtAmount.Attributes.Remove("disabled");
        trSOF.Style.Add("display", "none");
    }
    /// <summary>
    /// Using to Add multiple data
    /// </summary>
    private void AddMore()
    {

        SchemeAllotment objSA = null;
        IList<SchemeAllotment> listSA = null;
        decimal decSum = Convert.ToDecimal(lblRestAmt.Text);
        try
        {
           
          
            objSA = new SchemeAllotment();
            listSA =(List<SchemeAllotment>) ViewState["CurrentList"];
            if (listSA.Count > 0)
            {
                if (btnAddmore.Text == "Add More")
                {
                    var sum = listSA.Sum(x => x.AllotmentAmount) + Convert.ToDecimal(txtAmount.Text);

                    decSum = sum;
                }
                else
                {
                    var sum = listSA.Sum(x => x.AllotmentAmount) + Convert.ToDecimal(txtAmount.Text) - listSA[(int)ViewState["UpdateRowIndex"]].AllotmentAmount;

                    decSum = sum;
                }
                var lstVal = listSA.Where(x => x.AllotmentOrderNo == txtAllotmentOrderNo.Text.Trim() && x.bitStatus == 0).Count();

                if (lstVal > 0)
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtAllotmentOrderNo.ClientID + "').focus();alert('Duplicate Allotment Order No is not allowed !');$('#" + txtAllotmentOrderNo.ClientID + "').scrollView();", true);
                }
                else if ((Convert.ToDecimal(lblTotalAmt.Text) - decSum) < 0)
                {
                    string clientId = "";
                    if (rbtBoth.Checked)
                    {
                        clientId = txtCentralGov.ClientID;
                        trSOF.Style.Remove("display");
                        txtAmount.Attributes.Add("disabled", "disabled");
                        
                    }
                    else
                    {
                        clientId = txtAmount.ClientID;
                        txtAmount.Attributes.Remove("disabled");
                    }

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + clientId + "').focus();alert('Allotment amount cannot be higher than Sanction Amount !');$('#" + txtAmount.ClientID + "').scrollView();", true);
                }

                
                else
                {

                    if (rbtCentralGov.Checked)
                    {
                        objSA.CentralGov = decimal.Parse(txtAmount.Text.Trim());
                    }
                    else if (rbtStateGov.Checked)
                    {
                        objSA.StateGov = decimal.Parse(txtAmount.Text.Trim());
                    }
                    else if (rbtBoth.Checked)
                    {
                        objSA.StateGov = decimal.Parse(txtStateGov.Text.Trim());
                        objSA.CentralGov = decimal.Parse(txtCentralGov.Text.Trim());
                    }
                    objSA.AllotmentId = Convert.ToInt32(hdnId.Value);
                    objSA.AllotmentAmount = Convert.ToDecimal(txtAmount.Text);
                    objSA.AllotmentDate = txtAllotmentDate.Text;
                    objSA.AllotmentOrderNo = txtAllotmentOrderNo.Text;
                    objSA.AllotmentOfficer = txtOfficer.Text.Trim();
                    objSA.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);
                    objSA.bitStatus = 0;
                    objSA.Remarks = txtRemarks.Text.Trim();

                    if (btnAddmore.Text == "Add More")
                    {
                        listSA.Add(objSA);
                    }
                    else
                    {
                        listSA.RemoveAt((int)ViewState["UpdateRowIndex"]);
                        listSA.Insert((int)ViewState["UpdateRowIndex"], objSA);
                       

                    }
                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                    btnAddmore.Text = "Add More";
                    gvSchmAllot.DataSource = listSA;
                    gvSchmAllot.DataBind();
                    ViewState["CurrentList"] = listSA;
                    
                    lblRestAmt.Text = (Convert.ToDecimal(lblTotalAmt.Text) - decSum).ToString();
                }
               
               
            }
            else
            {

                decSum = Convert.ToDecimal(txtAmount.Text)+0;
                objSA.AllotmentId = Convert.ToInt32(hdnId.Value);
                objSA.AllotmentAmount = Convert.ToDecimal(txtAmount.Text);
                objSA.AllotmentDate = txtAllotmentDate.Text;
                objSA.AllotmentOrderNo = txtAllotmentOrderNo.Text;
                objSA.AllotmentOfficer = txtOfficer.Text.Trim();
                objSA.SchmMastId = Convert.ToInt32(ddSchemeName.SelectedValue);
                if (rbtCentralGov.Checked)
                {
                    objSA.CentralGov = decimal.Parse(txtAmount.Text.Trim());
                }
                else if (rbtStateGov.Checked)
                {
                    objSA.StateGov = decimal.Parse(txtAmount.Text.Trim());
                }
                else if (rbtBoth.Checked)
                {
                    objSA.StateGov = decimal.Parse(txtStateGov.Text.Trim());
                    objSA.CentralGov = decimal.Parse(txtCentralGov.Text.Trim());
                }
                objSA.bitStatus = 0;
                objSA.Remarks = txtRemarks.Text.Trim();
                if (btnAddmore.Text == "Add More")
                {
                    listSA.Add(objSA);
                    lblRestAmt.Text = (Convert.ToDecimal(lblTotalAmt.Text) - decSum).ToString();
                }
                else
                {
                    decSum = decSum + listSA[(int)ViewState["UpdateRowIndex"]].AllotmentAmount;
                    listSA.RemoveAt((int)ViewState["UpdateRowIndex"]);
                    listSA.Insert((int)ViewState["UpdateRowIndex"], objSA);
                    lblRestAmt.Text = (Convert.ToDecimal(lblTotalAmt.Text) - decSum).ToString();
                }
                ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                btnAddmore.Text = "Add More";
                gvSchmAllot.DataSource = listSA;
                gvSchmAllot.DataBind();
                ViewState["CurrentList"] = listSA;
                
               
            }
            ClearField();

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        finally
        {
            objSA = null;
            listSA = null;
        }
    }
    /// <summary>
    /// Created by swapan to Calculate the rest amount of scheme after add allotment
    /// </summary>
    private void CalculateRestAmount()
    {
        IList<SchemeAllotment> listSA = null;
        try
        {
            listSA = (List<SchemeAllotment>)ViewState["CurrentList"];
        }
        catch (Exception ex)
        {
        }
        finally
        {
            listSA = null;
        }
    }
    protected void gvSchmAllot_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        if (ViewState["CurrentList"] != null)
        {

            IList<SchemeAllotment> listSA = new List<SchemeAllotment>();
            try
            {
                listSA = (List<SchemeAllotment>)ViewState["CurrentList"];
                listSA.RemoveAt(e.RowIndex);
                ViewState["CurrentList"] = listSA;
                gvSchmAllot.DataSource = listSA;
                gvSchmAllot.DataBind();
                ClearField();
                ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                btnAddmore.Text = "Add More";
                if (listSA.Count > 0)
                {
                    var sum = listSA.Sum(x => x.AllotmentAmount);
                    lblRestAmt.Text = (Convert.ToDecimal(lblTotalAmt.Text) - sum).ToString();
                }
                else
                {
                    lblRestAmt.Text = lblTotalAmt.Text;
                }
               
            }
            catch {  }
            finally { listSA = null; }
        }
    }
    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        try
        {
            if ((strRetval = ValidateDetails()) == "1")
            {
                AddMore();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + strRetval.Split(';')[0] + "').focus();alert('" + strRetval.Split(';')[1] + " !');$('#" + strRetval.Split(';')[0] + "').scrollView();", true);
            }
           

        }
        catch { }
        finally { }
    }
    protected void gvSchmAllot_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        IList<SchemeAllotment> listSA= new List<SchemeAllotment>();
        try
        {
            
            if (ViewState["CurrentList"] != null)
            {
                ViewState["UpdateRowIndex"] = e.RowIndex;
                
                listSA = (List<SchemeAllotment>)ViewState["CurrentList"];
                txtAllotmentOrderNo.Text = gvSchmAllot.Rows[e.RowIndex].Cells[1].Text.Trim().ToString();
                txtAllotmentDate.Text = gvSchmAllot.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                txtAmount.Text = gvSchmAllot.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                txtOfficer.Text = gvSchmAllot.Rows[e.RowIndex].Cells[4].Text.Trim().ToString();
                txtRemarks.Text = gvSchmAllot.Rows[e.RowIndex].Cells[7].Text.Trim().ToString();

                if (Convert.ToDecimal(gvSchmAllot.Rows[e.RowIndex].Cells[5].Text.Trim().ToString()) > 0 && Convert.ToDecimal(gvSchmAllot.Rows[e.RowIndex].Cells[6].Text.Trim().ToString()) > 0)
                {
                    txtCentralGov.Text = gvSchmAllot.Rows[e.RowIndex].Cells[5].Text.Trim().ToString();
                    txtStateGov.Text = gvSchmAllot.Rows[e.RowIndex].Cells[6].Text.Trim().ToString();
                    rbtBoth.Checked = true;
                    rbtCentralGov.Checked = false;
                    rbtStateGov.Checked = false;
                    trSOF.Visible = true;
                    trSOF.Style.Remove("display");
                   // ScriptManager.RegisterStartupScript(this, typeof(Page), "", " $('#<%=trSOF.ClientID%>').show();", true);
                   
                    txtAmount.Attributes.Add("disabled", "disabled");

                }
                else if (Convert.ToDecimal(gvSchmAllot.Rows[e.RowIndex].Cells[5].Text.Trim().ToString()) > 0)
                {
                    txtAmount.Text = gvSchmAllot.Rows[e.RowIndex].Cells[5].Text.Trim().ToString();
                  
                    trSOF.Style.Add("display", "none");
                    trSOF.Attributes.Remove("disabled");
                    rbtCentralGov.Checked = true;
                    rbtStateGov.Checked = false;
                    rbtBoth.Checked = false;
                    
                }
                else if ( Convert.ToDecimal(gvSchmAllot.Rows[e.RowIndex].Cells[6].Text.Trim().ToString()) > 0)
                {

                    txtAmount.Text = gvSchmAllot.Rows[e.RowIndex].Cells[6].Text.Trim().ToString();
                    rbtStateGov.Checked = true;
                    rbtCentralGov.Checked = false;
                    rbtBoth.Checked = false;
                    trSOF.Style.Add("display", "none");
                    trSOF.Attributes.Remove("disabled");
                }
                hdnId.Value = ((HiddenField)gvSchmAllot.Rows[e.RowIndex].FindControl("hdnAllotmentId")).Value;
                ((List<SchemeAllotment>)ViewState["CurrentList"])[e.RowIndex].bitStatus = 1;
                ancAddMore.InnerHtml = "Update";
                btnAddmore.Text = "Update";
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
            }
        }
        catch { }
        finally { listSA = null; }
        
    }
    protected void ddSchemeName_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddSchemeName.SelectedIndex > 0)
        {
            FillSchemeAllotment();
        }
        ClearField();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='AddSchemeAllotment.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddAllotment();
    }
}
