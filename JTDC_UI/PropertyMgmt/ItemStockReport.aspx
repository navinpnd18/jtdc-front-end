<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="ItemStockReport.aspx.cs" Inherits="ItemStockReport" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
     MasterTitle = "Unit Wise Stock Details";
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
           width:100px;
       }
             </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <table>
            <tr>
                <td>
                    <div class="form-group">
                        <table>
                            <tr>
                                <td class="tdWidth">
                                    <asp:Label  runat="server" ID="lblSelect">
                        Select Type</asp:Label>
                                </td>
                                <td>
                               <%-- <asp:UpdatePanel ID="upddUser" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>--%>
                                <asp:DropDownList ID="ddUser" CssClass="form-control" runat="server" AutoPostBack="True" Width="200"
                                        OnSelectedIndexChanged="ddUser_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                                        <asp:ListItem Value="1">Head office</asp:ListItem>
                                        <asp:ListItem Value="2">TIC</asp:ListItem>
                                        <asp:ListItem Value="3">Unit</asp:ListItem>
                                    </asp:DropDownList>
                                <%--</ContentTemplate>
                                <Triggers>
                                </Triggers>
                                </asp:UpdatePanel>--%>
                                    
                                </td>
                               
                            </tr>
                        </table>
                    </div>
                </td>
                <td>
                    <div class="form-group" runat="server" id="divLocation">
                        <table>
                            <tr>
                                <td class="tdWidth">
                                    <asp:Label runat="server" ID="lblLocation">
                        Location</asp:Label>
                                </td>
                                <td>
                              <%--  <asp:UpdatePanel runat="server" ID="updLocation">
                                <ContentTemplate>--%>

                              
                                    <asp:DropDownList ID="ddLocation" CssClass="form-control" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddLocation_SelectedIndexChanged" Width="200">
                                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                                     
                                    </asp:DropDownList>
                                    <%-- </ContentTemplate>
                                     <Triggers>
                                     <asp:AsyncPostBackTrigger ControlID="ddUser" EventName="SelectedIndexChanged" />
                                     </Triggers >
                                    </asp:UpdatePanel>--%>
                                </td>
                                <td>
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </div>
                </td>
                <td>
                    <div class="form-group" runat="server" id="divHotel">
                        <table>
                            <tr>
                                <td class="tdWidth">
                                    <asp:Label  runat="server" ID="lblHotelName">
                        Hotel Name</asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddHotelName" CssClass="form-control" runat="server" 
                                        Width="250">
                                        <asp:ListItem Value="0">-- Selec --</asp:ListItem>
                                  
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </div>
                </td>
             
                
            </tr>
        </table>
        <table>
        <tr>
        <td class="tdWidth">
         <label class="col-sm-1 control-label no-padding-right" for="ddlItemCategory" >
                    Item Category</label>
        </td>
         <td>
        <asp:DropDownList ID="ddItemCategory" runat="server" CssClass="form-control" TabIndex="1"  Width="200"
                        AutoPostBack="True" OnSelectedIndexChanged="ddItemCategory_SelectedIndexChanged">
                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                    </asp:DropDownList>
        </td>

        <td >
          <label class="col-sm-1 control-label no-padding-right" for="ddlSubcategory" style="width:150px">
                    Item Sub Category</label>
        </td>
         <td>
        <asp:DropDownList ID="ddItemSubCategory" runat="server" CssClass="form-control" 
                 TabIndex="1"  Width="200">
                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                    </asp:DropDownList>
        </td>
        <td >
                <div>
                <asp:Button ID="btnShow" runat="server" Text="Show" 
                        cssClass="btn btn-success btn-sm" onclick="btnShow_Click" />
                        </div>
                </td>
        </tr>
        </table>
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
  
   
        <asp:GridView ID="gvItemStock" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="ItemStockEntryId" HeaderStyle-CssClass="GVHeader">
            <Columns>
                
                <asp:TemplateField HeaderText="Sl#">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                        <asp:HiddenField runat="server"  ID="hdnItemStockEntryId" Value='<%#Eval("ItemStockEntryId")%>'/>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:BoundField DataField="OrderBy" HeaderText="Type" />
                 <asp:BoundField DataField="Name" HeaderText="Name" />
                  <asp:BoundField DataField="LocationName" HeaderText="Location" />
                <asp:BoundField HeaderText="Item Category" DataField="ItemCategoryName" />
                <asp:BoundField HeaderText="Item Subcategory" DataField="ItemSubCategoryName" />
                <asp:BoundField HeaderText="Item Name" DataField="ItemName" />
                <%--  <asp:BoundField HeaderText="No. of Items" DataField="NoOfItems" />--%>
                <asp:BoundField HeaderText="Purchase Date" DataField="PurchaseDate" />
                <asp:BoundField HeaderText="Serial No." DataField="SerialNo" />
                <asp:BoundField HeaderText="Invoice No." DataField="InvoiceNo" />
               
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
    
    
   
    
    <script type="text/javascript" language="javascript">
        // $(document).ready
       
    </script>
          
</asp:Content>
