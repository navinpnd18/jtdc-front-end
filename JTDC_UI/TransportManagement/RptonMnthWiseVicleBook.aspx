<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TransportManagement_RptonMnthWiseVicleBook" CodeFile="RptonMnthWiseVicleBook.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    printMe = true;
    backMe = true;
    MasterTitle = "Transporter Wise Monthly Vehicle Booking";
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
                    Transporter</label>
                <div class="col-md-3 col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlTrnspot" runat="server" CssClass="form-control">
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
        <asp:GridView ID="grdCatgoryDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdCatgoryDtls_RowDataBound">
            <Columns>
                <asp:BoundField HeaderText="SL #" ItemStyle-Width="5%">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Transporter" NullDisplayText="-" DataField="TransporterName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <%--<asp:BoundField HeaderText="Total Booking" NullDisplayText="-" DataField="OperationStatus">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                </asp:BoundField>--%>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            Total Booking</HeaderTemplate>
                                        <ItemTemplate>
                                             <%--<a href="RptonMnthWiseVicleBookInner.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"TransporterId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>" target="_blank">
                                                
                                            <asp:Label ID="lblLabel" runat="server" Text='<%#Eval("OperationStatus") %>'></asp:Label>
                                            </a>--%>
                                            <asp:LinkButton ID="LnkCancel" OnClick="LnkCancel_Click" CommandName='<%#Eval("TransporterId") %>'
                            Font-Underline="false" runat="server" ToolTip="Total Booking"><%#Eval("OperationStatus") %></asp:LinkButton>

                                         <%--<asp:HiddenField ID="hdnIDTkt" runat="server" Value='<%#Eval("BookingId") %>'/>--%>
                                            
                                        </ItemTemplate>
                                        <HeaderStyle Width="75px" />
                                    <ItemStyle Width="75px"  />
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
</asp:Content>

