<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AddComponent" CodeFile="AddComponent.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Add Component"
        indicate = true;   
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
<asp:UpdatePanel ID="updSubmit" runat="server">
        <ContentTemplate>
    <div class="table-responsive form-horizontal">
        <table width="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td id="LeftMenu" valign="top">
                </td>
                <td valign="top">
                    <div class="contArea">
                        <div class="title" id="title">
                        </div>
                        <div class="top-buttons">
                        </div>
                        <div id="MyTab">
                        </div>
                        <div class="addTable">
                            <table border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td>
                                        Global Link
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlGlink" CssClass="form-control" TabIndex="1"
                                            OnSelectedIndexChanged="ddlGlink_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        </asp:DropDownList>
                                        
                                    </td>
                                    <td><span class="requireed">*</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Primary Link
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlPLink" CssClass="form-control" TabIndex="1">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        </asp:DropDownList>
                                        
                                    </td>
                                    <td><span class="requireed">*</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Component
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td style="height: 20px">
                                        <asp:TextBox runat="server" ID="txtComponent" CssClass="form-control" MaxLength="100"
                                            TabIndex="2"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                            FilterMode="InvalidChars" InvalidChars="~!@#$%^&amp;*+&lt;&gt;,?/&quot;;'{}[]=+`()\|:"
                                            TargetControlID="txtComponent">
                                        </cc1:FilteredTextBoxExtender>
                                       
                                    </td>
                                    <td> <span class="requireed">*</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Button runat="server" Text="Submit" ID="btnSubmit" CssClass="btn btn-success btn-sm"
                                            TabIndex="3" OnClick="btnSubmit_Click" />
                                        <asp:Button runat="server" Text="Reset" ID="btnCancel" CssClass="btn btn-danger btn-sm"
                                            TabIndex="4" OnClick="btnCancel_Click" />
                                             <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
    </div>
     </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
        </Triggers>
    </asp:UpdatePanel>

    <script language="javascript" type="text/javascript">

        Sys.Application.add_load(function () {


            $("#mainContent_btnSubmit").click(function (e) {


                if (!ValidateDropdown('mainContent_ddlGlink', 'Global Link')) {
                    return false;
                };

              
                if ($('#mainContent_ddlPLink option').length > 1) {
                    if (!ValidateDropdown('mainContent_ddlPLink', 'Primary Link')) {
                        return false;
                    };
                }
                if (!BlankTextBox('mainContent_txtComponent', 'Component')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtComponent')) {
                    return false;
                };

                if (!IsWhiteSpace1stPalce('mainContent_txtComponent')) {
                    return false;
                };

                return Confirm();
            });


            $("#mainContent_btnCancel").click(function (e) {

                return ResetConfirm();

            });


        });


        function Confirm() {


            if ($('#mainContent_hdnId').val() == "0") {

                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if ($('#mainContent_hdnId').val() != "0") {

                if (!confirm('Are you sure you want to Update?')) {

                    return false;
                }

                else {
                    return true;
                }
            }
        }


        function ResetConfirm() {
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
