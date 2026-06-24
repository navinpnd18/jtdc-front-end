using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JTDC_Entity.ManageUser
{
    public class SMSEmail : ManageUserE
    {
        public int DesigId { get; set; }
        public string DesigIds { get; set; }
        public string DesigName { get; set; }

        public string FullName { get; set; }
        
        public int UserId { get; set; }
        public string MobTel { get; set; }
        public string Email { get; set; }

        public string ApprovalSts { get; set; }
        public string password { get; set; }
    }
    
}
