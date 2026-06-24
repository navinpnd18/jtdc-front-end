using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel;
using CommonService;

public partial class WebPortal_Payment_RefundConfirmation : System.Web.UI.Page
{
    Refund objRef = null;
    List<Refund> objList = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        { 
            if(!string.IsNullOrEmpty(Request.QueryString["sId"]))
                fillPaymentDetails(int.Parse(Request.QueryString["sId"]),Request.QueryString["bId"]); 
        }
    }

    private void fillPaymentDetails(int serviceId, string BookingIds)
    {
        try 
        {
            objRef = new Refund();
            objRef.Action = "C";
            objRef.ServiceId = serviceId;
            objRef.BookingRefNo = BookingIds;
            using (CommonBLClient proxy = new CommonBLClient())
            {
                objList = proxy.PaymentCancellation(objRef);
            }
            if (objList.Count > 0)
            {
                //grdCancelDetails.DataSource = objList;
            }
            else
            {
                //    grdCancelDetails.DataSource = null;
            }
            //grdCancelDetails.DataBind();
        }
        catch (FaultException ex)
        { 
            ScriptManager.RegisterStartupScript(this, Page.GetType(), "", "alert('" + ex.Message.ToString().Replace("'", "") + "');", true);
        }
        finally { objRef = null;objList=null; }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='/JTDC_UI/HotelManagement/ApprovedCancelBooking.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
        //Server.Transfer("../JTDC_UI/HotelManagement/ApprovedCancelBooking.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "'", true);
    }
}