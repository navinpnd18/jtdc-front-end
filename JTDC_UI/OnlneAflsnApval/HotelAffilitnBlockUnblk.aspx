<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="HotelAffilitnBlockUnblk" CodeFile="HotelAffilitnBlockUnblk.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript" language="javascript">
    MasterTitle = "Block/Unblock Hotel Affiliation ";
    backMe = true;
 </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 <asp:UpdatePanel ID="updSubmit" runat="server">
        <ContentTemplate>
            <div class="table-responsive">
                <h4 class="modal-title" id="H1">
                    Block/Unblock</h4>
                <div class="well well-sm custom_color">
                    <div class="addTable">
                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                            <tr >
                                <td style="width: 15%; vertical-align: top; font-weight: bolder;">
                                    Effective Date</td>
                                <td style="width: 1%; vertical-align: top;">
                                    :</td>
                                <td style="width: 30%; vertical-align: top;">
                                    <div class="input-group" style="width: 200px">
                                        <asp:TextBox ID="txtEffdt" runat="server" data-date-format="dd-M-yyyy" CssClass="form-control date-picker"></asp:TextBox>
                                        <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                        </span>
                                    </div>
                                </td>
                                <td style="vertical-align: top;">
                                </td>
                                <td style="width: 70%">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 15%; vertical-align:top; font-weight: bolder">
                                    Remark</td>
                                <td style="width: 1%; vertical-align: top;">
                                    :
                                </td>
                                <td style="vertical-align: top;" colspan="3">
                                    <asp:TextBox ID="txtRemrk" runat="server" Width="200px"
                                        MaxLength="500" Rows="3" 
                                        TextMode="MultiLine"></asp:TextBox>
                                         <%--<asp:TextBox ID="TextBox1" runat="server" Width="200px"
                                        MaxLength="500" onkeyup="return textedit(txtAddress);" Rows="3" 
                                        TextMode="MultiLine"></asp:TextBox>--%>
                                     <asp:Label ID="Label1" runat="server"  Text="*" ForeColor="Red"></asp:Label>
                                    <div class="chrtr_lmt">
                                        <span ID="Span2" style="color: Red; float: left;">Maximum 500 characters are 
                                        allowed.</span></div>
                                    <%--<asp:TextBox class="form-control" ID="txtActionInfo" runat="server" TextMode="MultiLine"
                                TabIndex="12"></asp:TextBox>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                            <asp:HiddenField ID="HiddenField6" runat="server" />--%>
                                </td>
                            </tr>
                        </table>
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnSub" CssClass="btn btn-success btn-sm" runat="server" Text="Approve"
                                        OnClick="btnSub_Click" />
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" OnClick="btnCancel_Click"
                                        Text="Cancel" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSub" />
        </Triggers>
    </asp:UpdatePanel>
    



    <script type="text/javascript">
     $('document').ready(function () {

            $('.dateAddon').click(function () {
                $(this).prev('.date-picker').focus();
            });


        });

        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

        $('#mainContent_btnSub').on('click', function () {
       
                    if (!BlankTextBox('mainContent_txtEffdt', 'Effective Date')) {

                        return false;
                    };
                    if (!CheckLessDate('mainContent_txtEffdt', 'Effective Date')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtRemrk', 'Remark')) {

                        return false;
                    };


                    if ($('#mainContent_btnSub').val() == "Block") {
                        if (!confirm('Are you sure you want to Block?')) {
                            return false;
                        }
                        else {
                            return true;
                        }
                    }
                    if ($('#mainContent_btnSub').val() == "Unblock") {
                        if (!confirm('Are you sure you want to Unblock?')) {
                            return false;
                        }
                        else {
                            return true;
                        }
                    }
                });

                 $('#mainContent_btnCancel').on('click', function () {

      if (!confirm('Are you sure you want to Cancel?')) {
          return false;
      }
      else {
          return true;
      }
  });

        });

             function pageLoad() {


            $("#mainContent_txtRemrk").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemrk'), 500, 'Span2');

           
        }
    </script>
</asp:Content>
