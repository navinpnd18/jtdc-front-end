<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="payEMDManual, App_Web_payemdmanual.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "EMD Payment";
    backMe = true;  
   
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 <div class="form-horizontal">
            <h4>EDM Manual Payment</h4>
              <div class="addTable">
              <div class="form-group">
                       <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                            Enter New EMD</label>
                                        <div class="col-sm-4">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="TextBox4" CssClass="form-control"  runat="server" TabIndex="2"
                                                MaxLength="100"></asp:TextBox>
                                        </div> 
                                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                     Paid Amount</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                      <asp:TextBox ID="TextBox6" CssClass="form-control"  runat="server" TabIndex="2"
                                                MaxLength="100"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>                                                                        
                                    </div>
                                           
                          <div class="form-group">
                                     <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                     Mode of Pay</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                   <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" TabIndex="14">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="1">Manual</asp:ListItem>
                                       
                                    </asp:DropDownList>
                                                 <span class="requireed">*</span>
                                                        
                                </div> 
                                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                    Receipt No.</label>
                                        <div class="col-sm-4">
                                             <asp:TextBox ID="TextBox7" CssClass="form-control"  runat="server" TabIndex="2"
                                                MaxLength="100"></asp:TextBox>
                                                 <span class="requireed">*</span>
                                        </div>                                       
                                    </div>
                                    
                                    <div class="form-group">
                                    <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                            Receipt Date</label>
                                        <div class="col-sm-4">
                                            <span class="colon">:</span>
                                            <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                                           
                                            <span class="requireed">*</span>
                                        </div>
                                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                            Bank Name</label>
                                        <div class="col-sm-4">
                                            <span class="colon">:</span>
                                             <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control" TabIndex="14">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="1">SBI</asp:ListItem>
                                        <asp:ListItem Value="1">PNB</asp:ListItem>
                                       
                                    </asp:DropDownList>
                                            <span class="requireed">*</span>
                                          <%--  <asp:TextBox class="form-control" ID="TextBox2" Text="Ranchi" runat="server" TextMode="MultiLine" Height="30px"
                                                TabIndex="12"></asp:TextBox>
                                                <span class="requireed">*</span>
                                              <div class="chrtr_lmt">
                                        <small>Maximum Characters
                                            <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                                              <asp:HiddenField ID="hdnRemainChar" runat="server" />--%>
                                        </div>
                                    </div>
                                          <div class="form-group">
                                      <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                  Remarks</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                  <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control" 
                            MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                            TextMode="MultiLine"  Height="30px"></asp:TextBox>
                     
                        <div class="chrtr_lmt">
                                        <small>Maximum Characters
                                            <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                                </div>                               
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                   </label>
                                <div class="col-sm-4">
                                   
                                </div>
                                      </div>
                                    

             <div class="form-group">
                                            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                                
                                                      <asp:Button ID="Button1" runat="server" CssClass="btn btn-success btn-sm" 
                                                    TabIndex="16" Text="Submit" />
                                                <asp:Button ID="btnReset" runat="server" CssClass="btn btn-danger btn-sm" 
                                                    TabIndex="17" Text="Reset" />
                                            </div>
                                        </div>



</div>


            </div>

</asp:Content>
