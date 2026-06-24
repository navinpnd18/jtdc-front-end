#region Page Info
//**********************************************************************************************
// File Name             : VhcleCmpRegistsn.aspx.cs
// Description           : This page add Vehicle Tariff
// Created by            :  Swasti Shashwati Jena
// Created on            :  27/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleTariff
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.IO;



    public partial class addVehicleRateConfig : System.Web.UI.Page
    {
        ManageVehicle objManageVehicle = new ManageVehicle();
        List<ManageVehicle> ObjList = new List<ManageVehicle>();
        string message = string.Empty;
        string strRetval = string.Empty;
        static int rowIndex = -1;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = ddlCategory.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
                FillCategory();
                SetInitialRow();
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                    GetData();
                    FillGridview();
                    ButtonText();
                }
            }
        }
        #endregion
        #region Member Function
        protected void FillCategory()
        {

            try
            {

                objManageVehicle.Action = "FC";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetCategory(objManageVehicle);
                }
                ddlCategory.DataSource = ObjList;
                ddlCategory.DataValueField = "CategoryId";
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new ListItem("--Select--", "0"));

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

        private void ClearAll()
        {
            ddlCategory.SelectedValue = "0";
            ddlVehicleType.SelectedValue = "0";
            txtExtraKM.Text = string.Empty;
            txtExtraHRS.Text = string.Empty;
            txtDescp.Text = string.Empty;
        }
        protected string ValidateAll()
        {
            try
            {

                strRetval = CommonHelper.Validatedropdown(ddlCategory, "Category Name ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlVehicleType, "Vehicle Type ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtExtraKM, "Extra Per KM ",15);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtExtraHRS, "Extra Per HRS ", 15);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtDescp, "Description", 500);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                //if (ddlCategory.SelectedValue == string.Empty)
                //{
                //    return ddlCategory.ClientID + ";Please select Category !";
                //}
                //if (ddlVehicleType.SelectedValue == string.Empty)
                //{
                //    return ddlVehicleType.ClientID + ";Please select Vehicle Type !";
                //}
                //if (txtExtraKM.Text == string.Empty)
                //{
                //    return txtExtraKM.ClientID + ";Please enter Extra Per KM  !";
                //}
                //if (txtExtraHRS.Text == string.Empty)
                //{
                //    return txtExtraHRS.ClientID + ";Please enter Extra Per HRS  !";
                //}
                //if (txtDescp.Text == string.Empty)
                //{
                //    return txtDescp.ClientID + ";Please enter Description !";
                //}
                return "1";
            }
            catch { return ddlCategory.ClientID + ";Sorry ! You can not add Vehicle Tariff !"; }
        }
        private void SetInitialRow()
        {
            ObjList = new List<ManageVehicle>();
            try
            {
                ViewState["CurrentList"] = ObjList;
                grvTarif.DataSource = ObjList;
                grvTarif.DataBind();

                if (grvTarif.Rows.Count > 0)
                {
                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                    grvTarif.Focus();
                }

                else
                {
                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                    grvTarif.Focus();
                }

            }
            catch { }
            finally { ObjList = null; }
        }
        protected string ValidateAddmore()
        {
            try
            {

                strRetval = CommonHelper.Validatedropdown(ddlHRS, "Upto Hrs ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlKM, "Upto KM ");
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtAmount, "Amount ", 15);
                if (strRetval != "PASS")
                {
                    return strRetval;
                }
                
                //if (ddlHRS.SelectedValue =="0")
                //{
                //    return ddlHRS.ClientID + ";Please select Upto Hrs!";
                //}
                //if (ddlKM.SelectedValue == "0")
                //{
                //    return ddlKM.ClientID + ";Please select Upto KM!";
                //}
                //if (txtAmount.Text == string.Empty)
                //{
                //    return txtAmount.ClientID + ";Please enter Amount!";
                //}

                return "1";
            }
            catch { return ddlHRS.ClientID + ";Sorry ! You can not add Vehicle details !"; }
        }
        protected void ClearTariff()
        {
            try
            {
                ddlHRS.SelectedValue = "0";
                ddlKM.SelectedValue = "0";
                txtAmount.Text = string.Empty;
                hdnAcc1.Value = "0";

            }
            catch { }
            finally { }

        }
        private void AddMore()
        {
            List<ManageVehicle> listItem = new List<ManageVehicle>();
            objManageVehicle = new ManageVehicle();
            try
            {
                if ((strRetval = ValidateAddmore()) == "1")
                {
                    if (ViewState["CurrentList"] != null)
                    {
                        listItem = (List<ManageVehicle>)ViewState["CurrentList"];
                        //objManageVehicle.TLocalTarifId = Convert.ToInt32(hdnAcc1.Value);
                        objManageVehicle.TLocalTarifId = Convert.ToInt32(hdnTLID1.Value);
                        objManageVehicle.LocalTarifId = Convert.ToInt32(hdnId.Value);
                        objManageVehicle.UptoHR =Convert.ToInt32(ddlHRS.SelectedValue);
                        objManageVehicle.UptoHRS = ddlHRS.SelectedItem.Text;
                        objManageVehicle.UptoKM = Convert.ToInt32(ddlKM.SelectedValue);
                        objManageVehicle.UptoKMS = ddlKM.SelectedItem.Text;
                        objManageVehicle.Amount = txtAmount.Text;
                        objManageVehicle.Slno = listItem.Count + 1;
                        if (btnAddmore.Text == "Add More" )
                        {
                            //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
                            if (listItem.Any(c => c.UptoHR == Convert.ToInt32(ddlHRS.SelectedValue) && c.UptoKM == Convert.ToInt32(ddlKM.SelectedValue) ))
                            //if (ddlHRS.SelectedValue == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHRS.ClientID + "').focus();alert('Duplicate Tariff Details is not allowed !');$('#" + ddlHRS.ClientID + "').scrollView();", true);
                                return;
                            }
                            else
                            {
                                listItem.Add(objManageVehicle);
                                ClearTariff();
                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                listItem = (List<ManageVehicle>)ViewState["CurrentList"];

                                if (hdnTLID1.Value == "0")
                                {
                                    if (listItem.Any(c => c.UptoHR == Convert.ToInt32(ddlHRS.SelectedValue) && c.UptoKM == Convert.ToInt32(ddlKM.SelectedValue) && c.Slno != rowIndex))
                                    //if (ddlHRS.SelectedValue == "0")
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHRS.ClientID + "').focus();alert('Duplicate Tariff Details is not allowed !');$('#" + ddlHRS.ClientID + "').scrollView();", true);
                                        return;
                                    }
                                    else
                                    {
                                        listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objManageVehicle.Slno = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objManageVehicle);
                                        ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                        ClearTariff();
                                        btnAddmore.Text = "Add More";

                                    }
                                }

                                else
                                {
                                    if (listItem.Any(c => c.UptoHR == Convert.ToInt32(ddlHRS.SelectedValue) && c.UptoKM == Convert.ToInt32(ddlKM.SelectedValue) && c.TLocalTarifId != Convert.ToInt32(hdnTLID1.Value)))
                                    //if (ddlHRS.SelectedValue == "0")
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHRS.ClientID + "').focus();alert('Duplicate Tariff Details is not allowed !');$('#" + ddlHRS.ClientID + "').scrollView();", true);
                                        return;
                                    }
                                    else
                                    {
                                        listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                        objManageVehicle.Slno = Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()) + 1;
                                        listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objManageVehicle);
                                        ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                        ClearTariff();
                                        btnAddmore.Text = "Add More";
                                    }

                                }

                                //var LncNumber = listItem.Where((LncNumb, index) => LncNumb.AddValue == ddlHRS.SelectedValue && LncNumb.AddValue == ddlKM.SelectedValue && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                //if (LncNumber.Count<ManageVehicle>() > 0)
                                //{
                                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlHRS.ClientID + "').focus();alert('Duplicate Tariff Details is not allowed !');$('#" + ddlHRS.ClientID + "').scrollView();", true);
                                //}
                                //else
                                //{
                                //    listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                //    listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objManageVehicle);
                                //    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                //    ClearTariff();

                                //}
                                //btnAddmore.Text = "Add More";




                            }
                        }
                        ViewState["CurrentList"] = listItem;
                        grvTarif.DataSource = listItem;
                        grvTarif.DataBind();
                        rowIndex = -1;
                        if (grvTarif.Rows.Count > 0 && btnAddmore.Text != "Update")
                        {
                            //btnSubmit.Enabled = true;
                            btnAddmore.Text = "Add More";
                            grvTarif.Focus();
                        }
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Tariff details.", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }
            catch { listItem = null; objManageVehicle = null; }
            finally { listItem = null; objManageVehicle = null; }
        }
        private void Add()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;

            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (ViewState["CurrentList"] == null || ((List<ManageVehicle>)ViewState["CurrentList"]).Count == 0)
                    {
                        strRetval = ddlHRS.ClientID + ";Please enter complete Rates details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else
                    {


                        if (Request.QueryString["CId"] == null)
                        {
                            objManageVehicle.LocalTarifId = 0;
                        }
                        else
                        {
                            objManageVehicle.LocalTarifId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                        }
                        objManageVehicle.Action = "A";
                        objManageVehicle.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objManageVehicle.CategoryId = Convert.ToInt32(ddlCategory.SelectedValue);
                        objManageVehicle.VehicleType = Convert.ToInt32(ddlVehicleType.SelectedValue);
                        objManageVehicle.ExtraHRAmt = txtExtraHRS.Text;
                        objManageVehicle.ExtraKMAmt = txtExtraKM.Text;
                        objManageVehicle.DESC = txtDescp.Text;
                        objManageVehicle.XMLTariff = (List<ManageVehicle>)ViewState["CurrentList"];
                        using (TransportManagementClient proxy = new TransportManagementClient())
                        {
                            strRetval = proxy.AddVehicleTariff(objManageVehicle);
                        }
                        string[] rtnVal = new string[2];
                        rtnVal = strRetval.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                        
                        SetInitialRow();
                        if (hdnId.Value == "0")
                        {

                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addVehicleRateConfig.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "';", true);
                            ClearAll();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewVehicleRateConfig.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"]) + "';", true);
                        }
                       
                    }
                }

                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }

            catch (FaultException ex)
            {
                objManageVehicle = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch { objManageVehicle = null; strRetval = null; }
            finally { objManageVehicle = null; }
        }
        public void GetData()
        {
            objManageVehicle.Action = "RA";
            objManageVehicle.LocalTarifId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
            objManageVehicle.PageNo = 0;
            objManageVehicle.PageSize = 0;
            List<ManageVehicle> list = new List<ManageVehicle>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetVehicleTariff(objManageVehicle);
            }

            foreach (var item in list)
            {
                hdnId.Value = item.LocalTarifId.ToString();
                ddlCategory.SelectedValue = item.CategoryId.ToString();
                ddlVehicleType.SelectedValue = item.VehicleType.ToString();
                txtExtraKM.Text = item.ExtraKMAmt;
                txtExtraHRS.Text = item.ExtraHRAmt;
                txtDescp.Text = item.DESC;
            }
        }
        protected void FillGridview()
        {
            objManageVehicle.Action = "RA";
            objManageVehicle.LocalTarifId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.GetVehicleTariff(objManageVehicle);
            }
            grvTarif.DataSource = ObjList;
            grvTarif.DataBind();
            ViewState["CurrentList"] = ObjList;
        }
        #endregion
        #region Gridview Events
        protected void grvTarif_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            ObjList = new List<ManageVehicle>();
            try
            {
                if (ViewState["CurrentList"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    rowIndex = Convert.ToInt32(e.RowIndex) + 1;
                    ObjList = (List<ManageVehicle>)ViewState["CurrentList"];
                    ddlHRS.SelectedValue = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnHR"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnHR"))).Value.ToString();
                    ddlKM.SelectedValue = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnKm"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnKm"))).Value.ToString();
                    txtAmount.Text = grvTarif.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                    hdnAcc1.Value = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString();
                    hdnTLID1.Value = ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnTLid"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvTarif.Rows[e.RowIndex].FindControl("hdnTLid"))).Value.ToString();
                    btnAddmore.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { ObjList = null; }
            finally { ObjList = null; }
        }
        protected void grvTarif_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentList"] != null)
            {
                ObjList = new List<ManageVehicle>();
                try
                {
                    if (Convert.ToInt32(ViewState["UpdateRowIndex"]) == e.RowIndex)
                    {
                        ddlHRS.SelectedValue = "0";
                        ddlKM.SelectedValue="0";
                        txtAmount.Text = string.Empty;
                        
                    }
                    ObjList = (List<ManageVehicle>)ViewState["CurrentList"];
                    ObjList.RemoveAt(e.RowIndex);
                    ViewState["CurrentList"] = ObjList;
                    grvTarif.DataSource = ObjList;
                    grvTarif.DataBind();

                    if (grvTarif.Rows.Count > 0)
                    {
                        btnAddmore.Text = "Add More";
                        ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";

                    }

                    else
                    {
                        btnAddmore.Text = "Add More";
                        ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                    }
                }
                catch { ObjList = null; }
                finally { ObjList = null; }
            }
        }
        #endregion
        #region Button click
        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            try
            {
                AddMore();

            }
            catch { }
            finally { }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Add();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {

            if (hdnId.Value == "0")
            {
                try
                {
                    ClearAll();
                    ClearTariff();
                    SetInitialRow();
                    ButtonText();

                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='viewVehicleRateConfig.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&CatId=" +Server.UrlDecode( Request.QueryString["CatId"] )+ "'</script>", false);
            }
        }
        #endregion
    }
