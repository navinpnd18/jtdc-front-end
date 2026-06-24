using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class WebPortal_Payment_CommonAffilation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string strCustomerID = Request["CustomerID"];//BookingID
        string strTXNAmt = Request["TXNAmt"];
        string strAdditionalInfo1 = Request["AdditionalInfo1"]; // BookingRefNo Unique Code
        string strAdditionalInfo2 = Request["AdditionalInfo2"];  // PaymentID
        string strAdditionalInfo3 = Request["AdditionalInfo3"]; //Service ID
        string strAdditionalInfo4 = Request["AdditionalInfo4"];
        string ServiceType = Request["ServiceType"];
        Server.Transfer("~/WebPortal/Payment/PaymentRequest.aspx?TType=B&CustomerID=" + strCustomerID + "&TXNAmt=" + strTXNAmt + "&AdditionalInfo1=" + strAdditionalInfo1 + "&AdditionalInfo2=" + strAdditionalInfo2 + "&AdditionalInfo3=" + strAdditionalInfo3 + "&AdditionalInfo4=" + strAdditionalInfo4 + "&ServiceType=" + ServiceType);
    }
}