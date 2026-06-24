
#region Page Info
//**********************************************************************************************
// File Name             : HotelEdit.aspx
// Description           : This page edit detail of Hotel Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  03/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_HOTEL_AFFILIATION,USP_JTDC_AFF_VIEW_HOTEL_AFFILIATION_DETAILS
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;


  public partial class HotelEdit : System.Web.UI.Page
    {
        HotelAffiliationE objAff = new HotelAffiliationE();
        List<HotelAffiliationE> list = new List<HotelAffiliationE>();
        string strRetval, message;
        int pageIndex = 1;
        int pageSize = 10;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["intpropertyid"]))
                {

                    
                    FillState();
                    FillDistrict();
                   
                    FillBank();
                    GetData();
                    FillFacilityGridView(pageIndex,pageSize);
                    FillRoomType();
                    FillRoomGridView(pageIndex, pageSize);

                }
            }
        }
        protected void FillState()
        {

            try
            {
                List<state> ObjList = new List<state>();
                objAff.Action = "S";
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    ObjList = proxy.GetState(objAff);
                }
                ddlState.DataSource = ObjList;
                ddlState.DataValueField = "StateID";
                ddlState.DataTextField = "StateNm";
                ddlState.DataBind();
                ddlState.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        protected void FillDistrict()
        {

            try
            {
                List<District> ObjList = new List<District>();
                objAff.Action = "D";
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    ObjList = proxy.GetDistrict(objAff);
                }
                ddlDistrict.DataSource = ObjList;
                ddlDistrict.DataValueField = "DistrictID";
                ddlDistrict.DataTextField = "DistrictNm";
                ddlDistrict.DataBind();
                ddlDistrict.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        protected void FillLocation()
        {

            try
            {
                List<Location> ObjList = new List<Location>();
                objAff.Action = "L";
                objAff.DistrictID =Convert.ToInt32( ddlDistrict.SelectedValue);
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    ObjList = proxy.GetLocation(objAff);
                }
                ddlLocation.DataSource = ObjList;
                ddlLocation.DataValueField = "LocationID";
                ddlLocation.DataTextField = "LocationName";
                ddlLocation.DataBind();
                ddlLocation.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        protected void FillBank()
        {

            try
            {
                List<Bank> ObjList = new List<Bank>();
                objAff.Action = "B";
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    ObjList = proxy.GetBank(objAff);
                }
                ddlBank.DataSource = ObjList;
                ddlBank.DataValueField = "intBankId";
                ddlBank.DataTextField = "BankName";
                ddlBank.DataBind();
                ddlBank.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        protected void FillRoomType()
        {

            try
            {
                List<RoomType_Tariff> ObjList = new List<RoomType_Tariff>();
                objAff.Action = "R";
                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    ObjList = proxy.GetRoomType(objAff);
                }
                ddlRoom.DataSource = ObjList;
                ddlRoom.DataValueField = "intHotelRoomID";
                ddlRoom.DataTextField = "vchRoomType";
                ddlRoom.DataBind();
                ddlRoom.Items.Insert(0, new ListItem("--Select--", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        protected void FillFacilityGridView(int pageIndex, int pageSize)
        {
            objAff.Action = "T";
            objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);



            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetHotelAffiliation(objAff);
            }
            grdFacility.DataSource = list;
            grdFacility.DataBind();



        }

        protected void FillRoomGridView(int pageIndex, int PageSize)
        {
            objAff.Action = "R";
            objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                listR = proxy.GetHotelAffiliationRoom(objAff);
            }
            grdRoom.DataSource = listR;
            grdRoom.DataBind();
            ViewState["CurrentList"] = listR;


        }



        protected string Validate()
        {
            try
            {
                if (ddlRoom.SelectedValue == "0")
                {
                    return ddlRoom.ClientID + ";Please select Room Type !";
                }
                if (txtNoofRoom.Text == string.Empty)
                {
                    return txtNoofRoom.ClientID + ";Please enter No of Room!";
                }
                if (txtPrcPerday.Text == string.Empty)
                {
                    return txtPrcPerday.ClientID + ";Please enter Price per Day!";
                }
                if (txtNoofPersn.Text == string.Empty)
                {
                    return txtNoofPersn.ClientID + ";Please enter No of Person!";
                }
                if (txtExtrapersn.Text == string.Empty)
                {
                    return txtExtrapersn.ClientID + ";Please enter Extra Person!";
                }
                if (txtExtrabed.Text == string.Empty)
                {
                    return txtExtrabed.ClientID + ";Please enter Extra Bed!";
                }
                if (txtExtrapersnRate.Text == string.Empty)
                {
                    return txtExtrapersnRate.ClientID + ";Please enter Extra Person Rate!";
                }
                return "1";
            }
            catch { 
                return ddlRoom.ClientID + ";Sorry ! You can not add Room Type wise Rooms !"; }
        }
        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            try
            {
                AddMore();
            }
            catch { }
            finally { }
        }
        List<RoomType_Tariff> listR = new List<RoomType_Tariff>();
        RoomType_Tariff objAffR = new RoomType_Tariff();
        private void AddMore()
        {
            listR = new List<RoomType_Tariff>();
            objAffR = new RoomType_Tariff();
            try
            {
                if ((strRetval = Validate()) == "1")
                {
                    if (ViewState["CurrentList"] != null)
                    {
                        listR = (List<RoomType_Tariff>)ViewState["CurrentList"];
                        objAffR.intTariffConfigID = Convert.ToInt32(hdnAcc1.Value);
                        objAffR.intID = Convert.ToInt32(hdnId.Value);
                        objAffR.intHotelRoomID = Convert.ToInt32(ddlRoom.SelectedValue);
                        objAffR.vchRoomType = ddlRoom.SelectedItem.Text;
                        objAffR.vchNoOfRoomsAvailable = Convert.ToInt32(txtNoofRoom.Text);
                        objAffR.vchNoOfPerson = txtNoofPersn.Text;
                        objAffR.intExtraPerson = Convert.ToInt32(txtExtrapersn.Text);
                        objAffR.intExtraBed = Convert.ToInt32(txtExtrabed.Text);
                        objAffR.dcmPricePerDay = Convert.ToDecimal(txtPrcPerday.Text);
                        objAffR.dcmExtraPersonRate = Convert.ToDecimal(txtExtrapersnRate.Text);
                        if (btnAddmore.Text == "Add More")
                        {
                            //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
                            if (ddlRoom.SelectedValue == "0")
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlRoom.ClientID + "').focus();alert('Duplicate Room is not allowed !');$('#" + ddlRoom.ClientID + "').scrollView();", true);
                            }
                            else
                            {
                                listR.Add(objAffR);
                                ClearTimming();
                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                listR = (List<RoomType_Tariff>)ViewState["CurrentList"];
                                var LncNumber = listR.Where((LncNumb, index) => LncNumb.AddValue == ddlRoom.SelectedValue && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                if (LncNumber.Count<RoomType_Tariff>() > 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlRoom.ClientID + "').focus();alert('Duplicate Bus Details is not allowed !');$('#" + ddlRoom.ClientID + "').scrollView();", true);
                                }
                                else
                                {
                                    listR.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                    listR.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objAffR);
                                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                                    ClearTimming();

                                }
                            }
                        }
                        ViewState["CurrentList"] = listR;
                        grdRoom.DataSource = listR;
                        grdRoom.DataBind();
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Route Map.", true);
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
            catch { list = null; objAff = null; }
            finally { list = null; objAff = null; }
        }


        protected void ClearTimming()
        {
            try
            {
                ddlRoom.SelectedValue = "0";
                txtNoofPersn.Text = string.Empty;
                txtNoofRoom.Text = string.Empty;
                txtExtrapersn.Text = string.Empty;
                txtExtrapersnRate.Text = string.Empty;
                txtExtrabed.Text = string.Empty;
                txtPrcPerday.Text = string.Empty;
                hdnAcc1.Value = "0";
            }
            catch { }
            finally { }

        }
        protected void GetData()
        {

            try
            {
                objAff.Action = "HAD";
                objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    list = proxy.GetHotelAffiliation(objAff);
                }


                if (list.Count > 0)
                {

                    foreach (var item in list)
                    {


                       
                        txtUnitName.Text = item.UnitName;
                        txtAddress.Text = item.Address;
                        txtContactPerson.Text = item.ContactPerson;
                        txtMobileNo.Text = item.MobileNo;
                        txtLandlineSTDCode.Text = item.LandlineSTDCode;
                        txtContactNo.Text = item.LandLineNo;
                        txtEmailId.Text = item.EmailID;
                        txtFaxNo.Text = item.FAXNo;
                        txtFaxSTDCode.Text= item.FAXSTDCode;
                        ddlState.SelectedValue = item.StateID.ToString();
                        ddlDistrict.SelectedValue = item.DistrictID.ToString();
                        FillLocation();
                        ddlLocation.SelectedValue = item.LocationID.ToString();
                        txtResistrationNo.Text = item.RegistrationNo;
                        txtPanNo.Text = item.PANNo;
                        txtServiceTaxNo.Text = item.ServiceTAXNo;
                        txtLabourLicenseNo.Text = item.LabourLicenseNo;
                        txtSnippet.Text = item.vchSnippet;
                        txtLatitude.Text = item.vchLatitude;
                        txtLongitude.Text = item.vchLongitude;
                        rbtnType.SelectedValue = item.intCheckInType.ToString();
                        FillTime();
                        ddlTime.SelectedValue = item.intCheckInTime.ToString();
                        CKEditor1.Text = item.vchPropertyInfoDetails;
                        txtBranchName.Text = item.vchBranchName;
                        txtAccnt.Text = item.vchAcccountNo;
                        txtIFSC.Text = item.vchIFSCCode;
                        ddlBank.SelectedValue = item.intBankId.ToString();
                        //lBnkNm.Text = item.BankName;
                        //lBrnchNm.Text = item.vchBranchName;
                        //lIFSCCode.Text = item.vchIFSCCode;
                        //lAccntNo.Text = item.vchAcccountNo;

                    }
                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
            }
        }

        protected void rbtnType_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillTime();
        }

        protected void FillTime()
        {
            ddlTime.Items.Clear();
            if (rbtnType.SelectedValue == "1")
            {
                ddlTime.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlTime.Items.Insert(1, new ListItem("12", "12"));
                ddlTime.Items.Insert(2, new ListItem("24", "24"));
            }
            else
            {
                ddlTime.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlTime.Items.Insert(1, new ListItem("01", "01"));
                ddlTime.Items.Insert(2, new ListItem("02", "02"));
                ddlTime.Items.Insert(3, new ListItem("03", "03"));
                ddlTime.Items.Insert(4, new ListItem("04", "04"));
                ddlTime.Items.Insert(5, new ListItem("05", "05"));
                ddlTime.Items.Insert(6, new ListItem("06", "06"));
                ddlTime.Items.Insert(7, new ListItem("07", "07"));
                ddlTime.Items.Insert(8, new ListItem("08", "08"));
                ddlTime.Items.Insert(9, new ListItem("09", "09"));
                ddlTime.Items.Insert(10, new ListItem("10", "10"));
                ddlTime.Items.Insert(11, new ListItem("11", "11"));
                ddlTime.Items.Insert(12, new ListItem("12", "12"));
                ddlTime.Items.Insert(13, new ListItem("13", "13"));
                ddlTime.Items.Insert(14, new ListItem("14", "14"));
                ddlTime.Items.Insert(15, new ListItem("15", "15"));
                ddlTime.Items.Insert(16, new ListItem("16", "16"));
                ddlTime.Items.Insert(17, new ListItem("17", "17"));
                ddlTime.Items.Insert(18, new ListItem("18", "18"));
                ddlTime.Items.Insert(19, new ListItem("19", "19"));
                ddlTime.Items.Insert(20, new ListItem("20", "20"));
                ddlTime.Items.Insert(21, new ListItem("21", "21"));
                ddlTime.Items.Insert(22, new ListItem("22", "22"));
                ddlTime.Items.Insert(23, new ListItem("23", "23"));
                ddlTime.Items.Insert(24, new ListItem("24", "24"));
            }
        }

        protected void grdRoom_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            list = new List<HotelAffiliationE>();
            try
            {
                if (ViewState["CurrentList"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    list = (List<HotelAffiliationE>)ViewState["CurrentList"];
                    ddlRoom.SelectedValue = ((HiddenField)(grdRoom.Rows[e.RowIndex].FindControl("hdnHotelRoomId"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdRoom.Rows[e.RowIndex].FindControl("hdnHotelRoomId"))).Value.ToString();
                    txtNoofRoom.Text = grdRoom.Rows[e.RowIndex].Cells[2].Text.Trim().ToString() == "0" ? "0" : grdRoom.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                    txtPrcPerday.Text = grdRoom.Rows[e.RowIndex].Cells[3].Text.Trim().ToString() == "0" ? "0" : grdRoom.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
                    txtNoofPersn.Text = grdRoom.Rows[e.RowIndex].Cells[4].Text.Trim().ToString();
                    txtExtrapersn.Text = grdRoom.Rows[e.RowIndex].Cells[5].Text.Trim().ToString();
                    txtExtrabed.Text = grdRoom.Rows[e.RowIndex].Cells[6].Text.Trim().ToString();
                    txtExtrapersnRate.Text = grdRoom.Rows[e.RowIndex].Cells[7].Text.Trim().ToString();
                    hdnAcc1.Value = ((HiddenField)(grdRoom.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdRoom.Rows[e.RowIndex].FindControl("hdnAcc"))).Value.ToString();
                    btnAddmore.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { list = null; }
            finally { list = null; }

        }

        protected void grdRoom_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentList"] != null)
            {
                list = new List<HotelAffiliationE>();
                try
                {
                    list = (List<HotelAffiliationE>)ViewState["CurrentList"];
                    list.RemoveAt(e.RowIndex);
                    ViewState["CurrentList"] = list;
                    grdRoom.DataSource = list;
                    grdRoom.DataBind();
                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
                }
                catch { list = null; }
                finally { list = null; }
            }

        }

        protected void grdTag_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnStatus");
                CheckBox chkSelectSingle = (CheckBox)e.Row.FindControl("chkSelectSingle");
                if (hdnStatus.Value == "1")
                {
                    chkSelectSingle.Checked = true;
                }
                else
                {
                    chkSelectSingle.Checked = false;
                }
            }
        }
        protected List<Facility> GetXMLData()
        {

            List<Facility> lstFaclty = new List<Facility>();
            for (int i = 0; i <= grdFacility.Rows.Count - 1; i++)
            {
                CheckBox chkItem = (CheckBox)grdFacility.Rows[i].FindControl("chkSelectSingle");
                HiddenField hdnFacilityID = (HiddenField)grdFacility.Rows[i].FindControl("hdnFacilityID");
                HiddenField hdnTagID = (HiddenField)grdFacility.Rows[i].FindControl("hdnTagID");
                if (chkItem.Checked == true)
                {
                    Facility objXML = new Facility();
                    objXML.FacilityDetailID = Convert.ToInt32(hdnTagID.Value);
                    objXML.intFacilityID = Convert.ToInt32(hdnFacilityID.Value);
                    lstFaclty.Add(objXML);
                    objAff.listFacility = lstFaclty;
                }
            }
            return objAff.listFacility;
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddHotel();
        }
        private void AddHotel()
        {
            try
            {
                string strRetval = string.Empty;
                string RetValue = string.Empty;
                objAff = new HotelAffiliationE();
                objAff.Action = "UR";
                objAff.PropertyID =Convert.ToInt32( Request.QueryString["intpropertyid"]);
               objAff.UnitName= txtUnitName.Text;
               objAff.Address= txtAddress.Text  ;
               objAff.ContactPerson= txtContactPerson.Text  ;
               objAff.MobileNo= txtMobileNo.Text  ;
               objAff.LandlineSTDCode= txtLandlineSTDCode.Text ;
               objAff.LandLineNo= txtContactNo.Text;
              objAff.EmailID=  txtEmailId.Text;
               objAff.FAXNo= txtFaxNo.Text ;
               objAff.FAXSTDCode= txtFaxSTDCode.Text ;
               objAff.StateID=Convert.ToInt32( ddlState.SelectedValue );
               objAff.DistrictID= Convert.ToInt32(ddlDistrict.SelectedValue) ;
              objAff.LocationID= Convert.ToInt32( ddlLocation.SelectedValue);
              objAff.RegistrationNo=  txtResistrationNo.Text;
               objAff.PANNo= txtPanNo.Text ;
              objAff.ServiceTAXNo=  txtServiceTaxNo.Text ;
               objAff.ServiceTAXNo= txtLabourLicenseNo.Text;
               objAff.vchSnippet= txtSnippet.Text;
              objAff.vchLatitude=  txtLatitude.Text;
               objAff.vchLongitude= txtLongitude.Text ;
               objAff.intCheckInType= rbtnType.SelectedValue;
               objAff.intCheckInTime= ddlTime.SelectedValue;
              objAff.vchPropertyInfoDetails=  CKEditor1.Text ;
              objAff.vchBranchName=  txtBranchName.Text;
              objAff.vchAcccountNo=  txtAccnt.Text;
               objAff.vchIFSCCode= txtIFSC.Text;
              objAff.intBankId= Convert.ToInt32( ddlBank.SelectedValue);

              objAff.listFacility = GetXMLData();
              objAff.listRoomType_Tariff = (List<RoomType_Tariff>)ViewState["CurrentList"];



                
                objAff.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    RetValue = proxy.ManageHotelAffiliation(objAff);
                }
                //string[] rtnVal = new string[2];
                //rtnVal = RetValue.Split(',');
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(RetValue));
                if (RetValue == "2")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='TagFacility.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
            }
            finally
            {
               
            }
        }
        List<Location> listl = new List<Location>();
        protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillLocation();
        }


    }
