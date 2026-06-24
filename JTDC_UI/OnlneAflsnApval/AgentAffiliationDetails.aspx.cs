#region Page Info
//**********************************************************************************************
// File Name             : AgentAffiliationDetails.aspx
// Description           : This page display detail status of  Agent Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  05/03/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_AGENT_AFFILIATION_DETAILS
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


public partial class AgentAffiliationDetails : System.Web.UI.Page
{
    AgentAffiliationE objAff = new AgentAffiliationE();
    List<AgentAffiliationE> list = new List<AgentAffiliationE>();
    public string Downloadurl = string.Empty;
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["intpropertyid"]))
        {

            GetData();
            

        }

    }
    protected void DownloadLnk_ServiceTax_Click(object sender, EventArgs e)
    {

        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;

        Downloadurl = "../Download.ashx?fid=" + DownloadLnk_ServiceTax.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnk_GSTIN_Click(object sender, EventArgs e)
    {

        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;

        Downloadurl = "../Download.ashx?fid=" + DownloadLnk_GSTIN.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnk_PanCard_Click(object sender, EventArgs e)
    {

        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk_PanCard.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnk_Labour_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk_Labour.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnk_Other_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk_Other.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void lnkRegShopEstFile_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        Downloadurl = "../Download.ashx?fid=" + lnkRegShopEstFile.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void lnkRegDeptTour_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        Downloadurl = "../Download.ashx?fid=" + lnkRegDeptTour.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void lnkAddressProof_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        Downloadurl = "../Download.ashx?fid=" + lnkAddressProof.CommandName + "&fnm=TravelAgent&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void GetData()
    {

        try
        {
            objAff.Action = "AAD";
            objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetAgentAffiliation(objAff);
            }


            if (list.Count > 0)
            {

                foreach (var item in list)
                {


                    lblAppNo.Text = item.vchapplicationNo;
                    lblAgentNm.Text = item.vchAgentName;
                    lblAdress.Text = item.vchAddress;
                    lblContactPerson.Text = item.vchContactPerson;
                    lblMbl.Text = item.vchMobileNo;

                    lblApprAuth.Text = item.vchactiontakenby;
                    if (item.vchApprovests == 0)
                    {
                        lblApprSts.Text = "Approved";

                    }
                    else if (item.vchApprovests == 10)
                    {
                        lblApprSts.Text = "Rejected";
                    }
                    else
                    {
                        lblApprSts.Text = "Pending";
                    }

                    if (item.vchPaymentSts == 1)
                    {
                        lblPaysts.Text = "Paid";

                    }
                    else if (item.vchPaymentSts == 0)
                    {
                        lblPaysts.Text = "Pending";
                    }

                    lblBnkNm.Text = item.BankName;
                    lblBrnchNm.Text = item.vchBranchName;
                    lblIFSCCode.Text = item.vchIFSC;
                    lblAccntNo.Text = item.vchAccountNo;


                    lblApprDt.Text = item.dtmapproveddt;
                    lblContractFrm.Text = item.dtmcontractstarteddt;
                    lblContractTo.Text = item.dtmcontractendeddt;
                    if (item.intBlockSts == 1)
                    {
                        lblBlkSts.Text = "Block";
                    }
                    if (item.intBlockSts == 0)
                    {
                        lblBlkSts.Text = "Unblock";
                    }
                    lblEffdt.Text = item.vchEffectiveDt;

                    lblServiceTaxNo.Text = item.vchServiceTaxDocuNo;

                    if (item.vchServiceTaxFile != "0")
                    {
                        DownloadLnk_ServiceTax.Visible = true;
                        DownloadLnk_ServiceTax.CommandName = item.vchServiceTaxFile;
                        // anchServiceTax.InnerHtml = "Download Link";
                        //anchServiceTax.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchServiceTaxFile;
                    }
                    else
                    {
                        DownloadLnk_ServiceTax.Visible = false;
                    }


                    if (item.vchGSTINFileNm != "0")
                    {
                        DownloadLnk_GSTIN.Visible = true;
                        DownloadLnk_GSTIN.CommandName = item.vchGSTINFileNm;
                        // anchServiceTax.InnerHtml = "Download Link";
                        //anchServiceTax.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchServiceTaxFile;
                    }
                    else
                    {
                        DownloadLnk_GSTIN.Visible = false;
                    }


                    lblPanCardNo.Text = item.vchPanCardDocuNo;

                    if (item.vchPanCardFile != "0")
                    {
                        DownloadLnk_PanCard.Visible = true;
                        DownloadLnk_PanCard.CommandName = item.vchPanCardFile;
                        //anchPanCard.InnerHtml = "Download Link";
                        //anchPanCard.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchPanCardFile;

                    }
                    else
                    {
                        DownloadLnk_PanCard.Visible = false;
                    }


                    lblLabourLicNo.Text = item.vchLabourLicDocuNo;

                    if (item.vchLabourLicFile != "0")
                    {
                        DownloadLnk_Labour.Visible = true;
                        DownloadLnk_Labour.CommandName = item.vchLabourLicFile;
                        //anchLabour.InnerHtml = "Download Link";
                        //anchLabour.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchLabourLicFile;

                    }
                    else
                    {
                        DownloadLnk_Labour.Visible = false;
                    }

                    lblOtherNo.Text = item.vchOtherDocuNo;

                    if (item.vchOtherFile != "0")
                    {
                        DownloadLnk_Other.Visible = true;
                        DownloadLnk_Other.CommandName = item.vchOtherFile;
                        //anchOther.InnerHtml = "Download Link";
                        //anchOther.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchOtherFile;
                    }
                    else
                    {
                        DownloadLnk_Other.Visible = false;
                    }

                    if (item.vchRegUnderDeptTourismFile != "0")
                    {
                        lnkRegDeptTour.Visible = true;
                        lnkRegDeptTour.CommandName = item.vchRegUnderDeptTourismFile;
                        //anchOther.InnerHtml = "Download Link";
                        //anchOther.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchOtherFile;
                    }
                    else
                    {
                        lnkRegDeptTour.Visible = false;
                    }
                    if (item.vchRegUnderShpEstabFile != "0")
                    {
                        lnkRegShopEstFile.Visible = true;
                        lnkRegShopEstFile.CommandName = item.vchRegUnderShpEstabFile;
                        //anchOther.InnerHtml = "Download Link";
                        //anchOther.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchOtherFile;
                    }
                    else
                    {
                        lnkRegShopEstFile.Visible = false;
                    }
                    if (item.vchOfceAddressProofFile != "0")
                    {
                        lnkAddressProof.Visible = true;
                        lnkAddressProof.CommandName = item.vchOfceAddressProofFile;
                        //anchOther.InnerHtml = "Download Link";
                        //anchOther.HRef = ConfigurationManager.AppSettings["FileAgent"].ToString() + item.vchOtherFile;
                    }
                    else
                    {
                        lnkAddressProof.Visible = false;
                    }

                    if (item.bitUnderDeptTourism == true)
                    {
                        lblRegUnderDeptTourism.Text = "Yes";
                        trRegDeptTour.Visible = true;
                    }
                    else
                    {
                        lblRegUnderDeptTourism.Text = "No";
                        trRegDeptTour.Visible = false;
                    }

                    lblRegUnderDeptTourismNo.Text = item.vchRegUnderDeptTourismNo;
                    lblRegUnderShopEstNo.Text = item.vchRegUnderShpEstabNo;
                    lblRegUnderDeptTourism_State.Text = item.vchDeptTourStateNm;
                    if (item.vchAadharNo != "")
                    {
                       
                        int fromIndex = item.vchAadharNo.Length - 4;
                       
                        lblAadhar.Text = "XXXXXXXXXX" + item.vchAadharNo.Substring(fromIndex, 4);
                    }
                    else
                    {
                        lblAadhar.Text = item.vchAadharNo;
                    }
                    lblStateCode.Text = item.vchStateCode;
                    lblGSTINNo.Text = item.vchGSTINNo;
                    lblGstinSt.Text = item.vchBref;
                    lblbnkRefNo.Text = item.vchBankReferenceNo;
                    lbltrancRefNo.Text = item.vchTxnReferenceNo;
                    lblAmount.Text = item.amount.ToString();
                    lblPaymentsts.Text = item.vchStatusReason;
                    lblTransdate.Text = item.vchTxnDate;
                    lblCanlSts.Text = item.intCancelSts == 1 ? "Cancelled" : "";
                    lblcanldt.Text = item.vchTMessage;
                    lblcancelBy.Text = item.vchUnblockRmrk;
                    lblCanclRemark.Text = item.vchcancelremark;
                    lblLandNo.Text = item.vchLandLineSTDCode+" - " + item.vchLandLineNumber;
                    lblEmail.Text = item.vchEmailID;
                    lblPIN.Text = item.vchPIN;
                    lblDetailsFleet.Text = item.vchVehicleFleetDetails;
                    lblCountry.Text = item.vchServiceTaxDocuNo;
                    lblCity.Text = item.vchCity;
                    if (item.intdesigid == 1)
                    {
                        lblrefund.Text = "Refunded";
                        
                    }
                    else
                    {
                        lblrefund.Text = string.Empty;
                    }
                    // Refund detail

                    
                    lblRefundMode.Text = item.vchContractFrom;
                    lblChequeDDNo.Text = item.vchChequeDDNo;
                    lblIssuedate.Text = item.vchTDt;
                    lblRefAmount.Text = item.numAmount.ToString();
                    lblRemark.Text = item.vchContractTo;
                }

            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }
}
