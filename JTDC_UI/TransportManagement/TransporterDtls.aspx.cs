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


    public partial class TransporterDtls : System.Web.UI.Page
    {
        TransporterRegd objTransporterRegd = new TransporterRegd();
        List<TransporterRegd> ObjList = new List<TransporterRegd>();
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
                  GetData();
                }

            }
        }
        #endregion
        #region Member Function
        public void GetData()
        {
           
            objTransporterRegd.Action = "SS";
            objTransporterRegd.TransporterId = Convert.ToInt32(Request.QueryString["SId"].ToString());
            objTransporterRegd.PageNo = 0;
            objTransporterRegd.PageSize = 0;
            List<TransporterRegd> list = new List<TransporterRegd>();
            using (TransportManagementClient proxy = new TransportManagementClient())
            {
                list = proxy.GetAllTransporter(objTransporterRegd);
            }

            foreach (var item in list)
            {
                lblTransporter.Text = item.TransporterName;
                lblAddress.Text = item.Address;
                lblContactPerson.Text = item.ContactPerson;
                lblMob.Text = item.Mobile;
                lblPhone.Text = (item.STDPhone) + "-" + (item.Phone);
                lblFax.Text = (item.STDF) + "-" + (item.Fax);
                lblCity.Text = item.CityNm;
                lblState.Text = item.StateNm;
                lblPin.Text = item.Pin.ToString();
                if (item.OperationStatus == 1)
                {
                    lblOperationStatus.Text = "Yes";
                }
                else
                {
                    lblOperationStatus.Text = "No";
                }
                lblAccountNo.Text = item.AccountNo;
                lblBankNm.Text = item.BankName;
                lblBranchNm.Text = item.BranchNm;
                lblIFSC.Text = item.IFSC;
                lblRegistationNo.Text = item.RegdNo;
               
            }
        }
        #endregion
    }
