#region Page Info
//**********************************************************************************************
// File Name             : ReportOnTransportAffiliationDetail.aspx
// Description           : This page display  detail report of Transport Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  04/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_TRANSPORT_AFFILIATION_DETAILS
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

public partial class OnlneAflsnApval_ReportOnTransportAffiliationDetail : System.Web.UI.Page
{
    #region
    TransportAffiliationE objAff = new TransportAffiliationE();
    List<TransportAffiliationE> list = new List<TransportAffiliationE>();
    int pageIndex = 1;
    int pageSize = 10;
    string Downloadurl;
    #endregion
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["intpropertyid"]))
        {

            GetData();
            // FillVehicleGridView(pageIndex, pageSize);
            FillDocument();
        }
    }
    #endregion


    #region MemberFunctio

    protected void FillDocument()
    {
        objAff.Action = "D";
        objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);




        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetTransportAffiliation(objAff);
        }
        grdDocu.DataSource = list;
        grdDocu.DataBind();



    }

    protected void FillVehicleGridView(int pageIndex, int pageSize)
    {
        objAff.Action = "VH";
        objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);



        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetTransportAffiliation(objAff);
        }
        grdVehicle.DataSource = list;
        grdVehicle.DataBind();


    }



    protected void GetData()
    {

        try
        {
            objAff.Action = "TAD";
            objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetTransportAffiliation(objAff);
            }


            if (list.Count > 0)
            {

                foreach (var item in list)
                {


                    lblAppNo.Text = item.vchApplicationNo;
                    lblHotelNm.Text = item.vchTransporterName;
                    lblAdress.Text = item.vchAddress;
                    lblContactPerson.Text = item.vchContactPerson;
                    lblMbl.Text = item.vchMob;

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
                    lblBrnchNm.Text = item.vchBranchNm;
                    lblIFSCCode.Text = item.vchIFSC;
                    lblAccntNo.Text = item.vchAccountNo;

                    lblApprDt.Text = item.dtmapproveddt;
                    lblContractFrm.Text = item.dtmcontractstarteddt;
                    lblContractTo.Text = item.dtmcontractendeddt;
                    if (item.intBlockSts == 1)
                    {
                        lblBlkSts.Text = "Blocked";
                    }
                    else if (item.intBlockSts == 0)
                    {
                        lblBlkSts.Text = "Unblocked";
                    }
                    lblEffdt.Text = item.vchEffectiveDt;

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


    protected void grdVehicle_RowDataBound(object sender, GridViewRowEventArgs e)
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
                anchView.HRef = ConfigurationManager.AppSettings["imgTransportAffiliation"].ToString() + hdnFilePath.Value;
            }
            else
            {
                divDoc.Visible = false;
            }



            e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
        }
    }


    protected void grdDocu_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
           // System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
            HiddenField hdnFilePath = (HiddenField)e.Row.FindControl("hdnFilePath");
            if (hdnFilePath.Value != "")
            {
                divDoc.Visible = true;
                //anchView.InnerHtml = hdnFilePath.Value;
                //anchView.InnerHtml = "Download Link";

                // anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
                //anchView.HRef = ConfigurationManager.AppSettings["imgTransportAffiliation"].ToString() + hdnFilePath.Value;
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


        Downloadurl = "../Download.ashx?fid=" + hdnDoc.Value + "&fnm=TransportManagement&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;

        //string url = "UploadPhotoVideo.aspx?CId=" + Server.UrlEncode(DownloadLnk.CommandName) + "&linkn=" + Server.UrlEncode(Request.QueryString["linkn"]) + "&linkm=" + Server.UrlEncode(Request.QueryString["linkm"]) + "&btn=" + Server.UrlEncode(Request.QueryString["btn"]) + "&tab=" + Server.UrlEncode(Request.QueryString["tab"]) + "&PgIndx=" + Server.UrlEncode(hdnCurrentIndex.Value) + "&PgSize=" + Server.UrlEncode(ddlsize.SelectedValue) + "&TourType=" + ddltourtype.SelectedValue + "&PkgNm=" + Server.UrlEncode(ddlTourPackage.SelectedValue);
        Response.Redirect(Downloadurl);

    }

    #endregion
}