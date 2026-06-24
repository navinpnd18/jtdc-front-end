<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="FeedbackComplain, App_Web_feedbackcomplain.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Feedback & Complain" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        Hotel Name</label>
                    <div class="col-md-3 col-sm-4">
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" TabIndex="5">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                            <asp:ListItem Value="1">Hotel Ratan Vihar, Dhanbad</asp:ListItem>
                            <asp:ListItem Value="2">Hotel Basuki Vihar, Dumka</asp:ListItem>
                            <asp:ListItem Value="3">Tourist Complex, Urwan</asp:ListItem>
                            <asp:ListItem Value="4">Hotel Prabhat Vihar, Netrahat</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-lg-2 col-sm-2">
                        Feedback Date</label>
                    <div class="col-md-3 col-sm-4">
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        Tourist Name</label>
                    <div class="col-md-3 col-sm-4">
                        <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server" TabIndex="6" MaxLength="10"></asp:TextBox>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Address</label>
                    <div class="col-md-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="TextBox3" runat="server" TextMode="MultiLine"
                            Height="30px" TabIndex="12"></asp:TextBox>
                        <span class="requireed">*</span>
                        <div class="chrtr_lmt">
                            <small>Maximum Characters
                                <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                        <asp:HiddenField ID="hdnRemainChar" runat="server" />
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-2 col-sm-2">
                        Date of Birth</label>
                    <div class="col-md-3 col-sm-4">
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Comments</label>
                    <div class="col-md-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="TextBox2" runat="server" TextMode="MultiLine"
                            Height="30px" TabIndex="12"></asp:TextBox>
                        <span class="requireed">*</span>
                        <div class="chrtr_lmt">
                            <small>Maximum Characters
                                <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
