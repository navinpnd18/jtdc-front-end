<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="OpenedTenderDetails, App_Web_openedtenderdetails.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   <script type="text/javascript">
       MasterTitle = "Open Tender";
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
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control">
                        <asp:ListItem>--All--</asp:ListItem>
                        <asp:ListItem>Single Cover- Open Tender</asp:ListItem>
                        <asp:ListItem>Two Cover- Open Tender</asp:ListItem>
                        <asp:ListItem>Three Cover- Open Tender</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>

    <div class="addTable" id="Div3">
       <h4>Tender Details</h4>
        <table class="table table-bordered">
            <tr>
              <td width="150">Department Name</td>
              <td width="10" align="center" >:</td>
              <td > 
                <asp:Label ID="Label1" runat="server" Text="IT Depat."></asp:Label></td>
                
              <td width="150" >Division</td>
            <td width="10" align="center">:</td>
            <td width="300">
                <asp:Label ID="Label2" runat="server" Text="Div-1"></asp:Label>
            </td>
            </tr>
            <tr>
              <td>Tender</td>
              <td align="center">:</td>
              <td><asp:Label ID="Label3" runat="server" Text="Tender 1"></asp:Label></td>
              <td>Work No</td>
              <td align="center">:</td>
              <td><asp:Label ID="Label4" runat="server" Text="4"></asp:Label></td>
            </tr>
           <tr>
              <td width="150">Estimated Cost</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="Label5" runat="server" Text="500000"></asp:Label></td>
              <td width="150">COT</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="Label6" runat="server" Text="50000"></asp:Label></td>
            </tr>
             <tr>
              <td width="150">Quantity</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="Label7" runat="server" Text="40"></asp:Label></td>
              <td width="150">EMD</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="Label8" runat="server" Text="60"></asp:Label></td>
            </tr>
             <tr>
              <td width="150">General Open Date and Time</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="Label9" runat="server" Text="05/06/2016,10.00am"></asp:Label></td>
              <td width="150">Technical Open Date</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="Label10" runat="server" Text="05/06/2016,10.00am"></asp:Label></td>
            </tr>
             <tr>
              <td width="150">Cost Open Date</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="Label11" runat="server" Text="05/06/2016,10.00am"></asp:Label></td>
              <td width="150">Tender Description</td>
              <td width="20" align="center">:</td>
              <td><asp:Label ID="Label12" runat="server" Text="Okkk"></asp:Label></td>
            </tr>
            </table>
          
        </div>




    <div class="text-right">
        <a href="#">All</a> Results 1 - 2 Of 2</div>
        
    
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th >
                        SL #</th>
                    <th>
                        Vender Name</th>
                    <th >
                        Status</th>
                    <th >
                        Remarks</th>
                        <th >
                        Action</th>
                   
                </tr>
            </thead>
            <tr>
                <td>


                    1</td>
                <td>
                    Test</td>
                <td>
                   Technicalopen
                </td>
          <td>
                    In the race</td>
                <td class="noPrint">
                    
                   <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary"/>Show Doc</a>
                    <a href="#" data-toggle="modal" data-target="#Div1" class="btn btn-xs bigger btn-primary"/>EMD View</a>
                    <a href="#" data-toggle="modal" data-target="#divBOQ" class="btn btn-xs bigger btn-primary"/>BOQ View</a>
                     <a href="#" data-toggle="modal" data-target="#Div4" class="btn btn-xs bigger btn-primary"/>Disqualify</a>
                    
                </td>
                
            </tr>
            <tr>
                <td>


                    2</td>
                <td>
                    Test2</td>
                <td>
                   Technicalopen
                </td>
          <td>
                    In the race</td>
               
               
                <td class="noPrint">
                <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary"/>Show Doc</a>
                    <a href="#" data-toggle="modal" data-target="#Div1" class="btn btn-xs bigger btn-primary"/>EMD View</a>
                    <a href="#" data-toggle="modal" data-target="#divBOQ" class="btn btn-xs bigger btn-primary"/>BOQ View</a>
                     <a href="#" data-toggle="modal" data-target="#Div4" class="btn btn-xs bigger btn-primary"/>Disqualify</a>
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
        <h4 class="modal-title" id="myModalLabel">Tender Documents</h4>
      </div>
      <div class="modal-body">
      
        <div class="addTable" id="printdiv">
       <h5>Tender Notification</h5>
        <table class="table table-bordered" width="300">
            <tr>
              <td>
                <asp:LinkButton ID="LinkButton1" runat="server">xyz.pdf</asp:LinkButton></td>
               <td>
                <asp:LinkButton ID="LinkButton2" runat="server">xbdz.pdf</asp:LinkButton></td>
            </tr>
            </table>
          <h5>Private Tender Document</h5>
        <table class="table table-bordered" width="300">
            <tr>
              <td>
                <asp:LinkButton ID="LinkButton3" runat="server">xyz.jpg</asp:LinkButton></td>
               <td>
                <asp:LinkButton ID="LinkButton4" runat="server">xbdz.pdf</asp:LinkButton></td>
            </tr>
            </table>
        </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>

