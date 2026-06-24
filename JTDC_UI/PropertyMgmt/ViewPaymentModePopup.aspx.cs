#region Page Info
//**********************************************************************************************
// File Name             : ViewPaymentModePopup.aspx.cs
// Description           : To view Payment Schedule Details of a particular Agreement

// Created by            : Gaytri Prasad Das
// Created on            : 04-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       : USP_JTDC_PRO_LEASE_MANAGE_PAYMENTCONFIG
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonService;
using PropertyManagement;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



    public partial class ViewPaymentModePopup : System.Web.UI.Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        #region "Page Load Event"
        protected void Page_Load(object sender, EventArgs e)
        {
            FillGridView();

        }
        #endregion
        #region "Fill Payemnt Schedule GridView"
        private void FillGridView()
        {
            LeasePaymentConfig objLeasPymntPrpty = new LeasePaymentConfig();
            List<ClsLeasePropertyDtls> objLst = new List<ClsLeasePropertyDtls>();
            try
            {
                objLeasPymntPrpty.Action = "PV";
                objLeasPymntPrpty.PaymentConfigId = Convert.ToInt32(Request.QueryString["ConFgDtlId"].ToString());
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewPaymentConfigDtls(objLeasPymntPrpty);
                }
                if (objLst.Count != 0)
                {

                    lblHotel.Text = objLst[0].ConfigDtls[0].LeasePropertyName;
                    lblLessee.Text = objLst[0].ConfigDtls[0].LesseeName;
                    lblAgrmntPrd.Text = objLst[0].ConfigDtls[0].AgreementPeriod;
                    lblAnulLcnsFee.Text = objLst[0].ConfigDtls[0].AnnualLicenseFee.ToString();
                    lblPymntFrqncy.Text = objLst[0].ConfigDtls[0].PaymentFrequency;
                    if (objLst[0].ConfigDtls[0].LatePaymentInterestType == 1)
                    {
                        lblLatePymntIntrstTyp.Text = "Monthly";
                    }
                    else
                    {
                        lblLatePymntIntrstTyp.Text = "Yearly";
                    }
                    lblLatePymntIntrst.Text = objLst[0].ConfigDtls[0].LatePaymentInterestPrcnt.ToString();
                    //lblSrvcTax.Text = objLst[0].ConfigDtls[0].ServiceTax.ToString();
                    lblAnualIncrmnt.Text = objLst[0].ConfigDtls[0].AnnualIncrement.ToString();
                    if (objLst[0].ConfigDtls[0].AutoAlertType == 1)
                    {
                        lblAutoAlrt.Text = "Yes";
                        //DaysAlrtMsg.Visible = true;
                        //MsgColon.Visible = true;
                        //tdDaysAlrt.Visible = true;
                        //lblDaysAlrt.Visible = true;
                        //divDaysAlrt.Visible = true;
                        trAlert.Visible = true;
                        lblAlrtBfrDys.Text = objLst[0].ConfigDtls[0].AlertBeforeDays.ToString();
                    }
                    else
                    {
                        lblAutoAlrt.Text = "No";
                        //DaysAlrtMsg.Visible = false;
                        //MsgColon.Visible = false;
                        //tdDaysAlrt.Visible = false;
                        //lblDaysAlrt.Visible = false;
                        //divDaysAlrt.Visible = false;
                        //lblAlrtBfrDys.Text = "";
                        trAlert.Visible = false;
                    }
                    lblheading.Text = "Payment Schedule details From " + objLst[0].ConfigDtls[0].AgreementPeriod+" (As on Agreement Start Date)";
                    grdPaymentScdulDtls.DataSource = objLst[0].PaymentScheduleDtls;
                    grdPaymentScdulDtls.DataBind();
                }
                else
                {
                    grdPaymentScdulDtls.DataSource = null;
                    grdPaymentScdulDtls.DataBind();

                }
                
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLeasPymntPrpty = null;
                objLst = null;
            }

        }
        #endregion
    }
