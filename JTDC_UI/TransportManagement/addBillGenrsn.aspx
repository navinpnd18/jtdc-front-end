<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addBillGenrsn" CodeFile="addBillGenrsn.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Add Bill Generation";
        $(function () {
            $("#hrefPrint").click(function () {
                // Print the DIV.
                $("#printdiv").print();
                return (false);
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12" >
        <div class="form-group">
            <label class="col-lg-1 col-sm-2 control-label no-padding-right" for="ddlDistrict" style="display:none">
                Transporter</label>
            <div class=" col-sm-4" style="display:none">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlTransporter" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
                <asp:HiddenField ID="hdnEntity" runat="server" Value="0" />
            </div>
            <label class="col-lg-1 col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Ticket No</label>
            <div class="col-lg-2 col-sm-4">
                <span class="colon">:</span>
                <asp:TextBox ID="txtTickt" runat="server" CssClass="form-control" />
                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtTickt"
                                FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                                ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                <span class="requireed">*</span>
            </div>
            <div class="col-lg-1 col-sm-offset-1 col-sm-2">
                <asp:Button ID="Submit" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                    OnClick="Submit_Click" />
            </div>
        </div>
    </div>
    <div class="clearfix">
    </div>
    <div id="div3" runat="server">
        <asp:Label ID="lblMsg" runat="server"></asp:Label></div>
    <div runat="server" id="div1">
        <h4>
            Visitor Details</h4>
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Ticket No.</label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblTicketNo" runat="server" Font-Bold="true"></asp:Label>
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Bill History</label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span> <a class="viewDetail" href="#" title="View History">View
                            Bill History</a>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Name
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblVisitorName" runat="server"></asp:Label>
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Address
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblAddress" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Mobile No.
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblMob" runat="server"></asp:Label>
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Pick up From-To
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblFrom" runat="server"></asp:Label>
                        -
                        <asp:Label ID="lblTo" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Pick up Date
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblPickUpDate" runat="server"></asp:Label>
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Pick up Time
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblTime" runat="server"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
        <h4>
            Booking Details</h4>
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Transporter Name
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblTransporterNm" runat="server"></asp:Label>
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Contact Person</label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblContact" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Transporter Address
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lbladds" runat="server"></asp:Label>
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Contact No
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblContactNo" runat="server"></asp:Label>
                    </div>
                </div>
                 <div class="form-group">
                    <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Estimated Distance
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblPreDistance" runat="server" Text="  "></asp:Label>  (KM)
                        
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Estimated Duration
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblPreDuration" runat="server" Text="  "></asp:Label>  (Hrs)
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Actual Pickup Time
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtPickUpTime" runat="server" style="cursor:pointer" class="form-control input-small timepicker1"></asp:TextBox>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                     <label class="col-lg-1 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Night halt
                    </label>
                    <div class="col-sm-1">
                        <span class="colon">:</span>
                         <asp:CheckBox ID="chkNight" runat="server" AutoPostBack="true" OnCheckedChanged="chkNight_CheckedChanged"/>
                    </div>
                    <div id="divNight" runat="server">
                     <label class="col-lg-1 col-sm-1 control-label no-padding-right">
                        Others
                    </label>
                    <div class="col-lg-1 col-sm-1">
                        <asp:TextBox ID="txtOthers" CssClass="form-control" runat="server" Style="text-align: right"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtOthers"
                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        </div>
                        </div>
                </div>
                <div class="form-group">
                <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Actual Pickup From
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtFrom" CssClass="form-control" runat="server"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtFrom"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Actual Pickup To
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtTo" CssClass="form-control" runat="server"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtTo"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span> <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                        Initial Meter Reading
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtInitialKM" AutoPostBack="true" CssClass="form-control" runat="server" 
                            Style="text-align: right" ontextchanged="txtInitialKM_TextChanged"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtInitialKM"
                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                        Final Meter Reading
                    </label>
                    <div class="col-lg-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtFinalKM" CssClass="form-control" runat="server" 
                            Style="text-align: right" AutoPostBack="true" ontextchanged="txtFinalKM_TextChanged"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtFinalKM"
                            FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Actual KM.
                    </label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtKM" CssClass="form-control" runat="server" Style="text-align: right"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtKM"
                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".-">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-1 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                        Actual Duration
                    </label>
                    <div class="col-sm-1">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtDuration" CssClass="form-control" MaxLength="2" runat="server"></asp:TextBox><span
                            style="text-align: right">Hr</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtDuration"
                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <div class="col-sm-1">
                        <asp:TextBox ID="txtDurationMin" CssClass="form-control"  MaxLength="2" runat="server"></asp:TextBox>Min
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender90" runat="server" TargetControlID="txtDurationMin"
                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span></div>
                    <div class="col-sm-1 col-sm-offset-1">
                        <asp:Button ID="btnCal" CssClass="btn btn-success btn-sm" runat="server" Text="Calculate"
                            OnClick="btnCal_Click" /></div>
                </div>
                <div class="form-group">
                    <label class="col-lg-6 col-sm-7 col-lg-offset-4 col-sm-offset-5 no-padding-right text-right">
                        (Note:-Final Bill Amount will be calculated based on actual KM. & Time duration
                        taken by visitor)</label>
                </div>
            </div>
        </div>
        <h4>
            Bill Details</h4>
            <div class="addTable">
        <div class="bg-white addTable table-responsive">
            <table  class="table table-bordered full-table margnbot0">
                <tr>
                    <td width="1500px">
                        Tot. Bill Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                    </td>
                    
                    <td>
                    <a class="viewDetail2" href="#" title="View Details"> <asp:Label ID="lbltotBill" runat="server" CssClass="control-control red"></asp:Label></a>   
                    </td>
                </tr>
                <tr>
                    <td width="1500px">
                        Discount
                        (<asp:Label ID="lblDiscountValue" runat="server" Text=" "></asp:Label>
                        %)
                        (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                    </td>
                   
                    <td>
                        <asp:Label ID="lblDiscount" runat="server" Text=" "></asp:Label>
                    </td>
                </tr>
              <%--  <tr>
                    <td>
                        After Discount Amt. (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblAftrDisAmt" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Tot. Paid Amt.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblPaidAmt" runat="server"></asp:Label>
                    </td>
                </tr>--%>
              <%--  <tr>
                    <td>
                        Service Tax
                        <asp:Label ID="lblTaxPer" runat="server" Text=" "></asp:Label>
                        %(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                        <br />
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblServiceTax" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Tot. Payable Amt. (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblPaybleAmt" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Tot. Paid Amt.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblPaidAmt" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Balance Due (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblBalanceDue" runat="server"></asp:Label>
                    </td>
                </tr>--%>
            </table>
            <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("DESC") %>'></asp:Label>
                                    (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("ActualPrice") %>'></asp:Label>
                                </ItemTemplate>
                                 <ItemStyle Width="50px" />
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
        <div class="col-sm-12 text-left" style="padding-top: 10px;" runat="server" id="divToPay">
            <asp:CheckBox ID="ChkToPay" runat="server" AutoPostBack="true" OnCheckedChanged="ChkToPay_CheckedChanged" />
            <strong>Do you want to Pay Due Amount</strong>
        </div>
        </div>
        <div runat="server" id="divPaymentDetails">
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                            Mode of Payment</label>
                        <div class="col-lg-3 col-sm-4">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rdbModPymnt" runat="server" RepeatDirection="Horizontal"
                                AutoPostBack="true" RepeatLayout="Flow" OnSelectedIndexChanged="rdbModPymnt_SelectedIndexChanged">
                                <asp:ListItem Value="1" Text="&nbsp;Cash&nbsp" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="2" Text="&nbsp;Cheque&nbsp"></asp:ListItem>
                                <asp:ListItem Value="3" Text="&nbsp;DD&nbsp"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="form-group" runat="server" id="trIssueDt">
                        <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                            Issue Date
                        </label>
                        <div class="col-lg-3 col-sm-4">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtIssueDate" runat="server" style="cursor:pointer" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </div>
                    </div>
                    <div class="form-group" id="trChqDDNo" runat="server">
                        <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                            Cheque/DD No.</label>
                        <div class="col-lg-3 col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtChqDDNo" runat="server" CssClass="form-control" Style="text-align: right"
                                MaxLength="6"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                                FilterMode="ValidChars" FilterType="Custom, Numbers">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="clearfix">
        </div>
        <div class="form-group">
            <div class="col-sm-6 col-lg-offset-5 col-sm-offset-1" style="padding-top: 10px;">
                <asp:Button ID="btnGenerate" CssClass="btn btn-success btn-sm" runat="server" Text="Generate"
                    TabIndex="13" OnClick="btnGenerate_Click" />
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                    TabIndex="14" OnClick="btnReset_Click" />
                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                <asp:HiddenField ID="hdnType" runat="server" Value="0" />
                <asp:HiddenField ID="hdnCatId" runat="server" Value="0" />
                <asp:HiddenField ID="hdnValue" runat="server" Value="0" />
                <asp:HiddenField ID="hdnPaid" runat="server" Value="0" />
                <asp:HiddenField ID="hdnAmt" runat="server" Value="0" />
                <asp:HiddenField ID="hdnActualAmt" runat="server" Value="0" />
                <asp:HiddenField ID="hdnExtraHrtaken" runat="server" Value="0" />
                <asp:HiddenField ID="hdnExtraHrAmt" runat="server" Value="0" />
                <asp:HiddenField ID="hdnExtraKMtaken" runat="server" Value="0" />
                <asp:HiddenField ID="hdnExtraKMAmt" runat="server" Value="0" />
                <asp:HiddenField ID="hdnTotalAmt" runat="server" Value="0" />
                  <asp:HiddenField ID="hdnBillAmt" runat="server" Value="0" />
            </div>
        </div>
        <div class="clearfix">        </div>
    </div>
    <div class="addTable">
    <div id="Div2" runat="server" class="white-bg margint-25 pd-10">
        <h4>
            Local Rates</h4>
        <div class="form-horizontal table-responsive">
            <table class="table table-bordered">
                <tr>
                    <td width="170">
                        Upto 4 hrs & 40 km
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="80">
                        <asp:Label ID="Label1" runat="server" Text="880.00"></asp:Label>
                    </td>
                    <td width="170">
                        Upto 8 hrs & 80 km
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="80">
                        <asp:Label ID="Label2" runat="server" Text="1386.00"></asp:Label>
                    </td>
                    <td width="170">
                        Extra Per Km in Rs
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="80">
                        9.00
                    </td>
                    <td width="170">
                        Extra Per Hrs. in Rs
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td>
                        88.00
                    </td>
                </tr>
            </table>
        </div>
        <h4>
            Outstation Rates Charges min 250 km/day</h4>
        <div class="form-horizontal table-responsive">
            <table class="table table-bordered">
                <tr>
                    <td width="170">
                        Rate per km
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="80">
                        <asp:Label ID="Label3" runat="server" Text="09.50"></asp:Label>
                    </td>
                    <td width="170">
                        Night halt Charges(Rs)
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="Label4" runat="server" Text="165.00"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    </div>
    <!-- Modal -->
    <script type="text/javascript" language="javascript">


        function OpenPopupNew1(SId) {
            try {
                //                    $('.close').removeAttr("disabled");
                //                    try { MaintainScroll(); } catch (e) { }
                var location_detl_hdr = 'Invoice';
                var location_detl_body_cnt = 'invoiceGenerate.aspx?SId=' + SId + '';
                var frm_hit = 330;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
            } catch (e) {

            }
        }


        Sys.Application.add_load(function () {
            $('.timepicker1').timepicker();
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $('.viewDetail').click(function () {
                var location_detl_hdr = 'View Bill History';
                var sid = $("#mainContent_hdnId").val();
                var location_detl_body_cnt = 'PaymentHistory.aspx?SId=' + sid + '';
                var frm_hit = 330;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
            });

            $('.viewDetail2').click(function () {
                var location_detl_hdr = 'View Payment Details';
                var sid = $("#mainContent_hdnActualAmt").val();
                var EHrt = $("#mainContent_hdnExtraHrtaken").val();
              
                var EHrA = $("#mainContent_hdnExtraHrAmt").val();
               
                var EKT = $("#mainContent_hdnExtraKMtaken").val();
               
                var EKA = $("#mainContent_hdnExtraKMAmt").val();
                
                var TtlA = $("#mainContent_hdnTotalAmt").val();
                
                var location_detl_body_cnt = 'TotalPaymentDetails.aspx?SId=' + sid + '&EHrt=' + EHrt + '&EHrA=' + EHrA + '&EKT=' + EKT + '&EKA=' + EKA + '&TtlA=' + TtlA + '';
                
                var frm_hit = 100;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
            });

            function CalDistance() {
                var initial = $("#mainContent_txtInitialKM").val();
                var final = $("#mainContent_txtFinalKM").val();
                var actualKM = (parseFloat(final) - parseFloat(initial));
                $("#mainContent_txtKM").val(parseFloat(actualKM));
            }

//            $("#mainContent_txtFinalKM").change(function () {
//                CalDistance();
//            });


            $("#mainContent_btnCal").click(function (e) {
                if (!BlankTextBox('mainContent_txtPickUpTime', 'Actual Pickup Time')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPickUpTime')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtFrom', 'Actual Pickup From')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtFrom')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtTo', 'Actual Pickup To')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtTo')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtInitialKM', 'Initial Meter Reading')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtInitialKM')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtFinalKM', 'Final Meter Reading')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtFinalKM')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtKM', 'Actual KM.')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtKM')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDuration', 'Actual Duration')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDurationMin', 'Actual Duration')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDuration')) {
                    return false;
                };

            });
            $("#mainContent_btnGenerate").click(function (e) {

                if (!BlankTextBox('mainContent_txtPickUpTime', 'Actual Pickup Time')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPickUpTime')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtFrom', 'Actual Pickup From')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtFrom')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtTo', 'Actual Pickup To')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtTo')) {
                    return false;
                };

                if (!BlankTextBox('mainContent_txtInitialKM', 'Initial Meter Reading')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtInitialKM')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtFinalKM', 'Final Meter Reading')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtFinalKM')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtKM', 'Actual KM.')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtKM')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDuration', 'Actual Duration')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDurationMin', 'Actual Duration')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDuration')) {
                    return false;

                    if (!IsSpecialCharacter1stPalce('mainContent_txtDurationMin')) {
                        return false;

                    };
                };


                var tdate = new Date();
                var dd = tdate.getDate(); //yields day
                var MMM = month[tdate.getMonth()]; //yields month
                var yyyy = tdate.getFullYear(); //yields year
                var curDate = dd + "-" + MMM + "-" + yyyy;
                var val = document.getElementById('mainContent_lblPickUpDate').innerHTML;
                var dateParts = val.split("-");
                var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
                var PickUp = new Date(newDateStr);
                var dateParts1 = curDate.split("-");
                var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
                var tdate = new Date(newDateStr1);

                if (PickUp > tdate) {
                    alert('You can not generate bill before Pickup date');
                    $("#mainContent_btnGenerate").focus();
                    return false;
                }
                var sid = $("#mainContent_hdnValue").val();
                if ((parseFloat(sid)) >= 0) {
                    if (document.getElementById('mainContent_ChkToPay').checked == false) {
                        alert('Please choose Do you want to Pay Due Amount');
                        $("#mainContent_ChkToPay").focus();
                        return false;
                    }


                    if ($("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "1") {
                        if (!BlankTextBox('mainContent_txtIssueDate', 'Issue Date')) {
                            return false;
                        }

                        if (!CheckGreaterDate('mainContent_txtIssueDate', 'Issue Date')) {
                            return false;
                        };
                        if (!BlankTextBox('mainContent_txtChqDDNo', 'Cheque/DD No.')) {
                            return false;
                        }
                        if ($.trim($("#mainContent_txtChqDDNo").val()).length != 6) {
                            alert('Please enter 6 digit Cheque/Draft No.');
                            $('#mainContent_txtChqDDNo').focus();
                            return false;
                        }
                        if (($.trim($("#mainContent_txtChqDDNo").val()).length) == (($("#mainContent_txtChqDDNo").val()).split(/0/g).length - 1)) {
                            alert('Please enter valid Cheque/Draft No.');
                            $("#mainContent_txtChqDDNo").focus();
                            return false;
                        }
                    }
                }
                return Confirm();
            });

            $("#mainContent_Submit").click(function (e) {
                if (!BlankTextBox('mainContent_txtTickt', 'Ticket No')) {
                    return false;
                };
            });
        });
        function pageLoad() {
            $("#mainContent_txtDiscount").blur(function () {
                makeDecimal(this);
            });
            $("#mainContent_txtInitialKM").blur(function () {
                makeDecimal(this,3);
            });
            $("#mainContent_txtFinalKM").blur(function () {
                makeDecimal(this,3);
            });
            $("#mainContent_txtOthers").blur(function () {
             makeDecimal(this);
            });
        
       
        }
        function Confirm() {
            if (document.getElementById('mainContent_hdnId').value == "0") {
                if (!confirm('Are you sure you want to Generate Invoice?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if (document.getElementById('mainContent_hdnId').value != "0") {
                if (!confirm('Are you sure you want to Generate Invoice?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        }


      
      
    </script>
</asp:Content>
