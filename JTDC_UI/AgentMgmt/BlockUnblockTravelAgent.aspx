<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="BlockUnblockTravelAgent.aspx.cs" Inherits="JTDC_UI.AgentMgmt.BlockUnblockTravelAgent" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
            <div class="table-responsive">
              <div class="addTable">
                
                <div class="form-horizontal">
					<div class="form-group">
                        <label class="col-lg-1 col-sm-2">Agent Name</label>
                        <div class="col-md-4 col-sm-6">
                             <asp:DropDownList ID="ddlAgentName" runat="server">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                        <asp:ListItem Value="1">Mahavir Agent Pvt. Ltd.</asp:ListItem>
                        </asp:DropDownList>
                      <span class="requireed"> *</span>
                        </div>
                        </div>
                    <div class="form-group">
                    <label class="col-lg-1 col-sm-2">Remarks</label>
                    <div class="col-md-4 col-sm-6">
                        <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="lblchar" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed)
                    </div>
                    </div>
                    <div class="form-group">
                    <div class="col-sm-6 col-md-offset-1 col-sm-offset-2">
                       <asp:Button ID="Block" cssClass="btn btn-success btn-sm" runat="server" Text="Block" />
                      <asp:Button ID="Reset" cssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
                    </div>
                    </div>
				</div>
                
              </div>
            </div>
</asp:Content>
