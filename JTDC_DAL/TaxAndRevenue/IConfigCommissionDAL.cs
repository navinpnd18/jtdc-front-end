using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity;
namespace JTDC_DAL
{
    public interface IConfigCommissionDAL
    {
        List<ConfigCommission> ViewConfigCommission(ConfigCommission objConfigComisonPrpty);
        string MngConfigCommission(ConfigCommission objLeasPrpty);
        List<ConfigCommission> ViewComisonPymntDtls(ConfigCommission objComisonPymntPrpty);
        string MngComisonPymnt(ConfigCommission objPymntComisonPrpty);
    }
}
