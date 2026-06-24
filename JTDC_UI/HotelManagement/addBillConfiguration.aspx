<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addBillConfiguration, App_Web_addbillconfiguration.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="addTable">
            <table border="0" cellspacing="0" cellpadding="0">
                <tr>
                    <td>
                        Room No.
                    </td>
                    <td>
                        :
                    </td>
                    <td width="250">
                        <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server">
                            <asp:ListItem>-- Select --</asp:ListItem>
                            <asp:ListItem>105</asp:ListItem>
                            <asp:ListItem>107</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        Bill Taxes
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:ListBox ID="ListBox1" CssClass="form-control" runat="server">
                            <asp:ListItem>Service Tax</asp:ListItem>
                            <asp:ListItem>Luxury Tax</asp:ListItem>
                        </asp:ListBox>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        Is cancellation charges require
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:RadioButtonList ID="rbtUsed" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal">
                            <asp:ListItem Selected="True" Value="red">Yes &nbsp; &nbsp;</asp:ListItem>
                            <asp:ListItem>No</asp:ListItem>
                        </asp:RadioButtonList>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        Cancellation Charge Amt.
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"></asp:TextBox>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <asp:Button ID="Submit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                        <asp:Button ID="Reset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
