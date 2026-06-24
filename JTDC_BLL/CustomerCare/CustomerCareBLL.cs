using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Customercare;
using JTDC_DAL.CustomerCare;
using JTDC_BLL.Fault;

namespace JTDC_BLL.CustomerCare
{
    
     [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
   public class CustomerCareBLL:ICustomerCareBLL

    {
         string msg;
       CustomerCareDAL objdal = new CustomerCareDAL();
      

        public List<FeedbackE> GetFeedbackList(FeedbackE objfeedback)
        {
           return objdal.GetFeedbackList(objfeedback);
        }


        public List<RTIE> GetRTIDetailList(RTIE objRTI)
        {
            return objdal.GetRTIDetailList(objRTI);
        }

        public List<RTIE> GetRTIList(RTIE objRTI)
        {
            return objdal.GetRTIList(objRTI);
        }


        public string TakeAction(RTIE objRTI)
        {
            return objdal.TakeAction(objRTI);
        }


        public string ManageComplaint(ComplaintE objComplaint)
        {
            return objdal.ManageComplaint(objComplaint);
        }

        public List<ComplaintE> GetComplaintList(ComplaintE objComplaint)
        {
            return objdal.GetComplaintList(objComplaint);
        }


        public string MAXPHOTOID()
        {
            return objdal.MAXPHOTOID();
        }


        public string ManageRTI(RTIE objRTI)
        {
            return objdal.ManageRTI(objRTI);
        }


        public List<ForwaredUser> GetRTIUserList(RTIE objRTI)
        {
            return objdal.GetRTIUserList(objRTI);

        }



        public List<RTIStatus> GetRTIIUserId(RTIE objRTI)
        {
            return objdal.GetRTIIUserId(objRTI);
        }



        public List<ForwaredUser> GetComplUserList(ComplaintE objComplaint)
        {
            return objdal.GetComplUserList(objComplaint);

        }





        public List<ComplainStatus> GetComplaintStatusFromComplaintId(ComplaintE objComplaint)
        {
            return objdal.GetComplaintStatusFromComplaintId(objComplaint);
        }


        public List<ComplainStatus> GetComplStatusList(ComplaintE objCompl)
        {
            return objdal.GetComplStatusList(objCompl);
        }


        public List<GlobalLink> GetGLink(RTIE ObjCom)
        {
            return objdal.GetGLink(ObjCom);
        }

        public List<PrimaryLink> GetPLink(RTIE ObjCom)
        {
            return objdal.GetPLink(ObjCom);
        }

        public List<Designation> GetDesignation(RTIE ObjCom)
        {
            return objdal.GetDesignation(ObjCom);
        }


        public string ManageComponent(RTIE ObjRTI)
        {
            return objdal.ManageComponent(ObjRTI);
        }


        public List<RTIE> GetComponentList(RTIE ObjRTI)
        {
            return objdal.GetComponentList(ObjRTI);
        }


        public List<ComponentCls> GetComponent(RTIE ObjRTI)
        {
            return objdal.GetComponent(ObjRTI);
        }


        public string ManageAuthoritySetting(RTIE ObjRTI)
        {
            return objdal.ManageAuthoritySetting(ObjRTI);
        }


        public List<RTIE> EDITApproveAuthority(RTIE objRTI)
        {
            return objdal.EDITApproveAuthority(objRTI);
        }


        System.Data.DataSet ICustomerCareBLL.EDITApproveAuthorityDs(RTIE objRTI)
        {
            return objdal.EDITApproveAuthorityDs(objRTI);
        }


        public List<RTIE> VIEWApproveAuthority(RTIE objRTI)
        {
            return objdal.VIEWApproveAuthority(objRTI); 
        }


        public string ManageFeedback(FeedbackE objfeedback)
        {
         
            return objdal.ManageFeedback(objfeedback);

        }
    }
}
