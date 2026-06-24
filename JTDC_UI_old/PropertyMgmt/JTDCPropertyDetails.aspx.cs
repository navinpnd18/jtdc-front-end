using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

public partial class PropertyMgmt_JTDCPropertyDetails : System.Web.UI.Page
{
    ManageProperty objProperty = new ManageProperty();
    List<ManageProperty> lstProperty = new List<ManageProperty>();
    protected void Page_Init(object sender, EventArgs e)
    {

        Page.ViewStateUserKey = Session.SessionID;

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["PId"]))
            {
                GetData();
            }

        }
    }

    #region
    protected void GetData()
    {
        objProperty = new ManageProperty();
        lstProperty = new List<ManageProperty>();
        try
        {
            objProperty.Action = "V";
            objProperty.PropertyID = Convert.ToInt32(Request.QueryString["PId"].ToString());
            objProperty.PageSize = 10;
            objProperty.PageNo = 1;
            using (PropertyManageBLClient proxy = new PropertyManageBLClient())
            {
                lstProperty = proxy.ViewPropertyManage(objProperty);
            }
            if (lstProperty.Count > 0)
            {
                foreach (var item in lstProperty)
                {
                    lblState.Text = item.State;
                    lblDistrict.Text = item.District;
                    lblLocation.Text = item.LocationName;
                    lblLatitude.Text = item.Latitude;
                    lblLongitude.Text = item.Longitude;
                    lblPin.Text = item.PIN;
                    ltrDetails.Text = item.PropertyDetails;
                }
            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objProperty = null;
            lstProperty = null;
        }
    }
    #endregion
}