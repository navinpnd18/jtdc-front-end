<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="RptInventoryDetails.aspx.cs" Inherits="RptInventoryDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Inventory Details"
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <table>
            <tr>
                <td class="style2">
                    <div class="form-group">
                        <table>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblSelect" Width="100">
                        Request By</asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddUser" CssClass="form-control" runat="server" AutoPostBack="True"
                                        Width="200" OnSelectedIndexChanged="ddUser_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                                        <asp:ListItem Value="1">Head office</asp:ListItem>
                                        <asp:ListItem Value="2">TIC</asp:ListItem>
                                        <asp:ListItem Value="3">Unit</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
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
                                    <%--  <asp:BoundField HeaderText="No. of Items" DataField="NoOfItems" />--%>
                                    <asp:DropDownList ID="ddLocation" CssClass="form-control" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddLocation_SelectedIndexChanged" Width="200">
                                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                                    </asp:DropDownList>
                                    <%--  <asp:BoundField HeaderText="No. of Items" DataField="NoOfItems" />--%>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
                <td>
                    <div class="form-group" runat="server" id="divHotel">
                        <table>
                            <tr>
                                <td class="tdWidth">
                                    <asp:Label runat="server" ID="lblHotelName">
                        Hotel Name</asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddHotelName" CssClass="form-control" runat="server" Width="250"
                                        AutoPostBack="True" OnSelectedIndexChanged="ddHotelName_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
                <td>
                </td>
            </tr>
        </table>
        <table>
            <tr>
                <td>
                    <div>
                        <table>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="Label2" Width="100">
                                            From Date</asp:Label>
                                </td>
                                <td>
                                    <div class="input-group" style="width: 100%">
                                        <asp:TextBox ID="txtFromdate" style="cursor:pointer" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy" TabIndex="3"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </td>
                                <td style="float: left">
                                    <span class="requireed">*</span>
                                </td>
                                <td>
                                </td>
                                <td>
                                </td>
                                <td>
                                    <asp:Label runat="server" ID="Label3">
                                            To Date</asp:Label>
                                </td>
                                <td>
                                    <div class="input-group" style="width: 100%">
                                        <asp:TextBox ID="txtToDate" runat="server" style="cursor:pointer" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                            TabIndex="3"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                                <td>
                                    <div style="width: 70px">
                                        <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                            OnClick="btnShow_Click" Style="float: right" />
                                    </div>
                                </td>
                            </tr>
                        </table>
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
    <div style="float: right" >
   <asp:ImageButton ImageUrl="~/img/Back.png" runat="server" id="ibBack" 
            AlternateText="Back" Height="16px" Width="20px" 
             ToolTip="Back" onclick="ibBack_Click"/>
             </div>
    <div id="viewTable" class="table-responsive">
   
        <asp:GridView ID="gvInvRpt" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                          <asp:HiddenField runat="server" ID="hdnReqIndentMastId" Value='<%#Eval("ReqIndentMastId")%>' />
                    </ItemTemplate>
                </asp:TemplateField>
                  <asp:BoundField DataField="Name" HeaderText="Requested By" />
                <asp:BoundField DataField="OrderBy" HeaderText="Unit Name" />
                <asp:BoundField HeaderText="Location" DataField="LocationName" />

                
                <asp:TemplateField HeaderText="Request No">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbReqNo" runat="server" Text='<%#Eval("ReqIndentNo")%>' OnClick="lbReqNo_Click"  />
                          
                   
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Request Date" DataField="ReqDate" />
                <asp:TemplateField HeaderText="No Of Item(s) Requested">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbReqDts" runat="server" Text='<%#Eval("NoOfItems")%>' OnClick="lbReqDts_Click" />
                       
                        <%-- <asp:HiddenField runat="server" ID="hdnReqIndentNo" Value='<%#Eval("ReqIndentNo")%>' />--%>
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="No Of Item(s) Dispatched">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbDispDtls" runat="server" Text='<%#Eval("NoOfItemsDisp")%>' OnClick="lbDispDtls_Click" />
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="No Of Item(s) Received">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbRcvDtls" runat="server" Text='<%#Eval("NoOfItemRcv")%>' OnClick="lbRcvDtls_Click" />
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
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H4">
                        <asp:Label ID="lblHeader" runat="server" Text="Request Details"></asp:Label></h4>
                </div>
                <div class="modal-body">
                    <div class="addTable">
                        <table >
                            <tr>
                                <td>
                                    <table>
                                        <tr>
                                            <td>
                                                <div>
                                                    <h5>
                                                        <asp:Label ID="lblReqNo" runat="server" Style="float: left; vertical-align: top;
                                                            padding: 0 0 15px 0;"></asp:Label></h5>
                                                </div>
                                            </td>
                                            <td>
                                                <div style="float:right;width:100%">
                                                    <h5>
                                                        <asp:Label ID="lblReqDate" runat="server" Style="float: right; vertical-align: top;
                                                            padding: 0 0 15px 0;"></asp:Label></h5>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <HeaderStyle Width="55px" />
                                            <ItemStyle Width="55px" />
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="ItemCategoryName" HeaderText="Item Category" />
                                        <asp:BoundField HeaderText="Item Sub Category" DataField="ItemSubCategoryName" />
                                        <asp:BoundField HeaderText="Item Name" DataField="ItemName" />
                                        <asp:BoundField HeaderText="No Of Items" DataField="NoOfItems" />
                                        <asp:BoundField HeaderText="No Of Items Damage" DataField="NoOfItemDamage" />
                                        <asp:BoundField HeaderText="Invoice No" DataField="InvoiceNo" />
                                        <asp:BoundField HeaderText="Date" DataField="RcvDate" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                            No Records Found.
                                        </div>
                                    </EmptyDataTemplate>
                                    <HeaderStyle Font-Bold="True" />
                                    <PagerStyle CssClass="paging" />
                                </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnClose" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">

        function pageLoad() {


            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        }
    </script>
</asp:Content>
