<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewAdminComplaintPopup" CodeFile="viewAdminComplaintPopup.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Complaint Take Action";
        backMe = true;
        indicate = true;
   
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:UpdatePanel ID="updSubmit" runat="server">
        <ContentTemplate>
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Token No.
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTokenId" runat="server" Text="Label"></asp:Label>
                        </div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            Complaint Date and Time
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblComplaintDt" runat="server" Text="Label"></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Complainant Name
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblComplaintName" runat="server" Text="Label"></asp:Label></div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            Gender
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblGender" runat="server" Text="Label"></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Address
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblAddress" runat="server" Text="Label"></asp:Label></div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            State</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblState" runat="server" Text="Label"></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Email Id
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblEmailId" runat="server" Text="Label"></asp:Label></div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            Phone No.
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblPhone" runat="server" Text="Label"></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Complaint Category
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblComplaintCategory" runat="server" Text="Label"></asp:Label></div>
                        <label class="col-lg-2 col-sm-3 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            Current Status
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblSts" runat="server" Text="Label"></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Complaint Detail
                        </label>
                        <div class="col-lg-5 col-sm-8">
                            <span class="colon">:</span>
                            <asp:Label ID="lblDetail" runat="server" Text="Label"></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Status
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlStatus" Width="150px" runat="server" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged"
                                AutoPostBack="True">
                            </asp:DropDownList>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group" id="trforword" runat="server">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Forwarded To
                        </label>
                        <div class="col-lg-2 col-sm-3" id="Td2" runat="server">
                            <span class="colon" id="Td1" runat="server">:</span>
                            <asp:DropDownList ID="ddlfrwrded" runat="server" Width="150px">
                            </asp:DropDownList>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Remarks
                        </label>
                        <div class="col-lg-6 col-sm-9">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtRemark" runat="server" CssClass="form-control" MaxLength="500"
                                Rows="5" TextMode="MultiLine"></asp:TextBox>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Reference Document</label>
                        <div class="col-lg-6 col-sm-8">
                            <span class="colon">:</span>
                            <asp:FileUpload ID="fuploadDocu" runat="server" />
                            <asp:Label ID="lblDocu" runat="server" Text=""></asp:Label>
                            <br />
                            <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Size limit is 15MB. Only jpeg,jpg,png,doc,docx,pdf files allowed"></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-3 col-lg-offset-2 col-sm-offset-3">
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" OnClick="btnCancel_Click"
                                Text="Cancel" />
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript" language="javascript">

        function pageLoad() {


            $("#mainContent_txtRemark").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemark'), 500, 'Span2');
        }

        // For checking max length (controlId, CharacterLimit, SpanId)

        $("#mainContent_fuploadDocu").change(function (e) {
            {

                if (!IsCheckFile('mainContent_fuploadDocu', 'Invalid file types. Upload only ', 'jpeg,jpg,pnb,pdf,doc,docx')) {
                    return false;

                };
                if (!chkFileSize('mainContent_fuploadDocu', 1, 15, 2)) {
                    return false;
                };
            }
        });
        //=============================function to check file size=================================
        function chkFileSize(id, sizeInKb, sizeInMb, type) {

            var message = '';
            if (type == 1) {
                message = 'File size exceeds ' + sizeInKb + 'KB.';
                var fileSize_inKB = Math.round(($("#" + id)[0].files[0].size / 1024));
            }
            else {
                message = 'File size exceeds ' + sizeInMb + 'MB.';
                var fileSize_inKB = Math.round(($("#" + id)[0].files[0].size / (1024 * 1024)));
            }

            if (fileSize_inKB > sizeInMb) {
                alert(message);
                //scrollToPosition(id);
                return false;
            } else {
                return true;
            }
        }

        //============ Function to check upload file types ===============
        function IsCheckFile(ControlName, msg, strFileType) {

            var arrFileType = strFileType.split(',');
            var filename = $('#' + ControlName).val();

            var fileLength = filename.length;
            if (fileLength == 0)
                return true;
            else {
                var extnIndex = filename.lastIndexOf(".") + 1;
                var fileType = filename.substring(extnIndex, fileLength).toLowerCase();

                for (var i = 0; i < arrFileType.length; i++) {
                    if (fileType == arrFileType[i])
                        return true;
                }
                alert(msg + ' (' + strFileType + ')');
                $('#' + ControlName).focus();
                return false;
            }
        }



        Sys.Application.add_load(function () {


            $("#mainContent_btnSubmit").click(function (e) {

                //alert(1);
                if (!ValidateDropdown('mainContent_ddlStatus', 'Status')) {
                    return false;
                };

                if ($('#mainContent_ddlStatus :selected').text() == 'InProgress') {

                    alert("Select the status except Inprogress!");
                    $('#mainContent_ddlStatus').focus();
                    return false;

                }


                if ($("#mainContent_ddlfrwrded").length != 0) {

                    if (!ValidateDropdown('mainContent_ddlfrwrded', 'Forwarded To')) {
                        return false;
                    };
                }



                if (!BlankTextBox('mainContent_txtRemark', 'Remarks')) {
                    return false;
                };


                if (!confirm('Are you sure you want to take action?')) {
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
    </script>
</asp:Content>
