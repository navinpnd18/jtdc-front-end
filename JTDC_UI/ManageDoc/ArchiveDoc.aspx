<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ArchiveDoc" CodeFile="ArchiveDoc.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Archive Document";

        printMe = true;
        backme = true;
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <table border="0" cellspacing="0" cellpadding="0">
            <tbody>
                <tr>
                    <td>
                        Catagory Name
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="200">
                        <asp:DropDownList ID="ddlCatagoryNm" Width="200px" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                            <asp:ListItem Value="1">Mandatory Document</asp:ListItem>
                            <asp:ListItem Value="2">Open Document</asp:ListItem>
                            <asp:ListItem Value="3">Current Document</asp:ListItem>
                            <asp:ListItem Value="4">Awarded Document</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </td>
                    <td width="15">
                        &nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnShow" CssClass="btn btn-danger btn-sm" runat="server" Text="Show"
                            OnClick="btnShow_Click" />
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div style="float: right" id="divPagingShow" runat="server">
        <span class="text-muted">Results
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
        </span>
        <asp:HiddenField ID="hdnTotalCount" runat="server" />
    </div>
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="grdMngDocArchive" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
            Width="100%">
            <Columns>
                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="40px">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Category Name" DataField="CatagoryName" />
                <asp:BoundField HeaderText="Title" DataField="Title" />
                <asp:BoundField HeaderText="File Name" DataField="FileName" />
                <asp:BoundField HeaderText="Description" DataField="Description" />
            </Columns> <EmptyDataTemplate>
                    <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                        No Record(s) Found!
                    </div>
                </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
        </asp:GridView>
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
</asp:Content>
