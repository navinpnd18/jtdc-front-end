using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace JTDC_UI.TransportManagement
{
    public partial class addVcleRtCnfigOutStsn : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            divCer.Visible = false;
        }
        protected void radioCPS_CheckedChanged(object sender, EventArgs e)
        {
            if (RadioButton1.Checked == true)
            { divCer.Visible = false; }
            else { divCer.Visible = true; }
        }
    }
}