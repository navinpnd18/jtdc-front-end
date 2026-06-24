<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewTIC, App_Web_viewtic.aspx.856ebdcb" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "View TIC";
        printMe = true;
        backMe = true;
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
    <%--<asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>--%>
    <div class="searchTable">
        <table border="0" cellspacing="0" cellpadding="0">
            <tbody>
                <tr>
                    <td>
                        Office Name
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="200">
                        <asp:DropDownList ID="ddlOfficeNm" runat="server" CssClass="form-control">
                        </asp:DropDownList>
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
    <div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <script language="javascript" type="text/javascript">
                    debugger;
                    $('[id$=mainContent_grdVwMngTic_chkSelectAll]').change(function () {

                        if ($(this).is(':checked')) {
                            $('.RowCheck input[type="checkbox"]').prop('checked', true);
                        } else {
                            $('.RowCheck input[type="checkbox"]').prop('checked', false);
                        }
                    });
                    $('.RowCheck input[type="checkbox"]').change(function () {
                        totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                        if (totChecked == totChk) {
                            $('[id$=mainContent_grdVwMngTic_chkSelectAll]').prop('checked', true);
                        } else {
                            $('[id$=mainContent_grdVwMngTic_chkSelectAll]').prop('checked', false);
                        }
                    });
                </script>
                <div id="viewTable" class="table-responsive">
                    <asp:GridView ID="grdVwMngTic" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" Width="100%" DataKeyNames="TicId" OnRowDataBound="grdVwMngTic_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkSelectAll" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectSingle" class="RowCheck" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle Width="35px" />
                                <ItemStyle Width="35px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sl #">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Office" DataField="NameOffice" />
                            <asp:BoundField HeaderText="Head Of the office" DataField="HeadOffice" />
                            <asp:BoundField HeaderText="State" DataField="StateName" />
                            <asp:BoundField HeaderText="City" DataField="CityName" />
                            <asp:BoundField HeaderText="Location" DataField="Location" />
                            <asp:BoundField HeaderText="Contact Person" DataField="ContactPerson" />
                            <asp:BoundField HeaderText="Contact No." DataField="PhoneNo" />
                            <asp:BoundField HeaderText="Mobile No." DataField="vchMobileNo" />
                            <asp:BoundField HeaderText="Contact Time From" DataField="ContactFrom" />
                            <asp:BoundField HeaderText="Contact Time To" DataField="ContactTo" />
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                HeaderText="File Name" ItemStyle-CssClass="noprint">
                                <ItemTemplate>
                                    <%--<a id="ancDwld" runat="server" target="_blank" title="Download Document">
                                        <%# Eval("UploadPhoto") %></a>--%>
                                         <asp:LinkButton ID="DownloadLnk" OnClick="Download_Click" class="btn  btn-xs bigger btn-info"
                                    Font-Underline="false" runat="server" ToolTip="Download Document"> <asp:Label ID="lblFile" runat="server" Text='<%# Eval("UploadPhoto") %>'></asp:Label></asp:LinkButton>
                                   
                                    <%--<asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("UploadPhoto") %>' />--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noprint">
                                <HeaderTemplate>
                                    Edit
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%--<a class="btn btn-xs bigger btn-primary" href="../TIC/addTIC.aspx?TID=<%# DataBinder.Eval(Container.DataItem,"TICID") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=176"
                                        title="View Detail"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                        </i></a>--%>
                                    <asp:LinkButton ID="anchAction" Font-Underline="false" runat="server" OnClick="Action_Click"
                                        CommandName='<%#Eval("TICID") %>' ToolTip="Edit"><i class="btn  btn-xs bigger btn-danger  btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110 "></i></asp:LinkButton>
                                </ItemTemplate>
                                <FooterStyle CssClass="noPrint"></FooterStyle>
                                <HeaderStyle CssClass="noPrint"></HeaderStyle>
                                <ItemStyle CssClass="noprint"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                No Records Found.
                            </div>
                        </EmptyDataTemplate>
                        <HeaderStyle Font-Bold="True" />
                        <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="4" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <div style="float: right;" class="noPrint" id="divPaging" runat="server">
            <uc1:Pagingnation ID="uclPager" runat="server" />
            <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
        </div>
    </div>
    <asp:Button ID="btnDelete" CssClass="btn btn-danger btn-sm" runat="server" Text="Delete"
        OnClick="btnDelete_Click" />
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            debugger;
            $('[id$=mainContent_grdVwMngTic_chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=mainContent_grdVwMngTic_chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=mainContent_grdVwMngTic_chkSelectAll]').prop('checked', false);
                }
            });
        });
    </script>
</asp:Content>
