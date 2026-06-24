<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TransportTagging" CodeFile="TransportTagging.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Tagging Trasporter";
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
            <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                Booking From</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%;">
                    <asp:TextBox ID="txtFrom" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
                <%-- <span class="requireed">*</span>--%>
            </div>
            <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                Booking To</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%;">
                    <asp:TextBox ID="txtTo" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
                <%--<span class="requireed">*</span>--%>
            </div>
            <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                Ticket No</label>
            <div class="col-lg-2 col-sm-3">
                <span class="colon">:</span>
                <asp:TextBox ID="txtTickt" runat="server" CssClass="form-control" />
                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtTickt"
                    FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                    ValidChars="">
                </cc1:FilteredTextBoxExtender>
            </div>
            <div class="col-sm-1">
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
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive white-bg"
            DataKeyNames="BookingId" HeaderStyle-CssClass="GVHeader" 
            onrowdatabound="grdBus_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Visitor Name" DataField="VisitorName"></asp:BoundField>
                <%-- <asp:BoundField HeaderText="Mobile" DataField="VisitorMobile"></asp:BoundField>--%>
                <asp:BoundField HeaderText="Category" DataField="CategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="SubCategory" DataField="SubCategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="From" DataField="LocationFrom"></asp:BoundField>
                <asp:BoundField HeaderText="To" DataField="LocationTo"></asp:BoundField>
                <asp:BoundField HeaderText="Pickup Date" DataField="PickUpDate"></asp:BoundField>
                <asp:BoundField HeaderText="Pickup Time" DataField="PickUpTime"></asp:BoundField>
                <asp:BoundField HeaderText="Acknowledgement No" DataField="TicketNo"></asp:BoundField>
                <asp:BoundField HeaderText="Transporter" DataField="TransporterName" NullDisplayText="--">
                </asp:BoundField>
                <%-- <asp:BoundField HeaderText="Regd. No." DataField="AddValue" NullDisplayText="--"></asp:BoundField>--%>
                <asp:BoundField HeaderText="Amount" DataField="TotAmount"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Assign Transporter
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%--<a id="Edit" class="btn btn-xs bigger btn-primary" title="Assign Transporter" href="Tag.aspx?SId=<%# DataBinder.Eval(Container.DataItem,"TicketNo") %>&TransporterId=<%#  DataBinder.Eval(Container.DataItem,"TransporterId") %>&PickUpDate=<%#  DataBinder.Eval(Container.DataItem,"PickUpDate") %>&PickUpTime=<%#  DataBinder.Eval(Container.DataItem,"PickUpTime") %>&VisitorMobile=<%#  DataBinder.Eval(Container.DataItem,"VisitorMobile") %>&VisitorName=<%#  DataBinder.Eval(Container.DataItem,"VisitorName") %>&From=<%#  DataBinder.Eval(Container.DataItem,"LocationFrom") %>&To=<%#  DataBinder.Eval(Container.DataItem,"LocationTo") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                        <asp:LinkButton ID="Edit" OnClick="Edit_Click" CommandName='<%#Eval("TicketNo")+","+DataBinder.Eval(Container.DataItem,"TransporterId")+","+DataBinder.Eval(Container.DataItem,"PickUpDate")+","+DataBinder.Eval(Container.DataItem,"PickUpTime")+","+DataBinder.Eval(Container.DataItem,"VisitorMobile")+","+ DataBinder.Eval(Container.DataItem,"VisitorName")+","+DataBinder.Eval(Container.DataItem,"LocationFrom")+","+DataBinder.Eval(Container.DataItem,"LocationTo") %>'
                            Font-Underline="false" runat="server" ToolTip="Assign Transporter"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                        <asp:HiddenField ID="hdnID" runat="server" Value='<%#Eval("TicketNo") %>' />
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
        $(document).ready(function () {




            $('.viewDetail').click(function () {
                var location_detl_hdr = 'Tag Transorter';
                var location_detl_body_cnt = 'Tag.aspx';
                var frm_hit = 330;
                var x = '&linkm=<%= Request.QueryString["linkm"].ToString() %>&linkn=<%= Request.QueryString["linkn"].ToString() %>&btn=<%= Request.QueryString["btn"].ToString() %>&tab=<%= Request.QueryString["tab"].ToString() %>';
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + ($(this).parent().find('input:hidden[name$="hdnID"]').val()) + x, location_detl_ftr, frm_hit);
            });
        });




        Sys.Application.add_load(function () {
            //                $("#mainContent_btnShow").click(function (e) {
            //                    if (!BlankTextBox('mainContent_txtFrom', 'Booking From')) {
            //                        return false;
            //                    };
            //                    if (!BlankTextBox('mainContent_txtTo', 'Booking To')) {
            //                        return false;
            //                    };
            //                if (!BlankTextBox('mainContent_txtTickt', 'Ticket No')) {
            //                    return false;
            //                };
            //                });
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        });
    </script>
</asp:Content>
