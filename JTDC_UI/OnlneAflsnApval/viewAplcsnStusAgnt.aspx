<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewAplcsnStusAgnt" CodeFile="viewAplcsnStusAgnt.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "View Agent Status";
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
                        Enter Application No
                    </td>
                    <td align="center" width="10">
                        :
                    </td>
                    <td width="200">
                        <asp:TextBox ID="txtAppNo" runat="server" CssClass="form-control"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtAppNo"
                            FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars="">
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
            <asp:GridView ID="grdAgentAffl" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdAgentAffl_RowDataBound">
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
                    <asp:BoundField HeaderText="Application No" DataField="vchapplicationNo">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Sales Agent Name" DataField="vchAgentName">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Affiliation Date" DataField="CreatedOnn">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Action To Be Taken By
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblActionTobetakenBy" runat="server" Text='<%#Eval("vchactiontobetakenby") %>'></asp:Label>
                            <asp:HiddenField ID="hdnLevelId" Value='<%#Eval("intLevelId") %>' runat="server" />
                            <asp:HiddenField ID="hdnDesigId" Value='<%#Eval("intdesigid") %>' runat="server" />
                            <asp:HiddenField ID="hdnApprovalSts" Value='<%#Eval("vchApprovests") %>' runat="server" />
                        </ItemTemplate>
                        <ItemStyle Width="20%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Approve/Reject Status" DataField="vchApprovests">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Approved/Rejected By" DataField="vchactiontakenby">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Payment Status" DataField="vchPaymentSts">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            Details
                        </HeaderTemplate>
                        <ItemTemplate>
                            <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                                class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                            <asp:HiddenField ID="hdnintpropertyid" runat="server" Value='<%#Eval("PropertyID") %>' />
                            <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("PropertyID") %>' />
                        </ItemTemplate>
                        <ControlStyle CssClass="noPrint"></ControlStyle>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle Width="100px" />
                        <ItemStyle Width="5%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            Remark
                        </HeaderTemplate>
                        <ItemTemplate>
                            <a class="btn btn-xs bigger btn-primary viewRemark" runat="server" id="anchRemark"
                                href="#" title="View Detail"><i class="ace-icon fa fa-eye icon-only bigger-110">
                                </i></a>
                            <asp:HiddenField ID="hdnintaffilid" runat="server" Value='<%#Eval("intaffilid") %>' />
                        </ItemTemplate>
                        <ControlStyle CssClass="noPrint"></ControlStyle>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle Width="100px" />
                        <ItemStyle Width="5%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                            Take Action<%--/Verify/Assign Contract--%>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%--PostBackUrl='<%#"~/OnlneAflsnApval/AgentAffiliationAction.aspx?intpropertyid="+Eval("PropertyID")+"&intNoofApproval="+Eval("intNoofApproval")+"&intaffilid="+Eval("intaffilid")+"&intlevelid="+Eval("intlevelid")+"&vchapplicationno="+Eval("vchapplicationNo")+"&vchApprovests="+Eval("vchApprovests")+"&strtdt="+Eval("dtmcontractstarteddt")+"&enddt="+Eval("dtmcontractendeddt")+"&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"]%>'--%>
                            <asp:LinkButton ID="anchAction" ToolTip="Take Action" runat="server" OnClick="Action_Click" CommandName='<%#Eval("PropertyID")+","+Eval("intNoofApproval")+","+Eval("intaffilid")+","+Eval("intlevelid")+","+Eval("vchapplicationNo")+","+ Eval("vchApprovests")+","+ Eval("dtmcontractstarteddt")+","+ Eval("dtmcontractendeddt") %>'>
                       <i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                            <%--PostBackUrl='<%# "~/OnlneAflsnApval/AssignContractToAgentAffiliation.aspx?intpropertyid="+Eval("PropertyID")+"&vchapplicationno="+Eval("vchapplicationNo ")+"&intaffilid="+Eval("intaffilid")+ "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] %>'--%>
                            <%--<asp:LinkButton ID="linkAssignContract" Font-Underline="false" runat="server" ToolTip="Assign Contract Period"
                                OnClick="Assign_Click" CommandName='<%#Eval("PropertyID")+","+Eval("vchapplicationNo")+","+Eval("intaffilid") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>--%>
                            <asp:HiddenField ID="hdnintactiontobetakenby" runat="server" Value='<%#Eval("intactiontobetakenby") %>' />
                            <asp:HiddenField ID="hdnAuthorityId" runat="server" Value='<%#Eval("vchRemark") %>' />
                            <asp:HiddenField ID="hdnPermission" runat="server" Value='<%#Eval("intEditPermission") %>' />
                        </ItemTemplate>
                        <ControlStyle CssClass="noPrint"></ControlStyle>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle Width="100px" />
                        <ItemStyle Width="10%" />
                    </asp:TemplateField>
                    <%--<asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                        <HeaderTemplate>
                           View Generate Certif.
                        </HeaderTemplate>
                        <ItemTemplate>
                            <a class="btn btn-xs bigger btn-primary GenCerf" runat="server" id="anchGenCerf"
                                href="#" title="View Generate Certificate"><i class="ace-icon fa fa-eye icon-only bigger-110">
                                </i></a>
                            <asp:HiddenField ID="hdnVerify" runat="server" Value='<%#Eval("intVerifySts") %>' />
                            <asp:HiddenField ID="hdnGenerateSts" runat="server" Value='<%#Eval("intGenerateCertiSts") %>' />
                        </ItemTemplate>
                        <ControlStyle CssClass="noPrint"></ControlStyle>
                        <FooterStyle CssClass="noPrint"></FooterStyle>
                        <HeaderStyle Width="100px" />
                        <ItemStyle Width="5%" />
                    </asp:TemplateField>--%>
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
    </div>
    <script type="text/javascript" language="javascript">

        Sys.Application.add_load(function () {
            $('.viewDetail').click(function () {

                //debugger;
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'AgentAffiliationDetails.aspx';
                var frm_hit = 550;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?intpropertyid=' + $(this).parent().find('input:hidden[name$="hdnintpropertyid"]').val(), location_detl_ftr, frm_hit);
            });
        });
        function pageLoad() {
            $('.viewDetail').click(function () {

                //debugger;
                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'AgentAffiliationDetails.aspx';
                var frm_hit = 550;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?intpropertyid=' + $(this).parent().find('input:hidden[name$="hdnintpropertyid"]').val(), location_detl_ftr, frm_hit);
            });
            $('.viewRemark').click(function () {


                var location_detl_hdr = 'View Remark';
                var location_detl_body_cnt = 'AffActionRemark.aspx';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?AffId=' + $(this).parent().find('input:hidden[name$="hdnintaffilid"]').val(), location_detl_ftr, frm_hit);
            });
            $('.GenCerf').click(function () {

                var location_detl_hdr = 'View Generated Certificate';
                var location_detl_body_cnt = 'GenerateCertificate.aspx';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?AffId=' + $(this).parent().find('input:hidden[name$="hdnintaffilid"]').val(), location_detl_ftr, frm_hit);
            });
        }
    </script>
</asp:Content>
