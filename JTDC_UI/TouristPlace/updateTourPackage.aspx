<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="updateTourPackage, App_Web_updatetourpackage.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "View Tour Package";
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
        
        .form-group .input-group .input-group-addon span
        {
            line-height: 16px;
        }
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:UpdatePanel ID="udpupdocu" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                        Select Package</label>
                    <div class="col-lg-2 col-sm-4">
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
                <asp:GridView ID="grdPkg" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    DataKeyNames="TourPackageId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPkg_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                            ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkSelectAll" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                            </ItemTemplate>
                            <FooterStyle CssClass="noPrint" />
                            <HeaderStyle Width="35px" />
                            <ItemStyle Width="35px" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="50px" />
                            <ItemStyle Width="50px" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Package Name" DataField="PackageName"></asp:BoundField>
                        <asp:BoundField HeaderText="Valid From" DataField="ValidFrom"></asp:BoundField>
                        <asp:BoundField HeaderText="Valid To" DataField="ValidTo"></asp:BoundField>
                        <%--<asp:TemplateField 
                                       >
        <HeaderTemplate> Validity</HeaderTemplate>
        <ItemTemplate>
          <asp:Label runat="server" id="lblDesc" Text='<%#Eval("ValidFrom") +"      To     " + Eval("ValidTo") %>' ></asp:Label>
        </ItemTemplate>
        <HeaderStyle Width="40%" />
        <ItemStyle Width="40%"  />
      </asp:TemplateField>--%>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Details</HeaderTemplate>
                            <ItemTemplate>
                                <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                                    class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                                <asp:HiddenField ID="hdnIddd" runat="server" Value='<%#Eval("TourPackageId")  %>' />
                            </ItemTemplate>
                            <ControlStyle CssClass="noPrint" />
                            <FooterStyle CssClass="noPrint" />
                            <HeaderStyle Width="75px" />
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                        <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
        <HeaderTemplate> Action</HeaderTemplate>
        <ItemTemplate> 
    <asp:LinkButton ID="Editt" Font-Underline="false" runat="server" 
    ToolTip="Edit"  PostBackUrl='<%# "entryTourPackage.aspx?CId="+Eval("TourPackageId")+ "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"]  %>' ><i class="btn  btn-xs bigger btn-danger  btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110 "></i></asp:LinkButton>
                              
        
        </ItemTemplate>
          <ControlStyle CssClass="noPrint" />
          <FooterStyle CssClass="noPrint" />
        <HeaderStyle Width="75px" />
        <ItemStyle Width="75px"  />
      </asp:TemplateField>--%>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Action</HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="Edit" OnClick="LinkButton1_Click" CommandName='<%#Eval("TourPackageId") %>'
                                    Font-Underline="false" runat="server" ToolTip="Edit"><i class="btn  btn-xs bigger btn-danger  btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110 "></i></asp:LinkButton>
                            </ItemTemplate>
                            <ControlStyle CssClass="noPrint" />
                            <FooterStyle CssClass="noPrint" />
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
            <asp:Button CssClass="btn btn-danger btn-sm" runat="server" Text="Delete" ID="btnDelete"
                OnClick="btnDelete_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpupdocu"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        $('.popUp').popover();

        $(document).ready(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            $('[id$=chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {

                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });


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
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnIddd"]').val(), location_detl_ftr, frm_hit);
            });


        });

        Sys.Application.add_load(function () {
            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'TourPackageDetails.aspx';
                var frm_hit = 400;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnIddd"]').val(), location_detl_ftr, frm_hit);
            });


            $('[id$=chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });

            $("#mainContent_btnDelete").click(function (e) {

                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Delete');
                    e.preventDefault();
                    return;
                }
                if (!confirm('Are you sure you want to Delete?')) {
                    return false;
                }
                else {
                    return true;
                }
            });

        });



 
    </script>
</asp:Content>
