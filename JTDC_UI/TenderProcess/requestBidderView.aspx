<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="requestBidderView, App_Web_requestbidderview.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Request Tender";

   
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="addTable">
        <div class="form-horizontal">
            <div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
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
                     <th>Action</th>   
                     <th>Bid Document</th>                   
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
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Request">Request  </a> 
                        </td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Bid DOC  </a> </td>
                  </tr>
                   <tr>
                    <td>2</td>
                    <td>JTDC0251111102</td>
                    <td>0251111101/2</td>
                    <td>17000</td>
                    <td>3000</td>
                    <td>3050</td>                                    
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request" data-toggle="modal">Request</a>  </td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Bid DOC  </a></td>
                  </tr>
                   <tr>
                    <td>3</td>
                    <td>JTDC0251111104</td>
                    <td>0251111101/4</td>
                    <td>23000</td>
                    <td>1500</td>
                    <td>3500</td>                                    
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Request  </a> </td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Bid DOC  </a></td>
                  </tr>
                </tbody>
              </table>
            </div>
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




    <div class="modal fade" id="myModaltakeAction" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" >
  <div class="modal-dialog" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H5">Request Details</h4>
      </div>
      <div class="modal-body">
        <div class="addTable">
    
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="10%">Date</td>
                    <td width="1%">:</td>
                    <td><div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div></td>
                    
                    </tr>
                   <tr>
                    <td width="10%" valign="top">Description</td>
                    <td valign="top">:</td>
                    <td width="20%"><asp:TextBox class="form-control" ID="TextBox12"  runat="server" TextMode="MultiLine" Height="30px"
                                                TabIndex="12"></asp:TextBox>
                                                <span class="requireed">*</span>
                                              <div class="chrtr_lmt">
                                        <small>Maximum Characters
                                            <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div></td>
                   
                  </tr>
                                      
                     <tr>
                    <td width="20%" valign="top" colspan="3">
                        <div class="form-group">
                                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                        TabIndex="16" />
                                       
                                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server"
                                        Text="Reset" TabIndex="17"  />
                                </div>
                            </div>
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
