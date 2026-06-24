<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="reportTouristPlaces, App_Web_reportontourpackagebooking.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Package Booking";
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
    <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12 ">
        <div class="form-group">
            <label class="col-sm-2">
                From date</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%">
                    <asp:TextBox ID="txtFromdt" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 ">
                To date</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%">
                    <asp:TextBox ID="txtTodt" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="col-sm-2">
                <asp:Button ID="Button1" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                    OnClick="btnShow_Click" />
            </div>
        </div>
    </div>
    <div class="clearfix">
    </div>
    <div style="float: right" id="divPagingShow" runat="server">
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
        <asp:GridView ID="grdPkg" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="intBookingId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPkg_RowDataBound">
            <Columns>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="5%" />
                    <ItemStyle Width="5%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Package Name" DataField="PackageName">
                    <HeaderStyle Width="10%" />
                    <ItemStyle Width="30%" />
                </asp:BoundField>
                <%--  <asp:BoundField HeaderText="Total Amount" DataField="numTotalAmt">
                                     <HeaderStyle Width="10%" />
                                    <ItemStyle Width="10%"  /></asp:BoundField>--%>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" Visible="false" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Total Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblTAmt" runat="server" Text='<%#Eval("numTotalAmt") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Booking date" DataField="FromDate">
                    <HeaderStyle Width="10%" />
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Booked date" DataField="bookingDt">
                    <HeaderStyle Width="10%" />
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Guest Name" DataField="vchVisitorName">
                    <HeaderStyle Width="10%" />
                    <ItemStyle Width="20%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Booked by" DataField="Location">
                    <HeaderStyle Width="10%" />
                    <ItemStyle Width="15%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Status" DataField="vchVisitorName">
                    <HeaderStyle Width="10%" />
                    <ItemStyle Width="20%" />
                </asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Details</HeaderTemplate>
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                            class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                        <asp:HiddenField ID="hdnBKGId" runat="server" Value='<%#Eval("intBookingId") %>' />
                        <asp:HiddenField ID="hdnTourPkgId" runat="server" Value='<%#Eval("TourPackageId") %>' />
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
        $('.popUp').popover();


        Sys.Application.add_load(function () {
            //        groupTable($('#mainContent_grdPkg tr:has(td)'), 1, 1);
            //        groupTable($('#mainContent_grdPkg tr:has(td)'), 3, 1);
            //        $('#mainContent_grdPkg .deleted').remove();

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });


            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'ReportOnTourpackageBookingdetailsPopup.aspx';
                var frm_hit = 400;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?Boking=' + $(this).parent().find('input:hidden[name$="hdnBKGId"]').val() + '&TourPkgId=' + $(this).parent().find('input:hidden[name$="hdnTourPkgId"]').val(), location_detl_ftr, frm_hit);
            });

            $('#mainContent_Button1').on('click', function () {


                if (($('#mainContent_txtFromdt').val() != "")) {



                    if (!BlankTextBox('mainContent_txtTodt', 'To date')) {
                        return false;
                    };



                }


                if (!CompareDateRange('mainContent_txtFromdt', 'mainContent_txtTodt', 'From date', 'To date')) {
                    return false;
                };

            });

        });     
    </script>
</asp:Content>
