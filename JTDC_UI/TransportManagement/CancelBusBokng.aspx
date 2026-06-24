<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="CancelBusBokng" CodeFile="CancelBusBokng.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Cancel Booking";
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
    <div class="searchTable">
        <table border="0" cellspacing="0" cellpadding="0">
            <tbody>
                <tr>
                    <td width="150">
                        Ticket No
                    </td>
                    <td>
                        :
                    </td>
                    <td width="250">
                        <asp:TextBox ID="txtTickt" runat="server" CssClass="form-control" />
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtTickt"
                            FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </td>
                    <td>
                        <asp:Button ID="Submit" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                            OnClick="Submit_Click" />
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div class="clearfix">
    </div>
    <div style="float: right" id="divPagingShow" runat="server" class="margin-10">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddlsize" runat="server" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged"
                AutoPostBack="true">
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
        <asp:GridView ID="grdBus" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive white-bg table-striped"
            DataKeyNames="BookingId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdBus_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Bus Name" DataField="BusName" NullDisplayText="--"></asp:BoundField>
                <asp:BoundField HeaderText="Ticket No/Acknowledgement No" DataField="TicketNo"></asp:BoundField>
                <asp:BoundField HeaderText="From" DataField="RouteFrom"></asp:BoundField>
                <asp:BoundField HeaderText="To" DataField="RouteTo"></asp:BoundField>
                <%--<asp:BoundField HeaderText="Pickup Date" DataField="BookingDate"></asp:BoundField>--%>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Pickup Date</HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label runat="server" Text='<%#Eval("BookingDate") %>' ID="lblDate"></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Start Departure" DataField="StartDeparture"></asp:BoundField>
                <asp:BoundField HeaderText="Ending Arival" DataField="EndingArival"></asp:BoundField>
                <asp:BoundField HeaderText="Seat Nos" DataField="SeatNos"></asp:BoundField>
                <asp:BoundField HeaderText="Amount" DataField="AfterServiceTaxAmt"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Cancellation</HeaderTemplate>
                    <ItemTemplate>
                        <div id="divg" runat="server">
                            <%-- <a class="btn btn-xs bigger btn-primary viewDetail"  id="acc" href="BusCancelBooking.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"BookingId") %>&Tkt=<%# DataBinder.Eval(Container.DataItem,"TicketNo") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                            <asp:LinkButton ID="LnkCancel" OnClick="LnkCancel_Click" CommandName='<%#Eval("BookingId")+","+Eval("TicketNo") %>'
                                Font-Underline="false" runat="server" ToolTip="Cancellation"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                        </div>
                        <asp:Label ID="lblCan" runat="server" Text="Cencelled"></asp:Label>
                        <asp:HiddenField ID="hdnID" runat="server" Value='<%#Eval("CancelStatus") %>' />
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Extended Booking</HeaderTemplate>
                    <ItemTemplate>
                        <div id="divE" runat="server">
                            <%-- <a class="btn btn-xs bigger btn-primary viewDetail" id="acc1" href="BusExtendedBooking.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"BookingId") %>&Tkt=<%# DataBinder.Eval(Container.DataItem,"TicketNo") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                            <asp:LinkButton ID="LnkExtend" OnClick="LnkExtend_Click" CommandName='<%#Eval("BookingId")+","+Eval("TicketNo") %>'
                                Font-Underline="false" runat="server" ToolTip="Extended Booking"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                        </div>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
        </asp:GridView>
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
</asp:Content>
