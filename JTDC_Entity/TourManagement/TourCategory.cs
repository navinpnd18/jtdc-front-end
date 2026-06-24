using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.TourManagement
{
    public class TourCategory : CommonProp
    {
        public int CategoryId { get; set; }
        public string CategoryNameE { get; set; }
        public string CategoryNameH { get; set; }
        public string SnipetE { get; set; }
        public string SnipetH { get; set; }
        public int intSquence { get; set; }
    }
}
