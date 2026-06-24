using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.Configuration;


public partial class viewAdminRTIDetails : System.Web.UI.Page
{
    RTIE objRTI = new RTIE();
    List<RTIE> list = new List<RTIE>();
    public string Downloadurl = string.Empty;
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["RTIId"]))
            {
                GetData();

            }

        }
    }


    protected void GetData()
    {

        try
        {
            objRTI.Action = "E";
            objRTI.RTIId = Convert.ToInt32(Request.QueryString["RTIId"]);

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                list = proxy.GetRTIDetailList(objRTI);
            }


            if (list.Count > 0)
            {

                foreach (var item in list)
                {

                    if (string.IsNullOrEmpty(item.TokenId))
                    {
                        lblTokenId.Text = "";
                    }
                    else
                    {
                        lblTokenId.Text = item.TokenId.ToString();
                    }


                    if (string.IsNullOrEmpty(item.ApplicantName))
                    {
                        lblApplicantName.Text = "";
                    }
                    else
                    {
                        lblApplicantName.Text = item.ApplicantName.Trim();
                    }


                    if (string.IsNullOrEmpty(item.Component.ToString()))
                    {
                        lblAppdt.Text = "";
                    }

                    else
                    {
                        lblAppdt.Text = item.Component;
                    }

                    if (string.IsNullOrEmpty(item.EmailId))
                    {
                        lblmailId.Text = "";
                    }
                    else
                    {
                        lblmailId.Text = item.EmailId.Trim();
                    }
                    if (string.IsNullOrEmpty(item.Phone))
                    {
                        lblPhone.Text = "";
                    }
                    else
                    {
                        lblPhone.Text = item.Phone.Trim();
                    }



                    if (string.IsNullOrEmpty(item.Mobile))
                    {
                        lblMobile.Text = "";
                    }
                    else
                    {
                        lblMobile.Text = item.Mobile.Trim();
                    }

                    if (string.IsNullOrEmpty(item.Addresss))
                    {
                        lblAddress.Text = "";
                    }

                    else
                    {
                        lblAddress.Text = item.Addresss.Trim();
                    }


                    if (string.IsNullOrEmpty(item.Pincode))
                    {
                        lblPincode.Text = "";
                    }
                    else
                    {
                        lblPincode.Text = item.Pincode.Trim();
                    }





                    if (item.Country == 0)
                    {
                        lblCountry.Text = "India";
                    }
                    else if (item.Country == 1)
                    {
                        lblCountry.Text = "Other";
                    }





                    if (string.IsNullOrEmpty(item.StatusName))
                    {
                        lblState.Text = "";
                    }
                    else
                    {
                        lblState.Text = item.StatusName.Trim();
                    }



                    if (string.IsNullOrEmpty(item.Gender))
                    {
                        lblGender.Text = "";
                    }
                    else

                        if (item.Gender == "M")
                        {
                            lblGender.Text = "Male";
                        }
                        else if (item.Gender == "F")
                        {
                            lblGender.Text = "Female";
                        }
                        else
                        {
                            lblGender.Text = "";

                        }

                    if (item.Citizen == 0)
                    {
                        lblCitizen.Text = "India";
                    }
                    else if (item.Citizen == 1)
                    {
                        lblCitizen.Text = "Other";
                    }



                    if (item.BPL == 1)
                    {
                        lblBPL.Text = "Yes";
                    }
                    else if (item.BPL == 2)
                    {
                        lblBPL.Text = "No";
                    }
                    else
                    {
                        lblBPL.Text = "";
                    }



                    if (string.IsNullOrEmpty(item.RTIstatename))
                    {
                        lblState.Text = "";
                    }
                    else
                    {
                        lblState.Text = item.RTIstatename.Trim().ToString();
                    }




                    if (string.IsNullOrEmpty(item.StatusName))
                    {
                        lblStatus.Text = "";
                    }
                    else
                    {
                        lblStatus.Text = item.StatusName.Trim().ToString() + "  by  " + item.ActiontakenBy;
                    }

                    if (string.IsNullOrEmpty(item.BPLCardNo))
                    {
                        lblBPLcard.Text = "";
                    }
                    else
                    {
                        lblBPLcard.Text = item.BPLCardNo.Trim().ToString() + "/";
                    }

                    if (string.IsNullOrEmpty(item.IssueYr))
                    {
                        lblIssuyr.Text = "";
                    }

                    else
                    {
                        lblIssuyr.Text = item.IssueYr.Trim().ToString();
                    }

                    if (string.IsNullOrEmpty(item.IssueAuth))
                    {
                        lblIssueAuth.Text = "";
                    }
                    else
                    {
                        lblIssueAuth.Text = item.IssueAuth.Trim().ToString();
                    }
                    if (string.IsNullOrEmpty(item.Subjectt))
                    {
                        lblSub.Text = "";
                    }

                    else
                    {
                        lblSub.Text = item.Subjectt.Trim().ToString();
                    }
                    if (string.IsNullOrEmpty(item.Information))
                    {
                        lblInfo.Text = "";
                    }
                    else
                    {
                        lblInfo.Text = item.Information.Trim().ToString();
                    }
                    if (!string.IsNullOrEmpty(item.DOCU))
                    {
                        DownloadLnk_Attached.Visible = true;
                        DownloadLnk_Attached.CommandName = item.DOCU;
                        // anchViewDocu.InnerHtml = "Download Link";
                        //anchViewDocu.HRef = ConfigurationManager.AppSettings["FileCustomerCare"].ToString() + item.DOCU;
                    }
                    else
                    {
                        DownloadLnk_Attached.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(item.IdentityFileName))
                    {
                        DownloadLnk_ID.Visible = true;
                        DownloadLnk_ID.CommandName = item.IdentityFileName;
                        //anchViewID.InnerHtml = "Download Link";
                        //anchViewID.HRef = ConfigurationManager.AppSettings["FileCustomerCare"].ToString() + item.IdentityFileName;
                    }
                    else
                    {
                        DownloadLnk_ID.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(item.BPLFileName))
                    {
                        DownloadLnk_BPLcard.Visible = true;
                        DownloadLnk_BPLcard.CommandName = item.BPLFileName;
                        //anchView.InnerHtml = "Download Link";
                        //anchView.HRef = ConfigurationManager.AppSettings["FileCustomerCare"].ToString() + item.BPLFileName;
                    }
                    else
                    {
                        DownloadLnk_BPLcard.Visible = false;
                    }
                    if (item.IdentityId == 1)
                    {
                        lblIdType.Text = "Adhar Card No";
                    }
                    else if (item.IdentityId == 2)
                    {
                        lblIdType.Text = "Voter ID";
                    }
                    else if (item.IdentityId == 3)
                    {
                        lblIdType.Text = "DL";
                    }
                    else if (item.IdentityId == 4)
                    {
                        lblIdType.Text = "Ration Card";
                    }
                    lblRemarkGiven.Text = item.ActionTakenInfo;
                    //Show RTI remark document
                    if (!string.IsNullOrEmpty(item.UploadedGuideLine))
                    {
                        DownloadLnk_RemarkDocu.Visible = true;
                        DownloadLnk_RemarkDocu.CommandName = item.UploadedGuideLine;
                        //anchRemarkDocu.InnerHtml = "Download Link";
                        //anchRemarkDocu.HRef = ConfigurationManager.AppSettings["FileCustomerCare"].ToString() + item.DOCUFileExt;
                    }
                    else
                    {
                        DownloadLnk_RemarkDocu.Visible = false;
                    }

                    lblPaysts.Text = item.DOCUFileExt;
                }

            }
        }


        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }

    protected void DownloadLnk_ID_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;

        Downloadurl = "../Download.ashx?fid=" + DownloadLnk_ID.CommandName + "&fnm=CustomerCare&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnk_BPLcard_Click(object sender, EventArgs e)
    {

        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;

        Downloadurl = "../Download.ashx?fid=" + DownloadLnk_BPLcard.CommandName + "&fnm=CustomerCare&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnk_Attached_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;

        Downloadurl = "../Download.ashx?fid=" + DownloadLnk_Attached.CommandName + "&fnm=CustomerCare&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }
    protected void DownloadLnk_RemarkDocu_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk_RemarkDocu.CommandName + "&fnm=CustomerCare&GUIDSTR=" + GUIDSTR;

        Response.Redirect(Downloadurl);

    }



}
