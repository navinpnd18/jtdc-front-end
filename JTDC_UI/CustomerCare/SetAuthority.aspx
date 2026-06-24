<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="SetAuthority" CodeFile="SetAuthority.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   <script type="text/javascript">
       MasterTitle = "Set Authority";
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 
<div class="contArea">
                       
                   
                      
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                        <div class="searchTable">
                            <table border="0" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td>
                                        Global Link
                                    </td>
                                    <td>:</td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlGlink" CssClass="form-control" 
                                            onselectedindexchanged="ddlGlink_SelectedIndexChanged" AutoPostBack="true" 
                                            Width="150px"  >                                           
                                           
                                        </asp:DropDownList> 
                                    </td>
                                    <td>
                                        <span class="requireed">*</span></td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        Primary Link
                                    </td>
                                    <td>
                                        :</td>
                                    <td >
                                        <asp:DropDownList runat="server" ID="ddlPLink" CssClass="form-control"
                                            onselectedindexchanged="ddlPLink_SelectedIndexChanged" AutoPostBack="true" 
                                            Width="150px" >                                           
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        </asp:DropDownList> 
                                    </td>
                                    <td><span class="requireed">*</span></td>
									</tr>
                                    <tr>
                                    <td>
                                        Component
                                    </td>
                                    <td>:</td>
                                    <td >
                                        <asp:DropDownList runat="server" ID="ddlComponent" CssClass="form-control"
                                            onselectedindexchanged="ddlComponent_SelectedIndexChanged" 
                                            AutoPostBack="true" Width="150px">                                           
                                          <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        </asp:DropDownList>
                                        </td>
                                    <td >
                                        <span class="requireed">*</span></td>
                                        <td>
                                            &nbsp;</td>
                                        <td>
                                            No of Approval</td>
                                        <td>
                                            :</td>
                                    <td>
                                       <asp:DropDownList runat="server" ID="ddlNoOfApproval" CssClass="form-control" 
                                            Width="150px" >
                                         <asp:ListItem Value="0">--Select--</asp:ListItem>
                                         <asp:ListItem Value="1">1</asp:ListItem>
                                         <asp:ListItem Value="2">2</asp:ListItem>
                                         <asp:ListItem Value="3">3</asp:ListItem>
                                         <asp:ListItem Value="4">4</asp:ListItem>
                                         <asp:ListItem Value="5">5</asp:ListItem>
                                         <asp:ListItem Value="6">6</asp:ListItem>                                              
                                        </asp:DropDownList>                                  
                                    </td>
                                    <td><span class="requireed">*</span>
                                    </td></tr>
                            </table>
                        </div>                    
            <div class="addTable" id="addTable">
                <table border="0" cellpadding="0" cellspacing="0">
                                <tr>
                                   <td>
                                         <table border="0" cellpadding="0" cellspacing="0">
                                         <tr>
                                         <td rowspan="6" width="200px">
                                             &nbsp;<asp:ListBox ID="lstDesignation" runat="server" Height="200px" 
                                                 SelectionMode="Multiple"></asp:ListBox>
                                         </td>
                                         <td valign="middle">
                                             <span class="requireed">*</span></td>
                                             <td valign="middle">
                                                 
                                                 <asp:Button ID="btn1stAdd" runat="server" CssClass="butn" 
                                                     onclick="btn1stAdd_Click" Text="Add »" Width="75px" />
                                               
                                                 <asp:Button ID="btn1stRemove" runat="server" CssClass="butn" 
                                                     onclick="btn1stRemove_Click" Text="« Remove " Width="75px" />
                                              
                                                 <br />
                                               
                                             </td>
                                             <td valign="middle">
                                                 1st Action Taking Authority</td>
                                             <td valign="middle">
                                                 <asp:ListBox ID="lstLevel1" runat="server" SelectionMode="Multiple" 
                                                     Width="220px"></asp:ListBox>
                                             </td>
                                         </tr>
                                             <tr id="tr2">
                                                 <td valign="middle" class="style1">
                                                     <span class="requireed">*</span></td>
                                                 <td valign="middle">
                                                     <asp:Button ID="btn2ndAdd" runat="server" 
                                                         CssClass="butn" onclick="btn2ndAdd_Click" Text="Add »" Width="75px" />
                                                     <asp:Button ID="btn2ndRemove" runat="server" CssClass="butn" 
                                                         onclick="btn2ndRemove_Click" Text=" « Remove " Width="75px" />
                                                     <br />
                                                 </td>
                                                 <td valign="middle">
                                                     2nd Action Taking Authority
                                                 </td>
                                                 <td valign="top">
                                                     <asp:ListBox ID="lstLevel2" runat="server" SelectionMode="Multiple" 
                                                         Width="215px"></asp:ListBox>
                                                 </td>
                                             </tr>
                                             <tr  id="tr3">
                                                 <td valign="middle" class="style1">
                                                    <span class="requireed">*</span></td>
                                                 <td>
                                                     <asp:Button ID="btn3rdAdd" runat="server" 
                                                         CssClass="butn" onclick="btn3rdAdd_Click" Text="Add »" Width="75px" />
                                                     <asp:Button ID="btn3rdRemove" runat="server" CssClass="butn" 
                                                         onclick="btn3rdRemove_Click" Text="« Remove" Width="75px" />
                                                     <br />
                                                 </td>
                                                 <td>
                                                     3rd Action Taking Authority </td>
                                                 <td>
                                                     <asp:ListBox ID="lstLevel3" runat="server" SelectionMode="Multiple" 
                                                         Width="215px"></asp:ListBox>
                                                 </td>
                                             </tr>
                                             <tr id="tr4">
                                                 <td valign="middle" class="style1">
                                                    <span class="requireed">*</span></td>
                                                 <td>
                                                     <asp:Button ID="btn4thAdd" runat="server" 
                                                         CssClass="butn" onclick="btn4thAdd_Click" Text="Add  »" Width="75px" />
                                                     <asp:Button ID="btn4thRemove" runat="server" CssClass="butn" 
                                                         onclick="btn4thRemove_Click" Text="« Remove" Width="75px" />
                                                     <br />
                                                 </td>
                                                 <td>
                                                     4th Action Taking Authority</td>
                                                 <td>
                                                     <asp:ListBox ID="lstLevel4" runat="server" SelectionMode="Multiple" 
                                                         Width="215px"></asp:ListBox>
                                                 </td>
                                             </tr>
                                             <tr id="tr5">
                                                 <td valign="middle" class="style1">
                                                    <span class="requireed">*</span></td>
                                                 <td>
                                                     <asp:Button ID="btn5thAdd" runat="server" 
                                                         CssClass="butn" onclick="btn5thAdd_Click" Text="Add »" Width="75px" />
                                                     <asp:Button ID="btn5thRemove" runat="server" CssClass="butn" 
                                                         onclick="btn5thRemove_Click" Text="« Remove" Width="75px" />
                                                     <br />
                                                 </td>
                                                 <td>
                                                     5th Action Taking Authority </td>
                                                 <td>
                                                     <asp:ListBox ID="lstLevel5" runat="server" SelectionMode="Multiple" 
                                                         Width="215px"></asp:ListBox>
                                                 </td>
                                             </tr>
                                             <tr  id="tr6">
                                                 <td valign="middle" class="style1">
                                                    <span class="requireed">*</span></td>
                                                 <td>
                                                     <asp:Button ID="btn6thAdd" runat="server" 
                                                         CssClass="butn" onclick="btn6thAdd_Click" Text="Add »" Width="75px" />
                                                     <asp:Button ID="btn6thRemove" runat="server" CssClass="butn" 
                                                         onclick="btn6thRemove_Click" Text="« Remove" Width="75px" />
                                                     <br />
                                                 </td>
                                                 <td>
                                                     6th Action Taking Authority </td>
                                                 <td>
                                                     <asp:ListBox ID="lstLevel6" runat="server" SelectionMode="Multiple" 
                                                         Width="215px"></asp:ListBox>
                                                 </td>
                                             </tr>
                                         </table>
                                   </td>
							    </tr>									
                            </table>
            </div>
            </ContentTemplate>
                        </asp:UpdatePanel>
                      <asp:Button runat="server" Text="Submit" ID="btnSubmit" CssClass="btn btn-success" 
                                onclick="btnSubmit_Click" />                              
                      <asp:Button runat="server" Text="Reset" ID="btnReset" CssClass="btn btn-danger" 
                                onclick="btnReset_Click"  />
                              
                    </div>
               <script language="javascript" type="text/javascript">




               Sys.Application.add_load(function () {     $(document).ready(function () {
                       Authority();


                   });
               });  


                   Sys.Application.add_load(function () {
                   $('#mainContent_btnSubmit').click(function (e) {
                      
                       Validate();


                   });

               });

                   function Validate() {

                       if (!ValidateDropdown('mainContent_ddlGlink', 'Global Link')) {
                           return false;
                       };

                       if (!ValidateDropdown('mainContent_ddlPLink', 'Primary Link')) {
                           return false;
                       };
                      
                       if (!ValidateDropdown('mainContent_ddlComponent', 'Component')) {
                           return false;
                       };
                       
                        if (!ValidateDropdown('mainContent_ddlNoOfApproval', 'No of Approval')) {
                           return false;
                       };

                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "1") {
                           if ($("#mainContent_lstLevel1").length == 0) {
                               alert("Add Designation to 1st Level");
                               $("#mainContent_btn1stAdd").focus();
                               return false;
                           }
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "2") {
                           if ($("#mainContent_lstLevel1").length == 0) {
                               alert("Add Designation to 1st Level");
                               $("#mainContent_btn1stAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel2").length == 0) {
                               alert("Add Designation to 2nd Level");
                               $("#mainContent_btn2ndAdd").focus();
                               return false;
                           }
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "3") {
                           if ($("#mainContent_lstLevel1").length == 0) {
                               alert("Add Designation to 1st Level");
                               $("#mainContent_btn1stAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel2").length == 0) {
                               alert("Add Designation to 2nd Level");
                               $("#mainContent_btn2ndAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel3").length == 0) {
                               alert("Add Designation to 3rd Level");
                               $("#mainContent_btn3rdAdd").focus();
                               return false;
                           }
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "4") {
                           if ($("#mainContent_lstLevel1").length == 0) {
                               alert("Add Designation to 1st Level");
                               $("#mainContent_btn1stAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel2").length == 0) {
                               alert("Add Designation to 2nd Level");
                               $("#btn2ndAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel3").length == 0) {
                               alert("Add Designation to 3rd Level");
                               $("#mainContent_btn3rdAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel4").length == 0) {
                               alert("Add Designation to 4th Level");
                               $("#mainContent_btn4thAdd").focus();
                               return false;
                           }
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "5") {
                           if ($("#mainContent_lstLevel1").length == 0) {
                               alert("Add Designation to 1st Level");
                               $("#mainContent_btn1stAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel2").length == 0) {
                               alert("Add Designation to 2nd Level");
                               $("#mainContent_btn2ndAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel3").length == 0) {
                               alert("Add Designation to 3rd Level");
                               $("#mainContent_btn3rdAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel4").length == 0) {
                               alert("Add Designation to 4th Level");
                               $("#mainContent_btn4thAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel5").length == 0) {
                               alert("Add Designation to 5th Level");
                               $("#mainContent_btn5thAdd").focus();
                               return false;
                           }
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "6") {
                           if ($("#mainContent_lstLevel1").length == 0) {
                               alert("Add Designation to 1st Level");
                               $("#mainContent_btn1stAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel2").length == 0) {
                               alert("Add Designation to 2nd Level");
                               $("#mainContent_btn2ndAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel3").length == 0) {
                               alert("Add Designation to 3rd Level");
                               $("#mainContent_btn3rdAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel4").length == 0) {
                               alert("Add Designation to 4th Level");
                               $("#mainContent_btn4thAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel5").length == 0) {
                               alert("Add Designation to 5th Level");
                               $("#mainContent_btn5thAdd").focus();
                               return false;
                           }
                           if ($("#mainContent_lstLevel6").length == 0) {
                               alert("Add Designation to 6th Level");
                               $("#mainContent_btn6thAdd").focus();
                               return false;
                           }
                       }

                       if (!confirm('Are you sure you want to Save?')) {
                           return false;
                       }
                       else {
                           return true;
                       }
                   }



              Sys.Application.add_load(function () {        $('#mainContent_ddlNoOfApproval').change(function () {
                     
                       Authority();
                   });

               });
                   function Authority() {
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "0") {
                           $("#tr2").hide();
                           $("#tr3").hide();
                           $("#tr4").hide();
                           $("#tr5").hide();
                           $("#tr6").hide();
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "1") {
                           $("#tr2").hide();
                           $("#tr3").hide();
                           $("#tr4").hide();
                           $("#tr5").hide();
                           $("#tr6").hide();
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "2") {
                           $("#tr2").show();
                           $("#tr3").hide();
                           $("#tr4").hide();
                           $("#tr5").hide();
                           $("#tr6").hide();
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "3") {
                           $("#tr2").show();
                           $("#tr3").show();
                           $("#tr4").hide();
                           $("#tr5").hide();
                           $("#tr6").hide();
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "4") {
                           $("#tr2").show();
                           $("#tr3").show();
                           $("#tr4").show();
                           $("#tr5").hide();
                           $("#tr6").hide();
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "5") {
                           $("#tr2").show();
                           $("#tr3").show();
                           $("#tr4").show();
                           $("#tr5").show();
                           $("#tr6").hide();
                       }
                       if ($('select#mainContent_ddlNoOfApproval option:selected').val() == "6") {
                           $("#tr2").show();
                           $("#tr3").show();
                           $("#tr4").show();
                           $("#tr5").show();
                           $("#tr6").show();
                       }
                   }
	
    </script>   
                     
</asp:Content>
