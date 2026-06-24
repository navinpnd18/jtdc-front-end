using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    partial interface IPropertyManageBL
    {
        [OperationContract]
        string MngShop(ShoppingComplex objShopComplx);
        [OperationContract]
        List<ShoppingComplex> ViewShopDtls(ShoppingComplex objShopComplx);
        [OperationContract]
        string MngShopOwnerShip(ShoppingComplex objShopComplx);
        //[OperationContract]
        //List<ShoppingComplex> ViewShopOwnerShipDtls(ShoppingComplex objShopComplx);
         [OperationContract]
        string MngShopPaymentConfig(ShopPaymentConfig objShopPymntPrpty);
         [OperationContract]
         List<ClsShopPropertyDtls> ViewShopPaymentConfigDtls(ShopPaymentConfig objShopPymntPrpty);
         [OperationContract]
         List<GenerateShopXMLDetails> GetShopTaxValue(ShopPaymentConfig objShopPymntPrpty);
    }
}
