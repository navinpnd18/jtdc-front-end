
#region Page Info
//**********************************************************************************************
// File Name             : SetAuthority.aspx
// Description           : This page sets approval authority
// Created by            :  Subhashree Chinaray
// Created on            :  16/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_VIEWLINK,USP_JTDC_SETAPPROVAL
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CustomerCareSVC;
using System.Data;


 public partial class SetAuthority : System.Web.UI.Page
    {
        RTIE objRTI = new RTIE();
        DataTable dat = new DataTable();
        string strresult;
        DataColumn dc_LevelId = new DataColumn("LevelId", Type.GetType("System.String"));
        DataColumn dc_DesgId = new DataColumn("DesgId", Type.GetType("System.String"));
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillGLink();
                FillDesignation();

            }
        }
        protected void FillGLink()
        {

            List<GlobalLink> list = new List<GlobalLink>();

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                objRTI.Action = "G";
                list = proxy.GetGLink(objRTI);
            }
            ddlGlink.DataSource = list;
            ddlGlink.DataValueField = "GLinkId";
            ddlGlink.DataTextField = "GLinkName";
            ddlGlink.DataBind();
            ddlGlink.Items.Insert(0, new ListItem("--Select--", "0"));
        }

        protected void FillDesignation()
        {

            List<Designation> list = new List<Designation>();

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                objRTI.Action = "D";
                list = proxy.GetDesignation(objRTI);
            }
            lstDesignation.DataSource = list;
            lstDesignation.DataValueField = "DesigId";
            lstDesignation.DataTextField = "DesigName";
            lstDesignation.DataBind();
            
        }

        protected void FillComponent()
        {

            List<ComponentCls> list = new List<ComponentCls>();

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                objRTI.Action = "C";
                objRTI.PLinkId =Convert.ToInt32( ddlPLink.SelectedValue);
                list = proxy.GetComponent(objRTI);
            }
            ddlComponent.DataSource = list;
            ddlComponent.DataValueField = "ComponentId";
            ddlComponent.DataTextField = "Component";
            ddlComponent.DataBind();
            ddlComponent.Items.Insert(0, new ListItem("--Select--", "0"));
           
        }

        protected void btn1stAdd_Click(object sender, EventArgs e)
        {
            if (lstDesignation.GetSelectedIndices().Count() == 0)
            {
                ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Select Designation.');</script>", false);
            }
            else
            {
                for (int i = lstDesignation.Items.Count - 1; i >= 0; i--)
                {
                    int cnt = 0;
                    if (lstDesignation.Items[i].Selected)
                    {
                        for (int j = lstLevel1.Items.Count - 1; j >= 0; j--)
                        {
                            if (lstLevel1.Items[j].Value == lstDesignation.Items[i].Value)
                            {
                                cnt = 1;
                            }
                        }
                        if (cnt == 0)
                        {
                            lstLevel1.Items.Add(lstDesignation.Items[i]);
                            // Included by Bindeswari on 02-Jul-2014.
                            lstDesignation.Items.Remove(lstDesignation.Items[i]);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Duplicate Designation can not be Added.');</script>", false);
                        }
                    }
                }
            }
        }

        protected void btn1stRemove_Click(object sender, EventArgs e)
        {
            if (lstLevel1.GetSelectedIndices().Count() == 0)
            {
                ScriptManager.RegisterStartupScript(btn1stRemove, GetType(), "", "<script>alert('Select Designation.');</script>", false);
            }
            else
            {
                for (int i = lstLevel1.Items.Count - 1; i >= 0; i--)
                {
                    if (lstLevel1.Items[i].Selected)
                    {
                        // Included by Bindeswari on 02-Jul-2014.
                        lstDesignation.Items.Add(lstLevel1.Items[i]);
                        // End
                        lstLevel1.Items.Remove(lstLevel1.Items[i]);

                    }
                }
            }
        }

        protected void ddlGlink_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillPLink();
            FillData();
        }


        protected void FillPLink()
        {

            List<PrimaryLink> list = new List<PrimaryLink>();

            using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
            {
                objRTI.Action = "P";
                objRTI.GLinkId = Convert.ToInt32(ddlGlink.SelectedItem.Value);
                list = proxy.GetPLink(objRTI);
            }
            ddlPLink.DataSource = list;
            ddlPLink.DataValueField = "PLinkId";
            ddlPLink.DataTextField = "PLinkName";
            ddlPLink.DataBind();
            ddlPLink.Items.Insert(0, new ListItem("--Select--", "0"));
            
        }

        public void FillData()
        {
            try
            {
                DataTable dt = new DataTable();
                DataSet ds = new DataSet();
                objRTI.Action = "V";
                objRTI.GLinkId = Convert.ToInt16(ddlGlink.SelectedValue);
                objRTI.PLinkId = Convert.ToInt16(ddlPLink.SelectedValue);
                objRTI.ComponentId = Convert.ToInt16(ddlComponent.SelectedValue);
                using (CustomerCareBLLClient proxy = new CustomerCareBLLClient())
                {
                    ds = proxy.EDITApproveAuthorityDs(objRTI);
                }
               dt= ds.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    int NoOfApproval = Convert.ToInt16(dt.Rows[0]["NoOfApproval"].ToString());
                    ddlNoOfApproval.SelectedValue = NoOfApproval.ToString();

                    ClearList();
                   
                    lstLevel1.Items.Clear();
                    if (NoOfApproval == 1)
                    {
                        FillList1(dt);
                    }
                    else if (NoOfApproval == 2)
                    {
                        FillList1(dt);
                        FillList2(dt);
                    }
                    else if (NoOfApproval == 3)
                    {
                        FillList1(dt);
                        FillList2(dt);
                        FillList3(dt);
                    }
                    else if (NoOfApproval == 4)
                    {
                        FillList1(dt);
                        FillList2(dt);
                        FillList3(dt);
                        FillList4(dt);
                    }
                    else if (NoOfApproval == 5)
                    {
                        FillList1(dt);
                        FillList2(dt);
                        FillList3(dt);
                        FillList4(dt);
                        FillList5(dt);
                    }
                    else if (NoOfApproval == 6)
                    {
                        FillList1(dt);
                        FillList2(dt);
                        FillList3(dt);
                        FillList4(dt);
                        FillList5(dt);
                        FillList6(dt);
                    }
                    btnSubmit.Text = "Update";

                }
                else
                {
                    lstLevel1.Items.Clear();
                    lstLevel2.Items.Clear();
                    lstLevel3.Items.Clear();
                    lstLevel4.Items.Clear();
                    lstLevel5.Items.Clear();
                    lstLevel6.Items.Clear();
                    btnSubmit.Text = "Submit";
                }
            }
            catch (Exception ex)
            {
                string method = ex.StackTrace;
               // objError.WriteException(method, Server.MapPath(("../ErrorLog/" + (DateTime.Now.Date.ToString("dd-MM-yyyy") + ".txt"))), ex.Message.ToString());
                throw new Exception(ex.Message);
            }
            finally
            {
                objRTI = null;
               
            }
        }

        private void ClearList()
        {
            lstLevel1.Items.Clear();
            lstLevel2.Items.Clear();
            lstLevel3.Items.Clear();
            lstLevel4.Items.Clear();
            lstLevel5.Items.Clear();
            lstLevel6.Items.Clear();
        }

        protected void ddlPLink_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillComponent();
            ddlNoOfApproval.SelectedValue = "0";
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
             ManageAuthority();
            
        }

        public void FillList1(DataTable dt)
        {
            
            DataView dvData1 = new DataView();
            dvData1 = dt.DefaultView;
            dvData1.RowFilter = "LevelId=1";
            lstLevel1.DataSource = dvData1;
            lstLevel1.DataValueField = "DesigId";
            lstLevel1.DataTextField = "DesigNm";
            lstLevel1.DataBind();
            for(int i=0;i<lstDesignation.Items.Count;i++)
            {
                for (int j=0;j<lstLevel1.Items.Count;j++)
                {
                    if(lstDesignation.Items[i].ToString().Contains(lstLevel1.Items[j].ToString()))
                    lstDesignation.Items.RemoveAt(i);
                }
            }
        }
        public void FillList2(DataTable dt)
        {
            DataView dvData2 = new DataView();
            dvData2 = dt.DefaultView;
            dvData2.RowFilter = "LevelId=2";
            lstLevel2.DataSource = dvData2;
            lstLevel2.DataValueField = "DesigId";
            lstLevel2.DataTextField = "DesigNm";
            lstLevel2.DataBind();
            for (int i = 0; i < lstDesignation.Items.Count; i++)
            {
                for (int j = 0; j < lstLevel1.Items.Count; j++)
                {
                    if (lstDesignation.Items[i].ToString().Contains(lstLevel2.Items[j].ToString()))
                        lstDesignation.Items.RemoveAt(i);
                }
            }

        }
        public void FillList3(DataTable dt)
        {
            DataView dvData3 = new DataView();
            dvData3 = dt.DefaultView;
            dvData3.RowFilter = "LevelId=3";
            lstLevel3.DataSource = dvData3;
            lstLevel3.DataValueField = "DesigId";
            lstLevel3.DataTextField = "DesigNm";
            lstLevel3.DataBind();
            for (int i = 0; i < lstDesignation.Items.Count; i++)
            {
                for (int j = 0; j < lstLevel1.Items.Count; j++)
                {
                    if (lstDesignation.Items[i].ToString().Contains(lstLevel3.Items[j].ToString()))
                        lstDesignation.Items.RemoveAt(i);
                }
            }
        }
        public void FillList4(DataTable dt)
        {
            DataView dvData4 = new DataView();
            dvData4 = dt.DefaultView;
            dvData4.RowFilter = "LevelId=4";
            lstLevel4.DataSource = dvData4;
            lstLevel4.DataValueField = "DesigId";
            lstLevel4.DataTextField = "DesigNm";
            lstLevel4.DataBind();
            for (int i = 0; i < lstDesignation.Items.Count; i++)
            {
                for (int j = 0; j < lstLevel1.Items.Count; j++)
                {
                    if (lstDesignation.Items[i].ToString().Contains(lstLevel4.Items[j].ToString()))
                        lstDesignation.Items.RemoveAt(i);
                }
            }
        }
        public void FillList5(DataTable dt)
        {
            DataView dvData5 = new DataView();
            dvData5 = dt.DefaultView;
            dvData5.RowFilter = "LevelId=5";
            lstLevel5.DataSource = dvData5;
            lstLevel5.DataValueField = "DesigId";
            lstLevel5.DataTextField = "DesigNm";
            lstLevel5.DataBind();
            for (int i = 0; i < lstDesignation.Items.Count; i++)
            {
                for (int j = 0; j < lstLevel1.Items.Count; j++)
                {
                    if (lstDesignation.Items[i].ToString().Contains(lstLevel5.Items[j].ToString()))
                        lstDesignation.Items.RemoveAt(i);
                }
            }
        }
        public void FillList6(DataTable dt)
        {
            DataView dvData6 = new DataView();
            dvData6 = dt.DefaultView;
            dvData6.RowFilter = "LevelId=6";
            lstLevel6.DataSource = dvData6;
            lstLevel6.DataValueField = "DesigId";
            lstLevel6.DataTextField = "DesigNm";
            lstLevel6.DataBind();
            for (int i = 0; i < lstDesignation.Items.Count; i++)
            {
                for (int j = 0; j < lstLevel1.Items.Count; j++)
                {
                    if (lstDesignation.Items[i].ToString().Contains(lstLevel6.Items[j].ToString()))
                        lstDesignation.Items.RemoveAt(i);
                }
            }
        }
        public void ClearAll()
        {
            ddlGlink.ClearSelection();
            ddlPLink.ClearSelection();
            ddlComponent.ClearSelection();
            ddlNoOfApproval.ClearSelection();
            lstLevel1.Items.Clear();
            lstLevel2.Items.Clear();
            lstLevel3.Items.Clear();
            lstLevel4.Items.Clear();
            lstLevel5.Items.Clear();
            lstLevel6.Items.Clear();
        }

        string message;
        private void ManageAuthority()
        {
            try
            {
                
                if (ddlNoOfApproval.SelectedValue == "1")
                {
                    if (lstLevel1.Items.Count == 0)
                    {

                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 1st level Authority !');'", true);
                       
                    }
                }


                if (ddlNoOfApproval.SelectedValue == "2")
                {
                    if (lstLevel1.Items.Count == 0) {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 1st level Authority !');'", true);
                        }
                    if (lstLevel2.Items.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 2nd level Authority !');'", true);
                    }


                }
                if (ddlNoOfApproval.SelectedValue == "3")
                {
                    if (lstLevel1.Items.Count == 0) {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 1st level Authority !');'", true);
                       }
                    if (lstLevel2.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 2nd level Authority !');'", true);
                      
                    }
                    if (lstLevel3.Items.Count == 0) {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 3rd level Authority !');'", true);
                        }
                }
                if (ddlNoOfApproval.SelectedValue == "4")
                {
                    if (lstLevel1.Items.Count == 0) {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 1st level Authority !');'", true);
                        
                    }
                    if (lstLevel2.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 2nd level Authority !');'", true);
                        
                    }
                    if (lstLevel3.Items.Count == 0) 
                    
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 3rd level Authority !');'", true);
                   }
                    if (lstLevel4.Items.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 4th level Authority !');'", true);
                     }
                }
                if (ddlNoOfApproval.SelectedValue == "5")
                {
                    if (lstLevel1.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 1st level Authority !');'", true);   
                    }

                    if (lstLevel2.Items.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 2nd level Authority !');'", true);
                    }
                    if (lstLevel3.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 3rd level Authority !');'", true);
                    }
                    if (lstLevel4.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 4th level Authority !');'", true);
                     }
                    if (lstLevel5.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 5th level Authority !');'", true);
                    }
                }
                if (ddlNoOfApproval.SelectedValue == "6")
                {
                    if (lstLevel1.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 1st level Authority !');'", true);
                    }
                    if (lstLevel2.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 2nd level Authority !');'", true);
                    }
                    if (lstLevel3.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 3rd level Authority !');'", true);
                     }
                    if (lstLevel4.Items.Count == 0) 
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 4th level Authority !');'", true);
                     }
                    if (lstLevel5.Items.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 5th level Authority !');'", true);
                    }
                    if (lstLevel6.Items.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add Designation of 6th level Authority !');'", true);
                    }
                }


                   objRTI.Action = "A";
                    objRTI.GLinkId = Convert.ToInt32(ddlGlink.SelectedValue);
                    objRTI.PLinkId = Convert.ToInt32(ddlPLink.SelectedValue);
                    objRTI.ComponentId = Convert.ToInt32(ddlComponent.SelectedValue);
                    objRTI.NoOfApproval = Convert.ToInt32(ddlNoOfApproval.SelectedValue);
                    objRTI.TagDesignationDT = GetListBoxValue();
                    objRTI.TagDesignationDT.TableName = "mytable";
                    objRTI.CreatedBy = Convert.ToInt32(Session["UserId"]);
                    using (CustomerCareBLLClient clientobj = new CustomerCareBLLClient())
                    {
                        strresult = clientobj.ManageAuthoritySetting(objRTI);

                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(strresult));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');", true);
             
            }
            catch (Exception ex)
            {
                string method = ex.StackTrace;
                

                throw new Exception(ex.Message);
            }
            finally
            {
                objRTI = null;
               
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this,this.GetType(), "Success", "window.location.href='SetAuthority.aspx?linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
             
        }

        protected void ddlComponent_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillData();
        }
        public DataTable GetListBoxValue()
        {
            dat.Columns.Add(dc_LevelId);
            dat.Columns.Add(dc_DesgId);

            for (int i = 1; i <= Convert.ToInt16(ddlNoOfApproval.SelectedValue); i++)
            {

                ContentPlaceHolder content = (ContentPlaceHolder)this.Master.FindControl("mainContent");
                ListBox lstDesg = (ListBox)content.FindControl("lstLevel" + i.ToString());

                for (int j = 0; j < lstDesg.Items.Count; j++)
                {
                    DataRow dr = dat.NewRow();
                    dr[dc_LevelId] = i.ToString();
                    dr[dc_DesgId] = lstDesg.Items[j].Value.ToString();
                    dat.Rows.Add(dr);
                }
            }
            return dat;
        }

        protected void btn2ndAdd_Click(object sender, EventArgs e)
        {
            if (lstDesignation.GetSelectedIndices().Count() == 0)
            {
                ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Select Designation.');</script>", false);
            }
            else
            {
                for (int i = lstDesignation.Items.Count - 1; i >= 0; i--)
                {
                    int cnt = 0;
                    if (lstDesignation.Items[i].Selected)
                    {
                        for (int j = lstLevel2.Items.Count - 1; j >= 0; j--)
                        {
                            if (lstLevel2.Items[j].Value == lstDesignation.Items[i].Value)
                            {
                                cnt = 1;
                            }
                        }
                        if (cnt == 0)
                        {
                            lstLevel2.Items.Add(lstDesignation.Items[i]);
                            // Included by Bindeswari on 02-Jul-2014.
                            lstDesignation.Items.Remove(lstDesignation.Items[i]);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Duplicate Designation can not be Added.');</script>", false);
                        }
                    }
                }
            }   
        }

        protected void btn2ndRemove_Click(object sender, EventArgs e)
        {
            for (int i = lstLevel2.Items.Count - 1; i >= 0; i--)
            {
                if (lstLevel2.Items[i].Selected)
                {
                    // Included by Bindeswari on 02-Jul-2014.
                    lstDesignation.Items.Add(lstLevel2.Items[i]);
                    // End
                    lstLevel2.Items.Remove(lstLevel2.Items[i]);
                }
            }
        }

        protected void btn3rdAdd_Click(object sender, EventArgs e)
        {
            if (lstDesignation.GetSelectedIndices().Count() == 0)
            {
                ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Select Designation.');</script>", false);
            }
            else
            {
                for (int i = lstDesignation.Items.Count - 1; i >= 0; i--)
                {
                    int cnt = 0;
                    if (lstDesignation.Items[i].Selected)
                    {
                        for (int j = lstLevel3.Items.Count - 1; j >= 0; j--)
                        {
                            if (lstLevel3.Items[j].Value == lstDesignation.Items[i].Value)
                            {
                                cnt = 1;
                            }
                        }
                        if (cnt == 0)
                        {
                            lstLevel3.Items.Add(lstDesignation.Items[i]);
                            // Included by Bindeswari on 02-Jul-2014.
                            lstDesignation.Items.Remove(lstDesignation.Items[i]);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Duplicate Designation can not be Added.');</script>", false);
                        }
                    }
                }
            }  
        }

        protected void btn3rdRemove_Click(object sender, EventArgs e)
        {
            for (int i = lstLevel3.Items.Count - 1; i >= 0; i--)
            {
                if (lstLevel3.Items[i].Selected)
                {
                    // Included by Bindeswari on 02-Jul-2014.
                    lstDesignation.Items.Add(lstLevel3.Items[i]);
                    // End
                    lstLevel3.Items.Remove(lstLevel3.Items[i]);
                }
            }
        }

        protected void btn4thAdd_Click(object sender, EventArgs e)
        {
            if (lstDesignation.GetSelectedIndices().Count() == 0)
            {
                ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Select Designation.');</script>", false);
            }
            else
            {
                for (int i = lstDesignation.Items.Count - 1; i >= 0; i--)
                {
                    int cnt = 0;
                    if (lstDesignation.Items[i].Selected)
                    {
                        for (int j = lstLevel4.Items.Count - 1; j >= 0; j--)
                        {
                            if (lstLevel4.Items[j].Value == lstDesignation.Items[i].Value)
                            {
                                cnt = 1;
                            }
                        }
                        if (cnt == 0)
                        {
                            lstLevel4.Items.Add(lstDesignation.Items[i]);
                            // Included by Bindeswari on 02-Jul-2014.
                            lstDesignation.Items.Remove(lstDesignation.Items[i]);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Duplicate Designation can not be Added.');</script>", false);
                        }
                    }
                }
            } 
        }

        protected void btn4thRemove_Click(object sender, EventArgs e)
        {
            for (int i = lstLevel4.Items.Count - 1; i >= 0; i--)
            {
                if (lstLevel4.Items[i].Selected)
                {
                    // Included by Bindeswari on 02-Jul-2014.
                    lstDesignation.Items.Add(lstLevel4.Items[i]);
                    // End
                    lstLevel4.Items.Remove(lstLevel4.Items[i]);
                }
            }
        }

        protected void btn5thAdd_Click(object sender, EventArgs e)
        {
            if (lstDesignation.GetSelectedIndices().Count() == 0)
            {
                ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Select Designation.');</script>", false);
            }
            else
            {
                for (int i = lstDesignation.Items.Count - 1; i >= 0; i--)
                {
                    int cnt = 0;
                    if (lstDesignation.Items[i].Selected)
                    {
                        for (int j = lstLevel5.Items.Count - 1; j >= 0; j--)
                        {
                            if (lstLevel5.Items[j].Value == lstDesignation.Items[i].Value)
                            {
                                cnt = 1;
                            }
                        }
                        if (cnt == 0)
                        {
                            lstLevel5.Items.Add(lstDesignation.Items[i]);
                            // Included by Bindeswari on 02-Jul-2014.
                            lstDesignation.Items.Remove(lstDesignation.Items[i]);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Duplicate Designation can not be Added.');</script>", false);
                        }
                    }
                }
            }  
        }

        protected void btn5thRemove_Click(object sender, EventArgs e)
        {
            for (int i = lstLevel5.Items.Count - 1; i >= 0; i--)
            {
                if (lstLevel5.Items[i].Selected)
                {
                    // Included by Bindeswari on 02-Jul-2014.
                    lstDesignation.Items.Add(lstLevel5.Items[i]);
                    // End
                    lstLevel5.Items.Remove(lstLevel5.Items[i]);
                }
            }
        }

        protected void btn6thAdd_Click(object sender, EventArgs e)
        {
            if (lstDesignation.GetSelectedIndices().Count() == 0)
            {
                ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Select Designation.');</script>", false);
            }
            else
            {
                for (int i = lstDesignation.Items.Count - 1; i >= 0; i--)
                {
                    int cnt = 0;
                    if (lstDesignation.Items[i].Selected)
                    {
                        for (int j = lstLevel6.Items.Count - 1; j >= 0; j--)
                        {
                            if (lstLevel6.Items[j].Value == lstDesignation.Items[i].Value)
                            {
                                cnt = 1;
                            }
                        }
                        if (cnt == 0)
                        {
                            lstLevel6.Items.Add(lstDesignation.Items[i]);
                            // Included by Bindeswari on 02-Jul-2014.
                            lstDesignation.Items.Remove(lstDesignation.Items[i]);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btn1stAdd, GetType(), "", "<script>alert('Duplicate Designation can not be Added.');</script>", false);
                        }
                    }
                }
            } 
        }

        protected void btn6thRemove_Click(object sender, EventArgs e)
        {
            for (int i = lstLevel6.Items.Count - 1; i >= 0; i--)
            {
                if (lstLevel6.Items[i].Selected)
                {
                    // Included by Bindeswari on 02-Jul-2014.
                    lstDesignation.Items.Add(lstLevel6.Items[i]);
                    // End
                    lstLevel6.Items.Remove(lstLevel6.Items[i]);
                }
            }
        }

       

    }
