<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="LeasedPropertyDtl.aspx.cs" Inherits="PropertyMgmt_LeasedPropertyDtl" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Leased Property"
        LinkTitle = "Leased Property"
    </script>
    <style>
        .headerCssClass {
            color: white;
            padding: 4px;
        }

        .contentCssClass {
            padding: 4px;
        }

        .headerSelectedCss {
            color: white;
            padding: 4px;
        }

        .modal-title {
            padding-left: 4px;
            line-height: 2;
        }

        .fieldset1 {
            border: 2px solid #080080;
            -moz-border-radius: 8px;
            -webkit-border-radius: 8px;
            border-radius: 8px;
            background-color: #ffcf9382;
            padding: 16px;
        }

        .legend1 {
            margin-bottom: 0px;
            margin-left: 16px;
            font-size: 21px;
            COLOR: RED;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="container-fluid">
        <h2><i class="fa fa-medikit"></i>Leased Property Details</h2>

        <div class="form-group row">
            <div class="col-md-6">
                <label>Property<span style="color: #FF0000">*</span></label>
                <asp:DropDownList ID="ddlHotel" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-6">
                <label>Licence Holder<span style="color: #FF0000">*</span></label>
                <asp:TextBox ID="txtLicenseHolder" MaxLength="10" class="form-control" runat="server"></asp:TextBox>
            </div>
        </div>
        <div class="form-group row">
            <div class="col-md-2">
                <label>Allotment Yr<span style="color: #FF0000">*</span></label>
                <asp:TextBox ID="txtAllotmentYr" MaxLength="8" class="form-control" TabIndex="3" runat="server"
                    Width="80px"></asp:TextBox>
                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtAllotmentYr"
                    FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                </cc1:FilteredTextBoxExtender>
            </div>
            <div class="col-md-2">
                <label>Agreement From<span style="color: #FF0000">*</span></label>
                <div class="input-group">
                    <asp:TextBox ID="txtAgreementFrom" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                </div>
            </div>
            <div class="col-md-2">
                <label>Agreement To<span style="color: #FF0000">*</span></label>
                <div class="input-group">
                    <asp:TextBox ID="txtAgreementTo" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                </div>
            </div>
            <div class="col-md-2">
                <label>Annual License Fee<span style="color: #FF0000">*</span></label>
                 <asp:TextBox ID="txtAnnualLicenseFee_agreement" runat="server" MaxLength="10" CssClass="form-control"
                                    onBlur="Count(this);" Style="text-align: right" onfocus="if (this.value == '0.00') {this.value = '';}"
                                    value="0.00"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Flt_txtAmount" runat="server" TargetControlID="txtAmount"
                                    ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                                </cc1:FilteredTextBoxExtender>
            </div>
            <div class="col-md-2">
                <label>Frequency of Payments<span style="color: #FF0000">*</span></label>
                <asp:DropDownList ID="ddlFreq" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                    <asp:ListItem Value="1">Yearly</asp:ListItem>
                    <asp:ListItem Value="2">Half Yearly</asp:ListItem>
                    <asp:ListItem Value="3">Quarterly</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <label>Annual Increment<span style="color: #FF0000">*</span></label>
                <asp:TextBox ID="txtAnnualIncrement" class="form-control" TabIndex="3" runat="server"
                    Width="100px"></asp:TextBox>
            </div>
        </div>
        <div class="form-group row">
            <div class="col-md-6">
                <label>Performance Security<span style="color: #FF0000">*</span></label>
                <asp:TextBox ID="txtPerformanceSecurity" class="form-control" TabIndex="3" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <label>Auto Alert<span></span></label>

                <asp:CheckBox ID="chkAutoAlert" class="form-control" TabIndex="3" runat="server"></asp:CheckBox>
            </div>
            <div class="col-md-2">
                <label>Before how many days ?<span></span></label>
                 <asp:DropDownList ID="ddlAlrtBfrDays" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="1">1 Day</asp:ListItem>
                                    <asp:ListItem Value="2">2 Days</asp:ListItem>
                                    <asp:ListItem Value="3">3 Days</asp:ListItem>
                                    <asp:ListItem Value="4">4 Days</asp:ListItem>
                                    <asp:ListItem Value="5">5 Days</asp:ListItem>
                                    <asp:ListItem Value="6">6 Days</asp:ListItem>
                                    <asp:ListItem Value="7">7 Days</asp:ListItem>
                                    <asp:ListItem Value="8">8 Days</asp:ListItem>
                                    <asp:ListItem Value="9">9 Days</asp:ListItem>
                                    <asp:ListItem Value="10">10 Days</asp:ListItem>
                                    <asp:ListItem Value="11">11 Days</asp:ListItem>
                                    <asp:ListItem Value="12">12 Days</asp:ListItem>
                                    <asp:ListItem Value="13">13 Days</asp:ListItem>
                                    <asp:ListItem Value="14">14 Days</asp:ListItem>
                                    <asp:ListItem Value="15">15 Days</asp:ListItem>
                                    <asp:ListItem Value="16">16 Days</asp:ListItem>
                                    <asp:ListItem Value="17">17 Days</asp:ListItem>
                                    <asp:ListItem Value="18">18 Days</asp:ListItem>
                                    <asp:ListItem Value="19">19 Days</asp:ListItem>
                                    <asp:ListItem Value="20">20 Days</asp:ListItem>
                                    <asp:ListItem Value="21">21 Days</asp:ListItem>
                                    <asp:ListItem Value="22">22 Days</asp:ListItem>
                                    <asp:ListItem Value="23">23 Days</asp:ListItem>
                                    <asp:ListItem Value="24">24 Days</asp:ListItem>
                                    <asp:ListItem Value="25">25 Days</asp:ListItem>
                                    <asp:ListItem Value="26">26 Days</asp:ListItem>
                                    <asp:ListItem Value="27">27 Days</asp:ListItem>
                                    <asp:ListItem Value="28">28 Days</asp:ListItem>
                                    <asp:ListItem Value="29">29 Days</asp:ListItem>
                                    <asp:ListItem Value="30">30 Days</asp:ListItem>
                                </asp:DropDownList>
            </div>
        </div>
        <div class="no-print">
            <div class="table-responsive">

                <%--                <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional">
                    <ContentTemplate>--%>
                <div class="form-group">
                    <div class="col-md-12">
                        <div class="form-group">
                            <div class="card" style="background-color: #fff!important;" id="Div1" runat="server">
                                <div class="card-header" style="background: #57b5e3!important;">
                                    <label style="font-size: 15px;"><b>Payment Schedule Details</b></label>
                                </div>
                                <div class="card-body">
                                    <table class="table table-striped table-bordered table-hover">
                                        <thead>
                                            <tr>
                                                <th>Payment Date<span style="color: #FF0000">*</span>
                                                </th>
                                                <th>Amount(in Rs.)<span style="color: #FF0000">*</span>
                                                </th>
                                                <th>Action
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <div class="input-group">
                                                        <asp:TextBox ID="txtDueDate" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtDueAmt" MaxLength="10" Width="80%" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtDueAmt"
                                                        FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnAddMore" CssClass="btn btn-primary btn-sm"
                                                        runat="server" Text="Add" OnClientClick="return validateDtlEntry();" OnClick="btnAddmore_Click" TabIndex="10" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                    <div style="height: auto; overflow: auto;">
                                        <asp:GridView ID="gvSchedule" runat="server" class="table table-bordered table-responsive"
                                            AutoGenerateColumns="false">
                                             <RowStyle CssClass="gridrow" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl#">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                               
                                                <asp:BoundField DataField="dtDueDate" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Payment Date" />
                                                <asp:BoundField DataField="dcDueAmt" HeaderText="Amount(in Rs.)" />
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfPaymentSchedule" Value='<%#Eval("inPaymentSchedule") %>'></asp:HiddenField>

                                                        <asp:LinkButton ID="imgBtnUpdate" CommandName="Update" runat="server" ToolTip="Edit"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
                                                        <asp:LinkButton ID="imgbtnDelete" CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete this record?');" runat="server" ToolTip="Delete"><i class="btn btn-xs bigger btn-danger ace-icon fa fa-trash-o icon-only bigger-110"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <br />
                <div class="modal-footer" style="padding: 5px; text-align: center;">
                    <div class="form-group">
                        <div class="col-md-offset-2 col-md-6">
                            <asp:Button runat="server" ID="btnSubmit" Text="Save" CssClass="btn btn-success btn-sm" OnClientClick="return validate();" OnClick="btnSubmit_Click"></asp:Button>
                            <asp:Button runat="server" ID="btnReset" Text="Close" CssClass="btn btn-danger btn-sm"></asp:Button>
                        </div>
                    </div>
                </div>
            </div>
            <%-- </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnSubmit" />
                    </Triggers>
                </asp:UpdatePanel>
                <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="UpdatePanel1"
                    runat="server">
                    <ProgressTemplate>
                        <div class="divWaiting">
                            <asp:Label ID="lblWait" runat="server" Text="Please wait... " />
                            <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/images/waiting.gif" />
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>--%>
        </div>
        <asp:HiddenField runat="server" ID="hdnId" Value="0" />
    </div>
    <%--Request.Url.AbsoluteUri--%>
    <script type="text/javascript">
        function validate() {
            if (!ValidateDropdown('<%=ddlHotel.ClientID%>', 'Property')) {
                return false;
            }
            if (!BlankTextBox('<%=txtLicenseHolder.ClientID%>', 'License Holder')) {
                return false;
            }
            if (!BlankTextBox('<%=txtAllotmentYr.ClientID%>', 'Allotment Year')) {
                return false;
            }
            if (!BlankTextBox('<%=txtAgreementFrom.ClientID%>', 'Agreement From')) {
                return false;
            }
            if (!BlankTextBox('<%=txtAgreementTo.ClientID%>', 'Agreement To')) {
                return false;
            }
            if ($('<%=txtAnnualLicenseFee_agreement.ClientID%>').val() == '0.00') {
                alert('Annual License Fee can not be Zero');
                $('<%=txtAnnualLicenseFee_agreement.ClientID%>').focus();
                return false;
            }
           
            if (!ValidateDropdown('<%=ddlFreq.ClientID%>', 'Frequency Payments')) {
                return false;
            }
            if (!BlankTextBox('<%=txtAnnualIncrement.ClientID%>', 'Annual Increment')) {
                return false;
            }
            if (!BlankTextBox('<%=txtPerformanceSecurity.ClientID%>', 'Performance Security')) {
                return false;
            }
           <%-- if (!BlankTextBox('<%=txtNoAlertDays.ClientID%>', 'No of Alert Days')) {
                return false;
            }--%>
            let rowscount = $(".gridrow").length;

            if (rowscount == "0" && $('#<%=hdnId.ClientID%>').val() == "0") {
                alert("Schedule cannot be empty");
                $("#mainContent_btnAddmore").focus();
                return false;
            }
            if ($("#<%=chkAutoAlert.ClientID%>").checked) {
                if (!ValidateDropdown('<%=ddlAlrtBfrDays.ClientID%>', 'Before how many days ?')) {
                    $('#mainContent_ddlAlrtBfrDays_chzn_anc').focus();
                    return false;
                }
            }

            if (document.getElementById('<%=hdnId.ClientID%>').value != "0") {
                if (!('Are you sure you want to Update?')) {
                    return false;
                }
                else {
                    return true;
                }

            }
        }
        function validateDtlEntry() {
            if (!ValidateDropdown('<%=txtDueDate.ClientID%>', 'Due Date')) {
                return false;
            }
            if (!ValidateDropdown('<%=txtDueAmt.ClientID%>', 'Due Amt')) {
                return false;
            }
        }
        function validateDtlEntryasd() {

            if (!ValidateDropdown('<%=txtDueDate.ClientID%>', 'Due Date')) {
                    return false;
                }
                if (!ValidateDropdown('<%=txtDueAmt.ClientID%>', 'Due Amt')) {
                    return false;
                }
            }

    </script>
    <script type="text/javascript">
        //On Page Load.
        $(function () {
            //SetDatePicker();
        });

        //On UpdatePanel Refresh.
        //var prm = Sys.WebForms.PageRequestManager.getInstance();
        //if (prm != null) {
        //    prm.add_endRequest(function (sender, e) {
        //        if (sender._postBackSettings.panelsToUpdate != null) {
        //           // SetDatePicker();
        //            //$(".form-control date-picker").hide();
        //        }
        //    });
        //};
        function pageLoad() {
            var dateNow = new Date();
            $('.date-picker').datepicker({
                startDate: dateNow,
                autoclose: true,
                todayHighlight: true
            });
        }
        function SetDatePicker() {
            $(".input-group date datepicker").datepicker();
            if ($("#mainContent_txtAgreementFrom").val() == '' || $("#mainContent_txtAgreementTo").val() == '' || $("#mainContent_txtDueDate").val() == '') {
                var dateNow = new Date();
                $('.input-group date datepicker').datepicker("setDate", dateNow);
            }
        }
    </script>
</asp:Content>
