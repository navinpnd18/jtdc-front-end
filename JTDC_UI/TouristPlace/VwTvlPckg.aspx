<%--#region Page Info
//**********************************************************************************************
// File Name             :  VwTvlPckg.aspx.cs
// Description           :  This page View Package details
// Created by            :  Abhishek Behera
// Created on            :  19/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                              1                           23/05/2015          Subhashree Chinaray             Changes in service implementation for successful buiild the page
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_LocalSitePackage
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="VwTvlPckg, App_Web_vwtvlpckg.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "View Package";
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
                        Package Name</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlpackagename" runat="server" CssClass="form-control" TabIndex="1">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-1">
                        <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" TabIndex="2"
                            Text="Show" OnClick="btnShow_Click" />
                    </div>
                </div>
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
            <div id="viewTable">
                <asp:GridView ID="grdPackage" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    DataKeyNames="LocalSitePackageId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPackage_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                            ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkSelectAll" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                            </ItemTemplate>
                            <HeaderStyle Width="35px" />
                            <ItemStyle Width="35px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Package Name" DataField="PackageName"></asp:BoundField>
                        <%-- <asp:BoundField HeaderText="Description" DataField="Description"></asp:BoundField>--%>
                        <asp:BoundField HeaderText="Valid From" DataField="VFromDate"></asp:BoundField>
                        <asp:BoundField HeaderText="Valid To" DataField="VToDate"></asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Details</HeaderTemplate>
                            <ItemTemplate>
                                <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                                    class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                                <asp:HiddenField ID="hdnID" runat="server" Value='<%#Eval("LocalSitePackageId") %>' />
                            </ItemTemplate>
                            <HeaderStyle Width="75px" />
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Action</HeaderTemplate>
                            <ItemTemplate>
                                <%-- <a id="Edit" class="btn btn-xs bigger btn-primary" href="AddTrvlPckg.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"LocalSitePackageId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>&PkgNm=<%=ddlpackagename.SelectedValue%>">
                                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                               <asp:LinkButton ID="Edit" OnClick="Edit_Click" CommandName='<%#Eval("LocalSitePackageId") %>'
                                    Font-Underline="false" runat="server" ToolTip="Edit"><i class="btn  btn-xs bigger btn-danger  btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110 "></i></asp:LinkButton>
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
                <%--<table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="50">
                        SL #</th>
                    <th>
                        Package Name</th>
                    <th width="20%">
                        Description</th>
                    <th width="15%">
                        Bus Included</th>
                   
                    <th>
                        Price</th>
                    <th class="noPrint" width="70">
                        Edit</th>
                   
                </tr>
            </thead>
            <tr>
                <td>


                    1</td>
                <td>
                    Netrahat Tour</td>
                <td>
                   Ranchi-Netarhat-Betla-Ranchi....<asp:LinkButton 
                        ID="LinkButton1" runat="server" >More</asp:LinkButton>
                </td>
          <td>
                    DFtytg657</td>
               
                <td>
                10899</td>
                <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="addRoomType.aspx" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                </td>
                
            </tr>
            <tr>
                <td>


                    2</td>
                <td>
                    Deoghar Tour</td>
                <td>
                   Ranchi-Netarhat-Betla-Ranchi....<asp:LinkButton 
                        ID="LinkButton2" runat="server" >More</asp:LinkButton>
                </td>
          <td>
                    DFtytg657</td>
               
                <td>
                10899</td>
                <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="addRoomType.aspx" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                </td>
                
            </tr>
        </table>--%>
            </div>
            <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                <uc1:Pagingnation ID="uclPager" runat="server" />
                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
            </div>
            <asp:Button CssClass="btn btn-danger btn-sm" runat="server" Text="Delete" ID="btnDelete"
                OnClick="btnDelete_Click" TabIndex="3" />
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
    &nbsp<%--;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>--%>
    <br />
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
        
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            
        });
        Sys.Application.add_load(function () {
            $('.viewDetail').click(function () {
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'LocalSiteDetails.aspx';
                var frm_hit = 450;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?SId=' + $(this).parent().find('input:hidden[name$="hdnID"]').val(), location_detl_ftr, frm_hit);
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
            debugger;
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
