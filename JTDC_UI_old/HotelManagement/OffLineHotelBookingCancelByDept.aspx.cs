#region Page Info
//**********************************************************************************************
// File Name             : OffLineHotelBookingCancelByDept.aspx.cs
// Description           :  Off Line HotelBooking Cancel By Dept
// Created by            : Subhashree Chinaray
// Created on            : 14-Nov-2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_HM_Offline_CANCELBYDEPT
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using HotelManagement;
using System.Globalization;
using System.Configuration;
using esms_client;
using MailEngine;
public partial class HotelManagement_OffLineHotelBookingCancelByDept : System.Web.UI.Page
{
    #region Member Variable
    ManageProperty objProperty = new ManageProperty();
    List<ManageProperty> lstProperty = new List<ManageProperty>();
    OfflineHotelBooking objHotelBooking = new OfflineHotelBooking();
    List<OfflineHotelBooking> lstHotelBooking = new List<OfflineHotelBooking>();
    private int pageSize = 10;
    private int pageIndex = 1;
    private int tableDataCount
    {
        get
        {
            return ViewState["PAGE.SIZE"] == null ? 10 : int.Parse(ViewState["PAGE.SIZE"].ToString());
        }
        set { ViewState["PAGE.SIZE"] = value; }
    }
    string TICEmail = ConfigurationManager.AppSettings["TICEmail"];
    string DGMEmail = ConfigurationManager.AppSettings["DGMEmail"];
    string LogInUrl = ConfigurationManager.AppSettings["LogInUrl"];
    string SMSBit = ConfigurationManager.AppSettings["SMSBit"];
    string MailBit= ConfigurationManager.AppSettings["MailBit"];
    bool smsFlag = true;
    bool mailFlag = true;
    string strRetval = string.Empty;
    string RetValue = string.Empty;
    string MaxID = string.Empty;
    string MobileNos = string.Empty;
    string EmailIds = string.Empty;
    #endregion

    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(1000);
        txtChkIn.Attributes.Add("readonly", "readonly");
      
