#region Page Info
//**********************************************************************************************
// File Name             : AgentDetails.aspx
// Description           : This page display detail of Agent Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  09/03/2016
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

    public partial class AgentDetails : System.Web.UI.Page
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
                        lblPhnNo.Text = item.vchLandLineSTDCode + item.vchLandLineNumber;
                        lblFax.Text = item.vchFaxSTDCode + item.vchFaxNumber;
                        lblEmailID.Text = item.vchEmailID;
                        lblRegistrationNo.Text = item.vchRegistrationNo;
                        lblStateNm.Text = item.StateNm;
                        lblDistrict.Text = item.vchintDistrict;
                        lblLoc.Text = item.LocationNm;
                        lblFleet.Text = HttpUtility.HtmlEncode(item.vchVehicleFleetDetails);
                        //Literal1.Text = item.vchVehicleFleetDetails;
                        lblPin.Text = item.vchPIN;
                        lblBnkNm.Text = item.BankName;
                        lblBrnchNm.Text = item.vchBranchName;
                        lblIFSCCode.Text = item.vchIFSC;
                        lblAccntNo.Text = item.vchAccountNo;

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

                        lblApprDt.Text = item.dtmapproveddt;
                        lblContractFrm.Text = item.dtmcontractstarteddt;
                        lblContractTo.Text = item.dtmcontractendeddt;
                        lblAgreeNo.Text = item.vchContractAgreementNo;
                        lblFaciDtl.Text = HttpUtility.HtmlEncode(item.vchFacilityProvidedToTourist);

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

                    }
                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
            }
        }
    }
