<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RptonTransportAffili" CodeFile="RptonTransportAffili.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript" language="javascript">
     MasterTitle = "Transport affiliation report";
     printMe = true;
     backMe = true;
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
 
           
      

              <div class="clearfix">
    </div>
    <div class="table-responsive">
        <div class="searchTable">
            <table border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td width="15%">
                        Enter Application No
                    </td>
                    <td align="center" width="10">
                        :
                    </td>
                    <td width="18%">
                        <asp:TextBox ID="txtAppNo" runat="server" CssClass="form-control"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtAppNo"
                            FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                    <td width="15%">
                        Payment Status
                    </td>
                    <td>
                        :
                    </td>
                    <td width="18%">
                        <asp:RadioButtonList ID="rdoPayment" RepeatDirection="Horizontal" runat="server">
                            <asp:ListItem Value="1" > Paid </asp:ListItem>
                            <asp:ListItem Value="0"> Pending</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td width="15%">
                        Application Status
                    </td>
                    <td>
                        :
                    </td>
                    <td width="23%">
                        <asp:RadioButtonList ID="rdoApplication" RepeatDirection="Horizontal" runat="server">
                            <asp:ListItem Value="0" >Approved</asp:ListItem>
                            <asp:ListItem Value="10">Rejected</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td width="15%">
                        Contract from date&nbsp;
                    </td>
                    <td align="center" width="10">
                        :
                    </td>
                    <td width="200">
                        <div class="input-group">
                            <asp:TextBox ID="txtfromdt" style="cursor:pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                 AutoPostBack="True"></asp:TextBox>
                            <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                            </span>
                        </div>
                    </td>
                    <td width="15%">
                        To date
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <div class="input-group">
                            <asp:TextBox ID="txtodt" style="cursor:pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                               AutoPostBack="True"></asp:TextBox>
                            <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                            </span>
                        </div>
                    </td>
                    <td width="10%">
                        <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                             OnClick="btnShow_Click" />
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        &nbsp;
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
  <asp:GridView ID="grdTransportAffl" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" 
            onrowdatabound="grdTransportAffl_RowDataBound" >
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
                <asp:BoundField HeaderText="Application No" DataField="vchapplicationno">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Transport" DataField="vchTransporterName">
                    <ItemStyle Width="15%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Apply Date" DataFormatString="{0:dd MMM yyyy}"
                    DataField="CreatedOn">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
               
                <asp:BoundField HeaderText="Approve/Reject Status" DataField="intApprovalSts">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                 <asp:BoundField HeaderText="Contract Period" DataField="vchContractFrom">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Approved/Rejected By" DataField="vchactiontakenby">
                    <ItemStyle Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Payment Status" DataField="intPaymentSts">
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
         
			<%--<input type="submit" name="ctl02" value="Delete" class="btn btn-danger btn-sm">--%>

             <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
 
        <script type="text/javascript" language="javascript">

            Sys.Application.add_load(function () {


                $('.date-picker').datepicker({
                    autoclose: true,
                    todayHighlight: true
                });

                $("#mainContent_btnShow").click(function (e) {
                    validate();
                });

                function validate() {
                    if (($('#mainContent_txtfromdt').val() != "")) {



                        if (!BlankTextBox('mainContent_txtodt', 'To date')) {
                            return false;
                        };



                    }
                    if (($('#mainContent_txtodt').val() != "")) {



                        if (!BlankTextBox('mainContent_txtfromdt', 'From date')) {
                            return false;
                        };



                    }


                    if (!CompareDateRange('mainContent_txtfromdt', 'mainContent_txtodt', 'From date', 'To date')) {
                        return false;
                    };
                }

                $('.viewDetail').click(function () {

                    debugger;
                    var location_detl_hdr = 'View details';
                    var location_detl_body_cnt = 'ReportOnTransportAffiliationDetail.aspx';
                    var frm_hit = 1000;
                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                    //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
                    //        alert(location_detl_hdr);
                    //        alert(location_detl_body_cnt);
                    //        alert(frm_hit);
                    //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?intpropertyid=' + $(this).parent().find('input:hidden[name$="hdnintpropertyid"]').val(), location_detl_ftr, frm_hit);
                });
            });
//            function pageLoad() {
//                $('.viewDetail').click(function () {

//                    debugger;
//                    var location_detl_hdr = 'View details';
//                    var location_detl_body_cnt = 'ReportOnTransportAffiliationDetail.aspx';
//                    var frm_hit = 1000;
//                    var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
//                    //	    openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
//                    //        alert(location_detl_hdr);
//                    //        alert(location_detl_body_cnt);
//                    //        alert(frm_hit);
//                    //        alert($(this).parent().find('input:hidden[name$="hdnIddd"]').val());
//                    openPageModal(location_detl_hdr, location_detl_body_cnt + '?intpropertyid=' + $(this).parent().find('input:hidden[name$="hdnintpropertyid"]').val(), location_detl_ftr, frm_hit);
//                });

//            }
    </script>
</asp:Content>
