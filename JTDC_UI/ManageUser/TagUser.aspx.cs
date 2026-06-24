#region Page Info
//**********************************************************************************************
// File Name             : TagUser.aspx
// Description           : This page used to tag entity
// Created by            :  Subhashree Chinaray
// Created on            :  22/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_MU_TAG_USER
// **********************************************************************************************'*****************
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ManageUserSVC;


  public partial class TagUser : System.Web.UI.Page
    {
        List<ManageUserE> lst=new List<ManageUserE>();
        ManageUserE objmng = new ManageUserE();
        string result, message;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillEntityType();
                FillUser();
            }
        }

        protected void FillEntityType()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "E";
                list = proxy.GetList(objmng);
            }
            ddlEntityType.DataSource = list;
            ddlEntityType.DataValueField = "intEntityTypeID";
            ddlEntityType.DataTextField = "vchEntityType";
            ddlEntityType.DataBind();
            ddlEntityType.Items.Insert(0, new ListItem("--Select--", "0"));
        }


        protected void FillEntityHotel()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "P";
                objmng.intEntityTypeID =1;
                list = proxy.GetList(objmng);
            }
            ddlEntity.DataSource = list;
            ddlEntity.DataValueField = "intPropertyID";
            ddlEntity.DataTextField = "vchUnitName";
            ddlEntity.DataBind();
            ddlEntity.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        protected void FillEntityAgent()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "P";
                objmng.intEntityTypeID = 2;
                list = proxy.GetList(objmng);
            }
            ddlEntity.DataSource = list;
            ddlEntity.DataValueField = "intAgentID";
            ddlEntity.DataTextField = "vchAgentName";
            ddlEntity.DataBind();
            ddlEntity.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        protected void FillEntityTIC()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "P";
                objmng.intEntityTypeID = 3;
                list = proxy.GetList(objmng);
            }
            ddlEntity.DataSource = list;
            ddlEntity.DataValueField = "intTICId";
            ddlEntity.DataTextField = "vchOfcName";
            ddlEntity.DataBind();
            ddlEntity.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        protected void FillEntityTransporter()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "P";
                objmng.intEntityTypeID = 4;
                list = proxy.GetList(objmng);
            }
            ddlEntity.DataSource = list;
            ddlEntity.DataValueField = "intTransporterId";
            ddlEntity.DataTextField = "vchTransporterName";
            ddlEntity.DataBind();
            ddlEntity.Items.Insert(0, new ListItem("--Select--", "0"));
        }

       
        protected void ddlEntityType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlEntityType.SelectedValue == "1")
            {
                FillUser();
                FillEntityHotel();
            }
            else if (ddlEntityType.SelectedValue == "2")
            {
                FillUser();
                FillEntityAgent();
            }
            else if (ddlEntityType.SelectedValue == "3")
            {
                FillUser();
                FillEntityTIC();
            }
            else if (ddlEntityType.SelectedValue == "4")
            {
                FillUser();
                FillEntityTransporter();
            }
            else
            {
                FillUser();

            }
            lslTaggingUser.Items.Clear();
            
        }



        protected void FillUser()
        {

            List<ManageUserE> list = new List<ManageUserE>();

            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                objmng.Action = "U";
                if (ddlEntityType.SelectedValue =="1")
                {
                    objmng.intLevelDetailId = 90;
                }
                else if (ddlEntityType.SelectedValue == "2")
                {
                    objmng.intLevelDetailId = 83;
                }
                else if (ddlEntityType.SelectedValue == "3")
                {
                    objmng.intLevelDetailId = 84;
                }
                else if (ddlEntityType.SelectedValue == "4")
                {
                    objmng.intLevelDetailId = 85;
                }
                else
                {
                    objmng.intLevelDetailId = 0;
                }

                list = proxy.GetList(objmng);
            }
            lstUser.DataSource = list;
            lstUser.DataValueField = "intUserId";
            lstUser.DataTextField = "vchUserName";
            lstUser.DataBind();

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (lstUser.GetSelectedIndices().Count() == 0)
            {
                ScriptManager.RegisterStartupScript(btnAdd, GetType(), "", "<script>alert('Select User.');</script>", false);
            }
            else
            {
                for (int i = lstUser.Items.Count - 1; i >= 0; i--)
                {
                    int cnt = 0;
                    if (lstUser.Items[i].Selected)
                    {
                        for (int j = lslTaggingUser.Items.Count - 1; j >= 0; j--)
                        {
                            if (lslTaggingUser.Items[j].Value == lstUser.Items[i].Value)
                            {
                                cnt = 1;
                            }
                        }
                        if (cnt == 0)
                        {
                            if (lslTaggingUser.Items.Count < 1)
                            {
                                lslTaggingUser.Items.Add(lstUser.Items[i]);
                                // Included by Bindeswari on 02-Jul-2014.
                                lstUser.Items.Remove(lstUser.Items[i]);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(btnAdd, GetType(), "", "<script>alert('Only one user can be added !');</script>", false);
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(btnAdd, GetType(), "", "<script>alert('Duplicate User can not be Added.');</script>", false);
                        }
                    }
                }
            }
        }

        protected void btnRemove_Click(object sender, EventArgs e)
        {

            if (lslTaggingUser.GetSelectedIndices().Count() == 0)
            {
                ScriptManager.RegisterStartupScript(btnRemove, GetType(), "", "<script>alert('Select User.');</script>", false);
            }
            else
            {
                for (int i = lslTaggingUser.Items.Count - 1; i >= 0; i--)
                {
                    if (lslTaggingUser.Items[i].Selected)
                    {
                        // Included by Bindeswari on 02-Jul-2014.
                        lstUser.Items.Add(lslTaggingUser.Items[i]);
                        // End
                        lslTaggingUser.Items.Remove(lslTaggingUser.Items[i]);

                    }
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            ManageAuthority();
        }
        private void ManageAuthority()
        {
            try
            {


                 if (ddlEntityType.SelectedValue == "0")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Select EntityType !');", true);
                    ddlEntityType.Focus();
                }
                else if (ddlEntity.SelectedValue == "0")
                {

                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Select Entity !');", true);
                    ddlEntity.Focus();

                }
                

                else if (lslTaggingUser.Items.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Please Add User !');", true);
                    lslTaggingUser.Focus();
                }
                else if (lslTaggingUser.Items.Count >= 2)
                {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Success", "alert('Only one user can be added !');", true);
                    lslTaggingUser.Focus();
                }
                else
                {


                    objmng.Action = "T";
                    objmng.intEntityTypeID = Convert.ToInt32(ddlEntityType.SelectedValue);
                    objmng.intEntityID = Convert.ToInt32(ddlEntity.SelectedValue);
                   
                    
                    for (int i = 0; i < lslTaggingUser.Items.Count ; i++)
                    {
                        lst.Add(new ManageUserE
                        {
                            intUserId = Convert.ToInt32(lslTaggingUser.Items[i].Value),
                            vchUserName = lslTaggingUser.Items[i].Text
                        });
                    }

                    objmng.TaggingUser = lst;


                        objmng.CreatedBy = Convert.ToInt32(Session["UserId"]);
                    using (ManageUserBalClient clientobj = new ManageUserBalClient())
                    {
                        result = clientobj.ManageUser(objmng);

                    }
                    message = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(result));
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Click", "alert('" + message + "');window.location='ViewTagUser.aspx?linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PageIndex=" + Request.QueryString["PageIndex"] + "';", true);
                }
            }
            catch (Exception ex)
            {
                string method = ex.StackTrace;


                throw new Exception(ex.Message);
            }
            finally
            {
                objmng = null;

            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Success", "window.location.href='TagUser.aspx?linkm=" + Request.QueryString["linkm"] + "&linkn=" + Request.QueryString["linkn"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "';", true);
        }

        protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillTagList();
        }

        public void FillTagList()
        {

            objmng.Action = "V";
            objmng.intEntityTypeID =Convert.ToInt32(ddlEntityType.SelectedValue);
            objmng.intEntityID = Convert.ToInt32(ddlEntity.SelectedValue);
            using (ManageUserBalClient proxy = new ManageUserBalClient())
            {
                lst = proxy.GetList(objmng);
            }
            lslTaggingUser.DataSource = lst;
            lslTaggingUser.DataValueField = "intUserId";
            lslTaggingUser.DataTextField = "vchUserName";
            lslTaggingUser.DataBind();
            for (int i = 0; i < lstUser.Items.Count; i++)
            {
                for (int j = 0; j < lslTaggingUser.Items.Count; j++)
                {
                    if (lstUser.Items[i].ToString().Contains(lslTaggingUser.Items[j].ToString()))
                        lstUser.Items.RemoveAt(i);
                }
            }
        }
       
    }
