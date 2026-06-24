#region Page Info
//**********************************************************************************************
// File Name             : AddBusDetls.aspx.cs
// Description           : This page add Bus Details
// Created by            :  Swasti Shashwati Jena
// Created on            :  03/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_ManageBus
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

using System.Text;


    public partial class AddBusDetls : System.Web.UI.Page
    {
        ManageBus objManageBus = new ManageBus();
        List<ManageBus> ObjList = new List<ManageBus>();
        string message = string.Empty;
        string strRetval = string.Empty;
      
        
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus =ddlRouteName.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
                FillRoute();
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
        protected void FillRoute()
        {

            try
            {
                ObjList = new List<ManageBus>();
                objManageBus.Action = "FR";
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetRoute(objManageBus);
                }
                ddlRouteName.DataSource = ObjList;
                ddlRouteName.DataValueField = "RouteNameId";
                ddlRouteName.DataTextField = "RouteName";
                ddlRouteName.DataBind();
                ddlRouteName.Items.Insert(0, new ListItem("--Select--", "0"));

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
            ddlRouteName.SelectedValue = "0";
            txtBusName.Text = string.Empty;
            txtBusNo.Text = string.Empty;
            txtContactPerson.Text = string.Empty;
            txtMobileNo.Text = string.Empty;
            txtAddress.Text = string.Empty;
            ddlBusCat.SelectedValue = "0";
            ddlSeat.SelectedValue = "0";
            ddlBackSeat.SelectedValue = "0";
            txtNoSeats.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtDescp.Text = string.Empty;
            chkBox1.Checked = false;
            chkBox2.Checked = false;
            chkBox3.Checked = false;
            chkBox4.Checked = false;
            chkBox5.Checked = false;
            chkBox6.Checked = false;
            chkBox7.Checked = false;
            chkBox8.Checked = false;
            chkBox9.Checked = false;
            chkBox10.Checked = false;

        }
        protected string ValidateAll()
        {
            try
            {

                strRetval = CommonHelper.Validatedropdown(ddlRouteName, "Route Name ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtBusName, "Bus Name ",64);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtBusNo, "Bus No ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtContactPerson, "Contact Person ", 64);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateMobile(txtMobileNo, "Mobile No ","YES");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtAddress, "Address ", 100);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlBusCat, "Bus Category ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Numbers(txtNoSeats, "No of Seats ", 3);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPrice, "Price() Per KM  ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtPrice, "Price() Per KM  ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

                if (chkBox1.Checked == false && chkBox2.Checked == false && chkBox3.Checked == false && chkBox4.Checked == false && chkBox5.Checked == false && chkBox6.Checked == false && chkBox7.Checked == false && chkBox8.Checked == false && chkBox9.Checked == false && chkBox10.Checked == false)
                {
                    chkBox1.Focus();
                    return strRetval = "Choose block seats ";

                }

                strRetval = CommonHelper.ValidateTextbox_Mandatory_AlphaNumeric(txtDescp, "Description ", 500);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                
               
                return "1";
            }
            catch { return ddlRouteName.ClientID + ";Sorry ! You can not add Bus Details !"; }
        }
        private void SetInitialRow()
        {
            ObjList = new List<ManageBus>();
            try
            {
                ViewState["CurrentList"] = ObjList;
                grvBus.DataSource = ObjList;
                grvBus.DataBind();

            }
            catch { }
            finally { ObjList = null; }
        }
        protected string Validate()
        {
            try
            {


                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtBoardingPlace, "Boarding Place ", 50);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtDistance, "Distance ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
               
               
               
                return "1";
            }
            catch { return txtBoardingPlace.ClientID + ";Sorry ! You can not add Boarding Point !"; }
        }
        protected void ClearBoarding()
        {
            try
            {
                txtBoardingPlace.Text = string.Empty;
                txtDistance.Text = string.Empty;
                hdnAcc1.Value = "0";
            }
            catch { }
            finally { }

        }
        private void AddMore()
        {
            ObjList = new List<ManageBus>();
            objManageBus = new ManageBus();
            try
            {
                if ((strRetval = Validate()) == "1")
                {
                    if (ViewState["CurrentList"] != null)
                    {
                        ObjList = (List<ManageBus>)ViewState["CurrentList"];
                        objManageBus.TBusDtailsId = Convert.ToInt32(hdnAcc1.Value);
                        objManageBus.BusDtailsId = Convert.ToInt32(hdnId.Value);
                        objManageBus.BoardingPlace = txtBoardingPlace.Text;
                        objManageBus.DistanceFromSource = txtDistance.Text;
                        if (btnAddmore.Text == "Add More")
                        {
                            //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
                            if (txtBoardingPlace.Text == " ")
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtBoardingPlace.ClientID + "').focus();alert('Duplicate Bus Details is not allowed !');$('#" + txtBoardingPlace.ClientID + "').scrollView();", true);
                            }
                            else
                            {
                                ObjList.Add(objManageBus);
                                ClearBoarding();
                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                ObjList = (List<ManageBus>)ViewState["CurrentList"];
                                var LncNumber = ObjList.Where((LncNumb, index) => LncNumb.AddValue == txtBoardingPlace.Text && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                if (LncNumber.Count<ManageBus>() > 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtBoardingPlace.ClientID + "').focus();alert('Duplicate Bus Details is not allowed !');$('#" + txtBoardingPlace.ClientID + "').scrollView();", true);
                                }
                                else
                                {
                                    ObjList.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                    ObjList.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objManageBus);
                                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                                    ClearBoarding();

                                }
                                btnAddmore.Text = "Add More";
                            }
                        }
                        ViewState["CurrentList"] = ObjList;
                        grvBus.DataSource = ObjList;
                        grvBus.DataBind();
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Bus details.", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }
            catch { ObjList = null; objManageBus = null; }
            finally { ObjList = null; objManageBus = null; }
        }
       
        private void Add()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (Request.QueryString["CId"] == null)
                    {
                        objManageBus.BusDtailsId = 0;
                    }
                    else
                    {
                        objManageBus.BusDtailsId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
                    }
                    objManageBus.Action = "AB";
                    objManageBus.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                    objManageBus.RouteNameId = Convert.ToInt32(ddlRouteName.SelectedValue);
                    objManageBus.BusName = txtBusName.Text;
                    objManageBus.BusNo = txtBusNo.Text;
                    objManageBus.ContactPerson = txtContactPerson.Text;
                    objManageBus.MobileNo = txtMobileNo.Text;
                    objManageBus.Address = txtAddress.Text;
                    objManageBus.BusCategory =Convert.ToInt32(ddlBusCat.SelectedValue);
                    objManageBus.BusCategoryName = ddlBusCat.SelectedItem.Text;
                    objManageBus.NoOfSeats =Convert.ToInt32(txtNoSeats.Text);
                    objManageBus.PricePerKM = txtPrice.Text;
                    objManageBus.BackSeat = Convert.ToInt32(ddlBackSeat.SelectedValue);
                    objManageBus.SeatArrengment = Convert.ToInt32(ddlSeat.SelectedValue);
                    StringBuilder s = new StringBuilder();
                   
                    if (chkBox1.Checked == true)
                    {
                        s.Append("1,");
                    }
                    if (chkBox2.Checked == true)
                    {
                        s.Append("2,");
                    }
                    if (chkBox3.Checked == true)
                    {
                        s.Append("3,");
                    }
                    if (chkBox4.Checked == true)
                    {
                        s.Append("4,");
                    }
                    if (chkBox5.Checked == true)
                    {
                        s.Append("5,");
                    }
                    if (chkBox6.Checked == true)
                    {
                        s.Append("6,");
                    }
                    if (chkBox7.Checked == true)
                    {
                        s.Append("7,");
                    }
                    if (chkBox8.Checked == true)
                    {
                        s.Append("8,");
                    }
                    if (chkBox9.Checked == true)
                    {
                        s.Append("9,");
                    }
                    if (chkBox10.Checked == true)
                    {
                        s.Append("10,");
                    }
                    if (!string.IsNullOrEmpty(s.ToString()))
                    {
                        objManageBus.BlockSeats = s.ToString().Trim(',');
                    }
                   
                    objManageBus.Descp = txtDescp.Text;
                    objManageBus.XMLBus = (List<ManageBus>)ViewState["CurrentList"];
                    using (TransportManagementClient proxy = new TransportManagementClient())
                    {
                        strRetval = proxy.ManageBus(objManageBus);
                    }
                    string[] rtnVal = new string[2];
                    rtnVal = strRetval.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                   
                    SetInitialRow();
                    if (rtnVal[0] == "260")
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                        txtBusNo.Focus();
                        return;
                    }
                    if (hdnId.Value == "0")
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='AddBusDetls.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&RootNmId=" +Server.UrlDecode( Request.QueryString["RootNmId"]) + "';", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewBusdtls.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&RootNmId=" +Server.UrlDecode( Request.QueryString["RootNmId"]) + "';", true);
                    }
                    ClearAll();

                }

                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                }
            }

            catch (FaultException ex)
            {
                objManageBus = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch { objManageBus = null; strRetval = null; }
            finally { objManageBus = null; }
        }
        public void GetData()
        {
           objManageBus.Action = "VB";
           objManageBus.BusDtailsId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
           ObjList = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.GetRoute(objManageBus);
            }
            foreach (var item in ObjList)
            {
                hdnId.Value = item.BusDtailsId.ToString();
                ddlRouteName.SelectedValue = item.RouteNameId.ToString();
                txtBusName.Text = item.BusName;
                txtBusNo.Text = item.BusNo;
                txtContactPerson.Text = item.ContactPerson;
                txtMobileNo.Text = item.MobileNo;
                txtAddress.Text = item.Address;
                ddlBusCat.SelectedValue = item.BusCategory.ToString();
                txtNoSeats.Text = item.NoOfSeats.ToString();
                txtPrice.Text = item.PricePerKM;
                txtDescp.Text = item.Descp;
                ddlSeat.SelectedValue = item.SeatArrengment.ToString();
                ddlBackSeat.SelectedValue = item.BackSeat.ToString();
                if (item.BlockSeats.Contains("1"))
                {
                    chkBox1.Checked = true;
                }
                if (item.BlockSeats.Contains("2"))
                {
                    chkBox2.Checked = true;
                }
                if (item.BlockSeats.Contains("3"))
                {
                    chkBox3.Checked = true;
                }
                if (item.BlockSeats.Contains("4"))
                {
                    chkBox4.Checked = true;
                }
                if (item.BlockSeats.Contains("5"))
                {
                    chkBox5.Checked = true;
                }
                if (item.BlockSeats.Contains("6"))
                {
                    chkBox6.Checked = true;
                }
                if (item.BlockSeats.Contains("7"))
                {
                    chkBox7.Checked = true;
                }
                if (item.BlockSeats.Contains("8"))
                {
                    chkBox8.Checked = true;
                }
                if (item.BlockSeats.Contains("9"))
                {
                    chkBox9.Checked = true;
                }
                if (item.BlockSeats.Contains("10"))
                {
                    chkBox10.Checked = true;
                }

            }
        }
        protected void FillGridview()
        {
            objManageBus.Action = "VP";
            objManageBus.BusDtailsId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"].ToString()));
            ObjList = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.GetRoute(objManageBus);
            }
            grvBus.DataSource = ObjList;
            grvBus.DataBind();
            ViewState["CurrentList"] = ObjList;
        }
        #region Gridview Events
        protected void grvBus_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            ObjList = new List<ManageBus>();
            try
            {
                if (ViewState["CurrentList"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    ObjList = (List<ManageBus>)ViewState["CurrentList"];
                    txtBoardingPlace.Text = grvBus.Rows[e.RowIndex].Cells[1].Text.Trim().ToString();
                    txtDistance.Text = grvBus.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                    hdnAcc1.Value = ((HiddenField)(grvBus.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvBus.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString();
                    btnAddmore.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { ObjList = null; }
            finally { ObjList = null; }
        }
        protected void grvBus_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentList"] != null)
            {
                ObjList = new List<ManageBus>();
                try
                {
                    ObjList = (List<ManageBus>)ViewState["CurrentList"];
                    ObjList.RemoveAt(e.RowIndex);
                    ViewState["CurrentList"] = ObjList;
                    grvBus.DataSource = ObjList;
                    grvBus.DataBind();
                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                }
                catch { ObjList = null; }
                finally { ObjList = null; }
            }
        }
        #endregion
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
                    ClearBoarding();
                    SetInitialRow();
                    ButtonText();

                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewBusdtls.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&RootNmId=" +Server.UrlDecode( Request.QueryString["RootNmId"])+ "'</script>", false);
            }
        }
        #endregion
    }
