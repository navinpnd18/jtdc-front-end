using System;
using System.Web.UI;
using System.Text;
using System.Collections.Specialized;
using System.Net;
using System.Configuration;

public partial class portal_pgi_MakePayment : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (msg.Value == "" && Request.QueryString["msg"] != null)
            {
                msg.Value = Request.QueryString["msg"];
                NameValueCollection ldata = new NameValueCollection();
                string strmsg = Request.QueryString["msg"];
                ldata.Add("msg", strmsg);
                if (Request.QueryString["TType"] == "B")
                {
                    Response.Write(ldata);
                  RedirectAndPOST(this.Page, ConfigurationManager.AppSettings["URL"], ldata);
                }
                else
                {
                    Response.Write(ldata);
                    PostDataToRefund("https://www.billdesk.com/pgidsk/PGIRefundController", ldata);
                }
                //RedirectAndPOST(this.Page, "http://192.168.5.124/JTDC_UI/Webportal/Payment/PaymentResponse.aspx", ldata);
              
                //Server.Transfer("~/WebPortal/Payment/MakePayment.aspx?msg=" + strData);
                //lbl.Text = msg.Value.ToString();
            }
            
        }
    }
    public static void RedirectAndPOST(Page page, string destinationUrl, NameValueCollection data)
    {

        //Prepare the Posting form
        string strForm = PreparePOSTForm(destinationUrl, data);
        //Add a literal control the specified page holding 
        //the Post Form, this is to submit the Posting form with the request.
        page.Controls.Add(new LiteralControl(strForm));
    }
    private static String PreparePOSTForm(string url, NameValueCollection data)
    {
        //Set a name for the form
        string formID = "PostForm";
        //Build the form using the specified data to be posted.
        StringBuilder strForm = new StringBuilder();
        strForm.Append("<form id=\"" + formID + "\" name=\"" +
                       formID + "\" action=\"" + url +
                       "\" method=\"POST\" >");//target=\"TheWindow\"

        foreach (string key in data)
        {
            strForm.Append("<input type=\"hidden\" name=\"" + key +
                           "\" value=\"" + data[key] + "\">");
        }

        strForm.Append("</form>");
        //Build the JavaScript which will do the Posting operation.
        StringBuilder strScript = new StringBuilder();
        strScript.Append("<script language='javascript'>");
        //strScript.Append("javascript:void window.open('','TheWindow','menubar= 1,scrollbars=1,width=600,height=400');");
        strScript.Append("var v" + formID + " = document." +
                         formID + ";");
        strScript.Append("v" + formID + ".submit();");
        strScript.Append("</script>");
        //Return the form and the script concatenated.
        //(The order is important, Form then JavaScript)
        return strForm.ToString() + strScript.ToString();
    }
    public void PostDataToRefund(string destinationUrl, NameValueCollection data)
    {
        try
        {
            string strResult = "";
            using (WebClient client = new WebClient())
            {
                byte[] responseBytes = client.UploadValues(destinationUrl, data);
                strResult = System.Text.Encoding.ASCII.GetString(responseBytes);
            }
            //System.IO.File.WriteAllText(Server.MapPath(".") + "Refund Response" + DateTime.Now.ToString("dd-MMM-yyyy-hh-mm-ss-tt") + ".txt", strResult);
            Server.Transfer("PaymentResponse.aspx?msg=" + strResult + "&TType=" + Request.QueryString["TType"].ToString(), true);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        { 
        
        }
    }
}