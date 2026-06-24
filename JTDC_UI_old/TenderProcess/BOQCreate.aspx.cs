#region Page Info
//**********************************************************************************************
// File Name             : BOQCreate.aspx.cs
// Description           : Create BOQ
// Created by            : Bindeswari Sahoo
// Created on            : 01-MAR-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_JTDC_TEN_UPLOADBOQ
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.IO;
using TenderProcess;


    public partial class BOQCreate : System.Web.UI.Page
    {
        #region Member Variables
        Tender objTender = null;
        List<Tender> objList = null;
        private int Id = 0;
        string retVal = "";
        private string NewDirectory;
        private string tablemaxid;
        #endregion
       
        #region Member Functions
        private void fillTender()
        {
            try
            {
                objTender = new Tender();
                objTender.Action = "T";
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.FillCommonDropdown(objTender);
                }
                if (objList.Count > 0)
                {
                    ddlTenderNo.DataSource = objList;
                    ddlTenderNo.DataTextField = "TenderNo";
                    ddlTenderNo.DataValueField = "TenderNo";
                }
                else
                    ddlTenderNo.DataSource = null;
                ddlTenderNo.DataBind();
                ddlTenderNo.Items.Insert(0, new ListItem("-Select-", "0"));
            }
            catch (Exception ex)
            { }
        }
        private void fillWork()
        {
            try
            {
                objTender = new Tender();
                objTender.Action = "W";
                objTender.TenderNo = ddlTenderNo.SelectedValue;
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.FillCommonDropdown(objTender);
                }
                if (objList.Count > 0)
                {
                    ddlWorkNo.DataSource = objList;
                    ddlWorkNo.DataTextField = "WorkNo";
                    ddlWorkNo.DataValueField = "TenderId";
                }
                else
                    ddlWorkNo.DataSource = null;
                ddlWorkNo.DataBind();
                ddlWorkNo.Items.Insert(0, new ListItem("-Select-", "0"));
            }
            catch (Exception ex)
            { }
        }
        private string MakeDirectory()
        {
            try
            {
                string strFilePath = string.Empty;
                NewDirectory = Server.MapPath("~/TenderProcess/TFileUpload/");
                // Check if directory exists
                if (!System.IO.Directory.Exists(NewDirectory))
                {
                    // Create the directory.
                    System.IO.Directory.CreateDirectory(NewDirectory);
                }

                if (FupFile.HasFile)
                {
                    //using (CommonBLClient proxy = new CommonBLClient())
                    //{
                    //    retVal = proxy.GetMaxUploadId("A").ToString();
                    //}
                    retVal = "129";
                    tablemaxid = retVal + Path.GetExtension(FupFile.FileName);
                    strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
                    if (File.Exists(strFilePath))
                    {
                        File.Delete(strFilePath);
                    }
                    FupFile.PostedFile.SaveAs(strFilePath);
                    //ObjProperty.WBWMApproval = strlPageName;
                }
                else
                {
                    retVal = "";
                }

            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "')</script>");
            }
            return retVal;
        }
        //private void AddBOQDoc()
        //{
        //    try
        //    {

        //        if (MakeDirectory() == "")
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
        //            return;
        //        }
        //        ///Assign Property Values
        //        objTender = new Tender();
        //        if (Request.QueryString["TNID"] == null)
        //        {
        //            objTender.Action = "A";
        //            objTender.UploadDocId = 0;
        //        }
        //        else
        //        {
        //            objTender.Action = "U";
        //            objTender.UploadDocId = Convert.ToInt32(Request.QueryString["TNID"]);
        //        }

        //        objTender.TenderNo = Convert.ToString(ddlTenderNo.SelectedValue);
        //        objTender.WorkNo = Convert.ToString(ddlWorkNo.SelectedValue);
        //        objTender.AttachMntCatId = 4;
        //        objTender.UploadFile = tablemaxid;
        //        objTender.SeqNo = txtSeqNo.Text.ToString();
        //        objTender.AttachMntNm = txtAttachment.Text.ToString();
        //        objTender.Description = txtDesc.Text.ToString();
        //        objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());

        //        using (TenderBLClient proxy = new TenderBLClient())
        //        {
        //            retVal = proxy.AddUploadDocument(objTender);
        //        }

        //        switch (retVal)
        //        {
        //            case "1":
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //                FillGrid();
        //                break;
        //            case "2":
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //                FillGrid();
        //                break;
        //            default:
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //                break;
        //        }
        //    }

        //    catch (Exception ex)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        //    }

        //}
        protected void FillGrid()
        {
            try
            {
                objTender = new Tender();
                objTender.Action = "V";
                objTender.WorkNo = ddlWorkNo.SelectedValue;
                objTender.PageNo = 0;
                objTender.PageSize = 0;
                objTender.AttachMntCatId = 4;
                //objt.UploadDocId = Convert.ToInt32(ddlTenderNo.SelectedValue);
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewTndrDoc(objTender);
                }
                grdDocs.DataSource = objList;
                grdDocs.DataBind();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
            }

        }
        //private void DeleteBOQ(int rowIndex)
        //{
        //    try
        //    {
        //        string cbSelect = string.Empty;
        //        cbSelect = cbSelect.Trim(',');
        //        objTender = new Tender();
        //        objTender.Action = "B";
        //        objTender.UploadDocId =int.Parse(grdDocs.DataKeys[rowIndex].Value.ToString());
        //        objTender.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
        //        using (TenderBLClient proxy = new TenderBLClient())
        //        {
        //            retVal = proxy.AddUploadDocument(objTender);
        //        }
        //        switch(retVal)
        //        {
        //            case "715":
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('"+CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal))+"');", true);
        //            FillGrid();
        //            break;
        //            default:
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //            break;
        //        }
               
        //    }
        //    catch (Exception ex)
        //    { }
        //}
        private void addMoreBOQ()
        {
            objTender = new Tender();
            if (ViewState["BOQLIST"] != null)
            {
                objList = (List<Tender>)ViewState["BOQLIST"];
                if (MakeDirectory() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                    return;
                }
                objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                objTender.UploadFile = tablemaxid;
                objTender.SeqNo = txtSeqNo.Text.Trim();
                objTender.AttachMntNm = txtAttachment.Text.Trim();
                objTender.Description = txtDesc.Text.Trim();
                var PNo = objList.Where(P => P.SeqNo == txtSeqNo.Text.Trim());
                if (PNo.Count<Tender>() > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtSeqNo.ClientID + "').focus();alert('Duplicate Sequence No. is not allowed !');", true);
                    }
                    else
                    {
                        objList.Add(objTender);
                        ClearFields();
                    }

                ViewState["BOQLIST"] = objList;
                grdDocs.DataSource = objList;
                grdDocs.DataBind();
                if (grdDocs.Rows.Count > 0)
                { btnDiv.Visible = true; }
                else { btnDiv.Visible = false; }
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + lbtnAddMore.ClientID + "').focus();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Property details.", true);
            }
        }
        private void ClearFields()
        {
            txtSeqNo.Text = "";
            txtAttachment.Text = "";
            txtDesc.Text = "";
        }
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlTenderNo.Focus();
                fillTender();
                objList = new List<Tender>();
                ViewState["BOQLIST"] = objList;
            }
        }
        #endregion

        #region Dropdown List Event
        protected void ddlTenderNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            fillWork();
        }
        protected void ddlWorkNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillGrid();
        }
        #endregion

        #region Linkbutton Event
        protected void lbtnAddMore_Click(object sender, EventArgs e)
        {
            addMoreBOQ();
        }
        protected void lbtnDetach_Click(object sender, EventArgs e)
        {
            GridViewRow row=(GridViewRow)((LinkButton)sender).NamingContainer;
            //DeleteBOQ(row.RowIndex);
            if (ViewState["BOQLIST"] != null)
            {
                ClearFields();
                objList = new List<Tender>();
                try
                {
                    objList = (List<Tender>)ViewState["BOQLIST"];
                    objList.RemoveAt(row.RowIndex);
                    ViewState["BOQLIST"] = objList;
                    grdDocs.DataSource = objList;
                    grdDocs.DataBind();
                    if (grdDocs.Rows.Count > 0)
                    { btnDiv.Visible = true; }
                    else { btnDiv.Visible = false; }
                }
                catch { objList = null; }
                finally { objList = null; }
            }
        }
        #endregion

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string strRetval = "";
            objTender = new Tender();
            try
            {
                if (ViewState["BOQLIST"] == null || ((List<Tender>)ViewState["BOQLIST"]).Count == 0)
                {
                    //txtLicenseNumber.Focus();
                    strRetval = FupFile.ClientID + ";Please Select BOQ File !";
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');", true);
                    outValues = null;
                }
                else
                {
                    objTender.Action = "A";
                    objTender.TenderId = int.Parse(ddlWorkNo.SelectedValue);
                    objTender.TenderList = (List<Tender>)ViewState["BOQLIST"];
                    objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                    using (TenderBLClient proxy = new TenderBLClient())
                    {
                        retVal = proxy.ManageUploadBOQ(objTender);
                    }
                    string Message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + Message + "');window.location.replace(window.location.href);", true);
                }
            }
            catch (Exception ex)
            {
                objTender = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Exception", "alert('" + ex.Message + "');", true);
            }
            finally { objTender = null; objList = null; }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to Reset?');window.location.replace(window.location.href);", true);
        }
       
    }
