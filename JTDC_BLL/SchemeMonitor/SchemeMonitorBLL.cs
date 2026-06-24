using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_DAL.SchemeMonitor;
using JTDC_Entity.SchemeMonitor;

namespace JTDC_BLL.SchemeMonitor
{
    public partial class SchemeMonitorBLL:ISchemeMonitorBLL
    {
        public string AddScheme(SchemeE sm)
        {
            ISchemeMonitorDAL objSMDal = new SchemeMonitorDAL();
            return objSMDal.AddScheme(sm);
        }
        public List<SchemeE> ViewScheme(SchemeE sm)
        {
            ISchemeMonitorDAL objSMDal = new SchemeMonitorDAL();
            return objSMDal.ViewScheme(sm);
        }

        public string AddSchemeAllotment(SchemeAllotment sa)
        {
            ISchemeMonitorDAL objSMDal = new SchemeMonitorDAL();
            return objSMDal.AddSchemeAllotment(sa);
        }
        public List<SchemeAllotment> ViewSchemeAllotment(SchemeAllotment sa)
        {
            ISchemeMonitorDAL objSMDal = new SchemeMonitorDAL();
            return objSMDal.ViewSchemeAllotment(sa);
        }
        public  string AddStatus(Status sa)
        {
            ISchemeMonitorDAL objSMDal = new SchemeMonitorDAL();
            return objSMDal.AddStatus(sa);
        }
        public List<Status> ViewStatus(Status sa)
        {
            ISchemeMonitorDAL objSMDal = new SchemeMonitorDAL();
            return objSMDal.ViewStatus(sa);
        }

        public List<Report> ViewReport(Report re)
        {
            ISchemeMonitorDAL objSMDal = new SchemeMonitorDAL();
            return objSMDal.ViewReport(re);
        }
    }
}
