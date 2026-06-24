#region Page Info
//**********************************************************************************************
// File Name             : createSingleBidTender.aspx.cs
// Description           : Add Single Bid Tender Details
// Created by            : Bindeswari Sahoo
// Created on            : 04-JAN-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  
// Procedures Used       :  USP_TEN_MANAGETENDER
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Web.UI;
using CommonService;
using TenderProcess;



    public partial class createSingleBidTender : System.Web.UI.Page
    {
        #region Member Variable
        Tender objTender = null;
        string retVal = "";
        private List<Tender> objList=null;
        
        #endregion

        #region Member Function
        private string CreateTender(int status)
        {
            try
            {
                // Assign property Values
                objTender = new Tender();
                if (!string.IsNullOrEmpty(Request.QueryString["TId"]))
                {
                    objTender.Action = "M";
                    objTender.TenderId = int.Parse(Request.QueryString["TId"]);
                }
                else
                objTender.Action = "A";
                objTender.TenderNo = txtTenderNo.Text.Trim();
                //ViewState["TenNo"] = txtTenderNo.Text.Trim();
                objTender.TenderCreationDate = txtTenderDate.Text.Trim();
                objTender.TenderCreationTime = txtCreationTime.Text;
                objTender.WorkNo = txtWorkNo.Text.Trim();
                objTender.TenderType =txtTenderType.Text.Trim();
                objTender.NoofStage = int.Parse(txtNoofStages.Text.Trim());
                //objTender.DocCategoryId = int.Parse(ddlDocCatId.SelectedValue);
                objTender.TenderCalledFor = txtTenderCalledFor.Text.Trim();
                objTender.MobileNo = txtMobileNo.Text.Trim();
                objTender.EmailId = txtEmailId.Text.Trim();
                objTender.PhoneNo = txtPhoneNo.Text.Trim();
                objTender.EstimatedCost = decimal.Parse(txtEstimatedCost.Text.Trim());
                objTender.EMD = decimal.Parse(txtEMD.Text.Trim());
                objTender.CostofBOQ = decimal.Parse(txtCostofBOQ.Text.Trim());
                objTender.ServiceCharge = decimal.Parse(txtServiceCharge.Text.Trim());
                objTender.Region = int.Parse(ddlRegion.SelectedValue);
                objTender.COT = int.Parse(ddlCOT.SelectedValue);
                objTender.MultipleSubmission = int.Parse(rbtnMultipleSubmission.SelectedValue);
                objTender.GenUploadDocReq = int.Parse(rbtnGenDoc.SelectedValue);
                objTender.WorkDec = txtDescWork.Text.Trim();
                objTender.Remarks = txtRemarks.Text.Trim();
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
                objList=new List<Tender>();
                objTender.Action = "V";
                objTender.BidType = 1;
                objTender.TenderId =int.Parse(Request.QueryString["TId"]);
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewTender(objTender);
                }
                if (objList.Count > 0)
                {
                    txtTenderNo.Text = objList[0].TenderNo;
                    txtTenderDate.Text = objList[0].TenderCreationDate;
                    txtCreationTime.Text = objList[0].TenderCreationTime;
                    txtWorkNo.Text = objList[0].WorkNo;
                    txtTenderType.Text = objList[0].TenderType.ToString();
                    txtNoofStages.Text = objList[0].NoofStage.ToString();
                    //ddlDocCatId.SelectedValue = objList[0].DocCategoryId.ToString();
                    txtTenderCalledFor.Text = objList[0].TenderCalledFor;
                    txtMobileNo.Text = objList[0].MobileNo.Trim();
                    txtEmailId.Text = objList[0].EmailId.Trim();
                    txtPhoneNo.Text = objList[0].PhoneNo.Trim();
                    txtEstimatedCost.Text = objList[0].EstimatedCost.ToString();
                    txtEMD.Text = objList[0].EMD.ToString();
                    txtCostofBOQ.Text = objList[0].CostofBOQ.ToString();
                    txtServiceCharge.Text = objList[0].ServiceCharge.ToString();
                    ddlRegion.SelectedValue = objList[0].Region.ToString();
                    ddlCOT.SelectedValue = objList[0].COT.ToString();
                    rbtnGenDoc.SelectedValue = objList[0].GenUploadDocReq.ToString();
                    txtDescWork.Text = objList[0].WorkDec.ToString();
                    txtRemarks.Text = objList[0].Remarks.ToString();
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
                    txtCostBidDate.Text = objList[0].CostBidOpen.ToString();
                    txtCostBidTime.Text = objList[0].CostBidOpenTime.ToString();
                }
                btnFinish.Text = "Update";
                btnReset.Text = "Cancel";
            
            }
            catch (Exception ex)
            { }
        }
        #endregion

        #region page load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "window.location.href='../Login.aspx';", true);

            if (!IsPostBack)
            {
                //using (CommonBLClient proxy = new CommonBLClient())
                //{
                //    retVal = proxy.GetMaxUploadId("A").ToString();
                //}
                if (!string.IsNullOrEmpty(Request.QueryString["TenNo"]))
                {
                    txtTenderDate.Text = Request.QueryString["TenDt"];
                    txtTenderNo.Text = Request.QueryString["TenNo"];
                    txtTenderDate.Enabled = false;
                    txtTenderNo.Enabled = false;
                }

                //txtTenderDate.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
                txtTenderDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtNoofStages.Text = "1";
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
            // To Create Tender
            retVal=CreateTender(1);
            switch (retVal)
            {
                case "1":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='createSingleBidOpenTender.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                    break;
                case "2":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='ViewTender.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&type=1';", true);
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to cancel?');window.location='ViewTender.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&type=1';", true);
            }
            else
            {
               
                // To Reset Fields
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('Are you sure want to Reset?');window.location='createSingleBidOpenTender.aspx?TenNo=" + txtTenderNo.Text.Trim() + "&TenDt=" + txtTenderDate.Text.Trim() + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                if (!string.IsNullOrEmpty(Request.QueryString["TenNo"]))
                {
                    txtTenderDate.Text = Request.QueryString["TenDt"];
                    txtTenderNo.Text = Request.QueryString["TenNo"];
                    txtTenderDate.Enabled = false;
                    txtTenderNo.Enabled = false;
                }
            }
        }
        #endregion

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            retVal = CreateTender(0);
            switch (retVal)
            {
                case "1":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='createSingleBidOpenTender.aspx?TenNo=" + txtTenderNo.Text.Trim() + "&TenDt=" + txtTenderDate.Text.Trim() + "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                    break;
                case "2":
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');window.location='viewBidOpenTender.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
                    break;
                default:
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "alert('" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(retVal)) + "');", true);
                    break;
            }
            
        }

    }
   
