using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;

namespace JTDC_DAL
{
    public interface ITenderDAL
    {
        /// <summary>
        /// Created By Bindeswari on 01-Feb-2016 to manage Tenders
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageTender(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 05-Feb-2016 to manage unapplied Tenders
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageUnappliedTender(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 05-Feb-2016 to view unapplied Tenders
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewUnappliedTender(Tender objTender);
        string ManageThreeBidTender(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 04-Feb-2016 to view Tenders
        /// </summary>
        /// <param name="objallowance"></param>
        /// <returns></returns>
        List<Tender> ViewTender(Tender objallowance);
        /// <summary>
        /// Created By Bindeswari on 09-Feb-2016 to manage current Tenders
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageCurrentTender(CurTender objTender);
        /// <summary>
        /// Created By Bindeswari on 09-Feb-2016 to view current Tenders
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewCurrentTender(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 11-Feb-2016 to manage opened Tenders
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageOpenedTender(CurTender objTender);
        /// <summary>
        /// Created By Bindeswari on 11-Feb-2016 to view opened Tenders
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewOpenedTender(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 15-Feb-2016 to manage Awarded Tenders
        /// </summary>
        /// <param name="objBidder"></param>
        /// <returns></returns>
        string ManageAwardTender(Bidders objBidder);
        /// <summary>
        /// Created By Bindeswari on 15-Feb-2016 to view Awarded Tenders
        /// </summary>
        /// <param name="objBidder"></param>
        /// <returns></returns>
        List<Bidders> ViewAwardTender(Bidders objBidder);
        /// <summary>
        /// Created By Bindeswari on 09-Feb-2016 to view current Tenders
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewTenderstobeAwarded(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 16-Feb-2016 to manage Bidders 
        /// </summary>
        /// <param name="objBidder"></param>
        /// <returns></returns>
        string ManageBidderRegistration(Bidders objBidder);
        /// <summary>
        /// Created By Bindeswari on 16-Feb-2016 to view Bidders
        /// </summary>
        /// <param name="objBidder"></param>
        /// <returns></returns>
        List<Bidders> ViewBidderRegistration(Bidders objBidder);
        /// <summary>
        /// Created By Bindeswari on 17-Feb-2016 to view Bidders
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewCancelledTender(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 17-Feb-2016 to view Bidders
        /// </summary>
        /// <param name="objBidder"></param>
        /// <returns></returns>
        List<Bidders> BiddersLogin(Bidders objBidder);
        /// <summary>
        /// Created By Bindeswari on 16-Feb-2016 to manage Bidders 
        /// </summary>
        /// <param name="objBidder"></param>
        /// <returns></returns>
        string ManageBidderLogin(Bidders objBidder);
        /// <summary>
        /// Created By Bindeswari on 21-Feb-2016 to fill Bidders
        /// </summary>
        /// <param name="objBidder"></param>
        /// <returns></returns>
        List<Bidders> ViewBidders(Bidders objBidder);
        /// <summary>
        /// Created By Bindeswari on 21-Feb-2016 to fill Dropdowns
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> FillCommonDropdown(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 24-Feb-2016 to fill Dropdowns
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewTenderDocuments(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 25-Feb-2016 to manage corrigender files
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string UploadCorrigenderDoc(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 24-Feb-2016 to fill Dropdowns
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewAddendumorcorrigendum(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 25-Feb-2016 to manage corrigender files
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageUploadBOQ(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 10-Jun-2016 to view Committee
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewUploadBOQ(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 01-Mar-2016 to manage Committee
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageCommittee(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 01-Mar-2016 to view Committee
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewCommittee(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 04-Mar-2016 to manage Library
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageLibrary(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 04-Mar-2016 to view Library
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewLibrary(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 23-Mar-2016 to manage Mandatory Docs
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageMandatoryDocs(MandatoryDoc objTender);
        /// <summary>
        /// Created By Bindeswari on 23-Mar-2016 to view Mandatory Docs
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<MandatoryDoc> ViewMandatoryDocs(MandatoryDoc objTender);
        #region Created By Rakesh Rana
        List<Tender> Fillddlst(Tender objfldlst);
        List<Tender> FillWNddlst(Tender objdd);
        string AddUploadDocument(Tender objUpld);
        List<Tender> ViewTndrDoc(Tender objTnV);
        #endregion

        /// <summary>
        /// Created By Bindeswari on 04-Mar-2016 to manage Library
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageBidTender(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 04-Mar-2016 to view Library
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewBidTender(Tender objTender);

        /// <summary>
        /// Created By Bindeswari on 31-Mar-2016 to New Tender
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> NewTender(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 31-Mar-2016 to manage Library
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageNewTender(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 01-Apr-2016 to manage Library
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        string ManageBidderDocs(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 31-Mar-2016 to New Tender
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewBidderDocs(Tender objTender);
        /// <summary>
        /// Created By Bindeswari on 31-Mar-2016 to New Tender
        /// </summary>
        /// <param name="objTender"></param>
        /// <returns></returns>
        List<Tender> ViewAllDocs(Tender objTender);
        string AddMandatoryDocument(Tender objTender);
        List<Tender> ViewMandatoryDocument(Tender objTender);
    }
}
