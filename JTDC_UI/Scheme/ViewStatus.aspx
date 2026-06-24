<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="SchemeMonitoring_ViewStatus" CodeFile="ViewStatus.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "View Status";
        indicate = true;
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
        .tdWidth
        {
            width: 100px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <div class="col-sm-1">
                    District
                </div>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddDistrict" runat="server" CssClass="form-control" TabIndex="1"
                        AutoPostBack="True" OnSelectedIndexChanged="ddDistrict_SelectedIndexChanged">
                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <label class="col-sm-1 control-label no-padding-right" for="ddlSubcategory">
                    Location</label><div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddLocation" runat="server" CssClass="form-control" TabIndex="2"
                            AutoPostBack="True" OnSelectedIndexChanged="ddLocation_SelectedIndexChanged">
                            <asp:ListItem Value="0">-- All --</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                <label class="col-sm-1 control-label no-padding-right" for="ddlSubcategory">
                    Scheme Name</label><div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddSchemeName" runat="server" CssClass="form-control" TabIndex="2">
                            <asp:ListItem Value="0">-- All --</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" CssClass="btn btn-info btn-sm" runat="server" Text="Show"
                        OnClick="btnShow_Click" />
                </div>
            </div>
        </div>
    </div>
    <div style="text-align: right" id="divPagingShow" runat="server">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddSize" runat="server" OnSelectedIndexChanged="ddsize_SelectedIndexChanged"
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
    <div id="viewTable" class="table-responsive" style="overflow-x: scroll;">
        <asp:GridView ID="gvSchemeDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="StatusId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="gvSchemeDetails_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                    </ItemTemplate>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="35px" />
                    <ItemStyle Width="35px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="District" DataField="District" />
                <asp:BoundField HeaderText="Location" DataField="Location" />
                <asp:BoundField HeaderText="Address" DataField="Address" />
                <asp:BoundField HeaderText="Scheme Name" DataField="SchmName" />
                <asp:BoundField HeaderText="Year" DataField="Year" />
                <asp:BoundField HeaderText="Month" DataField="Month" />
                <asp:BoundField HeaderText="Financial Progress" DataField="FinancialProgress" />
                <asp:BoundField HeaderText="Physical Progress" DataField="PhyProg" />
                <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Image
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Image runat="server" ID="imgProgress" Height="35" Width="35" />
                        <cc1:HoverMenuExtender ID="HoverMenuExtender1" runat="server" PopupControlID="popupImage"
                            TargetControlID="imgProgress" OffsetX="10" OffsetY="5" PopupPosition="Left" PopDelay="100"
                            HoverDelay="100">
                        </cc1:HoverMenuExtender>
                        <asp:Panel runat="server" ID="popupImage" BorderColor="#E9E9E9" BorderStyle="Solid"
                            BorderWidth="7px" Style="display: none">
                            <asp:Image runat="server" ID="mainImage" ImageUrl='<%#"../Files/SchemeMonitor/" + Eval("Image")%>' />
                        </asp:Panel>
                        <%--<asp:HiddenField ID="hdnContractorName" runat="server" Value='<%#Eval("ContractorName") %>' />
                            <asp:HiddenField ID="hdnMobileNo" runat="server" Value='<%#Eval("MobileNo") %>' />
                            <asp:HiddenField ID="hdnPhoneNo" runat="server" Value='<%#Eval("PhoneNo") %>' />
                            <asp:HiddenField ID="hdnConstructorAddress" runat="server" Value='<%#Eval("ConstructorAddress") %>' />
                            <asp:HiddenField ID="hdnLicenseNo" runat="server" Value='<%#Eval("LicenseNo") %>' />--%>
                        <asp:HiddenField ID="hdnImage" runat="server" Value='<%#Eval("Image") %>' />
                        <asp:HiddenField ID="hdnMonth" runat="server" Value='<%#Eval("Month") %>' />
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="5%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    HeaderText="DPR Detail" ItemStyle-CssClass="noprint">
                    <ItemTemplate>
                        <%-- <a  id="ancDRPDetail" runat="server" target="_blank"
                                title="Download Document"><%# Eval("DRPDetail")%></a>--%>
                        <asp:LinkButton ID="DownloadLnkDPR" OnClick="DownloadLnkDPR_Click" CommandName='<%#Eval("DRPDetail")%>'
                            class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Link"><%# Eval("DRPDetail")%></asp:LinkButton>
                        <%--<asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("UploadPhoto") %>' />--%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    HeaderText="MB Detail" ItemStyle-CssClass="noprint">
                    <ItemTemplate>
                        <%--    <a id="ancMBDetail" runat="server" target="_blank" title="Download Document">
                            <%# Eval("MBDetail")%></a>--%>
                        <asp:LinkButton ID="DownloadLnkMBDetail" OnClick="DownloadLnkMBDetail_Click" CommandName='<%#Eval("MBDetail")%>'
                            class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Link"><%#Eval("MBDetail")%></asp:LinkButton>
                        <%--<asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("UploadPhoto") %>' />--%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    HeaderText="Bill Detail" ItemStyle-CssClass="noprint">
                    <ItemTemplate>
                        <%--<a id="ancBillDetail" runat="server" target="_blank" title="Download Document">
                            <%# Eval("BillDetail")%></a>--%>
                        <asp:LinkButton ID="DownloadLnkBillDetail" OnClick="DownloadLnkBillDetail_Click"
                            CommandName='<%#Eval("BillDetail")%>' class="btn  btn-xs bigger btn-info" Font-Underline="false"
                            runat="server" ToolTip="Download Link"><%# Eval("BillDetail")%></asp:LinkButton>
                        <%--<asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("UploadPhoto") %>' />--%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    HeaderText="Utilization Certificate" ItemStyle-CssClass="noprint">
                    <ItemTemplate>
                        <%--<a id="ancUCDetail" runat="server" target="_blank" title="Download Document">
                            <%# Eval("UCDetail")%></a>--%>
                        <asp:LinkButton ID="DownloadLnkUCDetail" OnClick="DownloadLnkUCDetail_Click" CommandName='<%#Eval("UCDetail")%>'
                            class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Link"> <%# Eval("UCDetail")%></asp:LinkButton>
                        <%--<asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("UploadPhoto") %>' />--%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    HeaderText="Black List" ItemStyle-CssClass="noprint">
                    <ItemTemplate>
                        <%--  <a id="ancBL" runat="server" target="_blank" title="Download Document">
                            <%# Eval("BlackList")%></a>--%>
                        <asp:LinkButton ID="DownloadLnkBL" OnClick="DownloadLnkBL_Click" CommandName='<%#Eval("BlackList")%>'
                            class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Link"><%# Eval("BlackList")%></asp:LinkButton>
                        <%--<asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("UploadPhoto") %>' />--%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint" HeaderText="Edit">
                    <ItemTemplate>
                        <%-- <a id="Edit" class="btn btn-xs bigger btn-primary" href="AddStatus.aspx?SId=<%# DataBinder.Eval(Container.DataItem,"StatusId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddSize.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                        <asp:LinkButton ID="Edit" ToolTip="Edit" runat="server" Text="" OnClick="Edit_Click"
                            CommandName='<%#Eval("StatusId") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                </i></asp:LinkButton>
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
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
        <uc1:Pagingnation ID="uclPager" runat="server" Visible="true" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <div class="row">
        <div class="col-sm-1">
            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger btn-sm"
                OnClick="btnDelete_Click" />
        </div>
    </div>
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H4">
                        <asp:Label ID="lblHeader" runat="server" Text="Constructor Details"></asp:Label></h4>
                </div>
                <div class="modal-body">
                    <div class="addTable">
                        <div class="addTable">
                            <table border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="30%">
                                        <strong>Name</strong>
                                    </td>
                                    <td width="2%">
                                        :
                                    </td>
                                    <td width="68%">
                                        <asp:Label ID="lblConstructorName" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <strong>Mobile No</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblMobileNo" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <strong>Phone No</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPhoneNo" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <strong>Address</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblAddress" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <strong>License No</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblLicense" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnClose" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
