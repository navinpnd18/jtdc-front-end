using System;
using System.Net;

public partial class Success : System.Web.UI.Page
{
    public string msName { get; set; }  
    public string msEmail { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["name"] != null)
            {
                msName = Request.QueryString["name"];
            }
            if (Request.QueryString["email"] != null)
            {
                msEmail = Request.QueryString["email"];
            }
            //if (Request.QueryString["customerType"] != null && Request.QueryString["customerType"] == "A")
            //{
            //    PageRedirect.Attributes.Add("href", "/Users/DashBoard.aspx");
            //    PageRedirect.Attributes.Add("target", "_self");
            //    PageRedirect.InnerText = "Go to DashBoard";
            //    btnPRcpt.Visible = true;
            //}
        }
    }
   

    protected void btnGenCert_Click(object sender, EventArgs e)
    {
        using (AppCertificate loCertificate = new AppCertificate())
        {
            string lsFileName = null, lsFilePath = null;
            lsFileName = loCertificate.Certificate(Convert.ToString(Request.QueryString["AppFor"]), Convert.ToInt32(Request.QueryString["RegId"]));
            Response.Clear();
            lsFilePath = loCertificate.Certificate("Accommodation", 24);
            lsFileName =System.IO.Path.GetFileName(lsFilePath);
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + lsFileName);
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(Server.MapPath("~/resources/" + lsFileName));
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("content-length", buffer.Length.ToString());
            Response.BinaryWrite(buffer);
            Response.End();
        }
    }
}