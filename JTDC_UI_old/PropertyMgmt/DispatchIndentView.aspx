<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="DispatchIndentView.aspx.cs" Inherits="DispatchIndentView" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Dispatch Indent"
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
        .form-control
        {}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   <div class="searchTable">
        <table>
            <tr>
                <td class="style2">
                    <div class="form-group">
                        <table>
                            <tr>
                                <td >
                                    <asp:Label runat="server" ID="lblSelect" Width="100">
                        Request By</asp:Label>
                                </td>
                                <td>
                                   
                                    <asp:DropDownList ID="ddUser" CssClass="form-control" runat="server" AutoPostBack="True"
                                        Width="200" OnSelectedIndexChanged="ddUser_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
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
                                    
                                    <asp:DropDownList ID="ddLocation" CssClass="form-control" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddLocation_SelectedIndexChanged" Width="200">
                                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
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
                    <div class="form-group" runat="server" id="divHotel">
                        <table>
                            <tr>
                                <td class="tdWidth">
                                    <asp:Label runat="server" ID="lblHotelName">
                        Hotel Name</asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddHotelName" CssClass="form-control" runat="server" Width="250"
                                        AutoPostBack="True" 
                                        onselectedindexchanged="ddHotelName_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- Selec --</asp:ListItem>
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
                <td class="style1">
                    <div>
                        <div class="form-group" runat="server" id="divReqIndent" visible="false" >
                            <table>
                                <tr>
                                    <td>
                                       <asp:Label runat="server" ID="Label1" Width="100">
                                            Request No.</asp:Label>
                                            </td>
                                            <td>
                                        <div  >
                                            <asp:DropDownList ID="ddRequestNo" runat="server" CssClass="form-control" Width="200">
                                                <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        </td>
                                         <td>
                                    <span class="requireed">*</span>
                                </td>
                                        <td>
                                        <div>
                                            <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                                OnClick="btnShow_Click" />
                                        </div>
                                    </td>
                                   
                                </tr>
                            </table>
                        </div>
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
            <asp:GridView ID="gvDispIndent" runat="server" class="table table-bordered table-condensed"
                AutoGenerateColumns="False" onrowdatabound="gvDispIndent_RowDataBound">
                <RowStyle CssClass="gridrow" />
                <Columns>
                   
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                          
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:BoundField DataField="OrderBy" HeaderText="Request Send By" />
                     <asp:BoundField DataField="Name" HeaderText="Name" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="NoOfItems" HeaderText="No. of Items Requested" />
                    <asp:BoundField DataField="NoOfItemsDisp" HeaderText="No. of Items Dispatched" />
                    <asp:BoundField DataField="DateOfDispatch" HeaderText="Dispatch Date" />
                    <asp:BoundField DataField="Status" HeaderText="Dispatch Status" />
                   
                </Columns>
                 <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            </asp:GridView>
        </div>
        <div style="float: right;" class="noPrint" id="divPaging" runat="server">
            <uc1:Pagingnation ID="uclPager" runat="server" Visible="true" />
            <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
        </div>
        <script type="text/javascript">
            function pageLoad() {
                $('#<%=btnShow.ClientID %>').click(function () {


                    if (!ValidateDropdown('mainContent_ddRequestNo', 'Request No')) {
                        return false;


                    };

                });
            }

        </script>
</asp:Content>
