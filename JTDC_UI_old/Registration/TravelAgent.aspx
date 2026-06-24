<%@ Page Title="" Language="C#" MasterPageFile="~/Registration/Registration.master"
    AutoEventWireup="true" CodeFile="TravelAgent.aspx.cs" Inherits="TravelAgent" %>
<%@ Register Src="~/Registration/DistrictDropDown.ascx" TagPrefix="uc1" TagName="DistrictDropDown" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .empty {
            border: 1px solid red;
        }

        #scrollMe {
            height: 150px;
            background-color: yellow;
            overflow: inherit !important;
            padding: 20px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="main-slider-in" class="no-inner-banner noprint">
        <img src="../Registration/images/TravelAgent.jpg" alt="Travel Agent" class="slider-img">
    </div>

    <div class="inner-content">
        <div class="topdiv">
            <div class="container" style="min-height: 55px;">
                <div class="alert alert-danger" id="forDuplicate" style="display: none;"></div>
                <div class="clearfix"></div>
                <!-- <a class="btn btn-success btn-sm pull-right trackStatus" href="#" title="Track your Status">Track your Status</a>  -->
                <div class="mandatory" id="indicate" style="margin-right: 15px;">
                    <img src="../Registration/images/indicates.gif" align="absmiddle">(*) indicates mandatory field
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Travel Agent Details</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border box-collection">
                        <div class="form-group">
                            <label class="col-sm-6">Whether affiliated / registered / recognized with Ministry of Tourism, Govt. of India
                                <br />
                                (if Yes details thereof)</label>
                            <div class="col-sm-2">
                                <label class="checkbox-inline">
                                    <input type="radio" name="chkAffliated" value="Yes" />Yes
                                </label>
                                <label class="checkbox-inline">
                                    <input type="radio" name="chkAffliated" checked value="No" />No
                                </label>
                            </div>
                            <div class="col-sm-3">
                                <input type="file" style="display: none;" id="fuAffilation" value="Affilated with Govt. of India" caption="Affiliation Govt.of India" name="fileUploads" class="form-control" tabindex="52">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">Name of Travel Agent Unit<sup class="requirred">*</sup></label>
                            <div class="col-sm-6">
                                <input name="txtName" type="text" id="txtName" class="form-control" tabindex="22" value="" maxlength="200" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Location<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <uc1:DistrictDropDown runat="server" ID="DistrictDropDown" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">Mobile No<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <input type="text" id="txtMobileNo" class="form-control" maxlength="10" tabindex="26" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Email<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input name="txtEmail" type="text" maxlength="100" id="txtEmail" class="form-control" tabindex="29" value="" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Tel.No</label>
                            <div class="col-sm-2">
                                <input name="txtLandLineNo" type="text" id="txtLandLineNo" class="form-control" maxlength="30" tabindex="26" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">Fax</label>
                            <div class="col-sm-2">
                                <input name="txtFaxNo" type="text" id="txtFaxNo" class="form-control" tabindex="28" maxlength="20" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Address<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <textarea rows="3" cols="3" id="txtAddress" class="form-control" maxlength="500" autocomplete="off"></textarea>

                            </div>

                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">Standard of Office</label>
                            <div class="col-sm-2">
                                <input type="file" value="Standard of Office" caption="Standard of Office" name="fileUploads" class="form-control" tabindex="52">
                            </div>
                            <label class="col-sm-1">Size</label>
                            <div class="col-sm-2">
                                <input name="txtSize" type="text" id="txtSize" class="form-control" tabindex="28" maxlength="8" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Details of the Office Premises</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-2">Office Area (sq.ft)<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <input type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtAreaSqUnit" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-2">Location Area<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <label class="checkbox-inline">
                                        <input type="radio" name="chkOfficeLocationArea" value="Commercial" />Commercial
                                    </label>
                                    <label class="checkbox-inline">
                                        <input type="radio" name="chkOfficeLocationArea" value="Residential" />Residential
                                    </label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-2">Reception Area (sq.mtrs)<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <input type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtOfficeReceptionArea" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-2">Toilet Facility<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <label class="checkbox-inline">
                                        <input type="radio" value="Yes" name="chkOfficeToiletFacility" />Yes
                                    </label>
                                    <label class="checkbox-inline">
                                        <input type="radio" value="No" name="chkOfficeToiletFacility" tabindex="29" />No
                                    </label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Company / Firm Details</h4>
                    <div class="clearfix "></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="form-group">
                            <label class="col-sm-1">Name<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input type="text" id="txtCompanyFirmName" maxlength="100" class="form-control" tabindex="29" value="" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Reg No.<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input name="txtRegistrationNoFirm" type="text" id="txtRegistrationNoFirm" maxlength="50" class="form-control" tabindex="29" value="" autocomplete="off">
                            </div>
                            <label class="col-sm-1">GST No.<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <input name="txtGSTFirm" type="text" id="txtGSTFirm" class="form-control"
                                    tabindex="33" maxlength="20" value="" autocomplete="off">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-1">Pan Card No.<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input name="txtPanCardFirm" id="txtPanCardFirm" maxlength="20" tabindex="34" class="form-control" />

                                <%--<small> (Maximum&nbsp; <span id="lblChar" style="color:Red;">500</span> &nbsp; characters allowed) </small>--%>
                            </div>
                            
                        </div>
                    </div>
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Partner / Owner / Director Details</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="form-group">
                            <label class="col-sm-1">Name<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input type="text" id="txtOwnerName" maxlength="100" class="form-control" tabindex="29" value="" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Pan No<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input type="text" id="txtOwnerPanNo" maxlength="20" class="form-control" tabindex="29" value="" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Email<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input name="txtOwnerEmail" id="txtOwnerEmail" tabindex="34" class="form-control" />

                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-1">Mobile No<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input name="txtOwnerMobNo" maxlength="10" id="txtOwnerMobNo" tabindex="35" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" />
                            </div>
                            <label class="col-sm-1">Permanent Address<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <textarea rows="3" cols="3" name="txtOwnerPermanentAdd" id="txtOwnerPermanentAdd" class="form-control"
                                    tabindex="33" maxlength="200"></textarea>

                            </div>
                            <label class="col-sm-1">Current Address<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <textarea rows="3" cols="3" name="txtCurrentAdd" id="txtCurrentAdd" class="form-control"
                                    tabindex="33" maxlength="200"></textarea>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <div class="row">
                        <div class="form-group">
                            <label class="col-sm-3">
                                Date of Starting of Travel Trade. Unit 
                                <br />
                                (For Old Units)<sup class="requirred">*</sup>
                            </label>
                            <div class="col-sm-2">
                                <div class="input-group" style="width: 100%">
                                    <input name="txtStartDate" type="text" id="txtStartDate" class="form-control date-picker" data-date-format="dd-M-yyyy" readonly="readonly">
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="form-group">
                            <label class="col-sm-3">Details of Activities Undertaken<sup class="requirred">*</sup></label>
                            <div class="col-sm-6">
                                <select id="ddlFacilities" class="ddlFacilities" multiple="multiple" required="required" name="ddlFacilities[]">
                                    <option value="Travel Management">Travel Management</option>
                                    <option value=" Site Seeing">Site Seeing</option>
                                    <option value="Hotel Booking">Hotel Booking</option>
                                    <option value="Adventurous Activities">Adventurous Activities</option>
                                    <option value="Any Other Activities">Any Other Activities</option>
                                </select>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="form-group">
                            <div class="col-sm-3">
                                Statutory Position of Office Premises
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <label class="checkbox-inline">
                                <input type="radio" value="Ownership" name="chkStatutoryPos" />Ownership
                            </label>
                            <label class="checkbox-inline">
                                <input type="radio" value="Lease" name="chkStatutoryPos" tabindex="29" />Lease
                            </label>
                            <label class="checkbox-inline">
                                <input type="radio" value="Rented" name="chkStatutoryPos" tabindex="29" />Rented
                            </label>
                            <label class="checkbox-inline">
                                <input type="radio" value="Partnership" name="chkStatutoryPos" tabindex="29" />Partnership
                            </label>
                            <label class="checkbox-inline">
                                <input type="radio" value="Other" name="chkStatutoryPos" tabindex="29" />Other
                            </label>
                        </div>
                    </div>
                </div>
                <%-- <input name="txtStartDate" id="txtStartDate"
                                    tabindex="34" class="form-control" />--%>
            </div>
        <div class="clearfix marginb-10"></div>
        <div class="box-section pd-15">
            <h4 class="margntop0 pull-left">Other Details</h4>
            <div class="clearfix "></div>
            <div class="form-horizontal well well-sm custom_color no-border">
                <div class="form-group">
                    <label class="col-sm-5">Details of the participation of the local community in employment generation</label>
                    <div class="col-sm-6">
                        <input id="txtLocalParticipation" tabindex="34" class="form-control" />
                    </div>
                </div>
            </div>
        </div>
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
                                    <th width="300">Document Upload <span style="color: Red;">( Upload Only doc,docx or PDF files Size limit is 100 KB)</span></th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>Details of Insurance<span class="viewMandatory">*</span></td>
                                    <td>
                                        <input type="file" name="fileUploads" value="Details of Insurance" caption="Details of Insurance" class="form-control" tabindex="46">
                                    </td>
                                </tr>
                                <tr>
                                    <td>Details of Activity-Wise Rates Charged (Enclose Tariff Cards)<span class="viewMandatory">*</span></td>
                                    <td>
                                        <input type="file" name="fileUploads" value="Activity-Wise Rates Charged" caption="Details of Activity-Wise Rates Charged" class="form-control" tabindex="46">
                                    </td>
                                </tr>
                                <tr>
                                    <td>Name of Bank(Enclose concerned letter from the bank)<span class="viewMandatory">*</span></td>
                                    <td>
                                        <input type="file" name="fileUploads" value="Concered Letter" caption="Name of Bank(Enclose concerned letter from the bank)" class="form-control" tabindex="46">
                                    </td>
                                </tr>
                                <tr>
                                    <td>Audited Balance Sheet<span class="viewMandatory">*</span></td>
                                    <td>
                                        <input type="file" name="fileUploads" value="Audited Balance Sheet" caption="Audited Balance Sheet" class="form-control" tabindex="46">
                                    </td>
                                </tr>
                                <tr>
                                    <td>Profit & Loss<span class="viewMandatory">*</span></td>
                                    <td>
                                        <input type="file" name="fileUploads" value="Profit Loss" caption="Copy of Profit & Loss" class="form-control" tabindex="46">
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
        <div class="clearfix"></div>
        <div class="form-horizontal well well-sm custom_color no-border">
            <div class="form-group">
                <div class="checkbox">
                    <h5 class="declaration">
                        <input id="accept" name="accept" type="checkbox" value="y" />
                        I/We hereby declare that all the aforementioned information is true and correct to the
