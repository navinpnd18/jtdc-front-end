<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="ReceiveIndent.aspx.cs" Inherits="ReceiveIndent" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Receive Indent"
    </script>
    <style type="text/css">
        .modalBackground
        {
            filter: Alpha(Opacity=40);
            -moz-opacity: 0.4;
            opacity: 0.4;
            width: 100%;
            height: 100%;
            background-color: #999999;
            position: absolute;
            z-index: 500;
            top: 0px;
            left: 0px;
        }
        
        
        
        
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
        .style1
        {
            width: 344px;
        }
        .style2
        {
            width: 323px;
        }
        .style3
        {
            width: 115px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <table>
            <tr>
                <td class="style2">
                    <div class="form-group">
                        <table>
                            <tr>
                                <td >
                                    <asp:Label runat="server" ID="lblSelect" Width="100">
                        Request By</asp:Label>
                                </td>
                                <td>
                                    <%-- <asp:UpdatePanel ID="upddUser" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>--%>
                                    <asp:DropDownList ID="ddUser" CssClass="form-control" runat="server" AutoPostBack="True"
                                        Width="200" OnSelectedIndexChanged="ddUser_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                        <asp:ListItem Value="1">Head office</asp:ListItem>
                                        <asp:ListItem Value="2">TIC</asp:ListItem>
                                        <asp:ListItem Value="3">Unit</asp:ListItem>
                                    </asp:DropDownList>
                                    <%--</ContentTemplate>
                                <Triggers>
                                </Triggers>
                                </asp:UpdatePanel>--%>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
                
                <td>
                    <div class="form-group" runat="server" id="divLocation">
                        <table>
                            <tr>
                                <td class="tdWidth">
                                    <asp:Label runat="server" ID="lblLocation">
                        Location</asp:Label>
                                </td>
                                <td>
                                    <%--  <asp:UpdatePanel runat="server" ID="updLocation">
                                <ContentTemplate>--%>
                                    <asp:DropDownList ID="ddLocation" CssClass="form-control" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddLocation_SelectedIndexChanged" Width="200">
                                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                    </asp:DropDownList>
                                    <%-- </ContentTemplate>
                                     <Triggers>
                                     <asp:AsyncPostBackTrigger ControlID="ddUser" EventName="SelectedIndexChanged" />
                                     </Triggers >
                                    </asp:UpdatePanel>--%>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
                <td>
                    <div class="form-group" runat="server" id="divHotel">
                        <table>
                            <tr>
                                <td class="tdWidth">
                                    <asp:Label runat="server" ID="lblHotelName">
                        Hotel Name</asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddHotelName" CssClass="form-control" runat="server" Width="250"
                                        AutoPostBack="True" 
                                        onselectedindexchanged="ddHotelName_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- Selec --</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>

                <td>
                </td>
            </tr>
            
                </table>
                <table>
                
            <tr>
                <td class="style1">
                    <div>
                        <div class="form-group" runat="server" id="divReqIndent" visible="false" >
                            <table>
                                <tr>
                                    <td>
                                       <asp:Label runat="server" ID="Label1" Width="100">
                                            Request No.</asp:Label>
                                            </td>
                                            <td>
                                        <div  >
                                            <asp:DropDownList ID="ddRequestNo" runat="server" CssClass="form-control" Width="200">
                                                <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        </td>
                                         <td>
                                    <span class="requireed">*</span>
                                </td>
                                        <td>
                                        <div>
                                            <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                                OnClick="btnShow_Click" />
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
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
        <asp:GridView ID="gvRecIndent" runat="server" class="table table-bordered table-condensed"
            AutoGenerateColumns="False">
            <RowStyle CssClass="gridrow" />
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="OrderBy" HeaderText="Request Sent By" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                <asp:BoundField DataField="NoOfItems" HeaderText="No. of Items Request" />
                <asp:BoundField DataField="NoOfItemsDisp" HeaderText="No. of Items Dispatched" />
                <asp:BoundField DataField="NoOfItemRcv" HeaderText="No. of Items Received" />
                <asp:BoundField DataField="DateOfDispatch" HeaderText="Dispatch Date" />
                <asp:BoundField DataField="RcvDate" HeaderText="Receive date" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:TemplateField HeaderText="Receive">
                    <ItemTemplate>
                        <asp:UpdatePanel ID="pnllnk" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton runat="server" Text='<%#Eval("RcvStatus")%>' ID="lnkReceive" OnClick="lnkRcv_Click"></asp:LinkButton>
                                <asp:HiddenField ID="hdnDispatchIndentId" runat="server" Value='<%#Eval("DispatchIndentId") %>' />
                                <asp:HiddenField ID="hdnNoOfItemsDisp" runat="server" Value='<%#Eval("NoOfItemsDisp") %>' />
                                <asp:HiddenField ID="hdnDateOfDispatch" runat="server" Value='<%#Eval("DateOfDispatch") %>' />
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="lnkReceive" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
        </asp:GridView>
        <asp:HiddenField ID="hdnDispatchId" runat="server" Value="0" />
        <asp:HiddenField ID="hdnDispathItem" runat="server" Value="0" />
        <asp:Button ID="btnTarget" runat="server" Style="display: none" />
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" Visible="true" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <!-- Modal 1-->
    <asp:Panel ID="pnlPopup" runat="server" Style="display: none">
        <%--  <div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" >
           
            <div class="modal-dialog" role="document">--%>
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="lnkClose" runat="server" class="close" OnClientClick=" return HideModalPopup();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <asp:HiddenField ID="hdnDispatchDate" runat="server" Value="0" />
                <h4 class="modal-title" id="H4">
                    Receive Indent</h4>
            </div>
            <div class="modal-body">
                <div class="addTable">
                    <table>
                        <tr>
                            <td>
                                Invoice No
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td width="300">
                                <asp:TextBox ID="txtInvoiceNo" CssClass="form-control" runat="server" MaxLength="30" />
                                <span class="requireed">*</span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Receive Date
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td>
                                <div class="input-group" style="width: 100%">
                                    <asp:TextBox ID="txtReceiveDate" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                                <span class="requireed">*</span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                No. of Items Received
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td width="300">
                                <asp:TextBox ID="txtNoOfItemRcv" CssClass="form-control" runat="server" onKeyup="CheckSpecialCharacter(this);"
                                    onkeypress="return onlyNumbers(this,event);" MaxLength="9" style="text-align:right"/>
                                <span class="requireed">*</span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                No. of Items Damaged
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td width="300">
                                <asp:TextBox ID="txtnoOfItemDamage" CssClass="form-control" runat="server" onKeyup="CheckSpecialCharacter(this);"
                                    onkeypress="return onlyNumbers(this,event);" MaxLength="9" style="text-align:right"/>
                                <span class="requireed">*</span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Remarks
                            </td>
                            <td align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox class="form-control" ID="txtRemarks" runat="server" TextMode="MultiLine"
                                    TabIndex="12" MaxLength="400" />
                                <span class="requireed">*</span>
                                <div class="chrtr_lmt">
                                    <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                                <asp:HiddenField ID="hdnRemainChar" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td width="10" align="center">
                            </td>
                            <td>
                                <asp:UpdatePanel ID="u1" runat="server">
                                    <ContentTemplate>
                                        <%--<button type="button" id="btnSubmit" runat="server" class="btn btn-success btn-sm" onclick="return btnSubmit_onclick()">Submit</button>--%>
                                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                            OnClick="btnSubmit_Click" OnClientClick="return validate();" />
                                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnSubmit" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="modal-footer">
                <%--<button type="button" id="btnClose" class="btn btn-danger btn-sm" data-dismiss="modal"/>--%>
                <asp:Button ID="btnClose" CssClass="btn btn-danger btn-sm" runat="server" Text="Close"
                    OnClientClick="return HideModalPopup();" />
            </div>
        </div>
        <%--  </div>
        </div>--%>
    </asp:Panel>
    <cc1:ModalPopupExtender ID="modelPopup1" runat="server" PopupControlID="pnlPopup"
        TargetControlID="btnTarget" BackgroundCssClass="modalBackground">
    </cc1:ModalPopupExtender>
    <script type="text/javascript">


        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $("#mainContent_txtRemarks").bind('input description', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 400, 'Span2');

            $("#<%=btnShow.ClientID%>").click(function (e) {

                if (!ValidateDropdown('mainContent_ddRequestNo', 'Request No')) {

                    return false;


                };

            });


        }

        function ShowModalPopup() {
            debugger;

            $find('<%= modelPopup1.ClientID%>').show();
            return false;
        }
        function HideModalPopup() {
            $find('<%= modelPopup1.ClientID%>').hide();
            return false;
        }

        function CheckReceiveItem() {

            var hdnDispathItem = parseInt($("#<%=hdnDispathItem.ClientID %>").val());
            var itemRcv = parseInt($("#<%=txtNoOfItemRcv.ClientID %>").val());
            var itemDmg = parseInt($("#<%=txtnoOfItemDamage.ClientID %>").val());
            var sumrcvdmg = itemRcv + itemDmg;
            if (hdnDispathItem < itemRcv) {
                alert('Please enter valid No of Item(s) received, No of Item(s) receive must less than or equal to ' + hdnDispathItem);
                $("#<%=txtNoOfItemRcv.ClientID %>").focus();

                return false;
            }
            if (itemRcv < itemDmg) {
                alert(' No of Item(s) damage must be less than or equal to the No of Item(s) Receive !');
                $("#<%=txtnoOfItemDamage.ClientID %>").focus();

                return false;
            }
            else {
                return true;
            }
        }
        function validate() {

            if (!BlankTextBox('<%=txtInvoiceNo.ClientID%>', 'Invoice No')) {
                return false;
            }
            if (!BlankTextBox('<%=txtReceiveDate.ClientID%>', 'Receive Date')) {
                return false;
            }
            if (!CompareTwoDate('<%=hdnDispatchDate.ClientID %>', 'mainContent_txtReceiveDate', 'Dispatch Date', 'Receive date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtInvoiceNo', 'Invoice No')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtInvoiceNo')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtNoOfItemRcv', 'No Of Item receive')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtnoOfItemDamage', 'No Of Item Damage')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                return false;
            };

            if (!CheckReceiveItem()) {

                return false;
            };

            if (!confirm('Do you want to save?')) {
                return false;
            };
            return true;
        }

        function onlyNumbers(txt, event) {
            var charCode = (event.which) ? event.which : event.keyCode


            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }



    </script>
</asp:Content>
