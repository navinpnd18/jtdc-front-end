using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.TourManagement
{
    public class TourManagementE : TourCategory
    {
        //Tour Place 
        public int TourPlaceID { get; set; }
      
        public string TourPlace { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public string season { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
       


        //Getting Here and Around

        public int GettingHereAround { get; set; }
        public string Description { get; set; }

       
    }
}
