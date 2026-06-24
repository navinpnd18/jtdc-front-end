<%--#region Page Info
//**********************************************************************************************
// File Name             : ReportOnUnitWiseOccu.aspx
// Description           : This page display report on unit wise hotel occupancy
// Created by            :  Subhashree Chinaray
// Created on            :  17/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_PRO_HOTEL_BOOKING_REPORT
// **********************************************************************************************'*****************
#endregion--%>

<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="ReportOnUnitWiseOccu.aspx.cs"  Inherits="HotelManagement_ReportOnUnitWiseOccu" EnableViewStateMac="false" ViewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" lang="javascript">
        MasterTitle = "Unitwise hotel report";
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="clearfix">
            </div>
            <div class="table-responsive">
                <div class="searchTable">
                    <table border="0" cellpadding="0" cellspacing="0">
                        <tr>
                            <td>
                                Choose duration
                            </td>
                            <td>
                                :
                            </td>
                            <td width="50%">
                                <asp:RadioButtonList ID="rdoUnit" RepeatDirection="Horizontal" runat="server" Width="100%">
                                    <asp:ListItem Value="1"> Last One Month </asp:ListItem>
                                    <asp:ListItem Value="2"> Last Six Month</asp:ListItem>
                                    <asp:ListItem Value="3"> Last One Year</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                            <td>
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
            <div style="width: inherit; height: 40px;" align="right">
                <asp:ImageButton ID="img_export" runat="server" ToolTip="Export to Excel" ImageUrl="~/img/Excel-icon.png"
                    Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnClick="img_export_Click" />
                <%--<asp:ImageButton ID="imgPdf" runat="server" ToolTip="Export to PDF" ImageUrl="~/img/pdf_image.png"
            Height="25" Width="30" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
            OnInit="imgPdf_Init" OnClick="imgPdf_Click" />--%>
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
                <h5>
                    <asp:Label ID="lblmsg" runat="server"></asp:Label></h5>
                <div id="divReport" runat="server" visible="True">
                    <asp:GridView ID="grdUnitwiseHtl" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdUnitwiseHtl_RowDataBound">
                        
                        <Columns>
                            <asp:BoundField HeaderText="Sl #">
                                <HeaderStyle Width="3%" />
                                <ItemStyle Width="3%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    Hotel Name</HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblhtlnm" runat="server" Text='<%#Eval(" PropertyName") %>'></asp:Label>
                                </ItemTemplate>
                                
                                <HeaderStyle Width="30%"/>
                                <ItemStyle Width="30%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="No of Booking" DataField="NoofBooking">
                                <ItemStyle Width="25%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    Detail</HeaderTemplate>
                                <ItemTemplate>
                                    <a id="Edit" class="btn btn-xs bigger btn-primary" href="ReportOnUnitWiseOccuPart1.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"PropertyID") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                                        <i class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                                    <asp:HiddenField ID="HdnPropertyID" runat="server" Value='<%#Eval("PropertyID") %>' />
                                </ItemTemplate>
                                <HeaderStyle Width="5%" />
                                <ItemStyle Width="5%" />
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
            </div>
            <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                <uc1:Pagingnation ID="uclPager" runat="server" />
                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpProperty"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
  <%--  <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        }); 
    </script>--%>
</asp:Content>
