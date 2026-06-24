<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ViewTagUser" CodeFile="ViewTagUser.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "View Tag User";

    printMe = true;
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
<div class="table-responsive">
         <div class="searchTable">
       
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Entity Type</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                    <asp:DropDownList runat="server" ID="ddlEntityType" CssClass="form-control" 
                                             AutoPostBack="true" 
                                            Width="200px" 
                                            onselectedindexchanged="ddlEntityType_SelectedIndexChanged"  >                                           
                                           
                                        </asp:DropDownList>
              
                </td>
                <td width="200">
                 
                    Entity</td>
                <td width="1%">
                 
                    :</td>
                <td width="200">
                 
                                        <asp:DropDownList runat="server" ID="ddlEntity" CssClass="form-control"
                                            AutoPostBack="true" 
                                            
                        onselectedindexchanged="ddlEntity_SelectedIndexChanged" Width="200px" 
                                             >                                           
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        </asp:DropDownList> 
                                    </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" 
                        Text="Show" onclick="btnShow_Click"/> </td>
            </tr>
        </table>
    </div>

    </div>
<div id="viewTable" class="table-responsive">
<%-- <div style="float: right" id="divPagingShow" runat="server">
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
                                    </div>--%>


    <asp:GridView ID="grdTagUser" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" 
            PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                DataKeyNames="intUserId" 
        HeaderStyle-CssClass="GVHeader" onrowdatabound="grdTagUser_RowDataBound" 
             >
                                <Columns>
                                   <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>--%>
                                    <asp:BoundField HeaderText="Sl #">
                                    <HeaderStyle Width="55px" />
                                    <ItemStyle Width="5%"  />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="User name" DataField="vchUserName">
                                    <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Entity Type" DataField="vchEntityType">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                   
                                     <asp:TemplateField>
                                     <HeaderTemplate>
                                       Entity Name
                                          </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblEntityName" runat="server" Text=""></asp:Label>
                                        <asp:HiddenField ID="hdnintEntityID" runat="server"  Value='<%#Eval("intEntityID") %>'/>
                                         <asp:HiddenField ID="hdnintEntityTypeID" runat="server"  Value='<%#Eval("intEntityTypeID") %>'/>
                                                                           </ItemTemplate>
                                        <ItemStyle Width="20%" />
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

                              <%-- <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                                        <uc1:pagingnation ID="uclPager" runat="server" />
                                        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                                    </div>--%>
        
    </div>
</asp:Content>
