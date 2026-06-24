<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="HotelManagement_BlockHotelRooms" CodeFile="BlockHotelRooms.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Block Hotel Rooms"
    </script>
    <style type="text/css">
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
    <%-- <h4>
        Hotel Tariffs Information</h4>--%>
    <div class="addTable">
        <div class="form-horizontal">
            <%-- <div class="well well-sm custom_color">	--%>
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
                            No. of Rooms Available</label>
                        <div class="col-lg-4 col-sm-6">
                            <asp:Label ID="lblNoofRooms" runat="server" Style="text-align: right;"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-3 col-sm-4">
                            Block From Date</label>
                        <div class="col-lg-4 col-sm-6">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtBlockFrmDate" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy" OnTextChanged="txtBlockFrmDate_TextChanged" AutoPostBack="true"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-3 col-sm-4">
                            Block To Date</label>
                        <div class="col-lg-4 col-sm-6">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtBlockToDate" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy" OnTextChanged="txtBlockToDate_TextChanged" AutoPostBack="true"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-3 col-sm-4">
                            Block Rooms</label>
                        <div class="col-lg-4 col-sm-6">
                            <asp:TextBox ID="txtBlockRooms" CssClass="form-control" runat="server" TabIndex="6"
                                MaxLength="2" onFocus="if(this.value == '0') {this.value = '';}" Style="text-align: right;"
                                Text="0"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="txtPricePerDayFilteredTextBoxExtender" runat="server"
                                Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtBlockRooms"
                                ValidChars="0123456789" />
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-3 col-sm-4">
                            Remarks</label>
                        <div class="col-lg-4 col-sm-6">
                            <asp:TextBox class="form-control" ID="txtRemarks" runat="server" Rows="3" TextMode="MultiLine"
                                TabIndex="10"></asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtRemarks"
                                ValidChars=" .,-">
                            </cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                            <asp:HiddenField ID="hdnRemainChar" runat="server" />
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
    </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpProperty"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        function pageLoad() {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $("#mainContent_txtRemarks").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 400, 'Span2');

            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddHotelName', 'Hotel Name')) {
                    return false;
                };

                if (!ValidateDropdown('mainContent_ddlRoomType', 'Room Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtBlockFrmDate', 'Block From Date')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtBlockToDate', 'Block To Date')) {
                    return false;
                };
                if (!CompareDateRange('mainContent_txtBlockFrmDate', 'mainContent_txtBlockToDate', 'Block From Date', 'Block To Date')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtBlockRooms', 'Block Rooms')) {
                    return false;
                };

//                                if ($("#mainContent_txtBlockRooms").val() == '0') {
//                                    alert('Block Rooms can not be zero');
//                                    $("#mainContent_txtBlockRooms").focus();
//                                    return false;
//                                }
                if (parseInt($("#mainContent_txtBlockRooms").val()) > parseInt($("#mainContent_lblNoofRooms").text())) {
                    alert('Block Rooms can not be greater than Rooms Available');
                    $("#mainContent_txtBlockRooms").focus();
                    return false;
                }
                if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                    return false;
                };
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

            $("#mainContent_btnReset").click(function (e) {

                return ConfirmAction('<%=btnReset.ClientID%>')
            });

        }

    </script>
</asp:Content>
