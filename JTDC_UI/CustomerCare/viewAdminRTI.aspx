<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewAdminRTI" CodeFile="viewAdminRTI.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "RTI Details";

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
                        Enter Token No
                    </td>
                    <td align="center" width="10">
                        :
                    </td>
                    <td width="200">
                        <asp:TextBox ID="txtTokenNo" PlaceHolder="Token No" runat="server" CssClass="form-control"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtTokenNo"
                            FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                    <td width="15">
                        &nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                            OnClick="btnShow_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <%-- <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>--%>
    <div style="float: right" id="divPagingShow" runat="server" class="margin-10">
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
        <asp:GridView ID="grdAdminRTI" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="RTIId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdAdminRTI_RowDataBound">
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
                <asp:BoundField HeaderText="Applicant Name" DataField="ApplicantName">
                    <ItemStyle Width="15%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Apply Date and Time"  DataField="Component">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="BPL card holder" DataField="BPLFileExt">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Payment Status" DataField="DOCUFileExt">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Status" DataField="StatusName">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:TemplateField>
                    <HeaderTemplate>
                        Action To Be Taken By
                    </HeaderTemplate>
                    <ItemTemplate>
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
                        Details
                    </HeaderTemplate>
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                            class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                        <asp:HiddenField ID="hdnRTIId" runat="server" Value='<%#Eval("RTIId") %>' />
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
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <%--<asp:Button CssClass="btn btn-danger btn-sm" runat="server" Text="Delete" 
                ID="btnDelete" Visible="False"  
                            />--%>
    <%--&nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>--%>
    <script type="text/javascript" language="javascript">
        function pageLoad() {

            $('.viewDetail').click(function () {

                debugger;
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'viewAdminRTIDetails.aspx';
                var frm_hit = 400;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?RTIId=' + $(this).parent().find('input:hidden[name$="hdnRTIId"]').val(), location_detl_ftr, frm_hit);
            });


        }



        Sys.Application.add_load(function () {
            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'viewAdminRTIDetails.aspx';
                var frm_hit = 400;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?RTIId=' + $(this).parent().find('input:hidden[name$="hdnRTIId"]').val(), location_detl_ftr, frm_hit);
            });
        });

    </script>
</asp:Content>
