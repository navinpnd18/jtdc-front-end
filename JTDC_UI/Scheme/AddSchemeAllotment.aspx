<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="SchemeMonitoring_AddSchemeAllotment" CodeFile="AddSchemeAllotment.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Add Scheme Allotment";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="table-responsive">
        <div class="addTable">
            <table>
                <tr>
                    <td style="width: 150px">
                        Scheme Name
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddSchemeName" CssClass="form-control" runat="server" Width="400px"
                            AutoPostBack="True" OnSelectedIndexChanged="ddSchemeName_SelectedIndexChanged">
                            <asp:ListItem Value="0">-- Select --</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <span class="requireed">*</span>
                    </td>
                    <td style="width: 50px">
                    </td>
                    <td>
                        Total Amount
                    </td>
                    <td>
                        :
                    </td>
                    <td style="width: 150px">
                        <asp:Label runat="server" ID="lblTotalAmt" Text='<%#Eval("SanctionAmount") %>'/>
                    </td>
                    <td>
                        Rest Amount
                    </td>
                    <td>
                        :
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblRestAmt"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div class="table-responsive">
            <table class="table table-striped table-bordered table-hover">
               
                <tbody>
                    <tr>
                        <td >
                         Source of Fund
                         <span class="requireed">*</span>
                         </td>
                         
                      
                        <td style="text-align:center">
                          
                             
                                 <asp:RadioButton ID="rbtCentralGov" runat="server" Text="Central Goverment" 
                                     GroupName="gSOF" CssClass="rbt" 
                                     />
                        
                            
                        </td>
                        <td style="text-align:center">
                           <asp:RadioButton ID="rbtStateGov" runat="server" Text="State Goverment" 
                                GroupName="gSOF"  CssClass="rbt" Checked="True"/>
                        </td>
                        <td style="text-align:center">
                            <asp:RadioButton ID="rbtBoth" runat="server" Text="Both" GroupName="gSOF"  CssClass="rbt"/>
                        </td>
                       
                    </tr>
                     <tr ID="trSOF" runat="server" style="display:none">
                     
                        <td>
                      
                         </td>
                         
                      
                        <td>
                            <div class="input-group" style="width: 100%">
                             
                                 <asp:TextBox ID="txtCentralGov" CssClass="form-control" runat="server" Style="text-align: right"></asp:TextBox>
                            </div>
                            
                        </td>
                        <td>
                            <asp:TextBox ID="txtStateGov" CssClass="form-control" runat="server" Style="text-align: right"></asp:TextBox>
                        </td>
                        <td>
                           
                        </td>
                       
                    </tr>
                </tbody>
            </table>
        </div>

        <div class="table-responsive">
            <table class="table table-striped table-bordered table-hover">
                <thead>
                    <tr>
                        <th>
                            Allotment Order No.
                        </th>
                        <th>
                            Allotment Date
                        </th>
                        <th>
                            Allotment Amt
                        </th>
                        <th>
                            Allotment Officer
                        </th>
                        <th>
                            Remarks
                        </th>
                        <th width="80" class="noPrint">
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            <asp:TextBox ID="txtAllotmentOrderNo" CssClass="form-control" runat="server"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtAllotmentOrderNo"
                                FilterType="LowercaseLetters,UpperCaseLetters,Numbers" />
                        </td>
                        <td width="180px">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtAllotmentDate" style="cursor:pointer" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy" TabIndex="9"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </td>
                        <td>
                            <asp:TextBox ID="txtAmount" CssClass="form-control" runat="server" Style="text-align: right"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="txtOfficer" CssClass="form-control" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="txtRemarks" CssClass="form-control" runat="server"></asp:TextBox>
                        </td>
                        <td class="noPrint">
                            <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="ancAddMore"
                                runat="server" onclick="document.getElementById('mainContent_btnAddmore').click();">
                                <i class="fa fa-plus"></i></a>
                            <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                                Style="display: none;" OnClick="btnAddmore_Click" />
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <div class="table-responsive">
            <asp:GridView ID="gvSchmAllot" runat="server" class="table table-bordered table-condensed table-striped"
                AutoGenerateColumns="false" OnRowUpdating="gvSchmAllot_RowUpdating" OnRowDeleting="gvSchmAllot_RowDeleting"
                DataKeyNames="AllotmentId">
                <RowStyle CssClass="gridrow" />
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="AllotmentOrderNo" HeaderText="Allotment Order No" />
                    <asp:BoundField DataField="AllotmentDate" HeaderText="Allotment Date" />
                    <asp:BoundField DataField="AllotmentAmount" HeaderText="Allotment Amount" />
                    <asp:BoundField DataField="AllotmentOfficer" HeaderText="Allotment Officer" />
                    <asp:BoundField DataField="CentralGov" HeaderText="Central Goverment" />
                    <asp:BoundField DataField="StateGov" HeaderText="State Goverment" />
                    <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                    <asp:TemplateField HeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delete">
                        <ItemTemplate>
                            <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                            </asp:LinkButton>
                            <asp:HiddenField ID="hdnAllotmentId" runat="server" Value='<%#Eval("AllotmentId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
        <div class="form-group">
            <div class="col-sm-6 col-md-offset-3 col-sm-offset-4">
                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                    OnClick="btnSubmit_Click" />
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                    OnClick="btnReset_Click" />
                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
            </div>
        </div>
    </div>
    <script type="text/javascript">
       function pageLoad() {
           $('.date-picker').datepicker({
               autoclose: true,
               todayHighlight: true
           });
           $("#mainContent_txtAmount").blur(function () {
               makeDecimal(this);
               CheckDecimal(this);
               if (this.value == '') { this.value = '0.00'; }
           });
           $("#mainContent_txtCentralGov").blur(function () {
               makeDecimal(this);
               CheckDecimal(this);
               if (this.value == '') { this.value = '0.00'; }
               var fltCentralGov;
               var fltStateGov;
               if ($("#mainContent_txtCentralGov").val() == '') {
                   fltCentralGov = 0.00;
               }
               else {
                   fltCentralGov = parseFloat($("#mainContent_txtCentralGov").val());
               }
               if ($("#mainContent_txtStateGov").val() == '') {
                   fltStateGov = 0.00;
               }
               else {
                   fltStateGov = parseFloat($("#mainContent_txtStateGov").val());
               }


               $("#mainContent_txtAmount").val((fltCentralGov + fltStateGov).toString());
           });
           $("#mainContent_txtStateGov").blur(function () {
               makeDecimal(this);
               CheckDecimal(this);
               if (this.value == '') { this.value = '0.00'; }
               var fltCentralGov;
               var fltStateGov;
               if ($("#mainContent_txtCentralGov").val() == '') {
                   fltCentralGov = 0.00;
               }
               else {
                   fltCentralGov = parseFloat($("#mainContent_txtCentralGov").val());
               }
               if ($("#mainContent_txtStateGov").val() == '') {
                   fltStateGov = 0.00;
               }
               else {
                   fltStateGov = parseFloat($("#mainContent_txtStateGov").val());
               }


               $("#mainContent_txtAmount").val((fltCentralGov + fltStateGov).toFixed(2).toString());
           });
           $("#mainContent_btnAddmore").click(function (e) {
               if (!ValidateDropdown('mainContent_ddSchemeName', 'Scheme Name')) {
                   return false;


               };
               if (!BlankTextBox('mainContent_txtAllotmentOrderNo', 'Allotment Order No')) {
                   return false;
               };
               if (!IsSpecialCharacter1stPalce('mainContent_txtAllotmentOrderNo')) {
                   return false;
               };
               if (!BlankTextBox('mainContent_txtAllotmentDate', 'Allotment Date')) {
                   return false;
               };
               if (!BlankTextBox('mainContent_txtAmount', 'Allotment Amount')) {
                   return false;
               };
               if (!IsSpecialCharacter1stPalce('mainContent_txtAmount')) {
                   return false;
               };


               if (!BlankTextBox('mainContent_txtOfficer', 'Allotment Officer')) {
                   return false;
               };
               if (!IsSpecialCharacter1stPalce('mainContent_txtOfficer')) {
                   return false;
               };
               if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                   return false;
               };
               if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                   return false;
               };
           });

           $("#mainContent_btnSubmit").click(function (e) {

               if (!ValidateDropdown('mainContent_ddSchemeName', 'Scheme Name')) {
                   return false;


               };
               if (!confirm('Are you sure you want to Save?')) {
                   return false;
               };
               return true;


           });
          
           $('#<%=rbtCentralGov.ClientID %>').change(function () {


               $('#<%=txtAmount.ClientID%>').removeAttr("disabled", "disabled");
               if ($('#<%=btnAddmore.ClientID%>').val() == 'Add More') {
                   $('#<%=txtAmount.ClientID%>').val('');

                   $('#<%=txtCentralGov.ClientID%>').val('0.00');
                   $('#<%=txtStateGov.ClientID%>').val('0.00');
               }
               $('#<%=trSOF.ClientID%>').hide();


           });
           $('#<%=rbtStateGov.ClientID %>').change(function () {


               $('#<%=txtAmount.ClientID%>').removeAttr("disabled", "disabled");
               if ($('#<%=btnAddmore.ClientID%>').val() == 'Add More') {
                   $('#<%=txtAmount.ClientID%>').val('');

                   $('#<%=txtCentralGov.ClientID%>').val('0.00');
                   $('#<%=txtStateGov.ClientID%>').val('0.00');
               }
               $('#<%=trSOF.ClientID%>').hide();


           });
           $('#<%=rbtBoth.ClientID %>').change(function () {


               $('#<%=trSOF.ClientID%>').show();
               $('#<%=txtAmount.ClientID%>').attr("disabled", "disabled");

           });
       }
    </script>
</asp:Content>
