#region Page Info
//**********************************************************************************************
// File Name             : AddCorrigendum.aspx
// Description           : This page is for ModifyCorrigendum
// Created by            : Subhashree Chinaray
// Created on            : 23/Sep/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TEN_MANAGEUNAPPLIEDTENDER
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using CommonService;
using System.IO;
using TenderProcess;

public partial class TenderProcess_AddCorrigendum : System.Web.UI.Page
{
    #region Member Variables
    Tender objTender = null;
    List<Tender> objList = null;
    private int pageSize = 10;
    private int pageIndex = 1;
    private int state = 0;
    string retVal = "";
    private string NewDirectory;
    private string tablemaxid;
    private string message;
    #endregion


    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            if (!string.IsNullOrEmpty(Request.QueryString["WrkNo"]))
            {
                hdnWrkno.Value = Request.QueryString["WrkNo"];
                TenderDetails();
            }

            uploadDiv.Visible = false;
            txtRefNo.Text = "";
            btnUpload.Visible = false;
            txtCorrRemarks.Text = "";

            txtBidDate.Attributes.Add("readonly","true");
            txtBidTime.Attributes.Add("readonly", "true");
            txtBOQCreationDate.Attributes.Add("readonly", "true");
            txtBOQCreationTime.Attributes.Add("readonly", "true");
            txtCostBidDate.Attributes.Add("readonly", "true");
            txtCostBidTime.Attributes.Add("readonly", "true");
            txtTenderClosingDate.Attributes.Add("readonly", "true");
            txtTenderClosingTime.Attributes.Add("readonly", "true");
            txtTenderReqTimeFr.Attributes.Add("readonly", "true");
            txtTenderReqTimeTo.Attributes.Add("readonly", "true");
            txtTenderReqTo.Attributes.Add("readonly", "true");
            txtTenderReq.Attributes.Add("readonly", "true");

        }
    }
    #endregion



    #region Member Function
    private void TenderDetails()
    {
        try
        {
            objTender = new Tender();
            objList = new List<Tender>();
            objTender.Action = "V";
            objTender.BidType = 1;
            objTender.TenderId = int.Parse(hdnWrkno.Value);
            using (TenderBLClient proxy = new TenderBLClient())
            {
                objList = proxy.ViewTender(objTender);
            }
            if (objList.Count > 0)
            {
                txtEstimatedCost.Text = objList[0].EstimatedCost.ToString();
                txtEMD.Text = objList[0].EMD.ToString();
                txtCostofBOQ.Text = objList[0].CostofBOQ.ToString();
                txtServiceCharge.Text = objList[0].ServiceCharge.ToString();
                rbtnGenDoc.SelectedValue = objList[0].GenUploadDocReq.ToString();
                txtDescWork.Text = objList[0].WorkDec.ToString();
                txtTenderReq.Text = objList[0].TenderRequstFrom.ToString();
                txtTenderReqTo.Text = objList[0].TenderRequestTo.ToString();
                txtTenderReqTimeFr.Text = objList[0].RequestTimeFrom.ToString();
                txtTenderReqTimeTo.Text = objList[0].RequestTimeTo.ToString();
                txtBOQCreationDate.Text = objList[0].BOQCreation.ToString();
                txtBOQCreationTime.Text = objList[0].BOQTime.ToString();
                txtBidDate.Text = objList[0].BidClar.ToString();
                txtBidTime.Text = objList[0].BidClarTime.ToString();
                txtTenderClosingDate.Text = objList[0].TenderClosingFrom.ToString();
                txtTenderClosingTime.Text = objList[0].TenderClosingTime.ToString();
                //txtTechBidDate.Text = objList[0].TechBidOpen.ToString();
                //txtTechBidTime.Text = objList[0].TechBidOpenTime.ToString();
                txtCostBidDate.Text = objList[0].CostBidOpen.ToString();
                txtCostBidTime.Text = objList[0].CostBidOpenTime.ToString();
                txtRefNo.Text = objList[0].RefNo.ToString();
            }
            //btnReset.Text = "Cancel";
            btnUpload.Visible = true;
            uploadDiv.Visible = true;
        }
        catch (Exception ex)
        { }
    }

    #region Button Event
    protected void btnCreate_Click(object sender, EventArgs e)
    {
         CreateTender();

        //switch (retVal)
        //{
        //    case "1":
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='createThreeBidOpenTender.aspx?TenNo=" + txtTenderNo.Text.Trim() + "&TenDt=" + txtTenderDate.Text.Trim() + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
        //        break;
        //    case "2":
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='viewBidOpenTender.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
        //        break;
        //    default:
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //        break;
        //}
    }


    protected void btnReset_Click(object sender, EventArgs e)
    {
        //if (!string.IsNullOrEmpty(Request.QueryString["TId"]))
        //{
        //    // To cancel Modifications
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='DeptviewTenderDocument.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&type=3';", true);
        //}
        //else
        //{
        //    // To Reset Fields
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to Reset?');window.location.replace(window.location.href);", true);
        //}
        string myscript = "top.hidePageModal({reload:true});";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", myscript, true);

    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            if (MakeDirectory(fupFile) == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
                return;
            }
            ///Assign Property Values
            objTender = new Tender();
            objTender.Action = "A";
            objTender.TenderId = int.Parse(hdnWrkno.Value);
            objTender.RefNo = txtRefNo.Text.Trim();
            objTender.Remarks = txtCorrRemarks.Text;
            objTender.FilesName = tablemaxid;
            objTender.FileType = "C";
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());

            using (TenderBLClient proxy = new TenderBLClient())
            {
                retVal = proxy.UploadCorrigenderDoc(objTender);
            }
            //message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
            //  string myscript = "alert('" + message + "');top.hidePageModal({reload:true});";
            //  ScriptManager.RegisterStartupScript(this, this.GetType(), "script", myscript, true);
            switch (retVal)
            {
                case "1":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');top.hidePageModal({reload:true});", true);
                    break;
                default:
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');top.hidePageModal({reload:true});", true);

                    break;

            }

        }

        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        }
    }

    #endregion
    #endregion

    #region Member Function
    private void CreateTender()
    {
        try
        {
            // Assign property Values
            objTender = new Tender();
            objTender.Action = "C";
            objTender.TenderId = int.Parse(hdnWrkno.Value);
            objTender.EstimatedCost = decimal.Parse(txtEstimatedCost.Text.Trim());
            objTender.EMD = decimal.Parse(txtEMD.Text.Trim());
            objTender.CostofBOQ = decimal.Parse(txtCostofBOQ.Text.Trim());
            objTender.ServiceCharge = decimal.Parse(txtServiceCharge.Text.Trim());
            objTender.GenUploadDocReq = int.Parse(rbtnGenDoc.SelectedValue);
            objTender.WorkDec = txtDescWork.Text.Trim();
            objTender.TenderRequstFrom = txtTenderReq.Text.Trim();
            objTender.TenderRequestTo = txtTenderReqTo.Text.Trim();
            objTender.RequestTimeFrom = txtTenderReqTimeFr.Text.Trim();
            objTender.RequestTimeTo = txtTenderReqTimeTo.Text.Trim();
            objTender.BOQCreation = txtBOQCreationDate.Text.Trim();
            objTender.BOQTime = txtBOQCreationTime.Text.Trim();
            objTender.BidClar = txtBidDate.Text.Trim();
            objTender.BidClarTime = txtBidTime.Text.Trim();
            objTender.TenderClosingFrom = txtTenderClosingDate.Text.Trim();
            objTender.TenderClosingTime = txtTenderClosingTime.Text.Trim();
            //objTender.GenBidOpen = txtGenBidDate.Text.Trim();
            //objTender.GenBidOpenTime = txtGenBidTime.Text.Trim();
            //objTender.TechBidOpen = txtTechBidDate.Text.Trim();
            //objTender.TechBidOpenTime = txtTechBidTime.Text.Trim();
            objTender.CostBidOpen = txtCostBidDate.Text.Trim();
            objTender.CostBidOpenTime = txtCostBidTime.Text.Trim();
            objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
            ////objTender.RefNo = txtRefNo.Text.Trim();
            using (TenderBLClient Bl = new TenderBLClient())
            {
                // update Tender according to corrigendum.
                retVal = Bl.ManageTender(objTender);
            }
         
            if (retVal == "2")
            {
                TenderDetails();
                txtEstimatedCost.Enabled = false;
                txtEMD.Enabled = false;
                txtCostofBOQ.Enabled = false;
                txtServiceCharge.Enabled = false;
                rbtnGenDoc.Enabled = false;
                txtDescWork.Enabled = false;
                txtTenderReq.Enabled = false;
                txtTenderReqTo.Enabled = false;
                //txtTenderReqTimeFr.Enabled = false;
                //txtTenderReqTimeTo.Enabled = false;
                txtTenderReqTimeFr.Attributes["class"] = "form-control input-small";
                txtTenderReqTimeTo.Attributes["class"] = "form-control input-small";

                txtBOQCreationDate.Enabled = false;
                //txtBOQCreationTime.Enabled = false;
                txtBOQCreationTime.Attributes["class"] = "form-control input-small";
                txtBidDate.Enabled = false;
                //txtBidTime.Enabled = false;
                txtBidTime.Attributes["class"] = "form-control input-small";
                txtTenderClosingDate.Enabled = false;
                //txtTenderClosingTime.Enabled = false;
                txtTenderClosingTime.Attributes["class"] = "form-control input-small";
                txtCostBidDate.Enabled = false;
                //txtCostBidTime.Enabled = false;
                txtCostBidTime.Attributes["class"] = "form-control input-small";
                uploadDiv.Visible = true;
                btnUpload.Visible = true;
                btnCreate.Visible = false;
            }
        }
        catch (Exception ex)
        { }
        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal));
        string myscript = "alert('" + message + "');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", myscript, true);
      

    }



    private string MakeDirectory(FileUpload fup)
    {
        try
        {
            string strFilePath = string.Empty;
            NewDirectory = Server.MapPath("~/TenderProcess/CorrigendumFiles/");
            // Check if directory exists
            if (!System.IO.Directory.Exists(NewDirectory))
            {
                // Create the directory.
                System.IO.Directory.CreateDirectory(NewDirectory);
            }

            if (fup.HasFile)
            {
                using (CommonBLClient proxy = new CommonBLClient())
                {
                    retVal = proxy.GetMaxUploadId("A").ToString();
                }
                //retVal = "12";
                tablemaxid = retVal + Path.GetExtension(fup.FileName);
                strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
                if (File.Exists(strFilePath))
                {
                    File.Delete(strFilePath);
                }
                fup.PostedFile.SaveAs(strFilePath);
                //ObjProperty.WBWMApproval = strlPageName;
            }
            else
            {
                //if (lblFluphoto.Text != "")
                //    retVal = "1";
                //else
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
}