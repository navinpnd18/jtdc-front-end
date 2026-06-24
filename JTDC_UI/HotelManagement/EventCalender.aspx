<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="EventCalender, App_Web_eventcalender.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Event Calender" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2">
                        Hotel Name</label>
                    <div class="col-sm-4">
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" TabIndex="5">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                            <asp:ListItem Value="1">Hotel Ratan Vihar, Dhanbad</asp:ListItem>
                            <asp:ListItem Value="2">Hotel Basuki Vihar, Dumka</asp:ListItem>
                            <asp:ListItem Value="3">Tourist Complex, Urwan</asp:ListItem>
                            <asp:ListItem Value="4">Hotel Prabhat Vihar, Netrahat</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2">
                        Event Title</label>
                    <div class="col-sm-4">
                        <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server" TabIndex="6" MaxLength="10"></asp:TextBox>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        From Date</label>
                    <div class="col-sm-4">
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <label class="col-sm-2">
                        To Date</label>
                    <div class="col-sm-4">
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Description</label>
                    <div class="col-sm-4">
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
                            OnClientClick="return ValidationControl();" TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
