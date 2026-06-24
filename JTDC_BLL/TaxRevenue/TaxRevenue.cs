using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.TaxAndRevenue;
using JTDC_DAL.TaxAndRevenue;
using JTDC_Entity.OnlineBooking;


namespace JTDC_BLL.TaxRevenue
{
    public partial class TaxRevenue:ITaxRevenue
    {
        
        /// <summary>
        /// Calling Dal method to Add Revenue Head
        /// </summary>
        /// <param name="mr"></param>
        /// <returns></returns>
        public string AddRevenueHead(ManageRavenueE mr)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.AddRevenueHead(mr);
        }
        /// <summary>
        /// Calling Dal Method to view Revenue Head Details
        /// </summary>
        /// <param name="objMngRev"></param>
        /// <returns></returns>
        public List<ManageRavenueE> ViewManageRevenue(ManageRavenueE objMngRev)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.ViewManageRevenue(objMngRev);
        }
        public string AddTaxConfig(ManageRavenueE mr)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.AddTaxConfig(mr);
        }
        public List<ManageRavenueE> ViewTaxConfig(ManageRavenueE objMngRev)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.ViewTaxConfig(objMngRev);
        }
        public string AddMiscRev(MiscRev objMngRev)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.AddMiscRev(objMngRev);
        }
        public List<MiscRev> ViewMiscRev(MiscRev objMngRev)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.ViewMiscRev(objMngRev);
        }
        public string AddConfigComm(ConfigComm enConfigComm)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.AddConfigComm(enConfigComm);
        }
        public List<ConfigComm> ViewConfigComm(ConfigComm objConfigComm)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.ViewConfigComm(objConfigComm);
        }
        public string AddConfigTaxValue(ConfigTaxVal enConfigTaxVal)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.AddConfigTaxValue(enConfigTaxVal);
        }
        public List<ConfigTaxVal> ViewConfigTaxValue(ConfigTaxVal enConfigTaxVal)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.ViewConfigTaxValue(enConfigTaxVal);
        }
        public string AddChildBookingPol(ChildBooking enChildBokng)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.AddChildBookingPol(enChildBokng);
        }
       public List<ChildBooking> ViewChildBookingPol(ChildBooking enChildBooking)
        {
            ITaxRevenueDAL itrd = new TaxRevenueDAL();
            return itrd.ViewChildBookingPol(enChildBooking);
        }
        //Added by Swasti
       public List<ReportRavenue> GetRevenueRpt(ReportRavenue objRevenue)
       {
           ITaxRevenueDAL itrd = new TaxRevenueDAL();
           return itrd.GetRevenueRpt(objRevenue);
       }

       public List<ReportRavenue> GetRevenueRptDetail(ReportRavenue objRevenue)
       {
           ITaxRevenueDAL itrd = new TaxRevenueDAL();
           return itrd.GetRevenueRptDetail(objRevenue);
       }
    }
}
