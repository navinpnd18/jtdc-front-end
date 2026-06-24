<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="paymentEMD.aspx.cs" Inherits="PaymentEMD" %>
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
