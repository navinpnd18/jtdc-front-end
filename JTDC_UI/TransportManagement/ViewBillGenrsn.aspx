<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ViewBillGenrsn" CodeFile="ViewBillGenrsn.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Generation Bill";
        printMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
        <label class="col-lg-1 col-sm-2 control-label no-padding-right" for="ddlDistrict">
            Ticket No</label>
        <div class="col-lg-2 col-sm-4">
            <span class="colon">:</span>
            <asp:TextBox ID="txtTickt" runat="server" CssClass="form-control" />
            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtTickt"
                FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                ValidChars="">
            </cc1:FilteredTextBoxExtender>
            <span class="requireed">*</span>
        </div>
        <div class="col-lg-1 col-sm-offset-1 col-sm-2">
            <asp:Button ID="Submit" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                OnClick="Submit_Click" />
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
    <div id="Div1" class="table-responsive">
        <asp:GridView ID="grdBus" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive white-bg table-striped"
            DataKeyNames="BookingId" HeaderStyle-CssClass="GVHeader">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Transporter" DataField="TransporterName" NullDisplayText="--">
                </asp:BoundField>
                <%--<asp:BoundField HeaderText="Ticket No" DataField="TicketNo"></asp:BoundField>--%>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Ticket No</HeaderTemplate>
                    <ItemTemplate>
                        <a class="viewDetail" href="#" title="View Detail">
                            <%-- <asp:LinkButton ID="LinkButton1" runat="server" Text='<%#Eval("TicketNo") %>' class="btn btn-xs bigger btn-primary viewDetail2" href="#"></asp:LinkButton>--%>
                            <asp:Label ID="lblLabel" runat="server" Text='<%#Eval("TicketNo") %>'></asp:Label>
                        </a>
                        <asp:HiddenField ID="hdnIDTkt" runat="server" Value='<%#Eval("TicketNo") %>' />
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Visitor Name" DataField="VisitorName"></asp:BoundField>
                <asp:BoundField HeaderText="Mobile" DataField="VisitorMobile"></asp:BoundField>
                <asp:BoundField HeaderText="From" DataField="LocationFrom"></asp:BoundField>
                <asp:BoundField HeaderText="To" DataField="LocationTo"></asp:BoundField>
                <%--<asp:BoundField HeaderText="Pickup Date" DataField="PickUpDate"></asp:BoundField>--%>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Pickup Date</HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label runat="server" Text='<%#Eval("PickUpDate") %>' ID="lblDate"></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Pickup Time" DataField="PickUpTime"></asp:BoundField>
                <asp:BoundField HeaderText="Amount" DataField="TotAmount"></asp:BoundField>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Invoice Generated.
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
    <!-- Modal -->
    <script type="text/javascript" language="javascript">

        $('.viewDetail').click(function () {

            var location_detl_hdr = 'View details';
            var location_detl_body_cnt = 'ViewBillGenrsnDetails.aspx';
            var frm_hit = 250;
            var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

            openPageModal(location_detl_hdr, location_detl_body_cnt + '?TicketNo=' + $(this).parent().find('input:hidden[name$="hdnIDTkt"]').val(), location_detl_ftr, frm_hit);


        });
      
    </script>
</asp:Content>
