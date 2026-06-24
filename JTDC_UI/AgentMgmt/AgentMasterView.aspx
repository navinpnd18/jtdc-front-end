<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentProfileView, App_Web_agentmasterview.aspx.d9beddf6" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        printMe = true;
        MasterTitle = "Register Profile"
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
    <%--   <div class="table-responsive" id="viewTable">
           <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Agent Name</th>
                    <th>Contact Person</th>
                    <th>Mobile No.</th>
                    <th>Email Id</th>
                    <th>Registration No.</th>
                    <th>View Detail</th>                
                    <th>Edit</th>                    
                  </tr>
                </thead>
                <tbody>
                  <tr>
                  <td>1</td>
                    <td>Mahavir Agent Pvt. Ltd.</td>
                    <td>Suresh</td>
                    <td>3213213</td>
                    <td>suresh@gmail.com</td>
                    <td>234234343</td>  
                       <td><a href="#" data-toggle="modal" data-target="#myModal">View Details</a></td>
                   <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="AgentMaster.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>                         
                  </tr>
                   <tr>
                  <td>2</td>
                    <td>Manish Agent Pvt. Ltd.</td>
                    <td>Manish</td>
                    <td>3213213</td>
                    <td>Manish@gmail.com</td>
                    <td>234234343</td>  
                       <td><a href="#" data-toggle="modal" data-target="#myModal">View Details</a></td>
                   <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="AgentMaster.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>                         
                  </tr>
                </tbody>
              </table>
            </div>--%>
    <%--<div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="myModalLabel">Agent Information Details</h4>
      </div>
      <div class="modal-body">
        <div class="addTable">
           <div class="form-horizontal">
                <h4 class="sml_hdng">
                    Agent Information</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                            Agent Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label1" runat="server" Text="Mahavir Suppliers Pvt. Ltd."></asp:Label>                            
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Address</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:Label ID="Label2" runat="server" Text="BBSR"></asp:Label>                          
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Contact Person</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                             <asp:Label ID="Label3" runat="server" Text="Suresh"></asp:Label>     
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                            Mobile No</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:Label ID="Label4" runat="server" Text="899788883"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                            Landline Number</label>
                        <div class="col-sm-1">
                            <span class="colon">:</span>
                             <asp:Label ID="Label5" runat="server" Text="0344"></asp:Label>    
                        </div>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                           <asp:Label ID="Label6" runat="server" Text="7783823488"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtFaxNo">
                            Fax</label>
                        <div class="col-sm-1">
                            <span class="colon">:</span>
                          <asp:Label ID="Label7" runat="server" Text="0883"></asp:Label>    
                        </div>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="Label8" runat="server" Text="66526366263"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Email Id</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label9" runat="server" Text="suresh@gmail.com"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Registration No.</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label10" runat="server" Text="324545252552"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            State</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:Label ID="Label11" runat="server" Text="Jharkhand"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            City</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                             <asp:Label ID="Label12" runat="server" Text="Ranchi"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                            PIN</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:Label ID="Label13" runat="server" Text="234433"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Details of Vehicle Fleet</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label14" runat="server" Text="Far distance"></asp:Label>    
                        </div>
                    </div>
                </div> 
                <h4 class="sml_hdng">
                    Bank Information</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtAccountNo">
                            Account No.</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <asp:Label ID="Label15" runat="server" Text="2343243434"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="ddlBankName">
                            Bank Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:Label ID="Label16" runat="server" Text="PNB"></asp:Label>    
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                            Branch Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="Label17" runat="server" Text="Mangalabag"></asp:Label>    
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                            IFSC Code</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:Label ID="Label18" runat="server" Text="fsd4343"></asp:Label>    
                        </div>
                    </div>
                </div>                     
                <h4 class="sml_hdng">
                    Detail of Facilities provided to Tourists</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">                     
                        <div class="col-sm-12">
                             <asp:Label ID="Label19" runat="server" Text="AC, Freeze, TV"></asp:Label>    
                        </div>
                    </div>
                </div>  
            </div>
        </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>--%>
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
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="grdAgentProfile" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="AgentID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdAgentProfile_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                    </ItemTemplate>
                    <HeaderStyle Width="35px" />
                    <ItemStyle Width="35px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <%--<asp:TemplateField HeaderText="Agent Name">
                    <ItemTemplate>
                        <a href="#" class="viewDetail" data-agentid='<%#String.Format("{0}",Eval("AgentID"))%>'>
                            <%# DataBinder.Eval(Container, "DataItem.AgentName")%></a>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:BoundField HeaderText="Agent Name" DataField="AgentName"></asp:BoundField>
                <asp:BoundField HeaderText="Contact Person" DataField="ContactPerson"></asp:BoundField>
                <asp:BoundField HeaderText="Mobile No." DataField="MobileNo"></asp:BoundField>
                <asp:BoundField HeaderText="Email ID" DataField="EmailID"></asp:BoundField>
                <asp:BoundField HeaderText="Registration No." DataField="RegistrationNo"></asp:BoundField>
                <asp:TemplateField HeaderText="File Name">
                    <ItemTemplate>
                        <%-- <a class="btn btn-xs bigger btn-info" id="ancDwld" runat="server" target="_blank" title="Download Document">
                                        <%# Eval("Fileupload") %></a>--%>
                        <asp:LinkButton ID="DownloadLnk" OnClick="Download_Click" CommandName='<%#Eval("Fileupload")%>' class="btn  btn-xs bigger btn-info"
                            Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                        <%--<asp:Label ID="lblFile" runat="server" Text='<%# Eval("Fileupload") %>'></asp:Label>--%>
                        <%--<asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("UploadPhoto") %>' />--%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Action</HeaderTemplate>
                    <ItemTemplate>
                        <%--<a id="Edit" class="btn btn-xs bigger btn-primary" href="AgentMaster.aspx?AId=<%# DataBinder.Eval(Container.DataItem,"AgentID") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                        <asp:LinkButton ID="Edit" runat="server" Text="" ToolTip="Edit" OnClick="Edit_Click"
                            CommandName='<%#Eval("AgentID")%>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                    </ItemTemplate>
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
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger btn-sm"
        OnClick="btnDelete_Click" />
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            var location_detl_hdrd = 'Agent Details View';
            var location_detl_body_cntd = 'AgentDetailsView.aspx';
            var frm_hitd = 240;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                try { MaintainScroll(); } catch (e) { }
                $('.close').removeAttr("disabled");
                openPageModal(location_detl_hdrd, location_detl_body_cntd, location_detl_ftr, frm_hitd);
            });
        }
        $(document).ready(function () {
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
        });
    </script>
</asp:Content>
