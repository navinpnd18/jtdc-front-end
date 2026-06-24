using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using JTDC_Entity;
using JTDC_DAL;


namespace JTDC_BLL.HotelManagement
{
    [ServiceContract]
    public interface IFoodItem
    {
        [OperationContract]
        List<FoodItemE> ViewFoodItem(FoodItemE objFoodItemE);

        [OperationContract]
        string AddFoodItem(FoodItemE objFoodItemE);
        [OperationContract]
        string AddFoodItemRate(FoodItemE objFoodItemE);
        [OperationContract]
        List<FoodItemE> ViewFoodItemRate(FoodItemE objFoodItemE);
    }
}
