using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_DAL.Inventory;
using JTDC_Entity.Inventory;
using System.ServiceModel;


namespace JTDC_BLL.Inventory
{
     [ServiceContract]
    partial interface IInventory
    {
        [OperationContract]
        List<ItemCategory> ViewItemCategory(ItemCategory enObjItemCat);
        [OperationContract]
        string AddItemCategory(ItemCategory enObjItemCat);
        [OperationContract]
        List<ItemSubCategory> ViewItemSubCategory(ItemSubCategory enObjItemCat);
        [OperationContract]
        string AddItemSubCategory(ItemSubCategory enObjItemCat);
        [OperationContract]
        List<Item> ViewItem(Item enObjItem);
        [OperationContract]
        string AddItem(Item enObjItem);
        [OperationContract]
        List<ReqIndent> ViewReqIndent(ReqIndent enObjReqIndent);
        [OperationContract]
        string AddReqIndent(ReqIndent enObjReqIndent);
        [OperationContract]
        List<DispIndent> ViewDispIndent(DispIndent enObjDispIndent);
        [OperationContract]
        string AddDispIndent(DispIndent enObjDispIndent);
        [OperationContract]
        List<RecvIndent> ViewRecvIndent(RecvIndent enObjRecvIndent);
        [OperationContract]
        string AddRecvIndent(RecvIndent enObjRecvIndent);
        [OperationContract]
        List<ItemStock> ViewItemStock(ItemStock enObjItemStock);
        [OperationContract]
        string AddItemStock(ItemStock enObjItemStock);
        [OperationContract]
        List<ItemStock> UnitWiseStockDetails(ItemStock enObjItemStock);
        [OperationContract]
        List<InventoryRpt> InventoryReport(InventoryRpt enInvRpt);
    }
}
