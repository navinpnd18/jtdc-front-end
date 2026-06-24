using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;

namespace JTDC_BLL.Business
{
    public partial class PropertyManageBL : IPropertyManageBL
    {
        public string MngShop(ShoppingComplex objShopComplx)
        {
            ShoppingComplexDAL obj = new ShoppingComplexDAL();
            return obj.MngShop(objShopComplx);
        }
        public List<ShoppingComplex> ViewShopDtls(ShoppingComplex objShopComplx)
        {
            ShoppingComplexDAL obj = new ShoppingComplexDAL();
            return obj.ViewShopDtls(objShopComplx);
        }
        public string MngShopOwnerShip(ShoppingComplex objShopComplx)
        {
            ShoppingComplexDAL obj = new ShoppingComplexDAL();
            return obj.MngShopOwnerShip(objShopComplx);
        }
        //public List<ShoppingComplex> ViewShopOwnerShipDtls(ShoppingComplex objShopComplx)
        //{
        //    ShoppingComplexDAL obj = new ShoppingComplexDAL();
        //    return obj.ViewShopOwnerShipDtls(objShopComplx);
        //}
        public string MngShopPaymentConfig(ShopPaymentConfig objShopPymntPrpty)
        {
            ShoppingComplexDAL obj = new ShoppingComplexDAL();
            return obj.MngShopPaymentConfig(objShopPymntPrpty);
        }
        public List<ClsShopPropertyDtls> ViewShopPaymentConfigDtls(ShopPaymentConfig objShopPrpty)
        {
            ShoppingComplexDAL obj = new ShoppingComplexDAL();
            return obj.ViewShopPaymentConfigDtls(objShopPrpty);
        }
        public List<GenerateShopXMLDetails> GetShopTaxValue(ShopPaymentConfig objShopPymntPrpty)
        {
            ShoppingComplexDAL obj = new ShoppingComplexDAL();
            return obj.GetShopTaxValue(objShopPymntPrpty);
        }
    }
}
