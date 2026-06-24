using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class UploadPackage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtValfm.Attributes.Add("readonly", "readonly");
            txtValUpto.Attributes.Add("readonly", "readonly");
            //if (!IsPostBack == true)
            //{
              
            //}

        }
    }
