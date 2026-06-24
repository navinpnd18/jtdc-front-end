<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="CommitteSetup, App_Web_committesetup.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Committe Set Up"

        $(function () {
            $('#<%=lstcmtmembers.ClientID%>').chosen({ no_results_text: 'No User Committee Members found for ' });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2">
                        Tender No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:UpdatePanel ID="U2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlTenderNo" runat="server" AutoPostBack="true" CssClass="form-control"
                                    TabIndex="5" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                                </asp:DropDownList>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="ddlTenderNo" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        Work No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddworkno" runat="server" CssClass="form-control" TabIndex="5">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        Committee Members</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:ListBox ID="lstcmtmembers" runat="server" class="form-control" SelectionMode="Multiple"
                            ToolTip="Choose Committee Members" data-placeholder="Choose Committee Members">
                            <asp:ListItem Value="1">A Yadav</asp:ListItem>
                            <asp:ListItem Value="2">B Yadav</asp:ListItem>
                            <asp:ListItem Value="3">C Yadav</asp:ListItem>
                            <asp:ListItem Value="4">D Yadav</asp:ListItem>
                            <asp:ListItem Value="5">E Yadav</asp:ListItem>
                            <asp:ListItem Value="6">F Yadav</asp:ListItem>
                            <asp:ListItem Value="7">G Yadav</asp:ListItem>
                            <asp:ListItem Value="8">H Yadav</asp:ListItem>
                            <asp:ListItem Value="9">A Lal</asp:ListItem>
                            <asp:ListItem Value="10">B Lal</asp:ListItem>
                            <asp:ListItem Value="11">C Lal</asp:ListItem>
                            <asp:ListItem Value="12">D Lal</asp:ListItem>
                            <asp:ListItem Value="13">E Lal</asp:ListItem>
                            <asp:ListItem Value="14">F Lal</asp:ListItem>
                            <asp:ListItem Value="15">G Lal</asp:ListItem>
                            <asp:ListItem Value="16">H Lal</asp:ListItem>
                        </asp:ListBox>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        Type</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddtype" runat="server" CssClass="form-control" TabIndex="5">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                            <asp:ListItem Value="1">50 % Member</asp:ListItem>
                            <asp:ListItem Value="2">All Member</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Description</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtDescription" runat="server" TextMode="MultiLine"
                            TabIndex="12" Height="80px"></asp:TextBox>
                        <div class="chrtr_lmt">
                            <small>Maximum Characters</small>
                            <asp:Label ID="lblDescription" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:UpdatePanel ID="UP1" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                    TabIndex="16" OnClick="btnSubmit_Click" />
                                <asp:HiddenField ID="hdnfldSubmit" runat="server" />
                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="17" OnClick="btnReset_Click" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnSubmit" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <script type="text/javascript" language="javascript">

                $(document).ready(function () {
                    var elem = $("#mainContent_lblDescription");
                    $("#mainContent_txtDescription").limiter(400, elem);

                });
                $("#mainContent_btnSubmit").click(function (e) {
                    if (!ValidateDropdown('mainContent_ddlTenderNo', 'Tender Number')) {
                        return false;
                    };
                    if (!ValidateDropdown('mainContent_ddworkno', 'Work No')) {
                        return false;
                    };
                    if ($('#mainContent_lstcmtmembers').val() == null) {
                        alert('Please Select Committee Members!'); return false;
                    }
                    if (!ValidateDropdown('mainContent_ddtype', 'Type')) {
                        return false;
                    };

                    if (!BlankTextBox('mainContent_txtDescription', 'Description')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtDescription')) {
                        return false;
                    };
                    if ($("#mainContent_hdnfldSubmit").val() == "") {
                        if (!confirm('Are you sure you want to Save?')) {
                            return false;
                        }
                        else {
                            return true;
                        }
                    }
                    else {
                        if (!confirm('Are you sure you want to Update?')) {
                            return false;
                        }
                        else {
                            return true;
                        }
                    }
                });

            </script>
        </div>
    </div>
</asp:Content>
