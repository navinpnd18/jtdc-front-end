using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.TaxRevenue
{
    //interface IConfigCommissionBLL
    //{
    //}
    partial interface ITaxRevenue
    {
        [OperationContract]
        List<ConfigCommission> ViewConfigCommission(ConfigCommission objConfigComisonPrpty);
        [OperationContract]
        string MngConfigCommission(ConfigCommission objConfigComisonPrpty);
        [OperationContract]
        List<ConfigCommission> ViewComisonPymntDtls(ConfigCommission objConfigComisonPrpty);
        [OperationContract]
        string MngComisonPymnt(ConfigCommission objPymntComisonPrpty);
    }
}
