<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="AssignStaff.aspx.cs" Inherits="JTDC_UI.HotelMng.AssigneStaff" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    indicate = true;
    MasterTitle="Assign Staff"
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
            <div class="table-responsive">
              <div class="addTable">
         <div class="form-horizontal">
        <h4 class="sml_hdng">
                    Property Information</h4>
                <div class="well well-sm custom_color">
                      <div class="form-group">  
                        <label class="col-sm-2 control-label no-padding-right" for="ddlPropertyType">
                                     Property Type</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>                                    
                                  <asp:DropDownList ID="ddlPropertyType" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                             <asp:ListItem Value="1">Self Run Hotel</asp:ListItem>
                              <asp:ListItem Value="2">Out Source Hotel</asp:ListItem>
                              <asp:ListItem Value="3">Sound and Light</asp:ListItem>
                               <asp:ListItem Value="4">Rope Way</asp:ListItem>
                            </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </div>                                  
                                        <label class="col-sm-2 control-label no-padding-right" for="ddlPropertyName">
                                            Property Name</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:DropDownList ID="ddlPropertyName" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                             <asp:ListItem Value="1">Radission Blue Hotel</asp:ListItem>
                              <asp:ListItem Value="2">The Sonnet</asp:ListItem>
                              <asp:ListItem Value="3">Rahim Sounds Ltd.</asp:ListItem>
                               <asp:ListItem Value="4">Manish Developer Pvt. Ltd.</asp:ListItem>
                            </asp:DropDownList>
                                            <span class="requireed">*</span>
                                        </div>                                                                                
                                    </div>
                                </div>

<div class="table-responsive">
     <h4 class="sml_hdng">
                    Staff Information</h4>
                <div class="well well-sm custom_color">
              <table class="table table-striped table-bordered table-hover">
                <thead>
                  <tr>                   
                    <th>Staff Name</th>
                    <th>Designation</th>
                    <th>Job Role</th>             
                    <th width="80" class="noPrint">Add More</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>                  
                    <td>
                        <asp:TextBox ID="TextBox7" CssClass="form-control" runat="server"></asp:TextBox></td>
                    <td>
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                       <asp:ListItem Value="0">-Select-</asp:ListItem>
                       <asp:ListItem Value="1">Manager</asp:ListItem>
                       <asp:ListItem Value="2">Receptionist</asp:ListItem>                       
                        </asp:DropDownList>
                    </td>                   
                    <td> <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="Label1" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed)</td>                   
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="AssignStaff.aspx" title="Edit"> <i class="fa fa-plus"></i> </a> </td>
                  </tr>
                </tbody>
              </table>
              </div>
            </div>
                   <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            OnClientClick="return ValidationControl();" TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
				</div>
              </div>
            </div>
</asp:Content>