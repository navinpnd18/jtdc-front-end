<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="uploadBidDocument, App_Web_uploadbiddocument.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Bid/BOQ Document";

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
                           <asp:ListItem Value="1" Selected="True">JTDC2323432</asp:ListItem>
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
                             <asp:ListItem Value="1">1</asp:ListItem>
                              <asp:ListItem Value="2" Selected="True">2</asp:ListItem>
                              <asp:ListItem Value="3">3</asp:ListItem>
                               <asp:ListItem Value="4">4</asp:ListItem>                                                                  
                                    </asp:DropDownList>
                      <span class="requireed"> *</span>
                        </div>
                        
                        <div class="col-sm-1">
                            <asp:Button ID="Button1" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                        </div>
                   </div>
           </div>
            </div>
<div class="addTable">
        <div class="form-horizontal">
            <h4 class="sml_hdng">
                    Bid/BOQ Documents</h4>
           
            
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="10%">SL #</th>
                    <th width="20%">&nbsp;Documents</th>                     
                    <th width="20%">File Name</th>                     
                    <th width="70" class="noPrint">&nbsp;</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>BOQ Financial</td>
                    <td>BOQdocu.xls</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">DownLoad </a> </td>
                  </tr>
                  <tr>
                    <td>2</td>
                    <td>BOQ Technical</td>
                    <td>BOQdocu1.xls</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">DownLoad </a></td>
                  </tr>
                   <tr>
                    <td>3</td>
                    <td>Bid Document</td>
                    <td>Costbid.xls</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">DownLoad  </a></td>
                  </tr>
                </tbody>
              </table>
            </div>
			


             <h4 class="sml_hdng">
                   Upload Document</h4>
            <div class="table-responsive">
                        <table class="table table-striped table-bordered table-hover">
                            <thead>
                                <tr>
                                    <th width="30%">
                                        Title
                                    </th>
                                    <th width="30%">
                                        Upload Document
                                    </th>
                                    <th width="10%" class="noPrint">
                                        &nbsp;
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="TextBox11" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:FileUpload ID="FileUpload5" CssClass="form-control" runat="server" />
                                    </td>
                                    <td class="noPrint">
                                        <a class="btn btn-xs bigger btn-primary" href="#" ><i
                                            class="fa fa-plus"></i></a>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                    <br />
            <div id="Div3">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="10%">SL #</th>
                    <th width="20%">&nbsp;Uploaded Documents</th>                     
                    <th width="20%">File Name</th>                     
                    <th width="20%">&nbsp;</th>                     
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>Docu1</td>
                    <td>docu1.pdf</td>
                    <td><a class="btn btn-xs bigger btn-primary" href="#" title="Request">DownLoad </a> &nbsp;|&nbsp; <a class="btn btn-xs bigger btn-primary" href="#" title="Request">Detach</a></td>
                  </tr>
                   <tr>
                    <td>2</td>
                    <td>Docu2</td>
                    <td>docu2.pdf</td>
                    <td><a class="btn btn-xs bigger btn-primary" href="#" title="Request">DownLoad </a>&nbsp;|&nbsp; <a class="btn btn-xs bigger btn-primary" href="#" title="Request">Detach</a></td>
                  </tr>
                </tbody>
              </table>
            </div>

            <h4 class="sml_hdng">
                   Payment Details</h4>
            <div id="Div2">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="10%">SL #</th>
                    <th width="20%">&nbsp;</th>                     
                    <th width="70" class="noPrint">&nbsp;</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>EDM Details</td>
                    <td class="noPrint">
                        <a   href="paymentEMD.aspx" title="Request" style="color: #FF0000">Pay Now </a> </td>
                  </tr>
                   <tr>
                    <td>2</td>
                    <td>BOQ Details</td>
                    <td class="noPrint"><a  href="#" style="color: #FF0000" title="Request">Pay Now  </a></td>
                  </tr>
                </tbody>
              </table>
            </div>
			

            
 <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit Tender Form"
                            OnClientClick="return ValidationControl();" TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
    </div>
    </div>
</asp:Content>
