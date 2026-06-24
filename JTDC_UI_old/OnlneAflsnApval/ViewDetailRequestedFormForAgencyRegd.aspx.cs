#region Page Info
//**********************************************************************************************
// File Name             : ViewDetailRequestedFormForAgencyRegd.aspx
// Description           : This page is used to display Agency Registration detail 
// Created by            :  Subhashree Chinaray
// Created on            :  29/12/2016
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
public partial class OnlneAflsnApval_ViewDetailRequestedFormForAgencyRegd : System.Web.UI.Page
{
    AgencyRegistration objAgent = new AgencyRegistration();
    List<AgencyRegistration> list = new List<AgencyRegistration>();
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
            lblAgencyRgdNo.Text = item.vchAgencyRegNo;
            lblAngcyNm.Text = item.vchAgencyName;
            lblAddress.Text = item.vchAddress;
            lblPhn.Text = item.vchTelNo;
            lblDistBus.Text = item.vchDistFrmBusStand;
            lblDistRail.Text = item.vchDistFromRailwayStatn;
            lblDistAir.Text = item.vchDistFrmAirPort;
            lblEstDt.Text = item.dtmEstablishDt;
            if (item.bitGuide == false)
            {
                lblIsGuide.Text = "No";
            }
            else
            {
                lblIsGuide.Text = "Yes";
            }

            lblDirctorNm.Text = item.vchDirectrNm;
            lblQualification.Text = item.vchEduQualifDirectr;
            if (item.intIdRegShopAndEstabAct == 0)
            {
                lblRegAct.Text = "No";
            }
            else
            {
                lblRegAct.Text = "Yes";
                lblRegNo.Text = item.vchRegNo;

            }
            if (!string.IsNullOrEmpty(item.vchRegFile))
            {
                anchView.Visible = true;
                anchView.InnerHtml = "Download Link";
                anchView.HRef = ConfigurationManager.AppSettings["AgencyRegd"].ToString() + item.vchRegFile;
            }
            else
            {
                anchView.Visible = false;
            }
            lblBnkNm.Text = item.BankName;
            lblAccntNo.Text = item.vchAccountNo;
            lblAccHolderNm.Text = item.vchAccHolderNm;
            lblIfsc.Text = item.vchIFSCCode;
            lblNoVisitatin.Text = item.intNoofVisitation.ToString();
            if (item.bitSeatingArrng == false)
            {
                lblStngArrng.Text = "No";
            }
            else
            {
                lblStngArrng.Text = "Yes";

            }
            lblNoofStngArrg.Text = item.intNoofSeatingArrng.ToString();
            lblDtlVehcl.Text = item.vchVehicleDtl;
            if (item.bitVehicleHired == false)
            {
                lblVehicleHired.Text = "No";
            }
            else
            {
                lblVehicleHired.Text = "Yes";
            }

            lblJustifctn.Text = item.vchVehcleJustifctn;
            if (item.bitRegisterAvailble == false)
            {
                lblIsRegistr.Text = "No";
            }
            else
            {
                lblIsRegistr.Text = "Yes";
            }
            lblOtherInfo.Text = item.vchOtherInfo;
            if (item.bitReportSent == false)
            {
                lblTourStctRpt.Text = "No";
            }
            else
            {
                lblTourStctRpt.Text = "Yes";
            }
            if (item.intApprove == 1)
            {
                lblSts.Text = "Approved";
            }
            else if (item.intApprove == 2)
            {
                lblSts.Text = "Rejected";
            }
            else{
                lblSts.Text = "";
            }
            lblContractFromTo.Text = item.dtmContractFrom + " - " + item.dtmContractTo;
            lblRmrk.Text = item.vchApproveRemark;
            if (!string.IsNullOrEmpty(item.vchVerifiedFile))
            {
                DownloadLnk.Visible = true;
                //VerifyFile.InnerHtml = "Download Link";
                //VerifyFile.HRef = ConfigurationManager.AppSettings["AgencyRegd"].ToString() + item.vchVerifiedFile;
                DownloadLnk.CommandName = item.vchVerifiedFile;
            }
            else
            {
                DownloadLnk.Visible = false;
            }


            lblVerifyRemark.Text = item.vchVerifiedRemark;
        }
    }
    string Downloadurl;
    protected void DownloadLnk_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=AgencyRegd&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        Response.Redirect(Downloadurl);
    }

}