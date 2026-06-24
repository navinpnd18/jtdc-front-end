#region Page Info
//**********************************************************************************************
// File Name             : takeactionRTIPopup.aspx
// Description           : This page takes action
// Created by            :  Subhashree Chinaray
// Created on            :  01/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Function Name          : 
// Procedures Used       :  USP_JTDC_CC_ManageRTI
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


    public partial class takeactionPopUp : System.Web.UI.Page
    {
        RTIE objRTI = new RTIE();
        List<RTIE> list = new List<RTIE>();
        string strRetval, message;
        string[] rtnVal;
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["RTIId"]))
                {
                    FillRemarkGridView(Convert.ToInt32(Server.UrlDecode( Request.QueryString["RTIId"])));
                    FillCategory();
                    GetData();
                    txtActiondt.Text = DateTime.Now.Date.ToString("dd-MMM-yyyy");
                    txtActiondt.Attributes.Add("readonly","true");

                    if (Session["UserId"].ToString() == "23")
                    {

                        //=====================Department director==============================

                        hdnPIOtype.Value = "2";
                        foreach (ListItem item in ddlSts.Items)
                        {
                            if (item.Value == "3")
                            {
                                item.Attributes.Add("disabled", "disabled");
                            }
                        }
                    }

                    else
                    {
                        //==============================JTDC User (DGM,GM etc) =======================
                        hdnPIOtype.Value = "1";

                    }
                }

            }
        }



        private void FillCategory()
        {
            try
            {
                objRTI.Action = "ST";
                List<RTIE> listcate;
                using (CustomerCareBLLClient clientobj = new CustomerCareBLLClient())
                {
                    listcate = clientobj.GetRTIList(objRTI);

                }

                ddlSts.DataSource = listcate;
                ddlSts.DataTextField = "StatusName";
                ddlSts.DataValueField = "StatusId";
                ddlSts.DataBind();
                ddlSts.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }




        protected void FillRemarkGridView(int RTIId)
        {
            objRTI.Action = "R";

            objRTI.RTIId = RTIId;
            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                list = proxy.GetRTIDetailList(objRTI);
            }
            grdRTIRemark.DataSource = list;
            grdRTIRemark.DataBind();

           

        }



        private void FillForwardedUser()
        {
            try
            {
                objRTI.Action = "FU";
                List<ForwaredUser> listcate;
                using (CustomerCareBLLClient clientobj = new CustomerCareBLLClient())
                {
                    listcate = clientobj.GetRTIUserList(objRTI);
                }

                ddlfrwrded.DataSource = listcate;

                ddlfrwrded.DataTextField = "DesigNm";
                ddlfrwrded.DataValueField = "DesigId";
                ddlfrwrded.DataBind();
                ddlfrwrded.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        protected void GetData()
        {

            try
            {
                objRTI.Action = "E";
                objRTI.RTIId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["RTIId"]));

                using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
                {
                    list = proxy.GetRTIDetailList(objRTI);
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

                        if (string.IsNullOrEmpty(item.ApplicantName))
                        {
                            lblApplicantName.Text = "";
                        }
                        else
                        {
                            lblApplicantName.Text = item.ApplicantName.Trim();
                        }


                        if (string.IsNullOrEmpty(item.CreatedOn.ToString()))
                        {
                            lblAppdt.Text = "";
                        }

                        else
                        {
                            lblAppdt.Text = item.Component;
                        }

                        if (string.IsNullOrEmpty(item.EmailId))
                        {
                            lblmailId.Text = "";
                        }
                        else
                        {
                            lblmailId.Text = item.EmailId.Trim();
                        }

                        if (string.IsNullOrEmpty(item.StatusName))
                        {
                            lblStatus.Text = "";
                        }
                        else
                        {
                            lblStatus.Text = item.StatusName.Trim().ToString();
                        }

                        if (string.IsNullOrEmpty(item.Subjectt))
                        {
                            lblSub.Text = "";
                        }

                        else
                        {
                            lblSub.Text = item.Subjectt.Trim().ToString();
                        }

                        ddlSts.SelectedValue = item.StatusId.ToString();
                        if (ddlSts.SelectedValue == "3")
                        {
                            trforword.Visible = true;
                            FillForwardedUser();
                            ddlfrwrded.SelectedValue = item.ActionToBeTakenBy.ToString();
                        }
                        else
                        {
                            trforword.Visible = false;
                        }
                        //  ddlSts_SelectedIndexChanged(new object { }, new EventArgs { });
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
                if (ddlSts.SelectedValue == "0" || ddlSts.SelectedValue == " ")
                {
                    return ddlSts.ClientID + ";Please select Status !";
                }
                if (ddlSts.SelectedItem.Text == "InProgress")
                {
                    return ddlSts.ClientID + ";Please Select the status except Inprogress !";
                }
                //if (ddlfrwrded.SelectedValue == "0" || ddlfrwrded.SelectedValue == " ")
                //{
                //    return ddlfrwrded.ClientID + ";Please select Forwarded To !";
                //}
                if (txtActionInfo.Text == string.Empty)
                {
                    return txtActionInfo.ClientID + ";Please enter Information  !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtActionInfo, "Remarks") != "PASS")
                    {
                        return txtActionInfo.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtActionInfo, "Information ");
                    }

                }
                if (FileuploadRefDocu.HasFile)
                {
                    if (ValidateFileUpload() != "PASS")
                    {

                        return FileuploadRefDocu.ClientID + ";" + ValidateFileUpload();
                    }
                    if (UploadFileSize() != "PASS")
                    {

                        return FileuploadRefDocu.ClientID + ";" + UploadFileSize();
                    }

                }
                return "1";
            }
            catch { return ddlSts.ClientID + ";Sorry ! You can not Take Action !"; }



        }

        protected string ValidateFileUpload()
        {


            //check that the file is of the permitted file type
            string fileExtension = Path.GetExtension(FileuploadRefDocu.FileName);

            fileExtension = fileExtension.ToLower();

            string[] acceptedFileTypes = { ".jpeg",".png",".jpg",".docx",".doc",".pdf"};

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
        { //check file size up to 15 MB
            if (FileuploadRefDocu.PostedFile.ContentLength > 15728640)
            {
                return "File size exceeds 15MB";
            }
            else
            {
                return "PASS";
            }
        }

        protected void btnSub_Click(object sender, EventArgs e)
        {
            TakeAction();
        }


        private void TakeAction()
        {
            try
            {
                 if ((strRetval = ValidateAll()) == "1")
            {


                if (Request.QueryString["RTIId"] == null)
                {
                    objRTI.Action = "US";
                    objRTI.RTIId = 0;
                }
                else
                {
                    objRTI.Action = "US";
                    objRTI.RTIId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["RTIId"]));
                }
                objRTI.TokenId = lblTokenId.Text;
                if (ddlSts.SelectedValue == "3")
                {
                    objRTI.ActionToBeTakenBy = Convert.ToInt32(ddlfrwrded.SelectedValue);
                }
                objRTI.EmailId = lblmailId.Text;
                objRTI.ActionTakendt = txtActiondt.Text.Trim();
                objRTI.ActionTakenInfo = txtActionInfo.Text.Trim();
                objRTI.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                objRTI.StatusId = Convert.ToInt32(ddlSts.SelectedValue);
                objRTI.TokenId = lblTokenId.Text;
                objRTI.intPIOType = Convert.ToInt32(hdnPIOtype.Value);


                if (FileuploadRefDocu.PostedFile.ContentLength > 0)//1 MB
                {

                    var FileExtension = Path.GetExtension(FileuploadRefDocu.PostedFile.FileName).Substring(1);
                    using (CustomerCareBLLClient objclient = new CustomerCareBLLClient())
                    {
                        objRTI.maxId = Convert.ToInt32(objclient.MAXPHOTOID());

                        ViewState["PicName"] = Convert.ToString(objRTI.maxId) + '.' + Convert.ToString(FileExtension);
                        objRTI.DOCUFileName = ViewState["PicName"].ToString();
                        // objComplaint.Docu = ViewState["PicName"].ToString();
                    }
                    // fuploadDocu.PostedFile.SaveAs(Server.MapPath("~/img/") + ViewState["PicName"].ToString());


                }

                //else if (!string.IsNullOrEmpty(lblDocu.Text))
                //{

                //    // objComplaint.Docu = lblDocu.Text;
                //    ViewState["PicName"] = lblDocu.Text;
                //}
                //else
                //{

                //    ViewState["PicName"] = null;
                //}





                using (CustomerCareBLLClient clientobj = new CustomerCareBLLClient())
                {
                    strRetval = clientobj.TakeAction(objRTI);
                    rtnVal = strRetval.Split('/');
                }
                message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                if (rtnVal[0] == "2")
                {
                    message = "Action taken successfully!";
                }
               ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='takeactionAdminRTI.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);

                //window.location='takeactionAdminRTI.aspx?linkm=G6&linkn=40&btn=56&tab=77&ranNum=FEBEFE1CC5C87748EA02036DBE9E3D67';

               if (rtnVal[0].ToString() == "2")
               {
                   if (ViewState["PicName"] != null)
                   {
                       FileInfo TheFile = new FileInfo(Server.MapPath("~/Files/CustomerCare/") + ViewState["PicName"].ToString());
                       if (!TheFile.Exists)
                       {
                           FileuploadRefDocu.PostedFile.SaveAs(Server.MapPath("~/Files/CustomerCare/") + ViewState["PicName"].ToString());
                       }

                   }


               }



                //if (strRetval == "1")
                //{
                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Record Escalated Successfully!');", true);
                //}
                //else if (strRetval == "4")
                //{
                //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('Record already exist!');", true);
                //}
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
                objRTI = null;
                strRetval = string.Empty;
                throw new Exception(ex.Message);
            }
            finally
            {
                objRTI = null;
            }
        }



        protected void ddlSts_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (Session["UserId"].ToString() == "23")
            {
                foreach (ListItem item in ddlSts.Items)
                {
                    if (item.Value == "3")
                    {
                        item.Attributes.Add("disabled", "disabled");
                    }
                }
            }


            //if (Session["DesigID"] != "11")
            //{
                if (ddlSts.SelectedValue == "3")
                {
                    trforword.Visible = true;
                    FillForwardedUser();
                }
                else
                {
                    trforword.Visible = false;
                }
            //}

            
           
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "window.location='takeactionAdminRTI.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
           
        }
        //window.location='takeactionAdminRTI.aspx?linkm=G6&linkn=40&btn=56&tab=77&ranNum=FEBEFE1CC5C87748EA02036DBE9E3D67';

        protected void grdRTIRemark_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
                System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
                HiddenField hdnFilePath = (HiddenField)e.Row.FindControl("hdnFilePath");
                if (hdnFilePath.Value != "")
                {
                    divDoc.Visible = true;
                    //anchView.InnerHtml = hdnFilePath.Value;
                    anchView.InnerHtml = "Download Link";
                    anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/CustomerCare/" + hdnFilePath.Value;
                }
                else
                {
                    divDoc.Visible = false;
                }
            }


        }
}
