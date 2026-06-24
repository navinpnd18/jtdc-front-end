<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="SchemeMonitoring_AddScheme" CodeFile="AddScheme.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Add Scheme";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div>
        <h5>
            Location Details</h5>
    </div>
    <div class="addTable table-responsive">
        <br />
        <table border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td width="15%">
                    State
                </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                    <asp:DropDownList ID="ddState" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="1" MaxLength="100" AutoPostBack="True" 
                        onselectedindexchanged="ddState_SelectedIndexChanged">
                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                    
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td >
                </td>
                <td width="15%" style="vertical-align: top">
                    District
                </td>
                <td width="1%" style="vertical-align: top">
                    :
                </td>
                <td width="10%" style="vertical-align: top">
                    <asp:DropDownList ID="ddDistrict" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="2" MaxLength="100" AutoPostBack="True" 
                        onselectedindexchanged="ddDistrict_SelectedIndexChanged">
                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                      
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1" style="vertical-align: top">
                    Location
                </td>
                <td width="1%" class="style1" style="vertical-align: top">
                    :
                </td>
                <td width="10%" class="style1" style="vertical-align: top">
                    <asp:DropDownList ID="ddLocation" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="3" MaxLength="100">
                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                   
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td width="15%" style="vertical-align: top">
                    Address
                </td>
                <td width="1%" style="vertical-align: top">
                    :
                </td>
                <td width="10%" style="vertical-align: top">
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="500"
                       Rows="3" TextMode="MultiLine" Width="300px"
                        TabIndex="4"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FEtxtAddress" runat="server" TargetControlID="txtAddress"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                </td>
            </tr>
        </table>
    </div>
    <div>
        <h5>
            Scheme Details</h5>
    </div>
    <div class="addTable table-responsive">
        <br />
        <table border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td width="15%">
                    Scheme Name
                </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                    <asp:TextBox ID="txtSchemeName" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="5" MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FEtxtProjectName" runat="server" TargetControlID="txtSchemeName"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="().- ">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td width="15%">
                    Sanction Date
                </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtSanctionDate" style="cursor:pointer" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy"  TabIndex="6"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1">
                    Sanction Amount.
                </td>
                <td width="1%" class="style1">
                    :
                </td>
                <td width="10%" class="style1">
                    <asp:TextBox ID="txtSasnctionAmount" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="7" MaxLength="12" style="text-align:right"></asp:TextBox>
                           <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtSasnctionAmount"
                            FilterType="Custom,Numbers" ValidChars="."/>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td width="15%">
                    Work Order Details
                </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                    <asp:TextBox ID="txtWODetails" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="8" MaxLength="100"></asp:TextBox>
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtWODetails" ValidChars="/"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom"/>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1">
                    Start Date
                </td>
                <td width="1%" class="style1">
                    :
                </td>
                <td width="10%" class="style1">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtStartDate" style="cursor:pointer" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy" TabIndex="9"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td width="15%">
                    End date
                </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtEndDate" style="cursor:pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                            TabIndex="10"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1" style="vertical-align: top">
                    Construction Area<br />
                    (In Squire Meter)</td>
                <td width="1%" class="style1" style="vertical-align: top">
                    :
                </td>
                <td width="10%" class="style1" style="vertical-align: top">
                    <asp:TextBox ID="txtConstrucionArea" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="11" MaxLength="10" style="text-align:right"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtConstrucionArea"
                        FilterType="Numbers"/>
                        <span class="requireed">*</span>
                </td>
                <td >
                </td>
                <td width="15%">
                    Extend End Date</td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtExtendEndDate" style="cursor:pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                            TabIndex="10"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td>
                    Construction Period<br />
                    (In Months)</td>
                <td>
                    :
                </td>
                <td>
                    <asp:TextBox ID="txtConsPeriod" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="12" MaxLength="3" style="text-align:right" ></asp:TextBox>
                          <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtConsPeriod"
                        FilterType="Numbers"/>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td rowspan="2" style="vertical-align: top">
                    Description
                </td>
                <td rowspan="2" style="vertical-align: top">
                    :
                </td>
                <td width="250px" rowspan="2" style="vertical-align: top">
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" MaxLength="500"
                       Rows="3" TextMode="MultiLine" Width="300px"
                        TabIndex="13"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FEtxtDescription" runat="server" TargetControlID="txtDescription"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                    
                </td>
            </tr>
             <tr>
                <td>
                    Sanction Order No
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:TextBox ID="txtSanctionOrderNo" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="12" MaxLength="16" style="text-align:right" ></asp:TextBox>
                          <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" TargetControlID="txtSanctionOrderNo" ValidChars="/"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom"/>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
            </tr>
        </table>
    </div>
    <div>
        <h5>
            Contractor Details</h5>
    </div>
    <div class="addTable table-responsive">
        <br />
        <table border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td width="15%">
                    Contractor Name
                </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                    <asp:TextBox ID="txtContractorName" CssClass="form-control" runat="server" 
                        Width="300px" TabIndex="14"
                        MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtContractorName"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                    </cc1:FilteredTextBoxExtender>
                  
                </td>
                <td>
                </td>
                <td width="15%">
                    Mobile No
                </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                   <asp:TextBox ID="txtMobileNo" CssClass="form-control" runat="server" 
                        Width="300px" TabIndex="15"
                        MaxLength="10"></asp:TextBox>
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                            FilterType="Numbers" TargetControlID="txtMobileNo">
                        </cc1:FilteredTextBoxExtender>
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1" style="vertical-align: top">
                    Phone No
                </td>
                <td width="1%" class="style1" style="vertical-align: top">
                    :
                </td>
                <td width="10%" class="style1" style="vertical-align: top">
                    <asp:TextBox ID="txtPhoneNo" CssClass="form-control" runat="server" 
                        Width="300px" TabIndex="16"
                        MaxLength="100"></asp:TextBox>
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                            FilterType="Numbers" TargetControlID="txtPhoneNo">
                        </cc1:FilteredTextBoxExtender>
                </td>
                <td >
                </td>
                <td rowspan="2" style="vertical-align: top">
                    Address
                </td>
                <td rowspan="2" style="vertical-align: top">
                    :
                </td>
                <td width="250px" rowspan="2" style="vertical-align: top">
                    <asp:TextBox ID="txtContractorAddress" runat="server" CssClass="form-control" MaxLength="500"
                        Rows="3" TextMode="MultiLine" Width="300px"
                        TabIndex="17"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtDescription"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                    </cc1:FilteredTextBoxExtender>
                 
                    <div class="chrtr_lmt">
                        <span id="Span1" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    License No
                </td>
                <td>
                    :
                </td>
                <td>
                    <asp:TextBox ID="txtLicenseNo" CssClass="form-control" runat="server" 
                        Width="300px" TabIndex="18"
                        MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtLicenseNo"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers"/>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1">
                    Pan No</td>
                <td width="1%" class="style1">
                    :
                </td>
                <td width="10%" class="style1">
                   <asp:TextBox ID="txtPanNo" CssClass="form-control" runat="server" 
                        Width="300px" TabIndex="18"
                        MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtPanNo"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers"/>
                   
                </td>
                <td>
                </td>
                <td width="15%">
                    Service Tax No</td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                   <asp:TextBox ID="txtServiceTaxNo" CssClass="form-control" runat="server" 
                        Width="300px" TabIndex="18"
                        MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" TargetControlID="txtServiceTaxNo"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers"/>
                   
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1">
                    Tin/Vat No
                </td>
                <td width="1%" class="style1">
                    :
                </td>
                <td width="10%" class="style1">
                    <asp:TextBox ID="txtTinNo" CssClass="form-control" runat="server" 
                        Width="300px" TabIndex="18"
                        MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" TargetControlID="txtTinNo"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers"/>
                  
                </td>
                <td>
                </td>
                <td width="15%">
                    Agency Name</td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                  <asp:TextBox ID="txtAgencyName" CssClass="form-control" runat="server" 
                        Width="300px" TabIndex="18"
                        MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" TargetControlID="txtAgencyName"
                         FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). "/>
                  
                </td>
            </tr>
           
           
           
        </table>
       
    </div>


    <div>
        <h5>
            Bank Information</h5>
    </div>
    <div class="addTable table-responsive">
        <br />
        <table border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td width="15%">
                      
                            Account No.
                        </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                            <asp:TextBox class="form-control" ID="txtAccountNo" MaxLength="20" runat="server"
                                TabIndex="19"  Width="300px">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" TargetControlID="txtAccountNo"
                                FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                           
                    
                </td>
                <td >
                </td>
                <td width="15%" style="vertical-align: top">
                        
                            Bank Name</td>
                <td width="1%" style="vertical-align: top">
                    :
                </td>
                <td width="10%" style="vertical-align: top">
                            <asp:DropDownList ID="ddlBankName" runat="server" CssClass="form-control" TabIndex="20"  Width="300px">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                          
                    
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1" style="vertical-align: top">
                       
                            Branch Name</td>
                <td width="1%" class="style1" style="vertical-align: top">
                    :
                </td>
                <td width="10%" class="style1" style="vertical-align: top">
                            <asp:TextBox class="form-control" ID="txtBranch" MaxLength="20" runat="server" TabIndex="21"  Width="300px">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" TargetControlID="txtBranch"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                ValidChars=" ">
                            </cc1:FilteredTextBoxExtender>
                           
                    
                </td>
                <td>
                </td>
                <td width="15%" style="vertical-align: top">
                      
                            IFSC Code</td>
                <td width="1%" style="vertical-align: top">
                    :
                </td>
                <td width="10%" style="vertical-align: top">
                            <asp:TextBox class="form-control" ID="txtIFSCCode" MaxLength="10" runat="server"
                                TabIndex="22"  Width="300px">
                            </asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" TargetControlID="txtIFSCCode"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                          
                 
                    
                </td>
            </tr>
        </table>
    </div>
    <div>




   <%-- --------------- --%>
     
        <div class="form-group">
            <div class="col-sm-8 col-sm-offset-2 pd-20">
                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                    TabIndex="23" OnClick="btnSubmit_Click" />
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                    TabIndex="24" OnClick="btnReset_Click" />
               <asp:HiddenField ID="hdnId" runat="server" Value="0" />
            </div>
        </div> </div>
    
        <script type="text/javascript">
            function pageLoad() {



                $("#mainContent_txtDescription").bind('input propertychange', function () {
                    chkMaxLength(this, 500, 'Span2');
                });
                chkMaxLength(document.getElementById('mainContent_txtDescription'), 500, 'Span2');

                $("#mainContent_txtContractorAddress").bind('input propertychange', function () {
                    chkMaxLength(this, 500, 'Span1');
                });
                chkMaxLength(document.getElementById('mainContent_txtContractorAddress'), 500, 'Span1');


                $('.date-picker').datepicker({
                    autoclose: true,
                    todayHighlight: true
                });
                $("#mainContent_txtSasnctionAmount").blur(function () {
                    makeDecimal(this);
                    CheckDecimal(this);
                    if (this.value == '') { this.value = '0.00'; }
                });
                $("#mainContent_btnSubmit").click(function (e) {
                    if (!ValidateDropdown('mainContent_ddState', 'State')) {
                        return false;


                    };

                    if (!ValidateDropdown('mainContent_ddDistrict', 'District')) {
                        return false;


                    };
                    if (!ValidateDropdown('mainContent_ddLocation', 'Location')) {
                        return false;


                    };



                    if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtSchemeName', 'Scheme Name')) {
                        return false;
                    };

                    if (!IsSpecialCharacter1stPalce('mainContent_txtSchemeName')) {

                        return false;
                    };


                    if (!BlankTextBox('mainContent_txtSanctionDate', 'Sanction Date')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtSasnctionAmount', 'Sanction Amount')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtSasnctionAmount')) {

                        return false;
                    };
                    if ($('#mainContent_txtSasnctionAmount').val()== "0.00") {
                        alert('Sanction amount can not be zero');
                        $('#mainContent_txtSasnctionAmount').focus();
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtWODetails', 'Work Order Details')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtWODetails')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtStartDate', 'Start date')) {
                        return false;
                    };

                    if (!BlankTextBox('mainContent_txtEndDate', 'End date')) {
                        return false;
                    };

                    if (!CompareTwoDate('mainContent_txtStartDate', 'mainContent_txtEndDate', 'Start date', 'End date')) {
                        return false;
                    };


                    if (!BlankTextBox('mainContent_txtConstrucionArea', 'Construction Area')) {

                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtConstrucionArea')) {
                        return false;
                    };

                    if (!BlankTextBox('mainContent_ txtConsPeriod', 'Construction Period')) {

                        return false;
                    };

                    if (!BlankTextBox('mainContent_txtDescription', 'Description')) {
                        return false;
                    };

                    if (!IsSpecialCharacter1stPalce('mainContent_txtDescription')) {
                        return false;
                    };

                    if (!confirm('Are you sure you want to Save?')) {
                        return false;
                    };
                    return true;





                });
            }
        </script>
</asp:Content>
