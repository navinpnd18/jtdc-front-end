<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="viewItemSubCategory.aspx.cs" Inherits="viewItemSubCategory" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

<script type="text/javascript">
    printMe = true;
    MasterTitle = "View Item Subcategory"
    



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
  <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                Select Revenue Head</td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                 <asp:DropDownList ID="ddItemCategory" runat="server" CssClass="form-control" >
                <asp:ListItem Value="0">--Select--</asp:ListItem>
           

                </asp:DropDownList>
              
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <asp:Button ID="btnShow" runat="server" Text="Show" 
                        cssClass="btn btn-success btn-sm" onclick="btnShow_Click" />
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
        <asp:GridView ID="gvItemSubCat" runat="server" 
            AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="ItemSubCategoryId" HeaderStyle-CssClass="GVHeader" 
            onrowdatabound="gvItemSubCat_RowDataBound" >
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
                <asp:BoundField HeaderText="Item SubCategory Name" DataField="ItemSubCategoryName"></asp:BoundField>
                <asp:BoundField HeaderText="Description" DataField="Description"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint" 
                    HeaderText="Edit">
                    
                    <ItemTemplate>
                        <%--<a id="Edit" class="btn btn-xs bigger btn-primary" href="addItemSubCategory.aspx?ISId=<%# DataBinder.Eval(Container.DataItem,"ItemSubCategoryId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddSize.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>

                            <asp:LinkButton ID="Edit" runat="server" OnClick="Action_Click" ToolTip="Edit" CommandName='<%#Eval("ItemSubCategoryId") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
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
                  $("#mainContent_btnShow").click(function (e) {
                      if (!ValidateDropdown('mainContent_ddItemCategory', 'Revenue Head')) {
                          return false;
                      };
                  });
              }
              </script>

</asp:Content>

