<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TagUser" CodeFile="TagUser.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Tag User";
    indicate = true;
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
                                        Entity Type
                                    </td>
                                    <td>:</td>
                                    <td width="20%">
                                        <asp:DropDownList runat="server" ID="ddlEntityType" CssClass="form-control" 
                                             AutoPostBack="true" 
                                            Width="200px" 
                                            onselectedindexchanged="ddlEntityType_SelectedIndexChanged"  >                                           
                                           
                                        </asp:DropDownList> 
                                    </td>
                                    <td width="2%" >
                                        <span class="requireed">*</span></td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        Entity
                                    </td>
                                    <td>
                                        :</td>
                                    <td >
                                        <asp:DropDownList runat="server" ID="ddlEntity" CssClass="form-control"
                                            AutoPostBack="true" 
                                            onselectedindexchanged="ddlEntity_SelectedIndexChanged" Width="200px" 
                                             >                                           
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        </asp:DropDownList> 
                                    </td>
                                    <td><span class="requireed">*</span></td>
									</tr>
                            </table>
                        </div>                    
            <div class="addTable" id="addTable">
                <table border="0" cellpadding="0" cellspacing="0">
                                <tr>
                                   <td>
                                         <table border="0" cellpadding="0" cellspacing="0">
                                         <tr>
                                         <td>
                                             &nbsp;<asp:ListBox ID="lstUser" runat="server" Height="150px" 
                                                 SelectionMode="Multiple" Width="220px"></asp:ListBox>
                                         </td>
                                             <td>
                                                 Select User</td>
                                         <td valign="middle">
                                             <span class="requireed">*</span></td>
                                             <td valign="middle">
                                                 
                                                 <asp:Button ID="btnAdd" runat="server" CssClass="butn" 
                                                     onclick="btnAdd_Click" Text="Add »" Width="75px" />
                                               
                                                 <asp:Button ID="btnRemove" runat="server" CssClass="butn" 
                                                     onclick="btnRemove_Click" Text="« Remove " Width="75px" />
                                              
                                                 <br />
                                               
                                             </td>
                                             <td valign="middle">
                                                 Tag User</td>
                                             <td valign="middle">
                                                 <asp:ListBox ID="lslTaggingUser" runat="server" SelectionMode="Multiple" 
                                                     Width="220px"></asp:ListBox>
                                             </td>
                                         </tr>
                                         </table>
                                   </td>
							    </tr>									
                            </table>
            </div>
          
                      <asp:Button runat="server" Text="Submit" ID="btnSubmit" CssClass="btn btn-success" 
                                onclick="btnSubmit_Click" />                              
                      <asp:Button runat="server" Text="Reset" ID="btnReset" CssClass="btn btn-danger" 
                                onclick="btnReset_Click"  />
                         </ContentTemplate>
            <%--<Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit_Click" />
        </Triggers>--%>
                        </asp:UpdatePanel>     
                    </div>  
                              <script language="javascript" type="text/javascript">

                                  $(document).ready(function () {
                                      $("select[id='mainContent_lstUser']").removeAttr('multiple');
                                      $("select[name='ctl00$mainContent$lslTaggingUser']").removeAttr('multiple');
                                      if ($('#mainContent_lslTaggingUser').children('option').length > 1) {
                                          alert("Only one user can be added !");
                                          $('#mainContent_lslTaggingUser').focus();
                                          return false;
                                      }
                                  });
//                                  Sys.Application.add_load(function () {
//                                          $("select[id='mainContent_lstUser']").removeAttr('multiple');
//                                          $("select[name='ctl00$mainContent$lslTaggingUser']").removeAttr('multiple');
//                                          if ($('#mainContent_lslTaggingUser').children('option').length > 1) {
//                                              alert("Only one user can be added !");
//                                              $('#mainContent_lslTaggingUser').focus();
//                                              return false;
//                                          }
//                                     
//                                  });

                                        Sys.Application.add_load(function () {
                                        $('#mainContent_btnSubmit').click(function(){

                                      if (!ValidateDropdown('mainContent_ddlEntityType', 'Entity Type')) {
                                          return false;
                                      };
                                      if (!ValidateDropdown('mainContent_ddlEntity', 'Entity')) {
                                          return false;
                                      };

                                      if ($('#mainContent_lslTaggingUser').children('option').length == 0) {
                                          alert("Add user to tag user");
                                          $('#mainContent_btnAdd').focus();
                                          return false;
                                      };
                                      
                                      if ($('#mainContent_lslTaggingUser').children('option').length >= 2) {
                                          alert("Only one user can be added !");
                                          $('#mainContent_lslTaggingUser').focus();
                                          return false;
                                      };

                                      if (!confirm('Are you sure you want to Save?')) {
                                          return false;
                                      }
                                      else {
                                          return true;
                                      }

                                  });
                              });
    </script>
</asp:Content>
