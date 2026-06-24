<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="ViewRegApplication.aspx.cs" Inherits="Registration_ViewRegApplication" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "View Applications";
        printMe = true;

    </script>
    <style type="text/css">
        .page-numbers {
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

            .page-numbers.current {
                background-color: #2283c5;
                border: 1px solid #d4dfe3;
                color: white;
                font-weight: bold;
            }

            .page-numbers.next, .page-numbers.prev {
                border: 1px solid #d4dfe3;
                font-size: 10pt;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="clearfix">
    </div>
    <div class="table-responsive">
        <div class="searchTable">
            <table border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td>Enter Application No
                    </td>
                    <td align="center" width="10">:
                    </td>
                    <td width="200">
                        <asp:TextBox ID="txtAppNo" runat="server" CssClass="form-control"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtAppNo"
                            FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                    <td width="15">&nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                            OnClick="btnShow_Click" />
                    </td>
                </tr>
            </table>
        </div>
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
        <asp:GridView ID="grdHotelAffl" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="inRegId" OnRowDataBound="grdHotelAffl_RowDataBound" HeaderStyle-CssClass="GVHeader" OnRowCreated="grdHotelAffl_RowCreated">
            <Columns>
                <asp:BoundField HeaderText="Sl#" DataField="inSlNo">
                    <HeaderStyle Width="50px" />
                    <ItemStyle Width="5%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="App No" DataField="stApplicationNo">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="App Date" DataFormatString="{0:dd-MMM-yyyy}"
                    DataField="dtCreatedDate">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Name" DataField="stUnitName">
                    <ItemStyle Width="15%" />
                </asp:BoundField>
                 <asp:TemplateField HeaderText="DGM Action" >
                        <ItemTemplate>
                            <asp:Label runat="server"  ID="lblDGMAction" Text='<%#Eval("stDGMAction") %>'  ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                <asp:BoundField HeaderText="DGM Remarks" DataField="stApprovedByDGMRemarks">
                    <ItemStyle Width="15%" />
                </asp:BoundField>
                  <asp:TemplateField HeaderText="GM Action" >
                        <ItemTemplate>
                            <asp:Label runat="server"  ID="lblGMAction" Text='<%#Eval("stGMAction") %>'  ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                 <asp:BoundField HeaderText="GM Remarks" DataField="stApprovedByGMRemarks">
                     <ItemStyle Width="15%" />
                 </asp:BoundField>
                <asp:BoundField HeaderText="Status" DataField="stStatus">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Payment Status" DataField="stPaymentStatus">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <%-- <asp:BoundField HeaderText="Payment Status" DataField="intPaymentSts">
                    <ItemStyle Width="10%" />
                </asp:BoundField>--%>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Details
                    </HeaderTemplate>
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" regid='<%#Eval("inRegId") %>' page='<%#Eval("stAppFor") %>' title="View Detail"><i
                            class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="5%" />
                </asp:TemplateField>
                <%--   <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Remark
                    </HeaderTemplate>
                    <ItemTemplate>
                        <a class="btn btn-xs bigger btn-primary viewRemark" runat="server" id="anchRemark"
                            href="#" title="View Detail"><i class="ace-icon fa fa-eye icon-only bigger-110"></i></a>
                        <asp:HiddenField ID="hdnintaffilid" runat="server" Value='<%#Eval("inRegId") %>' />
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="5%" />
                </asp:TemplateField>--%>
                <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Take Action
                    </HeaderTemplate>
                    <ItemTemplate>
                        <a href="#" tooltip="Take Action" class="takeAction" RegId='<%#Eval("inRegId")%>'></a>
                        <i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Action
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%--PostBackUrl='<%#"~/OnlneAflsnApval/HotelAffiliationAction.aspx?intpropertyid="+Eval("PropertyID")+"&intNoofApproval="+Eval("intNoofApproval")+"&intaffilid="+Eval("intaffilid")+"&intlevelid="+Eval("intlevelid")+"&vchapplicationno="+Eval("vchapplicationno")+"&intApprovalSts="+Eval("intApprovalSts")+
                       "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] %>'
                        --%>
                        <asp:LinkButton ID="anchActions" runat="server" ToolTip="Take Action" OnClick="Action_D_GMClick"
                            CommandName='<%#Eval("inRegId")+","+Eval("stApplicationNo")+","+Eval("dcAppFee")+","+Eval("stMobileNo")+","+Eval("stEmail")+","+Eval("stAppFor") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                        <%-- "&linkm=G15&linkn=30&btn=17&tab=133"--%>
                        <%--PostBackUrl='<%# "~/OnlneAflsnApval/AssignContractToHotelAffiliation.aspx?intpropertyid="+Eval("PropertyID")+"&vchapplicationno="+Eval("vchapplicationno")+"&intaffilid="+Eval("intaffilid")+ "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] %>'--%>
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="10%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        Take Action
                    </HeaderTemplate>
                    <ItemTemplate>
                        <%--PostBackUrl='<%#"~/OnlneAflsnApval/HotelAffiliationAction.aspx?intpropertyid="+Eval("PropertyID")+"&intNoofApproval="+Eval("intNoofApproval")+"&intaffilid="+Eval("intaffilid")+"&intlevelid="+Eval("intlevelid")+"&vchapplicationno="+Eval("vchapplicationno")+"&intApprovalSts="+Eval("intApprovalSts")+
                       "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] %>'
                        --%>
                        <asp:LinkButton ID="anchAction" runat="server" ToolTip="Take Action" OnClick="Action_Click"
                            CommandName='<%#Eval("inRegId")+","+Eval("stApplicationNo")+","+Eval("dcAppFee")+","+Eval("stMobileNo")+","+Eval("stEmail")+","+Eval("stAppFor") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                        <%-- "&linkm=G15&linkn=30&btn=17&tab=133"--%>
                        <%--PostBackUrl='<%# "~/OnlneAflsnApval/AssignContractToHotelAffiliation.aspx?intpropertyid="+Eval("PropertyID")+"&vchapplicationno="+Eval("vchapplicationno")+"&intaffilid="+Eval("intaffilid")+ "&linkn=" + Request.QueryString["linkn"] + "&linkm=" + Request.QueryString["linkm"] + "&btn=" + Request.QueryString["btn"] + "&tab=" + Request.QueryString["tab"] + "&PgIndx=" + Request.QueryString["PgIndx"] + "&PgSize=" + Request.QueryString["PgSize"] %>'--%>
                    </ItemTemplate>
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
    <script type="text/javascript" language="javascript">

        Sys.Application.add_load(function () {
            //$('.viewDetail').click(function () {
            //    appDetails();
            //});
        });

        function pageLoad() {
            $('.viewDetail').click(function () {
                let URL = null;
                switch ($(this).attr('Page')) {
                    case "Accommodation":
                        URL = '../Registration/AccomDetails.aspx';
                        break;
                    case "BoatOperator":
                        URL = '../Registration/BoatOperatorDetails.aspx';
                        break;
                    case "TourOperator":
                        URL = '../Registration/TourOperatorDetails.aspx';
                        break;
                    case "Tourism":
                        URL = '../Registration/TourismDetails.aspx';
                        break;
                    case "TourGuide":
                        URL = '../Registration/TourGuideDetails.aspx';
                        break;
                    case "PhotoGraphy":
                        URL = '../Registration/PhotoGraphyDetails.aspx';
                        break;
                    case "Entertainment":
                        URL = '../Registration/EntertainmentDetails.aspx';
                        break;
                    case "TravelAgent":
                        URL = '../Registration/TravelAgentDetails.aspx';
                        break;
                }
                appDetails($(this).attr('RegId'), URL, $(this).attr('Page'));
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
            $('.takeAction').click(function () {
                var location_detl_hdr = 'View Remark';
                var location_detl_body_cnt = 'TakeAction.aspx';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                //        alert(location_detl_hdr);
                //        alert(location_detl_body_cnt);
                //        alert(frm_hit);
                //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?RegId=' + $(this).parent().find('input:hidden[name$="hdnintaffilid"]').val(), location_detl_ftr, frm_hit);
            });
        }
        function appDetails(fiRegId, fsURL, fsApplicationFor) {
            var location_detl_hdr = 'View details';
            var location_detl_body_cnt = fsURL;
            var frm_hit = 850;
            var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
            //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
            //        alert(location_detl_hdr);
            //        alert(location_detl_body_cnt);
            //        alert(frm_hit);
            //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
            openPageModal(location_detl_hdr, location_detl_body_cnt + '?RegId=' + fiRegId + "&Status=" + fsApplicationFor, location_detl_ftr, frm_hit);
        }
    </script>
</asp:Content>
