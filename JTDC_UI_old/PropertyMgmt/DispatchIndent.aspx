<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="DispatchIndent.aspx.cs" Inherits="DispatchIndent" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Dispatch Indent"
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
                                   
                                    <asp:DropDownList ID="ddUser" CssClass="form-control" runat="server" AutoPostBack="True"
                                        Width="200" OnSelectedIndexChanged="ddUser_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                        <asp:ListItem Value="1">Head office</asp:ListItem>
                                        <asp:ListItem Value="2">TIC</asp:ListItem>
                                        <asp:ListItem Value="3">Unit</asp:ListItem>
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
                    <div class="form-group" runat="server" id="divLocation">
                        <table>
                            <tr>
                                <td class="tdWidth">
                                    <asp:Label runat="server" ID="lblLocation">
                        Location</asp:Label>
                                </td>
                                <td>
                                    
                                    <asp:DropDownList ID="ddLocation" CssClass="form-control" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddLocation_SelectedIndexChanged" Width="200">
                                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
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
                                    <td>
                                    <label class="col-lg-2 col-sm-2">
                    Dispatch date.</label>
                <div class="col-md-3 col-sm-4">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtDispatchDate" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    <span class="requireed">*</span>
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
    <div id="viewTable">
        <asp:GridView ID="gvDispIndent" runat="server" class="table table-bordered table-condensed"
            AutoGenerateColumns="False" onrowdatabound="gvDispIndent_RowDataBound">
            <RowStyle CssClass="gridrow" />
            <Columns>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="OrderBy" HeaderText="Request Send By" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                <asp:BoundField DataField="NoOfItems" HeaderText="No. of Items Reuested" ControlStyle-CssClass="Req" />
                <asp:BoundField DataField="NoOfItemsDisp" HeaderText="No Of Items Dispatched" ControlStyle-CssClass="Disp"/>
                 
                <asp:TemplateField HeaderText="No of Items Dispatch">
                    <ItemTemplate>
                        <asp:TextBox ID="txtNoOfItemsDisp" runat="server" CssClass="form-control Disp" MaxLength="9"
                            onkeyup="return textedit(txtAddress);" Width="100px" Height="30px" Text="0" style="text-align:right"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="txtNoOfItemsDispE" runat="server" TargetControlID="txtNoOfItemsDisp"
                            FilterType="Numbers">
                        </cc1:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnNoOfItems" runat="server" Value='<%#Eval("NoOfItems") %>' />
                        <asp:HiddenField ID="hdnNoOfItemsDisp" runat="server" Value='<%#Eval("NoOfItemsDisp") %>' />
                        <asp:HiddenField ID="hdnReqIndentId" runat="server" Value='<%#Eval("ReqIndentId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" Visible="true" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <div class="form-group">
        <div class="col-sm-12 text-center" style="padding-top: 10px;">
            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Dispatch"
                TabIndex="16" OnClick="btnSubmit_Click" />
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset&nbsp;&nbsp;&nbsp;"
                TabIndex="17" OnClick="btnReset_Click" />
        </div>
    </div>
    <script type="text/javascript">

        function pageLoad() {


            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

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

            totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
            if (totChecked == totChk && totChecked>0) {
                $('[id$=chkSelectAll]').prop('checked', true);
            } else {
                $('[id$=chkSelectAll]').prop('checked', false);
            }

            $('#mainContent_btnSubmit').click(function (e) {

                if (!ValidateDropdown('mainContent_ddRequestNo', 'Request No')) {

                    return false;


                };

                if (!ValidateDropdown('mainContent_txtDispatchDate', 'Dispatch date')) {

                    return false;


                };

                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Dispatch');
                    e.preventDefault();
                    return false;
                }

             







                if (!confirm('Do you want to Dispatch?')) {
                    return false;
                };
            });
        }

    </script>
</asp:Content>
