<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="addBillGeneration.aspx.cs" Inherits="addBillGeneration" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Hotel Invoice"
    </script>
    <style type="text/css">
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="table-responsive">
                <div class="searchTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-lg-1 col-sm-2">
                                O.R.S No.</label>
                            <div class="col-sm-4">
                                <asp:TextBox ID="txtORSNo" class="form-control" runat="server"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtORSNo"
                            FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                            </div>
                            <div class="col-sm-2">
                                <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                    OnClick="btnShow_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="addTable" id="divDetails" runat="server">
                    <div class="form-horizontal">
                        <div class="well">
                            <div class="form-group">
                                <label for="txtCommission" class="col-sm-2 control-label">
                                    Payment History</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <%--<a href="#" data-toggle="modal" data-target="#myModal1">
                                Click here to see Payment History</a>--%>
                                    <a href="#" class="viewDetail">Click here to see Payment History Book Now</a>
                                    <asp:HiddenField ID="hdnBookingID" runat="server" />
                                </div>
                            </div>
                            <div class="form-group">
                                <label for="txtCommission" class="col-sm-2 control-label">
                                    Check In Date</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtCheckInDate" runat="server" MaxLength="15"
                                        TabIndex="6"> </asp:TextBox>
                                </div>
                                <label for="txtCommission" class="col-sm-2 control-label">
                                    Check Out Date</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtCheckOutDate" runat="server" MaxLength="15"
                                        TabIndex="6"> </asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group">
                                <label for="txtCommission" class="col-sm-2 control-label">
                                   Actual Check In Date</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>                                   
                                    <div class="input-group" style="width: 100%">
                                        <asp:TextBox ID="txtActualCheckInDate" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                                <label class="col-sm-2 control-label">
                                    Actual Check Out Date</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <div class="input-group" style="width: 100%">
                                        <asp:TextBox ID="txtActualCheckOutDate" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label">
                                    Actual Check In Time</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <div class="input-group timepicker">
                                        <asp:TextBox ID="txtActualCheckinTime" runat="server" class="form-control input-small timepicker1"></asp:TextBox>
                                        <%-- <input type="text" class="form-control input-small timepicker1">--%>
                                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                                    </div>
                                </div>
                                <label class="col-sm-2 control-label">
                                    Actual Check Out Time</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <div class="input-group timepicker">
                                        <asp:TextBox ID="txtActualCheckOutTime" runat="server" class="form-control input-small timepicker1"></asp:TextBox>
                                        <%-- <input type="text" class="form-control input-small timepicker1">--%>
                                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group">
                                
                                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                    <asp:Button ID="btnGenerate" CssClass="btn btn-success btn-sm" runat="server" Text="Calculate Total Amount"
                                        TabIndex="16" OnClick="btnGenerate_Click" OnClientClick="return validateDate();" />
                                </div>
                            </div>
                        </div>
                        <div class="form-horizontal">
                            <%-- <div runat="server" id="divNote" visible="false" style="text-align: right; font-weight: bold;
                        color: Red;">
                        * Note :- (A : Price Per Day) , (B : Price Per Extra Person) , (C : No Of Day)</div>--%>
                            <div id="viewTable1">
                                <asp:GridView ID="grdAmountDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader" ShowHeader="true" ShowFooter="true" OnRowDataBound="grdAmountDetails_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl.#">
                                            <ItemTemplate>
                                                <span>
                                                    <%#Container.DataItemIndex + 1%>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName"></asp:BoundField>
                                        <asp:BoundField HeaderText="No. Of Nights" DataField="NoOFDay"></asp:BoundField>
                                        <asp:BoundField HeaderText="Price (&#8377;)" DataField="PricePerDay"></asp:BoundField>
                                        <%-- <asp:BoundField HeaderText="Extra Person Rate (&#8377;)" DataField="ExtraPerson">
                                </asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Extra Person Rate (&#8377;)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("ExtraPersonRate") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:TemplateField HeaderText=" (A + B) x C">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCalculation" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Total Price (&#8377;)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
                                                <asp:HiddenField ID="hdnPricePerday" runat="server" Value='<%# Eval("PricePerDay") %>' />
                                                <asp:HiddenField ID="hdnExtraPerson" runat="server" Value='<%# Eval("ExtraPerson") %>' />
                                                <asp:HiddenField ID="hdnExtraPersonRate" runat="server" Value='<%# Eval("ExtraPersonRate") %>' />
                                                <asp:HiddenField ID="hdnNoOfDay" runat="server" Value='<%# Eval("NoOFDay") %>' />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotAmount" runat="server"></asp:Label>
                                            </FooterTemplate>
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
                            <div class="form-group">
                                <label for="txtLCharge" class="col-sm-2 control-label" style="display:none">
                                    Total Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>

                                    
                                <div class="col-sm-4" style="display:none">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
                                    
                                </div>
                                 <label for="txtLCharge" id="lblmsg" class="col-sm-8 control-label"  style="color:Red; display:none"  >

                                    NB &nbsp;&nbsp; :- &nbsp; Tax is calculated over booked amount </label>
                                <asp:HiddenField ID="hdnHotelID" runat="server" />
                            </div>
                            <div class="form-group" style="display:none">
                                <label for="txtUlCharge" class="col-sm-2 control-label">
                                    Discount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtDiscount" runat="server" Text="0.00" onFocus="if(this.value == '0. 00') {this.value = '';}"
                                        onblur=" if (this.value == '') { this.value = '0.00'; } makeDecimal(this);
                CheckDecimal(this);"></asp:TextBox>
                                    <asp:Button ID="btnTaxCalculate" CssClass="btn btn-success btn-sm" runat="server"
                                        Text="Calculate Tax" TabIndex="16" OnClientClick="return validateTaxCalculate();"
                                        OnClick="btnTaxCalculate_Click" />
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                             <asp:GridView ID="grdPaymentDetails" runat="server" 
                                    AutoGenerateColumns="False" CellPadding="0" 
                                    class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader" 
                                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" 
                                    ShowFooter="false" ShowHeader="false">
                                        <RowStyle CssClass="gridrow" />
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                                    (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("TaxAmount") %>'></asp:Label>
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
                            <div class="form-group">
                                <label class="col-lg-2 col-sm-2">
                                   
                                    Mode of Payment</label>
                                <div class="col-md-3 col-sm-4">
                                    <span class="colon">:</span>
                                    <div class="input-group" style="width: 100%">
                                        <asp:RadioButtonList ID="rbnModeOfPayment" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="1" Selected="True">Cash</asp:ListItem>
                                            <asp:ListItem Value="2">Cheque</asp:ListItem>
                                            <asp:ListItem Value="3">DD</asp:ListItem>
                                            <asp:ListItem Value="4">Card Swipe</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-lg-2 col-sm-2">
                                    Invoice Date</label>
                                <div class="col-md-3 col-sm-4">
                                    <span class="colon">:</span>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtBillDate" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group" id="divIssueDate" runat="server">
                                <label class="col-lg-2 col-sm-2">
                                    Issue Date</label>
                                <div class="col-md-3 col-sm-4">
                                    <span class="colon">:</span>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group" id="divDDCheque" runat="server">
                                <label class="col-lg-2 col-sm-2">
                                    Cheque/DD No.</label>
                                <div class="col-md-3 col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtChqDDNo" runat="server" CssClass="form-control" Style="text-align: right"
                                        MaxLength="15"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                                        FilterMode="ValidChars" FilterType="Custom, Numbers">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="form-group" id="divReference" runat="server">
                                <label class="col-lg-2 col-sm-4 control-label no-padding-right">
                                    Reference No.</label>
                                <div class="col-lg-3 col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtRefNo" runat="server" CssClass="form-control" Style="text-align: right"
                                        MaxLength="15"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRefNo"
                                        FilterMode="ValidChars" FilterType="Custom, Numbers,UppercaseLetters,LowercaseLetters">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                    Remarks</label>
                                <div class="col-md-3 col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtRemarks" runat="server" TextMode="MultiLine"
                                        Height="30px" TabIndex="12"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <div class="chrtr_lmt">
                                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Generate"
                                    TabIndex="16" OnClick="btnSubmit_Click" OnClientClick="return validateSubmit();" />
                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="17" />
                                <asp:HiddenField ID="hdnSubTotal" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnRounded" runat="server" />
                                <asp:HiddenField ID="hdnRoundedAmt"  runat="server" />
                            </div>
                        </div>
                    </div>
                </div>
                <asp:Label ID="lblMsg" runat="server" Visible="false" Style="height: 20px; padding: 5px;
                    font-weight: bold; font-size: medium; color: silver"></asp:Label>
            </div>
            <!-- Modal -->
            <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
                <div class="modal-dialog modal-lg" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span></button>
                            <h4 class="modal-title" id="myModalLabel">
                                Bill Print</h4>
                        </div>
                        <div class="modal-body">
                            <%-- <a href="#" id="hrefPrint" class="btn btn-warning btn-sm pull-right"><span class="glyphicon glyphicon-print"></span></a>--%>
                            <div class="addTable" id="viewTable">
                                <h4>
                                    Customer Details</h4>
                                <table class="table table-bordered">
                                    <tr>
                                        <td width="150">
                                            Customer Name
                                        </td>
                                        <td width="10" align="center">
                                            :
                                        </td>
                                        <td>
                                            <asp:Label runat="server" Text="Suresh Malhotra"></asp:Label>
                                        </td>
                                        <td width="150">
                                            Customer Address
                                        </td>
                                        <td width="10" align="center">
                                            :
                                        </td>
                                        <td width="300">
                                            <asp:Label runat="server" Text="BBSR"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Mobile No.
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            83773477773
                                        </td>
                                        <td>
                                            No. of Person
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            4
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Checkin Date/Time
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            11-Nov-2015 1:30 PM
                                        </td>
                                        <td>
                                            Checkout Date/Time
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            16-Nov-2015 1:30 PM
                                        </td>
                                    </tr>
                                </table>
                                <h4>
                                    Room Details</h4>
                                <table class="table table-bordered">
                                    <tr>
                                        <td width="150">
                                            Room No.
                                        </td>
                                        <td width="20" align="center">
                                            :
                                        </td>
                                        <td>
                                            1
                                        </td>
                                        <td width="150">
                                            Room Type
                                        </td>
                                        <td width="20" align="center">
                                            :
                                        </td>
                                        <td>
                                            AC
                                        </td>
                                    </tr>
                                </table>
                                <h4>
                                    Bill Details</h4>
                                <table class="table table-bordered">
                                    <tr>
                                        <td width="150">
                                            Bill Amount
                                        </td>
                                        <td width="10" align="center">
                                            :
                                        </td>
                                        <td>
                                            20,0000
                                        </td>
                                        <td width="150">
                                            Bill No.
                                        </td>
                                        <td width="10" align="center">
                                            :
                                        </td>
                                        <td>
                                            928823443
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Advance Amount
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            2000
                                        </td>
                                        <td>
                                            MR No.
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            KKHJ66777
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Actual Checkout Date
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            16-Nov-2015 1:30 PM
                                        </td>
                                        <td>
                                            Total Payable
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            19540
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            VAT
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            100
                                        </td>
                                        <td>
                                            Discount
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            2
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            Balance Due
                                        </td>
                                        <td align="center">
                                            :
                                        </td>
                                        <td>
                                            12000
                                        </td>
                                        <td>
                                        </td>
                                        <td align="center">
                                        </td>
                                        <td>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                                Close</button>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
                <div class="modal-dialog modal-lg" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span></button>
                            <h4 class="modal-title" id="H1">
                                Bill Print</h4>
                        </div>
                        <div class="modal-body">
                            <a href="#" id="A1" class="btn btn-warning btn-sm pull-right"><span class="glyphicon glyphicon-print">
                            </span></a>
                            <div class="addTable" id="Div2">
                                <div class="form-horizontal" id="divHistory">
                                    <p class="bg-info" style="padding: 3px; font-weight: bold;">
                                        Payment History Details
                                    </p>
                                    <table class="table table-striped table-bordered table-hover table-responsive">
                                        <thead>
                                            <tr>
                                                <th width="50">
                                                    SL #
                                                </th>
                                                <th>
                                                    Customer Name
                                                </th>
                                                <th>
                                                    Money Receipt No.
                                                </th>
                                                <th>
                                                    Paid Amount
                                                </th>
                                                <th>
                                                    Bill Date
                                                </th>
                                                <th>
                                                    ORS No.
                                                </th>
                                                <th>
                                                    Remarks
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    1
                                                </td>
                                                <td>
                                                    Suraj Patra
                                                </td>
                                                <td>
                                                    1121
                                                </td>
                                                <td>
                                                    900
                                                </td>
                                                <td>
                                                    21-Nov-2015
                                                </td>
                                                <td>
                                                    400
                                                </td>
                                                <td>
                                                    Ok
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    2
                                                </td>
                                                <td>
                                                    Manish Pal
                                                </td>
                                                <td>
                                                    1122
                                                </td>
                                                <td>
                                                    300
                                                </td>
                                                <td>
                                                    21-Nov-2015
                                                </td>
                                                <td>
                                                    401
                                                </td>
                                                <td>
                                                    Ok
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    3
                                                </td>
                                                <td>
                                                    Srikant Jena
                                                </td>
                                                <td>
                                                    1123
                                                </td>
                                                <td>
                                                    500
                                                </td>
                                                <td>
                                                    21-Nov-2015
                                                </td>
                                                <td>
                                                    403
                                                </td>
                                                <td>
                                                    Ok
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    4
                                                </td>
                                                <td>
                                                    Mannat Singh
                                                </td>
                                                <td>
                                                    1124
                                                </td>
                                                <td>
                                                    1100
                                                </td>
                                                <td>
                                                    21-Nov-2015
                                                </td>
                                                <td>
                                                    404
                                                </td>
                                                <td>
                                                    Ok
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                                Close</button>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpProperty"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(pageLoad);
        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $('.timepicker1').timepicker();
            $("#mainContent_txtRemarks").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 400, 'Span2');

            var location_detl_hdr = 'Payment History Details';
            var location_detl_body_cnt = 'PaymentHistoryDetails.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $('#mainContent_hdnBookingID').val();
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BId=" + thisId, location_detl_ftr, frm_hit);
            });

            $('#mainContent_divIssueDate').hide();
            $('#mainContent_divDDCheque').hide();
            $('#mainContent_divReference').hide();
            $('#<%=rbnModeOfPayment.ClientID %>').change(function () {
                if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '1') {
                    $('#mainContent_divIssueDate').hide();
                    $('#mainContent_divDDCheque').hide();
                    $('#mainContent_divReference').hide();
                }
                else if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '2' || $('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '3') {
                    $('#mainContent_divIssueDate').show();
                    $('#mainContent_divDDCheque').show();
                    $('#mainContent_divReference').hide();
                }
                else {
                    $('#mainContent_divIssueDate').hide();
                    $('#mainContent_divDDCheque').hide();
                    $('#mainContent_divReference').show();
                }
                //                if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '1') {
                //                    $('#mainContent_divIssueDate').hide();
                //                    $('#mainContent_divDDCheque').hide();
                //                }
                //                else {
                //                    $('#mainContent_divIssueDate').show();
                //                    $('#mainContent_divDDCheque').show();
                //                }
            });
        }
        function validateDate() {
            if (!BlankTextBox('mainContent_txtActualCheckInDate', 'Actual Check In Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_txtCheckInDate', 'mainContent_txtActualCheckInDate', 'Check In Date', 'Actual Check In Date')) {
                return false;
            };
            if (!CompareGreaterDate('mainContent_txtCheckOutDate', 'mainContent_txtActualCheckInDate', 'Check Out Date', 'Actual Check In Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtActualCheckOutDate', 'Actual Check Out Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtActualCheckOutTime', 'Actual Check Out Time')) {
                return false;
            };
            if (!CompareDateRange('mainContent_txtActualCheckInDate', 'mainContent_txtActualCheckOutDate', 'Actual Check In Date', 'Actual Check Out Date')) {
                return false;
            };
            if (!CompareGreaterDate('mainContent_txtCheckOutDate', 'mainContent_txtActualCheckOutDate', 'Check Out Date', 'Actual Check Out Date')) {
                return false;
            };
            
            if (!confirm('Are you sure you want to proceed?')) {
                return false;
            }
            else {
                return true;
            }
        }
        function validateTaxCalculate() {
            if (!BlankTextBox('mainContent_txtActualCheckOutDate', 'Actual Check Out Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtActualCheckOutTime', 'Actual Check Out Time')) {
                return false;
            };
           
            if ($('#mainContent_hdnHotelID').val() == '') {
                alert('Please Click on Calculate Total Amount button !');
                $('#mainContent_btnGenerate').focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtDiscount', 'Discount')) {
                return false;
            };
        }
        function validateSubmit() {
            if (!BlankTextBox('mainContent_txtActualCheckOutDate', 'Actual Check Out Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtActualCheckOutTime', 'Actual Check Out Time')) {
                return false;
            };
            if ($('#mainContent_hdnHotelID').val() == '') {
                alert('Please Click on Calculate Total AMount button !');
                $('#mainContent_btnGenerate').focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtDiscount', 'Discount')) {
                return false;
            };
            var rowscount = $(".gridrow").length;
            if (rowscount == "0") {
                alert("Please click on Calculate Tax button first!");
                $("#mainContent_btnTaxCalculate").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtBillDate', 'Invoice Date')) {
                return false;
            };

            if (!CheckGreaterDate('mainContent_txtBillDate', 'Invoice Date')) {
                return false;
            };
            //            if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() != '1') {
            //                if (!BlankTextBox('mainContent_txtIssueDate', 'Issue Date')) {
            //                    return false;
            //                };
            //                if (!BlankTextBox('mainContent_txtChqDDNo', 'Cheque/DD No.')) {
            //                    return false;
            //                };
            //            }
            if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '2' || $('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '3') {
                if (!BlankTextBox('mainContent_txtIssueDate', 'Issue Date')) {
                    return false;
                };
                if (!CompareDateRange('mainContent_txtIssueDate', 'mainContent_txtBillDate', 'Issue date', 'Invoice date')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtChqDDNo', 'Cheque/DD No.')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtChqDDNo')) {
                    return false;
                };
                
            }


           


            if ($('#<%=rbnModeOfPayment.ClientID %> input:checked').val() == '4') {

                if (!BlankTextBox('mainContent_txtRefNo', 'Reference No.')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRefNo')) {
                    return false;
                };
            }
            if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                return false;
            };
            if (!confirm('Are you sure you want to generate bill?')) {
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</asp:Content>
