<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="DeptuploadBidDocument, App_Web_deptuploadedbiddocument.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Bid/BOQ Document";
    $(function () {
        $('#<%=btnAddendum.ClientID%>').click(function () {
            $('#divEdit').show();
            $('#divDocument').hide();
            $('#divModify').hide();
            $('#<%=btnAddendum.ClientID%>').hide();
            $('#btnAddDocument').show();
            return false;
        });
        $('#<%=btnCorrigendum.ClientID%>').click(function () {
            $('#divModify').show();
            $('#divDocument').hide();
            $('#divEdit').hide();
            $('#<%=btnCorrigendum.ClientID%>').hide();
            $('#btnAddDocument').show();
            $('#<%=btnAddendum.ClientID%>').show();
            return false;
        });
        $('#<%=btnReset.ClientID%>').click(function () {
            $('#divDocument').show();
            $('#divEdit').hide();
            $('#divModify').hide();
            $('#<%=btnAddendum.ClientID%>').show();
            $('#<%=btnCorrigendum.ClientID%>').show();
            $('#btnAddDocument').hide();
            return false;
        });
    });
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 <div class="searchTable">
            <div class="form-horizontal">
					<div class="form-group">
                        <label class="col-sm-2">Tender No.</label>
                        <div class="col-sm-3">
                         <span class="colon">:</span>
                              <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" TabIndex="5" Enabled="false">
                                     <asp:ListItem Value="0">-Select-</asp:ListItem>
                             <asp:ListItem Value="1" Selected="True">JTDC0251111101</asp:ListItem>
                              <asp:ListItem Value="2">JTDC34534534</asp:ListItem>
                              <asp:ListItem Value="3">JTDC23423424</asp:ListItem>
                               <asp:ListItem Value="4">JTDC4564564</asp:ListItem>                                                                  
                                    </asp:DropDownList>
                      <span class="requireed"> *</span>
                        </div>
                          <label class="col-sm-2">Work No.</label>
                        <div class="col-sm-3">
                         <span class="colon">:</span>
                              <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" TabIndex="5" Enabled="false">
                                     <asp:ListItem Value="0">-Select-</asp:ListItem>
                             <asp:ListItem Value="1"  Selected="True">1</asp:ListItem>
                              <asp:ListItem Value="2">2</asp:ListItem>
                              <asp:ListItem Value="3">3</asp:ListItem>
                               <asp:ListItem Value="4">4</asp:ListItem>                                                                  
                                    </asp:DropDownList>
                      <span class="requireed"> *</span>
                        </div>
                        
                        <div class="col-sm-1">
                            <asp:Button ID="Button2" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                        </div>
                   </div>
           </div>
            </div>
<div class="addTable">
        <div class="form-horizontal">            
            <div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
              <div id="divDocument">
            <div id="viewTable">
                <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Tender No.</th>                     
                    <th>Work No</th>
                    <th>Estimated Cost</th>
                    <th>EMD</th>
                    <th>Cost of BOQ </th> 
                    <th>Document Type</th> 
                    <th>File Name</th>                 
                     <th>Download</th>                      
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>JTDC0251111101</td>
                    <td>1</td>
                    <td>23000</td>
                    <td>2300</td>
                    <td>3000</td> 
                    <td>BOQ Document</td>  
                    <td>BOQ Financial.xls</td>                                    
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Request">Download</a> 
                        </td>
                  </tr>
                   <tr>
                    <td>2</td>
                    <td>JTDC0251111101</td>
                    <td>1</td>
                    <td>17000</td>
                    <td>3000</td>
                    <td>3050</td>   
                     <td>BOQ Document</td>  
                    <td>BOQ Technical.xls</td>                                    
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request" data-toggle="modal">Download</a></td>
                  </tr>
                   <tr>
                    <td>3</td>
                    <td>JTDC0251111101</td>
                    <td>1</td>
                    <td>23000</td>
                    <td>1500</td>
                    <td>3500</td>   
                    <td>Bid Document</td>  
                    <td>Bid Document.pdf</td>                                      
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a> </td>
                  </tr>
                </tbody>
              </table>               
            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>

  </div>
    </div>
       <div id="divEdit" style="display:none;">
     <div id="div1">
            <div id="Div2">
                <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Tender No.</th>                     
                    <th>Work No</th>
                    <th>Estimated Cost</th>
                    <th>EMD</th>
                    <th>Cost of BOQ </th>
                      <th>Document Type</th> 
                    <th>File Name</th>                           
                     <th>Action</th>                      
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>JTDC0251111101</td>
                    <td>0251111101/1</td>
                    <td>23000</td>
                    <td>2300</td>
                    <td>3000</td>   
                      <td>BOQ Document</td>  
                    <td>BOQ Financial.xls</td>                                         
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>| 
                    <a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Edit" data-target="#myModal1">Replace</a>
                        </td>
                  </tr>
                   <tr>
                    <td>2</td>
                    <td>JTDC0251111102</td>
                    <td>0251111101/2</td>
                    <td>17000</td>
                    <td>3000</td>
                    <td>3050</td> 
                      <td>BOQ Document</td>  
                    <td>BOQ Technical.xls</td>                                         
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                     <a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Edit" data-target="#myModal1">Replace</a></td>
                  </tr>
                   <tr>
                    <td>3</td>
                    <td>JTDC0251111104</td>
                    <td>0251111101/4</td>
                    <td>23000</td>
                    <td>1500</td>
                    <td>3500</td>
                     <td>Bid Document</td>  
                    <td>Bid Document.pdf</td>                                           
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                     <a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Edit" data-target="#myModal1">Replace</a> </td>
                  </tr>
                </tbody>
              </table>               
            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>

  </div>
    </div>
     </div>
       <div id="divModify" style="display:none;">
     <div id="div5">
            <div id="Div5">
                <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Tender No.</th>                     
                    <th>Work No</th>
                    <th>Estimated Cost</th>
                    <th>EMD</th>
                    <th>Cost of BOQ </th>  
                      <th>Document Type</th> 
                    <th>File Name</th>                         
                     <th>Action</th>                      
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>JTDC0251111101</td>
                    <td>0251111101/1</td>
                    <td>23000</td>
                    <td>2300</td>
                    <td>3000</td>
                      <td>BOQ Document</td>  
                    <td>BOQ Financial.xls</td>                                            
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>| 
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit" >Modify</a>|
                    <a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Edit" data-target="#myModal1">Replace</a>                     
                        </td>
                  </tr>
                   <tr>
                    <td>2</td>
                    <td>JTDC0251111102</td>
                    <td>0251111101/2</td>
                    <td>17000</td>
                    <td>3000</td>
                    <td>3050</td> 
                      <td>BOQ Document</td>  
                    <td>BOQ Technical.xls</td>                                         
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">Modify</a>|
                     <a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Edit" data-target="#myModal1">Replace</a></td>
                  </tr>
                   <tr>
                    <td>3</td>
                    <td>JTDC0251111104</td>
                    <td>0251111101/4</td>
                    <td>23000</td>
                    <td>1500</td>
                    <td>3500</td> 
                     <td>Bid Document</td>  
                    <td>Bid Document.pdf</td>                                          
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit" >Modify</a>|
                     <a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Edit" data-target="#myModal1">Replace</a> </td>
                  </tr>
                </tbody>
              </table>               
            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>

  </div>
    </div>
     </div>

             <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">                     
                     <a id="btnApprove" class="btn btn-success btn-sm" data-toggle="modal" href="#" title="Approve" style="display:none;" data-target="#myModal3">Approve</a>
                        <a id="btnAddDocument" class="btn btn-success btn-sm" data-toggle="modal" href="#" title="Add document" style="display:none;" data-target="#myModal2">Add Document</a>
                        <asp:Button ID="btnAddendum" CssClass="btn btn-success btn-sm" runat="server" Text="New Addendum" TabIndex="16" />  
                         <asp:Button ID="btnCorrigendum" CssClass="btn btn-success btn-sm" runat="server" Text="New Corrigendum" TabIndex="17" />                       
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>

    </div>
    </div>

      <!-- Modal 1-->
