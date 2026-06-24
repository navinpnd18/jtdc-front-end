<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addCancellationCharge, App_Web_addcancellationcharge.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
                        Scheme Name
                    </td>
                    <td>
                        :
                    </td>
                    <td width="250">
                        <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server">
                            <asp:ListItem>-- Select --</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        Package Name
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="DropDownList2" CssClass="form-control" runat="server">
                            <asp:ListItem>-- Select --</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        No. of days before booking
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="TextBox" CssClass="form-control" runat="server"></asp:TextBox>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        Deductible Amount (in %)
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
                        Refundable Amount (in %)
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server"></asp:TextBox>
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
