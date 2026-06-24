<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="viewItemCategory.aspx.cs" Inherits="viewItemCategory" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

<script type="text/javascript">
    printMe = true;
    MasterTitle="View Item Category"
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
           <%-- <div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>
                    <th width="50">SL #</th>
                    <th>Item Category Name</th>
                    <th>Description</th>
                    <th width="70" class="noPrint">Edit</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <th class="noPrint"><input id="ctl00" type="checkbox"></th>
                    <td>1</td>
                    <td>AC</td>
                    <td>ok</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addItemCategory.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                  <tr>
                    <th class="noPrint"><input id="Checkbox2" type="checkbox"></th>
                    <td>2</td>
                    <td>Chair</td>
                    <td>ok</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addItemCategory.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                </tbody>
              </table>
            </div>
			<input type="submit" name="ctl02" value="Delete" class="btn btn-danger btn-sm">
            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>--%>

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
        <asp:GridView ID="gvItemCategory" runat="server" 
            AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="ItemCategoryId" HeaderStyle-CssClass="GVHeader" onrowdatabound="gvItemCategory_RowDataBound" 
             >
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
                    <ItemStyle Width="35px" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Sl#">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                    <ItemTemplate>
                   
                    </ItemTemplate>
               </asp:TemplateField>
                    
                
                <asp:BoundField HeaderText="Item Category Name" DataField="ItemCategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="Description" DataField="Description"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint" 
                    HeaderText="Edit">
                    
                    <ItemTemplate>
                       <%-- <a id="Edit" class="btn btn-xs bigger btn-primary" href="addItemCategory.aspx?ICId=<%# DataBinder.Eval(Container.DataItem,"ItemCategoryId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddSize.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>

                            <asp:LinkButton ID="Edit" runat="server" OnClick="Action_Click" ToolTip="Edit" CommandName='<%#Eval("ItemCategoryId") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                    </ItemTemplate>

<ControlStyle CssClass="noPrint"></ControlStyle>

<FooterStyle CssClass="noPrint"></FooterStyle>

                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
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
        <uc1:pagingnation ID="uclPager" runat="server" Visible="true" />
       
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger btn-sm"
        OnClick="btnDelete_Click" />
        <script type="text/javascript" language="javascript">
            // $(document).ready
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
                
             }
              </script>
</asp:Content>
