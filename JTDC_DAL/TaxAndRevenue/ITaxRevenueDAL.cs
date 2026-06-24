using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.TaxAndRevenue;
using JTDC_Entity.OnlineBooking;


namespace JTDC_DAL.TaxAndRevenue
{
    public interface ITaxRevenueDAL
    {
        List<ManageRavenueE> ViewManageRevenue(ManageRavenueE objMngRev);
        List<ManageRavenueE> ViewTaxConfig(ManageRavenueE objMngRev);
        List<MiscRev> ViewMiscRev(MiscRev objMngRev);
        List<ConfigComm> ViewConfigComm(ConfigComm objConfigComm);
        List<ConfigTaxVal> ViewConfigTaxValue(ConfigTaxVal enConfigTaxVal);
        List<ChildBooking> ViewChildBookingPol(ChildBooking enChildBooking);
        string AddRevenueHead( ManageRavenueE mr);
        string AddTaxConfig(ManageRavenueE mr);
        string AddMiscRev(MiscRev entMiscRev);
        string AddConfigComm(ConfigComm enConfigComm);
        string AddConfigTaxValue(ConfigTaxVal enConfigTaxVal);
        string AddChildBookingPol(ChildBooking enChildBokng);

        List<ReportRavenue> GetRevenueRpt(ReportRavenue objRevenue);
        List<ReportRavenue> GetRevenueRptDetail(ReportRavenue objRevenue);

    }
}
