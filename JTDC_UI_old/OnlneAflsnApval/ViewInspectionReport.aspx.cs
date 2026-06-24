#region Page Info
//**********************************************************************************************
// File Name             : ViewInspectionReport.aspx.cs
// Description           : This page is used to display Inspection Report
// Created by            :  Subhashree Chinaray
// Created on            :  12/01/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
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
public partial class OnlneAflsnApval_ViewInspectionReport : System.Web.UI.Page
{
    AgencyRegistration objAgent = new AgencyRegistration();
    List<AgencyRegistration> list = new List<AgencyRegistration>();
    public string Downloadurl = string.Empty;
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["intAgencyId"] != null)
            {
                GetData();
            }
        }
    }
    protected void GetData()
    {
        objAgent = new AgencyRegistration();
        objAgent.Action = "VDR";
        objAgent.intAgencyId = Convert.ToInt32(Request.QueryString["intAgencyId"]);

        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetAgencyRegistration(objAgent);
        }
        foreach (var item in list)
        {
           
            if (!string.IsNullOrEmpty(item.vchVerifiedFile))
            {
                DownloadLnk.Visible = true;
                DownloadLnk.CommandName = item.vchVerifiedFile;
                //VerifyFile.InnerHtml = "Download Link";
                //VerifyFile.HRef = ConfigurationManager.AppSettings["AgencyRegd"].ToString() + item.vchVerifiedFile;
            }
            else
            {
                DownloadLnk.Visible = false;
            }


            lblVerifyRemark.Text = item.vchVerifiedRemark;
        }
    }

    protected void DownloadLnk_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=Affiliation&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        Response.Redirect(Downloadurl);
    }
}