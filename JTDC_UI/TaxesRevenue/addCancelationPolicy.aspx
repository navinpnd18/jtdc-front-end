<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addCancelationPolicy" CodeFile="addCancelationPolicy.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Add Cancellation Policy";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Booking Category</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlBookingCategory" runat="server" CssClass="form-control"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlBookingCategory_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>
    </div>
    <div class="table-responsive">
        <table class="table table-bordered table-responsive table-striped">
            <thead>
                <tr>
                    <th width="20%">
                        Before Days
                    </th>
                    <th width="20%">
                        Deduction(in %)
                    </th>
                    <th width="40%">
                        Description
                    </th>
                    <th width="10%">
                    </th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>
                        <asp:DropDownList ID="ddlBeforeDays" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">1</asp:ListItem>
                            <asp:ListItem Value="2">2</asp:ListItem>
                            <asp:ListItem Value="3">3</asp:ListItem>
                            <asp:ListItem Value="4">4</asp:ListItem>
                            <asp:ListItem Value="5">5</asp:ListItem>
                            <asp:ListItem Value="6">6</asp:ListItem>
                            <asp:ListItem Value="7">7</asp:ListItem>
                            <asp:ListItem Value="10">10</asp:ListItem>
                            <asp:ListItem Value="15">15</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:TextBox ID="txtDeduction" CssClass="form-control" runat="server" onFocus="if(this.value == '0.00') {this.value = '';}"
                            MaxLength="2" Text="0.00"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="txtDiscountInPerE" runat="server" TargetControlID="txtDeduction"
                            FilterType="Numbers,Custom" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                    <td>
                        <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server" TextMode="MultiLine"
                            Rows="3" MaxLength="400"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtDescription"
                            FilterType="Numbers,Custom,UppercaseLetters,LowercaseLetters" ValidChars=";.,'\/ ">
                        </cc1:FilteredTextBoxExtender>
                        <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                    </td>
                    <td colspan="11" align="right">
                        <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                            onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                            </i></a>
                        <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                            Style="display: none;" OnClick="btnAddmore_Click" />
                        <asp:HiddenField ID="hdnDetailID" runat="server" Value="0" />
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div class="table-responsive">
        <asp:GridView ID="grvCancell" runat="server" class="table table-bordered table-condensed table-striped"
            AutoGenerateColumns="false" OnRowUpdating="grvCancell_RowUpdating" OnRowDeleting="grvCancell_RowDeleting"
            DataKeyNames="CancellID">
            <RowStyle CssClass="gridrow" />
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="BeforeDays" HeaderText="Before Days" />
                <asp:BoundField DataField="Deduction" HeaderText="Deduction in (%)" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                            OnClientClick="return confirm('Are you sure you want to edit ?')" CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                            OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                        </asp:LinkButton>
                        <asp:HiddenField ID="hdnBeforeDays" runat="server" Value='<%#Eval("BeforeDays") %>' />
                        <asp:HiddenField ID="hdnDeduction" runat="server" Value='<%#Eval("Deduction") %>' />
                        <asp:HiddenField ID="hdnDescription" runat="server" Value='<%#Eval("Description") %>' />
                        <asp:HiddenField ID="hdnCancellPolicyID" runat="server" Value='<%#Eval("CancellID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <div style="padding-top: 10px;">
        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
            TabIndex="16" OnClick="btnSubmit_Click" />
        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
            TabIndex="17" onclick="btnReset_Click" />
    </div>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

        });
        function pageLoad() {
            $("#mainContent_txtDescription").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDescription'), 400, 'Span2');

            $("#mainContent_txtDeduction").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlBookingCategory', 'Booking Category')) {
                    return false;
                };
                var rowscount = $(".gridrow").length;
                if (rowscount == "0") {
                    alert("Please click on Add More button first!");
                    $("#mainContent_ancAddMore").focus();
                    return false;
                }
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }
            });

            $("#mainContent_btnAddmore").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlBeforeDays', 'Before Days')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDeduction', 'Deduction(in %)')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDeduction')) {
                    return false;
                };
                if ($("#mainContent_txtDeduction").val() == '0.00') {
                    alert('Deduction(in %) can not be zero');
                    $("#mainContent_txtDeduction").focus();
                    return false;
                }
                if (!BlankTextBox('mainContent_txtDescription', 'Description')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDescription')) {
                    return false;
                };
            });
        }

    </script>
</asp:Content>
