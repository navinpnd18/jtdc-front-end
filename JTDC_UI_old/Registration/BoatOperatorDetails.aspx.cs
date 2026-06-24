using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using Models;
using System.Data;
using Ionic.Zip;
public partial class BoatOperatorDetails : System.Web.UI.Page
{
    int pageIndex, pageSize;
    public string Downloadurl = string.Empty;
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["RegId"] != null && Request.QueryString["Status"] != null)
            {
                GetData();
            }
        }
    }



    protected void GetData()
    {
        using (RegBLL loRegBLL = new RegBLL())
        {
            RegEntity.RegRequest loReq = new RegEntity.RegRequest
            {
                Action = Convert.ToString(Request.QueryString["Status"]) ,
                inRegId = Convert.ToInt32(Request.QueryString["RegId"])
            };
            DataSet loDataSet = loRegBLL.GetAccomDetailsById(loReq);

            if (loDataSet != null && loDataSet.Tables.Count > 0)
            {
                var loResult = loDataSet.Tables[0];
                DataRow loRow = loResult.Rows[0];
                lblAppNo.Text = Convert.ToString(loRow["stApplicationNo"]);
                lblName.Text = Convert.ToString(loRow["stName"]);
                lblAppDate.Text = Convert.ToString(loRow["stAppDate"]);
                lblPerAdd.Text = Convert.ToString(loRow["stPermantAdd"]);
                lblCurrentAdd.Text = Convert.ToString(loRow["stCurrentAdd"]);

                lblMobNo.Text = Convert.ToString(loRow["stMobileNo"]);

                lblEmail.Text = Convert.ToString(loRow["stEmail"]);
                //lblFax.Text = Convert.ToString(loRow["stFax"]);

                lblStatus.Text = Convert.ToString(loRow["stStatus"]);
                lblHinSpeak.Text = Convert.ToString(loRow["stHinSpeak"]);

                lblHinWrite.Text = Convert.ToString(loRow["stHinWrite"]);

                lblHinRead.Text = Convert.ToString(loRow["stHinRead"]);

                lblEngSpeak.Text = Convert.ToString(loRow["stEngSpeak"]);

                lblEngRead.Text = Convert.ToString(loRow["stEngRead"]);

                lblEngWrite.Text = Convert.ToString(loRow["stEngWrite"]);

                lblPanCard.Text = Convert.ToString(loRow["stPanCardNo"]);

                lblAdharCardNo.Text = Convert.ToString(loRow["stAdharCardNo"]);
                lblAppFee.Text = Convert.ToString(loRow["dcAppFee"]);
                lblPaymentStatus.Text = Convert.ToString(loRow["stPaymentStatus"]);
                lblRented.Text = Convert.ToString(loRow["stRented"]);

                lblAreaApplied.Text = Convert.ToString(loRow["stAreaApplied"]);
                lblDOB.Text = Convert.ToString(loRow["stDOB"]);


            }
            if (loDataSet.Tables.Count > 1)
            {
                grdDocuments.DataSource = loDataSet.Tables[1];
                grdDocuments.DataBind();
            }
        }
    }

    protected void Download_Click(object sender, EventArgs e)
    {
        string GUIDSTR = Guid.NewGuid().ToString();
        Session["GUIDSTR"] = GUIDSTR;
        LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");
        Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=PropertyManagement&GUIDSTR=" + GUIDSTR;
        //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
        Response.Redirect(Downloadurl);

    }
    protected void gvUploadView_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            Response.Clear();
            string[] loDoc = e.CommandArgument.ToString().Split('/');
            string lsFilePath = e.CommandArgument.ToString();
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + loDoc[3]);
            lsFilePath = Server.MapPath(lsFilePath);
            // Response.TransmitFile(lsFilePath);
            WebClient client = new WebClient();
            //client.DownloadFile(lsFilePath, loDoc[2]);
            //Response.WriteFile(lsFilePath);
            Byte[] buffer = client.DownloadData(lsFilePath);
            Response.ContentType = "application/octet-stream";
            Response.AddHeader("content-length", buffer.Length.ToString());
            Response.BinaryWrite(buffer);
            Response.End();
        }
        catch (Exception ex)
        {
            // throw new Exception(ex.Message);
        }
    }
    protected void btnDownload_Click(object sender, EventArgs e)
    {
        using (ZipFile zip = new ZipFile())
        {
            Button btn = (Button)sender;
            string lsFolderName = btn.Attributes["FolderName"];
            zip.AlternateEncodingUsage = ZipOption.AsNecessary;
            zip.AddDirectoryByName(lsFolderName);
            foreach (GridViewRow row in grdDocuments.Rows)
            {
                if ((row.FindControl("chkSelect") as CheckBox).Checked)
                {
                    string filePath = (row.FindControl("lblFilePath") as Label).Text;
                    zip.AddFile(Server.MapPath(filePath), lsFolderName);
                }
            }
            Response.Clear();
            Response.BufferOutput = false;
            string zipName = String.Format("Zip_{0}.zip", DateTime.Now.ToString("yyyy-MMM-dd-HHmmss"));
            Response.ContentType = "application/zip";
            Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
            zip.Save(Response.OutputStream);
            Response.End();
        }
    }
}
    
