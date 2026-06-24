using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

public partial class WebPortal_Tender_BidderProfile : System.Web.UI.Page
{
    Bidders objBidder = null;
    List<Bidders> objBidderList = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ProfileDetails();
        }
    }

    private void ProfileDetails()
    {
        try 
        {
            objBidder = new Bidders();
            objBidder.Action="V";
            objBidder.BidderId=int.Parse(Session["UserId"].ToString());
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objBidderList = proxy.ViewBidderRegistration(objBidder);
            }
            if (objBidderList.Count > 0)
            {
                lblNationality.Text = objBidderList[0].National;
                lblCurrency.Text = objBidderList[0].Currency;
                lblUserId.Text = objBidderList[0].UserId;

                lblOrgType.Text = objBidderList[0].OrgName;
                lblCName.Text = objBidderList[0].CompanyName;
                lblContactPerson.Text = objBidderList[0].ContactPerson;
                lblDesignation.Text = objBidderList[0].Designation;

                lblSignCertSlNo.Text = objBidderList[0].SignCertSlno;
                lblCertUserName.Text = objBidderList[0].CertUserName;
                lblCertOwner.Text = objBidderList[0].CertOwner;
                lblCertExp.Text = objBidderList[0].CertExpiry;

                lblCertAuth.Text = objBidderList[0].CertAuthCAIssuer;
                lblCertClass.Text = objBidderList[0].CertClass;
                lblCepherSlno.Text = objBidderList[0].CepherCertSlno;
                lblCepherCertUserName.Text = objBidderList[0].CepherUserName;
                lblCepherCertOwner.Text = objBidderList[0].CepherOwner;
                lblCepherCertExp.Text = objBidderList[0].CepherExpiry;
                lblCepherCertAuth.Text = objBidderList[0].CepherAuthCAIssuer;
                lblCepherCertClass.Text = objBidderList[0].CepherClass;
            }

        }
        catch (Exception ex)
        { ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('"+ex.Message+"')", true); }
    }
    protected void lnkEditBidder_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "window.location='registrationBidder.aspx?BId="+Session["UserId"].ToString()+"';", true);
    }
}