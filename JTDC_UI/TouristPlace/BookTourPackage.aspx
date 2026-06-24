<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="BookTourPackage, App_Web_booktourpackage.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Book Package";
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
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
        <div class="form-group">
            <label class=" col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Select Package</label>
            <div class="col-lg-4 col-sm-6">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlPkgNm" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-sm-1">
                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                    OnClick="btnShow_Click" />
            </div>
        </div>
    </div>
    <div class="clearfix">
    </div>
    <div style="float: right" id="divPagingShow" runat="server" class="margin-15">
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
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive table-striped white-bg"
            DataKeyNames="TourPackageId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPkg_RowDataBound">
            <Columns>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="50px" />
                    <ItemStyle Width="50px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Package Name" DataField="PackageName" ItemStyle-Width="50%">
                </asp:BoundField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Valid From</HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblDescf" Text='<%#Eval("ValidFrom") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Valid To</HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblDesct" Text='<%#Eval("ValidTo") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Details</HeaderTemplate>
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                            class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                        <asp:HiddenField ID="hdnIddd" runat="server" Value='<%#Eval("TourPackageId") %>' />
                        <asp:HiddenField ID="hdnFrom" Value='<%#Eval("ValidFrom") %>' runat="server" />
                        <asp:HiddenField ID="hdnTo" Value='<%#Eval("ValidTo") %>' runat="server" />
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%--<a id="Edit" class="btn btn-xs bigger btn-primary" title="Book" href="EditTourPackage.aspx?TourPkgId=<%# DataBinder.Eval(Container.DataItem,"TourPackageId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>"> Book</a>--%>
                        <asp:LinkButton ID="Edit" OnClick="Edit_Click" CommandName='<%#Eval("TourPackageId") %>'
                            Font-Underline="false" runat="server" ToolTip="Book" Text="Book"><i style="font-style:normal" class="btn  btn-xs bigger btn-danger  btn-primary ">Book</i></asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div class="norecords-found">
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
    <%--<asp:Button CssClass="btn btn-danger btn-sm" runat="server" Text="Delete" 
                ID="btnDelete" onclick="btnDelete_Click"
                            />--%>
    <script type="text/javascript" language="javascript">
        $('.popUp').popover();

        $(document).ready(function () {



            //          $('.viewDetail').click(function () {

            //              debugger;
            //              var location_detl_hdr = 'View details';
            //              var location_detl_body_cnt = 'TourPackageDetails.aspx';
            //              var frm_hit = 750;
            //              var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
            //              //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
            //              //        alert(location_detl_hdr);
            //              //        alert(location_detl_body_cnt);
            //              //        alert(frm_hit);
            //              //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
            //              openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnIddd"]').val() & 'hdnFrom=' + $(this).parent().find('input:hidden[name$="hdnFrom"]').val() & 'hdnTo=' + $(this).parent().find('input:hidden[name$="hdnTo"]').val(), location_detl_ftr, frm_hit);
            //          });


        });
        Sys.Application.add_load(function () {

            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'TourPackageDetails.aspx';
                var frm_hit = 750;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnIddd"]').val() + '&BookingPg=1', location_detl_ftr, frm_hit);
            });


        });


    </script>
</asp:Content>
