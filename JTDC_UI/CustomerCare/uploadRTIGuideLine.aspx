<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" validaterequest="false" inherits="uploadRTIGuideLine" CodeFile="uploadRTIGuideLine.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Add Guide Line";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group ">
                        <label class="col-lg-1 col-sm-2 control-label no-padding-right">
                            From date</label>
                        <div class="col-sm-3">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtFromdt" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed"> *</span></div>
                        <label class="col-lg-1 col-sm-1 control-label no-padding-right" for="ddlBankName">
                            To date</label>
                        <div class="col-sm-3">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtTodt" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed"> *</span>
                        </div>
                    </div>
                    <div class="clearfix"></div>
                    </div>
            </div>
 
            <div class="addTable margint-15">
            <div class="form-horizontal">
            <h4>Enter guide line</h4> 
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <div class="form-group">
                               
                                <div class="col-lg-12 col-sm-12">
                                    <CKEditor:CKEditorControl ID="ckeDesc" BasePath="../ckeditor/" runat="server"></CKEditor:CKEditorControl>
                                    <asp:TextBox ID="TextBox1" TextMode="MultiLine" style="display:none" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group">
                                <div class="col-sm-10" style="padding-top: 10px;">
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                        TabIndex="16" OnClick="btnSubmit_Click" />
                                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                        TabIndex="17" OnClick="btnReset_Click" />
                                </div>
                                </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript" language="javascript">

        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        });
        $('#mainContent_btnSubmit').click(function (e) {


            if (!BlankTextBox('mainContent_txtFromdt', 'From date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtTodt', 'To date')) {
                return false;
            };

            var idname = $("#mainContent_ckeDesc").attr('id');
            var editor = CKEDITOR.instances[idname];
            var ckValue = editor.getData().trim();
            if (ckValue.length === 0) {
                alert('Enter guide line can\'t be left blank');
                editor.focus();
                return false;
            }

            if (!CompareDateRange('mainContent_txtFromdt', 'mainContent_txtTodt', 'From date', 'To date')) {
                return false;
            };
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        });




         
    </script>
</asp:Content>
