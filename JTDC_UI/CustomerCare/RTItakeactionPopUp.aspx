<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="takeactionPopUp, App_Web_rtitakeactionpopup.aspx.51d5d067" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "RTI Take Action";
        indicate = true;
        backMe = true;
    
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:UpdatePanel ID="updSubmit" runat="server">
        <ContentTemplate>
            <div class="addTable">
                <div class="form-horizontal">
                    <div id="viewTable" class="table-responsive">
                        <asp:GridView ID="grdRTIRemark" runat="server" AutoGenerateColumns="False" CellPadding="0"
                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive table-striped"
                            DataKeyNames="intRTIRemarkId" HeaderStyle-CssClass="GVHeader" 
                            onrowdatabound="grdRTIRemark_RowDataBound" >
                            <Columns>
                                <asp:TemplateField HeaderText="Sl#">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                      <ItemStyle Width="5%" />
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Remark given by" DataField="ActiontakenBy">
                                    <ItemStyle Width="10%" />
                                </asp:BoundField>
                               <%--  <asp:TemplateField>
                                     <HeaderTemplate>
                                       Feedback
                                     </HeaderTemplate>
                                    <ItemTemplate>
                                        <%--<asp:Label ID="lblActiontakenBy" runat="server" Text='<%#Eval("ActiontakenBy") %>'></asp:Label>--%>
                                        <%-- <a class="viewDetail" href="#" title="View Detail">
                                       <asp:Label ID="lblRemak" runat="server" Text='<%#Eval("Information") %>'></asp:Label>
                                        </a>
                                      
                                        <asp:HiddenField ID="hdnFeedback" Value='<%#Eval("intRTIRemarkId") %>' runat="server" />
                                    </ItemTemplate>
                                        <ItemStyle Width="20%" />
                                    </asp:TemplateField>--%>

                                <asp:BoundField HeaderText="Remak" DataField="Information">
                                    <ItemStyle Width="15%" />
                                </asp:BoundField>
                                  <asp:TemplateField>
                    <HeaderTemplate>
                        Attached Document</HeaderTemplate>
                    <ItemTemplate>
                        <div id="divDoc" runat="server">
                            <a class="btn btn-xs bigger btn-info" id="anchView" runat="server"  target="_blank"
                                title="View Document"></a>
                        </div>
                        <asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("DOCUFileName") %>' />
                    </ItemTemplate>
                    <ItemStyle Width="10%" />
                </asp:TemplateField>
                                <asp:BoundField HeaderText="Given On date" DataField="ActionTakendt">
                                    <ItemStyle Width="10%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Status" DataField="StatusName">
                                    <ItemStyle Width="10%" />
                                </asp:BoundField>
                                <%-- <asp:BoundField HeaderText="Action To Be Taken By"  DataField="ActiontakenBy">
                                    <ItemStyle Width="30%" />
                                    </asp:BoundField>--%>
                                <%--  <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
        <HeaderTemplate> Take Action </HeaderTemplate>
        <ItemTemplate>
          <asp:LinkButton ID="anchAction" runat="server"  PostBackUrl='<%#"~/CustomerCare/RTItakeactionPopUp.aspx?RTIId="+Eval("RTIId")+"&linkm=G6&linkn=40&btn=56&tab=77"%>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
          <asp:HiddenField ID="hdnRTIId" runat="server" Value='<%#Eval("RTIId") %>'/>
        </ItemTemplate>
        <ControlStyle CssClass="noPrint"></ControlStyle>
        <FooterStyle CssClass="noPrint"></FooterStyle>
        <HeaderStyle Width="100px" />
        <ItemStyle Width="10%"  />
      </asp:TemplateField>--%>
                            </Columns>
                            <EmptyDataTemplate>
                                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                    No Remarks Given.
                                </div>
                            </EmptyDataTemplate>
                            <HeaderStyle Font-Bold="True" />
                            <PagerStyle CssClass="paging" />
                        </asp:GridView>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Token No.
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTokenId" runat="server" Text="Label"></asp:Label></div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            Applicant Name</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblApplicantName" runat="server" Text="Label"></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Status
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblStatus" runat="server" Text="Label"></asp:Label>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            Apply Date and Time
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblAppdt" runat="server" Text="Label"></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Date
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group" style="width: 150px">
                                <asp:TextBox ID="txtActiondt" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                </span>
                            </div>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">
                            Email Id
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblmailId" runat="server" Text="Label"></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Subject
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblSub" runat="server" Text="Label"></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                            Status</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlSts" runat="server" Width="150px" OnSelectedIndexChanged="ddlSts_SelectedIndexChanged"
                                AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <%--<div class="form-group">
              <label class="col-lg-2 col-sm-3 control-label no-padding-right"> </label>
              <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>  </div>
              <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right">  </label>
              <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>  </div>
              <div class="clearfix"></div>
            </div>
            <div class="form-group">
              <label class="col-lg-2 col-sm-3 control-label no-padding-right"> </label>
              <div class="col-lg-5 col-sm-8"> <span class="colon">:</span>  </div>
              <div class="clearfix"></div>
            </div>
            <div class="form-group">
              <label class="col-lg-2 col-sm-3 control-label no-padding-right">Status </label>
              <div class="col-lg-2 col-sm-3"> <span class="colon">:</span>  </div>
             
              <div class="clearfix"></div>
            </div>--%>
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
                            Information
                        </label>
                        <div class="col-lg-6 col-sm-9">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtActionInfo" runat="server" CssClass="form-control" MaxLength="500"
                                onkeyup="return textedit(txtAddress);" Rows="3" TextMode="MultiLine"></asp:TextBox>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span>
                            </div>
                            <%--<asp:TextBox class="form-control" ID="txtActionInfo" runat="server" TextMode="MultiLine"
                                TabIndex="12"></asp:TextBox>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                            <asp:HiddenField ID="HiddenField6" runat="server" />--%>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-3 control-label no-padding-right">
                            Reference Document</label>
                        <div class="col-lg-6 col-sm-8">
                            <span class="colon">:</span>
                            <asp:FileUpload ID="FileuploadRefDocu" runat="server" />
                            <br />
                            <asp:Label ID="Label1" runat="server" ForeColor="Red" Text="Size limit is 15MB. Only jpeg,png,jpg,docx,doc,pdf files allowed"></asp:Label></div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-3 col-lg-offset-2 col-sm-offset-3">
                            <asp:Button ID="btnSub" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                OnClick="btnSub_Click" />
                            <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-danger btn-sm" OnClick="btnCancel_Click"
                                Text="Cancel" />
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                </div>
            </div>
            <asp:HiddenField ID="hdnPIOtype" runat="server" Value="0" />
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

            $('#tdescalate').hide();
            $('#tdescalatecolon').hide();

            $('#btnSub').show();

        });

        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });



            $('#mainContent_btnSub').on('click', function () {

                if (!ValidateDropdown('mainContent_ddlSts', 'Status')) {

                    return false;
                };



                if ($('#mainContent_ddlSts :selected').text() == 'InProgress') {

                    alert("Select the status except Inprogress!");
                    $('#mainContent_ddlSts').focus();
                    return false;

                }



                if ($("#mainContent_ddlfrwrded").length != 0) {

                    if (!ValidateDropdown('mainContent_ddlfrwrded', 'Forwarded To')) {//mainContent_ddlSts
                        return false;
                    };
                }

                if (!BlankTextBox('mainContent_txtActionInfo', 'Information')) {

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




        function pageLoad() {


            $("#mainContent_txtActionInfo").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtActionInfo'), 500, 'Span2');

            $('.viewDetail').click(function () {


                var location_detl_hdr = 'View details';
                var location_detl_body_cnt = 'FeedbackDetail.aspx';
                var frm_hit = 100;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';

                openPageModal(location_detl_hdr, location_detl_body_cnt + '?TokenId=' + $(this).parent().find('input:hidden[name$="hdnFeedback"]').val(), location_detl_ftr, frm_hit);
            });

        }

        // For checking max length (controlId, CharacterLimit, SpanId)

        $("#mainContent_fuploadDocu").change(function (e) {
            {
                if (!IsCheckFile('mainContent_FileuploadRefDocu', 'Invalid file types. Upload only ', 'jpeg,png,jpg,pdf,doc,docx')) {
                    return false;

                };
                if (!chkFileSize('mainContent_FileuploadRefDocu', 1024, 15, 2)) {
                    return false;
                };
            }
        });
        //=============================function to check file size=================================
        function chkFileSize(id, sizeInKb, sizeInMb, type) {
            var message = '';
            if (type == 1) {
                message = 'File size exceeds ' + sizeInKb + 'KB.';
            }
            else {
                message = 'File size exceeds ' + sizeInMb + 'MB.';
            }
            var fileSize_inKB = Math.round(($("#" + id)[0].files[0].size / 1024));
            if (fileSize_inKB > sizeInKb) {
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

    </script>
</asp:Content>
