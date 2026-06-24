#region Page Info
//**********************************************************************************************
// File Name             : createThreeBidOpenTender.aspx.cs
// Description           : Add Three Bid Tender Details
// Created by            : Bindeswari Sahoo
// Created on            : 06-JAN-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_TEN_THREEBIDMANAGETENDER
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;


    public partial class NewCorrigendum : System.Web.UI.Page
    {
        #region Member Variable
        Tender objTender = null;
        string retVal = "";
        private List<Tender> objList;
        private string NewDirectory;
        #endregion

        #region Member Function
        private string CreateTender(int status)
        {
            try
            {
                // Assign property Values
                objTender = new Tender();
                objTender.Action = "M";
                objTender.TenderId = int.Parse(Request.QueryString["TId"]);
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
                objTender.GenBidOpen = txtGenBidDate.Text.Trim();
                objTender.GenBidOpenTime = txtGenBidTime.Text.Trim();
                objTender.TechBidOpen = txtTechBidDate.Text.Trim();
                objTender.TechBidOpenTime = txtTechBidTime.Text.Trim();
                objTender.CostBidOpen = txtCostBidDate.Text.Trim();
                objTender.CostBidOpenTime = txtCostBidTime.Text.Trim();
                objTender.CreatedBy = int.Parse(Session["UserId"].ToString());
                objTender.FinishStatus = status;
                using (TenderBLClient Bl = new TenderBLClient())
                {
                    // Create Tender
                    retVal = Bl.ManageTender(objTender);
                }

            }
            catch (Exception ex)
            { }
            return retVal;
        }
        private void TenderDetails()
        {
            try
            {
                objTender = new Tender();
                objList = new List<Tender>();
                objTender.Action = "V";
                objTender.BidType = 1;
                objTender.TenderId = int.Parse(Request.QueryString["TId"]);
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
                    txtTenderClosingDate.Text = objList[0].TenderCreationDate.ToString();
                    txtTenderClosingTime.Text = objList[0].TenderClosingTime.ToString();
                    txtTechBidDate.Text = objList[0].TechBidOpen.ToString();
                    txtTechBidTime.Text = objList[0].TechBidOpenTime.ToString();
                    txtCostBidDate.Text = objList[0].CostBidOpen.ToString();
                    txtCostBidTime.Text = objList[0].CostBidOpenTime.ToString();
                }
                //btnReset.Text = "Cancel";

            }
            catch (Exception ex)
            { }
        }
        //private string MakeDirectory()
        //{
        //    try
        //    {
        //        string strFilePath = string.Empty;
        //        NewDirectory = Server.MapPath("~/TenderProcess/CorrigendumFiles/");
        //        // Check if directory exists
        //        if (!System.IO.Directory.Exists(NewDirectory))
        //        {
        //            // Create the directory.
        //            System.IO.Directory.CreateDirectory(NewDirectory);
        //        }

        //        if (fupFile.HasFile)
        //        {
        //            using (CommonBLClient proxy = new CommonBLClient())
        //            {
        //                retVal = proxy.GetMaxUploadId("A").ToString();
        //            }

        //            tablemaxid = retVal + Path.GetExtension(fupFile.FileName);
        //            strFilePath = NewDirectory + tablemaxid; //Server.MapPath(strlFilePath + strlPageName);
        //            if (File.Exists(strFilePath))
        //            {
        //                File.Delete(strFilePath);
        //            }
        //            fupFile.PostedFile.SaveAs(strFilePath);
        //            //ObjProperty.WBWMApproval = strlPageName;
        //        }
        //        else
        //        {
        //            if (lblFluphoto.Text != "")
        //                retVal = "1";
        //            else
        //                retVal = "";
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Write("<script>alert('" + ex.Message + "')</script>");
        //    }
        //    return retVal;
        //}
        #endregion

        #region page load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["TId"]))
                {
                    TenderDetails();
                    btnCreate.Visible = false;
                }
            }
        }
        #endregion 

        #region Button Click Events
        protected void btnFinish_Click(object sender, EventArgs e)
        {
            // To Create Tender.
            retVal = CreateTender(1);
            switch (retVal)
            {
                case "1":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='NewCorrigendum.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                    break;
                case "2":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='ViewTender.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&type=3';", true);
                    break;
                default:
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                    break;
            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["TId"]))
            {
                // To cancel Modifications
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='DeptviewTenderDocument.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&type=3';", true);
            }
            else
            {
                // To Reset Fields
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to Reset?');window.location.replace(window.location.href);", true);
            }
        }
        #endregion

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            retVal = CreateTender(0);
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
        //protected void btnUpload_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (MakeDirectory() == "")
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", "alert('Please Enter Valid File');", true);
        //            return;
        //        }
        //        ///Assign Property Values

        //        objTender.Action = "U";
        //        objTender.Remarks = txtCorrRemarks.Text;
        //        objTender.FilesName = tablemaxid;
        //        objTender.FileType = "C";

        //        using (TenderBLClient proxy = new TenderBLClient())
        //        {
        //            retVal = proxy.UploadCorrigenderDoc(objTender);
        //        }

        //        switch (retVal)
        //        {
        //            case "1":
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //                break;
        //            default:
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
        //                break;

        //        }
        //        ModifyPopup.Show();
        //    }

        //    catch (Exception ex)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + ex.Message + "');", true);
        //    }
        //}
    }
