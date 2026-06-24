<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="entryRevenueHead" CodeFile="entryRevenueHead.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = " Manage Revenue";
     indicate = true;

     function pageLoad() {
         $("#mainContent_txtDescription").bind('input description', function () {
             chkMaxLength(this, 400, 'Span2');
         });
         chkMaxLength(document.getElementById('mainContent_txtDescription'), 400, 'Span2');
     }
     function validate() {
         if (!BlankTextBox('mainContent_txtRevenueHead', 'Revenue Head')) {
             return false;
         };
         if (!IsSpecialCharacter1stPalce('mainContent_txtRevenueHead')) {
             return false;
         };
         if (!ValidateDropdown('mainContent_ddRevHeadType', 'Revenue Head Type')) {
             return false;
         };
         
         if (!BlankTextBox('mainContent_txtDescription', 'Description')) {
             return false;
         };
         if (!IsSpecialCharacter1stPalce('mainContent_txtDescription')) {
             return false;
         };
         
         if (document.getElementById('mainContent_hdnId').value == "0") {
             if (!confirm('Are you sure you want to Submit?')) {
                 return false;
             }
             else {
                 return true;
             }
         }
         else if (document.getElementById('mainContent_hdnId').value != "0") 
         {
             if (!confirm('Are you sure you want to Update?')) {
                 return false;
             }
             else {
                 return true;
             }
         }
         

     
    

     }
        
        </script>
    <style type="text/css">
        .form-control
        {}
        .style1
        {
            height: 26px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <br />

  <%--  <div class="top_tab_container">
        <br />
        <br />
        <a href="#" class="btn btn-info active">Add</a>
        <a href="../TaxesRevenue/updateRevenueHead.aspx"
                    class="btn btn-info">View</a>
       
    </div>

   <div id="loadComponents"></div>
            <div class="hr hrLine"> </div>--%>

          <div class="addTable table-responsive"><br />
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="15%">Revenue Head</td>
                    <td width="1%">:</td>
                    <td width="10%">
                <asp:TextBox ID="txtRevenueHead" CssClass="form-control" runat="server" 
                            Width="300px" TabIndex="1" MaxLength="100"></asp:TextBox>
                              <cc1:FilteredTextBoxExtender ID="txtItemCategoryNameE" runat="server" TargetControlID="txtRevenueHead" FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="(). "></cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span> 
                      </td>
                       <td width="45%"></td>
                  </tr>
               
                  <tr>
                    <td width="15%" class="style1">Revenue Head Type</td>
                    <td width="1%" class="style1">:</td>
                    <td width="10%" class="style1">
                        <asp:DropDownList ID="ddRevHeadType" runat="server" CssClass="form-control" 
                            Width="300px" TabIndex="2">
                        <asp:ListItem Value="0">-- select --</asp:ListItem>
                        <asp:ListItem Value="1">Tangible</asp:ListItem>
                        <asp:ListItem Value="2">Intangible</asp:ListItem>
                        </asp:DropDownList>
                         <span class="requireed">*</span> 
                      </td>
                       <td width="45%" class="style1"></td>
                  </tr>
                   <tr>
                    
                     <td rowspan="2">
                        Description</td>
                     <td rowspan="2">
                         :</td>
                     <td rowspan="2" width="250px">
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" 
                            MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                            TextMode="MultiLine" Width="300px" TabIndex="3"></asp:TextBox>
                             <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtDescription" FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="-,\/() "></cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span> 
                         
                         <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                        <asp:HiddenField ID="hdnRemainChar" runat="server" />
                        

                         </td>
                         <td width="1%"></td>
                  </tr>
                      </table> 
                       
                      <table>
            <tr>
            <td></td>
            <td width="10" align="center">
                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                </td>
            <td>
                <asp:Button ID="btnSubmit" cssClass="btn btn-success btn-sm" runat="server" 
                    Text="Submit" onclick="btnSubmit_Click" OnClientClick="return validate();" 
                    TabIndex="4"/>
                      <asp:Button ID="btnReset" cssClass="btn btn-danger btn-sm" runat="server" 
                    Text="Reset" onclick="btnReset_Click" TabIndex="5" />
            </td>
            </tr>
        </table>    
        </div>
                  <br />
    <br />
    <br />
    <br />

</asp:Content>
