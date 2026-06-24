<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="SendPaymentDue, App_Web_sendpaymentdue.aspx.e02242b2" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript" language="javascript">

    MasterTitle = "Payment Due";
    
        </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

          
            <div class="table-responsive">
           <%-- <div style="color:Red; font-weight:bold;">* Highlighted indicates that Agent contract is expired or will expire with in 15 days </div>--%>
            <div>&nbsp;</div>
           <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                   <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>
                    <th width="50">SL #</th>                     
                    <th>Hotel Name</th>
                    <th>Next Payment Date</th>
                    <th>Payment Amount</th>
                                        
                  </tr>
                </thead>
                <tbody>
                  <tr>
                   <th class="noPrint"><input id="ctl00" type="checkbox"></th>
                  <td>1</td>
                    <td >Hotel Poorva</td>
                    <td >09/01/2016</td>
                    <td >50000</td>
                                       
                  </tr>
                   <tr>
                    <th class="noPrint"><input id="Checkbox2" type="checkbox"></th>
                 
                    <td >2</td>
                    <td >Hotel Dolphin</td>
                    <td >11/01/2016</td>
                    <td >300000</td>                  
                  </tr>
                   <tr>
                    <th class="noPrint"><input id="Checkbox3" type="checkbox"></th>
                 <td >3</td>
                    <td >Hotel Swati</td>
                    <td >19/01/2016</td>
                    <td >50000</td>                   
                  </tr>
                   <tr>
                    <th class="noPrint"><input id="Checkbox4" type="checkbox"></th>
                 <td>4</td>
                    <td >Hotel Ranjita</td>
                    <td >30/01/2016</td>
                    <td >80000</td>                   
                  </tr>
                   
                   
                </tbody>
              </table>
            </div>
              <div class="form-group">
                                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Send Alert"
                                        TabIndex="16" />                                   
                                </div>
                            </div>
</asp:Content>
