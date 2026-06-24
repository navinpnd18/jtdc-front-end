<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="TagHotelRooms.aspx.cs" Inherits="TagHotelRooms" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Tag Hotel Rooms" 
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
    <asp:UpdatePanel ID="udpRoomType" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Hotel Name</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:DropDownList ID="ddHotelName" runat="server" CssClass="form-control" TabIndex="5"
                                OnSelectedIndexChanged="ddHotelName_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>
            <div class="clearfix">
            </div>
            <div id="viewTable" class="table-responsive">
                <asp:GridView ID="grdTag" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-striped table-responsive"
                    DataKeyNames="HotelRoomConfigID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdTag_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                            ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkSelectAll" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                            </ItemTemplate>
                            <HeaderStyle Width="35px" />
                            <ItemStyle Width="35px" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="55px" />
                            <ItemStyle Width="55px" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Room Type" DataField="RoomType"></asp:BoundField>
                        <asp:TemplateField HeaderText="No. Of Person Allowed">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNoOfPersonAllowed" runat="server" Text='<%# Eval("NoOfPersonAllowed") %>'
                                    MaxLength="2"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                                    FilterType="Numbers" TargetControlID="txtNoOfPersonAllowed" ValidChars="">
                                </cc1:FilteredTextBoxExtender>
                                <asp:HiddenField ID="hdnConfigDetailID" runat="server" Value='<%# Eval("HotelRoomConfigDetailID") %>' />
                                <asp:HiddenField ID="hdnRoomConfigID" runat="server" Value='<%# Eval("HotelRoomConfigID") %>' />
                                <asp:HiddenField ID="hdnExtraPeson" runat="server" Value='<%# Eval("ExtraPeson") %>' />
                                <asp:HiddenField ID="hdnExtraBedAvailable" runat="server" Value='<%# Eval("ExtraBedAvailable") %>' />
                                <asp:HiddenField ID="hdnStatus" runat="server" Value='<%# Eval("Status") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Extra Person">
                            <ItemTemplate>
                                <div class="form-horizontal">
                                    <div class="form-group">
                                        <asp:RadioButtonList ID="rbnExtraPerson" runat="server" RepeatDirection="Horizontal"
                                            OnSelectedIndexChanged="rbnExtraPerson_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Value="1">Yes</asp:ListItem>
                                            <asp:ListItem Value="2" Selected="True">No</asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:TextBox ID="txtNoOfExtraPersonAllowed" runat="server" Text='<%# Eval("NoOfExtraPerson") %>'
                                            MaxLength="2" Visible="false"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender50" runat="server" Enabled="True"
                                            FilterType="Numbers" TargetControlID="txtNoOfExtraPersonAllowed" ValidChars="">
                                        </cc1:FilteredTextBoxExtender>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Extra Bed">
                            <ItemTemplate>
                                <asp:RadioButtonList ID="rbnExtraBed" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                    <asp:ListItem Value="2" Selected="True">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                            No Records Found.
                        </div>
                    </EmptyDataTemplate>
                    <HeaderStyle Font-Bold="True" />
                </asp:GridView>
            </div>
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-success btn-sm"
                Visible="false" OnClick="btnSubmit_Click" />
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

        Sys.Application.add_load(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            $("#mainContent_grdTag_chkSelectAll").change(function () {
                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }

            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                debugger;
                var totChecked;
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });
            $("#mainContent_btnSubmit").click(function (e) {
                var Status = true;
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Submit');
                    e.preventDefault();
                    return;
                }
                $("#mainContent_grdTag tr").each(function () {
                    if ($(this).find("input[id*=chkSelectSingle]").is(':checked')) {
                        var Person = $(('[id*= txtNoOfPersonAllowed]'), $(this).closest('tr')).val();
                        if (Person == 0) {
                            alert('No. Of Person Allowed Can not be zero !');
                            $(('[id*= txtNoOfPersonAllowed]'), $(this).closest('tr')).focus();
                            e.preventDefault();
                            Status = false;
                            return false;
                        }
                    }
                });
                if (Status == true) {
                    if (!confirm('Are you sure you want to Submit?')) {
                        return false;
                    }
                    else {
                        return true;
                    }
                }
            });
        });
    </script>
</asp:Content>
