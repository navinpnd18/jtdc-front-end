<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="VisitorReviewStatus" CodeFile="VisitorReviewStatus.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Visitor Review";
        printMe = true;
   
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
    <div style="float: right" id="divPagingShow" runat="server" class="margin-15">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged1">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
        </span>
        <asp:HiddenField ID="hdnTotalCount" runat="server" />
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div id="viewTable" class="table-responsive">
                <asp:GridView ID="grdReview" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive table-striped white-bg"
                    DataKeyNames="ReviewId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdReview_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="55px" />
                            <ItemStyle Width="5%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Property Name" DataField="HotelNm">
                            <ItemStyle Width="10%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Visitor Name" DataField="CustomerNm">
                            <ItemStyle Width="15%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Review Title" DataField="TitleReview">
                            <ItemStyle Width="25%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Status">
                            <ItemStyle Width="10%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Review Date and Time" DataField="PflImgPath">
                            <ItemStyle Width="25%" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Details
                            </HeaderTemplate>
                            <ItemTemplate>
                                <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                                    class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                                <asp:HiddenField ID="hdnReviewId" runat="server" Value='<%#Eval("ReviewId") %>' />
                                <asp:HiddenField ID="hdnApproveSts" runat="server" Value='<%#Eval("ApproveSts") %>' />
                                <asp:HiddenField ID="hdnRejectSts" runat="server" Value='<%#Eval("RejectSts") %>' />
                            </ItemTemplate>
                            <ControlStyle CssClass="noPrint"></ControlStyle>
                            <FooterStyle CssClass="noPrint"></FooterStyle>
                            <HeaderStyle Width="100px" />
                            <ItemStyle Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Action
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--  PostBackUrl='<%#"~/ManageUser/takeActionCustomerReview.aspx?ReviewId="+Eval("ReviewId")+"&linkm=G16&linkn=68&btn=103&tab=169"%>'--%>
                                <asp:LinkButton ID="anchAction" runat="server" OnClick="Action_Click" ToolTip="Action"
                                    CommandName='<%#Eval("ReviewId") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                                <%--<asp:HiddenField ID="hdnRTIId" runat="server" Value='<%#Eval("ReviewId") %>'/>--%>
                            </ItemTemplate>
                            <ControlStyle CssClass="noPrint"></ControlStyle>
                            <FooterStyle CssClass="noPrint"></FooterStyle>
                            <HeaderStyle Width="100px" />
                            <ItemStyle Width="10%" />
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
        </ContentTemplate>
    </asp:UpdatePanel>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <script type="text/javascript" language="javascript">

        Sys.Application.add_load(function () {
            $('.viewDetail').click(function () {

                debugger;
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'CustomerReviewDetails.aspx';
                var frm_hit = 550;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?ReviewId=' + $(this).parent().find('input:hidden[name$="hdnReviewId"]').val(), location_detl_ftr, frm_hit);
            });
        });

        function pageLoad() {
            $('.viewDetail').click(function () {

                debugger;
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'CustomerReviewDetails.aspx';
                var frm_hit = 550;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?ReviewId=' + $(this).parent().find('input:hidden[name$="hdnReviewId"]').val(), location_detl_ftr, frm_hit);
            });

        }

    </script>
</asp:Content>
