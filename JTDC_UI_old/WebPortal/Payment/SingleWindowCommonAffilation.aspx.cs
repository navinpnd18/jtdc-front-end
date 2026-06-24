using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;

public partial class SingleWindowCommonAffilation : System.Web.UI.Page
{
    HotelAffiliationE objmng = new HotelAffiliationE();
    List<HotelAffiliationE> list = new List<HotelAffiliationE>();
    protected void Page_Load(object sender, EventArgs e)
    {
        string Applicationid = Request["applicationid"];// Application Number
        string Serviceid = Request["serviceid"]; //serviceId=61 for Hotel, 62 for Agent, 63 for Transporter
        //string Applicationid = "HT171220160009";// Application Number
        //string Serviceid = "61"; //serviceId=61 for Hotel, 62 for Agent, 63 for Transporter
        objmng = new HotelAffiliationE();
        objmng.Action = "SF";
        objmng.intlevelid = Convert.ToInt32(Serviceid);
        objmng.vchapplicationno = Applicationid;
        using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
        {
            list = proxy.GetHotelAffiliation(objmng);
        }
        //string AffilationID = list[0].intaffilid.ToString();
        //string Amount = list[0].amount.ToString();
        string strCustomerID = list[0].intaffilid.ToString();//BookingID
        string strTXNAmt = list[0].amount.ToString();
        string strAdditionalInfo1 = Applicationid; // BookingRefNo Unique Code
        string strAdditionalInfo2 = "NA";  // PaymentID
        string strAdditionalInfo4 = "NA";
        string strAdditionalInfo3;
        string ServiceType;
        if (Serviceid == "61")
        {
             strAdditionalInfo3 = "6"; //Service ID
             ServiceType = "HotelAffilation";
        }
        else if (Serviceid == "62")
        {
             strAdditionalInfo3 = "8"; //Service ID
             ServiceType = "AgentAffilation";
        }
        else
        {
             strAdditionalInfo3 = "7"; //Service ID
             ServiceType = "TransportAffilation";
        }
        Server.Transfer("~/WebPortal/Payment/PaymentRequest.aspx?TType=B&CustomerID=" + strCustomerID + "&TXNAmt=" + strTXNAmt + "&AdditionalInfo1=" + strAdditionalInfo1 + "&AdditionalInfo2=" + strAdditionalInfo2 + "&AdditionalInfo3=" + strAdditionalInfo3 + "&AdditionalInfo4=" + strAdditionalInfo4 + "&ServiceType=" + ServiceType);
    }
}