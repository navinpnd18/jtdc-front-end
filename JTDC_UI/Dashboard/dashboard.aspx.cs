#region Page Info
//**********************************************************************************************
// File Name             : dashboard.aspx.cs
// Description           : This page is for view various DashBoard related report
// Created by            :  Gayatri Prasad Das
// Created on            :  11-May-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Web.Security;
using PropertyManagement;
using Transport;
using TravelAgent;
using ManageUserSVC;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using System.Runtime.Serialization;
using System.ComponentModel;
using CommonService;
public partial class dashboard : System.Web.UI.Page
{
    #region "Variable Declaration"
    List<ManageProperty> objLst = new List<ManageProperty>();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
            return;
        FillHotel();
        FillYearForOcupancy();
        FillTrnsPortDdlYr();
        FillAgntDdlYr();
        FillTransporter();
        FillAgent();
        ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
        ddlTransPortMon.SelectedValue = DateTime.Now.Month.ToString();
        ddlAgntMon.SelectedValue = DateTime.Now.Month.ToString();
    }
    #region "Fill Hotel"
    protected void FillHotel()
    {
        try
        {
            CommonHelper.PopulateList("FU", ddlHotel, null);
            CommonHelper.PopulateList("FU", ddlHtl, null);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Web method for getting Hotel wise Monthly Occupancy"
    [System.Web.Services.WebMethod]
    public static string GetHotelWiseOcupncy(int intPropertyId, int intYear)
    {
        string str = string.Empty;
        ManageProperty objPrpty = new ManageProperty();
        List<ManageProperty> managePropertyList = new List<ManageProperty>();
        DataTable dataTable = new DataTable();
        try
        {
            objPrpty.Action = "HO";
            objPrpty.PropertyID = intPropertyId;
            objPrpty.DefaultID = intYear;
            using (PropertyManageBLClient propertyManageBlClient = new PropertyManageBLClient())
                managePropertyList = propertyManageBlClient.GetHotlOcupncyData(objPrpty);
            str = managePropertyList.Count <= 0 ? "" : GetJson(ConvertToDataTable<ManageProperty>((IList<ManageProperty>)managePropertyList));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
        }
        return str;
    }
    #endregion
    #region "GetJson Function"
    public static string GetJson(DataTable dt)
    {
        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row = null;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName.Trim(), dr[col]);
            }
            rows.Add(row);
        }
        return serializer.Serialize(rows);
    }
    #endregion
    #region "Function ConvertToDataTable"
    public static DataTable ConvertToDataTable<T>(IList<T> data)
    {
        PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
        DataTable table = new DataTable();
        foreach (PropertyDescriptor prop in properties)
            table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
        foreach (T item in data)
        {
            DataRow row = table.NewRow();
            foreach (PropertyDescriptor prop in properties)
                row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
            table.Rows.Add(row);
        }
        if (table.Columns.Contains("ExtensionData"))
        {
            table.Columns.Remove("ExtensionData");
        }
        return table;
    }
    #endregion
    #region "Fill Year DropDown For Hotel Occupancy Report"
    protected void FillYearForOcupancy()
    {
        try
        {
            CommonHelper.PopulateList("FY", ddlYear);
            CommonHelper.PopulateList("FY", ddlHtlOcpncyYr);
            ddlYear.Items.RemoveAt(0);
            ddlYear.SelectedValue = DateTime.Now.Year.ToString();
            ddlHtlOcpncyYr.Items.RemoveAt(0);
            ddlHtlOcpncyYr.SelectedValue = DateTime.Now.Year.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Web method for getting Month wise Hotel Occupancy"
    [System.Web.Services.WebMethod]
    public static string GetMonWiseHotelOcupncy(int intYear, int intMonth, int intHotel)
    {
        string str = string.Empty;
        ManageProperty objPrpty = new ManageProperty();
        List<ManageProperty> managePropertyList = new List<ManageProperty>();
        DataTable dataTable = new DataTable();
        try
        {
            objPrpty.Action = "MHO";
            objPrpty.PropertyID = intYear;
            objPrpty.DefaultID = intMonth;
            objPrpty.PropertyDetailID = intHotel;
            using (PropertyManageBLClient propertyManageBlClient = new PropertyManageBLClient())
                managePropertyList = propertyManageBlClient.GetHotlOcupncyData(objPrpty);
            str = managePropertyList.Count <= 0 ? "" : GetJson(ConvertToDataTable<ManageProperty>((IList<ManageProperty>)managePropertyList));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
        }
        return str;
    }
    #endregion
    #region "Web method for getting Month wise Hotel Occupancy"
    [System.Web.Services.WebMethod]
    public static string GetTrnsPortWiseVchleBooking(int intYear, int intMonth, int intTrnsport)
    {
        string str = string.Empty;
        TransporterRegd objTrnsport = new TransporterRegd();
        List<TransporterRegd> transporterRegdList = new List<TransporterRegd>();
        DataTable dataTable = new DataTable();
        try
        {
            objTrnsport.Action = "TWV";
            objTrnsport.User = intYear;
            objTrnsport.EntityId = intMonth;
            objTrnsport.TransporterId = intTrnsport;
            using (TransportManagementClient managementClient = new TransportManagementClient())
                transporterRegdList = managementClient.GetTrsportWiseVchleBooking(objTrnsport);
            str = transporterRegdList.Count <= 0 ? "" : GetJson(ConvertToDataTable<TransporterRegd>((IList<TransporterRegd>)transporterRegdList));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
        }
        return str;
    }
    #endregion
    #region "Fill Year DropDown For Transport Wise Vehicle Booking Report"
    protected void FillTrnsPortDdlYr()
    {
        try
        {
            CommonHelper.PopulateList("TY", ddlTransPortYr);
            ddlTransPortYr.Items.RemoveAt(0);
            ddlTransPortYr.SelectedValue = DateTime.Now.Year.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Fill Year DropDown For Top 10 Agent Report"
    protected void FillAgntDdlYr()
    {
        try
        {
            CommonHelper.PopulateList("AY", ddlAgntYr);
            ddlAgntYr.Items.RemoveAt(0);
            ddlAgntYr.SelectedValue = DateTime.Now.Year.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    #endregion
    #region "Web method for getting Top Agent Data"
    [System.Web.Services.WebMethod]
    public static string GetTopAgntData(int intYear, int intMonth, int intAgnt)
    {
        string str = string.Empty;
        ManageTravelAgent objTrvlAgnt = new ManageTravelAgent();
        List<ManageTravelAgent> manageTravelAgentList = new List<ManageTravelAgent>();
        DataTable dataTable = new DataTable();
        try
        {
            objTrvlAgnt.Action = "AWR";
            objTrvlAgnt.StateID = intYear;
            objTrvlAgnt.DistrictID = intMonth;
            objTrvlAgnt.AgentID = intAgnt;
            using (TravelAgentBLClient travelAgentBlClient = new TravelAgentBLClient())
                manageTravelAgentList = travelAgentBlClient.GetTopAgntData(objTrvlAgnt);
            str = manageTravelAgentList.Count <= 0 ? "" : GetJson(ConvertToDataTable<ManageTravelAgent>((IList<ManageTravelAgent>)manageTravelAgentList));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
        }
        return str;
    }
    #endregion

    #region "Web method for getting Notification Details"


    [System.Web.Services.WebMethod]
    public static string FillNotification()
    {

        string str = string.Empty;
        Notification objNotfic = new Notification();
        List<Notification> notificationList = new List<Notification>();
        DataTable dataTable = new DataTable();
        try
        {
            objNotfic.Action = "NF";
            using (ManageUserBalClient manageUserBalClient = new ManageUserBalClient())
                notificationList = manageUserBalClient.GetDashBoardNotific(objNotfic);
            str = notificationList.Count <= 0 ? "" : GetJson(ConvertToDataTable<Notification>((IList<Notification>)notificationList));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
        }
        return str;
    }
    #endregion
    #region "Web method for getting Employee Directory Details"
    [System.Web.Services.WebMethod]
    public static string FillEmplyData(string strSrchTxt)
    {
        string str = string.Empty;
        Notification objNotfic = new Notification();
        List<Notification> notificationList = new List<Notification>();
        DataTable dataTable = new DataTable();
        try
        {
            objNotfic.Action = "ED";
            objNotfic.CategoryName = strSrchTxt;
            using (ManageUserBalClient manageUserBalClient = new ManageUserBalClient())
                notificationList = manageUserBalClient.GetDashBoardNotific(objNotfic);
            str = notificationList.Count <= 0 ? "" : GetJson(ConvertToDataTable<Notification>((IList<Notification>)notificationList));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
        }
        return str;
    }
    #endregion
    #region "Fill Transport DropDownList"
    protected void FillTransporter()
    {
        FillList objFillLst = new FillList();
        try
        {
            objFillLst.FrstConditionId = 4;
            CommonHelper.PopulateList("CA", ddlTrnsPort, objFillLst);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objFillLst = null;
        }
    }
    #endregion
    #region "Fill Agent"
    protected void FillAgent()
    {
        FillList objFillLst = new FillList();
        try
        {
            objFillLst.FrstConditionId = 2;
            CommonHelper.PopulateList("CA", ddlAgnt, objFillLst);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        finally
        {
            objFillLst = null;
        }
    }
    #endregion

}
