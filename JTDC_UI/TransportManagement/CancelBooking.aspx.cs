using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace JTDC_UI.TransportManagement
{
    public partial class CancelBooking : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            div1.Visible = false;
        }

        protected void Submit_Click(object sender, EventArgs e)
        {
            div1.Visible = true;
        }
    }
}