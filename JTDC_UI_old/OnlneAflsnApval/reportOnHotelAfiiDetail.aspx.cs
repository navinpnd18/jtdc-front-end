#region Page Info
//**********************************************************************************************
// File Name             : reportOnHotelAfiiDetail.aspx
// Description           : This page display  details of Hotel Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  04/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_HOTEL_AFFILIATION_DETAILS
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Configuration;



public partial class OnlneAflsnApval_reportOnHotelAfiiDetail : System.Web.UI.Page
{
    #region MemberVariable
    HotelAffiliationE objAff = new HotelAffiliationE();
    List<HotelAffiliationE> list = new List<HotelAffiliationE>();
    int pageIndex, pageSize;
    string Downloadurl;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region PageLoad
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

    #endregion


    #region MemberFunction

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
                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }


    #endregion


    #region PageEvent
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
            //System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
            HiddenField hdnFilePath = (HiddenField)e.Row.FindControl("hdnFilePath");
            if (hdnFilePath.Value != "")
            {
                divDoc.Visible = true;
                //anchView.InnerHtml = hdnFilePath.Value;
                //anchView.InnerHtml = "Download Link";

                // anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
               // anchView.HRef = ConfigurationManager.AppSettings["imgHotelAffiliation"].ToString() + hdnFilePath.Value;
            }
            else
            {
                divDoc.Visible = false;
            }
        }
    }
    protected void Download_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");
        HiddenField hdnDoc = (HiddenField)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("hdnFilePath");


        Downloadurl = "../Download.ashx?fid=" + hdnDoc.Value + "&fnm=PropertyManagement&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;

        //string url = "UploadPhotoVideo.aspx?CId=" + Server.UrlEncode(DownloadLnk.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&TourType=" + ddltourtype.SelectedValue + "&PkgNm=" + Server.UrlEncode(ddlTourPackage.SelectedValue);
        Response.Redirect(Downloadurl);

    }
    #endregion


}