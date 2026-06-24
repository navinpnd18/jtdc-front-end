#region Page Info
//****************************************************************************************************************
// File Name             :  IssueOfficeOrder.aspx.cs
// Description           :  This page is used to Issue Office Order Against Agency Requested Form  
// Created by            :  Subhashree Chinaray
// Created on            :  03/01/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Globalization;
using System.ServiceModel;
public partial class OnlneAflsnApval_IssueOfficeOrder : System.Web.UI.Page
{
    #region MemberVariable
    IssueOfficer objOfficer = new IssueOfficer();
    List<IssueOfficer> list = new List<IssueOfficer>();
    AgencyRegistration objAgency = new AgencyRegistration();
    string message,strRetval, strresult = string.Empty;
    static int rowIndex = -1;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    { this.Form.DefaultButton = btnSubmit.UniqueID;
            System.Threading.Thread.Sleep(1000);
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["AgencyId"]))
                {

                    hdnAgencyId.Value = Request.QueryString["AgencyId"];

                }
                SetInitialRow();
            }
    }
    protected void btnAddMoreVehicle_Click(object sender, EventArgs e)
    {
        try
        {
            AddOfficerName();

        }
        catch { }
        finally { }
    }
    protected void Clear()
    {
        try
        {
            txtOffName.Text = string.Empty;
            txtdesig.Text = string.Empty;
        }
        catch { }
        finally { }

    }
    private void AddOfficerName()
    {
        List<IssueOfficer> listoff = new List<IssueOfficer>();
        objOfficer = new IssueOfficer();
        try
        {
            if ((strRetval = Validate()) == "1")
            {
                if (ViewState["CurrentList"] != null)
                {
                    listoff = (List<IssueOfficer>)ViewState["CurrentList"];
                    //objOfficer.intPriceId = Convert.ToInt32(hdnPrice1.Value);
                    objOfficer.vchOfficerName = txtOffName.Text;
                  
                    objOfficer.vchDesig = txtdesig.Text;
                  
                    objOfficer.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objOfficer.SlNo = listoff.Count + 1;
                    if (btnAddMoreVehicle.Text == "Add More" || btnAddMoreVehicle.Text == "Add")
                    {
                        if (txtOffName.Text == "")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtOffName.ClientID + "').focus();alert('Duplicate Officer Detail is not allowed !');$('#" + txtOffName.ClientID + "').scrollView();", true);
                        }
                        else
                        {



                            if (listoff.Any(c => c.vchOfficerName == txtOffName.Text && c.vchDesig == txtdesig.Text))
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtOffName.ClientID + "').focus();alert('Duplicate Officer Detail is not allowed !');$('#" + txtOffName.ClientID + "').scrollView();", true);
                            }
                            else
                            {
                                listoff.Add(objOfficer);
                                Clear();
                            }

                        }
                    }
                    else
                    {
                        if (ViewState["UpdateRowIndex"] != null)
                        {
                            listoff = (List<IssueOfficer>)ViewState["CurrentList"];

                            if (hdnIssueOffId.Value == "0")
                            {



                                if (listoff.Any(c => c.vchOfficerName == txtOffName.Text && c.vchDesig == txtdesig.Text && c.SlNo != rowIndex))
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtOffName.ClientID + "').focus();alert('Duplicate Officer Detail is not allowed !');$('#" + txtOffName.ClientID + "').scrollView();", true);
                                    return;
                                }



                                else
                                {
                                    listoff.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                    objOfficer.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                    listoff.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objOfficer);

                                    Clear();
                                    btnAddMoreVehicle.Text = "Add More";
                                }


                            }



                            //else
                            //{

                            //    var LncNumber = listveh.Where((LncNumb, index) => LncNumb.intCategory == Convert.ToInt32(ddlVehiclCat.SelectedValue) && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));

                            //    if (listveh.Any(c => c.intCategory == Convert.ToInt32(ddlVehiclCat.SelectedValue) && c.intPriceId != Convert.ToInt32(hdnPriceId.Value)))
                            //    {
                            //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlVehiclCat.ClientID + "').focus();alert('Duplicate Vehicle Price Detail is not allowed !');$('#" + ddlVehiclCat.ClientID + "').scrollView();", true);
                            //    }



                            //    else
                            //    {
                            //        listveh.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                            //        objOfficer.SlNo = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                            //        listveh.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objOfficer);
                            //        //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                            //        Clear();
                            //        btnAddMoreVehicle.Text = "Add More";
                            //    }



                            //}

                        }
                    }
                    ViewState["CurrentList"] = listoff;
                    grdVehicle.DataSource = listoff;
                    grdVehicle.DataBind();
                    rowIndex = -1;
                    if (grdVehicle.Rows.Count > 0 && btnAddMoreVehicle.Text != "Update")
                    {
                        //btnSubmit.Enabled = true;
                        btnAddMoreVehicle.Text = "Add More";
                        grdVehicle.Focus();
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
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Vehicle Price details.", true);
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
        catch { listoff = null; objOfficer = null; }
        finally { listoff = null; objOfficer = null; }
    }
    private void SetInitialRow()
    {
        list = new List<IssueOfficer>();
        try
        {
            ViewState["CurrentList"] = list;
            grdVehicle.DataSource = list;
            grdVehicle.DataBind();
            if (grdVehicle.Rows.Count > 0)
            {
                //btnSubmit.Enabled = true;
                btnAddMoreVehicle.Text = "Add More";
                grdVehicle.Focus();
            }
            else
            {
                // btnSubmit.Enabled = false;
                btnAddMoreVehicle.Text = "Add";
                grdVehicle.Focus();
            }




        }
        catch { }
        finally { list = null; }
    }
    protected string Validate()
    {
        try
        {
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtOffName, "Officer name ",100);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtdesig, "Designation ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }
            return "1";
        }
        catch
        {
            txtOffName.Focus();
            return "Sorry ! You can not add Officer detail !"; }
    }

    protected void grdVehicle_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        list = new List<IssueOfficer>();
        try
        {
            //ClearPrice();
            if (ViewState["CurrentList"] != null)
            {
                ViewState["UpdateRowIndex"] = e.RowIndex;
                rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                list = (List<IssueOfficer>)ViewState["CurrentList"];
               
                txtOffName.Text = grdVehicle.Rows[e.RowIndex].Cells[1].Text.Trim().ToString();
                txtdesig.Text = grdVehicle.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                btnAddMoreVehicle.Text = "Update";
                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
            }
        }
        catch { list = null; }
        finally { list = null; }
    }
    protected void grdVehicle_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        if (ViewState["CurrentList"] != null)
        {
            Clear();
            list = new List<IssueOfficer>();
            try
            {
                list = (List<IssueOfficer>)ViewState["CurrentList"];
                list.RemoveAt(e.RowIndex);
                ViewState["CurrentList"] = list;
                grdVehicle.DataSource = list;
                grdVehicle.DataBind();

                if (grdVehicle.Rows.Count > 0)
                {
                    //btnSubmit.Enabled = true;
                    btnAddMoreVehicle.Text = "Add More";
                    grdVehicle.Focus();
                }
                else
                {
                    // btnSubmit.Enabled = false;
                    btnAddMoreVehicle.Text = "Add";
                    grdVehicle.Focus();
                }
                //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
            }
            catch { list = null; }
            finally { list = null; }
        }
    }

    protected void btnVehicleAMcncle_Click1(object sender, EventArgs e)
    {
        txtOffName.Text = string.Empty;
        txtdesig.Text = string.Empty;
        if (grdVehicle.Rows.Count > 0)
        {
            btnAddMoreVehicle.Text = "Add More";
        }
        else
        {

            btnAddMoreVehicle.Text = "Add";

        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        AddOfficer();
    }
    private void AddOfficer()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        objAgency = new AgencyRegistration();
        try
        {
            if (ViewState["CurrentList"] == null || ((List<IssueOfficer>)ViewState["CurrentList"]).Count == 0)
                {
                    strRetval = txtOffName.ClientID + ";Please enter Officer detail !";
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }
                
                else
                {
                    objAgency.Action = "IO";
                    objAgency.listOff = (List<IssueOfficer>)ViewState["CurrentList"];
                    objAgency.intAgencyId = Convert.ToInt32(hdnAgencyId.Value);
                    using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                    {
                        RetValue = proxy.ManageAgencyRegd(objAgency);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    Clear();
                    SetInitialRow();

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='IssueCertificate.aspx?AgencyId="+hdnAgencyId.Value+"&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "';", true);
                    
                    //string[] rtnVal = new string[2];
                    //rtnVal = RetValue.Split('/');
                    //if (rtnVal[0] == "1")
                    //{
                    //    if (ViewState["PicNameAlias"] != null)
                    //    {
                    //        try
                    //        {
                    //            File.Move(Server.MapPath("~/TouristPlace/Images/") + ViewState["PicNameAlias"].ToString(),
                    //                      Server.MapPath("~/TouristPlace/Images/") + rtnVal[1] + "_" + ViewState["PicName"].ToString());

                    //            ViewState["PicNameAlias"] = null;
                    //            ViewState["PicName"] = null;
                    //        }
                    //        catch { }
                    //    }
                    //}
                }
           
        }

        catch (FaultException ex)
        {
            objAgency = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch { objAgency = null; strRetval = null; }
        finally { objAgency = null; }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='ViewRequestedForm.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
    }
}