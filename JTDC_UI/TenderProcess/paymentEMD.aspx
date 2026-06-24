<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="PaymentEMD, App_Web_paymentemd.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "EMD Payment";
    backMe = true;  
   
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="addTable">
 <div class="form-horizontal">
            <h4>EMD Payment</h4>
              <div class="addTable">
            <div class="form-group">
                  
                                        <div class="col-sm-2">
                                          <a  href="#" style="color: #FF0000" title="Request"> e-Payment </a>
                                        </div> 
                                                                                                      
                                    </div>
                                     <div class="form-group">
                     
                                        <div class="col-sm-2">
                                           <a  href="payEMDManual.aspx" style="color: #FF0000" title="Request">Manual Payment</a>
                                        </div> 
                                                                                                      
                                    </div>
                                    </div>
                                    </div>
   </div>                               
</asp:Content>
