#region Page Info
//**********************************************************************************************
// File Name             : addFoodItemRate.aspx
// Description           : This page Add rate of item for hotels
// Created by            :  Swapan Banerjee
// Created on            :23-03-2016  
// Modification History  :23-03-2016
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_HM_FOOD_ITEM_RATE_VIEW
//                          USP_JTDC_HM_FOOD_ITEM_RATE_ADD
// **********************************************************************************************'*****************
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FoodItem;
using System.ServiceModel;


    public partial class addFoodItemRate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                GetHotel();
                FillFoodCategory();
                FillGridView();
            }
        }

        ///// <summary>
        ///// Fetching data for selected id
        ///// </summary>
        //private void GetData()
        //{
        //    FoodItemE objFoodItemE = new FoodItemE();
        //    List<FoodItemE> lstItemCat = new List<FoodItemE>();
        //    try
        //    {

        //        objFoodItemE.Action = "V";
        //        objFoodItemE.FoodItemCatId = Convert.ToInt32(Request.QueryString["FId"]);
        //        objFoodItemE.PageNo = 1;
        //        objFoodItemE.PageSize = 10;
        //        using (FoodItemClient proxyItemCat = new FoodItemClient())
        //        {
        //            lstItemCat = proxyItemCat.ViewFoodItem(objFoodItemE);
        //        }
        //        if (lstItemCat.Count > 0)
        //        {

        //           gvFoodItemCategory.DataSource=



        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    finally
        //    {
        //        objFoodItemE = null;
        //        lstItemCat = null;
        //    }
        //}
        /// <summary>
        /// Change button text for Update and Submit
        /// </summary>
        /// 

        private void FillFoodCategory()
        {
            FoodItemE objFoodItemE = new FoodItemE();
            List<FoodItemE> lstItemCat = new List<FoodItemE>();
            try
            {

                objFoodItemE.Action = "C";

                using (FoodItemClient proxyItemCat = new FoodItemClient())
                {
                    lstItemCat = proxyItemCat.ViewFoodItem(objFoodItemE);
                }
                ddlFoodItemCategory.Items.Clear();
                ddlFoodItemCategory.DataSource = lstItemCat;
                ddlFoodItemCategory.DataTextField = "FoodItemCategory";
                ddlFoodItemCategory.DataValueField = "FoodItemCategoryId";
                ddlFoodItemCategory.DataBind();
                ddlFoodItemCategory.Items.Insert(0, new ListItem("-- Select --", "0"));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                objFoodItemE = null;
                lstItemCat = null;
            }
        }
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

        /// <summary>
        /// Fetching all the hotels
        /// </summary>
        private void GetHotel()
        {

            List<FoodItemE> liFoodItemE = new List<FoodItemE>();
            FoodItemE objFoodItemE = new FoodItemE();
            try
            {
                objFoodItemE.Action = "H";
                objFoodItemE.CreatedBy = Convert.ToInt32(Session["UserId"].ToString());
                using (FoodItemClient proxyFc = new FoodItemClient())
                {
                    liFoodItemE = proxyFc.ViewFoodItemRate(objFoodItemE);
                }
                ddSelectHotel.Items.Clear();
                ddSelectHotel.DataSource = liFoodItemE;
                ddSelectHotel.DataTextField = "HotelName";
                ddSelectHotel.DataValueField = "HotelId";
                ddSelectHotel.DataBind();
                ddSelectHotel.Items.Insert(0, new ListItem("-- Select --", "0"));
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", ex.ToString(), true);
            }
            finally {
                liFoodItemE = null;
                objFoodItemE = null;
            }
        }
        /// <summary>
        /// Get List of selected item from Gridview
        /// </summary>
        /// <returns></returns>
        private List<FoodItemE> GetGridViewValue()
        {
            
            List<FoodItemE> li = new List<FoodItemE>();
            FoodItemE objFi = null;
            try
            {
               
                    for (int intRow = 0; intRow < gvFoodItemCategory.Rows.Count; intRow++)
                    {
                        if (gvFoodItemCategory.Rows[intRow].RowType == DataControlRowType.DataRow)
                        {
                            if (((CheckBox)gvFoodItemCategory.Rows[intRow].FindControl("chkSelectSingle")).Checked)
                            {
                                objFi = new FoodItemE();
                                objFi.FoodItemRateId = Convert.ToInt32(((HiddenField)gvFoodItemCategory.Rows[intRow].FindControl("hdnFoodItemRateId")).Value);
                                objFi.HotelId = Convert.ToInt32(ddSelectHotel.SelectedValue);
                                objFi.FoodItemCatId = Convert.ToInt32(((HiddenField)gvFoodItemCategory.Rows[intRow].FindControl("hdnFoodItemCatId")).Value);
                                objFi.FoodItemRate = Convert.ToDecimal(((TextBox)gvFoodItemCategory.Rows[intRow].FindControl("txtItemRate")).Text);
                                objFi.FoodItemCategoryId = Convert.ToInt32(ddlFoodItemCategory.SelectedValue);
                                li.Add(objFi);
                                
                            }
                        }
                    }
              
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                
                objFi = null;
            }
            return li;
        }
        /// <summary>
        /// Fill Gridview 
        /// </summary>
        private void FillGridView()
        {

            List<FoodItemE> liFoodItemE = new List<FoodItemE>();
            FoodItemE objFoodItemE = new FoodItemE();
            try
            {
                objFoodItemE.Action = "VA";
                objFoodItemE.HotelId = Convert.ToInt32(ddSelectHotel.SelectedValue);
                objFoodItemE.FoodItemCatId = Convert.ToInt32(ddlFoodItemCategory.SelectedValue);
                using (FoodItemClient proxyFc = new FoodItemClient())
                {
                    liFoodItemE = proxyFc.ViewFoodItemRate(objFoodItemE);
                }
                gvFoodItemCategory.DataSource = liFoodItemE;
                gvFoodItemCategory.DataBind();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click","alert('"+ ex.ToString()+"')", true);
            }
            finally
            {
                liFoodItemE = null;
                objFoodItemE = null;
            }
        }
        /// <summary>
        /// Validate gridview
        /// </summary>
        /// <returns></returns>
        private string ValidateGridview()
        {
            if (gvFoodItemCategory.Rows.Count > 0)
            {
                for (int i = 0; i < gvFoodItemCategory.Rows.Count; i++)
                {
                    if (((CheckBox)gvFoodItemCategory.Rows[i].FindControl("chkSelectSingle")).Checked && Convert.ToDecimal(((TextBox)gvFoodItemCategory.Rows[i].FindControl("txtItemRate")).Text)==0)
                    {
                        return ((TextBox)gvFoodItemCategory.Rows[i].FindControl("txtItemRate")).ClientID + ";Please enter Food Item Rate";
                    }
                }
            }
            return "1";
        }
        /// <summary>
        /// Validate controls
        /// </summary>
        private string ValidateControls()
        {
            string strValue=string.Empty;
            if (ddSelectHotel.SelectedValue == "0")
            {
                return ddSelectHotel.ClientID + ";Please Select Hotel";
            }
            if ((strValue=ValidateGridview())!="1")
            {
                return strValue;
            }
                return "1";
        }
        /// <summary>
        /// Adding fooditem rate and availability
        /// </summary>
        private void AddFoodItemRate()
        {
           
            FoodItemE objFoodItemE = new FoodItemE();
            string strReturnVal = string.Empty;
            int intOutParam=0;
            try
            {
                if ((strReturnVal = ValidateControls()) == "1")
                {
                    if (hdnId.Value == "0")
                    {

                        objFoodItemE.Action = "A";
                        objFoodItemE.HotelId = Convert.ToInt32(ddSelectHotel.SelectedValue);
                        objFoodItemE.FoodItemCatId = Convert.ToInt32(ddlFoodItemCategory.SelectedValue);
                        objFoodItemE.xmldata = GetGridViewValue();
                        using (FoodItemClient proxyFc = new FoodItemClient())
                        {
                            strReturnVal = proxyFc.AddFoodItemRate(objFoodItemE);
                        }
                        if (int.TryParse(strReturnVal, out intOutParam))
                        {
                            strReturnVal = CommonHelper.GetEnumDescription((CommonMessages)intOutParam);
                        }
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strReturnVal + "');window.location='addFoodItemRate.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }
                    else
                    {

                        objFoodItemE.Action = "U";
                        objFoodItemE.HotelId = Convert.ToInt32(ddSelectHotel.SelectedValue);
                        objFoodItemE.xmldata = GetGridViewValue();
                        using (FoodItemClient proxyFc = new FoodItemClient())
                        {
                            strReturnVal = proxyFc.AddFoodItemRate(objFoodItemE);
                        }
                        if (int.TryParse(strReturnVal, out intOutParam))
                        {
                            strReturnVal = CommonHelper.GetEnumDescription((CommonMessages)intOutParam);
                        }
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strReturnVal + "');window.location='viewFoodItemRate.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                    }


                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + strReturnVal + "')window.location='addFoodItemRate.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
                }

            } 
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", ex.ToString(), true);
            }
            finally
            {
              
                objFoodItemE = null;
                strReturnVal = string.Empty;
            }
        }

        protected void gvFoodItemCategory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Convert.ToInt32(((HiddenField)e.Row.FindControl("hdnFoodItemRateId")).Value) > 0 && Convert.ToInt32(((HiddenField)e.Row.FindControl("hdnStatus")).Value)==0)
                {
                    ((CheckBox)e.Row.FindControl("chkSelectSingle")).Checked = true;
                }
                else
                {
                    ((CheckBox)e.Row.FindControl("chkSelectSingle")).Checked = false;
                }
            }
        }

        protected void ddSelectHotel_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillGridView();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            AddFoodItemRate();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (hdnId.Value == "0")
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Reset?'))window.location='addFoodItemRate.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "if(confirm('Do you want to Cancel?'))window.location='viewFoodItemRate.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] + "';", true);
            }
        }
        protected void ddlFoodItemCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillGridView();
        }
}
