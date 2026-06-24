#region Page Info
//**********************************************************************************************
// File Name             : ReportOnManageDoc.aspx.cs
// Description           : Add Document Details
// Created by            : Rakesh Rana
// Created on            : 13-Jan-2016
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
using TIC;


    public partial class ReportOnManageDoc : System.Web.UI.Page
    {
        ManageDocE objmnge = new ManageDocE();
        List<ManageDocE> list = new List<ManageDocE>();
        ManageTicE objTIC = new ManageTicE();
        List<ManageTicE> objList = null;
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
                ddlCatagoryNm.Items.Insert(0, new ListItem("-Select-", "0"));
            }
            catch (Exception ex)
            { objTIC = null; objList = null; }
        }
        protected void FillGridviewMis()
        {
            objmnge.Action = "V";
            objmnge.CatagoryId = Convert.ToInt32(ddlCatagoryNm.SelectedValue);
            using (ManageDocBALClient proxy = new ManageDocBALClient())
            {
                list = proxy.ViewDoc(objmnge);
            }
            grdMngDocMis.DataSource = list;
            grdMngDocMis.DataBind();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
             if (!Page.IsPostBack)
             {
                 fillDocumentCategory();
                FillGridviewMis();
            }
        }
        protected void grdMngDocMis_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdMngDocMis.PageIndex = e.NewPageIndex;
            FillGridviewMis();
        }


        protected void grdMngDocMis_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            
            //if (e.CommandName == "download")
            //{
            //    //int index = Convert.ToInt32(e.CommandArgument);
            //    string url = Server.MapPath("~/ManageDoc/UploadedFiles/" + e.CommandArgument.ToString());
            //    //string url = grdMngDocMis.Rows[index].Cells[13].Text;
            //    System.IO.FileInfo file = new System.IO.FileInfo(url);
            //    if (file.Exists)
            //    {
            //        Response.Clear();
            //        //Response.AppendHeader("Content-Disposition:", "attachment; filename=" + file.Name);
            //        Response.AppendHeader("Content-Disposition:", "attachment; filename=" + url);
            //        Response.AppendHeader("Content-Length", file.Length.ToString());
            //        Response.ContentType = "application/octet-stream";
            //        //Response.TransmitFile(file.FullName);
            //        Response.WriteFile(url);
            //        Response.End();
            //    }
            //    else
            //    {
            //        Response.Write("NO FILE PRESENT");
            //    }
            //}
        }

        //protected void grdMngDocMis_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //   if ((DataControlRowType)e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        HyperLink hpl = (HyperLink)e.Row.FindControl("hplMIS");

        //        if (grdMngDocMis.DataKeys[e.Row.RowIndex].Values[0].ToString() != "")
        //        {

        //            hpl.Text = "Download";
        //            hpl.NavigateUrl = "~/ManageDoc/UploadedFiles/" + grdMngDocMis.DataKeys[e.Row.RowIndex].Values[0].ToString();
        //            //hpl.NavigateUrl = "javascript:my_window=window.open('ReportOnManageDoc.aspx?" + "~/ManageDoc/UploadedFiles/" + grdMngDocMis.DataKeys[e.Row.RowIndex].Values[0].ToString() + "' ,'my_window','width=1000,height=400,scrollbars=yes,toolbar=no,location=no,left=200,top=10,menubar=yes,resizable=yes,Target=_blank');my_window.focus()";
        //            //this.a_Oth.HRef = "javascript:my_window=window.open('FormAOtherDocuments.aspx?" + mURLPara + "','my_window','width=1000,height=400,scrollbars=yes,toolbar=no,location=no,left=200,top=10,menubar=yes,resizable=yes,Target=_blank');my_window.focus()";
        //            hpl.Target = "_blank";
        //        }
        //        else
        //        {
        //            hpl.Text = "";
        //            hpl.NavigateUrl = "#";
        //        }
        //    }
            

        //}
        protected void btnShow_Click(object sender, EventArgs e)
        {
            FillGridviewMis();
        }

        protected void grdMngDocMis_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
                System.Web.UI.HtmlControls.HtmlAnchor ancDwld = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("ancDwld");
                Label lblFile = (Label)e.Row.FindControl("lblFile");
                if (e.Row.Cells[3].Text != "")
                {
                    ancDwld.Visible = true;
                    lblFile.Visible = false;
                    ancDwld.InnerHtml = lblFile.Text;
                    ancDwld.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/ManageDoc/UploadedFiles/" + e.Row.Cells[3].Text;
                }
                else
                {
                    ancDwld.Visible = false; lblFile.Visible = true;
                }
            }
        }
    }
