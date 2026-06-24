<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ExecuteQuery" CodeFile="ExecuteQuery.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        indicate = true;
        backMe = true;
        MasterTitle = "Execute Query"
        function pageLoad() {
            //Client side validation for Submit button click 
            $('#<%=btnSubmit.ClientID%>').click(function (e) {
                if (document.getElementById('<%= fupload.ClientID %>').files.length === 0) {
                    if (!BlankTextBox('<%=txtArea.ClientID%>', 'Execute Query')) {
                        return false;
                    }
                }
            });
        }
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="addTable">
                <table border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td colspan="2">
                            <b>
                                <asp:RadioButtonList RepeatDirection="Horizontal" runat="server" ID="rbCRUD">
                                    <asp:ListItem Text="Select/Retrive" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Create/Update/Delete" Value="1"></asp:ListItem>
                                </asp:RadioButtonList>
                            </b>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <b>Enter SQL Query :</b>
                        </td>
                        <td>
                            <textarea id="txtArea" rows="18" cols="130" runat="server"></textarea>
                        </td>
                        <td>
                            <asp:Label ID="lblMsg" runat="server" Font-Bold="true" ForeColor="Red" Font-Size="Small"></asp:Label>
                        </td>
                        </tr>
                    <tr>
                        <td><asp:FileUpload runat="server" ID="fupload" /></td>
                        <td>   <asp:Button ID="btnSubmit" CssClass="button" runat="server"
                                    Text="Execute Query" OnClick="btnSubmit_Click" /></td>
                    </tr>
                </table>
                             
            </div>
            <br />
            <div style="overflow: auto;" id="autoFit">
                <asp:Label runat="server" ID="lblResult"></asp:Label>
                <div class="viewTable" id="viewTable" align="center">
                    <asp:GridView ID="gvQuery" runat="server" AutoGenerateColumns="true" HeaderStyle-Font-Bold="true"
                        Width="100%" >
                        <%-- <RowStyle HorizontalAlign="Left" />--%>
                        <%-- <Columns>
                                            <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex + 1%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                        </Columns>--%>
                        <%-- <HeaderStyle Font-Bold="True"></HeaderStyle>--%>
                    </asp:GridView>
                </div>
            </div>
        </ContentTemplate>
         <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
        </Triggers>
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
</asp:Content>

