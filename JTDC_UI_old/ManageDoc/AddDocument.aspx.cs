
#region Page Info
//**********************************************************************************************
// File Name             : AddDocument.aspx.cs
// Description           : Add Document Details
// Created by            : Rakesh Rana
// Created on            : 04-Jan-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_DOCUMENT_MANAGE
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DocumentManage;
using System.IO;
using CommonService;
using TIC;



    public partial class AddDocument : System.Web.UI.Page
    {
        #region Member Variable
        ManageDocE objmng = new ManageDocE();
        string retVal = "";
        string NewDirectory = "";
        string tablemaxid = "";
        ManageTicE objTIC = new ManageTicE();
        List<ManageTicE> objList = null;
        #endregion

        #region Member Function
        protected string ValidateFileUpload()
        {


            //check that the file is of the permitted file type
            string fileExtension = Path.GetExtension(FluPhoto.FileName);

            fileExtension = fileExtension.ToLower();

            string[] acceptedFileTypes = { ".doc", ".docx", ".pdf",".xlsx",".xls"};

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
                return "Invalid format. Please choose doc,docx,pdf,xlsx,xls file format!!!";
            }


        }

        protected string UploadFileSize()
        { //check file size
            decimal size = Math.Round(((decimal)FluPhoto.PostedFile.ContentLength / (decimal)(1024 * 1024)), 2);

            if (size > 5)
            {
                return "File size exceeds 5MB.";
            }
            else
            {
                return "PASS";
            }
        }

        protected string ValidateAll()
        {
            try
            {
                if (ddlCatagoryNm.SelectedValue == "0" || ddlCatagoryNm.SelectedValue== "")
                {
                    return ddlCatagoryNm.ClientID + ";Please enter Catagory  !";
                }

                if (txtTitle.Text == string.Empty)
                {
                    return txtTitle.ClientID + ";Please enter Title   !";
                }
                else
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtTitle, "Title ") != "PASS")
                    {
                        return txtTitle.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtTitle, "Title");
                    }
                }
                if (lblFluphoto.Text == "")
                {
                    if (!FluPhoto.HasFile)
                    {
                        return FluPhoto.ClientID + ";Please Upload File ";
                    }
                }
                if (FluPhoto.HasFile)
                {
                    if (ValidateFileUpload() != "PASS")
                    {

                        return FluPhoto.ClientID + ";" + ValidateFileUpload();
                    }
                    if (UploadFileSize() != "PASS")
                    {

                        return FluPhoto.ClientID + ";" + UploadFileSize();
                    }

                }
                if (txtDescription.Text != string.Empty)
                {
                    if (CommonHelper.ValidateTextbox_First_Char(txtDescription, "Descrption ") != "PASS")
                    {
                        return txtDescription.ClientID + ";" + CommonHelper.ValidateTextbox_First_Char(txtDescription, "Descrption");
                    }
                }

                return "1";
            }
            catch { return ddlCatagoryNm.ClientID + ";Sorry ! You can not upload Document !"; }
        }
        private void CreateManageD()
        {
            try
            {
                if ( MakeDirectory() == "" )
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                    return;
                }
                //Assign Property Values

                if (Request.QueryString["SId"] == null)
                {
                    objmng.Action = "A";
                    objmng.DocumentId = 0;
                   
                }
                else
                {
                    objmng.Action = "U";
                    objmng.DocumentId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["SId"]));
                }
                objmng.CatagoryId = Convert.ToInt32(ddlCatagoryNm.SelectedValue);
                objmng.Title = txtTitle.Text.ToString();
                objmng.FileName=tablemaxid;
                objmng.Description=txtDescription.Text.ToString();
                objmng.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
            

             using(ManageDocBALClient proxy=new ManageDocBALClient())
             {
                retVal=proxy.AddDoc(objmng);
             }


             switch (retVal)
             {
                 case "1":
                     ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location.replace(window.location.href);", true);
                     break;
                 case "2":
                     ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='ViewDocument.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                     break;
                 default:
                     ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                     break;
             }
            }
        
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }
        }
        private void fillDocumentCategory()
        {
            try
            {
                objTIC = new ManageTicE();
                objTIC.Action = "C";
                objList = new List<ManageTicE>();
                using (ManageTicBalClient proxy = new ManageTicBalClient())
                {
                    objList = proxy.ViewDocCategory(objTIC);
                }

                ddlCatagoryNm.DataSource = objList;
                ddlCatagoryNm.DataValueField = "CatgoryId";
                ddlCatagoryNm.DataTextField = "CatgoryName";
                ddlCatagoryNm.DataBind();
               ddlCatagoryNm.Items.Insert(0,new ListItem("-Select-","0"));
            }
            catch (Exception ex)
            { objTIC = null; objList = null; }
        }
        #endregion

        #region For FileUpload
        private string MakeDirectory()
        {
            try
            {
                NewDirectory = Server.MapPath("~/ManageDoc/UploadedFiles/");
                // Check if directory exists
                if (!System.IO.Directory.Exists(NewDirectory))
                {
                    // Create the directory.
                    System.IO.Directory.CreateDirectory(NewDirectory);
                }
           

                if (FluPhoto.HasFile)
                {
                    //hdnFldFluPhoto.Value = "1";
                    //HiddenField hdfcc = (HiddenField).FindControl("hdfcc");
                    //strlFileExt = System.IO.Path.GetExtension(FluPhoto.FileName.ToLower());
                    //strlPageName = "WB_WM_Approval.pdf";  //Weights & measures approval
                    //strlPageName = StrlFNM + strlPageName;//StrlFNM contains userid and date time
                    string strFilePath = string.Empty;
                    using (CommonBLClient proxy = new CommonBLClient())
                    {
                        retVal = proxy.GetMaxUploadId("A").ToString();
                    }


                    tablemaxid = retVal+Path.GetExtension(FluPhoto.FileName);
                    strFilePath = NewDirectory + tablemaxid ; //Server.MapPath(strlFilePath + strlPageName);
                    if (File.Exists(strFilePath))
                    {
                        File.Delete(strFilePath);
                    }
                    FluPhoto.PostedFile.SaveAs(strFilePath);
                    //ObjProperty.WBWMApproval = strlPageName;
                }
                else
                {
                    if (lblFluphoto.Text != "")
                        retVal = "1";
                    else
                        retVal = "";
                }
                
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "')</script>");
            }
            return retVal;
        }
        #endregion
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillDocumentCategory();
                if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
                {
                    //objDist.DistrictId = Convert.ToInt32(Request.QueryString["DId"].ToString());
                    //int hdnId = Convert.ToInt32(Request.QueryString["DId"]);
                    GetData();
                    hdnfldSub.Value = "1";
                    btnSubmit.Text = "Update";
                    btnReset.Text = "Cancel";
                }
            
            
            } 

        }
        public void GetData()
        {
            objmng.Action = "E";
            objmng.DocumentId = Convert.ToInt32(Server.UrlDecode( Request.QueryString["SId"].ToString()));
            List<ManageDocE> list = new List<ManageDocE>();
            using (ManageDocBALClient proxy = new ManageDocBALClient())
            {
                list = proxy.ViewDoc(objmng);
            }

            foreach (var item in list)
            {
                ddlCatagoryNm.SelectedValue = item.CatagoryId.ToString();
                txtDescription.Text = item.Description.Trim();
                lblFluphoto.Text = item.FileName.ToString();
                txtTitle.Text = item.Title.Trim();
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
          try
            {
                if ((retVal = ValidateAll()) == "1")
                {
                CreateManageD();
                }


                else
                {
                    string[] outValues = retVal.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }

            }
          catch (Exception ex)
          {
              throw new Exception(ex.Message);

          }
          finally
          {
              objTIC = null;
              retVal = string.Empty;
          }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Request.QueryString["SId"]))
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to reset?');window.location.replace(window.location.href);", true);

            else
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='ViewDocument.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
        }

       
        //protected void btnSubmit_Click(object sender, EventArgs e)
        //{
        //    CreateManageD();
           
        //    //FluPhoto.SaveAs(Server.MapPath("fileUpload\\ManageDoc\\JTDC_UI\\" + FluPhoto.FileName));

        //}

       
    }
