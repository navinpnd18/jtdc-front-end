using System;
using System.Collections.Generic;
using JTDC_Entity.Inventory;
using JTDC.DAL.Data;
using System.Data.SqlClient;

namespace JTDC_DAL.Inventory
{
    public class InventoryDAL:IInventoryDAL
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[DataBaseHelper.ConnectionString].ConnectionString;

       
       public string AddItemCategory(ItemCategory enObjItemCat)
        {
            object outParam = null;
            object[] objArr = new object[] { 
                                              "P_CHRACTION", enObjItemCat.Action,
                                              "P_intItemCategoryId", enObjItemCat.ItemCategoryId,
                                              "P_vchItemCategoryIds", enObjItemCat.ItemCategoryIds,
                                              "P_vchItemCategoryName",enObjItemCat.ItemCategoryName,
                                              "P_vchDescription",enObjItemCat.Description,
                                              "P_intCreatedBy",enObjItemCat.CreatedBy,
                                             


                                        };
            try
            {
                SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_INV_ITEM_CATEGORY_AED", out outParam, objArr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return outParam.ToString();
        }
       public List<ItemCategory> ViewItemCategory(ItemCategory enObjItemCat)
       {
           SqlDataReader reader;
           List<ItemCategory> lstItemCat = new List<ItemCategory>();

           object[] arr = new object[] { 
                                          "P_CHRACTION", enObjItemCat.Action, 
                                           "P_intItemCategoryId", enObjItemCat.ItemCategoryId,
                                          "P_intPAGENO", enObjItemCat.PageNo, 
                                          "P_intPAGESIZE", enObjItemCat.PageSize,
                                         
                                         };
           try
           {
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_INV_ITEM_CATEGORY_VIEW", arr);
               lstItemCat = reader.DataReaderMapToList<ItemCategory>(MappingDirection.Auto);
           }
           catch (SqlException ex)
           {
               throw new Exception(ex.Message.ToString());
           }
           finally
           {
               reader = null;
           }
           return lstItemCat;
       }


       public string AddItemSubCategory(ItemSubCategory enObjItemSubCat)
       {
           object outParam = null;
           object[] objArr = new object[] { 
                                              "P_CHRACTION", enObjItemSubCat.Action,
                                              "P_intItemSubCategoryId", enObjItemSubCat.ItemSubCategoryId,
                                              "P_vchItemSubCategoryIds", enObjItemSubCat.ItemSubCategoryIds,
                                              "P_vchItemSubCategoryName",enObjItemSubCat.ItemSubCategoryName,
                                              "P_intItemCategoryId",enObjItemSubCat.ItemCategoryId,
                                              "P_vchDescription",enObjItemSubCat.Description,
                                              "P_intCreatedBy",enObjItemSubCat.CreatedBy,
                                             


                                        };
           try
           {
               SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_INV_ITEM_SUB_CATEGORY_AED", out outParam, objArr);
           }
           catch (Exception ex)
           {
               throw new Exception(ex.Message);
           }
           return outParam.ToString();
       }
       public List<ItemSubCategory> ViewItemSubCategory(ItemSubCategory enObjItemSubCat)
       {
           SqlDataReader reader;
           List<ItemSubCategory> lstItemCat = new List<ItemSubCategory>();

           object[] arr = new object[] { 
                                          "P_CHRACTION", enObjItemSubCat.Action, 
                                           "P_intItemSubCategoryId", enObjItemSubCat.ItemSubCategoryId,
                                          "P_intItemCategoryId",enObjItemSubCat.ItemCategoryId,
                                          "P_intPAGENO", enObjItemSubCat.PageNo, 
                                          "P_intPAGESIZE", enObjItemSubCat.PageSize,
                                         
                                         };
           try
           {
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_INV_ITEM_SUB_CATEGORY_VIEW", arr);
               lstItemCat = reader.DataReaderMapToList<ItemSubCategory>(MappingDirection.Auto);
           }
           catch (SqlException ex)
           {
               throw new Exception(ex.Message.ToString());
           }
           finally
           {
               reader = null;
           }
           return lstItemCat;
       }
       public string AddItem(Item enObjItem)
       {
           object outParam = null;
           object[] objArr = new object[] { 
                                              "P_CHRACTION", enObjItem.Action,
                                              "P_intItemId", enObjItem.ItemId,
                                              "P_vchItemName", enObjItem.ItemName,
                                              "P_vchItemIds", enObjItem.ItemIds,
                                              "P_intItemCategoryId",enObjItem.ItemCategoryId,
                                              "P_intItemSubCategoryId",enObjItem.ItemSubCategoryId,
                                              "P_intCreatedBy",enObjItem.CreatedBy,
                                             


                                        };
           try
           {
               SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_INV_ITEM_AED", out outParam, objArr);
           }
           catch (Exception ex)
           {
               throw new Exception(ex.Message);
           }
           return outParam.ToString();
       }
       public List<Item> ViewItem(Item enObjItem)
       {
            SqlDataReader reader;
            List<Item> lstItemCat = new List<Item>();

           object[] arr = new object[] { 
                                          "P_CHRACTION", enObjItem.Action, 
                                          "P_intItemId", enObjItem.ItemId,
                                          "P_intItemCategoryId",enObjItem.ItemCategoryId,
                                          "P_intItemSubCategoryId",enObjItem.ItemSubCategoryId,
                                          "P_INTPAGENO", enObjItem.PageNo, 
                                          "P_INTPAGESIZE", enObjItem.PageSize,
                                         
                                         };
           try
           {
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_INV_ITEM_VIEW", arr);
               lstItemCat = reader.DataReaderMapToList<Item>(MappingDirection.Auto);
           }
           catch (SqlException ex)
           {
               throw new Exception(ex.Message.ToString());
           }
           finally
           {
               reader = null;
           }
           return lstItemCat;

       }
       public string AddReqIndent(ReqIndent enObjReqIndent)
       {
           object outParam = null;
           object[] objArr = new object[] { 
                                              "P_CHRACTION", enObjReqIndent.Action,
                                              "P_intReqIndentMastId", enObjReqIndent.ReqIndentMastId,
                                              "P_vchReqIndentNo", enObjReqIndent.ReqIndentNo,
                                              
                                              "P_intTICId",enObjReqIndent.TICId,
                                              "P_intHOId",enObjReqIndent.HOId,
                                              "P_intLocationId", enObjReqIndent.LocationId,
                                              "P_intHotelId",enObjReqIndent.HotelId,
                                              "P_intCreatedBy",enObjReqIndent.CreatedBy,
                                              "P_XML_REQ_INDENT",enObjReqIndent.REQ_INDENT_XML== null? "" :enObjReqIndent.REQ_INDENT_XML.SerializeToXMLString(),
                                             


                                        };
           try
           {
               SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_INV_REQ_INDENT_AED", out outParam, objArr);
           }
           catch (Exception ex)
           {
               throw new Exception(ex.Message);
           }
           return outParam.ToString();
       }
       public List<ReqIndent> ViewReqIndent(ReqIndent enObjReqIndent)
       {
           SqlDataReader reader;
           List<ReqIndent> lstReqIndent = new List<ReqIndent>();

           object[] arr = new object[] { 
                                          "P_CHRACTION", enObjReqIndent.Action, 
                                          "P_intItemId", enObjReqIndent.ItemId,
                                          "P_intItemCategoryId",enObjReqIndent.ItemCategoryId,
                                          "P_intItemSubCategoryId",enObjReqIndent.ItemSubCategoryId,
                                          "P_intTICId",enObjReqIndent.TICId,
                                          "P_intHOId",enObjReqIndent.HOId,
                                          "P_intLocationId",enObjReqIndent.LocationId,
                                          "P_intHotelId",enObjReqIndent.HotelId,
                                          "P_intCreatedBy",enObjReqIndent.CreatedBy,
                                          "P_INTPAGENO", enObjReqIndent.PageNo, 
                                          "P_INTPAGESIZE", enObjReqIndent.PageSize,
                                         
                                         };
           try
           {
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_INV_REQ_INDENT_VIEW", arr);
               lstReqIndent = reader.DataReaderMapToList<ReqIndent>(MappingDirection.Auto);
           }
           catch (SqlException ex)
           {
               throw new Exception(ex.Message.ToString());
           }
           finally
           {
               reader = null;
           }
           return lstReqIndent;
       }
       public string AddDispIndent(DispIndent enObjDispIndent)
       {
           object outParam = null;
           object[] objArr = new object[] { 
                                              "P_CHRACTION", enObjDispIndent.Action,
                                              "P_intDispatchIndentId", enObjDispIndent.DispatchIndentId,
                                              "P_dtmDateOfDispatch",enObjDispIndent.DateOfDispatch,
                                              "P_DISP_INDENT_XML",enObjDispIndent.DISP_INDENT_XML== null? "" :enObjDispIndent.DISP_INDENT_XML.SerializeToXMLString(),
                                              "P_intCreatedBy",enObjDispIndent.CreatedBy,
                                             


                                        };
           try
           {
               SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_INV_DISP_INDENT_AED", out outParam, objArr);
           }
           catch (Exception ex)
           {
               throw new Exception(ex.Message);
           }
           return outParam.ToString();
       }
       public List<DispIndent> ViewDispIndent(DispIndent enObjDispIndent)
       {
           SqlDataReader reader;
           List<DispIndent> lstDispIndent = new List<DispIndent>();

           object[] arr = new object[] { 
                                          
                                          "P_CHRACTION", enObjDispIndent.Action, 
                                          "P_intReqIndentMastId",enObjDispIndent.ReqIndentMastId,
                                          "P_vchReqIndentNo", enObjDispIndent.ReqIndentNo,
                                          "P_INTPAGENO", enObjDispIndent.PageNo, 
                                          "P_INTPAGESIZE", enObjDispIndent.PageSize,
                                         
                                         };
           try
           {
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_INV_DISP_INDENT_VIEW", arr);
               lstDispIndent = reader.DataReaderMapToList<DispIndent>(MappingDirection.Auto);
           }
           catch (SqlException ex)
           {
               throw new Exception(ex.Message.ToString());
           }
           finally
           {
               reader = null;
           }
           return lstDispIndent;
       }
       public string AddRecvIndent(RecvIndent enObjRecvIndent)
       {
           object outParam = null;
           object[] objArr = new object[] { 
                                              "P_CHRACTION", enObjRecvIndent.Action,
                                              "P_intRcvIndentId",enObjRecvIndent.RcvIndentId,
                                              "P_intDispatchIndentId", enObjRecvIndent.DispatchIndentId,
                                              "P_vchInvoiceNo",enObjRecvIndent.InvoiceNo,
                                              "P_intNoOfItemRcv",enObjRecvIndent.NoOfItemRcv,
                                              "P_intNoOfItemDamage",enObjRecvIndent.NoOfItemDamage,
                                              "P_dtmRcvDate",enObjRecvIndent.RcvDate,
                                              "P_vchRemarks",enObjRecvIndent.Remarks,
                                              "P_intCreatedBy",enObjRecvIndent.CreatedBy,
                                             


                                        };
           try
           {
               SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_INV_RECV_INDENT_AED", out outParam, objArr);
           }
           catch (Exception ex)
           {
               throw new Exception(ex.Message);
           }
           return outParam.ToString();
       }
       public List<RecvIndent> ViewRecvIndent(RecvIndent enObjRecvIndent)
       {
           SqlDataReader reader;
           List<RecvIndent> lstRecvIndent = new List<RecvIndent>();

           object[] arr = new object[] { 
                                          
                                          "P_CHRACTION", enObjRecvIndent.Action, 
                                          "P_intReqIndentMastId",enObjRecvIndent.ReqIndentMastId,
                                          "P_vchReqIndentNo", enObjRecvIndent.ReqIndentNo,
                                          "P_INTHOId",enObjRecvIndent.HOId,
                                          "P_INTId",enObjRecvIndent.Id,
                                          "P_INTPAGENO", enObjRecvIndent.PageNo, 
                                          "P_INTPAGESIZE", enObjRecvIndent.PageSize,
                                         
                                         };
           try
           {
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_INV_RECV_INDENT_VIEW", arr);
               lstRecvIndent = reader.DataReaderMapToList<RecvIndent>(MappingDirection.Auto);
           }
           catch (SqlException ex)
           {
               throw new Exception(ex.Message.ToString());
           }
           finally
           {
               reader = null;
           }
           return lstRecvIndent;
       }
       public List<ItemStock> ViewItemStock(ItemStock enObjItemStock)
       {
           SqlDataReader reader;
           List<ItemStock> lstItemStock = new List<ItemStock>();

           object[] arr = new object[] { 
                                          "P_CHRACTION", enObjItemStock.Action, 
                                          "P_intItemId", enObjItemStock.ItemId,
                                          "P_intItemCategoryId",enObjItemStock.ItemCategoryId,
                                          "P_intItemSubCategoryId",enObjItemStock.ItemSubCategoryId,
                                          "P_intLocationId",enObjItemStock.LocationId,
                                          "P_intHotelId",enObjItemStock.HotelId,
                                          "P_intTICID",enObjItemStock.TICId,
                                          "P_intHOID",enObjItemStock.HOId,
                                          "P_intItemStockEntryId",enObjItemStock.ItemStockEntryId,
                                          "P_intCreatedBy",enObjItemStock.CreatedBy,
                                          "P_INTPAGENO", enObjItemStock.PageNo, 
                                          "P_INTPAGESIZE", enObjItemStock.PageSize,
                                         
                                         };
           try
           {
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_INV_ITEM_STROCK_ENTRY_VIEW", arr);
               lstItemStock = reader.DataReaderMapToList<ItemStock>(MappingDirection.Auto);
           }
           catch (SqlException ex)
           {
               throw new Exception(ex.Message.ToString());
           }
           finally
           {
               reader = null;
           }
           return lstItemStock;
       }
       public string AddItemStock(ItemStock enObjItemStock)
       {
           object outParam = null;
           object[] objArr = new object[] { 
                                              "P_CHRACTION", enObjItemStock.Action,
                                              "P_vchItemStockEntryIds",enObjItemStock.ItemStockEntryIds,
                                              "P_intHotelId",enObjItemStock.HotelId,
                                              "P_intTICID",enObjItemStock.TICId,
                                              "P_intHOID",enObjItemStock.HOId,
                                              "P_intCreatedBy",enObjItemStock.CreatedBy,
                                              "P_XML_ITEM_ENTRY",enObjItemStock.STOCK_ENTRY_XML== null? "" :enObjItemStock.STOCK_ENTRY_XML.SerializeToXMLString(),
                                             


                                        };
           try
           {
               SqlHelper.ExecuteNonQuery(connectionString, "USP_JTDC_INV_ITEM_STROCK_ENTRY_AED", out outParam, objArr);
           }
           catch (Exception ex)
           {
               throw new Exception(ex.Message);
           }
           return outParam.ToString();
       }

       public List<ItemStock> UnitWiseStockDetails(ItemStock enObjItemStock)
       {
           SqlDataReader reader;
           List<ItemStock> lstItemStock = new List<ItemStock>();

           object[] arr = new object[] { 
                                          "P_CHRACTION", enObjItemStock.Action, 
                                          "P_intItemId", enObjItemStock.ItemId,
                                          "P_intItemCategoryId",enObjItemStock.ItemCategoryId,
                                          "P_intItemSubCategoryId",enObjItemStock.ItemSubCategoryId,
                                          "P_intLocationId",enObjItemStock.LocationId,
                                          "P_intHotelId",enObjItemStock.HotelId,
                                          "P_intTICID",enObjItemStock.TICId,
                                          "P_intHOID",enObjItemStock.HOId,
                                          "P_intItemStockEntryId",enObjItemStock.ItemStockEntryId,
                                          "P_intCreatedBy",enObjItemStock.CreatedBy,
                                          "P_INTPAGENO", enObjItemStock.PageNo, 
                                          "P_INTPAGESIZE", enObjItemStock.PageSize,
                                         
                                         };
           try
           {
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_INV_REPORT", arr);
               lstItemStock = reader.DataReaderMapToList<ItemStock>(MappingDirection.Auto);
           }
           catch (SqlException ex)
           {
               throw new Exception(ex.Message.ToString());
           }
           finally
           {
               reader = null;
           }
           return lstItemStock;
       }
       public List<InventoryRpt> InventoryReport(InventoryRpt enInvRpt)
       {
           SqlDataReader reader;
           List<InventoryRpt> lstItemStock = new List<InventoryRpt>();

           object[] arr = new object[] { 
                                          "P_CHRACTION", enInvRpt.Action,
                                          "P_intReqIndentMastId",enInvRpt.ReqIndentMastId,
                                          "P_intLocationId",enInvRpt.LocationId,
                                          "P_intHotelId",enInvRpt.HotelId,
                                          "P_intTICID",enInvRpt.TICId,
                                          "P_intHOID",enInvRpt.HOId,
                                          "P_vchFromDate", enInvRpt.FromDate,
                                          "P_vchToDate",enInvRpt.ToDate,
                                          "P_intCreatedBy",enInvRpt.CreatedBy,
                                          "P_INTPAGENO", enInvRpt.PageNo, 
                                          "P_INTPAGESIZE", enInvRpt.PageSize
                                         
                                         };
           try
           {
               reader = (SqlDataReader)SqlHelper.ExecuteReader(connectionString, "USP_JTDC_INV_REPORT", arr);
               lstItemStock = reader.DataReaderMapToList<InventoryRpt>(MappingDirection.Auto);
           }
           catch (SqlException ex)
           {
               throw new Exception(ex.Message.ToString());
           }
           finally
           {
               reader = null;
           }
           return lstItemStock;
       }
    }
    
}
