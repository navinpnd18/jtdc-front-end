using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class Tender : CommonProp
    {
        public int TenderId { get; set; }
        public string TenderNo { get; set; }
        public string TenderType { get; set; }
        public string TenderCreationDate { get; set; }
        public string TenderCreationTime { get; set; }
        public string WorkNo { get; set; }
        public int ProcurementId { get; set; }
        public string Procurement { get; set; }
        public int NoofStage { get; set; }
        public int DocCategoryId { get; set; }
        public string DocCategory { get; set; }
        public string TenderCalledFor { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string PhoneNo { get; set; }
        public decimal EstimatedCost { get; set; }
        public decimal EMD { get; set; }
        public decimal CostofBOQ { get; set; }
        public decimal ServiceCharge { get; set; }
        public int Region { get; set; }
        public int COT { get; set; }
        public string RegionName { get; set; }
        public string COTDesc { get; set; }
        public int MultipleSubmission { get; set; }
        public string GenDocReq { get; set; }
        public string MulSubmission { get; set; }
        public int GenUploadDocReq { get; set; }
        public string WorkDec { get; set; }
        public string Remarks { get; set; }
        public string TenderRequstFrom { get; set; }
        public string TenderRequestTo { get; set; }
        public string RequestTimeFrom { get; set; }
        public string RequestTimeTo { get; set; }
        public string BOQCreation { get; set; }
        public string BOQTime { get; set; }
        public string BidClar { get; set; }
        public string BidClarTime { get; set; }
        public string TenderClosingFrom { get; set; }
        public string TenderClosingTime { get; set; }
        public string CostBidOpen { get; set; }
        public string CostBidOpenTime { get; set; }
        public string TechBidOpen { get; set; }
        public string TechBidOpenTime { get; set; }
        public string GenBidOpen { get; set; }
        public string GenBidOpenTime { get; set; }
        public int BidType { get; set; }
        public int UploadDocId { get; set; }
        public string UploadDocIds { get; set; }
        public string AttachMntCatG { get; set; }
        public string FilesName { get; set; }
        public int AttachMntCatId { get; set; }
        public string UploadFile { get; set; }
        public string SeqNo { get; set; }
        public string AttachMntNm { get; set; }
        public string Description { get; set; }
        public int intNoOfStages { get; set; }
        public string commitmembers { get; set; }
        public string committype { get; set; }
        public string commitdesc { get; set; }
        public int commitsetid { get; set; }
        public string commitsetids { get; set; }
        public int FinishStatus { get; set; }
        public int Status { get; set; }
        public int TotCount { get; set; }
        public string AuthorizedDate { get; set; }
        public int AuthenticationStatus { get; set; }
        public int ConfirmStatus { get; set; }
        public string CancelTender { get; set; }
        public string RefNo { get; set; }
        public string FileType { get; set; }
        public string FileId { get; set; }
        public List<Tender> TenderList { get; set; }
        public string DocumentName { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public int requested { get; set; }
        public int rejected { get; set; }
        public int received { get; set; }
        public int submitted { get; set; }
        public int withdraw { get; set; }
        public int BidId { get; set; }
        public int EMDStatus { get; set; }
        public int BOQStatus { get; set; }
        public int WithdrawStatus { get; set; }
        public int RequestId { get; set; }
        public string OpenStage { get; set; }
        public string vchTitle { get; set; }
        public string vchUploadFile { get; set; }
        public int intBOQDocuId { get; set; }
        
        //--------------------------ADDED BY SUBHASHREE CHINARAY-------------------------------------
        public string vchGenTitle { get; set; }
        public string vchGenUploadFile { get; set; }
        public int intGenDocuId { get; set; }
        public int AwrdStatus { get; set; }
    }
    public class MandatoryDoc : CommonProp
    {
        public int TenId { get; set; }
        public int MandatoryDocId { get; set; }
        public string Title { get; set; }
        public string DocName { get; set; }
        public int DocId { get; set; }
    }
}
