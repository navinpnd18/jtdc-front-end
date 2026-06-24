<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="UploadVirtualTourView" CodeFile="UploadVirtualTourView.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        //        printMe = true;
        MasterTitle = "Upload Property Document" 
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:UpdatePanel ID="udpRoomType" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Unit Name</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                        </div>
                        <label class="col-lg-1 col-sm-2">
                            Type</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rbtnType" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Value="1" Selected="True">Photo</asp:ListItem>
                                <asp:ListItem Value="2">Document</asp:ListItem>
                                <asp:ListItem Value="3">Virtual Tour</asp:ListItem>
                                <asp:ListItem Value="4">Video</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                OnClick="btnShow_Click" />
                        </div>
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
                <asp:GridView ID="grdDocument" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    DataKeyNames="HotelDocumentID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdDocument_RowDataBound">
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
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="55px" />
                            <ItemStyle Width="55px" />
                        </asp:BoundField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                Download Document</HeaderTemplate>
                            <ItemTemplate>
                                <%--  <div id="divDoc" runat="server">
                                   <%-- <a class="btn btn-xs bigger btn-info" id="anchView" runat="server" target="_blank"
                                        title="View Document"></a>--%>
                                <%-- </div>--%>
                                <asp:LinkButton ID="DownloadLnk" OnClick="Download_Click" CommandName='<%#Eval("DocumentName")%>'
                                    class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                               <%-- <asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("DocumentName") %>' />--%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Description" DataField="Description"></asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                Action</HeaderTemplate>
                            <ItemTemplate>
                                <%--<a id="Edit" class="btn btn-xs bigger btn-primary" title="Edit" href="UploadVirtualTour.aspx?DId=<%# DataBinder.Eval(Container.DataItem,"HotelDocumentID") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                                <asp:LinkButton ID="Edit" runat="server" OnClick="Action_Click" ToolTip="Action"
                                    CommandName='<%#Eval("HotelDocumentID") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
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
            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger btn-sm"
                OnClick="btnDelete_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
   <%-- <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpRoomType"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>--%>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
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
            $("#mainContent_btnShow").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlHotelName', 'Unit Name')) {
                    return false;
                };
            });
        }
    </script>
</asp:Content>
