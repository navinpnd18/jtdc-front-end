<%@ Page Title="" MaintainScrollPositionOnPostback="true" Language="C#" MasterPageFile="~/Registration/Registration.master" AutoEventWireup="true" CodeFile="~/Registration/Tourism.aspx.cs" Inherits="Registration_Tourism" %>

<%@ Register Src="~/Registration/DistrictDropDown.ascx" TagPrefix="uc1" TagName="DistrictDropDown" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .empty {
            border: 1px solid red;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="main-slider-in" class="no-inner-banner noprint">
        <img src="../Registration/images/BoatOperator.jpg" alt="Boat Operator" class="slider-img">
    </div>
    <div class="inner-content">
        <div class="topdiv">
            <div class="container" style="min-height: 55px;">
                <div class="clearfix"></div>
                <!-- <a class="btn btn-success btn-sm pull-right trackStatus" href="#" title="Track your Status">Track your Status</a>  -->
                <div class="mandatory" id="indicate" style="margin-right: 15px;">
                    <img src="../Registration/images/indicates.gif" align="absmiddle">(*) indicates mandatory field
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Boat Operator</h4>
                    <div class="clearfix "></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="form-group">
                            <label class="col-sm-1">Name</label>
                            <div class="col-sm-3">
                                <input type="text" id="txtTourGuideName" class="form-control" tabindex="22" value="" maxlength="200" autocomplete="off">
                            </div>
                            <label class="col-sm-2">Date of Birth<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <div class="input-group" style="width: 100%">
                                    <input type="text" id="txtDOB" class="form-control date-picker" data-date-format="dd-M-yyyy" readonly="readonly">
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>

                                </div>

                            </div>
                            <label class="col-sm-1">Aadhar<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input type="text" id="txtAadhar" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="22" value="" maxlength="12" autocomplete="off">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-1">Mobile No<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input type="text" id="txtMobileNo" class="form-control" maxlength="10" tabindex="26" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                            </div>
                            <label class="col-sm-2">Pan Card No<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <input type="text" maxlength="10" id="txtPanCardNo" class="form-control" tabindex="29" value="" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Email<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input name="txtEmail" type="text" maxlength="100" id="txtEmail" class="form-control" tabindex="29" value="" autocomplete="off">
                            </div>

                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">Whether Own Boats or Rented<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <label class="checkbox-inline">
                                    <input type="radio" value="true" name="chkBoatRented" />Yes
                                </label>
                                <label class="checkbox-inline">
                                    <input type="radio" value="false" name="chkBoatRented" tabindex="29" />No
                                </label>
                            </div>
                            <label class="col-sm-2">Type of Activities<sup class="requirred">*</sup></label>
                            <div class="col-sm-6">
                                <select id="ddlFacilities1" class="ddlFacilities" multiple="multiple" required="required" name="ddlFacilities[]">
                                    <option value="Kayaking">Kayaking</option>
                                    <option value="Speed Boating">Speed Boating</option>
                                    <option value="Yachting">Yachting</option>
                                    <option value="Sailing">Sailing</option>
                                    <option value="Jetski Boating">Jet-ski Boating</option>
                                    <option value="Any other activities">Any other activities</option>
                                </select>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-3">
                                Name of tourist areas for which registration is applied<sup class="requirred">*</sup></label>
                            <div class="col-sm-6">
                                <input type="text" id="txtAppliedArea"
                                    class="form-control" maxlength="200" tabindex="26" value="" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Location<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <uc1:DistrictDropDown runat="server" ID="DistrictDropDown" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-1">Permanent Address<sup class="requirred">*</sup></label>
                            <div class="col-sm-4">
                                <textarea rows="3" cols="3" id="txtPermantAddress" class="form-control" tabindex="33" maxlength="200"></textarea>

                            </div>
                            <label class="col-sm-1">Current Address<sup class="requirred">*</sup></label>
                            <div class="col-sm-4">
                                <textarea rows="3" cols="3" id="txtCurrentAddress" class="form-control" tabindex="33" maxlength="200"></textarea>

                            </div>
                        </div>
                        <div class="form-group">
                            <h4 class="margntop0 pull-left" style="margin-left: 20px;">Language Known(s)</h4>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">Hindi</label>
                            <div class="col-sm-3">
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkhinRead" value="Read" />Read
                                </label>
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkhinWrite" value="Write" />Write
                                </label>
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkhinSpeak" value="Speak" />Speak
                                </label>


                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">English</label>
                            <div class="col-sm-3">
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkengRead" value="Read" />Read
                                </label>
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkengWrite" value="Write" />Write
                                </label>
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkengSpeak" value="Speak" />Speak
                                </label>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-2">
                                <input type="text" class="form-control" id="txtOtherLang1" placeholder="Other Language 1" />
                            </div>
                            <div class="col-sm-3">
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkol1Read" name="chkOfficeLocationArea" value="Read" />Read
                                </label>
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkol1Write" value="Write" />Write
                                </label>
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkol1Speak" value="Speak" />Speak
                                </label>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-2">
                                <input type="text" class="form-control" id="txtOtherLang2"
                                    placeholder="Other Language 2" />
                            </div>
                            <div class="col-sm-3">
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkol2Read" value="Read" />Read
                                </label>
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkol2Write" value="Write" />Write
                                </label>
                                <label class="checkbox-inline">
                                    <input type="checkbox" id="chkol2Speak" value="Speak" />Speak
                                </label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="clearfix"></div>
                <div class="clearfix marginb-10"></div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Documents Required</h4>
                    <div class="clearfix "></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="form-horizontal">
                            <div class="table-responsive">
                                <table class="table table-striped table-bordered table-hover">
                                    <thead>
                                        <tr>
                                            <th width="500">Document Type</th>
                                            <th width="300">Document Upload <span style="color: Red;">( Upload Only doc,docx or PDF files Size limit is 1 MB)</span></th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td>Last Education qualification<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads"  value="Last Edu Qulification" caption="Last Education qualification" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Aadhar Card<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Aadhar Card"  caption="Aadhar Card" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>PAN Card<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="PANCard" caption="PAN Card" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Details of Training Certificate<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Training Certificate"
                                                    caption="Details of Training Certificate" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Details of Experience in boat operation of sailor<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Experience Certificate in Boat"
                                                    caption="Details of Experience in boat operation of sailor" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Details of boats available<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Details of Boats" caption="Details of boats available" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Registration and license details of boats under Jharkhand Boat Rules, 2014<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="License Details" caption="Registration and license details of boats under Jharkhand Boat Rules, 2014" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Current Address (With Address Proof)<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Current Address(With Address Proof)" caption="Permanent Address (Residential Certificate)" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Permanent Address (Residential Certificate)<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Permanent Address(Residential Certificate)" caption="Permanent Address (Residential Certificate)" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix marginb-10"></div>
                <h4 class="margntop0 pull-left">Declaration</h4>
                <div class="clearfix "></div>
                <div class="form-horizontal well well-sm custom_color no-border">
                    <div class="form-group">
                        <div class="col-md-12">
                            <div class="checkbox">
                                <h5 class="declaration">
                                    <input id="accept" name="accept" type="checkbox" value="Y" />
                                    I/We hereby declare that all the aforementioned information is true and correct to the
best of my/our knowledge and I/We are completely aware of the fact that under any
circumstances if any of the aforesaid information is found to be false / incorrect, my / our
registration can be cancelled/rejected.
Thus, we request you to kindly register me as a Boat Operator under the Jharkhand
Tourist Trade & Registration Rules, 2020.
                                    <br />The Certification Fee will be Rs.900/- for Registration only.
                                </h5>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="form-horizontal" style="text-align: center;">
                    <div class="form-group">
                        <div style="padding-top: 10px;">
                            <input type="button" name="btnSubmit" foldername="BoatOpertorFiles" style="display: none;" value="Submit" id="btnSubmit" tabindex="59" class="btn btn-success btn-sm">
                            <input type="button" name="btnReset" value="Reset" id="btnReset" tabindex="60" class="btn btn-danger btn-sm" >
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>

        function validateForm() {
            let isSuccess = true;
            if (!BlankTextBox('txtTourGuideName', 'Boat Operator Name')) {
                isSuccess = false;
            }
            else if (!ValidateDropdown('ddlDistrict', 'Location')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtDOB', 'Date of Birth')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtMobileNo', 'Mobile No')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtAadhar', 'Aadhar')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtPanCardNo', 'Pan Card No')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtEmail', 'Email')) {
                isSuccess = false;
            }
            else if ($('input[name="chkBoatRented"]:checked').val() === undefined) {
                sweetAlert('Please select whether own boats or rented');
                isSuccess = false;
            }
            else if (!BlankTextBox('txtAppliedArea', 'Name of tourist areas for which registration is applied')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtPermantAddress', 'Permanent Address')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtCurrentAddress', 'Current Address')) {
                isSuccess = false;
            }
            else {
                if (isSuccess) {
                    $("input[type='file']").each(function () {
                        if ($(this).val() == '') {
                            sweetReqAlert($(this).attr('caption') + ' Document is required! ',$(this));
                            isSuccess = false;
                            return false;
                        }
                    });
                }
            }
            return isSuccess;
        }

        function SaveProperty(Documents) {
            let InputParams = {
                stName: $('#txtTourGuideName').val(),
                stLocation: $('#ddlDistrict :selected').val(),
                dtDOB: $('#txtDOB').val(),
                stAdharCardNo: $('#txtAadhar').val(),
                stPanCardNo: $('#txtPanCardNo').val(),
                stMobileNo: $('#txtMobileNo').val(),
                stEmail: $('#txtEmail').val(),
                bitBoatRented: $('input[name="chkBoatRented"]').val(),
                stAreaApplied: $('#txtAppliedArea').val(),
                stPermantAdd: $('#txtPermantAddress').val(),
                stCurrentAdd: $('#txtCurrentAddress').val(),

                bitHindiSpeak: $('#chkhinSpeak').is(':checked'),
                bitHindiWrite: $('#chkhinWrite').is(':checked'),
                bitHindiRead: $('#chkhinRead').is(':checked'),

                bitEngSpeak: $('#chkengSpeak').is(':checked'),
                bitEngWrite: $('#chkengWrite').is(':checked'),
                bitEngRead: $('#chkhengRead').is(':checked'),

                stOther1Lang: $('#txtOtherLang1').val(),
                bitOther1Speak: $('#chkol1Speak').is(':checked'),
                bitOther1Write: $('#chkol1Write').is(':checked'),
                bitOther1Read: $('#chkol1Read').is(':checked'),

                stOther2Lang: $('#txtOtherLang2').val(),
                bitOther2Speak: $('#chkol2Speak').is(':checked'),
                bitOther2Write: $('#chkol2Write').is(':checked'),
                bitOther2Read: $('#chkol2Read').is(':checked'),
                stActivity: $('#ddlFacilities1 :selected').map((_, e) => e.value).get().toString(),

                stApplicationType: "BoatOperator",
                stAppPrefix: "BO",
                stFolderName:"BoatOperatorFiles",
                dcAppFee:900.00

            };
            InputParams =
                {
                    "Applications": InputParams,
                     Documents
                };
            let loPostedData = JSON.stringify({ 'foRegistration': InputParams });
            //loPostedData = JSON.stringify({ 'foRegistration': InputParams });
            $.ajax({
                type: "POST",
                url: '../Registration/RegService.asmx' + '/' + 'SaveRegistration',
                dataType: "JSON",
                data: loPostedData,
                cache: false,
                processData: false,
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    if (response.d != null && response.d != 'undefined') {
                        let loresult = response.d.split('|');
                        if (loresult[0] == 'S') {
                            $('#btnSubmit').css('display', 'none');
                            Promises('Thank you for registration ! \n\n" Your Application No is ' + loresult[2] + '\n\nPlease keep/note this application no for further references', 'http://jharkhandtourism.gov.in/');
                        }
                        else {
                            sweetErrorAlert('Please try again!');
                        }
                    }
                    else {
                        sweetErrorAlert('Please try again!');
                    }
                },
                beforeSend: function (response) {
                    setLoading(true);
                },
                complete: function (response) {
                    setLoading(false);
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    setLoading(false);
                }
            });
        }
    </script>
    <link rel="stylesheet" href="../Registration/css/jquery-ui.css">
    <script src="../Registration/js/jquery-ui.js"></script>
    <link rel="stylesheet" href="../Registration/css/popup-multiselect.min.css" />
    <script src="../Registration/js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="../Registration/css/bootstrap-multiselect.min.css" type="text/css">
    <script type="text/javascript" src="../Registration/js/popup-multiselect.min.js"></script>
    <link rel="stylesheet" type="text/css" href="../Registration/css/daterangepicker.css" />
</asp:Content>

