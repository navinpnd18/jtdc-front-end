using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class LocalSite : CommonProp
    {
        public int LocalSitePackageId { get; set; }
        public string PackageName { get; set; }
        public string PackageList { get; set; }
        public decimal Price { get; set; }
        public int Monday { get; set; }
        public int Tuesday { get; set; }
        public int Wednesday { get; set; }
        public int Thursday { get; set; }
        public int Friday { get; set; }
        public int Saturday { get; set; }
        public int Sunday { get; set; }
        public DateTime Depart { get; set; }
        public string Dptime { get; set; }
        public DateTime Arrival { get; set; }
        public string Artime { get; set; }
        public DateTime Validfrom { get; set; }
        public DateTime Validto { get; set; }
        public string Description { get; set; }
        public string Iteration { get; set; }
        public string vchSnippet { get; set; }
    }
}
