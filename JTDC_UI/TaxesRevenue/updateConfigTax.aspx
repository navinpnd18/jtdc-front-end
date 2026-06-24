<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="UpdateConfigTaxRange, App_Web_updateconfigtax.aspx.ca1c2a65" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "View Configure Tax";
    
     printMe = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <%-- <div class="srvc_hdr_nav pull-right">
        <a class="btn btn-info btn-sm active" href="#" style="margin-right: 1px;">
        Configure Tax</a> <a class="btn btn-info btn-sm " 
            href="entryConfigTaxValue.aspx" style="margin-right: 1px;">Configure 
        Tax Value</a>
    </div>
    <div class="clearfix">
    </div>
    <div class="top_tab_container">
        <a class="btn btn-info " href="entryConfigTax.aspx">Add</a> 
        <a class="btn btn-info active" 
            href="#">View</a>
        <br />
    </div>
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>--%>
     <div class="addTable table-responsive">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td width="25%">
                Select Revenue Head</td>
                <td width="1%">
                    :</td>
                <td width="20%">
                 <asp:DropDownList ID="ddRevenueHead" runat="server"  CssClass="form-control" >
                     <asp:ListItem Value="0">--Select--</asp:ListItem>

                </asp:DropDownList>
                  
                </td>
                   
                    <td>
                          <asp:Button ID="btnShow" runat="server" cssClass="btn btn-success btn-sm" 
                              Text="Show" onclick="btnShow_Click" />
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
    <div id="Div1" class="table-responsive">
        <asp:GridView ID="gvTaxConfig" runat="server" 
            AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="TaxConfigID" HeaderStyle-CssClass="GVHeader" 
            onrowdatabound="gvTaxConfig_RowDataBound" >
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
                    <ItemStyle Width="35px" HorizontalAlign="Left" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Tax Type" DataField="TaxType">
                <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Description" DataField="Description">
                <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="EffectiveFrom" HeaderText="Effective From" >
                <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="EffectiveTo" HeaderText="Effective To" >
                <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint" 
                    HeaderText="Edit">
                    
                    <ItemTemplate>
                        <a id="Edit" class="btn btn-xs bigger btn-primary" href="entryConfigTax.aspx?TId=<%# DataBinder.Eval(Container.DataItem,"TaxConfigID") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddSize.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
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
    
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger btn-sm"
        OnClick="btnDelete_Click" />
            
  
</asp:Content>