<div class="modal fade" id="Div1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H1">EMD View</h4>
      </div>
      <div class="modal-body">
      
        <div id="Div2">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                 <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>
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
                       
                   
                </tr>
            </thead>
            <tr>
             <th class="noPrint"><input id="ctl00" type="checkbox"></th>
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
              
                
            </tr>
            <tr>
             <th class="noPrint"><input id="Checkbox2" type="checkbox"></th>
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
                
            </tr>
            
        </table>
        <div><table width="500">
            <tr>
              <td width="150">Remarks</td>
              <td width="10" align="center" >:</td>
              <td > <asp:TextBox ID="TextBox9" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox></td>  
              
            </tr>
            
            </table></div>
            &nbsp;&nbsp;
        <div> <asp:Button ID="Button1" runat="server" Text="Auth EMD" class="btn btn-xs bigger btn-primary"/>
        <asp:Button ID="Button2" runat="server" Text="Reject EMD" class="btn btn-xs bigger btn-primary"/>
        <asp:Button ID="Button3" runat="server" Text="Reconcile Detail" class="btn btn-xs bigger btn-primary"/>
        <asp:Button ID="Button4" runat="server" Text="BID Detail" class="btn btn-xs bigger btn-primary"/>
        <asp:Button ID="Button5" runat="server" Text="Reset" class="btn btn-xs bigger btn-primary"/></div>
    </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>

<div class="modal fade" id="divBOQ" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H3">BOQ View</h4>
      </div>
      <div class="modal-body">
      
        <div id="Div7">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                 <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox3" type="checkbox" name="CheckBox1"></span></th>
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
                       
                   
                </tr>
            </thead>
            <tr>
             <th class="noPrint"><input id="Checkbox4" type="checkbox"></th>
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
              
                
            </tr>
            <tr>
             <th class="noPrint"><input id="Checkbox5" type="checkbox"></th>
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
                
            </tr>
            
        </table>
        <div><table width="500">
            <tr>
              <td width="150">Remarks</td>
              <td width="10" align="center" >:</td>
              <td > <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox></td>  
              
            </tr>
            
            </table></div>
            &nbsp;&nbsp;
        <div> <asp:Button ID="Button7" runat="server" Text="Auth BOQ" class="btn btn-xs bigger btn-primary"/>
        <asp:Button ID="Button8" runat="server" Text="Reject BOQ" class="btn btn-xs bigger btn-primary"/>
        <asp:Button ID="Button9" runat="server" Text="Reconcile Detail" class="btn btn-xs bigger btn-primary"/>
        <asp:Button ID="Button11" runat="server" Text="BID Detail" class="btn btn-xs bigger btn-primary"/>
        <asp:Button ID="Button12" runat="server" Text="Reset" class="btn btn-xs bigger btn-primary"/></div>
    </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>


<div class="modal fade" id="Div4" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H2">Disqualify</h4>
      </div>
      <div class="modal-body">
      
        <div id="Div5">
        
       <table width="500">
            <tr>
              <td width="150">Reason</td>
              <td width="10" align="center" >:</td>
              <td > <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox></td>  
              
            </tr>
            
            </table>
            &nbsp;&nbsp;
        <div> <asp:Button ID="Button6" runat="server" Text="OK" class="btn btn-xs bigger btn-primary"/>
        
        <asp:Button ID="Button10" runat="server" Text="Reset" class="btn btn-xs bigger btn-primary"/></div>
    </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
</asp:Content>