best of my/our knowledge and I/We are completely aware of the fact that under any
circumstances if any of the aforesaid information is found to be false / incorrect, my / our
registration can be canceled/rejected.
Thus, we request you to kindly register my/our said Travel Trade related Unit under
the Jharkhand Tourist Trade & Registration Rules, 2020.
                                    <br />
                        The Certification Fee will be Rs.3000/- for Registration only.
                    </h5>
                </div>
            </div>
        </div>
        <div class="form-horizontal" style="text-align: center;">
            <div class="form-group">
                <div style="padding-top: 10px;">
                    <input type="button" name="btnSubmit" foldername="TravelAgentFiles" style="display: none;" value="Submit" id="btnSubmit" tabindex="59" class="btn btn-success btn-sm">
                    <input type="button" name="btnReset" value="Reset" id="btnReset" tabindex="60" class="btn btn-danger btn-sm" onclick="resetModal()">
                </div>
            </div>
        </div>
    </div>
    </div>
    <style>
        #stop-scrolling {
            height: 100% !important;
            overflow: hidden !important;
        }

        .preloader {
            position: absolute;
            top: 0;
            left: 0;
            bottom: 0;
            right: 0;
            width: 100%;
            height: 100vh;
            z-index: 99999999;
            background-image: URL('../img/waiting.gif'); /* your icon gif file path */
            background-repeat: no-repeat;
            background-color: #FFF;
            background-position: center;
        }
    </style>
    <link rel="stylesheet" href="../Registration/css/jquery-ui.css">
    <script src="../Registration/js/jquery-ui.js"></script>
    <link rel="stylesheet" href="../Registration/css/popup-multiselect.min.css" />
    <script src="../Registration/js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="../Registration/css/bootstrap-multiselect.min.css" type="text/css">
    <script type="text/javascript" src="../Registration/js/popup-multiselect.min.js"></script>
    <link rel="stylesheet" type="text/css" href="../Registration/css/daterangepicker.css" />
    <script>
        $("input[name='chkAffliated']").click(function () {

            if ($("input[name='chkAffliated']:checked").val() === 'Yes') {
                $('#fuAffilation').css('display', 'block');
            }
            else {
                $('#fuAffilation').css('display', 'none');
            }
        });

        function validateForm() {
            let isSuccess = true;
            if (!BlankTextBox('txtName', 'Travel Agent Name')) {
                isSuccess = false;
            }
            else if (!ValidateDropdown('ddlDistrict', 'Location')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtMobileNo', 'Mobile No')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtEmail', 'Email')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtAddress', 'Address')) {
                isSuccess = false;
            }
            //Company / Firm Details

            else if (!BlankTextBox('txtCompanyFirmName', 'Company/Firm  Name')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtRegistrationNoFirm', 'Registration No of Company/Firm')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtGSTFirm', 'GST No Company/Firm')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtPanCardFirm ', 'Pan Card Company/Firm')) {
                isSuccess = false;
            }
            //Details of the Office Premises
            
            else if (!BlankTextBox('txtOfficeReceptionArea', 'Office Reception Area')) {
                isSuccess = false;
            }
            else if(!$('input[name=chkOfficeToiletFacility]').is(':checked'))
            {
                sweetReqAlert('Whether has Toilet Facility(Yes/No)?', $(this));
                isSuccess = false;
            }
            else if (!BlankTextBox('txtAreaSqUnit', 'Office Area')) {
                isSuccess = false;
            }
            else if (!$('input[name=chkOfficeLocationArea]').is(':checked')) {
                sweetReqAlert('Location Area is Commercial/Residential?', $(this));
                isSuccess = false;
            }
           
            else if (!BlankTextBox('txtOwnerName', 'Owner Name')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerPanNo', 'Owner Pan No')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerEmail', 'Owner Email')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerMobNo', 'Owner Contact No')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerPermanentAdd', 'Owner Permanent Address')) {
                isSuccess = false;
            }
           
            else if (!BlankTextBox('txtCurrentAdd', 'Owner Current Address')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtStartDate', 'Date of Starting of Travel Trade. Unit')) {
                isSuccess = false;
            }
            else if (!$('input[name=chkStatutoryPos]').is(':checked')) {
                sweetReqAlert('Select Statutory Position of Office Premises', $(this));
                isSuccess = false;
            }
           
            else {
                if (isSuccess) {
                    $("input[type='file']").each(function () {
                        if ($(this).is(':visible')) {
                            if ($(this).val() == '') {
                                sweetReqAlert($(this).attr('caption') + ' document is required', $(this));
                                isSuccess = false;
                                return false;
                            }
                        }

                    });
                }
            }
            return isSuccess;
        }

    </script>

    <script>
       
        function SaveProperty(Documents) {
            let InputParams = {
                bIsAffilated: $('#chkAffliated').is(':checked'),
                stName: $('#txtName').val(),
                stLocation: $('#ddlDistrict :selected').val(),
                stFax: $('#txtFaxNo').val(),
                stMobileNo: $('#txtMobileNo').val(),
                stLandLineNo: $('#txtLandLineNo').val(),
                stAddress: $('#txtAddress').val(),
                stEmail: $('#txtEmail').val(),
                //Company / Firm Details
                stNameFirm: $('#txtCompanyFirmName').val(),
                stRegNoFirm: $('#txtRegistrationNoFirm').val(),
                stGstNoFirm: $('#txtGSTFirm').val(),
                stPanNoFirm: $('#txtPanCardFirm').val(),
                //Details of the Office Premises
                inAreaSqUnit: $('#txtAreaSqUnit').val(),
                stOfficeLocationArea: $('input[name=chkOfficeLocationArea]:checked').val(),
                inOfficeReceptionArea: $('#txtOfficeReceptionArea').val(),
                bIsOfficeToiletFacility: $('input[name=chkOfficeToiletFacility]').is(':checked'),
                //Partner / Owner /Director Details
                stNameOwner: $('#txtOwnerName').val(),
                stPanNoOwner: $('#txtOwnerPanNo').val(),
                stFaxOwner: $('#txtOwnerFax').val(),
                stPermantAddOwner: $('#txtOwnerPermanentAdd').val(),
                stCurrentAddOwner: $('#txtCurrentAdd').val(),
                stEmailOwner: $('#txtOwnerEmail').val(),
                stMobileNoOwner: $('#txtOwnerMobNo').val(),

                dtStartDateUnit: $('#txtStartDate').val(),
                stActivities: $('#ddlFacilities :selected').map((_, e) => e.value).get().toString(),
                stStatutoryPos: $("input[name='chkStatutoryPos']:checked").val(),
                stLocalParticipation: $('#txtLocalParticipation').val(),

                stApplicationType: "TravelAgent",
                stAppPrefix: "TA",
                stFolderName: "TravelAgentFiles",
                dcAppFee: 3000.00
                //Company / Firm Details

            };
            //let loDoc = JSON.stringify({ Documents });
            InputParams =
                {
                    "Applications": InputParams,
                    "Documents": Documents
                };
            let loPostedData = JSON.stringify({ 'foRegistration': InputParams });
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
                            sweetErrorAlert('Please try again');
                        }
                    }
                    else {
                        sweetErrorAlert('Please try again');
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
</asp:Content>

