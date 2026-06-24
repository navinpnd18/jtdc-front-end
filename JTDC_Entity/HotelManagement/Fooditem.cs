using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class FoodItemE:CommonProp
    {
        public int FoodItemCategoryId { get; set; }
        public string FoodItemCategory { get; set; }
        public int FoodItemCatId { get; set; }
        public string FoodItemCatIds { get; set; }
        public string FoodItem { get; set; }


        public int FoodItemRateId { get; set; }
        public string FoodItemRateIds { get; set; }
        public decimal FoodItemRate { get; set; }
        public string HotelName { get; set; }
        public int HotelId { get; set; }
        public int ColorId { get; set; }
        public string ColorName { get; set; }
        public List<FoodItemE> xmldata { get; set; }
        public int Status { get; set; }

    }
}
