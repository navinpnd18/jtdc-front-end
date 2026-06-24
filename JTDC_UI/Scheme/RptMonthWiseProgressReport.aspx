<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="Scheme_RptMonthWiseProgressReport" CodeFile="RptMonthWiseProgressReport.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Monthly Progress Report";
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
                    Year</div>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddYear" runat="server" CssClass="form-control" 
                        TabIndex="1" onselectedindexchanged="ddYear_SelectedIndexChanged">
                        <asp:ListItem>-- All --</asp:ListItem>
                        <asp:ListItem>2011</asp:ListItem>
                        <asp:ListItem>2012</asp:ListItem>
                        <asp:ListItem>2013</asp:ListItem>
                        <asp:ListItem>2015</asp:ListItem>
                        <asp:ListItem>2016</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <label class="col-sm-1 control-label no-padding-right" for="ddMonth">
                    Month</label><div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddMonth" runat="server" CssClass="form-control" TabIndex="2">
                            <asp:ListItem Value="0">-- All --</asp:ListItem>
                            <asp:ListItem Value="1">Jan</asp:ListItem>
                            <asp:ListItem Value="2">Feb</asp:ListItem>
                            <asp:ListItem Value="3">Mar</asp:ListItem>
                            <asp:ListItem Value="4">Apr</asp:ListItem>
                            <asp:ListItem Value="5">May</asp:ListItem>
                            <asp:ListItem Value="6">Jun</asp:ListItem>
                            <asp:ListItem Value="7">Jul</asp:ListItem>
                            <asp:ListItem Value="8">Aug</asp:ListItem>
                            <asp:ListItem Value="9">Sep</asp:ListItem>
                            <asp:ListItem Value="10">Oct</asp:ListItem>
                            <asp:ListItem Value="11">Nov</asp:ListItem>
                            <asp:ListItem Value="12">Dec</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                <label class="col-sm-1 control-label no-padding-right" for="ddDistrict ">
                    District</label><div class="col-sm-2">
                        <span class="colon ">:</span>
                        <asp:DropDownList ID="ddDistrict" runat="server" CssClass="form-control" TabIndex="2">
                            <asp:ListItem Value="0">-- All --</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" CssClass="btn btn-info btn-sm" runat="server" 
                        Text="Show" onclick="btnShow_Click" />
                </div>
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
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="gvRpt" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" onrowdatabound="gvRpt_RowDataBound">
            <Columns>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                    </asp:BoundField>
                <asp:BoundField HeaderText="District" DataField="District" />
                <asp:BoundField HeaderText="Location" DataField="Location" />
                <asp:BoundField HeaderText="Scheme Name" DataField="SchmName" />
                <asp:BoundField HeaderText="Start Date" DataField="StartDate" />
                <asp:BoundField HeaderText="Year" DataField="Year" />
                <asp:BoundField HeaderText="Month" DataField="Month" />
                <asp:BoundField HeaderText="Financial Progress" DataField="FinancialProgress" ItemStyle-HorizontalAlign="Right" />
                <asp:BoundField HeaderText="Physical Progress" DataField="PhyProg" />
                <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Image
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Image runat="server" ID="imgProgress" Height="35" Width="35"  ImageUrl='<%#"../Files/SchemeMonitor/" + Eval("Image")%>'/>
                        <cc1:hovermenuextender id="HoverMenuExtender1" runat="server" popupcontrolid="popupImage"
                            targetcontrolid="imgProgress" offsetx="10" offsety="5" popupposition="Left" popdelay="100"
                            hoverdelay="100">
                                            </cc1:hovermenuextender>
                        <asp:Panel runat="server" ID="popupImage" BorderColor="#E9E9E9" BorderStyle="Solid"
                            BorderWidth="7px" Style="display: none">
                            <asp:Image runat="server" ID="mainImage" ImageUrl='<%#"../Files/SchemeMonitor/" + Eval("Image")%>' />
                        </asp:Panel>
                      
                        <asp:HiddenField ID="hdnImage" runat="server" Value='<%#Eval("Image") %>' />
                        
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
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
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" Visible="true" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
  
</asp:Content>
