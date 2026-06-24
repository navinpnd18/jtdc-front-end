<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewAdminComplain" CodeFile="viewAdminComplain.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Action Complaint";
   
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
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Enter Token No.</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:TextBox ID="txtTokenId" PlaceHolder="Token No" runat="server" CssClass="form-control"></asp:TextBox>
                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtTokenId"
                    FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                </cc1:FilteredTextBoxExtender>
            </div>
            <label class="col-sm-2 control-label no-padding-right">
                Registration Date</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <div class="input-group">
                    <asp:TextBox ID="txtRegddt" runat="server" Style="cursor: pointer" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy" OnTextChanged="txtRegddt_TextChanged"></asp:TextBox>
                    <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                    </span>
                </div>
            </div>
            <div class="clearfix">
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right">
                Complaint Catagory
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlCompCateg" runat="server" CssClass="form-control" AutoPostBack="True"
                    OnSelectedIndexChanged="ddlCompCateg_SelectedIndexChanged">
                </asp:DropDownList>
            </div>
            <label class="col-sm-2 control-label no-padding-right">
                Complaint Status
            </label>
            <div class="col-sm-3">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" AutoPostBack="True"
                    OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                </asp:DropDownList>
            </div>
            <div class="col-sm-2">
                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="View"
                    TabIndex="16" OnClick="btnShow_Click" />
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                    TabIndex="17" OnClick="btnReset_Click" />
            </div>
            <div class="clearfix">
            </div>
        </div>
    </div>
    <%-- <div class="text-right"> Results 1 - 7 Of 7</div>--%>
    <div style="float: right" id="divPagingShow" runat="server" class="margin-10">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged1">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
        </span>
        <asp:HiddenField ID="hdnTotalCount" runat="server" />
    </div>
    <div id="viewTable">
        <div class="table-responsive">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="grdAdminComplaint" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive table-striped white-bg"
                        DataKeyNames="ComplaintId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdAdminComplaint_RowDataBound">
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
                                <ItemStyle Width="5%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Token No" DataField="TokenId">
                                <ItemStyle Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Complainant Name" DataField="ComplaintName">
                                <ItemStyle Width="15%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Complaint Category" DataField="ComplaintCategoryName">
                                <ItemStyle Width="15%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Complaint Date and Time" DataField="ComplaintDt">
                                <ItemStyle Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Status" DataField="StatusName">
                                <ItemStyle Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Location" DataField="DistName">
                                <ItemStyle Width="10%" />
                            </asp:BoundField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Action To Be Taken By
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%--<asp:Label ID="lblActiontakenBy" runat="server" Text='<%#Eval("ActiontakenBy") %>'></asp:Label>--%>
                                    <asp:Label ID="lblActionTobetakenBy" runat="server" Text=""></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Action Taken By
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%--<asp:Label ID="lblActiontakenBy" runat="server" Text='<%#Eval("ActiontakenBy") %>'></asp:Label>--%>
                                    <asp:Label ID="lblActiontakenBy" runat="server" Text=""></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    Action
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%-- <a class="btn btn-xs bigger btn-primary viewDetail" runat="server" id="anchAction" href="#" title="View Detail">
                                          <i class="ace-icon fa fa-eye icon-only bigger-110"></i></a>--%>
                                    <%--PostBackUrl='<%# "~/CustomerCare/viewAdminComplaintPopup.aspx?ComId="+Eval("ComplaintId")+"&linkm=G6&linkn=39&tab=74&btn=54"%>'--%>
                                    <asp:LinkButton ID="anchAction" runat="server" OnClick="Action_Click" ToolTip="Action"
                                        CommandName='<%#Eval("ComplaintId") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                                    <asp:HiddenField ID="hdnComId" runat="server" Value='<%#Eval("ComplaintId") %>' />
                                </ItemTemplate>
                                <ControlStyle CssClass="noPrint"></ControlStyle>
                                <FooterStyle CssClass="noPrint"></FooterStyle>
                                <HeaderStyle Width="100px" />
                                <ItemStyle Width="5%" />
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
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
    <%-- &nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>--%>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <script type="text/javascript" language="javascript">


        function pageLoad() {

            $("#mainContent_txtDescp").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');

            });
            chkMaxLength(document.getElementById('mainContent_txtDescp'), 500, 'Span2');
        }

        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });



            $('.viewDetail').click(function () {

                debugger;
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'viewAdminComplainPopup.aspx';
                var frm_hit = 350;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?ComId=' + $(this).parent().find('input:hidden[name$="hdnComId"]').val(), location_detl_ftr, frm_hit);
            });
        });

    </script>
</asp:Content>
