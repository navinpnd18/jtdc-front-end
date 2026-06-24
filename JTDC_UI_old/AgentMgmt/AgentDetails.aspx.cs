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

        protected void GetData()
        {

            try
            {
                objAff.Action = "AADO";
                objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    list = proxy.GetAgentAffiliation(objAff);
                }


                if (list.Count > 0)
                {

                    foreach (var item in list)
                    {


                        lblRegNo.Text = item.vchRegistrationNo;
                        lblAgentNm.Text = item.vchAgentName;
                        lblAdress.Text = item.vchAddress;
                        lblContactPerson.Text = item.vchContactPerson;
                        lblMbl.Text = item.vchMobileNo;

                       // lblApprAuth.Text = item.vchactiontakenby;
                        //if (item.vchApprovests == 0)
                        //{
                        //    //lblApprSts.Text = "Approved";

                        //}
                        //else if (item.vchApprovests == 10)
                        //{
                        //    lblApprSts.Text = "Rejected";
                        //}
                        //else
                        //{
                        //    lblApprSts.Text = "Pending";
                        //}

                        //if (item.vchPaymentSts == 1)
                        //{
                        //    lblPaysts.Text = "Paid";

                        //}
                        //else if (item.vchPaymentSts == 0)
                        //{
                        //    lblPaysts.Text = "Pending";
                        //}

                        lblBnkNm.Text = item.BankName;
                        lblBrnchNm.Text = item.vchBranchName;
                        lblIFSCCode.Text = item.vchIFSC;
                        lblAccntNo.Text = item.vchAccountNo;


                        //lblApprDt.Text = item.dtmapproveddt;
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

                    }
                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
            }
        }
    }
