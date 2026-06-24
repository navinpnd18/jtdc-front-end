
#region Page Info
//**********************************************************************************************
// File Name             : viewAdminComplainPopup.aspx
// Description           : This page uses for complaint take action
// Created by            :  Subhashree Chinaray
// Created on            :  01/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_CC_ManageComplaint
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;


public partial class viewAdminComplaintPopup : System.Web.UI.Page
{
    ComplaintE objComplaint = new ComplaintE();
    List<ComplaintE> list = new List<ComplaintE>();
    string strRetval, message;

    string[] rtnVal = new string[2];
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["ComId"]))
            {
                FillStatus();
                GetData();

            }

        }
    }

    protected void GetData()
    {

        try
        {
            objComplaint.Action = "E";
            objComplaint.ComplaintId = Convert.ToInt32(Server.UrlDecode(  Request.QueryString["ComId"]));

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                list = proxy.GetComplaintList(objComplaint);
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

                    if (string.IsNullOrEmpty(item.ComplaintName))
                    {
                        lblComplaintName.Text = "";
                    }
                    else
                    {
                        lblComplaintName.Text = item.ComplaintName.Trim();
                    }

                    if (!string.IsNullOrEmpty(item.ComplaintDt))
                    {
                        lblComplaintDt.Text = item.ComplaintDt.Trim().ToString();
                    }

                    else
                    {
                        lblComplaintDt.Text = "";

                    }

                    if (string.IsNullOrEmpty(item.EmailId))
                    {
                        lblEmailId.Text = "";
                    }
                    else
                    {
                        lblEmailId.Text = item.EmailId.Trim();
                    }

                    if (string.IsNullOrEmpty(item.Phone))
                    {
                        lblPhone.Text = "";
                    }
                    else
                    {
                        lblPhone.Text = item.Phone.Trim().ToString();
                    }

                    if (string.IsNullOrEmpty(item.ComplaintDetail))
                    {
                        lblDetail.Text = "";
                    }

                    else
                    {
                        lblDetail.Text = item.ComplaintDetail.Trim().ToString();
                    }

                    if (item.Gender.Trim() == "M")
                    {
                        lblGender.Text = "Male";
                    }
                    else if (item.Gender.Trim() == "F")
                    {
                        lblGender.Text = "Female";
                    }
                    else
                    {
                        lblGender.Text = "";
                    }

                    if (!string.IsNullOrEmpty(item.StateName))
                    {
                        lblState.Text = item.StateName.Trim();

                    }
                    else
                    {
                        lblState.Text = "";
                    }
                    if (!string.IsNullOrEmpty(item.ComplaintCategoryName))
                    {
                        lblComplaintCategory.Text = item.ComplaintCategoryName.Trim().ToString();

                    }
                    else
                    {
                        lblComplaintCategory.Text = "";
                    }
                    if (!string.IsNullOrEmpty(item.Addess))
                    {
                        lblAddress.Text = item.Addess.Trim().ToString();

                    }
                    else
                    {
                        lblAddress.Text = "";
                    }



                    if (string.IsNullOrEmpty(item.StatusName))
                    {
                        lblSts.Text = "";
                    }

                    else
                    {
                        lblSts.Text = item.StatusName.Trim().ToString();
                    }

                    ddlStatus.SelectedValue = item.StatusId.ToString();
                    if (ddlStatus.SelectedValue == "3")
                    {
                        trforword.Visible = true;
                        FillForwardedUser();
                        ddlfrwrded.SelectedValue = item.ActionToBeTakenBy.ToString();
                    }
                    else
                    {
                        trforword.Visible = false;
                    }

                    //if (item.Docu)
                    //{
                    //    lblDocu.Text = item.Docu.Trim().ToString();
                    //}

                    //else
                    //{
                    //    lblComplaintDt.Text = "";

                    //}

                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
        }
    }

    protected string ValidateAll()
    {
        try
        {
            if (ddlStatus.SelectedValue == "0" || ddlStatus.SelectedValue == " ")
            {
                return ddlStatus.ClientID + ";Please select Status !";
            }
            if (ddlStatus.SelectedItem.Text == "InProgress")
            {
                return ddlStatus.ClientID + ";Please Select the status except Inprogress !";
            }
          
            if (txtRemark.Text == string.Empty)
            {
                return txtRemark.ClientID + ";Please enter Remarks !";
            }
            else
            {
                if (CommonHelper.ValidateTextbox_First_Char(txtRemark, "Remarks") != "PASS")
                {
                    return txtRemark.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtRemark, "Remarks");
                }

            }
            if (fuploadDocu.HasFile)
            {
                if (ValidateFileUpload() != "PASS")
                {

                    return fuploadDocu.ClientID + ";" + ValidateFileUpload();
                }
                if (UploadFileSize() != "PASS")
                {

                    return fuploadDocu.ClientID + ";" + UploadFileSize();
                }

            }
            return "1";
        }
        catch { return txtRemark.ClientID + ";Sorry ! You can not Take Action !"; }



    }
    protected string ValidateFileUpload()
    {


        //check that the file is of the permitted file type
        string fileExtension = Path.GetExtension(fuploadDocu.FileName);

        fileExtension = fileExtension.ToLower();

        string[] acceptedFileTypes = { ".jpeg", ".png", ".jpg", ".docx", ".doc", ".pdf" };

        bool acceptFile = false;

        //should we accept the file?
        for (int i = 0; i <= (acceptedFileTypes.Count() - 1); i++)
        {
            if (fileExtension == acceptedFileTypes[i])
            {
                //accept the file, yay!
                acceptFile = true;
                break;
            }
        }

        if (acceptFile)
        {
            return "PASS";
        }
        else
        {
            return "Invalid format. Please choose jpeg,png,jpg,docx,doc,pdf file format!!!";
        }


    }

    protected string UploadFileSize()
    { //check file size
        if (fuploadDocu.FileContent.Length > 15728640)
        {
            return "File size exceeds 15MB";
        }
        else
        {
            return "PASS";
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        try
        {
            if ((strRetval = ValidateAll()) == "1")
            {


                if (!string.IsNullOrEmpty(Request.QueryString["ComId"]))
                {
                    objComplaint.ComplaintId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["ComId"].ToString()));
                }

                objComplaint.Action = "U";
                objComplaint.StatusId = Convert.ToInt32(ddlStatus.SelectedValue);
                objComplaint.Remark = txtRemark.Text.Trim().ToString();
                objComplaint.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                if (ddlStatus.SelectedValue == "3")
                {
                    objComplaint.ActionToBeTakenBy = Convert.ToInt32(ddlfrwrded.SelectedValue);
                }


                //Document Upload
                //objComplaint.Docu = fuploadDocu.FileName;





                if (fuploadDocu.PostedFile.ContentLength > 0)//1 MB
                {

                    var FileExtension = Path.GetExtension(fuploadDocu.PostedFile.FileName).Substring(1);
                    using (CustomerCareBLLClient objclient = new CustomerCareBLLClient())
                    {
                        objComplaint.maxId = Convert.ToInt32(objclient.MAXPHOTOID());

                        ViewState["PicName"] = Convert.ToString(objComplaint.maxId) + '.' + Convert.ToString(FileExtension);
                        objComplaint.DocuFilename = ViewState["PicName"].ToString();
                        // objComplaint.Docu = ViewState["PicName"].ToString();
                    }
                    // fuploadDocu.PostedFile.SaveAs(Server.MapPath("~/img/") + ViewState["PicName"].ToString());


                }

                else if (!string.IsNullOrEmpty(lblDocu.Text))
                {

                    // objComplaint.Docu = lblDocu.Text;
                    ViewState["PicName"] = lblDocu.Text;
                }
                else
                {

                    ViewState["PicName"] = null;
                }

                using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
                {


                    strRetval = proxy.ManageComplaint(objComplaint);
                    rtnVal = strRetval.Split('/');
                }
                if (rtnVal[0] == "2")
                {
                    if (ViewState["PicName"] != null)
                    {
                        FileInfo TheFile = new FileInfo(Server.MapPath("~/Files/CustomerCare/") + ViewState["PicName"].ToString());
                        if (!TheFile.Exists)
                        {
                            fuploadDocu.PostedFile.SaveAs(Server.MapPath("~/Files/CustomerCare/") + ViewState["PicName"].ToString());
                        }

                    }

                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                }
                else
                {

                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));

                }

                if (rtnVal[0] == "2")
                {

                    message = "Action taken successfully!";
                }
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='viewAdminComplain.aspx?linkn=" +Server.UrlDecode( Request.QueryString["linkn"]) + "&linkm=" +Server.UrlDecode( Request.QueryString["linkm"]) + "&btn=" +Server.UrlDecode( Request.QueryString["btn"]) + "&tab=" +Server.UrlDecode( Request.QueryString["tab"]) + "&PgIndx=" +Server.UrlDecode( Request.QueryString["PgIndx"]) + "&PgSize=" +Server.UrlDecode( Request.QueryString["PgSize"]) + "';", true);
//window.location='viewAdminComplain.aspx?linkm=G6&linkn=39&btn=54&tab=74&ranNum=FCF55A303B71B84D326FB1D06E332A26';
            }


            else
            {
                string[] outValues = strRetval.Split(';');
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                outValues = null;
            }
        }

        catch (Exception ex)
        {
            objComplaint = null;
            strRetval = string.Empty;
            throw new Exception(ex.Message);
        }
        finally
        {
            objComplaint = null;
        }
    }

    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlStatus.SelectedValue == "3")
        {
            trforword.Visible = true;
            FillForwardedUser();
        }
        else
        {
            trforword.Visible = false;
        }
    }

    private void FillStatus()
    {
        try
        {
            objComplaint.Action = "ST";
            List<ComplainStatus> listcate;
            using (CustomerCareBLLClient clientobj = new CustomerCareBLLClient())
            {
                listcate = clientobj.GetComplStatusList(objComplaint);

            }

            ddlStatus.DataSource = listcate;
            ddlStatus.DataTextField = "StatusName";
            ddlStatus.DataValueField = "StatusId";
            ddlStatus.DataBind();
            ddlStatus.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    private void FillForwardedUser()
    {
        try
        {
            objComplaint.Action = "FU";
            List<ForwaredUser> listcate;
            using (CustomerCareBLLClient clientobj = new CustomerCareBLLClient())
            {
                listcate = clientobj.GetComplUserList(objComplaint);
            }

            ddlfrwrded.DataSource = listcate;
            ddlfrwrded.DataTextField = "DesigNm";
            ddlfrwrded.DataValueField = "DesigID";
            ddlfrwrded.DataBind();
            ddlfrwrded.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='viewAdminComplain.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

    }
    //window.location='viewAdminComplain.aspx?linkm=G6&linkn=39&btn=54&tab=74&ranNum=FCF55A303B71B84D326FB1D06E332A26';

}
