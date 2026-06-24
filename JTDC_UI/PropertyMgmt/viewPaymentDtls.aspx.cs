#region Page Info
//**********************************************************************************************
// File Name             : viewPaymentDtls.aspx.cs
// Description           : View Payment details of Lease Property
// Created by            : Gaytri Prasad Das
// Created on            :  01-Feb-2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//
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


    public partial class viewPaymentDtls : System.Web.UI.Page
    {
        #region "Declaration"
        decimal dcmTotPymntAmt;
        #endregion
        #region "Page Load event"
        protected void Page_Load(object sender, EventArgs e)
		{
            this.Form.DefaultFocus = this.ddlHotel.ClientID.ToString();
            this.Form.DefaultButton = this.btnShow.UniqueID.ToString();
            if (!Page.IsPostBack)
            {
                FillDropDown();
                lblShowText.Text = "Please Select a Hotel and License Holder to view Payment History";
                divViewPymntHist.Visible = false;
                lblheading.Text = "";
                FillGridview();
            }
		}
        #endregion
        #region "Fill DropDown List"
        protected void FillDropDown()
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = 2;
                CommonHelper.PopulateList("P", ddlHotel, objFillLst);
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
        #region "Show button click event"
        protected void btnShow_Click(object sender, EventArgs e)
        {
            lblShowText.Visible = false;
            divViewPymntHist.Visible = true;
            lblheading.Text = "Payment details of the License Holder <strong>" + ddlLessee.SelectedItem.Text + "</strong> for the property <strong>" + ddlHotel.SelectedItem.Text + "</strong> ";
            FillGridview();
        }
        #endregion
        #region "FillGridView"
        protected void FillGridview()
        {
            LeaseProperty objLeasPrpty = new LeaseProperty();
            List<LeaseProperty> objLst = new List<LeaseProperty>();
            try
            {
                objLeasPrpty.Action = "PH";
                objLeasPrpty.LeasePropertyId = Convert.ToInt32(ddlHotel.SelectedValue);
                objLeasPrpty.LicenseId = Convert.ToInt32(ddlLessee.SelectedValue);
                using (PropertyManageBLClient proxy = new PropertyManageBLClient())
                {
                    objLst = proxy.ViewLesseeDtls(objLeasPrpty);
                }
                grdPymntHistDtls.DataSource = objLst;
                grdPymntHistDtls.DataBind();

                if (grdPymntHistDtls.Rows.Count > 0)
                {
                   
                }
                else
                {
                  
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objLeasPrpty = null;
                objLst = null;
            }
        }
        #endregion
        #region "Fill Lessee DropDown List"
        protected void ddlHotel_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillList objFillLst = new FillList();
            try
            {
                objFillLst.FrstConditionId = Convert.ToInt32(ddlHotel.SelectedValue);
                CommonHelper.PopulateList("L", ddlLessee, objFillLst);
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
        #region "GridView Row DataBound"
        protected void grdPymntHistDtls_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                dcmTotPymntAmt = dcmTotPymntAmt + Convert.ToDecimal(e.Row.Cells[3].Text);
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[2].Text = "Total";
                e.Row.Cells[2].Font.Bold = true;
                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                e.Row.Cells[3].Text = dcmTotPymntAmt.ToString();
                e.Row.Cells[3].Font.Bold = true;
                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Right;
            }
        }
        #endregion
    }
