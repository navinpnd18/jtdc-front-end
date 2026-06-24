<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="ConfigureHotelTariff.aspx.cs" Inherits="ConfigureHotelTariff" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
      <head runat="server">
    </head>
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Configure Hotel Tariff"
    </script>
    <style type="text/css">
        .divWaiting {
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
    <asp:UpdatePanel ID="udpRoomType" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <h4>Hotel Tariffs Information</h4>
            <div class="addTable">
                <div class="form-horizontal">
                    <%--    <div class="well well-sm custom_color">	--%>
                    <div class="row">
                        <div class="col-sm-9 col-xs-12">
                            <div class="form-group">
                                <label class="col-lg-3 col-sm-4">
                                    Hotel Name</label>
                                <div class="col-lg-4 col-sm-6">
                                    <asp:DropDownList ID="ddHotelName" runat="server" CssClass="form-control" TabIndex="1"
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
                                    <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" TabIndex="2"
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
                                    <asp:TextBox ID="txtNoOfRooms" CssClass="form-control" runat="server" TabIndex="3"
                                        MaxLength="2" Style="text-align: right;"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="txtNoOfRoomsFilteredtextboxextender" runat="server"
                                        Enabled="True" FilterMode="ValidChars" FilterType="Numbers" TargetControlID="txtNoOfRooms"
                                        ValidChars="0123456789" />
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-lg-1 col-sm-1 pdl-10">
                                    <asp:Button ID="btnRoomDetails" CssClass="btn btn-success btn-sm" runat="server"
                                        Text="Add Room Details" TabIndex="4" OnClick="btnRoomDetails_Click" /></label>
                            </div>
                            <div class="form-group">
                                <label class="col-lg-3 col-sm-4">
                                    Price Per Day</label>
                                <div class="col-lg-4 col-sm-6">
                                    <asp:TextBox ID="txtPricePerDay" CssClass="form-control" runat="server" TabIndex="5"
                                        MaxLength="9" onFocus="if(this.value == '0. 00') {this.value = '';}" Style="text-align: right;"
                                        Text="0.00"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="txtPricePerDayFilteredTextBoxExtender" runat="server"
                                        Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtPricePerDay"
                                        ValidChars="0123456789." />
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                            <div id="divExtraPerson" runat="server">
                                <div class="form-group">
                                    <label class="col-lg-3 col-sm-4">
                                        Extra Person Rate</label>
                                    <div class="col-lg-4 col-sm-6">
                                        <asp:TextBox ID="txtExtraPersonRate" CssClass="form-control" runat="server" TabIndex="6"
                                            MaxLength="9" onFocus="if(this.value == '0.00') {this.value = '';}" Style="text-align: right;"
                                            Text="0.00"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="txtExtraPersonRateFilteredtextboxextender" runat="server"
                                            Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtExtraPersonRate"
                                            ValidChars="0123456789." />
                                        <span class="requireed">*</span>
                                    </div>
                                </div>
                            </div>
                            <div id="divEffectiveDate" runat="server">
                                <div class="form-group">
                                    <label class="col-lg-3 col-sm-4">
                                        Effective Date</label>
                                    <div class="col-lg-4 col-sm-6">
                                        <asp:TextBox ID="txtEffectiveDate" CssClass="form-control" runat="server" TabIndex="7"
                                            Style="text-align: right;" onFocus="if(this.value == ' ') {this.value = '';}"></asp:TextBox>
                                        <cc1:CalendarExtender ID="txtEffectiveDateCalExtender" runat="server" TargetControlID="txtEffectiveDate" Format="dd-MMM-yyyy"/>
                                        <span class="requireed">*</span>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group">
                                <div class="col-lg-offset-3 col-sm-offset-4 col-lg-4 col-sm-6">
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                        TabIndex="7" OnClick="btnSubmit_Click" />
                                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                        TabIndex="8" OnClick="btnReset_Click" OnClientClick="return Reset();" />
                                    <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                                    <asp:HiddenField ID="hdnExtraPerson" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="col-lg-4 col-sm-4 col-xs-12 col-lg-offset-2 col-sm-offset-1">
                            <div class="table-responsive">
                                <asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                    TabIndex="9" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdRoomDetails_RowDataBound"
                                    Style="margin-bottom: 0px;">
                                    <Columns>
                                        <asp:BoundField HeaderText="Sl #">
                                            <HeaderStyle Width="55px" />
                                            <ItemStyle Width="55px" />
                                        </asp:BoundField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Room Details
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRoomNo" runat="server" Text='<%# Eval("RoomNo") %>' MaxLength="10"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="txtExtraPersonRateFilteredtextboxextender" runat="server"
                                                    Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers,LowercaseLetters,UppercaseLetters"
                                                    TargetControlID="txtRoomNo" ValidChars="" />
                                                <asp:HiddenField ID="hdnRoomID" runat="server" Value='<%# Eval("RoomID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                            No Records Found.
                                        </div>
                                    </EmptyDataTemplate>
                                    <HeaderStyle Font-Bold="True" />
                                    <PagerStyle CssClass="paging" />
                                </asp:GridView>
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
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpRoomType"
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
            $("#mainContent_txtPricePerDay").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $("#mainContent_txtExtraPersonRate").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $("#mainContent_btnRoomDetails").click(function (e) {
                if (!ValidateDropdown('mainContent_ddHotelName', 'Hotel Name')) {
                    return false;
                };

                if (!ValidateDropdown('mainContent_ddlRoomType', 'Room Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtNoOfRooms', 'No. Of Rooms Available')) {
                    return false;
                };
                if ($("#mainContent_txtNoOfRooms").val() == '0') {
                    alert('No. Of Rooms Available can not be zero');
                    $("#mainContent_txtNoOfRooms").focus();
                    return false;
                }
            });
            $("#mainContent_btnSubmit").click(function (e) {

                if (!ValidateDropdown('mainContent_ddHotelName', 'Hotel Name')) {
                    return false;
                };

                if (!ValidateDropdown('mainContent_ddlRoomType', 'Room Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtNoOfRooms', 'No. Of Rooms Available')) {
                    return false;
                };

                if (!BlankTextBox('mainContent_txtPricePerDay', 'Price Per Day')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtEffectiveDate', 'Effective Date.')) {
                    return false;
                };
                if ($("#mainContent_txtPricePerDay").val() == '0.00') {
                    alert('Price Per Day can not be zero');
                    $("#mainContent_txtPricePerDay").focus();
                    return false;
                }
                if ($("#mainContent_txtPricePerDay").val() == '0') {
                    alert('Price Per Day can not be zero');
                    $("#mainContent_txtPricePerDay").focus();
                    return false;
                }
                if (document.getElementById('mainContent_hdnId').value == "1") {
                    if (!BlankTextBox('mainContent_txtExtraPersonRate', 'Extra Person Rate')) {
                        return false;
                    };
                    if ($("#mainContent_txtExtraPersonRate").val() == '0.00') {
                        alert('Extra Person Rate can not be zero');
                        $("#mainContent_txtExtraPersonRate").focus();
                        return false;
                    }
                    if ($("#mainContent_txtExtraPersonRate").val() == '0') {
                        alert('Extra Person Rate can not be zero');
                        $("#mainContent_txtExtraPersonRate").focus();
                        return false;
                    }
                };
                var Status = true;
                $("#grdRoomDetails tr").each(function () {
                    if ($.trim($(('[id*= txtRoomNo]'), $(this).closest('tr')).val()) == "") {
                        alert('Room Details cannot be blank');
                        $(('[id*= txtRoomNo]'), $(this).closest('tr')).focus();
                        Status = false;
                        return false;
                    }
                });
                //                if (Status == false) {
                //                    return false;
                //                };
                var GridRows = $("[id*=grdRoomDetails] td").closest("tr").length;
                var TotalRooms = $("#mainContent_txtNoOfRooms").val();
                if (parseInt(GridRows) != parseInt(TotalRooms)) {
                    alert('Room details should be equal to No. of Rooms Available');
                    $("#mainContent_txtNoOfRooms").focus();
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

        function Reset() {
            if (document.getElementById('mainContent_hdnId').value == "0") {
                if (!confirm('Are you sure you want to Reset?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if (document.getElementById('mainContent_hdnId').value != "0") {
                if (!confirm('Are you sure you want to Cancel?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        }
    </script>
</asp:Content>
