#region Page Info
//**********************************************************************************************
// File Name             : addRootMap.aspx.cs
// Description           : This page add Route Map
// Created by            :  Swasti Shashwati Jena
// Created on            :  04/02/2016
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
using System.Configuration;
using CommonService;


    public partial class addRootMap : System.Web.UI.Page
    {
        ManageBus objManageBus = new ManageBus();
        List<ManageBus> ObjList = new List<ManageBus>();
        string message = string.Empty;
        string strRetval = string.Empty;
        string UpldHotlPhotDimnson = ConfigurationManager.AppSettings["UpldHotlPhotDimnson"];
        string[] strDimensonVal = null;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
            strDimensonVal = UpldHotlPhotDimnson.Split('*');
            if (!Page.IsPostBack)
            {
                this.Form.DefaultFocus = ddlRouteNm.ClientID;
                this.Form.DefaultButton = btnSubmit.UniqueID;
                FillRoute(); 
                SetInitialRow();
                txtStrtTime.Attributes.Add("readonly", "");
                txtEndTime.Attributes.Add("readonly", "");
                txtArrival.Attributes.Add("readonly", "");
                txtDeparture.Attributes.Add("readonly", "");
                if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
                {
                   
                    GetData1();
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
                ddlRouteNm.DataSource = ObjList;
                ddlRouteNm.DataValueField = "RouteNameId";
                ddlRouteNm.DataTextField = "RouteName";
                ddlRouteNm.DataBind();
                ddlRouteNm.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected void FillBusNo()
        {

            try
            {
                ObjList = new List<ManageBus>();
                objManageBus.Action = "FN";
                objManageBus.RouteNameId =Convert.ToInt32(ddlRouteNm.SelectedValue);
                using (TransportManagementClient proxy = new TransportManagementClient())
                {
                    ObjList = proxy.GetRoute(objManageBus);
                }
                ddlBusNo.DataSource = ObjList;
                ddlBusNo.DataValueField = "BusDtailsId";
                ddlBusNo.DataTextField = "BusNo";
                ddlBusNo.DataBind();
                ddlBusNo.Items.Insert(0, new ListItem("--Select--", "0"));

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
            ddlRouteNm.SelectedValue = "0";
            ddlBusNo.SelectedValue = "0";
            txtStrtTime.Text = string.Empty;
            txtEndTime.Text = string.Empty;
            txtDescp.Text = string.Empty;
        }
        protected string ValidateAll()
        {
            try
            {

                strRetval = CommonHelper.Validatedropdown(ddlRouteNm, "Route Name ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                strRetval = CommonHelper.Validatedropdown(ddlBusNo, "Bus No ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                if (txtStrtTime.Text == string.Empty)
                {
                    txtStrtTime.Focus();
                    return strRetval="Please enter Starting Departure Time ";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtStrtTime, "Starting Departure Time") != "PASS")
                    {
                        txtStrtTime.Focus();
                        return  CommonHelper.ValidateTextbox_First_Char(txtStrtTime, "Starting Departure Time");
                    }

                }
                if (txtEndTime.Text == string.Empty)
                {
                    txtEndTime.Focus();
                    return strRetval="Please enter Ending Arrival Time ";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtEndTime, "Ending Arrival Time") != "PASS")
                    {
                        txtEndTime.Focus();
                        return CommonHelper.ValidateTextbox_First_Char(txtEndTime, "Ending Arrival Time");
                    }

                }
                //strRetval = CommonHelper.ValidateTextbox_NonMandatory_AlphaNumeric(txtDescp, "Description ",500);
                //if (strRetval != "PASS")
                //{
                //    return strRetval;
                //}

                if (FleUpLdVertualTour.HasFile)
                {
                    if (ValidateFileUpload() != "PASS")
                    {
                        FleUpLdVertualTour.Focus();
                        return  ValidateFileUpload();
                    }
                    if (UploadFileSize() != "PASS")
                    {
                        FleUpLdVertualTour.Focus();
                        return UploadFileSize();
                    }

                }

                
                return "1";
            }
            catch { return ddlRouteNm.ClientID + ";Sorry ! You can not add Route Map !"; }
        }

        protected string ValidateFileUpload()
        {


            //check that the file is of the permitted file type
            string fileExtension = Path.GetExtension(FleUpLdVertualTour.FileName);

            fileExtension = fileExtension.ToLower();

            string[] acceptedFileTypes = { ".jpg", ".png", ".jpeg" };

            bool acceptFile = false;

            //should we accept the file?
            for (int i = 0; i <= (acceptedFileTypes.Count() - 1); i++)
            {
                if (fileExtension == acceptedFileTypes[i])
                {
                    //accept the file, yay!
                    acceptFile = true;
                    break;
                }
            }

            if (acceptFile)
            {
                return "PASS";
            }
            else
            {
                return "Invalid format. Please choose jpg,jpeg,png file format!!!";
            }


        }

        protected string UploadFileSize()
        { //check file size
            if (FleUpLdVertualTour.PostedFile.ContentLength > 15728640)
            {
                return "File size exceeds 15MB";
            }
            else
            {
                return "PASS";
            }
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

                strRetval = CommonHelper.ValidateTextbox_Mandatory_Alphabets(txtStation, "Station ",50);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                if (txtLat.Text == string.Empty)
                {
                    txtLat.Focus();
                    return  strRetval="Please enter Latitute!";
                }
                
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtLat, "Latitude ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                if (txtLong.Text == string.Empty)
                {
                    txtLong.Focus();
                    return strRetval="Please enter Longitute!";
                }
                strRetval = CommonHelper.ValidateTextbox_First_Char(txtLong, "Longitude ");
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
                if (txtArrival.Text == string.Empty)
                {
                    txtArrival.Focus();
                    return strRetval = "Please enter Arrival!";
                }
                else
                {
                    strRetval = CommonHelper.ValidateTextbox_First_Char(txtArrival, "Arrival ");
                    if (strRetval != "PASS")
                    {

                        return strRetval;
                    }

                }
                if (txtDeparture.Text == string.Empty)
                {
                    txtDeparture.Focus();
                    return strRetval = "Please enter Departure!";
                }
                else
                {
                    strRetval = CommonHelper.ValidateTextbox_First_Char(txtDeparture, "Departure ");
                    if (strRetval != "PASS")
                    {

                        return strRetval;
                    }
                }
                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtDistance, "Distance ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }

                strRetval = CommonHelper.ValidateTextbox_Mandatory_Decimal(txtDuration, "Duration ", 10);
                if (strRetval != "PASS")
                {

                    return strRetval;
                }
               
                return "1";
            }
            catch { return txtStation.ClientID + ";Sorry ! You can not add Station wise Timing !"; }
        }
        protected void ClearTimming()
        {
            try
            {
                txtStation.Text = string.Empty;
                txtLat.Text = string.Empty;
                txtLong.Text = string.Empty;
                txtArrival.Text = string.Empty;
                txtDeparture.Text = string.Empty;
                txtDistance.Text = string.Empty;
                txtDuration.Text = string.Empty;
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
                        objManageBus.TRouteMapId = Convert.ToInt32(hdnAcc1.Value);
                        objManageBus.RouteMapId = Convert.ToInt32(hdnId.Value);
                        objManageBus.Station = txtStation.Text;
                        objManageBus.FromLat = txtLat.Text;
                        objManageBus.FromLong = txtLong.Text;
                        objManageBus.Arrival = txtArrival.Text;
                        objManageBus.Departure = txtDeparture.Text;
                        objManageBus.Distance = txtDistance.Text;
                        objManageBus.TimeDuration = txtDuration.Text;
                        if (btnAddmore.Text == "Add More")
                        {
                            //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
                            if (txtStation.Text == " ")
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtStation.ClientID + "').focus();alert('Duplicate Route Map is not allowed !');$('#" + txtStation.ClientID + "').scrollView();", true);
                            }
                            else
                            {
                                ObjList.Add(objManageBus);
                                ClearTimming();
                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                ObjList = (List<ManageBus>)ViewState["CurrentList"];
                                var LncNumber = ObjList.Where((LncNumb, index) => LncNumb.AddValue == txtStation.Text && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                if (LncNumber.Count<ManageBus>() > 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtStation.ClientID + "').focus();alert('Duplicate Bus Details is not allowed !');$('#" + txtStation.ClientID + "').scrollView();", true);
                                }
                                else
                                {
                                    ObjList.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                    ObjList.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objManageBus);
                                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                    ClearTimming();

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
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Route Map.", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                    //string[] outValues = strRetval.Split(';');
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    //outValues = null;
                    ////ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
                }
            }
            catch { ObjList = null; objManageBus = null; }
            finally { ObjList = null; objManageBus = null; }
        }
        private void Add()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;
            string MaxID = string.Empty;
            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (ViewState["CurrentList"] == null || ((List<ManageBus>)ViewState["CurrentList"]).Count == 0)
                    {
                        strRetval = txtStation.ClientID + ";Please enter Station wise timing details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    else
                    {
                        if (hdnId.Value == "0")
                        {
                            objManageBus.RouteMapId = 0;
                        }
                        else
                        {
                            objManageBus.RouteMapId = Convert.ToInt32(hdnId.Value);
                        }
                        objManageBus.Action = "AR";
                        objManageBus.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        objManageBus.RouteNameId = Convert.ToInt32(ddlRouteNm.SelectedValue);
                        objManageBus.BusNumber = Convert.ToInt32(ddlBusNo.SelectedValue);
                        objManageBus.StartDeparture = txtStrtTime.Text;
                        objManageBus.EndingArival = txtEndTime.Text;
                        if (rbtnUp.Checked)
                        {
                            objManageBus.StreamStatus = 1;
                        }
                        else
                        {
                            objManageBus.StreamStatus = 2;
                        }


                        if (FleUpLdVertualTour.HasFile)
                        {
                            using (CommonBLClient proxy = new CommonBLClient())
                            {
                                MaxID = proxy.GetMaxUploadId("A").ToString();
                            }
                            string a = FleUpLdVertualTour.PostedFile.FileName;
                            var FileExtension = System.IO.Path.GetExtension(FleUpLdVertualTour.PostedFile.FileName);

                            string NewFileName = MaxID + Convert.ToString(FileExtension);
                            ViewState["PicName"] = NewFileName;
                            objManageBus.RouteMapName = NewFileName;
                        }
                        else
                        {
                            ViewState["PicName"] = hdnImage.Value;
                            objManageBus.RouteMapName = hdnImage.Value;
                        }
                        objManageBus.Source = lblSource.Text;
                        objManageBus.Destination = lblDestination.Text;
                        objManageBus.Descp = txtDescp.Text;
                        objManageBus.XMLRouteMap = (List<ManageBus>)ViewState["CurrentList"];
                        using (TransportManagementClient proxy = new TransportManagementClient())
                        {
                            strRetval = proxy.ManageBus(objManageBus);
                        }
                        string[] rtnVal = new string[2];
                        rtnVal = strRetval.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                        FleUpLdVertualTour.SaveAs(Server.MapPath("~/Files/TransportManagement/" + ViewState["PicName"].ToString()));
                        ClearAll();
                        SetInitialRow();
                        if (hdnId.Value == "0")
                        {

                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='addRootMap.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&RootId=" + Request.QueryString["RootId"] + "';", true);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewRootMap.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&RootId=" + Request.QueryString["RootId"] + "';", true);
                        }

                    }
                }

                else
                {
                    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
                    //string[] outValues = strRetval.Split(';');
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    //outValues = null;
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
            objManageBus.Action = "SD";
            objManageBus.RouteNameId = Convert.ToInt32(ddlRouteNm.SelectedValue);
            if (rbtnUp.Checked)
            {
                objManageBus.StreamStatus = 1;
            }
            else
            {
                objManageBus.StreamStatus = 2;
            }
            
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetRoute(objManageBus);
            }

            foreach (var item in list)
            {
                lblSource.Text = item.RouteFrom;
                lblDestination.Text = item.RouteTo;
            }
        }
        public void GetData1()
        {
            objManageBus.Action = "VM";
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                objManageBus.RouteMapId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            }
            else
            {
                objManageBus.RouteMapId = 0;
            }
            objManageBus.RouteNameId = Convert.ToInt32(ddlRouteNm.SelectedValue);
            if (rbtnUp.Checked == true)
            {
                objManageBus.StreamStatus = 1;
            }
            else if (rbtnDown.Checked == true)
            {
                objManageBus.StreamStatus = 2;
            }
            List<ManageBus> list = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetRoute(objManageBus);
            }
            foreach (var item in list)
            {
                hdnId.Value = item.RouteMapId.ToString();
                ddlRouteNm.SelectedValue = item.RouteNameId.ToString();
                FillBusNo();
                ddlBusNo.SelectedValue = item.BusNumber.ToString();
                txtStrtTime.Text = item.StartDeparture;
                txtEndTime.Text = item.EndingArival;
                if (item.RouteMapName != null)
                {
                    hdnImage.Value = item.RouteMapName.ToString();
                    imgUpload.ImageUrl = "~/Files/TransportManagement/" + item.RouteMapName.ToString();
                }
                txtDescp.Text = item.Descp;
                lblSource.Text = item.Source;
                lblDestination.Text = item.Destination;
            }
        }
        protected void FillGridview()
        {
            objManageBus.Action = "V";
            if (!string.IsNullOrEmpty(Request.QueryString["CId"]))
            {
                objManageBus.RouteMapId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["CId"]));
            }
            else
            {
                objManageBus.RouteMapId = 0;
            }
            objManageBus.RouteNameId = Convert.ToInt32(ddlRouteNm.SelectedValue);
            if (rbtnUp.Checked == true)
            {
                objManageBus.StreamStatus = 1;
            }
            else if (rbtnDown.Checked == true)
            {
                objManageBus.StreamStatus = 2;
            }
            ObjList = new List<ManageBus>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                ObjList = proxy.GetRoute(objManageBus);
            }
            grvBus.DataSource = ObjList;
            grvBus.DataBind();
            ViewState["CurrentList"] = ObjList;
        }
        #endregion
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
                    txtStation.Text = ((Label)(grvBus.Rows[e.RowIndex].FindControl("lblStation"))).Text.ToString() == "0" ? "0" : ((Label)(grvBus.Rows[e.RowIndex].FindControl("lblStation"))).Text.ToString();
                    txtLat.Text = ((Label)(grvBus.Rows[e.RowIndex].FindControl("lblLat"))).Text.ToString() == "0" ? "0" : ((Label)(grvBus.Rows[e.RowIndex].FindControl("lblLat"))).Text.ToString();
                    txtLong.Text = ((Label)(grvBus.Rows[e.RowIndex].FindControl("lblLong"))).Text.ToString() == "0" ? "0" : ((Label)(grvBus.Rows[e.RowIndex].FindControl("lblLong"))).Text.ToString();
                    txtArrival.Text = grvBus.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                    txtDeparture.Text = grvBus.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                    txtDistance.Text = grvBus.Rows[e.RowIndex].Cells[4].Text.Trim().ToString();
                    txtDuration.Text = grvBus.Rows[e.RowIndex].Cells[5].Text.Trim().ToString(); 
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
                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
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
                    ClearTimming();
                    SetInitialRow();
                    ButtonText();

                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='ViewRootMap.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "&RootId=" + Request.QueryString["RootId"] + "'</script>", false);
            }
        }
        #endregion

        protected void ddlRouteNm_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRouteNm.SelectedValue == "0")
            {
                lblSource.Text = string.Empty;
                lblDestination.Text = string.Empty;
                ddlBusNo.Items.Clear();
                ddlBusNo.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            else
            {
            GetData();
            FillBusNo();
            GetData1();
            FillGridview();
            ButtonText();
            }
        }
        protected void rbtnDown_CheckedChanged(object sender, EventArgs e)
        {
            ddlBusNo.SelectedValue = "0";
            txtStrtTime.Text = string.Empty;
            txtEndTime.Text = string.Empty;
            txtDescp.Text = string.Empty;
            imgUpload.ImageUrl = string.Empty;
            hdnId.Value = "0";
            GetData();
            GetData1();
            FillGridview();
            ButtonText();
        }
        protected void rbtnUp_CheckedChanged(object sender, EventArgs e)
        {
            GetData();
            GetData1();
            FillGridview();
            ButtonText();
        }
}
