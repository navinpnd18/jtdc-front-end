using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class WebPortal_includes_tenderheader : System.Web.UI.UserControl
{
    string WebportalUrl = ConfigurationManager.AppSettings["WebportalUrl"];
    string TenderAddress = ConfigurationManager.AppSettings["TenderAddress"];
    protected void Page_Load(object sender, EventArgs e)
    {
        PhpHome.HRef = "http://" + WebportalUrl + "home";
        //BidderLogin.HRef = TenderAddress + "BidderLogin.aspx";
        NewTender.HRef = TenderAddress + "../Tender/RequestBidderView.aspx";
        //BidderPortal.HRef = TenderAddress + "../Tender/BiddersPortal.aspx";
        //TenderStatus.HRef = TenderAddress + "../Tender/TesnderStatus.aspx";
        DocumentLib.HRef = TenderAddress + "../Tender/ViewDocumentLibrary.aspx";
        UploadBOQ.HRef = TenderAddress + "../Tender/ViewBOQCreate.aspx";
        InProgress.HRef = TenderAddress + "../Tender/TenderInProgress.aspx";
    }
}