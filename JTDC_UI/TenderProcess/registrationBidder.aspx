<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="registrationBidder, App_Web_registrationbidder.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Bidder Registration";
    indicate = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="table-responsive">
              <div class="addTable">
         <div class="form-horizontal">  
         <h4 class="sml_hdng">
                    Vender Information</h4>      
                       <div class="form-group">
                       <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                            Nationality</label>
                                        <div class="col-sm-4">
                                            <span class="colon">:</span>
                                          <div class="input-group" style="width:100%">
                      <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control" TabIndex="14">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="1" Selected="True">Indian Bidder</asp:ListItem>
                                    </asp:DropDownList>
                        
                    </div>
                                            <span class="requireed">*</span>
                                        </div> 
                                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                     Preferred Currency</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control" TabIndex="14">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="1" Selected="True">Indian Rupee(INR)</asp:ListItem>
                                    </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </div>                                                                        
                                    </div>
                                           
                          <div class="form-group">
                                     <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                     Log-in(User Id)</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                   <asp:TextBox ID="TextBox3" CssClass="form-control"  runat="server" TabIndex="2"
                                                MaxLength="100"></asp:TextBox>
                                                 <span class="requireed">*</span>
                                                 <div class="chrtr_lmt">
                                        <small>
                                            <input size="13" value="Eg(Ravi 123)" name="text_num" readonly="readonly" class="remaining" /><br />
                                            <input size="33" value="(No Special characters like %$#!&@)" name="text_num" readonly="readonly" class="remaining" /></small></div>
                                   
                                </div> 
                                       
                                        <div class="col-sm-4">
                                             <asp:Button ID="Button2" CssClass="btn btn-success btn-sm" runat="server" Text="Check Availability"
                                        TabIndex="16" />
                                        </div>                                       
                                    </div>
                                    
                                    <div class="form-group">
                                    <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                            Type of Organisation</label>
                                        <div class="col-sm-4">
                                            <span class="colon">:</span>
                                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" TabIndex="14">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="1" Selected="True">Individual</asp:ListItem>
                                    </asp:DropDownList>
                                           
                                            <span class="requireed">*</span>
                                        </div>
                                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                            Company Name</label>
                                        <div class="col-sm-4">
                                            <span class="colon">:</span>
                                             <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"  TabIndex="10" MaxLength="20"></asp:TextBox>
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
                                   Contact Person</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server"  TabIndex="10" MaxLength="20"></asp:TextBox>
                                           
                                    <span class="requireed">*</span>
                                </div>                               
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Designation</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                  <asp:TextBox ID="TextBox5" CssClass="form-control" runat="server"  TabIndex="10" MaxLength="20"></asp:TextBox>
                                           
                                    <span class="requireed">*</span>
                                </div>
                                      </div>
                                    
                                 
                                                 <h4 class="sml_hdng">
                  Update Digital Signing Certificate Serial No. from USB token</h4>
                                      <div class="form-group">
                                        <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                   Signing Cert Serial No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtPIN"  runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>   
                                 <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                   Certificate User Name</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="TextBox7" runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>                                                                      
                                      </div>  
                                      <div class="form-group">
                                        <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                  Certificate Owner</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="TextBox4"  runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>   
                                 <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                   Certificate Expiry Date</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox13" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div><span class="requireed">*</span>
                                </div>                                                                      
                                      </div>
                                      <div class="form-group">
                                        <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                  Certifying Authority CA Issuer </label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="TextBox15"  runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>   
                                 <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                   Certificate Class</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                     <asp:TextBox class="form-control" ID="TextBox16"  runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox><span class="requireed">*</span>
                                </div>                                                                      
                                      </div>
                                      
                                      
                                      
                                                      
                                                 <h4 class="sml_hdng">
                  Update Digital Cipher Certificate Serial No. from USB token</h4>
                     <div class="form-group">
                       <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                            Cipher cert serial No.</label>
                                        <div class="col-sm-4">
                                            <span class="colon">:</span>
                                           <asp:TextBox ID="TextBox6" CssClass="form-control"  runat="server" TabIndex="2"
                                                MaxLength="100"></asp:TextBox>
                                            <span class="requireed">*</span>
                                        </div> 
                                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                     Certificate User Name</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="TextBox8" CssClass="form-control"  runat="server" TabIndex="2"
                                                MaxLength="100"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>                                                                        
                                    </div>
<div class="form-group">
                       <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                           Certificate Owner</label>
                                        <div class="col-sm-4">
                                            <span class="colon">:</span>
                                           <asp:TextBox ID="TextBox17" CssClass="form-control"  runat="server" TabIndex="2"
                                                MaxLength="100"></asp:TextBox>
                                            <span class="requireed">*</span>
                                        </div> 
                                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                   Cipher Certificate Expiry Date</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                   <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox18" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                                    <span class="requireed">*</span>
                                </div>                                                                        
                                    </div>
                                     <div class="form-group">
                                        <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                  Certifying Authority CA Issuer </label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="TextBox20"  runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>   
                                 <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                   Certificate Class</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                     <asp:TextBox class="form-control" ID="TextBox21"  runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox><span class="requireed">*</span>
                                </div>                                                                      
                                      </div>
                                      
  <h4 class="sml_hdng">
                  Hint Question and Answer will be used for forget password facility</h4>


                  <div class="form-group">
                                        <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                 Hint Question </label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                   <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control" TabIndex="14">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                     
                                    </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </div>   
                                 <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                   Hint Answer</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                     <asp:TextBox class="form-control" ID="TextBox23"  runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox><span class="requireed">*</span>
                                </div>                                                                      
                                      </div>
                                           <div class="form-group" >
                                           <table border="0" cellpadding="0" cellspacing="0">
                        <tr valign="top">
                            <td>
                                <i>Type the characters you see in the picture below*:</i>
                                <input id="CaptchaCode" name="CaptchaCode" type="text" style="width: 80px; border: 1px solid #999999;"
                                    maxlength="6" />
                            </td>
                            <td>
                                <a href="http://www.SnapHost.com">
                                    <img id="CaptchaImage" alt="Web Form Code" title="Anti-spam web forms" style="margin-left: 20px;
                                        border: 1px solid #999999" src="http://www.SnapHost.com/captcha/WebForm.aspx?id=497K9KFKQL28&ImgType=2" /></a>
                                <br />
                                <a href="#" onclick="return ReloadCaptchaImage('CaptchaImage');"><span style="font-size: 12px;">
                                    reload image</span></a>
                            </td>
                        </tr>
                    </table>
                                           
                                           </div>
                          
                                    
                                    
                                          
                                        
                                                                      
                                
                                
                                
                                     
                <div class="form-group">
                                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Create Profile"
                                        TabIndex="16" />
                                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server"
                                        Text="Reset" TabIndex="17"  />
                                </div>
                            </div>
				</div>
              </div>
            </div>
</asp:Content>
