#region Page Info
//**********************************************************************************************
// File Name             : TourPackageDiscounts.aspx.cs
// Description           : This page Add Tour Package Discount
// Created by            :  Swasti Shashwati Jena
// Created on            :  15/01/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_TourPackage
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TourManagementSVC;
using Transport;
using TaxRevenue;
using System.ServiceModel;
using System.Globalization;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;



    public partial class TourPackageDiscounts : System.Web.UI.Page
    {
        TourPackage objTourPkg = new TourPackage();
        IList<TourPackage> listItem = new List<TourPackage>();

        string message = string.Empty;
        string strRetval = string.Empty;
        #region Page load event
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                TogDropDown();
               // FillPkg();
                SetInitialRow();
                GetBookingCat();
                //SetInitialRowNormal();
                txtValidFrom.Attributes.Add("readonly", "");
                txtValidTO.Attributes.Add("readonly", "");
                
                
            }
        }
        #endregion
        #region Member Function
        private void GetBookingCat()
        {
            ChildBooking objCb = new ChildBooking();
            List<ChildBooking> lstCb = new List<ChildBooking>();
            try
            {

                objCb.Action = "BC";


                using (TaxRevenueClient proxyTr = new TaxRevenueClient())
                {
                    lstCb = proxyTr.ViewChildBookingPol(objCb);
                }
                if (lstCb.Count > 0)
                {


                    ddlBookingType.DataSource = lstCb;
                    ddlBookingType.DataTextField = "BookingCat";
                    ddlBookingType.DataValueField = "BookingCatId";
                    ddlBookingType.DataBind();
                    ddlBookingType.Items.Insert(0, new ListItem("-- Select --", "0"));

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objCb = null;
                lstCb = null;
            }
        }
        protected void FillCat()
        {
            try
            {
                objTourPkg.Action = "FC";



                //objTourPkg.Action = "FP";
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    listItem = proxy.GetTourPackage(objTourPkg);
                }
                ddlPkgNm.DataSource = listItem;
                ddlPkgNm.DataValueField = "CatId";
                ddlPkgNm.DataTextField = "CatS";
                ddlPkgNm.DataBind();
                ddlPkgNm.Items.Insert(0, new ListItem("-- Select --", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                listItem = null;
                objTourPkg = null;
            }
        }
      
        protected void FillHotel()
        {
           try
            {
                    objTourPkg.Action="FH";

                //objTourPkg.Action = "FP";
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    listItem = proxy.GetTourPackage(objTourPkg);
                }
                ddlPkgNm.DataSource = listItem;
                ddlPkgNm.DataValueField = "HotelId";
                ddlPkgNm.DataTextField = "HotelNm";
                ddlPkgNm.DataBind();
                ddlPkgNm.Items.Insert(0, new ListItem("-- Select --", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
           finally
           {
               listItem = null;
               objTourPkg = null;
           }
        }

       
        protected void FillPkg()
        {

            try
            {
               
                    objTourPkg.Action="FP";

                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    listItem = proxy.GetTourPackage(objTourPkg);
                }
                ddlPkgNm.DataSource = listItem;
                ddlPkgNm.DataValueField = "TourPackageId";
                ddlPkgNm.DataTextField = "PackageName";
                ddlPkgNm.DataBind();
                ddlPkgNm.Items.Insert(0, new ListItem("-- Select --", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                listItem = null;
                objTourPkg = null;
            }
        }
        protected string ValidateAll()
        {
            try
            {
                if ((ddlPkgNm.SelectedValue == "0" || ddlPkgNm.SelectedValue == " ") && ddlBookingType.SelectedValue!="0" && ddlBookingType.SelectedValue!="3")
                {
                    return ddlPkgNm.ClientID + ";Please select Package Name !";
                }
               
                return "1";
            }
            catch { return ddlPkgNm.ClientID + ";Sorry ! You can not add Discounts details !"; }
        }
        protected string Validate()
        {
            try
            {
                if (txtValidFrom.Text == string.Empty)
                {
                    return txtValidFrom.ClientID + ";Please enter From Date !";
                }
                if (txtValidTO.Text == string.Empty)
                {
                    return txtValidTO.ClientID + ";Please enter To Date !";
                }
                if (txtPrice.Text == string.Empty)
                {
                    return txtPrice.ClientID + ";Please enter Amount !";
                }

                return "1";
            }
            catch { return txtValidFrom.ClientID + ";Sorry ! You can not add Season Discounts details !"; }
        }

        protected void ClearAll()
        {
            try
            {
                ddlPkgNm.SelectedValue = "0";
            }
            catch { }
            finally { }

        }
        protected void ClearSeason()
        {
            try
            {
                txtValidFrom.Text = string.Empty;
                txtValidTO.Text = string.Empty;
                txtPrice.Text = string.Empty;
                hdnSeason1.Value = "0";

            }
            catch { }
            finally { }

        }
        private void SetInitialRow()
        {
            listItem = new List<TourPackage>();
            try
            {
                ViewState["CurrentList"] = listItem;
                grvSeason.DataSource = listItem;
                grvSeason.DataBind();

            }
            catch { }
            finally { listItem = null; }
        }
        private void AddSeason()
        {
            List<TourPackage> listItem = new List<TourPackage>();
            objTourPkg = new TourPackage();
            try
            {
                if ((strRetval = Validate()) == "1")
                {
                    if (ViewState["CurrentList"] != null)
                    {
                        listItem = (List<TourPackage>)ViewState["CurrentList"];
                        objTourPkg.TDiscountId = Convert.ToInt32(hdnSeason1.Value);
                        objTourPkg.DiscountId = Convert.ToInt32(hdnId.Value);
                        objTourPkg.FromDate = txtValidFrom.Text;
                        objTourPkg.ToDate = txtValidTO.Text;
                        if (rbtnPer.Checked == true)
                        {
                            objTourPkg.DiscountSeasonIn = 1;
                            objTourPkg.TypeS = "%";
                        }
                        else
                        {
                            objTourPkg.DiscountSeasonIn = 2;
                            objTourPkg.TypeS = "Price";
                        }

                        objTourPkg.DiscountSeasonAmt = txtPrice.Text;
                        objTourPkg.StatusAddMoreS = 1;
                        objTourPkg.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        if (btnAddmore.Text == "Add More")
                        {
                            if (txtValidFrom.Text == string.Empty)
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtValidFrom.ClientID + "').focus();alert('Duplicate Season Discount Details is not allowed !');$('#" + txtValidFrom.ClientID + "').scrollView();", true);
                            }
                            else
                            {
                                listItem.Add(objTourPkg);
                                ClearSeason();
                            }
                        }
                        else
                        {
                            if (ViewState["UpdateRowIndex"] != null)
                            {
                                listItem = (List<TourPackage>)ViewState["CurrentList"];
                                var LncNumber = listItem.Where((LncNumb, index) => LncNumb.AddValue == txtValidFrom.Text && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                if (LncNumber.Count<TourPackage>() > 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + txtValidFrom.ClientID + "').focus();alert('Duplicate Season Discount Details is not allowed !');$('#" + txtValidFrom.ClientID + "').scrollView();", true);
                                }
                                else
                                {
                                    listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
                                    listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objTourPkg);
                                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                                    btnAddmore.Text = "Add More";
                                    ClearSeason();

                                }
                            }
                        }
                        ViewState["CurrentList"] = listItem;
                        grvSeason.DataSource = listItem;
                        grvSeason.DataBind();
                        //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Season Discount details.", true);
                    }
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
                }
            }
            catch { listItem = null; objTourPkg = null; }
            finally { listItem = null; objTourPkg = null; }
        }
        /// <summary>
        /// Change data in drop down acording to selection of booking type
        /// </summary>
        private void TogDropDown()
        {
            if (ddlBookingType.SelectedValue == "1")
            {
                divPkgName.Visible = true;
                lblPkgNm.Text = "Hotel Name";
                FillHotel();
                
            }
            else if (ddlBookingType.SelectedValue == "2")
            {
                divPkgName.Visible = true;
                lblPkgNm.Text = "Category";
                
                FillCat();
               
            }

            else if (ddlBookingType.SelectedValue == "4")
            {
                divPkgName.Visible = true;
                lblPkgNm.Text = "Package Name";
                FillPkg();
                
            }
            else if (ddlBookingType.SelectedValue == "5")
            {
                divPkgName.Visible = true;
                lblPkgNm.Text = "Local SightSeeing";
                FillLocalSightSeeing();

            }
            else if (ddlBookingType.SelectedValue == "3")
            {

                ddlPkgNm.Items.Clear();
                ddlPkgNm.Items.Insert(0,new ListItem("-- Select --","0"));
                divPkgName.Visible = false;

                FillGridviewSeason();
                //FillGridviewNNormal();
                ButtonText();

            }
            
            else
            {
                divPkgName.Visible = false;
                
            }
        }




        public void FillLocalSightSeeing()
        {
            try
            {
                objTourPkg.Action = "FLS";

                //objTourPkg.Action = "FP";
                using (TourManagementBALClient proxy = new TourManagementBALClient())
                {
                    listItem = proxy.GetTourPackage(objTourPkg);
                }
                ddlPkgNm.DataSource = listItem;
                ddlPkgNm.DataValueField = "TourPackageId";
                ddlPkgNm.DataTextField = "PackageName";
                ddlPkgNm.DataBind();
                ddlPkgNm.Items.Insert(0, new ListItem("-- Select --", "0"));

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                listItem = null;
                objTourPkg = null;
            }
        }
        //protected string ValidateNormal()
        //{
        //    try
        //    {
        //        if (ddlFor.SelectedValue == "0")
        //        {
        //            return ddlFor.ClientID + ";Please select Discount For !";
        //        }
        //        if (txtAmt.Text == string.Empty)
        //        {
        //            return txtAmt.ClientID + ";Please enter Amount !";
        //        }
        //        return "1";
        //    }
        //    catch { return ddlFor.ClientID + ";Sorry ! You can not add Normal Discount details !"; }
        //}
        //protected void ClearNormal()
        //{
        //    try
        //    {
        //        ddlFor.SelectedValue = "0";
        //        txtAmt.Text = string.Empty;
        //        hdnN1.Value = "0";
        //    }
        //    catch { }
        //    finally { }

        //}
        //private void SetInitialRowNormal()
        //{
        //    listItem = new List<TourPackage>();
        //    try
        //    {
        //        ViewState["CurrentListNormal"] = listItem;
        //        grdFor.DataSource = listItem;
        //        grdFor.DataBind();

        //    }
        //    catch { }
        //    finally { listItem = null; }
        //}
        //private void AddNormal()
        //{
        //    List<TourPackage> listItem = new List<TourPackage>();
        //    objTourPkg = new TourPackage();
        //    try
        //    {
        //        if ((strRetval = ValidateNormal()) == "1")
        //        {
        //            if (ViewState["CurrentListNormal"] != null)
        //            {
        //                listItem = (List<TourPackage>)ViewState["CurrentListNormal"];
        //                objTourPkg.TDiscountId = Convert.ToInt32(hdnN1.Value);
        //                objTourPkg.DiscountId = Convert.ToInt32(hdnId.Value);
        //                objTourPkg.DiscountNormalFor = Convert.ToInt32(ddlFor.SelectedValue);
        //                objTourPkg.Origin = ddlFor.SelectedItem.Text;
        //                if (rbtn1.Checked == true)
        //                {
        //                    objTourPkg.DiscountNormalIn = 1;
        //                    objTourPkg.Particulars = "%";
        //                }
        //                else
        //                {
        //                    objTourPkg.DiscountNormalIn = 2;
        //                    objTourPkg.Particulars = "Price";
        //                }
        //                objTourPkg.DiscountNormalAmt = txtAmt.Text;
        //                objTourPkg.StatusAddMoreN = 2;
        //                objTourPkg.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
        //                if (btnAddMoreN.Text == "Add More")
        //                {
        //                    //var LncNumber = listItemTransfer.Where(LncNumb => LncNumb.AddValue == txtEducation.Text);
        //                    if (ddlFor.SelectedValue == "0")
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlFor.ClientID + "').focus();alert('Duplicate Normal Discount Details is not allowed !');$('#" + ddlFor.ClientID + "').scrollView();", true);
        //                    }
        //                    else
        //                    {
        //                        listItem.Add(objTourPkg);
        //                        ClearNormal();
        //                    }
        //                }
        //                else
        //                {
        //                    if (ViewState["UpdateRowIndex"] != null)
        //                    {
        //                        listItem = (List<TourPackage>)ViewState["CurrentListNormal"];
        //                        var LncNumber = listItem.Where((LncNumb, index) => LncNumb.AddValue == ddlFor.SelectedValue && index != Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
        //                        if (LncNumber.Count<TourPackage>() > 0)
        //                        {
        //                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + ddlFor.ClientID + "').focus();alert('Duplicate Normal Discount Details is not allowed !');$('#" + ddlFor.ClientID + "').scrollView();", true);
        //                        }
        //                        else
        //                        {
        //                            listItem.RemoveAt(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()));
        //                            listItem.Insert(Convert.ToInt32(ViewState["UpdateRowIndex"].ToString()), objTourPkg);
        //                            ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
        //                            ClearNormal();

        //                        }
        //                    }
        //                }
        //                ViewState["CurrentListNormal"] = listItem;
        //                grdFor.DataSource = listItem;
        //                grdFor.DataBind();
        //                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + btnSubmit.ClientID + "').focus();$('#" + btnSubmit.ClientID + "').scrollView();", true);
        //            }
        //            else
        //            {
        //                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "Sorry ! You can not add Normal Discount details.", true);
        //            }
        //        }
        //        else
        //        {
        //            string[] outValues = strRetval.Split(';');
        //            ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
        //            outValues = null;
        //            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert(" + MgRetVal + ").scrollView();", true);
        //        }
        //    }
        //    catch { listItem = null; objTourPkg = null; }
        //    finally { listItem = null; objTourPkg = null; }
        //}

        private void AddPackageD()
        {
            string strRetval = string.Empty;
            string RetValue = string.Empty;

            try
            {
                if ((strRetval = ValidateAll()) == "1")
                {
                    if (ViewState["CurrentList"] == null || ((List<TourPackage>)ViewState["CurrentList"]).Count == 0)
                    {
                        strRetval = txtValidFrom.ClientID + ";Please enter Season Discount details !";
                        string[] outValues = strRetval.Split(';');
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                        outValues = null;
                    }
                    //else if (ViewState["CurrentListNormal"] == null || ((List<TourPackage>)ViewState["CurrentListNormal"]).Count == 0)
                    //{
                    //    strRetval = ddlFor.ClientID + ";Please enter Normal Discount details !";
                    //    string[] outValues = strRetval.Split(';');
                    //    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    //    outValues = null;
                    //}
                    else
                    {

                        objTourPkg.Action = "DI";
                        objTourPkg.DiscountId = Convert.ToInt32(hdnId.Value);
                        objTourPkg.TourPackageId = Convert.ToInt32(ddlPkgNm.SelectedValue);
                        objTourPkg.PkgDiscount1 = (List<TourPackage>)ViewState["CurrentList"];
                        objTourPkg.DiscountNormalFor = Convert.ToInt32(ddlPkgNm.SelectedValue);
                        objTourPkg.intBookingId = Convert.ToInt32(ddlBookingType.SelectedValue);
                       // objTourPkg.PkgDiscount2 = (List<TourPackage>)ViewState["CurrentListNormal"];
                        objTourPkg.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                        using (TourManagementBALClient proxy = new TourManagementBALClient())
                        {
                            RetValue = proxy.AddTourPackage(objTourPkg);
                        }
                        string[] rtnVal = new string[2];
                        rtnVal = RetValue.Split(',');
                        message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rtnVal[0]));
                        ClearAll();
                        ClearSeason();
                        //ClearNormal();
                        SetInitialRow();
                        //SetInitialRowNormal();
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='TourPackageDiscounts.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                    }
                }
                else
                {
                    string[] outValues = strRetval.Split(';');
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "$('#" + outValues[0].ToString() + "').focus();alert('" + outValues[1].ToString() + "');$('#" + outValues[0].ToString() + "').scrollView();", true);
                    outValues = null;
                }
            }

            catch (FaultException ex)
            {
                objTourPkg = null; strRetval = null;
                ScriptManager.RegisterStartupScript(this, typeof(Page), "FaultException", "alert('" + ex.GetType().Name + " - " + ex.Message + "');", true);
            }
            catch { objTourPkg = null; strRetval = null; }
            finally { objTourPkg = null; }
        }
        public void GetData()
        {
            objTourPkg.Action = "VD";
            objTourPkg.TourPackageId = Convert.ToInt32(ddlPkgNm.SelectedValue);
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listItem = proxy.GetTourPackage(objTourPkg);
            }
            if (listItem.Count > 0)
            {
                foreach (var item in listItem)
                {
                    hdnId.Value = item.DiscountId.ToString();
                    ddlPkgNm.SelectedValue = item.TourPackageId.ToString();  
                }
            }

        }
        protected void FillGridviewSeason()
        {
            objTourPkg.Action = "VR";
            objTourPkg.TourPackageId = Convert.ToInt32(ddlPkgNm.SelectedValue);
            objTourPkg.intBookingId = Convert.ToInt32(ddlBookingType.SelectedValue);
            using (TourManagementBALClient proxy = new TourManagementBALClient())
            {
                listItem = proxy.GetTourPackage(objTourPkg);
            }
            grvSeason.DataSource = listItem;
            grvSeason.DataBind();
            ViewState["CurrentList"] = listItem;
        }
        //protected void FillGridviewNNormal()
        //{
        //    objTourPkg.Action = "VN";
        //    objTourPkg.TourPackageId = Convert.ToInt32(ddlPkgNm.SelectedValue);
        //    using (TourManagementBALClient proxy = new TourManagementBALClient())
        //    {
        //        listItem = proxy.GetTourPackage(objTourPkg);
        //    }
        //    grdFor.DataSource = listItem;
        //    grdFor.DataBind();
        //    ViewState["CurrentListNormal"] = listItem;
        //}
        

        private void ButtonText()
        {
            if (hdnId.Value == "0")
            {
                btnSubmit.Text = "Submit";
                btnReset.Text = "Reset";
            }
            else
            {
                btnSubmit.Text = "Update";
                btnReset.Text = "Cancel";
            }
        }
        #endregion

        #region Gridview Events
        protected void grvSeason_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            listItem = new List<TourPackage>();
            try
            {
                ClearSeason();
                if (ViewState["CurrentList"] != null)
                {
                    ViewState["UpdateRowIndex"] = e.RowIndex;
                    listItem = (List<TourPackage>)ViewState["CurrentList"];
                    txtValidFrom.Text = grvSeason.Rows[e.RowIndex].Cells[1].Text.Trim().ToString();
                    txtValidTO.Text = grvSeason.Rows[e.RowIndex].Cells[2].Text.Trim().ToString();
                    string id=((HiddenField)(grvSeason.Rows[e.RowIndex].FindControl("hdnR"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grvSeason.Rows[e.RowIndex].FindControl("hdnR"))).Value.ToString();
                    if (id == "1")
                    {
                        rbtnPer.Checked = true;
                    }
                    else
                    {
                        rbtnPrice.Checked = true;
                    }
                    txtPrice.Text = grvSeason.Rows[e.RowIndex].Cells[4].Text.Trim().ToString();
                    ancAddMore.InnerHtml = "Update";
                    btnAddmore.Text = "Update";
                    //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
                }
            }
            catch { listItem = null; }
            finally { listItem = null; }
        }
        protected void grvSeason_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (ViewState["CurrentList"] != null)
            {
                ClearSeason();
                listItem = new List<TourPackage>();
                try
                {
                    listItem = (List<TourPackage>)ViewState["CurrentList"];
                    listItem.RemoveAt(e.RowIndex);
                    ViewState["CurrentList"] = listItem;
                    grvSeason.DataSource = listItem;
                    grvSeason.DataBind();
                    ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>";
                }
                catch { listItem = null; }
                finally { listItem = null; }
            }
        }

        //protected void grdFor_RowUpdating(object sender, GridViewUpdateEventArgs e)
        //{
        //    listItem = new List<TourPackage>();
        //    try
        //    {
        //        //ClearNormal();
        //        if (ViewState["CurrentListNormal"] != null)
        //        {
        //            ViewState["UpdateRowIndex"] = e.RowIndex;
        //            listItem = (List<TourPackage>)ViewState["CurrentListNormal"];

        //            ddlFor.SelectedValue = ((HiddenField)(grdFor.Rows[e.RowIndex].FindControl("hdnFor"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdFor.Rows[e.RowIndex].FindControl("hdnFor"))).Value.ToString();
        //            string idd=((HiddenField)(grdFor.Rows[e.RowIndex].FindControl("hdnRR"))).Value.ToString() == "0" ? "0" : ((HiddenField)(grdFor.Rows[e.RowIndex].FindControl("hdnRR"))).Value.ToString();
        //            if (idd == "1")
        //            {
        //                rbtn1.Checked = true;
        //            }
        //            else
        //            {
        //                rbtn2.Checked = true;
        //            }
        //            txtAmt.Text = grdFor.Rows[e.RowIndex].Cells[3].Text.Trim().ToString();
        //            btnAddMoreN.Text = "Update";
        //            //ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "document.getElementById('" + txtIncrementDate.ClientID + "').focus();$('#" + txtIncrementDate.ClientID + "').scrollView();", true);
        //        }
        //    }
        //    catch { listItem = null; }
        //    finally { listItem = null; }
        //}
        //protected void grdFor_RowDeleting(object sender, GridViewDeleteEventArgs e)
        //{
        //    if (ViewState["CurrentListNormal"] != null)
        //    {
        //        ClearNormal();
        //        listItem = new List<TourPackage>();
        //        try
        //        {
        //            listItem = (List<TourPackage>)ViewState["CurrentListNormal"];
        //            listItem.RemoveAt(e.RowIndex);
        //            ViewState["CurrentListNormal"] = listItem;
        //            grdFor.DataSource = listItem;
        //            grdFor.DataBind();
        //            //ancAddMore.InnerHtml = "<i class='glyphicon glyphicon-plus'></i>Add More";
        //        }
        //        catch { listItem = null; }
        //        finally { listItem = null; }
        //    }
        //}

        
        #endregion
        #region Button click
        protected void btnAddmore_Click(object sender, EventArgs e)
        {
            try
            {
                AddSeason();

            }
            catch { }
            finally { }
        }

        //protected void btnAddMoreN_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        AddNormal();

        //    }
        //    catch { }
        //    finally { }
        //}
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddPackageD();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {

            if (hdnId.Value == "0")
            {
                try
                {
                    ClearAll();
                    ClearSeason();
                    //ClearNormal();
                    SetInitialRow();
                   // SetInitialRowNormal();
                    ButtonText();

                }
                catch { }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OnClick", "<script>document.location.href='TourPackageDiscounts.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "'</script>", false);
            }
        }
        #endregion

        protected void ddlPkgNm_SelectedIndexChanged(object sender, EventArgs e)
        {
            //GetData();
            FillGridviewSeason();
            //FillGridviewNNormal();
            ButtonText();
        }

        protected void ddlBookingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            TogDropDown();
        }
       
}
