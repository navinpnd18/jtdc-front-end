<%@ page language="C#" autoeventwireup="true" inherits="ManageUser_SMSMailTest" CodeFile="SMSMailTest.aspx.cs" masterpagefile="~/DefaultMaster.Master" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Send Email & SMS";
        indicate = true;
    </script>
    <style type="text/css">
        .page-numbers
        {
            border: 1px solid #d4dfe3;
            color: #2283c5;
            display: block;
            float: left;
            font-size: 9pt;
            margin-right: 3px;
            padding: 4px;
            text-decoration: none;
            background-color: #fafafa;
        }
        
        .page-numbers.current
        {
            background-color: #2283c5;
            border: 1px solid #d4dfe3;
            color: white;
            font-weight: bold;
        }
        
        .page-numbers.next, .page-numbers.prev
        {
            border: 1px solid #d4dfe3;
            font-size: 10pt;
        }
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
    <div id="midArea">
        <table width="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td>
                    <div class="contArea">
                        <div class="addTable">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <table border="0" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td>
                                                </strong> Send SMS/Email
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td>
                                                <asp:RadioButtonList ID="rbtnSMS" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                                    AutoPostBack="True" OnSelectedIndexChanged="rbtnSMS_SelectedIndexChanged">
                                                    <asp:ListItem Value="0" Text="Send SMS"></asp:ListItem>
                                                    <asp:ListItem Value="1" Text="Send Email"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr id="trMobile" runat="server">
                                            <td>
                                                Mobile No.
                                                <asp:Label ID="Label2" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                            </td>
                                            <td width="10">
                                                :
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtMobile" runat="server" MaxLength="50"></asp:TextBox>
                                            </td>
                                        </tr>
                                         <tr id="trEmail" runat="server">
                                            <td>
                                                E-Mail ID
                                                <asp:Label ID="Label3" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                            </td>
                                            <td width="10">
                                                :
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtEmail" runat="server" MaxLength="200"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="trSub" runat="server">
                                            <td>
                                                Subject of Alert
                                                <asp:Label ID="lblreq" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                            </td>
                                            <td width="10">
                                                :
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtHeader" runat="server" MaxLength="50" Width="600px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="3" height="5">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="vertical-align: top">
                                                <asp:Label ID="lblContent" runat="server" Text="SMS/Email Content"></asp:Label>
                                                <asp:Label ID="Label1" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                            </td>
                                            <td width="10" valign="top">
                                                :
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSmsContext" TextMode="MultiLine" Columns="30" Rows="4" runat="server"
                                                    Width="600px"></asp:TextBox>
                                                <div class="chrtr_lmt">
                                                </div>
                                                <asp:HiddenField ID="hdnRemainChar" runat="server" />
                                            </td>
                                        </tr>
                                        
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-success btn-sm" Text="Send"
                                                    OnClick="btnSave_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblMsg" runat="server" ></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="UpdatePanel1"
                                runat="server">
                                <ProgressTemplate>
                                    <div class="divWaiting">
                                        <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                                        <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
                                    </div>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
    </div>
    <script type="text/javascript">


        $(document).ready(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
        });
        function pageLoad() {
            $('#<%=btnSave.ClientID %>').click(function (e) {
                if ($("#<%=rbtnSMS.ClientID %> input:checked").val() == '1') {

                    if (!BlankTextBox('mainContent_txtSmsContext', 'SMS/Email Content')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtSmsContext')) {
                        return false;
                    };

                    if ($("#mainContent_txtSmsContext").val().length > 162) {
                        alert('SMS Content should be with in 162 characters');
                        return false;

                    }
                }

                if ($("#<%=rbtnSMS.ClientID %> input:checked").val() == '0') {

                    if (!BlankTextBox('mainContent_txtHeader', 'Subject of Alert')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtHeader')) {
                        return false;
                    };

                    if (!BlankTextBox('mainContent_txtSmsContext', 'SMS/Email Content')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtSmsContext')) {
                        return false;
                    };

                    if ($("#mainContent_txtSmsContext").val().length > 500) {
                        alert('Email Content should be with in 500 characters');
                        return false;
                    }
                }

               
                if (!confirm('Do you want to send?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        }



    </script>
</asp:Content>
