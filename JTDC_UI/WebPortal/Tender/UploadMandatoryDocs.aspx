<%@ page language="C#" autoeventwireup="true" inherits="Tender_UploadMandatoryDocs" CodeFile="UploadMandatoryDocs.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <title>JTDC::Web Portal</title>
      <script src="../js/custom.js" type="text/javascript"></script>
</head>
<body >
    <form id="form1" runat="server">
    
        <div class="table-responsive">
            <table class="table table-striped table-bordered table-hover">
                <thead>
                    <tr>
                        <th width="30%">
                            Title
                        </th>
                        <th width="30%">
                            Upload Document
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            <asp:TextBox ID="txtTitle" CssClass="form-control" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:FileUpload ID="fupDocument" CssClass="form-control" runat="server" />
                            <asp:Label ID="lblDoc" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <div class="form-group">
                                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                    <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-success btn-sm" TabIndex="16"
                                        Text="Upload" onclick="btnSubmit_Click" />
                                    <asp:Button ID="btnReset" runat="server" CssClass="btn btn-danger btn-sm" TabIndex="17"
                                        Text="Reset" onclick="btnReset_Click" />
                                </div>
                            </div>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    
    </form>
    <script type="text/javascript" language="javascript">


        $("#btnSubmit").click(function (e) {
            if (!ValidateDropdown('ddlWorkNo', 'Work No.')) {
                return false;
            };
            if (!BlankTextBox('txtTitle', 'Title')) {
                $("#txtTitle").focus()
                return false;
            }
            if ($("#fupDocument").val() == "") {
                alert('Please Upload File!');
                return false;
            }
            if (!confirm('Are you sure want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        });

    </script>
</body>
</html>
