<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="DocumentLibrary, App_Web_documentlibrary.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

 <script type="text/javascript">
     indicate = true;
     MasterTitle = "Document Library" 
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server"> 

            <div class="table-responsive">
              <div class="addTable"> 
              <table class="table table-striped table-bordered table-hover">
                <thead>
                  <tr>  
                  <th></th>                                 
                    <th>Upload File</th>
                    <th>Sequence No.</th>
                    <th>Attachment Name</th>
                     <th>File Group</th>
                    <th>Description</th>
                    <th width="80" class="noPrint"></th>
                  </tr>
                </thead>
                <tbody>
                  <tr> 
                  <td></td>                   
                    <td>
                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" /></td>
                    <td>
                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                     <td>
                       <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox>
                     </td>
                    <td>  <asp:DropDownList ID="ddlFileGroup" runat="server" CssClass="form-control">
                         <asp:ListItem Value="0">-Select-</asp:ListItem>
                         <asp:ListItem Value="1">Group 1</asp:ListItem>
                         <asp:ListItem Value="2">Group 2</asp:ListItem>
                         </asp:DropDownList></td>
                    <td>  <asp:TextBox class="form-control" ID="TextBox3" runat="server" TextMode="MultiLine" Height="30px"
                                                TabIndex="12"></asp:TextBox>
                                                <span class="requireed">*</span>
                                              <div class="chrtr_lmt">
                                        <small>Maximum Characters
                                            <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div> </td>
                                             <td class="noPrint"><a class="btn btn-xs bigger btn-primary" title="Add More"> <i class="fa fa-plus"></i> </a> </td>
                  
                  </tr>
                </tbody>               
                 <tr>
                <td>
                    1</td>
                <td>
                    Pan card</td>
                    <td>1</td>
                <td>
                   <asp:LinkButton 
                        ID="LinkButton1" runat="server">PAN.jpg</asp:LinkButton>
                </td>
                 <td>
                    Group 1</td>
                <td>Ok</td>
                <td class="noPrint"> 
                    <asp:Button ID="Button1" runat="server" Text="Detach" class="btn btn-xs bigger btn-primary"/>
                    
                </td>
                
            </tr>
            <tr>
                <td>
                    2</td>
                <td>
                    Voter Id</td>
                     <td>2</td>
                <td>
                   <asp:LinkButton 
                        ID="LinkButton2" runat="server">VoterId.jpg</asp:LinkButton>
                </td>
                  <td>
                    Group 2</td>
                <td>Ok</td>
                <td class="noPrint"> 
                    <asp:Button ID="Button2" runat="server" Text="Detach" class="btn btn-xs bigger btn-primary"/>
                    
                </td>
                
            </tr>
              </table>               
                       
                    <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                           TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
			
                
              </div>
            </div>
    
</asp:Content>
