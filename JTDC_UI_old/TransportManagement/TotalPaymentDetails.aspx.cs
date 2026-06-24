using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transport;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;


public partial class TotalPaymentDetails : System.Web.UI.Page
    {
        ManageVehicle objMangeVehicle = new ManageVehicle();
        List<ManageVehicle> ObjCat = new List<ManageVehicle>();
        string message = string.Empty;
        string message2 = string.Empty;
        string strRetval = string.Empty;
        decimal totalAmount = 0;
        decimal Amount = 0;
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["SId"]))
                {
                    lblActualAmt.Text = Request.QueryString["SId"];
                }
                if (!string.IsNullOrEmpty(Request.QueryString["EHrt"]))
                {
                    lblExtraHrtaken.Text = Request.QueryString["EHrt"];
                }
                if (!string.IsNullOrEmpty(Request.QueryString["EHrA"]))
                {
                    lblExtraHrAmt.Text = Request.QueryString["EHrA"];
                }
                if (!string.IsNullOrEmpty(Request.QueryString["EKT"]))
                {
                    lblExtraKMtaken.Text = Request.QueryString["EKT"];
                }
                if (!string.IsNullOrEmpty(Request.QueryString["EKA"]))
                {
                    lblExtraKMAmt.Text = Request.QueryString["EKA"];
                }
                if (!string.IsNullOrEmpty(Request.QueryString["TtlA"]))
                {
                    lblTotalAmt.Text = Request.QueryString["TtlA"];
                }
            }
        }
        #endregion
        #region Member Function
        
        #endregion
        
    }
