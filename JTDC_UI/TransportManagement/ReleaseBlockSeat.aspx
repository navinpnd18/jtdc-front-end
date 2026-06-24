<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ReleaseBlockSeat" CodeFile="ReleaseBlockSeat.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">  
    <script type="text/javascript" language="javascript">
        MasterTitle = "Release Block seat";
        
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <h4 class="sml_hdng">
                    Release Seat</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Route Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlRouteName" runat="server" CssClass="form-control" 
                                onselectedindexchanged="ddlRouteName_SelectedIndexChanged" AutoPostBack="true" TabIndex="1">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                            Bus Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlBusName" runat="server" CssClass="form-control" 
                            onselectedindexchanged="ddlBusName_SelectedIndexChanged" AutoPostBack="true" TabIndex="2">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                           
                            <span class="requireed">*</span>
                        </div>
                    </div>
                  
                    <div class="form-group">
                       <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Release Date</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <div class="input-group" style="width: 100%;">
                                <asp:TextBox ID="txtRelease" Style="cursor: pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                    TabIndex="3"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                            Block Seats</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:CheckBox ID="chkBox1" runat="server" TabIndex="4" />1
                            <asp:CheckBox ID="chkBox2" runat="server" TabIndex="5" />2
                            <asp:CheckBox ID="chkBox3" runat="server" TabIndex="6" />3
                            <asp:CheckBox ID="chkBox4" runat="server" TabIndex="7" />4
                            <asp:CheckBox ID="chkBox5" runat="server" TabIndex="8" />5
                            <asp:CheckBox ID="chkBox6" runat="server" TabIndex="9" />6
                            <asp:CheckBox ID="chkBox7" runat="server" TabIndex="10" />7
                            <asp:CheckBox ID="chkBox8" runat="server" TabIndex="11" />8
                            <asp:CheckBox ID="chkBox9" runat="server" TabIndex="12" />9
                            <asp:CheckBox ID="chkBox10" runat="server" TabIndex="13" />10 <span class="requireed">
                                *</span>
                        </div>
                    </div>
                    
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="14" onclick="btnSubmit_Click"/>
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="15" onclick="btnReset_Click"/>
                            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                           
                    </div>
                </div>
            </div>
        </div>
    </div>
     <script type="text/javascript" language="javascript">
        
           Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlRouteName', 'Route Name')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlBusName', 'Bus Name')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtRelease', 'Release Date')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtRelease', 'Release Date')) {
                    return false;
                };
                return Confirm();
            });
        });
         function Confirm() {
             if (document.getElementById('mainContent_hdnId').value == "0") {
                 if (!confirm('Are you sure you want to Submit?')) {
                     return false;
                 }
                 else {
                     return true;
                 }
             }
             else if (document.getElementById('mainContent_hdnId').value != "0") {
                 if (!confirm('Are you sure you want to Realese Block Seat?')) {
                     return false;
                 }
                 else {
                     return true;
                 }
             }
         }
        
         
        </script>
</asp:Content>
