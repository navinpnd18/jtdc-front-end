<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ViewAuthority" CodeFile="ViewAuthority.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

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
<div class="table-responsive">
        <div class="well well-sm custom_color">
            <div class="addTable">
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
            
                        <div class="viewTable" id="viewTable">                           
                                   <asp:GridView AllowPaging="true" ID="grdApproval" EmptyDataText="No Record(s) Found..!!!"
                                    EmptyDataRowStyle-CssClass="noData" AutoGenerateColumns="false" runat="server"
                                    DataKeyNames="ApprovalId" onrowdatabound="grdApproval_RowDataBound" >
                                    <EmptyDataRowStyle CssClass="noData"></EmptyDataRowStyle>
                                    <Columns>
                                        <asp:BoundField HeaderText="Sl#"  HeaderStyle-Width="2%" ItemStyle-Width="2%" />
                                      
                                        <asp:BoundField DataField="GLinkName" HeaderText="Global Link" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:BoundField DataField="PLinkName" HeaderText="Primary Link" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:BoundField DataField="Component" HeaderText="Component" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                        <asp:BoundField DataField="NoOfApproval" HeaderText="No of Approval" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                        <asp:TemplateField HeaderText="Approved Designation" ItemStyle-CssClass="noPadding" >
                                            <ItemTemplate>
                                                 <asp:GridView AllowPaging="false" ID="grdApprovedDesg" EmptyDataText="No Record(s) Found..!!!"
                                                    EmptyDataRowStyle-CssClass="noData" AutoGenerateColumns="false" runat="server"
                                                    DataKeyNames="TagId" onrowdatabound="grdApprovedDesg_RowDataBound" Width="100%" >
                                                    <Columns>  
                                                        <asp:BoundField DataField="LevelName" HeaderText="Approval Level" ItemStyle-Width="50%" />
                                                        <asp:BoundField DataField="DesigNm" HeaderText="Designation" />                                                                                                                                                                                        
                                                    </Columns>
                                                    
                                                    <PagerStyle HorizontalAlign="Right" CssClass="paging noPrint" />
                                                    <PagerSettings Mode="NumericFirstLast" NextPageText="Next" FirstPageText="First"
                                                        LastPageText="Last" PreviousPageText="Prev" />
                                                </asp:GridView>
                                            </ItemTemplate>
                                        </asp:TemplateField>                                                                            
                                    </Columns>
                                    <PagerStyle HorizontalAlign="Right" CssClass="paging noPrint" />
                                    <PagerSettings Mode="NumericFirstLast" NextPageText="Next" FirstPageText="First"
                                        LastPageText="Last" PreviousPageText="Prev" />
                                </asp:GridView>
                    
                        </div>
                   <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                                        <uc1:pagingnation ID="uclPager" runat="server" />
                                        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                                    </div>

            </div>
            </div>
            </div>
</asp:Content>
