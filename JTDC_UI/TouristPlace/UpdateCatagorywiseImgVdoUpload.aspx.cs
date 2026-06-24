using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace JTDC_UI.TouristPlace
{
    public partial class UpdateCatagorywiseImgVdoUpload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)

            {
                divCat.Visible = true;
                divDes.Visible = false;
            }
        }

        protected void RadioButtonList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioButtonList2.SelectedValue == "Cat")
            {
                divCat.Visible = true;
                divDes.Visible = false;
            }
            else if (RadioButtonList2.SelectedValue == "Des")
            {
                divCat.Visible = false;
                divDes.Visible = true;
            }
            else
            {
                divCat.Visible = true;
                divDes.Visible = false;
            }
        }




    }
}