using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.TaxRevenue
{
    //class ConfigCommissionBLL
    //{
    //}
    public partial class TaxRevenue : ITaxRevenue
    {
        public List<ConfigCommission> ViewConfigCommission(ConfigCommission objConfigComisonPrpty)
        {
            ConfigCommissionDAL obj = new ConfigCommissionDAL();
            return obj.ViewConfigCommission(objConfigComisonPrpty);
        }
        public string MngConfigCommission(ConfigCommission objConfigComisonPrpty)
        {
            ConfigCommissionDAL obj = new ConfigCommissionDAL();
            return obj.MngConfigCommission(objConfigComisonPrpty);
        }
        public List<ConfigCommission> ViewComisonPymntDtls(ConfigCommission objConfigComisonPrpty)
        {
            ConfigCommissionDAL obj = new ConfigCommissionDAL();
            return obj.ViewComisonPymntDtls(objConfigComisonPrpty);
        }
        public string MngComisonPymnt(ConfigCommission objPymntComisonPrpty)
        {
            ConfigCommissionDAL obj = new ConfigCommissionDAL();
            return obj.MngComisonPymnt(objPymntComisonPrpty);
        }
    }
}
