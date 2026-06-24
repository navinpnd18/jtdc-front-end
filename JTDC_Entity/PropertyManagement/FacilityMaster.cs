using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class FacilityMaster
    {
        public string Action { get; set; }
        public int FacilityID { get; set; }
        public string FacilityIDs { get; set; }
        public int FacilityDetailID { get; set; }
        public string HotelName { get; set; }
        public int HotelID { get; set; }
        public string FacilityTitle { get; set; }
        public string FacilityDescription { get; set; }
        public string XML { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int Status { get; set; }
    }
    public class DhabaFoodItemTag
    {
        public string Action { get; set; }
        public int FoodID { get; set; }
        public int FoodTagID { get; set; }
        public string DhabaName { get; set; }
        public int DhabaID { get; set; }
        public int FoodItemCategoryId { get; set; }
        public string FoodItemCategory { get; set; }
        public string FoodName{ get; set; }
        public string XML { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int TotalCount { get; set; }
        public int Status { get; set; }
    }
}
