<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AddTrvlPckg, App_Web_addtrvlpckg.aspx.77f6ee84" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .form-control
        {}
    </style>
    <%--<script type="text/javascript">
        $(function () {
            $('#<%=lstHotels.ClientID%>').chosen({ no_results_text: 'No Hotels found for ' });
        });
</script>--%>
 <script type="text/javascript">
     MasterTitle = "Add Vehicle Package";
     indicate = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   

            <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
             <h4 class="sml_hdng">
                    Package Information</h4>
            <div class="well well-sm custom_color">
            <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                            Package Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                       
                       <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                            Price</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                              <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"></asp:TextBox>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                     <div class="form-group">
                      <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Package Iteration</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <span><asp:CheckBox ID="CheckBox1" runat="server" ValidationGroup="chke"/>Mon</span>
                          <span><asp:CheckBox ID="CheckBox2" runat="server" ValidationGroup="chke"/>Tus</span>
                          <span><asp:CheckBox ID="CheckBox7" runat="server" ValidationGroup="chke"/>Wed</span>
                         <span> <asp:CheckBox ID="CheckBox3" runat="server" ValidationGroup="chke"/>Thus</span>
                          <span> <asp:CheckBox ID="CheckBox4" runat="server" ValidationGroup="chke"/>Fri</span>
                                  <span> <asp:CheckBox ID="CheckBox5" runat="server" ValidationGroup="chke"/>Sat</span>
                                     <span> <asp:CheckBox ID="CheckBox6" runat="server" ValidationGroup="chke"/>Sun</span>
                          
                        </div>
                     </div>
                     <div class="form-group">
                      <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Departure Date and Time</label>
                        <div class="col-sm-2">
                          <div class="input-group" >
                            <span class="colon">:</span> <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> 
                          </div>
                          </div>
                          <div class="col-sm-2">
                           <div class="input-group timepicker">
            <input type="text" class="form-control input-small timepicker1">
            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div>
                          
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Return Arrival&nbsp; Date and Time</label>
                       
                          
                           <div class="col-sm-2">
                          <div class="input-group" >
                            <span class="colon">:</span> <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> 
                          </div>
                          </div>
                          <div class="col-sm-2">
                           <div class="input-group timepicker">
            <input type="text" class="form-control input-small timepicker1">
            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div>
                          
                        </div>
                          
                       
                     </div>
                  <div class="form-group">
                      <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Valid From</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div>
                          
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                       Valid To</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div>
                          
                        </div>
                     </div>


            </div>
            <h4 class="sml_hdng">
                    Description</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">                     
                        <div class="col-sm-12">
                             <CKEditor:CKEditorControl ID="CKEditor1" BasePath="../ckeditor/" runat="server"></CKEditor:CKEditorControl>
                        </div>
                    </div>
                </div>   
             <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            OnClientClick="return ValidationControl();" TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
            </div>
            </div>
            </div>
























              

<!-- Modal 1-->


</asp:Content>
