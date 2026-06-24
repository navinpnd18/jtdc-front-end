<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="takeActionCustomerReview" CodeFile="takeActionCustomerReview.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
 MasterTitle = "Visitor Review Take Action";
    indicate = true;
    backMe = true;
    </script>
    <style type="text/css">
        .btn-sm
        {}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="table-responsive">
  <div class="addTable  well well-sm custom_color">
              <asp:UpdatePanel ID="updSubmit" runat="server">
    <ContentTemplate>


                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                    <tr>
                        <td style="width: 15%;">
                            Date
                        </td>
                        <td style="width: 1%">
                            :
                        </td>
                        <td style="width: 30%">
                            
                            

                         <div class="input-group" style="width:200px">
                                <asp:TextBox ID="txtReviewdt" runat="server" 
                                    CssClass="form-control date-picker"  data-date-format="dd-M-yyyy" ></asp:TextBox>
                                <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </td>
                        <td style="width: 30%">
                            &nbsp;</td>
                        <td style="width: 1%">
                            &nbsp;</td>
                        <td style="width: 50%">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td style="width: 15%; vertical-align: top">
                            Remark</td>
                        <td style="width: 1%; vertical-align: top;">
                            :
                        </td>
                        <td style="vertical-align: top;" colspan="4">
                        <asp:TextBox ID="txtRemark" runat="server"  Width="200px" MaxLength="500"
                                        onkeyup="return textedit(txtAddress);" Rows="3" 
                                TextMode="MultiLine"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <div class="chrtr_lmt">
                                        <span id="Span2" style="color: Red; float: left;">Maximum 500 characters are allowed.</span></div>

                        </td>
                    </tr>
                    </table>
                <table>
                    <tr>
                        <td>
                            <asp:Button ID="btnSub" CssClass="btn btn-success btn-sm" runat="server" 
                                Text="Approve" onclick="btnSub_Click" />
                                
                            <asp:Button ID="btnReject" runat="server" CssClass="btn btn-danger btn-sm" onclick="btnReject_Click" 
                                Text="Reject"  />
                                
                            <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" onclick="btnCancel_Click" 
                                Text="Cancel" />
                                
                        </td>
                    </tr>
                </table>
           </ContentTemplate>

            <Triggers>
            <asp:PostBackTrigger ControlID="btnSub" />
        </Triggers>
           </asp:UpdatePanel>

        </div>
    </div>




    <script type="text/javascript">

        $('document').ready(function () {

//            $('.dateAddon').click(function () {
//                $(this).prev('.date-picker').focus();
//            });

        });

        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });



            $('#mainContent_btnSub').on('click', function () {

                if (!BlankTextBox('mainContent_txtReviewdt', 'Date')) {

                    return false;
                };

                if (!BlankTextBox('mainContent_txtRemark', 'Remark')) {

                    return false;
                };
                if (!confirm('Are you sure you want to Approve ?')) {
                    return false;
                }
                else {
                    return true;
                }

            });

            $('#mainContent_btnReject').on('click', function () {

                if (!BlankTextBox('mainContent_txtReviewdt', 'Date')) {

                    return false;
                };

                if (!BlankTextBox('mainContent_txtRemark', 'Remark')) {

                    return false;
                };
                if (!confirm('Are you sure you want to Reject ?')) {
                    return false;
                }
                else {
                    return true;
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


            $("#mainContent_txtRemark").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemark'), 500, 'Span2');
        }

    </script>




</asp:Content>
