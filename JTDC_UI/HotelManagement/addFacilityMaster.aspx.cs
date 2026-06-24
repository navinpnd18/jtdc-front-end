#region Page Info
//**********************************************************************************************
// File Name             : addFacilityMaster.aspx.cs
// Description           : This page is for manage hotel facility
// Created by            :  Kunja Bihari Sahoo
// Created on            :  20/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PROPERTY_HOTEL_FACILITY_ADD,USP_JTDC_PROPERTY_HOTEL_FACILITY_VIEW
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



    public partial class addFacilityMaster : System.Web.UI.Page
    {
        FacilityMaster objFacility = new FacilityMaster();
        List<FacilityMaster> lstFacility = new List<FacilityMaster>();
        string strRetval = string.Empty;
        string message = string.Empty;

        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
            if (!Page.IsPostBack)
            {
                txtFaciTitle.Focus();
                if (!string.IsNullOrEmpty(Request.QueryString["FId"]))
                {
                    GetData();
                    ButtonText();
                }
            }

        }
        #endregion

        #region Member Function
        private void SetInitialRow()
        {
            lstFacility = new List<FacilityMaster>();
            try
            {
                //ViewState["CurrentList"] = lstFacility;
                //grvFacility.DataSource = lstFacility;
                //grvFacility.DataBind();

            }
            catch { }
            finally { lstFacility = null; }
        }

        //protected void FillHotel()
        //{
        //    objFacility = new FacilityMaster();
        //    lstFacility = new List<FacilityMaster>();
        //    try
        //    {

        //        objFacility.Action = "H";
        //        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
        //        {
        //            lstFacility = proxy.ViewFacilityMaster(objFacility);
        //        }
        //        ddHotelName.DataSource = lstFacility;
        //        ddHotelName.DataValueField = "HotelID";
        //        ddHotelName.DataTextField = "HotelName";
        //        ddHotelName.DataBind();
        //        ddHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    finally
        //    {
        //        objFacility = null;
        //        lstFacility = null;
        //    }
        //}
        protected string ValidateAddMore()
        {
            try
            {
                if (txtFaciTitle.Text == string.Empty)
                {
                    return txtFaciTitle.ClientID + ";Please enter Facility Title !";
                }
                if (txtFacilityDesc.Text == string.Empty)
                {
                    return txtFacilityDesc.ClientID + ";Please enter Facility Description !";
                }
                return "1";
            }
            catch { return txtFaciTitle.ClientID + ";Sorry ! You can not add Facility Details !"; }
        }
        
        //private void AddMore()
        //{
        //    objFacility = new FacilityMaster();
        //    lstFacility = new List<FacilityMaster>();
        //    try
        //    {
        //        if ((strRetval = ValidateAddMore()) == "1")
        //        {
        //            if (ViewState["CurrentList"] != null)
        //            {

        //                lstFacility = (List<FacilityMaster>)ViewState["CurrentList"];
        //                objFacility.FacilityDetailID = Convert.ToInt32(hdnDetailID.Value);
        //                objFacility.FacilityTitle = txtFaciTitle.Text;
        //                objFacility.FacilityDescription = txtFacilityDesc.Text;

        //                if (btnAddmore.Text == "Add More")
        //                {
        //                    var LncNumber = lstFacility.Where(LncNumb => LncNumb.FacilityTitle == txtFaciTitle.Text);
        //                    if (LncNumber.Count() >0)
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtFaciTitle.ClientID + "').focus();alert('Duplicate Facility Details is not allowed !');$('#" + txtFaciTitle.ClientID + "').scrollView();", true);
        //                    }
        //                    else
        //                    {
        //                        lstFacility.Add(objFacility);
        //                        ClearFaclilityDetail();
        //                    }

        //                }
        //                else
        //                {
        //                    if (ViewState["UpdateRowIndex"] != null)
        //                    {
        //                        lstFacility = (List<FacilityMaster>)ViewState["CurrentList"];

        //                        lstFacility.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
        //                        lstFacility.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objFacility);
        //                        ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
        //                        ClearFaclilityDetail();
        //                    }
        //                }
        //                ViewState["CurrentList"] = lstFacility;
        //                grvFacility.DataSource = lstFacility;
        //                grvFacility.DataBind();
        //                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
        //            }
        //            else
        //            {
        //                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Photo.", true);
        //            }
        //        }
        //        else
        //        {
        //            string[] outValues = strRetval.Split(';');
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
        //            outValues = null;

        //        }
        //    }
        //    catch { lstFacility = null; objFacility = null; }
        //    finally { lstFacility = null; objFacility = null; }
        //}

        protected string ValidateAll()
        {
            try
            {

                if (txtFaciTitle.Text == string.Empty)
                {
                    return txtFaciTitle.ClientID + ";Please Enter Facility Title !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtFaciTitle, "Facility Title") != "PASS")
                    {
                        return txtFaciTitle.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtFaciTitle, "Facility Title");
                    }
                }
                if (txtFacilityDesc.Text == string.Empty)
                {
                    return txtFacilityDesc.ClientID + ";Please Enter Facility Description !";
                }
                if (txtFacilityDesc.Text != string.Empty)
                {

                    if (CommonHelper.ValidateTextbox_First_Char(txtFacilityDesc, "Facility Description ") != "PASS")
                    {
                        return txtFacilityDesc.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtFacilityDesc, "Facility Description ");
                    }


                }
                //if(grvProperty.Rows.Count==0)
                //{
                //    return txtDescription.ClientID + ";Please Add Photo Details !";
                //}
                return "1";
            }
            catch { return txtFaciTitle.ClientID + ";Sorry ! You can not add Facility Master details !"; }
        }

        private void AddFacility()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            objFacility = new FacilityMaster();
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    //if (ViewState["CurrentList"] == null || ((List<FacilityMaster>)ViewState["CurrentList"]).Count == 0)
                    //{
                    //    strRetval = txtFaciTitle.ClientID + ";Please Add Facility details !";
                    //    string[] outValues = strRetval.Split(';');
                    //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    //    outValues = null;
                    //}
                    //else
                    //{

                        objFacility.Action = "A";
                        objFacility.FacilityID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["FId"]));
                        objFacility.FacilityTitle = txtFaciTitle.Text;
                        objFacility.FacilityDescription = txtFacilityDesc.Text;
                      
                        objFacility.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                        {
                            RetValue = proxy.AddFacilityMaster(objFacility);
                        }
                        string[] rtnVal = new string[2];
                        rtnVal = RetValue.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                        if (hdnId.Value == "0")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addFacilityMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewFacilityMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                        }
                    }
                //}
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }
            }

            catch (FaultException ex)
            {
                objFacility = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            catch { objFacility = null; strRetval = null; }
            finally { objFacility = null; }
        }

        public void GetData()
        {
            objFacility = new FacilityMaster();
            lstFacility = new List<FacilityMaster>(); 
            try
            {
                objFacility.Action = "E";
                objFacility.FacilityID = Convert.ToInt32(Server.UrlDecode( Request.QueryString["FId"]));
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstFacility = proxy.ViewFacilityMaster(objFacility);
                }
                if (lstFacility.Count > 0)
                {
                    foreach (var item in lstFacility)
                    {
                        hdnId.Value = item.FacilityID.ToString();
                        txtFaciTitle.Text = item.FacilityTitle;
                        txtFacilityDesc.Text = item.FacilityDescription;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objFacility = null;
                lstFacility = null;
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

        #region Button Click
       
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddFacility();
        }
        #endregion


        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["FId"]))
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='viewFacilityMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='addFacilityMaster.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
}
