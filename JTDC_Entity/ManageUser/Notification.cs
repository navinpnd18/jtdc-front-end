using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.ManageUser
{
    public class Notification : CommonProp
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string DetailsIds { get; set; }
        public int UploadDocId { get; set; }
        public int DocType { get; set; }
        public string ActualUpldFileName { get; set; }
        public string UploadFileName { get; set; }
        public DateTime IssueDate { get; set; }
        public string LetterNo { get; set; }
        public string Issue { get; set; }
        public List<GenerateNotficXMLDetails> GnrtNotficXMLDtls { get; set; }
    }
    public class GenerateNotficXMLDetails
    {
        public int DetailsId { get; set; }
    }
}
