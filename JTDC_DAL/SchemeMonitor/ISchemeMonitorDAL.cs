using System;
using System.Collections.Generic;
using JTDC_Entity.SchemeMonitor;

namespace JTDC_DAL.SchemeMonitor
{
    public interface ISchemeMonitorDAL
    {
        string AddScheme(SchemeE sm);
        List<SchemeE> ViewScheme(SchemeE sm);
        string AddSchemeAllotment(SchemeAllotment sa);
        List<SchemeAllotment> ViewSchemeAllotment(SchemeAllotment sa);
        string AddStatus(Status sa);
        List<Status> ViewStatus(Status sa);

        List<Report> ViewReport(Report re);
    }
}
