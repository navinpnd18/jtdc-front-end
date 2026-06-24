using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

    public partial class ViewCoverTender : System.Web.UI.Page
    {
        #region Member Variable
        Tender objTender = null;
        string retVal = "";
        private List<Tender> objList = null;

        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["TId"]))
                {
                    TenderDetails();
                }
            }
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
                    txtTenderNo.Text = objList[0].TenderNo;
                    txtTenderDate.Text = objList[0].TenderCreationDate;
                    txtWorkNo.Text = objList[0].WorkNo;
                    ddlProcurementId.SelectedValue = objList[0].ProcurementId.ToString();
                    txtNoofStages.Text = objList[0].NoofStage.ToString();
                    ddlDocCatId.SelectedValue = objList[0].DocCategoryId.ToString();
                    txtTenderCalledFor.Text = objList[0].TenderCalledFor.ToString();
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

            }
            catch (Exception ex)
            { }
        }
    }
