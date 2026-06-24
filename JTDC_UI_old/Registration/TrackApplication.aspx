<%@ Page Title="" Language="C#" MasterPageFile="~/Registration/Registration.master" AutoEventWireup="true" CodeFile="TrackApplication.aspx.cs" Inherits="Registration_TrackApplication" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style>
        .center-div {
            margin: 0 auto;
            max-width: 700px;
            border-radius: 3px;
        }
        .dshAlert {color: #ff0000;margin-bottom: 15px;padding: 10px 40px;text-align:center;
                    background:url(../Registration/images/invalidIcon.png) no-repeat 15px 12px #f1f1f1; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="main-slider-in" class="no-inner-banner noprint">
        <img src="../Registration/images/TrackApplication.jpg" alt="Boat Operator" class="slider-img">
    </div>
    <div class="inner-content">
        <div class="topdiv">
            <div class="container">
                <div class="center-div">
                    <div class="dshAlert" id="h4status" style="display: none;"></div>
                    <div class="form-group row">
                         <div class="col-md-offset-5 col-md-4">
                    <h4 class="margntop0 pull-left">Track Application Status</h4>
                             </div>
                        </div>
                    <div class="form-group row">
                        <div class="col-md-3 col-md-offset-2">
                            <label for="AppNo" style="float: right;">Application No<sup class="requirred">*</sup></label>
                        </div>
                         <div class="col-md-4">
                            <input type="text" id="txtAppNo" name="AppNo" class="form-control" />
                        </div>
                    </div>
                    <div class="form-group row">
                        <div class="col-md-4 col-md-offset-5">
                            <input type="button" name="btnTrack" style="float: left;" value="Track Status" id="btnTrack" tabindex="59" class="btn btn-success btn-sm">&nbsp;&nbsp;
                                        <input type="button" 
                                            name="btnReset" style="width: 45%;" 
                                            value="Exit" id="btnExit" tabindex="60" 
                                            class="btn btn-danger btn-sm">
                        </div>
                    </div>
                    <div class="form-group row">
                        <div class="col-md-4"></div>
                        <div class="col-md-8">
                            <h4 ></h4>
                        </div>
                    </div>
                    <div class="row" id="divApproved" style="display: none;">
                        <div class="col-md-4"></div>
                        <div class="col-md-6">
                            <div class="card" style="box-shadow: 0 4px 8px 0 rgba(0, 0, 0, 0.2), 0 6px 20px 0 rgba(0, 0, 0, 0.19); background: #fff; border-radius: 10px;">
                                <div class="card-body" style="padding: 20px; text-align: center;">
                                    <div class="logo">
                                        <img src="../registration/images/Dept_of_tourism_E.png" />
                                    </div>
                                    <hr />

                                    <div class="row">
                                        <div class="col-md-6">
                                            <h5>Approved Date:</h5>
                                        </div>
                                        <div class="col-md-1">
                                            <h5 id="h4ApprovedDt"></h5>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <h5>Approved Amount:</h5>
                                        </div>
                                        <div class="col-md-1">
                                            <h5 id="h4ApprovedAmt"></h5>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6"></div>
                                        <div class="col-md-2">
                                            <asp:Button runat="server" OnClick="btnMakePayment_Click" type="button" name="btnMakePayment" Style="float: left;" Text="Pay Now" ID="btnMakePayment" TabIndex="59" CssClass="btn btn-primary btn-sm" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        $('#btnTrack').click(function () {
            $('#divApproved').css('display', 'none');
            $('#h4status').css('display', 'none');
            if (BlankTextBox('txtAppNo', 'Application No')) {
                let loPostedData = JSON.stringify({ 'fsAppNo': $('#txtAppNo').val().trim() });
                $.ajax({
                    type: "POST",
                    url: '../Registration/RegService.asmx' + '/' + 'TrackApplication',
                    dataType: "JSON",
                    data: loPostedData,
                    cache: false,
                    processData: false,
                    contentType: "application/json; charset=utf-8",
                    success: function (response) {
                        if (response.d != null && response.d != 'undefined' && response.d!='') {
                            var loResult = JSON.parse(response.d)
                            if (loResult[0].stStatus != '') {
                                if (loResult[0].stStatus == 'Approved') {
                                    $('#h4status').html("Your Application has been approved. Please make payment!");
                                    $('#divApproved').css('display', 'block');
                                    $('#h4ApprovedDt').html(loResult[0].stDate);
                                    $('.dshAlert').css('background-image', 'none');
                                    $('#h4status').css('color', 'green')
                                    $('#h4ApprovedAmt').html(loResult[0].dcApprovedAmt);

                                }
                                else if (loResult[0].stStatus == 'Rejected') {
                                    $('#h4status').html("Your Application has been rejected due to " + loResult[0].stRemarks);
                                }
                                else if (loResult[0].stStatus == 'APPLIED') {
                                    $('.dshAlert').css('background-image', 'none');
                                    $('#h4status').css('color', 'blue')
                                    $('#h4status').html("Your Application is in progress..");
                                }
                                $('#h4status').css('display', 'block');
                            }
                            else {
                                sweetWarningAlert('Please enter valid Application Number');
                            }
                        }
                        else {
                            sweetErrorAlert('Please enter valid Application Number');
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
            else {
                sweetWarningAlert('Please enter Application No');
            }
        });
    </script>
</asp:Content>

