<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RequalifyVender, App_Web_requalifyvender.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   <script type="text/javascript">
       MasterTitle = "Reinstate Vendor";
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Select Template </td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>--All--</asp:ListItem>
                        <asp:ListItem>Single Bid- Open Tender</asp:ListItem>
                        <asp:ListItem>Two Bid- Open Tender</asp:ListItem>
                        <asp:ListItem>Three Bid- Open Tender</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 2 Of 2</div>
        <div class="text-left">
        <a>EMD<asp:RadioButton ID="RadioButton1" runat="server" /></a><a>Cost of BOQ<asp:RadioButton ID="RadioButton2" runat="server" /></a></div>
    
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
               
                    <th >
                        SL #</th>
                    <th>
                        Vender Name</th>
                    <th >
                        Payment Details</th>
                    <th >
                        Date</th>
                        <th >
                        Amount</th>
                        <th >
                        Remarks</th>
                        <th >
                        Documents</th>
                        <th >
                        Rejected Date</th>
                        <th >
                        Action</th>
                       
                   
                </tr>
            </thead>
            <tr>
            
                <td>
                    1</td>
                <td>
                    Vendor1</td>
                <td>
                   1111
                </td>
          <td>
                    05/Dec/2015</td>
                     <td>
                    60000</td>
                    <td>
                    OK</td>
                    <td>
                            </td>
                             <td>
                             5/Dec/2015
                            </td>
              
                <td class="noPrint">
                    
                    <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary"/>Requalify</a>
                    <asp:LinkButton ID="LinkButton2" runat="server">Show Doc</asp:LinkButton>
                   
                </td>
            </tr>
            <tr>
           
             <td>
                    2</td>
                 <td>
                    Vendor1</td>
                <td>
                   1111
                </td>
          <td>
                    09/Dec/2015</td>
                     <td>
                    60000</td>
                    <td>
                    OK</td>
                    <td>
                            </td>
                 <td>
                             5/Dec/2015
                            </td>
                <td class="noPrint">
                    
                    <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary"/>Requalify</a>
                    <asp:LinkButton ID="LinkButton1" runat="server">Show Doc</asp:LinkButton>
                   
                </td>
            </tr>
            
        </table>
    </div>
    &nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
    <br />
       <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="myModalLabel">Requalify Vender</h4>
      </div>
      <div class="modal-body"> 
       <table width="500">
            <tr>
              <td width="150">Remarks</td>
              <td width="10" align="center" >:</td>
              <td > <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox></td>  
            </tr>
            </table>
            &nbsp;&nbsp;
        <div> <asp:Button ID="Button6" runat="server" Text="Requalify" class="btn btn-xs bigger btn-primary"/>
        
        <asp:Button ID="Button10" runat="server" Text="Reset" class="btn btn-xs bigger btn-primary"/></div>
    
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
</asp:Content>
