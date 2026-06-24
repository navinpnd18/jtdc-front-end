

#region Page Info
//**********************************************************************************************
// File Name             : HotelDetails.aspx
// Description           : This page display details of Hotel Affiliation
// Created by            :  Subhashree Chinaray
// Created on            :  27/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_VIEW_HOTEL_AFFILIATION_DETAILS
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HotelAffiliationSVC;
using System.Configuration;


    public partial class HotelDetails : System.Web.UI.Page
    {
        HotelAffiliationE objAff = new HotelAffiliationE();
        List<HotelAffiliationE> list = new List<HotelAffiliationE>();
        int pageIndex = 1;
        int pageSize = 10;
        public string Downloadurl = string.Empty;
        protected void Page_Init(object sender, EventArgs e)
        {

            Page.ViewStateUserKey = Session.SessionID;

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Request.QueryString["intpropertyid"]))
                {

                    GetData();
                    FillFacilityGridView(pageIndex, pageSize);
                    FillRoomGridView(pageIndex, pageSize);
                    FillDocument();

                }
            }

        }
        protected void FillDocument()
        {
            objAff.Action = "D";
            objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);




            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetHotelAffiliation(objAff);
            }
            grdDocu.DataSource = list;
            grdDocu.DataBind();



        }
      
        protected void FillFacilityGridView(int pageIndex, int pageSize)
        {
            objAff.Action = "F";
            objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);



            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetHotelAffiliation(objAff);
            }
            grdFacility.DataSource = list;
            grdFacility.DataBind();

           

        }


        protected void FillRoomGridView(int pageIndex, int PageSize)
        {
            objAff.Action = "R";
            objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

            using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
            {
                list = proxy.GetHotelAffiliation(objAff);
            }
            grdRoom.DataSource = list;
            grdRoom.DataBind();



        }


        protected void GetData()
        {

            try
            {
                objAff.Action = "HAD";
                objAff.PropertyID = Convert.ToInt32(Request.QueryString["intpropertyid"]);

                using (HotelAffiliationBalClient proxy = new HotelAffiliationBalClient())
                {
                    list = proxy.GetHotelAffiliation(objAff);
                }


                if (list.Count > 0)
                {

                    foreach (var item in list)
                    {


                        lblAppNo.Text = item.vchapplicationno;
                        lblHotelNm.Text = item.UnitName;
                        lblAdress.Text = item.Address;
                        lblContactPerson.Text = item.ContactPerson;
                        lblMbl.Text = item.MobileNo;

                        lblBnkNm.Text = item.BankName;
                        lblBrnchNm.Text = item.vchBranchName;
                        lblIFSCCode.Text = item.vchIFSCCode;
                        lblAccntNo.Text = item.vchAcccountNo;
                        lblHolderNm.Text = item.vchAccountHolderName;
                        lblcheckInTm.Text = item.CheckedInTime;
                        lblCheckoutTm.Text = item.CheckedOutTime;
                        lblRegdNo.Text = item.RegistrationNo;
                        lblSerTxNo.Text = item.ServiceTAXNo;
                        lblPanCardNo.Text = item.PANNo;
                        lblLLCNo.Text = item.LabourLicenseNo;
                        lblLLCNo.Text = item.LabourLicenseNo;
                        lblLTaxNo.Text = item.vchLuxuryTaxNo;
                        lblEPFNo.Text = item.vchEPFNo;
                        lblESICNo.Text = item.vchESICNo;
                        lblOther.Text = item.vchOther;
                        if (item.intApprovalSts == 0)
                        {
                            lblApprSts.Text = "Approved";

                        }
                        else if (item.intApprovalSts == 10)
                        {
                            lblApprSts.Text = "Rejected";
                        }
                        else
                        {
                            lblApprSts.Text = "Pending";
                        }

                        if (item.intPaymentSts == 1)
                        {
                            lblPaysts.Text = "Paid";

                        }
                        else if (item.intPaymentSts == 0)
                        {
                            lblPaysts.Text = "Pending";
                        }
                        lblApprDt.Text = item.dtmapproveddt;
                        lblContractFrm.Text = item.dtmcontractstarteddt;
                        lblContractTo.Text = item.dtmcontractendeddt;
                        if (item.intBlockSts == 0)
                        {
                            lblBlkSts.Text = "Unblocked";

                        }
                        else if (item.intBlockSts == 1)
                        {
                            lblBlkSts.Text = "Blocked";
                        }
                        lblEfftvdt.Text = item.vchEffectiveDt;
                    }
                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in page');", true);
            }
        }

        protected void grdTag_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
                HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnStatus");
                CheckBox chkSelectSingle = (CheckBox)e.Row.FindControl("chkSelectSingle");
                if (hdnStatus.Value == "1")
                {
                    chkSelectSingle.Checked = true;
                }
                else
                {
                    chkSelectSingle.Checked = false;
                }
            }
        }



        protected List<Facility> GetXMLData()
        {
            List<Facility> lstFaclty = new List<Facility>();
            Facility objXML = new Facility();
            for (int i = 0; i <= grdFacility.Rows.Count - 1; i++)
            {
                CheckBox chkItem = (CheckBox)grdFacility.Rows[i].FindControl("chkSelectSingle");
                HiddenField hdnFacilityID = (HiddenField)grdFacility.Rows[i].FindControl("hdnFacilityID");
                HiddenField hdnTagID = (HiddenField)grdFacility.Rows[i].FindControl("hdnTagID");
                if (chkItem.Checked == true)
                {
                    objXML = new Facility();
                    objXML.FacilityDetailID = Convert.ToInt32(hdnTagID.Value);
                    objXML.intFacilityID = Convert.ToInt32(hdnFacilityID.Value);
                    lstFaclty.Add(objXML);
                }
            }
            return lstFaclty;
        }

       

        protected void grdFacility_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }

        protected void grdRoom_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                e.Row.Cells[0].Text = (((pageIndex - 1) * pageSize) + 1 + e.Row.RowIndex).ToString();
            }
        }


        protected void grdDocu_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //System.Web.UI.HtmlControls.HtmlGenericControl divDoc = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("divDoc");
                //System.Web.UI.HtmlControls.HtmlAnchor anchView = (System.Web.UI.HtmlControls.HtmlAnchor)e.Row.FindControl("anchView");
                //HiddenField hdnFilePath = (HiddenField)e.Row.FindControl("hdnFilePath");
                //if (hdnFilePath.Value != "")
                //{
                //    divDoc.Visible = true;
                //    //anchView.InnerHtml = hdnFilePath.Value;
                //    anchView.InnerHtml = "Download Link";

                //    // anchView.HRef = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath + "/Files/TourPackage/" + hdnFilePath.Value;
                //    anchView.HRef = ConfigurationManager.AppSettings["imgHotelAffiliation"].ToString() + hdnFilePath.Value;
                //}
                //else
                //{
                //    divDoc.Visible = false;
                //}
            }
        }
        protected void Download_Click(object sender, EventArgs e)
        {
            string GUIDSTR = Guid.NewGuid().ToString();
            Session["GUIDSTR"] = GUIDSTR;
            LinkButton DownloadLnk = (LinkButton)((sender as LinkButton).NamingContainer as GridViewRow).FindControl("DownloadLnk");
            Downloadurl = "../Download.ashx?fid=" + DownloadLnk.CommandName + "&fnm=PropertyManagement&GUIDSTR=" + GUIDSTR;
            //anchView.HRef = "../RTI/Download.ashx?fid=" + FId;
            Response.Redirect(Downloadurl);

        }   
    }
