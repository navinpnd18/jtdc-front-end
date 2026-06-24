#region Page Info
//**********************************************************************************************
// File Name             : HotelProfileDetails.aspx.cs
// Description           : This page is for view hotel profile details
// Created by            :  Kunja Bihari Sahoo
// Created on            :  23/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_UPDATEPROFILE_VIEW
// **********************************************************************************************'*****************
#endregion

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


    public partial class HotelProfileDetails : System.Web.UI.Page
    {
        ManageProperty objProperty = new ManageProperty();
        List<ManageProperty> lstProperty = new List<ManageProperty>();

        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["PId"]))
                {
                    GetDetails();
                }                
            }
        }
        #endregion

        #region Member Function
        protected void GetDetails()
        {
            objProperty = new ManageProperty();
            lstProperty = new List<ManageProperty>();
            try
            {
                objProperty.Action = "E";
                objProperty.UpdateProfileID = Convert.ToInt32(Request.QueryString["PId"]);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    lstProperty = proxy.GetUpdateHotelProfile(objProperty);
                }

                if (lstProperty.Count > 0)
                {
                    foreach( var item in lstProperty)
                    {
                        lblUnitName.Text = item.UnitName;
                        lblPropertyType.Text = item.PropertyTypeName;
                        lblContactPerson.Text = item.ContactPerson;
                        lblMobileNo.Text = item.MobileNo;
                        //lblLandlineSTD.Text = item.LandlineSTDCode;
                        lblLandlineNo.Text = item.LandlineSTDCode+"-"+item.LandLineNo;
                        //lblFaxSTD.Text = item.FAXSTDCode;
                        lblFaxNo.Text = item.FAXSTDCode+"-"+item.FAXNo;
                        lblEmailID.Text = item.EmailID;
                        lblAddress.Text = item.Address;
                        lblState.Text = item.State;
                        lblDistrict.Text = item.District;
                        lblLocation.Text = item.LocationName;
                        lblPIN.Text = item.PIN;
                        lblSnippet.Text = item.Snippet;
                        lblLatitudeLongitude.Text = item.Latitude+"/"+item.Longitude;
                        //lblLongitude.Text = item.Longitude;
                        lblCheckedInTime.Text = item.CheckedInTime;
                        lblCheckedOutTime.Text = item.CheckedOutTime;
                        lblPropertyDetails.Text = item.PropertyDetails;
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
