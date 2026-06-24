using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using Models;
using System.Data;
using Ionic.Zip;

public partial class AccomDetails : System.Web.UI.Page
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

            if (!string.IsNullOrEmpty(Request.QueryString["RegId"]))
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
                Action = "Accom",
                inRegId = Convert.ToInt32(Request.QueryString["RegId"])
            };
            DataSet loDataSet = loRegBLL.GetAccomDetailsById(loReq);

            if (loDataSet != null && loDataSet.Tables.Count > 0)
            {
                var loResult = loDataSet.Tables[0];
                DataRow loRow = loResult.Rows[0];
                lblAppNo.Text = Convert.ToString(loRow["stApplicationNo"]);
                lblAccommodationUnit.Text = Convert.ToString(loRow["stName"]);

                lblSqUnit.Text = Convert.ToString(loRow["inAreaSqUnit"]);

                lblAdress.Text = Convert.ToString(loRow["stAddress"]);

                lblLandLineNo.Text = Convert.ToString(loRow["stLandLineNo"]);

                lblMobileNo.Text = Convert.ToString(loRow["stMobileNo"]);

                lblFax.Text = Convert.ToString(loRow["stFax"]);

                lblEmail.Text = Convert.ToString(loRow["stEmail"]);

                lblGstNo.Text = Convert.ToString(loRow["stGstNoFirm"]);

                lblRegNo.Text = Convert.ToString(loRow["stRegNoFirm"]);

                lblPanNo.Text = Convert.ToString(loRow["stPanNoFirm"]);

                lblNameOwner.Text = Convert.ToString(loRow["stNameOwner"]);

                lblPermantAddOwner.Text = Convert.ToString(loRow["stPermantAddOwner"]);

                lblOwnerEmail.Text = Convert.ToString(loRow["stEmailOwner"]);

                lblCurrentAddOwner.Text = Convert.ToString(loRow["stCurrentAddOwner"]);

                lblManagerName.Text = Convert.ToString(loRow["stManagerName"]);

                lblManagerAddress.Text = Convert.ToString(loRow["stManagerAddress"]);

                lblYrConruction.Text = Convert.ToString(loRow["inYrConstruction"]);
                lblRented.Text = Convert.ToString(loRow["stRented"]);

                lblStatus.Text = Convert.ToString(loRow["stStatus"]);

                lblAppFee.Text = Convert.ToString(loRow["dcAppFee"]);
                lblPaymentStatus.Text = Convert.ToString(loRow["stPaymentStatus"]);


            }
            if (loDataSet.Tables.Count > 1)
            {
                grdDocuments.DataSource = loDataSet.Tables[1];
                grdDocuments.DataBind();
            }
            if (loDataSet.Tables.Count > 2)
            {
                grdFacility.DataSource = loDataSet.Tables[2];
                grdFacility.DataBind();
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
    
