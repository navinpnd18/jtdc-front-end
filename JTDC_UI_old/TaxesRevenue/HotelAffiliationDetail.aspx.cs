#region Page Info
//**********************************************************************************************
// File Name             : HotelAffiliationDetail.aspx.cs
// Description           : This page View Hotel Affiliation Detail
// Created by            :  Subhashree Chinaray
// Created on            :  03/11/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PaymentGetwayReport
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
using System.Configuration;
public partial class TaxesRevenue_HotelAffiliationDetail : System.Web.UI.Page
{
    HotelAffiliationE objAff = new HotelAffiliationE();
    List<HotelAffiliationE> list = new List<HotelAffiliationE>();
    int pageIndex, pageSize;
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["intpropertyid"]))
            {

                GetData();
                FillFacilityGridView();
                FillRoomGridView();
                FillDocument();
            }
        }
    }
    protected void FillFacilityGridView()
    {
        objAff.Action = "F";
        objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetHotelAffiliation(objAff);
        }
        grdFacility.DataSource = list;
        grdFacility.DataBind();
    }

    protected void FillDocument()
    {
        objAff.Action = "D";
        objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetHotelAffiliation(objAff);
        }
        grdDocu.DataSource = list;
        grdDocu.DataBind();

    }
    protected void FillRoomGridView()
    {
        objAff.Action = "R";
        objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetHotelAffiliation(objAff);
        }
        grdRoom.DataSource = list;
        grdRoom.DataBind();

    }


    protected void GetData()
    {

        try
        {
            objAff.Action = "HAP";
            objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetHotelAffiliation(objAff);
            }


            if (list.Count > 0)
            {

                foreach (var item in list)
                {


                    lblAppNo.Text = item.vchapplicationno;
                    lblHotelNm.Text = item.UnitName;
                    lblAdress.Text = item.Address;
                    lblContactPerson.Text = item.ContactPerson;
                    lblMbl.Text = item.MobileNo;

                    lblApprAuth.Text = item.vchactiontakenby;
                    if (item.intApprovalSts == 0)
                    {
                        lblApprSts.Text = "Approved";

                    }
                    else if (item.intApprovalSts == 10)
                    {
                        lblApprSts.Text = "Rejected";
                    }
                    else
                    {
                        lblApprSts.Text = "Pending";
                    }

                    if (item.intPaymentSts == 1)
                    {
                        lblPaysts.Text = "Paid";

                    }
                    else if (item.intPaymentSts == 0)
                    {
                        lblPaysts.Text = "Pending";
                    }

                    lblBnkNm.Text = item.BankName;
                    lblBrnchNm.Text = item.vchBranchName;
                    lblIFSCCode.Text = item.vchIFSCCode;
                    lblAccntNo.Text = item.vchAcccountNo;

                    lblApprDt.Text = item.dtmapproveddt;
                    lblContractFrm.Text = item.dtmcontractstarteddt;
                    lblContractTo.Text = item.dtmcontractendeddt;
                    if (item.intBlockSts == 0)
                    {
                        lblBlkSts.Text = "Unblocked";

                    }
                    else if (item.intBlockSts == 1)
                    {
                        lblBlkSts.Text = "Blocked";
                    }
                    lblEfftvdt.Text = item.vchEffectiveDt;
                    lblTdate.Text = item.facility;
                    lblTmessage.Text = item.vchRoomTypeDesc;
                    lblTref.Text = item.vchRemark;
                    lblBref.Text = item.vchRoomType;
                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }

    protected void grdFacility_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }

    protected void grdRoom_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }

    protected void grdDocu_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
            System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
            HiddenField hdnFilePath = (HiddenField)e.Row.FindControl("hdnFilePath");
            if (hdnFilePath.Value != "")
            {
                divDoc.Visible = true;
                //anchView.InnerHtml = hdnFilePath.Value;
                anchView.InnerHtml = "Download Link";

                // anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
                anchView.HRef = ConfigurationManager.AppSettings["imgHotelAffiliation"].ToString() + hdnFilePath.Value;
            }
            else
            {
                divDoc.Visible = false;
            }
        }
    }

}