#region Page Info
//**********************************************************************************************
// File Name             : RTIDetail.aspx
// Description           : This page View RTI Detais
// Created by            :  Subhashree Chinaray
// Created on            :  03/11/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.Configuration;
public partial class TaxesRevenue_RTIDetail : System.Web.UI.Page
{
    RTIE objRTI = new RTIE();
    List<RTIE> list = new List<RTIE>();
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
            objRTI.Action = "EP";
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


                    if (string.IsNullOrEmpty(item.CreatedOn.ToString()))
                    {
                        lblAppdt.Text = "";
                    }

                    else
                    {
                        lblAppdt.Text = item.CreatedOn.ToString("dd MMM yyyy");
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
                        anchViewDocu.Visible = true;
                        anchViewDocu.InnerHtml = "Download Link";
                        anchViewDocu.HRef = ConfigurationManager.AppSettings["FileCustomerCare"].ToString() + item.DOCU;
                    }
                    else
                    {
                        anchViewDocu.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(item.IdentityFileName))
                    {
                        anchViewID.Visible = true;
                        anchViewID.InnerHtml = "Download Link";
                        anchViewID.HRef = ConfigurationManager.AppSettings["FileCustomerCare"].ToString() + item.IdentityFileName;
                    }
                    else
                    {
                        anchViewID.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(item.BPLFileName))
                    {
                        anchView.Visible = true;
                        anchView.InnerHtml = "Download Link";
                        anchView.HRef = ConfigurationManager.AppSettings["FileCustomerCare"].ToString() + item.IdentityFileName;
                    }
                    else
                    {
                        anchView.Visible = false;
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

                    if (!string.IsNullOrEmpty(item.DOCUFileExt))
                    {
                        anchRemarkDocu.Visible = true;
                        anchRemarkDocu.InnerHtml = "Download Link";
                        anchRemarkDocu.HRef = ConfigurationManager.AppSettings["FileCustomerCare"].ToString() + item.DOCUFileExt;
                    }
                    else
                    {
                        anchRemarkDocu.Visible = false;
                    }
                    lblTdate.Text = item.Todt;
                    lblTmessage.Text = item.result;
                    lblTref.Text = item.TRefNo;
                    lblBref.Text = item.BankRefNo;

                }

            }
        }


        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }
}