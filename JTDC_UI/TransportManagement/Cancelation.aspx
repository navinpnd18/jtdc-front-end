<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="Cancelation" CodeFile="Cancelation.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Cancellation";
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
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
        <div class="form-group">
            <label class="col-lg-1 col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Ticket No</label>
            <div class="col-lg-2 col-sm-3">
                <span class="colon">:</span>
                <asp:TextBox ID="txtTickt" runat="server" CssClass="form-control" />
                <cc1:filteredtextboxextender id="FilteredTextBoxExtender1" runat="server" targetcontrolid="txtTickt"
                    filtertype="Numbers,LowercaseLetters,UppercaseLetters" enabled="True" filtermode="ValidChars"
                    validchars="">
            </cc1:filteredtextboxextender>
                <span class="requireed">*</span>
            </div>
            <div class="col-sm-1 col-sm-offset-1">
                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                    OnClick="btnShow_Click" />
            </div>
        </div>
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
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Transporter" DataField="TransporterName" NullDisplayText="--">
                </asp:BoundField>
                <asp:BoundField HeaderText="Booking Type" DataField="CityNm" NullDisplayText="--">
                </asp:BoundField>
                <%--<asp:BoundField HeaderText="Ticket No" DataField="TicketNo"></asp:BoundField>--%>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Ticket No</HeaderTemplate>
                    <ItemTemplate>
                        <a class="viewDetail" href="#" title="View Detail">
                            <%-- <asp:LinkButton ID="LinkButton1" runat="server" Text='<%#Eval("TicketNo") %>' class="btn btn-xs bigger btn-primary viewDetail2" href="#"></asp:LinkButton>--%>
                            <asp:Label ID="lblLabel" runat="server" Text='<%#Eval("TicketNo") %>'></asp:Label>
                        </a>
                        <asp:HiddenField ID="hdnIDTkt" runat="server" Value='<%#Eval("BookingId") %>' />
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Visitor Name" DataField="VisitorName"></asp:BoundField>
                <%-- <asp:BoundField HeaderText="Mobile" DataField="VisitorMobile"></asp:BoundField>--%>
                <asp:BoundField HeaderText="From" DataField="LocationFrom"></asp:BoundField>
                <asp:BoundField HeaderText="To" DataField="LocationTo"></asp:BoundField>
                <%--<asp:BoundField HeaderText="Pickup Date" DataField="PickUpDate"></asp:BoundField>--%>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Pickup Date</HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label runat="server" Text='<%#Eval("PickUpDate") %>' ID="lblDate"></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Pickup Time" DataField="PickUpTime"></asp:BoundField>
                <%--<asp:BoundField HeaderText="Amount" DataField="TotAmount"></asp:BoundField>--%>
                <asp:BoundField HeaderText="Status" DataField="BookingStatus"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Cancel Booking</HeaderTemplate>
                    <ItemTemplate>
                        <div id="divg" runat="server">
                           <%-- <a class="btn btn-xs bigger btn-primary" title="Cancel Booking" id="acc" href="CancelBooking.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"BookingId") %>&Tkt=<%# DataBinder.Eval(Container.DataItem,"TicketNo") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                                 <asp:LinkButton ID="LnkCancel" OnClick="LnkCancel_Click" CommandName='<%#Eval("BookingId")+","+Eval("TicketNo") %>'
                            Font-Underline="false" runat="server" ToolTip="Cancel Booking"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                        

                        </div>
                        <asp:Label ID="lblCan" runat="server" Text="Cancelled"></asp:Label>
                        <asp:HiddenField ID="hdnID" runat="server" Value='<%#Eval("ModeOfPayment") %>' />
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Extend Booking</HeaderTemplate>
                    <ItemTemplate>
                        <div id="divE" runat="server">
                           <%-- <a class="btn btn-xs bigger btn-primary" title="Extend Booking" href="ExtendedBooking.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"BookingId") %>&Tkt=<%# DataBinder.Eval(Container.DataItem,"TicketNo") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>"
                                id="acc1"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                            </a>--%>
                             <asp:LinkButton ID="LnkExtend" OnClick="LnkExtend_Click" CommandName='<%#Eval("BookingId")+","+Eval("TicketNo") %>'
                            Font-Underline="false" runat="server" ToolTip="Extend Booking"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                        </div>
                        <asp:HiddenField ID="hiddenBookingMode" runat="server" Value='<%#Eval("intBookingMode") %>' />
                        <asp:HiddenField ID="hdnBookingSts" runat="server" Value='<%#Eval("BankId") %>' />
                        <asp:HiddenField ID="hdnTransactionSts" runat="server" Value='<%#Eval("BranchName") %>' />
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
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {
            $('.viewDetail').click(function () {

                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'PrintTicket.aspx';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnIDTkt"]').val(), location_detl_ftr, frm_hit);


            });
        });


        $("#mainContent_btnShow").click(function (e) {
            if (!BlankTextBox('mainContent_txtTickt', 'Ticket No')) {
                return false;
            };
        });
             
    </script>
</asp:Content>
