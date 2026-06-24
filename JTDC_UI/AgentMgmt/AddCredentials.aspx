<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="AddCredentials.aspx.cs" Inherits="JTDC_UI.AgentMgmt.AddCredentials" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="srvc_hdr_nav pull-right">
            <a href="AgentMaster.aspx" class="btn btn-info btn-sm">Register Profile</a>
            <a href="ManageAgentProfile.aspx" class="btn btn-info btn-sm">Manage Profile</a>
             <a href="AddCredentials.aspx" class="btn btn-info btn-sm active">Credential</a>
              <a href="BlockUnblockTAView.aspx" class="btn btn-info btn-sm">Block/Unblock</a>
             <a href="ExpiryAlert.aspx" class="btn btn-info btn-sm">Expiry Alert</a>
			</div>
            <div class="clearfix"></div>
            <!-- PAGE CONTENT BEGINS -->
            <div class="top_tab_container">
            <a href="AddCredentials.aspx" class="btn btn-info active">Add</a></div>           
            <div id="loadComponents"></div>
            <div class="hr hrLine"> </div>
            <div class="table-responsive">
            <div class="form-horizontal">
             <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                            Agent Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlAgentName" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                        <asp:ListItem Value="1">Mahavir Agent Pvt. Ltd.</asp:ListItem>
                        </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>                       
                    </div>
                     <div class="form-group">
                     <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Description</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="TextBox2" runat="server" TextMode="MultiLine"
                                TabIndex="12"></asp:TextBox>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                            <asp:HiddenField ID="hdnRemainChar" runat="server" />
                        </div>
                        </div>
                        </div>
          <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Send"
                             TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
            </div>
</asp:Content>