<div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H1">Add Document</h4>
      </div>
      <div class="modal-body">
        <div class="addTable">
        <table>
            <tr>
            <td >Reference No.</td>
            <td width="10" align="center">:</td>
            <td width="300">
               <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"></asp:TextBox>
            </td>
            </tr>
            <tr>
            <td >Upload Document</td>
            <td width="10" align="center">:</td>
            <td width="300">
                <asp:FileUpload ID="FileUpload1" CssClass="form-control"  runat="server" />
            </td>
            </tr>
              <tr>
            <td >Remarks</td>
            <td width="10" align="center">:</td>
            <td width="300">
               <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
            </td>
            </tr>
            <tr>
            <td></td>
            <td width="10" align="center"></td>
            <td>
                <asp:Button ID="Button3" cssClass="btn btn-success btn-sm" runat="server" Text="Approve" />
                      <asp:Button ID="Button4" cssClass="btn btn-danger btn-sm" runat="server" Text="Discard" />
            </td>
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

    <!-- Modal 2-->
<div class="modal fade" id="myModal2" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H2">Add Document</h4>
      </div>
      <div class="modal-body">
        <div class="addTable">
        <table>
            <tr>
            <td >Attachment Category</td>
            <td width="10" align="center">:</td>
            <td width="300">
                   <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control" TabIndex="14">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="1">Tender Notification</asp:ListItem>
                                <asp:ListItem Value="1">Tender Document</asp:ListItem>
                                <asp:ListItem Value="1">Private Tender Document</asp:ListItem>
                            </asp:DropDownList>
            </td>
            </tr>
            <tr>
            <td >File</td>
            <td width="10" align="center">:</td>
            <td width="300">
                <asp:FileUpload ID="FileUpload2" CssClass="form-control"  runat="server" />
            </td>
            </tr>
              <tr>
            <td >Sequence No.</td>
            <td width="10" align="center">:</td>
            <td width="300">
                <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox>
            </td>
            </tr>
            <tr>
            <td >Attach Name</td>
            <td width="10" align="center">:</td>
            <td width="300">
                <asp:TextBox ID="TextBox5" CssClass="form-control" runat="server"></asp:TextBox>
            </td>
            </tr>
              <tr>
            <td >Description</td>
            <td width="10" align="center">:</td>
            <td width="300">
               <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
            </td>
            </tr>
            <tr>
            <td></td>
            <td width="10" align="center"></td>
            <td>
                <asp:Button ID="Button1" cssClass="btn btn-success btn-sm" runat="server" Text="Approve" />
                      <asp:Button ID="Button5" cssClass="btn btn-danger btn-sm" runat="server" Text="Discard" />
            </td>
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

    <!-- Modal 3-->
<div class="modal fade" id="myModal3" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H3">Approve</h4>
      </div>
      <div class="modal-body">
        <div class="addTable">
        <table>        
              <tr>
            <td >Remarks</td>
            <td width="10" align="center">:</td>
            <td width="300">
               <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
            </td>
            </tr>
            <tr>
            <td></td>
            <td width="10" align="center"></td>
            <td>
                <asp:Button ID="Button6" cssClass="btn btn-success btn-sm" runat="server" Text="Approve" />
                      <asp:Button ID="Button7" cssClass="btn btn-danger btn-sm" runat="server" Text="Discard" />
            </td>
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
</asp:Content>
