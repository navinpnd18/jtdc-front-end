<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="AddConfigShop.aspx.cs" Inherits="AddConfigShop" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Configure Shop"
        window.onload = function () {
            $('#mainContent_ddlShoppingComplx_chzn_anc').focus();
        }
        function pageLoad() {
            $(function () {
                $('#<%=ddlShoppingComplx.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });


            //Client side validation for Add More button click 
            $('#<%=btnAddMore.ClientID%>').click(function (e) {
                if (!ValidateDropdown('<%=ddlShoppingComplx.ClientID%>', 'Shopping Complex')) {
                    $('#mainContent_ddlShoppingComplx_chzn_anc').focus();
                    return false;
                }
                if (!BlankTextBox('<%=txtShopNo.ClientID%>', 'Shop No.')) {
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('<%=txtShopNo.ClientID%>')) {
                    return false;
                }
                if (!BlankTextBox('<%=txtArea.ClientID%>', 'Area (in Square Feet)')) {
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('<%=txtArea.ClientID%>')) {
                    return false;
                }
                if ($('#mainContent_txtArea').val().indexOf('.') > -1) {
                    var Qnty_array = $('#mainContent_txtArea').val().split(".");
                    if (Qnty_array[1].length == 0) {
                        alert('Enter valid decimal value');
                        $('#mainContent_txtArea').focus();
                        return false;
                    }
                    if (($("#mainContent_txtArea").val()).match(/\./g).length > 1)
                    {
                        alert('Enter valid decimal value');
                        $('#mainContent_txtArea').focus();
                        return false;
                    }
                    if (Qnty_array[1].length > 2) {
                        alert('Maximum 2 digits are allowed after decimal point');
                        $('#mainContent_txtArea').focus();
                        return false;
                    }
                }
                if (!BlankTextBox('<%=txtFloorNo.ClientID%>', 'Floor No.')) {
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('<%=txtFloorNo.ClientID%>')) {
                    return false;
                }
                return ConfirmAction('<%=btnAddMore.ClientID%>')
            });
            //Client side validation for Submit button click
            $('#<%=btnSubmit.ClientID%>').click(function (e) {
                var cntrlId = GetFocusElement();
                if (cntrlId != '<%=btnReset.ClientID%>') {
                    if (!ValidateDropdown('<%=ddlShoppingComplx.ClientID%>', 'Shopping Complex')) {
                        $('#mainContent_ddlShoppingComplx_chzn_anc').focus();
                        return false;
                    }
                    if ($("#mainContent_grdShopDtls tr").length == 0) {
                        alert('Please add record to Submit');
                        $('#mainContent_btnAddMore').focus();
                        return false;
                    }
                    return ConfirmAction('<%=btnSubmit.ClientID%>')
                }
                else {
                    return false;
                }
            });
        }
        //Function GetFocusElement ID
        function GetFocusElement() {
            var focused = document.activeElement;
            if (!focused || focused == document.body)
                focused = null;
            else if (document.querySelector)
                focused = document.querySelector(":focus");
            if (focused)
                return focused.id;
            else
                return null;
        }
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
                    Shopping Complex</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShoppingComplx" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
                <div class="table-responsive">
                    <table border="0" cellspacing="0" cellpadding="0" class="table table-striped table-bordered table-hover">
                        <thead>
                            <tr>
                                <th>
                                    Shop No. <span class="text-danger">*</span>
                                </th>
                                <th>
                                    Area (in Square Feet) <span class="text-danger">*</span>
                                </th>
                                <th>
                                    Floor No. <span class="text-danger">*</span>
                                </th>
                                <th width="200" class="noPrint">
                                    &nbsp;
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtShopNo" runat="server" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="txtShopNo_FltrTxtBoxExtndr" runat="server" Enabled="True"
                                        TargetControlID="txtShopNo" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters,Numbers"
                                        ValidChars="./()- ">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtArea" runat="server" MaxLength="7"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="txtArea_FltrTxtBoxExtndr" runat="server" Enabled="True"
                                        TargetControlID="txtArea" FilterType="Custom,Numbers" ValidChars=".">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFloorNo" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:HiddenField ID="hdnKey" runat="server" Value="0" />
                                    <cc1:FilteredTextBoxExtender ID="txtFloorNo_FltrTxtBoxExtndr" runat="server" Enabled="True"
                                        TargetControlID="txtFloorNo" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters,Numbers"
                                        ValidChars=" ">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td class="noPrint">
                                    <asp:Button CssClass="btn btn-success btn-sm" runat="server" Text="Add" 
                                        ID="btnAddMore" onclick="btnAddMore_Click" />
                                        <asp:Button CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel" 
                                        ID="btnCancelMore" onclick="btnCancelMore_Click"/>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <div id="viewTable">
                        <asp:GridView ID="grdShopDtls" runat="server" AutoGenerateColumns="False" 
                            class="table table-striped table-bordered table-hover table-responsive" 
                            DataKeyNames="DetailsId" onrowcommand="grdShopDtls_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Sl #" HeaderStyle-Width="50px">
                                    <ItemTemplate>
                                        <span>
                                            <%#Container.DataItemIndex + 1%>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Shop No." NullDisplayText="-" DataField="Shop">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Area (in Square Feet)" NullDisplayText="-" DataField="Area">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Floor No." NullDisplayText="-" DataField="Floor">
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtnEdit" runat="server" class="btn btn-xs bigger btn-primary"
                                            ToolTip="Edit" CommandArgument="<%# grdShopDtls.Rows.Count %>" CommandName="Edt"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                                        <asp:LinkButton ID="lbtnDelete" runat="server" class="btn btn-xs bigger btn-danger"
                                            ToolTip="Delete" CommandArgument="<%# grdShopDtls.Rows.Count %>" CommandName="Dlt"><i class="fa fa-trash-o"></i></asp:LinkButton>
                                        <asp:HiddenField ID="hdnShopNo" runat="server" Value='<%# Eval("Shop") %>' />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="100px" />
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" 
                            Text="Submit" onclick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" 
                            Text="Reset" onclick="btnReset_Click" />
                        <%--<asp:HiddenField ID="hdnId" runat="server" Value="0" />--%>
                    </div>
                </div>
                <asp:UpdateProgress ID="updateProgress" runat="server">
                <ProgressTemplate>
                    <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0;
                        right: 0; left: 0; z-index: 9999999; -ms-filter: 'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';
                        filter: alpha(opacity=50); -moz-opacity: 0.5; opacity: 0.5; background-color: #000;">
                        <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/img/LoadingNew.gif"
                            AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed;
                            top: 10%; left: 40%;" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
            </div>
        </div>
    </div>
</asp:Content>
