<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="addTIC.aspx.cs" Inherits="addTIC" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   
    <script type="text/javascript">
        MasterTitle = "Add TIC";
        indicate = true;
    </script>
    <script>
        //var _validFileFlag;
        //function checkForFileTyp(vfilePath) {
        //    alert(vfilePath);
        //    var vFileName = vfilePath.split('\\').pop();
        //    var vFileNamea = vFileName.split('\\').pop();
        //    var vFileNameb = vFileNamea.split('\\').pop();
        //    alert(vFileNameb);
        //    var vFileExt = vFileNameb.split('.').pop();
          
        //    alert(vFileExt);
        //    if (vFileExt.toUpperCase() == "JPEG" || vFileExt.toUpperCase() == "JPG") {
        //        /_validFileFlag = true;
               
        //    }
        //    else{
                
        //        alert('Please Select valid file');
        //        //_validFileFlag = false;
        //    }

        //}
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="u1" runat="server">
        <%-- <Triggers>
                        <asp:PostBackTrigger ControlID="btnSubmit" />
                        <asp:PostBackTrigger ControlID="btnReset" />
                    </Triggers>--%>
        <ContentTemplate>
            <div class="table-responsive">
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="150">
                                Name of the Office
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <asp:TextBox ID="txtNmOfice" CssClass="form-control" runat="server"></asp:TextBox>
                                <span class="requireed">*</span>
                            </td>
                            <td>
                            </td>
                            <td width="150">
                                Head of the Office
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <asp:DropDownList ID="ddHeadOffice" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="1">JTDC,Ranchi</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Address
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" Rows="3" TextMode="MultiLine"
                                    MaxLength="400"></asp:TextBox>
                            </td>
                            <td>
                            </td>
                            <td width="150">
                                State
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <%--  <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="1">Jharkhand</asp:ListItem>
                                </asp:DropDownList>--%>
                                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="13"
                                    OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span style="margin-top: 20px" class="requireed">*</span>
                            </td>
                        </tr>
                        <tr>
                            <td width="150">
                                City
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <%-- <asp:DropDownList ID="ddlDistrct" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">Khurda</asp:ListItem>
                            <asp:ListItem Value="2">Balasore</asp:ListItem>
                            <asp:ListItem Value="3">Sundargad</asp:ListItem>
                        </asp:DropDownList>--%>
                                <%-- <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="1">Ghorabandha</asp:ListItem>
                                    <asp:ListItem Value="2">Hazaribagh</asp:ListItem>
                                    <asp:ListItem Value="3">Jamshedpur</asp:ListItem>
                                </asp:DropDownList>--%>
                                <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control" TabIndex="14">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td>
                            </td>
                            <td width="150">
                                Location
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td width="150">
                                Pin
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <asp:TextBox ID="txtPin" CssClass="form-control" runat="server" MaxLength="6"></asp:TextBox>
                                <span class="requireed">*</span>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                    FilterType="Custom, Numbers" TargetControlID="txtPin" ValidChars="-">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                            </td>
                            <td width="150">
                                Contact Person
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <asp:TextBox ID="txtContactPerson" CssClass="form-control" runat="server" MaxLength="100"></asp:TextBox>
                                <span class="requireed">*</span>
                            </td>
                        </tr>
                        <tr>
                            <td width="150">
                                Phone No
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <asp:TextBox ID="txtPhoneNo" MaxLength="15" CssClass="form-control" runat="server"></asp:TextBox>
                                <span class="requireed">*</span>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                    FilterType="Custom, Numbers" TargetControlID="txtPhoneNo" ValidChars="-">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                            </td>
                            <td width="150">
                                Email-Id
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <asp:TextBox ID="txtEmailId" CssClass="form-control" runat="server" MaxLength="50"></asp:TextBox>
                                <span class="requireed">*</span>
                            </td>
                        </tr>
                        <tr>
                            <td width="150">
                                Contact Time From
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <div class="input-group timepicker">
                                    <asp:TextBox ID="txtContTimeFrom" Style="width: 200px; cursor:pointer" runat="server" onkeypress="return false;"
                                        class="form-control input-small timepicker1"></asp:TextBox>
                                    <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                                </div>
                                <span class="requireed">*</span>
                            </td>
                            <%-- <div class="input-group timepicker">
                          <input type="text" ID="txtContTimeFrom" runat="server" class="form-control input-small timepicker1">
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>--%>
                            <td>
                            </td>
                            <td>
                                Contact Time To
                            </td>
                            <td>
                                :
                            </td>
                            <td width="150">
                                <div class="input-group timepicker">
                                    <asp:TextBox ID="txtContTimeTo" CssClass="form-control input-small timepicker1" Style="cursor:pointer" onkeypress="return false;"
                                        runat="server"></asp:TextBox>
                                    <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                                </div>
                                <span class="requireed">*</span>
                            </td>
                            <%--<td width="150">
                        <div class="input-group timepicker">
            <input type="text" ID="txtContTimeTo" runat="server" class="form-control input-small timepicker1">
            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div> <span class="requireed"> *</span>
                    </td>--%>
                        </tr>
                        <tr>
                            <td width="150">
                                Upload Photo
                            </td>
                            <td>
                                :
                            </td>
                            <td width="250">
                                <asp:FileUpload ID="floUploadPhoto" runat="server" CssClass="form-control" accept=".png,.jpg,.jpeg,.gif" onChange="return ValidateFileUpload(this);" />
                                <span style="margin-top: 30px" class="requireed">*</span>
                                <asp:HiddenField ID="hdnfloUploadPhoto" runat="server" />
                                <asp:Label ID="lblPhotoUpld" runat="server" ForeColor="Blue"></asp:Label>
                                <%--<asp:Label ID="Label2" runat="server" Text="( Upload Your File )"//onChange="checkForFileTyp(this.value);"
                            ForeColor="Red"></asp:Label>--%>
                            </td>
                            <td>
                            </td>
                            <td>
                                Descrption
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server" TextMode="MultiLine"
                                    Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                                <span class="requireed">*</span> (Maximum&nbsp;
                                <asp:Label ID="lblDesc" runat="server" Text="400" ForeColor="Red"></asp:Label>
                                &nbsp; characters allowed)
                            </td>
                        </tr>
                        <tr>
                            <td width="150">
                                Mobile No</td>
                            <td>
                                :</td>
                            <td width="250">
                                <asp:TextBox ID="txtmbl" CssClass="form-control" runat="server" MaxLength="10"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3"  runat="server" Enabled="True"
                                    FilterType="Custom, Numbers" TargetControlID="txtmbl" ValidChars="-">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                        </tr>
                    </table>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="16" OnClick="btnSubmit_Click" />
                        <asp:HiddenField ID="hdnfldSub" runat="server" />
                        <%--<a href="#" data-toggle="modal" data-target="#Div3" class="btn btn-success btn-sm">Submit</a>--%>
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" OnClick="btnReset_Click" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
        </Triggers>
    </asp:UpdatePanel>
    <div class="modal fade" id="Div3" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H2">
                        Acknowledgement</h4>
                </div>
                <div class="modal-body">
                    <%--<div class="addTable" id="printdiv">--%>
                    <div>
                        <h3>
                            Record Saved Succesfully</h3>
                    </div>
                    <div>
                        <h3>
                            Your TIC id is TI091215001</h3>
                    </div>
                    <div>
                        <a href="#" data-toggle="modal" data-target="#Div2" class="btn btn-success btn-sm">View
                            Details</a></div>
                    <%--</div>--%>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="Div2" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H1">
                        TIC Details</h4>
                </div>
                <div class="modal-body">
                    <a href="#" id="hrefPrint" class="btn btn-warning btn-sm pull-right"><span class="glyphicon glyphicon-print">
                    </span></a>
                    <div class="addTable" id="printdiv">
                        <table class="table table-bordered">
                            <tr>
                                <td width="150">
                                    TIC Name
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td>
                                    <asp:Label ID="Label4" runat="server" Text="Delhi"></asp:Label>
                                </td>
                                <td width="150">
                                    Address
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <asp:Label ID="Label5" runat="server" Text="BBSR"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Mobile No.
                                </td>
                                <td align="center">
                                    :
                                </td>
                                <td>
                                    83773477773
                                </td>
                                <td>
                                    Contact Person Name
                                </td>
                                <td align="center">
                                    :
                                </td>
                                <td>
                                    Swasti
                                </td>
                            </tr>
                            <tr>
                                <td width="150">
                                    Bank Name
                                </td>
                                <td width="20" align="center">
                                    :
                                </td>
                                <td>
                                    PNB
                                </td>
                                <td width="150">
                                    Branch Name
                                </td>
                                <td width="20" align="center">
                                    :
                                </td>
                                <td>
                                    Bhubaneswar
                                </td>
                            </tr>
                            <tr>
                                <td width="150">
                                    IFSC Code
                                </td>
                                <td width="20" align="center">
                                    :
                                </td>
                                <td>
                                    6754645
                                </td>
                                <td width="150">
                                    Account No
                                </td>
                                <td width="20" align="center">
                                    :
                                </td>
                                <td>
                                    6457675676
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            var elem = $("#mainContent_lblDesc");
            $("#mainContent_txtDescription").limiter(400, elem);

        });

        function pageLoad() {

            //MyDelay();
            //try { MaintainScroll(); } catch (e) { }

            $('.timepicker1').timepicker({
                minuteStep: 1,
                showSeconds: false,
                showMeridian: true
            }).next().on(ace.click_event, function () {
                $(this).prev().focus();
            });

     

        $("#mainContent_btnSubmit").click(function (e) {


            if (!BlankTextBox('mainContent_txtNmOfice', 'Name of the office')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtNmOfice')) {
                return false;
            };
            //            if (!ValidateDropdown('mainContent_ddHeadOffice', 'Head of the office')) {
            //                return false;
            //            };
            if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                return false;
            };
            //            if (!ValidateDropdown('mainContent_ddlCity', 'City')) {
            //                return false;
            //            };
            //            if (!BlankTextBox('mainContent_txtLocation', 'Location')) {
            //                return false;
            //            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtLocation')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtPin', 'Pin')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtPin')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtContactPerson', 'Contact Person')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtContactPerson')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtPhoneNo', 'Phone Number')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtPhoneNo')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtEmailId', 'Email-Id')) {
                return false;
            };
            if (!ValidateEmail('mainContent_txtEmailId')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtContTimeFrom', 'Contact Time From')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtContTimeFrom')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtContTimeTo', 'Contact Time To')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtContTimeTo')) {
                return false;
            };
            if ($("#mainContent_lblPhotoUpld").text() == "") {
                if ($("#mainContent_floUploadPhoto").val() == "") {

                    alert('Please Upload File');
                    return false;
                }
            };
            if (!BlankTextBox('mainContent_txtDescription', 'Description')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtDescription')) {
                return false;
            };

            if ($("#mainContent_hdnfldSub").val() == "") {
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                if (!confirm('Are you sure you want to Update?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        });

    }  

    </script>
</asp:Content>
