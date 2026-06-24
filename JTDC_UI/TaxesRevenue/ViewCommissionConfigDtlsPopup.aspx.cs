#region Page Info
//**********************************************************************************************
// File Name             : ViewCommissionConfigDtlsPopup.aspx.cs
// Description           : To view Commission Config History Details of a paticular Entity for a particular Service Type

// Created by            : Gaytri Prasad Das
// Created on            : 28-Mar-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       : USP_JTDC_TR_MANAGE_COMMISSION
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using TaxRevenue;


    public partial class ViewCommissionConfigDtlsPopup : System.Web.UI.Page
    {
        #region "Page Load Event"
        protected void Page_Load(object sender, EventArgs e)
        {
            FillData();
        }
        #endregion
        #region "Fill Payemnt Schedule GridView"
        private void FillData()
        {
            List<ConfigCommission> objLst = new List<ConfigCommission>();
            ConfigCommission objConfigComs = new ConfigCommission();
            try
            {
                objConfigComs.Action = "DV";
                objConfigComs.CommissionConfigId = Convert.ToInt32(Request.QueryString["ConFgDtlId"].ToString());
                using (TaxRevenueClient proxy = new TaxRevenueClient())
                {
                    objLst = proxy.ViewConfigCommission(objConfigComs);
                }
                if (objLst.Count != 0)
                {

                    lblheading.Text = "Commission Config Details of Authorty Type " + objLst[0].CommissionEntityName + " for the Service "+ objLst[0].BookingServiceTypeName;
                    grdConfigDtls.DataSource = objLst;
                    grdConfigDtls.DataBind();
                }
                else
                {
                    lblheading.Text = "";
                    grdConfigDtls.DataSource = null;
                    grdConfigDtls.DataBind();

                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objConfigComs = null;
                objLst = null;
            }

        }
        #endregion
    }
