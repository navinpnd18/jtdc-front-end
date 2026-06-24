<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" enableeventvalidation="false" inherits="HotelManagement_MnthWiseHotelOcupncyRpt" CodeFile="MnthWiseHotelOcupncyRpt.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Never" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Month Wise Hotel Occupancy";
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
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-1 col-sm-1">
                            Year</label>
                        <div class="col-md-2 col-sm-2">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlYr" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                        </div>
                        <label class="col-lg-1 col-sm-1">
                            Month</label>
                        <div class="col-md-2 col-sm-2">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control">
                                <asp:ListItem Value="1" Text="JAN"></asp:ListItem>
                                <asp:ListItem Value="2" Text="FEB"></asp:ListItem>
                                <asp:ListItem Value="3" Text="MAR"></asp:ListItem>
                                <asp:ListItem Value="4" Text="APR"></asp:ListItem>
                                <asp:ListItem Value="5" Text="MAY"></asp:ListItem>
                                <asp:ListItem Value="6" Text="JUN"></asp:ListItem>
                                <asp:ListItem Value="7" Text="JUL"></asp:ListItem>
                                <asp:ListItem Value="8" Text="AUG"></asp:ListItem>
                                <asp:ListItem Value="9" Text="SEP"></asp:ListItem>
                                <asp:ListItem Value="10" Text="OCT"></asp:ListItem>
                                <asp:ListItem Value="11" Text="NOV"></asp:ListItem>
                                <asp:ListItem Value="12" Text="DEC"></asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <%--<div class="col-sm-2">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" />
                </div>
            </div>
            <div class="form-group">--%>
                        <label class="col-lg-1 col-sm-1">
                            Hotel</label>
                        <div class="col-md-3 col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlHotel" runat="server" CssClass="form-control">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <div class="col-sm-1">
                            <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                OnClick="btnShow_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <div style="width: inherit; height: 40px;" align="right">
                <asp:ImageButton ID="img_export" runat="server" ToolTip="Expert to Excel" ImageUrl="~/img/Excel-icon.png"
                    Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnClick="img_export_Click" />
               <%-- <asp:ImageButton ID="imgPdf" runat="server" ToolTip="Create PDF" ImageUrl="~/img/pdf_image.png"
                    Height="25" Width="30" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnInit="imgPdf_Init" OnClick="imgPdf_Click" />--%>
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
                    <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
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
                <div id="divReport" runat="server">
                    <asp:GridView ID="grdCatgoryDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdCatgoryDtls_RowDataBound">
                        <Columns>
                            <asp:BoundField HeaderText="SL #" ItemStyle-Width="5%">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Hotel" NullDisplayText="-" DataField="UnitName">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Total Occupancy" NullDisplayText="-" DataField="TotalRooms">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    Detail</HeaderTemplate>
                                <ItemTemplate>
                                    <%--<a id="Edit" class="btn btn-xs bigger btn-primary" href="MnthWiseHotelOcupncyRptChild.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"PropertyID") %>&Month=<%# ddlMonth.SelectedValue %>&Year=<%# ddlYr.SelectedValue %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">--%>
                                    <%--<i class="ace-icon fa fa-eye icon-only bigger-110"></i></a>--%>
                                    <asp:LinkButton ID="Edit" OnClick="Edit_Click" CommandName='<%#Eval("PropertyID")+","+Eval("CityID") %>'
                                        Font-Underline="false" runat="server" ToolTip="Detail"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-eye icon-only bigger-110"></i></asp:LinkButton>
                                    <asp:HiddenField ID="HdnPropertyID" runat="server" Value='<%#Eval("PropertyID") %>' />
                                </ItemTemplate>
                                <HeaderStyle Width="5%" />
                                <ItemStyle Width="5%" />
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
</asp:Content>
