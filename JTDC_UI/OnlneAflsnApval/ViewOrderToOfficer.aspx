<%--#region Page Info
//**********************************************************************************************
// File Name             : ViewOrderToOfficer.aspx
// Description           : This page display Issued Form by Director JTDC
// Created by            :  Subhashree Chinaray
// Created on            :  28/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_ViewOrderToOfficer" CodeFile="ViewOrderToOfficer.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript" language="javascript">
    MasterTitle = "View Office Order";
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
<div class="clearfix">
    </div>
    <div class="table-responsive">
        <div class="searchTable">
            <table border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td>
                        Enter Registration No
                    </td>
                    <td align="center" width="10">
                        :
                    </td>
                    <td width="200">
                        <asp:TextBox ID="txtRegdNo" runat="server" CssClass="form-control"></asp:TextBox>
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtRegdNo"
                            FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars" ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                    <td width="15">
                        &nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                            OnClick="btnShow_Click" />
                    </td>
                </tr>
            </table>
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
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="grdHotelAffl" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="intAgencyId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdHotelAffl_RowDataBound">
            <Columns>
                <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>--%>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="3%" />
                    <ItemStyle Width="3%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Regd No" DataField="vchAgencyRegNo">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                 <asp:BoundField HeaderText="Apply Date" DataField="CreatedOn" DataFormatString="{0:dd-MMM-yyyy}">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Agency Name" DataField="vchAgencyName">
                    <ItemStyle Width="15%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Establish Date"
                    DataField="dtmEstablishDt">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <%--<asp:TemplateField>
                    <HeaderTemplate>
                        Verify Status
                    </HeaderTemplate>
                    <ItemTemplate>
                        
                   
                    </ItemTemplate>
                    <ItemStyle Width="5%" />
                </asp:TemplateField>--%>
                <asp:BoundField HeaderText="Dist From Bus Stand" DataField="vchDistFrmBusStand">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Dist From Airport" DataField="vchDistFrmAirPort">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Dist From RailWay" DataField="vchDistFromRailwayStatn">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Registration Details
                    </HeaderTemplate>
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="Registration Detail"><i
                            class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                        <asp:HiddenField ID="hdnintAgencyId" runat="server" Value='<%#Eval("intAgencyId") %>' />
                        <asp:HiddenField ID="hdnbitIsIssued" runat="server" Value='<%#Eval("bitIsIssued") %>' />
                        <asp:HiddenField ID="hdnVerifyReport" runat="server" Value='<%#Eval("bitIsVeriReport") %>' />
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="5%" />
                </asp:TemplateField>
                 <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Print Order
                    </HeaderTemplate>
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary IssueFOrder" runat="server" id="AnchViewOrder" href="#" title="Print Order"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                        <asp:HiddenField ID="hdnAgencyId" runat="server" Value='<%#Eval("intAgencyId") %>' />
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="5%" />
                </asp:TemplateField>
                 <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        View Inspection Report
                    </HeaderTemplate>
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewInsRpt" href="#" title="View Inspection Report" ID="anchActionInspectRpt" runat="server"><i
                         class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                        <asp:HiddenField ID="hdnVerifyAgencyId" runat="server" Value='<%#Eval("intAgencyId") %>' />
                       
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="5%" />
                </asp:TemplateField>

                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Submit Inspection Report
                    </HeaderTemplate>
                    <ItemTemplate>
                    <asp:Label ID="lblVsts" runat="server" Text=""></asp:Label>
                     <a href="#" ID="anchAction" title="Submit Inspection Report"  runat="server" class="viewDetail1" data-profileid='<%#String.Format("{0}",Eval("intAgencyId"))%>'>
                            <i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                     <%-- <asp:LinkButton ID="anchAction" class="viewDetail1" runat="server" ToolTip="Verify Order" PostBackUrl='<%#"~/OnlneAflsnApval/VerifyOrder.aspx?AgencyId="+Eval("intAgencyId")+
                       "&IssueOrder=1"+"&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
               --%>       <%-- <asp:LinkButton ID="LinkButton1" class="viewDetail1" runat="server" ToolTip="Verify Order" PostBackUrl='<%#"~/OnlneAflsnApval/VerifyOrder.aspx?AgencyId="+Eval("intAgencyId")+
                       "&IssueOrder=1"+"&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
               --%>       <%-- "&linkm=G15&linkn=30&btn=17&tab=133"--%>
                         <%-- <a class="btn btn-xs bigger btn-primary IssueFOrder" href="#" title="Issue Order"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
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
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>

    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'ViewDetailRequestedFormForAgencyRegd.aspx';
                var frm_hit = 850;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?intAgencyId=' + $(this).parent().find('input:hidden[name$="hdnintAgencyId"]').val(), location_detl_ftr, frm_hit);
            });
            $('.IssueFOrder').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'IssueOrder.aspx';
                var frm_hit = 550;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?AgencyId=' + $(this).parent().find('input:hidden[name$="hdnAgencyId"]').val(), location_detl_ftr, frm_hit);
            });



            var location_detl_hdr1 = 'Verify Report';
            var location_detl_body_cnt1 = 'VerifyOrder.aspx';
            var frm_hit1 = 650;
            var location_detl_ftr1 = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail1').click(function () {
                var thisId = $(this).attr('data-ProfileID');
                //alert('<%= Request.QueryString["linkm"].ToString() %>');
                var x = '&linkm=<%= Request.QueryString["linkm"].ToString() %>&linkn=<%= Request.QueryString["linkn"].ToString() %>&btn=<%= Request.QueryString["btn"].ToString() %>&tab=<%= Request.QueryString["tab"].ToString() %>';
                //                alert(x);
                openPageModal(location_detl_hdr1, location_detl_body_cnt1 + "?AgencyId=" + thisId + x, location_detl_ftr1, frm_hit1);
            });
            $('.viewInsRpt').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'ViewInspectionReport.aspx';
                var frm_hit = 350;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());

                openPageModal(location_detl_hdr, location_detl_body_cnt + '?intAgencyId=' + $(this).parent().find('input:hidden[name$="hdnVerifyAgencyId"]').val(), location_detl_ftr, frm_hit);
            });

        }
    </script>
</asp:Content>