        ApplyPaging();
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["PgIndx"]))
            {
                pageIndex = int.Parse(Request.QueryString["PgIndx"]);
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PgSize"]))
            {
                pageSize = Convert.ToInt32(Request.QueryString["PgSize"]);
                ddlsize.SelectedValue = Request.QueryString["PgSize"].ToString();
            }
            txtChkIn.Text = DateTime.Now.AddDays(1).ToString("dd-MMM-yyyy");
            FillUnit();
            FillGridView(pageIndex, pageSize);
        }
    }
    #endregion

    #region Member Function
    protected void FillUnit()
    {
        objProperty = new ManageProperty();
        lstProperty = new List<ManageProperty>();
        try
        {
            objProperty.Action = "GU";
            objProperty.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstProperty = proxy.ViewPropertyManage(objProperty);
            }
            ddlHotelName.DataSource = lstProperty;
            ddlHotelName.DataValueField = "PropertyID";
            ddlHotelName.DataTextField = "UnitName";
            ddlHotelName.DataBind();
            ddlHotelName.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objProperty = null;
            lstProperty = null;
        }
    }

    protected void FillGridView(int pageIndex, int PageSize)
    {
        objHotelBooking = new OfflineHotelBooking();
        lstHotelBooking = new List<OfflineHotelBooking>();
        try
        {

            objHotelBooking.Action = "OBD";
            objHotelBooking.PropertyID = Convert.ToInt32(ddlHotelName.SelectedValue);
            objHotelBooking.CheckinDate = txtChkIn.Text;
            objHotelBooking.PageNo = 1;
            objHotelBooking.PageSize = 10;
            if (ddlsize.SelectedValue != "10")
            {
                objHotelBooking.PageSize = Convert.ToInt32(ddlsize.SelectedValue);
            }
            else
            {
                objHotelBooking.PageSize = 10;
            }
            objHotelBooking.PageNo = pageIndex;

            using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
            {
                lstHotelBooking = proxy.GetOfflineBookingToCancelByDept(objHotelBooking);
            }
            grdConsolidated.DataSource = lstHotelBooking;
            grdConsolidated.DataBind();
            if (grdConsolidated.Rows.Count > 0)
            {
                btncancel.Visible = true;
                divContent.Visible = true;
                divPagingShow.Visible = true;
                divPaging.Visible = true;

                hdnCurrentIndex.Value = pageIndex.ToString(CultureInfo.InvariantCulture);
                uclPager.AddPageLinks(Convert.ToInt32(lstHotelBooking[0].TotalCount), pageSize, pageIndex);
                ShowPageIndex(pageIndex, pageSize, Convert.ToInt32(lstHotelBooking[0].TotalCount));
            }
            else
            {
                btncancel.Visible = false;
                divContent.Visible = false;
                divPagingShow.Visible = false;
                divPaging.Visible = false;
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
    #endregion


    #region Pagination
    /// <summary>
    /// To aplly Paging to GridView
    /// </summary>
    protected void ApplyPaging()
    {
        this.uclPager.PaginationLinkClicked += new EventHandler(paginationLink_Click);
        int tableDataCount = 1;
        string defaultInitialValueForHiddenControl = "Blank Value";
        int indexFromPreviousDataRetrieval = 1;
        if (!String.Equals(hdnCurrentIndex.Value, defaultInitialValueForHiddenControl))
        {
            indexFromPreviousDataRetrieval = Convert.ToInt32(hdnCurrentIndex.Value, CultureInfo.InvariantCulture);
        }
        uclPager.PreviousIndex = indexFromPreviousDataRetrieval;
        uclPager.PreAddAllLinks(tableDataCount, pageSize, indexFromPreviousDataRetrieval);
    }
    /// <summary>
    /// To show the no of records in a label 
    /// </summary>
    /// <param name="pageNumber"></param>
    /// <param name="pageSize"></param>
    /// <param name="totalRecords"></param>
    private void ShowPageIndex(int pageNumber, int pageSize, int totalRecords)
    {

        litStart.Text = (((pageNumber - 1) * pageSize) + 1).ToString();
        litTotalRecord.Text = totalRecords.ToString();
        int last = (((pageNumber - 1) * pageSize) + pageSize);
        litEnd.Text = (last > totalRecords ? totalRecords : last).ToString();
        hdnTotalCount.Value = ((totalRecords % pageSize) > 0 ? (totalRecords / pageSize) + 1 : (totalRecords / pageSize)).ToString();
    }


    /// <summary>
    /// TO handle page index click event 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void paginationLink_Click(object sender, EventArgs e)
    {
        //When link is clicked, set the pageIndex from user control property
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        pageIndex = uclPager.CurrentClickedIndex;
        FillGridView(pageIndex, pageSize);
    }
    protected void ddlsize_SelectedIndexChanged(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(ddlsize.SelectedValue);
        FillGridView(pageIndex, pageSize);
    }
    #endregion



    protected void btnShow_Click(object sender, EventArgs e)
    {
        FillGridView(pageIndex, pageSize);
    }
    protected void btncancel_Click(object sender, EventArgs e)
    {
        try
        {
            objHotelBooking = new OfflineHotelBooking();
            string List = string.Empty;
            for (int x = 0; x <= grdConsolidated.Rows.Count - 1; x++)
            {
                CheckBox chk = (CheckBox)grdConsolidated.Rows[x].FindControl("chkSelectSingle");
                if (chk.Checked == true)
                {
                    List = grdConsolidated.DataKeys[grdConsolidated.Rows[x].RowIndex].Value.ToString().Trim() + "," + List;
                }
            }
            if (!string.IsNullOrEmpty(List))
            {
                List = List.Trim(',');
                objHotelBooking.Action = "OCHD";
                objHotelBooking.Remarks = List;
                objHotelBooking.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (OfflineHotelBookingBLLClient proxy = new OfflineHotelBookingBLLClient())
                {
                    RetValue = proxy.CancelHotelBooking(objHotelBooking);
                }
                string[] rtnVal = new string[3];
                rtnVal = RetValue.Split('-');
                strRetval = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                /// Mail  and SMS for Cancel
                MobileNos = rtnVal[1];
                EmailIds = rtnVal[2];

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------
                try
                {
                    ConfigureSMSForCancellation();
                }
                catch (Exception)
                {
                    smsFlag = false;
                }

                ///////----------------------------------------------------------------------------SMS Coding----------------------------------------------------------------------------



                ///////////---------------------Send Mail
                //===========================================================================================================================================

                if (MailBit == "Y")
                {
                    string From = TICEmail;
                    string To =EmailIds;//hdnUserMailId.Value;
                    string mailbody = txtEmailCont.Text;//"We wish to inform you that your Tour Package against your booking reference number " + hdnBookingRefno.Value + " has been cancelled successfully as per your request. The refund amount will be refunded back to your respective account as per cancellation rules shortly.";

                    //PopulateBody(hdnBookingRefno.Value);

                    CommonMail mail = new CommonMail();

                    try
                    {

                        CommonHelper.SendBulkEMail(TICEmail, To, "Cancel Hotel Booking Confirmation", null, mailbody, "", "", "");

                    }
                    catch (Exception)
                    {
                        mailFlag = false;
                    }
                }

                //===========================================================================================================================================

                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strRetval + "');window.location='OffLineHotelBookingCancelByDept.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
            }

        }
        catch (Exception ex)
        {
            throw ex;

        }
        finally
        {
            objHotelBooking = null;
           
        }
        //FillGridview(pageIndex, pageSize);
    }
    protected void ConfigureSMSForCancellation()
    {

        //var values = Cast(obj, new { FromSms = "", ToSms = "" });

        SMSGateway objGateway = new SMSGateway();

        try
        {

         //SMSGetwayTour.sendSingleSMS(hdnMob.Value, "Your Tour Package against your booking no " + hdnBookingRefno.Value + " has been cancelled Successfully.");
            if (SMSBit == "Y")
            {
                SMSGetwayTour.sendBulkSMS(MobileNos, txtSMSCont.Text);
            }
        
        }
        catch (Exception ex)
        {
            throw ex;
            // ClientScript.RegisterStartupScript(this.GetType(), "alert", HtmlHelper.FormarMessage("EXCEPTION: " + ex.GetType().Name + " - " + ex.Message));
        }
        finally
        {
            objGateway = null;
        }

    }
    protected void txtChkIn_TextChanged(object sender, EventArgs e)
    {
        if (txtChkIn.Text == string.Empty)
        {
            txtChkIn.Focus();
            ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Check In Date can not left blank');", true);
        }

        else
        {
            if (!(Convert.ToDateTime(txtChkIn.Text) > DateTime.Now.Date))
            {
                txtChkIn.Text = string.Empty;
                txtChkIn.Focus();
                ScriptManager.RegisterStartupScript(this, typeof(Page), "validateMsessage", "alert('Check In date should be future date');", true);

            }
        }
    }
}