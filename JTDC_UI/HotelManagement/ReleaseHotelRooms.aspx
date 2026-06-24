<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="HotelManagement_ReleaseHotelRooms" CodeFile="ReleaseHotelRooms.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Release Hotel Rooms"
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="addTable">
        <div class="form-horizontal">
            <%--    <div class="well well-sm custom_color">	--%>
            <div class="row">
                <div class="col-sm-9 col-xs-12">
                    <div class="form-group">
                        <label class="col-lg-3 col-sm-4">
                            Hotel Name</label>
                        <div class="col-lg-4 col-sm-6">
                            <asp:DropDownList ID="ddHotelName" runat="server" CssClass="form-control" TabIndex="5"
                                AutoPostBack="True" OnSelectedIndexChanged="ddHotelName_SelectedIndexChanged">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-3 col-sm-4">
                            Room Type</label>
                        <div class="col-lg-4 col-sm-6">
                            <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" TabIndex="5"
                                AutoPostBack="True" OnSelectedIndexChanged="ddlRoomType_SelectedIndexChanged">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-3 col-sm-4">
                            Block Rooms</label>
                        <div class="col-lg-4 col-sm-6">
                            <asp:Label ID="lblBlockRooms" runat="server" Style="text-align: right;"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-3 col-sm-4">
                            Relase Date</label>
                        <div class="col-lg-4 col-sm-6">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtReleaseDate" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-3 col-sm-4">
                            Relase Rooms</label>
                        <div class="col-lg-4 col-sm-6">
                            <asp:TextBox ID="txtReleaseRooms" CssClass="form-control" runat="server" TabIndex="6"
                                MaxLength="2" onFocus="if(this.value == '0') {this.value = '';}" Style="text-align: right;"
                                Text="0"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="txtPricePerDayFilteredTextBoxExtender" runat="server"
                                Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtReleaseRooms"
                                ValidChars="0123456789" />
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-lg-offset-3 col-sm-offset-4 col-lg-4 col-sm-6">
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                TabIndex="16" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                TabIndex="17" OnClick="btnReset_Click" />
                            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
            </div>
        </div>
        <div class="clearfix">
        </div>
    </div>
    <script type="text/javascript" language="javascript">
        function pageLoad() {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddHotelName', 'Hotel Name')) {
                    return false;
                };

                if (!ValidateDropdown('mainContent_ddlRoomType', 'Room Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtReleaseDate', 'Relase Date')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtReleaseDate', 'Relase Date')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtReleaseRooms', 'Relase Rooms')) {
                    return false;
                };
                if ($("#mainContent_txtReleaseRooms").val() == '0') {
                    alert('Relase Rooms can not be zero');
                    $("#mainContent_txtReleaseRooms").focus();
                    return false;
                }
                if (parseInt($("#mainContent_txtReleaseRooms").val()) > parseInt($("#mainContent_lblBlockRooms").text())) {
                    alert('Relase Rooms can not be greater than to Block Rooms');
                    $("#mainContent_txtReleaseRooms").focus();
                    return false;
                }
                if (document.getElementById('mainContent_hdnId').value == "0") {
                    if (!confirm('Are you sure you want to Submit?')) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
                else if (document.getElementById('mainContent_hdnId').value != "0") {
                    if (!confirm('Are you sure you want to Update?')) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            });
        }

    </script>
</asp:Content>
