using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TenderProcess;

    public partial class viewBidOpenTender : System.Web.UI.Page
    {
        Tender objTender = null;
        List<Tender> objList = null;
        public  string url="";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillTender();
                url = "createSingleBidOpenTender.aspx";
            } 
            //this.RegisterPostBackControl();
        }
        private void RegisterPostBackControl()
        {
            foreach (GridViewRow row in grdTender.Rows)
            {
                LinkButton lnkFull = row.FindControl("lbtnEdit") as LinkButton;
                ScriptManager.GetCurrent(this).RegisterPostBackControl(lnkFull);
            }
        }
        private void fillTender()
        {
            try
            {
                objTender = new Tender();
                objTender.Action = "V";
                objTender.BidType = int.Parse(rbtnTender.SelectedValue);
                objTender.TenderNo = txtTenderNo.Text.Trim();
                using (TenderBLClient proxy = new TenderBLClient())
                {
                    objList = proxy.ViewTender(objTender);
                }
                if (objList.Count > 0)
                    grdTender.DataSource = objList;
                else
                    grdTender.DataSource = null;
                grdTender.DataBind();
            }
            catch (Exception ex)
            { }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            fillTender();
            if (rbtnTender.SelectedValue == "1")
                url = "createSingleBidOpenTender.aspx";
            if (rbtnTender.SelectedValue == "2")
                url = "createTwoBidOpenTender.aspx";
            if (rbtnTender.SelectedValue == "3")
                url = "createThreeBidOpenTender.aspx";
        }
    
    }
