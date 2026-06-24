<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ViewDocumentLibrary, App_Web_viewdocumentlibrary.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

 <script type="text/javascript">
     printMe = true;
     MasterTitle = "Document Library" 
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server"> 
			<div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
               <thead>
                  <tr> 
                  <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th> 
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
              <th class="noPrint"><input id="ctl00" type="checkbox"></th>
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
             <th class="noPrint"><input id="Checkbox2" type="checkbox"></th>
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
            </tbody>
              </table>
            </div>
            	<input type="submit" name="ctl02" value="Delete" class="btn btn-danger btn-sm">
            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>
 
        
</asp:Content>
