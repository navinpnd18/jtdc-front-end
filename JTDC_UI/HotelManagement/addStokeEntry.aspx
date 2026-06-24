<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addStokeEntry, App_Web_addstokeentry.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="clearfix">
    </div>
    <!-- PAGE CONTENT BEGINS -->
    <div class="top_tab_container">
        <a href="#" class="btn btn-info active">Add</a> <a href="viewStokeEntry.aspx" class="btn btn-info">
            View</a>
    </div>
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
    <div class="table-responsive">
        <div class="addTable">
            <table border="0" cellspacing="0" cellpadding="0">
                <tr>
                    <td>
                        Item Category
                    </td>
                    <td>
                        :
                    </td>
                    <td width="300">
                        <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server">
                            <asp:ListItem>-- Select --</asp:ListItem>
                            <asp:ListItem>AC</asp:ListItem>
                            <asp:ListItem>Chair</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        Item Sub Category
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="DropDownList2" CssClass="form-control" runat="server">
                            <asp:ListItem>-- Select --</asp:ListItem>
                            <asp:ListItem>Fan</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        Item Name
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
                        Total No. of Item
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control"></asp:TextBox>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <tr>
                    <td>
                        If any Damage
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:CheckBoxList ID="CheckBoxList1" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal">
                            <asp:ListItem></asp:ListItem>
                        </asp:CheckBoxList>
                    </td>
                </tr>
                <tr>
                    <td>
                        No of Damage
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox>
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
