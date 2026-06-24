<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewBidOpenTender, App_Web_viewbidopentender.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "View Tender";
        printMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2 control-label">
                        Select Template Name</label>
                    <div class="col-sm-6">
                        <span class="colon">:</span>
                        <asp:RadioButtonList ID="rbtnTender" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Selected="True" Value="1">Single Bid-Open Tender</asp:ListItem>
                            <asp:ListItem Value="2">Two Bid-Open Tender</asp:ListItem>
                            <asp:ListItem Value="3">Three Bid-Open Tender</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label">
                        Tender No.</label>
                    <div class="col-sm-6">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtTenderNo" CssClass="form-control" runat="server" TabIndex="2"
                            MaxLength="100"></asp:TextBox>
                    </div>
                    <div class="col-sm-4" style="padding-top: 10px;">
                        <asp:Button ID="btnSearch" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                            TabIndex="16" OnClick="btnSearch_Click" />
                    </div>
                </div>
                <div class="text-right">
                    <a href="#">All</a> Results 1 - 7 Of 7</div>
                <div id="viewTable">
                    <asp:GridView ID="grdTender" runat="server" class="table table-striped table-bordered table-hover table-responsive"
                        AutoGenerateColumns="false" DataKeyNames="TENDERID"  >
                        <Columns>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkSelectAll" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectOne" runat="server" />
                                </ItemTemplate>
                                <FooterStyle CssClass="noPrint" />
                                <HeaderStyle CssClass="noPrint" Width="20px" />
                                <ItemStyle CssClass="noPrint" Width="20px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="TENDERNO" HeaderText="Tender No." />
                            <asp:BoundField DataField="TENDERCREATIONDATE" HeaderText="Tender Creation Date" />
                            <asp:BoundField DataField="TENDERCALLEDFOR" HeaderText="Tender Called For" />
                            <asp:BoundField DataField="MOBILENO" HeaderText="Mobile No." />
                            <asp:BoundField DataField="ESTIMATEDCOST" HeaderText="Estimated Cost" />
                            <asp:BoundField DataField="EMD" HeaderText="EMD" />
                            <asp:BoundField DataField="COSTOFBOQ" HeaderText="Cost of BOQ" />
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    Edit</HeaderTemplate>
                                <ItemTemplate>
                                          <a class="btn btn-xs bigger btn-primary" href="<%=url %>?TId=<%# DataBinder.Eval(Container.DataItem,"TENDERID") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>" title="Edit"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                    </i></a>
                                   <%-- <asp:Button ID="Button1" runat="server" Text="Button" class="btn btn-xs bigger btn-primary" UseSubmitBehavior="true" 
                                        onclick="Button1_Click"></asp:Button>
                                    <asp:LinkButton ID="lbtnEdit" runat="server" CommandName="Edit" CommandArgument='<%#Eval("TENDERID") %>'
                                        class="btn btn-xs bigger btn-primary" 
                                        onclick="lbtnEdit_Click" >--%>
                                   <%--<i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                    </i>
                                        </asp:LinkButton>--%>
                                </ItemTemplate>

<HeaderStyle CssClass="noPrint"></HeaderStyle>

<ItemStyle CssClass="noPrint"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <%--<a class="btn btn-xs bigger btn-primary" href="#" title="Edit"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                    </i></a>--%>
                    <%--<table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>
                    <th width="50">SL #</th>
                    <th>Tender Name</th>                     
                    <th>Work No</th>
                    <th>EMD</th>
                    <th>Cost of BOQ</th>
                     <th>COT</th>
                    <th width="70" class="noPrint">Edit</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <th class="noPrint"><input id="ctl00" type="checkbox"></th>
                    <td>1</td>
                    <td>JTDC</td>
                    <td>0251111101/1</td>
                    <td>2300</td>
                    <td>3000</td>
                    <td>Software</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                   <tr>
                    <th class="noPrint"><input id="Checkbox2" type="checkbox"></th>
                    <td>2</td>
                    <td>JTDC</td>
                    <td>0251111101/2</td>
                    <td>1700</td>
                    <td>3050</td>
                    <td>Software</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                   <tr>
                    <th class="noPrint"><input id="Checkbox3" type="checkbox"></th>
                    <td>3</td>
                    <td>JTDC</td>
                    <td>0251111101/3</td>
                    <td>2300</td>
                    <td>3500</td>
                    <td>Software</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a></td>
                  </tr>
                   <tr>
                    <th class="noPrint"><input id="Checkbox4" type="checkbox"></th>
                    <td>4</td>
                    <td>JTDC</td>
                    <td>0251111101/4</td>
                    <td>2300</td>
                    <td>3500</td>
                    <td>Software</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a></td>
                  </tr>
                   <tr>
                    <th class="noPrint"><input id="Checkbox5" type="checkbox"></th>
                    <td>5</td>
                    <td>JTDC</td>
                    <td>0251111101/5</td>
                    <td>2300</td>
                    <td>3500</td>
                    <td>Software</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a></td>
                  </tr>
                </tbody>
              </table>--%>
                </div>
                <input type="submit" name="ctl02" value="Delete" class="btn btn-danger btn-sm">
                <div class="pull-right">
                    <ul class="pagination">
                        <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
                        </li>
                        <li class="active"><a href="#">1</a> </li>
                        <li><a href="#">2</a> </li>
                        <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
    <%--<script language="javascript" type="text/javascript">
        $("[id*=chkSelectAll]").live("click", function () {
            var chkHeader = $(this);
            var grid = $(this).closest("table");
            $("input[type=checkbox]", grid).each(function () {
                if (chkHeader.is(":checked")) {
                    $(this).attr("checked", "checked");
                    $("td", $(this).closest("tr")).addClass("selected");
                } else {
                    $(this).removeAttr("checked");
                    $("td", $(this).closest("tr")).removeClass("selected");
                }
            });
        });
        $("[id*=chkSelectOne]").live("click", function () {
            var grid = $(this).closest("table");
            var chkHeader = $("[id*=chkSelectAll]", grid);
            if (!$(this).is(":checked")) {
                $("td", $(this).closest("tr")).removeClass("selected");
                chkHeader.removeAttr("checked");
            } else {
                $("td", $(this).closest("tr")).addClass("selected");
                if ($("[id*=chkSelectOne]", grid).length == $("[id*=chkSelectOne]:checked", grid).length) {
                    chkHeader.attr("checked", "checked");
                }
            }
        });
    </script>--%>
</asp:Content>
