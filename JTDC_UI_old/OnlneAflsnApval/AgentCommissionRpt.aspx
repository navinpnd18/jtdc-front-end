<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" EnableEventValidation="true"
    AutoEventWireup="true" CodeFile="AgentCommissionRpt.aspx.cs" Inherits="AgentCommissionRpt" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Agent Commission Report";
        printMe = true;
        backMe = true;
    </script>
    <style type="text/css">
        .page-numbers {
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

            .page-numbers.current {
                background-color: #2283c5;
                border: 1px solid #d4dfe3;
                color: white;
                font-weight: bold;
            }

            .page-numbers.next, .page-numbers.prev {
                border: 1px solid #d4dfe3;
                font-size: 10pt;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="clearfix">
    </div>
    <div class="table-responsive">
        <div class="searchTable">
            <table border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td>Agent
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlAgent" AutoPostBack="true" OnSelectedIndexChanged="ddlAgent_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                    </td>
                    <td>Finacial Year</td>
                     <td>
                    <asp:DropDownList ID="ddlYr" runat="server" OnSelectedIndexChanged="ddlAgent_SelectedIndexChanged"
                        AutoPostBack="true">
                        <asp:ListItem Value="0" Selected="True">Select Year</asp:ListItem>
                        <asp:ListItem Value="1">2019-2020</asp:ListItem>
                        <asp:ListItem Value="2">2020-2021</asp:ListItem>
                        <asp:ListItem Value="3">2021-2022</asp:ListItem>
                    </asp:DropDownList>
                         </td>
                </tr>
                <tr>
                    <%--<td width="10%">
                        <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                            OnClick="btnShow_Click" />
                    </td>--%>
                </tr>
            </table>
        </div>
    </div>
    <div style="float: right" id="divPagingShow" runat="server" visible="false">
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
        <asp:GridView ID="grdHotelAffl" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowCreated="grdHotelAffl_RowCreated">
            <Columns>
                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="3%">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Months" DataField="Months">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Hotel Name" DataField="HotelName">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Total Amt Sales" DataField="TotalAmtSales">
                    <ItemStyle Width="15%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Comm.Per" DataField="CommPer">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Commission" DataField="Commission">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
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
    <div style="float: right;" class="noPrint" id="divPaging" visible="false" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <script type="text/javascript" language="javascript">



        Sys.Application.add_load(function () {

            //            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            //            function EndRequestHandler(sender, args) {
            //                if (args.get_error() != undefined) {
            //                    args.set_errorHandled(true);
            //                }
            //            }

            $('.viewDetail').click(function () {

                debugger;
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'reportOnHotelAfiiDetail.aspx';
                var frm_hit = 850;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?intpropertyid=' + $(this).parent().find('input:hidden[name$="hdnintpropertyid"]').val(), location_detl_ftr, frm_hit);
            });


            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            $("#mainContent_btnShow").click(function (e) {
                validate();
            });

            function validate() {
                if (($('#mainContent_txtfromdt').val() != "")) {
                    if (!BlankTextBox('mainContent_txtodt', 'To date')) {
                        return false;
                    };
                }
                if (($('#mainContent_txtodt').val() != "")) {

                    if (!BlankTextBox('mainContent_txtfromdt', 'From date')) {
                        return false;
                    };
                }

                if (!CompareDateRange('mainContent_txtfromdt', 'mainContent_txtodt', 'From date', 'To date')) {
                    return false;
                };
            }


        });

    </script>
</asp:Content>
