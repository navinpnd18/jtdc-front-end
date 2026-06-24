<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AddRuleRegulation" CodeFile="AddRuleRegulation.aspx.cs" validaterequest="false" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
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
     MasterTitle = "Add Rules & Regulation";
     indicate = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   

            <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
             
            
            <h4 class="sml_hdng">
                    Rules & Regulation</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">                     
                        <div class="col-sm-12">
                             <CKEditor:CKEditorControl ID="CKEditor1" BasePath="../ckeditor/" runat="server" TabIndex="1">
                                     </CKEditor:CKEditorControl>
                                     <asp:TextBox ID="TextBox1" TextMode="MultiLine" style="display:none" runat="server"></asp:TextBox>
                        </div>
                    </div>
                </div>   
             <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                             TabIndex="2" onclick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="3" onclick="btnReset_Click" />
                        <asp:HiddenField ID="hdnId" runat="server" Value="0"/>
                    </div>
                </div>
            </div>
            </div>
            </div>
            <script type="text/javascript" language="javascript">
                function pageLoad() {
                    $("#mainContent_btnSubmit").click(function (e) {
                        var idname = $("#mainContent_CKEditor1").attr('id');
                        var editor = CKEDITOR.instances[idname];
                        var ckValue = editor.getData().trim();
                        if (ckValue.length === 0) {
                            alert('Please enter Rules & Regulation');
                            editor.focus();
                            return false;
                        }
                        return Confirm();
                    });
                    $("#mainContent_btnReset").click(function (e) {

                        return ResetConfirm();
                    });
                }
                function Confirm() {
                    if (document.getElementById('mainContent_hdnId').value == "0") {
                        if (!confirm('Are you sure you want to Submit?')) {
                            return false;
                        }
                        else {
                            return true;
                        }
                    }
                    else if (document.getElementById('mainContent_hdnId').value != "0") {
                        if (!confirm('Are you sure you want to Update?')) {
                            return false;
                        }
                        else {
                            return true;
                        }
                    }
                }
                function ResetConfirm() {
                    if (document.getElementById('mainContent_hdnId').value == "0") {
                        if (!confirm('Are you sure you want to Reset?')) {
                            return false;
                        }
                        else {
                            return true;
                        }
                    }
                    else if (document.getElementById('mainContent_hdnId').value != "0") {
                        if (!confirm('Are you sure you want to Cancel?')) {
                            return false;
                        }
                        else {
                            return true;
                        }
                    }
                }
               
            </script>
</asp:Content>
