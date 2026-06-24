using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelManagement;
using System.ServiceModel;
using proxyHotelBooking;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Globalization;

public partial class AddExtraPerson : System.Web.UI.Page
{

    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    OfflineHotelBooking objHotel = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstroomBooking = new List<OfflineHotelBooking>();
    RoomDetails objRoomDetails = new RoomDetails();
    List<RoomDetails> lstroomdetail = new List<RoomDetails>();
    List<ExtraPersonRoomDtls> moListExtraPersonRoomDtls = null;
    ExtraPersonMaster lo = new ExtraPersonMaster();
    string strRetval = string.Empty;
    string message = string.Empty;
    static int rowIndex = -1;
    static int rowIndex1 = -1;
   
    decimal lgTots = 0;
    decimal moGST = 0;
    string msg = string.Empty;
    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        txtNewCheckinDate.Attributes.Add("readonly", "readonly");
        txtNewCheckOutDate.Attributes.Add("readonly", "readonly");
        if (!Page.IsPostBack)
        {
            ddlGst.SelectedValue = "0";
            divPaymentDetails.Visible = divBookingInformation.Visible= false;
        }
    }
    protected void FillRoomType()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "FR";
            objHotelBooking.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objHotelBooking.CheckinDate = txtOldChkInDate.Text;
            objHotelBooking.CheckOutDate = txtOldCheckOutDate.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
            }
            ddlRoomType.DataSource = lstHotelBooking;
            ddlRoomType.DataValueField = "RoomType";
            ddlRoomType.DataTextField = "RoomTypeName";
            ddlRoomType.DataBind();
            ddlRoomType.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }
    #endregion

    #region Member Function
    protected void FillExtraPersonDetails()
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
                objHotelBooking.Action = "P";// 
                objHotelBooking.PropertyID = Convert.ToInt32(hfPropertyID.Value);
                objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
                objHotelBooking.CheckinDate = txtOldChkInDate.Text;
                objHotelBooking.CheckOutDate = txtOldCheckOutDate.Text;
                objHotelBooking.BookingRefNo = txtBookingRefNo.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                ddlNoOfExtraPerson.Items.Clear();
                if (lstHotelBooking.Count > 0)
                {
                    hdnPricePerDay.Value = lstHotelBooking[0].ExtraPersonRate.ToString();
                    hdnExtraPersonRate.Value = lstHotelBooking[0].ExtraPersonRate.ToString();
                    for (int i = 1; i <= lstHotelBooking[0].ExtraPersonAllowed; i++)
                    {
                        ddlNoOfExtraPerson.Items.Add(new ListItem(i.ToString(), i.ToString()));
                    }
                    ddlNoOfExtraPerson.Items.Insert(0, new ListItem("--Select--", "0"));
                    tdNoOfExtraPerson.Visible = thNoOfExtraPerson.Visible = tdAction.Visible = thAction.Visible = true;
                }
                else
                {
                    tdNoOfExtraPerson.Visible = thNoOfExtraPerson.Visible = tdAction.Visible = thAction.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }
    public class ExtraPersonMaster
    {
        public int inPropertyId { get; set; }
        public int inCreatedBy { get; set; }
        public string stBookingRefNo { get; set; }

        public decimal dcGSTCharge { get; set; }
        public decimal dcTotalAmt { get; set; }
        public string stMRNo { get; set; }

        public decimal dcAmtPaid { get; set; }

        public string stExtraPersonsDtls { get; set; }
        public string stExtraPersonRoomDtls { get; set; }

        public int inGstPer { get; set; }

    }
    public class ExtraPersonsDtls
    {
        public string stExtraPersonName { get; set; }
        public int inAge { get; set; }
        public string stRelation { get; set; }
    }
    public class ExtraPersonRoomDtls
    {
        public string RoomTypeName { get; set; }
        public int inNo_Person { get; set; }
        public decimal dcExtraPerson_Rate { get; set; }
        public int inPricePerDay { get; set; }
        public int inTotalDays { get; set; }
        public int inRoomTypeId { get; set; }
        public decimal dcAmount { get; set; }
        public decimal dcGST { get; set; }
        public DateTime dtCheckinDate { get; set; }
        public DateTime dtCheckOutDate { get; set; }
    }
    public void SaveExtraPersons()
    {
        List<OfflineHotelBooking>  lstHotelBooking = new List<OfflineHotelBooking>();
        lstHotelBooking = (List<OfflineHotelBooking>)ViewState["PaymentDetails"];
        var results = lstHotelBooking.Where(st => st.TaxType == "GST")
             .Select(st => new OfflineHotelBooking() { TaxType = st.TaxType });
        decimal ldGst = 0;
        decimal ldAmt = 0;
        decimal ldTotalAmt = 0;
        foreach (var  loResult  in lstHotelBooking)
        {
            if (loResult.TaxType == "Base Amount")
            {
                ldAmt = loResult.TaxAmount;
            }
            if (loResult.TaxType == "GST")
            {
                ldGst = loResult.TaxAmount;
            }
            if (loResult.TaxType == "Total Payable")
            {
                ldTotalAmt = loResult.TaxAmount;
            }
        }
        ExtraPersonMaster foExtraPersonMasterReq = new ExtraPersonMaster
        {
            inPropertyId = Convert.ToInt32(hfPropertyID.Value),
            inCreatedBy = Convert.ToInt32(Session["UserId"]),
            stBookingRefNo = txtBookingRefNo.Text.Trim(),
            stExtraPersonRoomDtls = ConvertToRoomDetailsToXML(),
            dcAmtPaid = 0,
            dcGSTCharge =ldGst,
            dcTotalAmt = ldTotalAmt,
            inGstPer=Convert.ToInt32(ddlGst.SelectedValue)
        };
        using (SqlConnection loSqlConnection = new SqlConnection())
        {
            loSqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            using (SqlCommand loSqlCommand = new SqlCommand())
            {
                loSqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                loSqlCommand.Connection = loSqlConnection;
                loSqlCommand.CommandText = "usp_SaveExtraPerson";
                loSqlCommand.Parameters.AddWithValue("@inPropertyId", foExtraPersonMasterReq.inPropertyId);
                loSqlCommand.Parameters.AddWithValue("@inCreatedBy", foExtraPersonMasterReq.inCreatedBy);
                loSqlCommand.Parameters.AddWithValue("@stBookingRefNo", foExtraPersonMasterReq.stBookingRefNo);
                loSqlCommand.Parameters.AddWithValue("@dcGSTCharge", foExtraPersonMasterReq.dcGSTCharge);
                loSqlCommand.Parameters.AddWithValue("@dcTotalAmt", foExtraPersonMasterReq.dcTotalAmt);
                loSqlCommand.Parameters.AddWithValue("@dcAmtPaid", foExtraPersonMasterReq.dcAmtPaid);
                loSqlCommand.Parameters.AddWithValue("@inGstPer", foExtraPersonMasterReq.inGstPer);
                loSqlCommand.Parameters.AddWithValue("@stExtraPersonRoomDtls", foExtraPersonMasterReq.stExtraPersonRoomDtls);
                loSqlCommand.Parameters.Add("@P_MSGOUT", SqlDbType.VarChar, 100);
                loSqlCommand.Parameters["@P_MSGOUT"].Direction = ParameterDirection.Output;
                try
                {
                    loSqlConnection.Open();
                    loSqlCommand.ExecuteNonQuery();
                    string[] rtnVal = new string[2];
                    string RetValue = Convert.ToString(loSqlCommand.Parameters["@P_MSGOUT"].Value);
                    rtnVal = RetValue.Split(',');
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                    if (rtnVal[0] == "1")
                    {
                        try
                        {
                            string lsTotalAmt = ldTotalAmt.ToString();
                            string lsGStAmt = ldGst.ToString();
                            string lsAmt = ldAmt.ToString();
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='../HotelManagement/ExtraPersonPayment.aspx?BookingRefNo=" + txtBookingRefNo.Text.Trim() + "&ExtraPersonId=" + rtnVal[1].ToString() + "&Amount=" + lsAmt + "&Gst=" + lsGStAmt + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                        }
                        catch (Exception ex)
                        {
                           // CommonHelper.ErrorLogs(ex);
                        }

                    }
                }
                catch (SqlException ex)
                {
                    //CommonHelper.ErrorLogs(ex);
                }
                finally
                {
                    loSqlConnection.Close();
                }
            }
        }
    }
    protected void AddBookingDetails()
    {

        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            if (grdBookingDetails.Rows.Count > 0)
            {
                ConvertToList();
            }
            AddBookingDetails1();

            //int roomcount = lstHotelBooking == null ? 0 : lstHotelBooking.Where(l => l.RoomType == Convert.ToInt32(hfRoomType.Value)).Count();

            //if (btnAddmore.Text == "Add More")
            //{
            //    if (roomcount < Convert.ToInt32(hdnGridAvailableRooms.Value))
            //    {
            //        AddBookingDetails1();
            //    }
            //    else
            //    {

            //        msg = "Available room for " + hdnGridRoomType.Value + " is " + hdnGridAvailableRooms.Value + " which you have already added .You can not add more room ."; //"Available room for "+hdnGridRoomType.Value+ " is " + hdnGridAvailableRooms.Value + " which you have already Added.You can not add more room";"You can not add more " + hdnGridRoomType.Value + " . Available Room for " + hdnGridRoomType.Value + " is " + hdnGridAvailableRooms.Value + " which is already Added.";
            //        ScriptManager.RegisterStartupScript(btnAddmore, this.GetType(), "Myalert", "alert('" + msg + "');", true);
            //    }
            //}
            //else 
            //{
            //    AddBookingDetails1();
            //}

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }

    protected void AddBookingDetails1()
    {
        //List<ExtraPersonRoomDtls> loListExtraPersonRoomDtls = new List<ExtraPersonRoomDtls>();
        ExtraPersonRoomDtls loExtraPersonRoomDtls = new ExtraPersonRoomDtls();
        //objHotelBooking = new OfflineHotelBooking();
        loExtraPersonRoomDtls.RoomTypeName = Convert.ToString(ddlRoomType.SelectedItem.Text);
        loExtraPersonRoomDtls.dtCheckinDate = Convert.ToDateTime(txtNewCheckinDate.Text);
        loExtraPersonRoomDtls.dtCheckOutDate = Convert.ToDateTime(txtNewCheckOutDate.Text);
        loExtraPersonRoomDtls.dcExtraPerson_Rate =Convert.ToDecimal(hdnExtraPersonRate.Value);
        loExtraPersonRoomDtls.inRoomTypeId = Convert.ToInt32(ddlRoomType.SelectedValue);
        loExtraPersonRoomDtls.inNo_Person = Convert.ToInt32(ddlNoOfExtraPerson.SelectedValue);
        TimeSpan days = (Convert.ToDateTime(txtNewCheckOutDate.Text) - Convert.ToDateTime(txtNewCheckinDate.Text));
        loExtraPersonRoomDtls.inTotalDays = (days.Days == 0 ? 1 : days.Days);
        loExtraPersonRoomDtls.dcAmount = Convert.ToDecimal(hdnExtraPersonRate.Value) * (Convert.ToInt32(ddlNoOfExtraPerson.SelectedValue) * loExtraPersonRoomDtls.inTotalDays);
        moListExtraPersonRoomDtls.Add(loExtraPersonRoomDtls);
        //if (loExtraPersonRoomDtls.dcAmount > 1001)
        //{
        //    loExtraPersonRoomDtls.dcGST = Convert.ToDecimal(loExtraPersonRoomDtls.dcAmount + (loExtraPersonRoomDtls.dcAmount * 12) / 100);
        //}
        //else
        //{
        //    loExtraPersonRoomDtls.dcGST = 0;
        //}
        //if (btnAddmore.Text == "Add More")
        //{
        //    loListExtraPersonRoomDtls.Add(loExtraPersonRoomDtls);
        //}
        //else
        //{
        //    lstHotelBooking.RemoveAt(rowIndex);
        //    lstHotelBooking.Insert(rowIndex, objHotelBooking);
        //}
        FillGridView(moListExtraPersonRoomDtls);
    }

    private List<OfflineHotelBooking> ConvertToList()
    {
        
        ExtraPersonRoomDtls loExtraPersonRoomDtls = new ExtraPersonRoomDtls();
        foreach (GridViewRow row in this.grdBookingDetails.Rows)
        {

            //objHotelBooking = new OfflineHotelBooking();
            //objHotelBooking.RoomTypeName = row.Cells[1].Text;
            //objHotelBooking.PricePerDay = Convert.ToDecimal(row.Cells[2].Text);
            //objHotelBooking.ExtraPersonRate = Convert.ToDecimal(row.Cells[3].Text);
            //objHotelBooking.RoomType = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomTypeid")).Value);
            //objHotelBooking.Amount = Convert.ToDecimal(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnAmount")).Value);
            //objHotelBooking.TotalCount = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnNoOfExtraPerson")).Value);
            //lstHotelBooking.Add(objHotelBooking);
            loExtraPersonRoomDtls = new ExtraPersonRoomDtls
            {
                RoomTypeName = Convert.ToString(row.Cells[1].Text),
                inRoomTypeId = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomTypeid")).Value),
                dtCheckinDate = DateTime.Parse(row.Cells[2].Text, CultureInfo.GetCultureInfo("en-gb")),
                dtCheckOutDate = DateTime.Parse(row.Cells[3].Text, CultureInfo.GetCultureInfo("en-gb")),
                dcExtraPerson_Rate = Convert.ToDecimal(row.Cells[4].Text),
                inNo_Person = Convert.ToInt32(row.Cells[5].Text),
                inTotalDays = Convert.ToInt32(row.Cells[6].Text),
                dcAmount = Convert.ToDecimal(row.Cells[7].Text)
            };
            moListExtraPersonRoomDtls.Add(loExtraPersonRoomDtls);
        }
        return lstHotelBooking;
    }
    private List<OfflineHotelBooking> RoomPriceConvertToList()
    {

        lstroomBooking = new List<OfflineHotelBooking>();

        foreach (GridViewRow row in this.grdBookingDetails.Rows)
        {

            objHotel = new OfflineHotelBooking();
            objHotel.PricePerDay = Convert.ToDecimal(row.Cells[2].Text);
            objHotel.ExtraPersonRate = Convert.ToDecimal(row.Cells[3].Text) * Convert.ToInt32(row.Cells[7].Text);
            objHotel.Amount = Convert.ToDecimal(row.Cells[2].Text) + (Convert.ToDecimal(row.Cells[3].Text) * Convert.ToInt32(row.Cells[7].Text));
            TimeSpan days = (Convert.ToDateTime(txtNewCheckOutDate.Text) - Convert.ToDateTime(txtNewCheckinDate.Text));
            objHotel.NoOfDay = (days.Days == 0 ? 1 : days.Days);
            lstroomBooking.Add(objHotel);
        }
        return lstroomBooking;
    }
    private string ConvertToRoomDetailsToXML()
    {

        List<ExtraPersonRoomDtls> loListExtraPersonRoomDtls = new List<ExtraPersonRoomDtls>();
        ExtraPersonRoomDtls loExtraPersonRoomDtls = null;
        foreach (GridViewRow row in this.grdBookingDetails.Rows)
        {
            IFormatProvider provider = new System.Globalization.CultureInfo("en-CA", true);
            loExtraPersonRoomDtls = new ExtraPersonRoomDtls
            {
                inRoomTypeId = Convert.ToInt32(((HiddenField)grdBookingDetails.Rows[row.RowIndex].FindControl("hdnRoomTypeid")).Value),
                dtCheckinDate =DateTime.Parse(row.Cells[2].Text, CultureInfo.GetCultureInfo("en-gb")),
                dtCheckOutDate = DateTime.Parse(row.Cells[3].Text, CultureInfo.GetCultureInfo("en-gb")),
                dcExtraPerson_Rate = Convert.ToDecimal(row.Cells[4].Text),
                inNo_Person = Convert.ToInt32(row.Cells[5].Text),
                inTotalDays = Convert.ToInt32(row.Cells[6].Text),
                dcAmount = Convert.ToDecimal(row.Cells[7].Text)
            };
            loListExtraPersonRoomDtls.Add(loExtraPersonRoomDtls);
        }
        return loListExtraPersonRoomDtls.SerializeToXMLString();
    }
    private void FillGridView(List<ExtraPersonRoomDtls> foExtraPersonRoomDtls)
    {
        ClearItem();
        //ViewState["CurrentList"] = foExtraPersonRoomDtls;
        grdBookingDetails.DataSource = foExtraPersonRoomDtls;
        grdBookingDetails.DataBind();
        if (grdBookingDetails.Rows.Count > 0)
        {
            divPaymentDetails.Visible = true;
            chkGST.Visible = true;
        }
        else
        {
            chkGST.Visible = false;
            divPaymentDetails.Visible = false;
        }

    }
    protected void ClearItem()
    {
        //tdAction.Text = "Add More";
        hdnTotalAmount.Value = "0";
        chkGST.Checked = false;
        ddlGst.SelectedValue = "0";
        ddlNoOfExtraPerson.SelectedValue = "0";
        //ddlRoomType.Items.Remove(new ListItem(ddlRoomType.SelectedItem.Text));
    }

    protected void AddExtraPersonDetails()
    {

        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            if ((strRetval = ValidateAddMore1()) == "1")
            {

                if (grdExtraPersonDetails.Rows.Count > 0)
                {
                    ConvertToList1();
                }
                objHotelBooking = new OfflineHotelBooking();
                objHotelBooking.ExtraPersonName = txtName.Text;
                objHotelBooking.Age = txtAge.Text;
                objHotelBooking.Relation = txtRelation.Text;
                if (btnAddmore1.Text == "Add More")
                {
                    lstHotelBooking.Add(objHotelBooking);
                }
                else
                {
                    lstHotelBooking.RemoveAt(rowIndex1);
                    lstHotelBooking.Insert(rowIndex1, objHotelBooking);
                }
                FillGridView1(lstHotelBooking);
            }
            else
            {

                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }

    private List<OfflineHotelBooking> ConvertToList1()
    {
        lstHotelBooking = new List<OfflineHotelBooking>();

        foreach (GridViewRow row in this.grdExtraPersonDetails.Rows)
        {
            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.ExtraPersonName = row.Cells[1].Text;
            objHotelBooking.Age = row.Cells[2].Text;
            objHotelBooking.Relation = row.Cells[3].Text;
            lstHotelBooking.Add(objHotelBooking);
        }
        return lstHotelBooking;
    }
    private void FillGridView1(List<OfflineHotelBooking> listRoomDetails)
    {
        ViewState["CurrentList1"] = listRoomDetails;
        grdExtraPersonDetails.DataSource = listRoomDetails;
        grdExtraPersonDetails.DataBind();
        ClearItem1();
    }
    protected void ClearItem1()
    {
        txtName.Text = string.Empty;
        txtAge.Text = string.Empty;
        txtRelation.Text = string.Empty;
        btnAddmore1.Text = "Add More";
    }

    protected void AddOfflineHotelBooking()
    {
        string strRetval = string.Empty;
        string RetValue = string.Empty;
        string MaxID = string.Empty;
        //ExtraPersonMaster loExtraPersonMaster = null;
        try
        {
            //    //ExtraPersonMaster lo = new OfflineHotelBooking();
            //    //lo.
            //    proxyHotelBooking.HotelBook objProperty = new proxyHotelBooking.ManageProperty();
            //    //List<proxyHotelBooking.ManageProperty> lstProperty = new List<proxyHotelBooking.ManageProperty>();
            //    loExtraPersonMaster = new ExtraPersonMaster()
            //    {
            //        inPropertyId = Convert.ToInt32(hfPropertyID.Value),
            //        dtCheckinDate = Convert.ToDateTime(txtNewCheckinDate.Text),
            //        dtCheckOutDate = Convert.ToDateTime(txtNewCheckOutDate.Text),
            //        inCreatedBy = Convert.ToInt32(Session["UserId"].ToString()),
            //        stBookingRefNo = txtBookingRefNo.Text,
            //        inNo_Person = Convert.ToInt32(ddlNoOfExtraPerson.SelectedItem.Text),
            //        inExtraPerson_Rate = Convert.ToInt32(hdnExtraPersonRate.Value)
            //    };
            //    //objProperty.Action = "RMA";
            //    //objProperty.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            //    //objProperty.XML = ConvertToRoomDetailsToXML();
            //    using (HotelBooking_BLLClient proxy = new HotelBooking_BLLClient())
            //    {
            //        lstProperty = proxy.SaveExtraPerson(objProperty);
            //    }

            //    //if (lstProperty.ToArray().Length > 0)
            //    //{
            //    objHotelBooking.Action = "A";
            //        objHotelBooking.CheckinDate = txtNewCheckinDate.Text;
            //        objHotelBooking.CheckOutDate = txtNewCheckOutDate.Text;
            //        objHotelBooking.CustomerName = txtCustomerNm.Text;
            //        objHotelBooking.MobileNo = txtMobNo.Text;
            //        objHotelBooking.Address = txtAddress.Text;
            //        objHotelBooking.EmailID = txtEmailId.Text;
            //        objHotelBooking.BookingRefNo = txtBookingRefNo.Text;
            //        objHotelBooking.TotalAmount = Convert.ToDecimal(hdnTotalAmount.Value);
            //        objHotelBooking.ExtraPersonRate = Convert.ToDecimal(hdnSubTotalAmount.Value);
            //        objHotelBooking.XMLHotelBookingDetails = ViewState["CurrentList"] == null ? "" : CommonHelper.SerializeToXMLString(ViewState["CurrentList"]);
            //        objHotelBooking.XMLExtraPersonDetails = ViewState["CurrentList1"] == null ? "" : CommonHelper.SerializeToXMLString(ViewState["CurrentList1"]);
            //        objHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                //        {
                RetValue = proxy.AddOfflineHotelDetails(objHotelBooking);
            //        }
            //        string[] rtnVal = new string[2];
            //        rtnVal = RetValue.Split(',');
            //        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
            //        if (rtnVal[0] == "1")
            //        {


            //        }
            //        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='MakePayment.aspx?RefNo=" + rtnVal[1].ToString() + "&Amount=" + hdnTotalAmount.Value + "&BookingId=" + rtnVal[2].ToString() + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
            //    //}
            //    //else
            //    //{
            //    //    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "Myalert", "alert('" + strRetval + "');", true);
            ////}
        }

        catch (FaultException ex)
        {
            objHotelBooking = null; strRetval = null;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        finally { objHotelBooking = null; }
    }

    protected string ValidateAddMore1()
    {
        try
        {

            strRetval = CommonHelper.ValidateTextbox_NonMandatory_Alphabets(txtName, "Name ", 100);
            if (strRetval != "PASS")
            {
                return strRetval;
            }



            strRetval = CommonHelper.ValidateTextbox_NonMandatory_Numbers(txtAge, "Age ", 4);
            if (strRetval != "PASS")
            {
               // txtIdentiFicationNo.Focus();
                return strRetval;
            }
            strRetval = CommonHelper.ValidateTextbox_NonMandatory_Alphabets(txtRelation, "Relation ", 50);
            if (strRetval != "PASS")
            {
                return strRetval;
            }



            return "1";
        }
        catch {
            return "";// ddlHotelName.ClientID + ";Sorry ! You can not Book Hotel !";
        }
    }

    protected void GetTaxAmount(int fiGstRate)
    {

        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotelBooking.TaxType = "Base Amount";
            objHotelBooking.TaxAmount = Convert.ToDecimal(hdnTotalAmount.Value);
            lstHotelBooking.Add(objHotelBooking);
            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "GST";
            decimal ldcGST = 0;
            if (fiGstRate == 0)
            {
                ldcGST = 0;
                objHotelBooking.TaxAmount = 0;
            }
            //if (Convert.ToDecimal(hdnTotalAmount.Value) > 1001)
            //{
                
            //    ldcGST= (Convert.ToDecimal(hdnTotalAmount.Value) * fiGstRate / 100);
            //    objHotelBooking.TaxAmount = (Convert.ToDecimal(hdnTotalAmount.Value) * 12 / 100);
            //}
            else
            {
                ldcGST = (Convert.ToDecimal(hdnTotalAmount.Value) * fiGstRate / 100);
                objHotelBooking.TaxAmount = (Convert.ToDecimal(hdnTotalAmount.Value) * fiGstRate / 100);
            }
            lstHotelBooking.Add(objHotelBooking);

            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Sub Total";
            objHotelBooking.TaxAmount = Convert.ToDecimal(hdnTotalAmount.Value) + ldcGST;
            lstHotelBooking.Add(objHotelBooking);

            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Rounded Up(-)";
            objHotelBooking.TaxAmount = 0;
            lstHotelBooking.Add(objHotelBooking);

            objHotelBooking = new OfflineHotelBooking();
            objHotelBooking.TaxType = "Total Payable";
            objHotelBooking.TaxAmount = Convert.ToDecimal(hdnTotalAmount.Value) + ldcGST;
            lstHotelBooking.Add(objHotelBooking);

            ViewState["PaymentDetails"] = lstHotelBooking;
            hdnSubTotalAmount.Value = Convert.ToString(Convert.ToDecimal(hdnTotalAmount.Value)+ldcGST);
            grdPaymentDetails.DataSource = lstHotelBooking;
            grdPaymentDetails.DataBind();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);

        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }
    }
    #endregion

    protected void btnCheckAvialability_Click(object sender, EventArgs e)
    {
        try
        {
            divBookingInformation.Visible = false;
            if (String.IsNullOrEmpty(txtNewCheckinDate.Text))
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkin date cannot be empty');", true);
                return;
            }
            else if (String.IsNullOrEmpty(txtNewCheckOutDate.Text))
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkout date cannot be empty');", true);
                return;
            }
            //else if (Convert.ToDateTime(txtNewCheckinDate.Text) > Convert.ToDateTime(txtOldChkInDate.Text))
            //{
            //    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkin date cannot be more than previous checkin date');", true);
            //    return;
            //}
            else if (Convert.ToDateTime(txtNewCheckinDate.Text) < Convert.ToDateTime(txtOldChkInDate.Text))
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkin date cannot be less than previous checkin date');", true);
                return;
            }
            else if (Convert.ToDateTime(txtNewCheckOutDate.Text) > Convert.ToDateTime(txtOldCheckOutDate.Text))
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkout date cannot be more than previous checkout date');", true);
                return;
            }
            else if (Convert.ToDateTime(txtNewCheckOutDate.Text) < Convert.ToDateTime(txtNewCheckinDate.Text))
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkout date cannot be less than new checkin date');", true);
                return;
            }
            else if (Convert.ToDateTime(txtNewCheckOutDate.Text) < Convert.ToDateTime(txtNewCheckinDate.Text))
            {
                ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkout date cannot be more than less checkout date');", true);
                return;
            }
            FillRoomType();
            divBookingInformation.Visible = true;
            FillExtraPersonDetails();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    protected void ddlRoomType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlRoomType.SelectedValue == "0")
        {
            ddlNoOfExtraPerson.Items.Clear();
            ddlRoomType.ClearSelection();
            ddlNoOfExtraPerson.Items.Insert(0, new ListItem("--Select--", "0"));
            return;
        }
        if (String.IsNullOrEmpty(txtNewCheckinDate.Text))
        {
            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkin date cannot be empty');", true);
            ddlRoomType.ClearSelection();
            ddlRoomType.Items.FindByValue("0").Selected = true;
            return;
        }
        else if (String.IsNullOrEmpty(txtNewCheckOutDate.Text))
        {
            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkout date cannot be empty');", true);
            ddlRoomType.ClearSelection();
            ddlRoomType.Items.FindByValue("0").Selected = true;
            return;
        }
        //else if (Convert.ToDateTime(txtNewCheckinDate.Text) > Convert.ToDateTime(txtOldChkInDate.Text))
        //{
        //    ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkin date cannot be more than previous checkin date');", true);
        //    return;
        //}
        else if (Convert.ToDateTime(txtNewCheckinDate.Text) < Convert.ToDateTime(txtOldChkInDate.Text))
        {
            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkin date cannot be less than previous checkin date');", true);
            ddlRoomType.ClearSelection();
            ddlRoomType.Items.FindByValue("0").Selected = true;
            return;
        }
        else if (Convert.ToDateTime(txtNewCheckOutDate.Text) > Convert.ToDateTime(txtOldCheckOutDate.Text))
        {
            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkout date cannot be more than previous checkout date');", true);
            return;
        }
        else if (Convert.ToDateTime(txtNewCheckOutDate.Text) < Convert.ToDateTime(txtNewCheckinDate.Text))
        {
            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkout date cannot be less than new checkin date');", true);
            ddlRoomType.ClearSelection();
            ddlRoomType.Items.FindByValue("0").Selected = true;
            return;
        }
        else if (Convert.ToDateTime(txtNewCheckOutDate.Text) < Convert.ToDateTime(txtNewCheckinDate.Text))
        {
            ScriptManager.RegisterStartupScript(btnSubmit, this.GetType(), "", "alert('New checkout date cannot be more than less checkout date');", true);
            ddlRoomType.ClearSelection();
            ddlRoomType.Items.FindByValue("0").Selected = true;
            return;
        }


        try
        {
            FillExtraPersonDetails();
            objHotelBooking = new OfflineHotelBooking();
            lstHotelBooking = new List<OfflineHotelBooking>();
            //objProperty.Action = "CA";
            //objProperty.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            //objProperty.FromDate = txtOldCheckOutDate.Text;
            //objProperty.ToDate = txtNewCheckOutDate.Text;
            //using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            //{
            //    lstProperty = proxy.ViewPropertyManage(objProperty);
            //}
            //hdnGridAvailableRooms.Value = lstProperty.Where(r => r.RoomConfigID == Convert.ToInt32(ddlRoomType.SelectedValue)).Select(r => r.AvailableRooms).FirstOrDefault().ToString();
            //hdnGridRoomType.Value = ddlRoomType.SelectedItem.Text;

            objHotelBooking.Action = "CEP";// check extra person is allowed (taken already ) 
            objHotelBooking.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objHotelBooking.RoomType = Convert.ToInt32(ddlRoomType.SelectedValue);
            objHotelBooking.CheckinDate = txtNewCheckinDate.Text;
            objHotelBooking.CheckOutDate = txtNewCheckOutDate.Text;
            objHotelBooking.BookingRefNo = txtBookingRefNo.Text;
            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                if (lstHotelBooking.Count > 0)
                {
                    tdNoOfExtraPerson.Visible = thNoOfExtraPerson.Visible = tdAction.Visible = thAction.Visible = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Already taken extra person during this date');", true);
                }
                else
                {
                    tdNoOfExtraPerson.Visible = thNoOfExtraPerson.Visible = tdAction.Visible = thAction.Visible = true;

                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

    }
    protected void grdCheckAvailability_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnAvailableRooms = (HiddenField)e.Row.FindControl("hdnAvailableRooms");
            Label lblRooms = (Label)e.Row.FindControl("lblRooms");
            System.Web.UI.HtmlControls.HtmlControl divBook = (System.Web.UI.HtmlControls.HtmlControl)e.Row.FindControl("divBook");
            if (hdnAvailableRooms.Value == "0")
            {
                divBook.Visible = false;
                lblRooms.Visible = true;
                lblRooms.Text = "All Rooms Booked";
            }
            else
            {
                divBook.Visible = true;
                lblRooms.Visible = false;
            }
        }
    }
    protected void btnAddmore_Click(object sender, EventArgs e)
    {
        
        bool isValueExist = false;
        for (int i = 0; i < grdBookingDetails.Rows.Count; i++)
        {
            String lsRoomType = grdBookingDetails.Rows[i].Cells[1].Text;
            if (lsRoomType == ddlRoomType.SelectedItem.Text)
            {
                isValueExist = true;
                break;
            }
        }
        if(isValueExist)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Already added in the list');", true);
            return;
        }
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        moListExtraPersonRoomDtls = new List<ExtraPersonRoomDtls>();
        try
        {
            AddBookingDetails();
            GetTaxAmount(Convert.ToInt32(ddlGst.SelectedValue));
            //if (!String.IsNullOrEmpty(txtGST.Text))
            //{
            //    GetTaxAmount(Convert.ToInt32(txtGST.Text.Trim()));
            //}
            //else
            //{
            //    GetTaxAmount(0);
            //}
            //RateBreakUp();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objHotelBooking = null;
            lstHotelBooking = null;
        }

    }

    private void RateBreakUp()
    {
        objHotel = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        lstroomBooking = new List<OfflineHotelBooking>();
        try
        {
            objHotel.Action = "R";
            objHotel.PropertyID = Convert.ToInt32(hfPropertyID.Value);
            objHotel.CheckinDate = hfCheckOutDate.Value;
            objHotel.CheckOutDate = txtOldCheckOutDate.Text;
            lstroomBooking = ConvertToList();
            objHotel.XMLHotelBookingDetails = lstroomBooking == null ? "" : lstroomBooking.SerializeToXMLString();

            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetRateBreakUp(objHotel);
            }

            GrdRateBreakUp.DataSource = lstHotelBooking;
            GrdRateBreakUp.DataBind();

            if (GrdRateBreakUp.Rows.Count > 0)
            {
                List<OfflineHotelBooking> result = lstHotelBooking.GroupBy(l => l.Relation).Select(cl => new OfflineHotelBooking { Relation = cl.First().Relation, TotalAmount = cl.Sum(c => c.TotalAmount), }).ToList();
                string TotalTax = string.Empty;
                foreach (OfflineHotelBooking item in result)
                {
                    TotalTax = item.Relation + "-" + item.TotalAmount + "</br>" + TotalTax;
                }
                Label lblTTotalAmount = (Label)GrdRateBreakUp.FooterRow.FindControl("lblTTotalAmount");

                lblTTotalAmount.Text = TotalTax;
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "msg", "<script>alert('" + ex.Message + "');</script>", false);
        }
    }

    protected void btnAddmore1_Click(object sender, EventArgs e)
    {

        AddExtraPersonDetails();
    }

    protected void grdBookingDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        List<OfflineHotelBooking> objList = new List<OfflineHotelBooking>();
        objList = ConvertToList();
        objList.RemoveAt(e.RowIndex);
        //FillGridView(objList);
        GetTaxAmount(Convert.ToInt16(ddlGst.SelectedValue));
        //RateBreakUp();
    }

    protected void grdBookingDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        rowIndex = e.RowIndex;
        ddlNoOfExtraPerson.SelectedValue = ((HiddenField)grdBookingDetails.Rows[e.RowIndex].FindControl("hdnNoOfExtraPerson")).Value;
        //btnAddmore.Text = "Update";
    }

    protected void grdExtraPersonDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        List<OfflineHotelBooking> objList = new List<OfflineHotelBooking>();
        objList = ConvertToList1();
        objList.RemoveAt(e.RowIndex);
        FillGridView1(objList);
    }

    protected void grdExtraPersonDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        rowIndex1 = e.RowIndex;
        txtName.Text = ((HiddenField)grdExtraPersonDetails.Rows[e.RowIndex].FindControl("hdnExtraPersonName")).Value;
        txtAge.Text = ((HiddenField)grdExtraPersonDetails.Rows[e.RowIndex].FindControl("hdnAge")).Value;
        txtRelation.Text = ((HiddenField)grdExtraPersonDetails.Rows[e.RowIndex].FindControl("hdnRelation")).Value;
        btnAddmore1.Text = "Update";
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //AddOfflineHotelBooking();'
        SaveExtraPersons();

    }

    protected void grdBookingDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //lgTots += Convert.ToInt32(Convert.ToDecimal(row.Cells[7].Text));
            HiddenField hdnAmount = (HiddenField)e.Row.FindControl("hdnAmount");
            lgTots += Convert.ToDecimal(hdnAmount.Value);
            HiddenField hfGST = (HiddenField)e.Row.FindControl("hfGST");
            moGST += Convert.ToDecimal(hfGST.Value);

        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            hdnTotalAmount.Value = lgTots.ToString();
            //hfGstAmt.Value = 0;
        }
    }
    
    protected void rbtnExtraPersonAllowed_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (rbtnExtraPersonAllowed.SelectedValue == "0")
        //{
        //    thNoOfExtraPerson.Visible = false;
        //    tdNoOfExtraPerson.Visible = false;
        //    ddlNoOfExtraPerson.SelectedValue = "0";
        //}
        //else
        //{
        //    thNoOfExtraPerson.Visible = true;
        //    tdNoOfExtraPerson.Visible = true;
        //}
    }

    protected void GrdRateBreakUp_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label slNo = (Label)e.Row.FindControl("lblRoomId");
            e.Row.Cells[0].Text = (Convert.ToInt32(slNo.Text) + 1).ToString();

        }

    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        SqlConnection loSqlConnection = null;
        if (!String.IsNullOrEmpty(txtBookingRefNo.Text.Trim()))
        {
            try
            {
                using (loSqlConnection = new SqlConnection())
                {
                    loSqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
                    using (SqlCommand loSqlCommand = new SqlCommand())
                    {
                        loSqlCommand.CommandType = System.Data.CommandType.Text;
                        loSqlCommand.Connection = loSqlConnection;
                        loSqlCommand.CommandText = "select COUNT(*) from Invoice where stBookingRefNo='" + txtBookingRefNo.Text.Trim() + "'";
                        loSqlConnection.Open();
                        if (Convert.ToInt16(loSqlCommand.ExecuteScalar()) > 0)
                        {
                            loSqlConnection.Close();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Sorry you cannot add extra person which has already check out from the hotel');", true);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
                try
                {
                    using (loSqlConnection = new SqlConnection())
                    {
                        loSqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
                        using (SqlCommand loSqlCommand = new SqlCommand())
                        {
                            loSqlCommand.CommandType = System.Data.CommandType.Text;
                            loSqlCommand.Connection = loSqlConnection;
                            loSqlCommand.CommandText = "select COUNT(*) from ExtraPersonMaster where stBookingRefNo='" + txtBookingRefNo.Text.Trim() + "'";
                            loSqlConnection.Open();
                            if (Convert.ToInt16(loSqlCommand.ExecuteScalar()) > 0)
                            {
                                loSqlConnection.Close();
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('already added extra person');", true);
                                return;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {

                }

                ClearItem();
            divPaymentDetails.Visible = false;
            divBookingInformation.Visible = false;
            grdBookingDetails.DataSource = null;
            grdBookingDetails.DataBind();
            txtAddress.Text = txtCustomerNm.Text = txtEmailId.Text = txtHotelName.Text = txtMobNo.Text = txtOldCheckOutDate.Text = txtNewCheckinDate.Text = txtNewCheckOutDate.Text = string.Empty;
            chkGST.Visible = btnCalGst.Visible = ddlGst.Visible = false;
            grdPaymentDetails.DataSource = null;
            grdPaymentDetails.DataBind();
            if (!String.IsNullOrEmpty(txtBookingRefNo.Text.Trim()))
            {
                objHotelBooking = new OfflineHotelBooking();
                objHotelBooking.Action = "HPD";
                objHotelBooking.BookingRefNo = txtBookingRefNo.Text.Trim();
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    lstHotelBooking = proxy.GetOfflineHotelBooking(objHotelBooking);
                }
                if (lstHotelBooking != null && lstHotelBooking.Count > 0)
                {
                    var r = lstHotelBooking[0];
                    //if (Convert.ToDateTime(r.CheckOutDate) >= DateTime.Now)
                    //{
                    txtCustomerNm.Text = r.CustomerName;
                    txtMobNo.Text = r.MobileNo;
                    txtAddress.Text = r.Address;
                    txtHotelName.Text = r.PropertyName;
                    txtOldChkInDate.Text = r.CheckinDate;
                    txtOldCheckOutDate.Text = r.CheckOutDate;
                    hfCheckOutDate.Value = r.CheckOutDate;
                    txtCheckinTime.Text = r.CheckinTime;
                    txtEmailId.Text = r.EmailID;
                    txtBookingRefNo.Text = r.BookingRefNo;
                    hfPropertyID.Value = Convert.ToString(r.PropertyID);
                    hfRoomType.Value = Convert.ToString(r.RoomType);
                    //}
                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Already checked out');", true);
                    //}
                    FillRoomType();
                    divBookingInformation.Visible = true;
                }
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Enter Booking Refrence No');", true);
        }
    }
    //protected void chkSelectSingle_CheckedChanged(object sender, EventArgs e)
    //{
    //    int i = 0;
    //    for (; i < grdBookingDetails.Rows.Count; i++)
    //    {
    //        CheckBox chk = (CheckBox)grdBookingDetails.Rows[i].Cells[0].FindControl("chkSelectSingle");
    //        if (chk.Checked)
    //        {
    //            break;
    //        }
    //        else
    //        {
    //            break;
    //        }
    //    }
    //}

    protected void chkGST_CheckedChanged(object sender, EventArgs e)
    {
        ddlGst.ClearSelection();
        ddlGst.Items.FindByValue("0").Selected = true;
        if (chkGST.Checked)
        {
            //ddlGst.ClearSelection();
            //ddlGst.Items.FindByValue("0").Selected = true;
            ddlGst.Visible =btnCalGst.Visible= true;
        }
        else
        {
            //txtGST.Text = "0";
            ddlGst.Visible = btnCalGst.Visible = false;
            if (grdBookingDetails.Rows.Count > 0)
            {
                GetTaxAmount(0);
            }
        }
    }

    protected void btnCalGst_Click(object sender, EventArgs e)
    {
        if (grdBookingDetails.Rows.Count > 0)
        {
            GetTaxAmount(Convert.ToInt32(ddlGst.SelectedValue));
            //if (chkGST.Checked)
            //{

            //    if (!String.IsNullOrEmpty(txtGST.Text))
            //    {
            //        GetTaxAmount(Convert.ToInt32(ddlGst.SelectedValue));
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Please add GST charge in %');", true);
            //    }
            //}
            //else
            //{
            //    GetTaxAmount(0);
            //}
        }
    }
}
