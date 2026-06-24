using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity
{
    public class CurTender:Tender
    {

        public int NoofVenderRequested { get; set; }
        public int NoofVenderRejected { get; set; }
        public int NoofVenderReceived { get; set; }
        public int NoofVenderSubmitted { get; set; }
        public int NoofVenderWithdraw { get; set; }
        public int BidderId { get; set; }
        public int EMDAuth { get; set; }
        public int BOQAuth { get; set; }
        public int Disqualify { get; set; }
    }
}
