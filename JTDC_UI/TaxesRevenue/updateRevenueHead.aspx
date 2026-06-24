<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="updateRevenue, App_Web_updaterevenuehead.aspx.ca1c2a65" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "View Manage Revenue";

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
    <%--  <table class="table table-striped table-bordered table-hover table-responsive">
                <tr>
                    <th width="50px">
                        SL #</th>
                    <th width="300px">
                        Revenue Head</th>
                    <th width="300px">
                        Description</th>
                    <th class="noPrint" width="70px">
                        Edit</th>
                    <th width="70px">
                        Delete</th>
                </tr>
            <tr>
                <td>


                    1</td>
                <td>
                    Hotel</td>
                <td>
                      Implement revenue management strategies and processes in our client hotels, in 
                      order to optimize and maximize its revenues <a>.....</a></td>
                <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                </td>
                <td>
    <input class="btn btn-danger btn-sm" name="ctl02" type="submit" 
        value="Delete" /></td>
            </tr>
            <tr>
                <td>


                    2</td>
                <td>
                    Restaurant</td>
                <td>
                     Establishes restaurant business plan by surveying restaurant demand; conferring 
                     with people in the community <a>.....</a></td>
                <td class="noPrint">
                     <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
                <td>
    <input class="btn btn-danger btn-sm" name="ctl3" type="submit" 
        value="Delete" /></td>
            </tr>
            <tr>
                <td>


                    3</td>
                <td>
                    Tour Package</td>
                <td>
                     Jharkhand Tourism Development Corporation (JTDC), along with a private company, 
                     Wheels Travels, has <a>.....</a> </td>
                <td class="noPrint">
                     <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
                <td>
    <input class="btn btn-danger btn-sm" name="ctl4" type="submit" 
        value="Delete" /></td>
            </tr>
            <tr>
                <td>


                    4</td>
                <td>
                    Outsource Properties</td>
                <td>
                      Ranchi, Oct. 29 Birsa Vihar Tourist Complex, the prime property of Jharkhand Tourism Development Corporation <a>.....</a> </td>
                <td class="noPrint">
                     <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
                <td>
    <input class="btn btn-danger btn-sm" name="ctl5" type="submit" 
        value="Delete" /></td>
            </tr>
            <tr>
                <td>


                    5</td>
                <td>
                    Rope way</td>
                <td>
                      Operation And Maintenance Of Passenger At Trikut Hill Deoghar Jharkhand.Tourism Development Corporation <a>.....</a></td>
                <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
                <td>
    <input class="btn btn-danger btn-sm" name="ctl6" type="submit" 
        value="Delete" /></td>
            </tr>
            <tr>
                <td>


                    6</td>
                <td>
                    Sound and light</td>
                <td>
                      Tourists visiting Jharkhand, can now look forward to witnessing a spectacular and light show on the lines of the <a>.....</a> 
                    </td>
                <td class="noPrint">
                     <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
                <td>
    <input class="btn btn-danger btn-sm" name="ctl7" type="submit" 
        value="Delete" /></td>
            </tr>
            <tr>
                <td>


                    7</td>
                <td>
                    Booking Cancellation</td>
                <td>
                      The JTDC had almost full bookings for Saturday but the government devotees, who had booked seats in the bus, to cancel  <a>.....</a>  
                       </td>
                <td class="noPrint">
                     <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
                <td>
    <input class="btn btn-danger btn-sm" name="ctl8" type="submit" 
        value="Delete" /></td>
            </tr>
            </table>--%>
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Select Revenue Head</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddRevenueHead" runat="server" CssClass="form-control" TabIndex="1">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-sm-1 pdl-10">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" TabIndex="2" />
                </div>
            </div>
        </div>
    </div>
    <%-- <asp:GridView ID="GridView1" runat="server">
         </asp:GridView>--%>
    <%--  </div>
    </div>--%>
    <%-- <asp:GridView ID="GridView1" runat="server">
         </asp:GridView>--%>
    <%--  </div>
    </div>--%>
    <%--<div>--%>
    <div style="float: right;" id="divPagingShow" runat="server" class="margin-10">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddSize" runat="server" OnSelectedIndexChanged="ddsize_SelectedIndexChanged"
                AutoPostBack="true" TabIndex="3">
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
        <asp:GridView ID="gvManageRevenueHead" runat="server" AutoGenerateColumns="False"
            CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
            class="table table-bordered table-responsive" DataKeyNames="MngRevenueId" HeaderStyle-CssClass="GVHeader"
            OnRowDataBound="gvManageRevenueHead_RowDataBound">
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
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Revenue Head" DataField="MngRevenueText"></asp:BoundField>
                <asp:BoundField HeaderText="Description" DataField="Description"></asp:BoundField>
                <asp:BoundField HeaderText="Revenue Head Type" DataField="RevHeadType"></asp:BoundField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint" HeaderText="Edit">
                    <ItemTemplate>
                        <%--            <a id="Edit" class="btn btn-xs bigger btn-primary" href="entryRevenueHead.aspx?RId=<%# DataBinder.Eval(Container.DataItem,"MngRevenueId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddSize.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                        <asp:LinkButton ID="Edit" runat="server" OnClick="Action_Click" ToolTip="Edit" CommandName='<%#Eval("MngRevenueId") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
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
        OnClick="btnDelete_Click" TabIndex="4" />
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
                    alert('Please select a record to delete');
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
            //                 $("#mainContent_btnShow").click(function (e) {
            //                     if (!ValidateDropdown('mainContent_ddRevenueHead', 'Revenue Head')) {
            //                         return false;
            //                     };
            //                 });
        }
        //);
    </script>
</asp:Content>
