<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="SchemeMonitoring_AddStatus" CodeFile="AddStatus.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Add Status Report";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div>
        <h5>
            Monthly Progress</h5>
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
                        TabIndex="100" MaxLength="100">
                        <asp:ListItem>-- Select --</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td width="15%" style="vertical-align: top">
                    Location
                </td>
                <td width="1%" style="vertical-align: top">
                    :
                </td>
                <td width="10%" style="vertical-align: top">
                    <asp:DropDownList ID="ddLocation" CssClass="form-control" runat="server" 
                        Width="300px" MaxLength="100" AutoPostBack="True" 
                        OnSelectedIndexChanged="ddLocation_SelectedIndexChanged">
                        <asp:ListItem>-- Select --</asp:ListItem>
                        <asp:ListItem>Ranchi</asp:ListItem>
                        <asp:ListItem>Gumla</asp:ListItem>
                        <asp:ListItem>Latehar</asp:ListItem>
                        <asp:ListItem>Garhwa</asp:ListItem>
                        <asp:ListItem>West Singhbhum</asp:ListItem>
                        <asp:ListItem>Saraikela Kharsawan</asp:ListItem>
                        <asp:ListItem>East SinghBhum</asp:ListItem>
                        <asp:ListItem>Dumka</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1" style="vertical-align: top">
                    Scheme Name
                </td>
                <td width="1%" class="style1" style="vertical-align: top">
                    :
                </td>
                <td width="10%" class="style1" style="vertical-align: top">
                    <asp:DropDownList ID="ddSchemeName" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="1" MaxLength="100" AutoPostBack="True" OnSelectedIndexChanged="ddSchemeName_SelectedIndexChanged">
                        <asp:ListItem>-- Select --</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1" style="vertical-align: top">
                    Year
                </td>
                <td width="1%" class="style1" style="vertical-align: top">
                    :
                </td>
                <td width="10%" class="style1" style="vertical-align: top">
                    <asp:DropDownList ID="ddYear" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="2" MaxLength="100">
                        <asp:ListItem>-- Select --</asp:ListItem>
                        <asp:ListItem>2010</asp:ListItem>
                        <asp:ListItem>2011</asp:ListItem>
                        <asp:ListItem>2012</asp:ListItem>
                        <asp:ListItem>2013</asp:ListItem>
                        <asp:ListItem>2014</asp:ListItem>
                        <asp:ListItem>2015</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td width="15%" style="vertical-align: top">
                    Month
                </td>
                <td width="1%" style="vertical-align: top">
                    :
                </td>
                <td width="10%" style="vertical-align: top">
                    <asp:DropDownList ID="ddMonth" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="3" MaxLength="100">
                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                        <asp:ListItem Value="1">Jan</asp:ListItem>
                        <asp:ListItem Value="2">Feb</asp:ListItem>
                        <asp:ListItem Value="3">Mar</asp:ListItem>
                        <asp:ListItem Value="4">Apr</asp:ListItem>
                        <asp:ListItem Value="5">May</asp:ListItem>
                        <asp:ListItem Value="6">Jun</asp:ListItem>
                        <asp:ListItem Value="7">Jul</asp:ListItem>
                        <asp:ListItem Value="8">Aug</asp:ListItem>
                        <asp:ListItem Value="9">Sep</asp:ListItem>
                        <asp:ListItem Value="10">Oct</asp:ListItem>
                        <asp:ListItem Value="11">Nov</asp:ListItem>
                        <asp:ListItem Value="12">Dec</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
            </tr>
        </table>
    </div>
    <div>
        <div id="divSchemeDetails" class="table-responsive" runat="server">
            <div>
                <h5>
                    Scheme Details</h5>
            </div>
            <asp:GridView ID="gvSchemeDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                DataKeyNames="SchmMastId" HeaderStyle-CssClass="GVHeader">
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <HeaderStyle Width="55px" />
                        <ItemStyle Width="55px" />
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Scheme Name" DataField="SchmName" />
                    <asp:BoundField HeaderText="Sanction Amount" DataField="SanctionAmount" />
                    <asp:BoundField HeaderText="Construction Area" DataField="ConsArea" />
                    <asp:BoundField HeaderText="Construction Period" DataField="ConsPeriod" />
                    <asp:BoundField HeaderText="Start Date" DataField="StartDate" />
                    <asp:BoundField HeaderText="End Date" DataField="EndDate" />
                    <asp:BoundField HeaderText="Contractor Name" DataField="Contractor Name" />
                    <asp:BoundField HeaderText="Phone No" DataField="Phone No" />
                    <asp:BoundField HeaderText="Mobile No" DataField="Mobile No" />
                    <asp:BoundField HeaderText="License No" DataField="License No" />
                    <asp:BoundField HeaderText="Address" DataField="Address" />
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
    </div>
    <div id="divMProgressDetrails" class="table-responsive" runat="server">
        <div>
            <h5>
                Monthly Progress Details</h5>
        </div>
        <asp:GridView ID="gvMProgDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="SchmMastId" HeaderStyle-CssClass="GVHeader" 
            onrowdatabound="gvMProgDetails_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:BoundField HeaderText="Month" DataField="Month" />
                <asp:BoundField HeaderText="Year" DataField="Year" />
                <asp:BoundField HeaderText="Financial Progress" DataField="FinancialProgress" />
                <asp:BoundField HeaderText="Physical Progress" DataField="PhyProg" />
                <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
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
    <div class="addTable table-responsive" runat="server" id="divTransctionDetails">
        <div>
            <h5>
                Transaction Details</h5>
        </div>
        <br />
        <table border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td width="15%">
                    Financial Progress
                </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                   
                      <asp:TextBox ID="txtFinancialProg" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="4" MaxLength="12" style="text-align:right"></asp:TextBox>
                           <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtFinancialProg"
                            FilterType="Custom,Numbers" ValidChars="."/>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td width="15%">
                    Confirm
                    Financial Progress
                </td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                   
                      <asp:TextBox ID="txtReEnterFP" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="5" MaxLength="12" style="text-align:right"></asp:TextBox>
                           <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtReEnterFP"
                            FilterType="Custom,Numbers" ValidChars="."/>
                    <span class="requireed">*</span>
                </td>
                
            </tr>
             <tr>
                <td width="15%">
                    Physical Progress
                </td>
                <td width="1%">
                    :
                </td>
              <td width="10%">
                   
                    <asp:TextBox ID="txtPhyProg" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="6" MaxLength="100"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FEtxtProjectName" runat="server" TargetControlID="txtPhyProg"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" 
                        ValidChars="().- ">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td width="15%">
                    DPR Details</td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                    <asp:FileUpload ID="fuDprDetails" runat="server"
                        Width="300px" TabIndex="7" />
                        <asp:HiddenField ID="hdnDrpDetail" runat="server" />
                   
                </td>
            </tr>
             <tr>
                <td width="15%">
                    MB Detail</td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                   
                      <asp:FileUpload ID="fuMBDetail" runat="server"
                        Width="300px" TabIndex="8" />
                         <span class="requireed">*</span>
                         <asp:HiddenField ID="hdnMBDetail" runat="server" />
                </td>
                <td>
                </td>
                <td width="15%">
                    Bill Detail</td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                <asp:FileUpload ID="fuBillDetail" runat="server"
                        Width="300px" TabIndex="9" />
                         <span class="requireed">*</span>
                          <asp:HiddenField ID="hdnBillDetail" runat="server" />
                </td>
            </tr>
             <tr>
                <td width="15%">
                    Utilazation Certificate</td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                   
                     <asp:FileUpload ID="fuUC" runat="server"
                        Width="300px" TabIndex="10" />
                         <span class="requireed">*</span>
                         <asp:HiddenField ID="hdnUC" runat="server" />
                </td>
                <td>
                </td>
                <td width="15%">
                    Black List Contractor</td>
                <td width="1%">
                    :
                </td>
                <td width="10%">
                      <asp:FileUpload ID="fuBL" runat="server"
                        Width="300px" TabIndex="11" />
                        <asp:HiddenField ID="hdnBL" runat="server" />
                </td>
            </tr>
            <tr>
                <td width="15%" class="style1" style="vertical-align: top">
                    Remarks
                </td>
                <td width="1%" class="style1" style="vertical-align: top">
                    :
                </td>
                <td width="10%" class="style1" style="vertical-align: top">
                    <asp:TextBox ID="txtRemarks" CssClass="form-control" runat="server" Width="300px"
                        TabIndex="12" MaxLength="100"></asp:TextBox>
                         
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRemarks"
                        FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). ">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                    
                </td>
                <td>
                </td>
                <td width="15%" class="style1">
                    Upload Image
                </td>
                <td width="1%" class="style1">
                    :
                </td>
                <td width="10%" class="style1">
                    <asp:FileUpload ID="fileUploadImg" runat="server" onChange="return previewFile();"
                        Width="300px" TabIndex="13" />
                    <asp:HiddenField ID="hdnImage" runat="server" />
                    <div id="dvPreview" runat="server">
                        <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" />
                    </div>
                    <span class="requireed">*</span>
                    <asp:Label ID="Label1" runat="server" Text="( Upload Only jpg,jpeg,gif,png files & file size must 5 MB )"
                        ForeColor="Red"></asp:Label>
                    <span class="requireed">*</span>
                </td>
            </tr>
        </table>
        <table>
            <tr>
                <td>
                    <asp:HiddenField ID="hdnUploadImg" runat="server" Value="" />
                </td>
                <td width="10" align="center">
                    <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                </td>
                <td>
                <asp:UpdatePanel runat="server" ID="udpButton">
                <ContentTemplate>
                 <div class="col-sm-12 text-center" style="padding-top: 10px;">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        TabIndex="14" OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                        TabIndex="15" onclick="btnReset_Click" />
                     </div>
                    </ContentTemplate>
                    <Triggers>
                     <asp:PostBackTrigger ControlID="btnSubmit" />
                    </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </div>
    <script type="text/javascript">
        function checkForFileType(ctrl) {
        debugger
            var id = ctrl.id;
            var fileExtension = ['jpg', 'png', 'jpeg'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose jpg,png,jpeg file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }

        function previewFile() {
        debugger
            var Type = $("input:radio[name*=rbtnType]:checked").val();
            var preview = document.querySelector('#<%=imgUpload.ClientID %>');
            var file = document.querySelector('#<%=fileUploadImg.ClientID %>').files[0];
          
            var FuControl = document.querySelector('#<%=fileUploadImg.ClientID %>');
            var reader = new FileReader();

            if (checkForFileType(FuControl)) {
                reader.onloadend = function () {
                    preview.src = reader.result;
                }

                if (file) {
                    $("#dvPreview").show();
                    reader.readAsDataURL(file);
                } else {
                    $("#dvPreview").hide();
                    //preview.src = "";
                }
            }



        }
        function pageLoad() {


            $('#mainContent_txtReEnterFP').bind('cut copy paste', function (e) {
                e.preventDefault();

            });
            $("#mainContent_txtFinancialProg").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $("#mainContent_txtReEnterFP").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddState', 'State')) {
                    return false;


                };


                if (!ValidateDropdown('mainContent_ddLocation', 'Location')) {
                    return false;


                };

                if (!ValidateDropdown('mainContent_ddSchemeName', 'Scheme Name')) {
                    return false;


                };

                if (!ValidateDropdown('mainContent_ddYear', 'Year')) {
                    return false;


                };
                if (!ValidateDropdown('mainContent_ddMonth', 'Month')) {
                    return false;


                };

                if (!BlankTextBox('mainContent_txtFinancialProg', 'Financial Progress')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtFinancialProg', 'Confirm Financial Progress')) {
                    return false;
                };
                if ($('#<%=txtReEnterFP.ClientID%>').val() != $('#<%=txtFinancialProg.ClientID%>').val()) {
                    alert('Financial progress and Confirm Financial Progress not matched!');
                    return false;
                };

                if (!BlankTextBox('mainContent_txtPhyProg', 'Physical Progress')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPhyProg')) {
                    return false;
                };
                if (document.getElementById('mainContent_hdnId').value == "0") {
                    

                  

                    if ($('#mainContent_fuMBDetail').get(0).files.length === 0) {
                        alert("Please Upload Measurement Book");
                        $('#mainContent_fuMBDetail').focus();
                        return false;
                    }

                    if ($('#mainContent_fuBillDetail').get(0).files.length === 0) {
                        alert("Please Upload Bill Detail");
                        $('#mainContent_fuBillDetail').focus();
                        return false;
                    }

                    if ($('#mainContent_fuUC').get(0).files.length === 0) {
                        alert("Please Upload Utilization Certificate Details");
                        $('#mainContent_fuUC').focus();
                        return false;
                    }

                    if ($('#mainContent_fileUploadImg').get(0).files.length === 0) {
                        alert("Please Upload a File");
                        $('#mainContent_fileUploadImg').focus();
                        return false;
                    }
                    
                }
                if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                    return false;
                };


                //                if ($('#<%=hdnImage.ClientID %>').val() == '') {
                //                    alert('Please select Upload Image');

                //                    $('#<%=hdnImage.ClientID %>').focus();

                //                    return false;
                //                };
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                };

               
                return true;
            }
          );          
        }
    </script>
</asp:Content>
