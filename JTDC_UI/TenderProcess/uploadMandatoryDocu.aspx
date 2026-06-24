<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="uploadMandatoryDocu, App_Web_uploadmandatorydocu.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Mandatory Document";

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Tender No.</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" TabIndex="5"
                        Enabled="false">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2">
                    Work No.</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" TabIndex="5"
                        Enabled="false">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                </div>
            </div>
        </div>
    </div>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="10%">
                        SL #
                    </th>
                    <th width="20%">
                        &nbsp;Documents
                    </th>
                    <th width="20%">
                        File Name
                    </th>
                    <th width="70" class="noPrint">
                        &nbsp;
                    </th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>
                        1
                    </td>
                    <td>
                        PAN
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td class="noPrint">
                        <a class="btn btn-xs bigger btn-primary" href="#" title="Request" data-toggle="modal"
                            data-target="#myModalDocuLibrary">Upload from library </a>&nbsp;|&nbsp;<a class="btn btn-xs bigger btn-primary"
                                href="#" title="Request" data-toggle="modal" data-target="#myModaltakeAction">Click
                                here to upload </a>
                    </td>
                </tr>
                <tr>
                    <td>
                        2
                    </td>
                    <td>
                        Experience
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td class="noPrint">
                        <a class="btn btn-xs bigger btn-primary" href="#" title="Request" data-toggle="modal"
                            data-target="#myModalDocuLibrary">Upload from library </a>&nbsp;|&nbsp;<a class="btn btn-xs bigger btn-primary"
                                href="#" title="Request" data-toggle="modal" data-target="#myModaltakeAction">Click
                                here to upload </a>
                    </td>
                </tr>
                <tr>
                    <td>
                        3
                    </td>
                    <td>
                        DL
                    </td>
                    <td>
                        DL_DOC
                    </td>
                    <td class="noPrint">
                        File Uploaded&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;
                        |&nbsp;<a class="btn btn-xs bigger btn-primary" href="#" title="Request" data-toggle="modal">Edit</a>
                        |&nbsp;<a class="btn btn-xs bigger btn-primary" href="#" title="Request" data-toggle="modal">Download</a>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div class="pull-right">
        <ul class="pagination">
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
    <div class="modal fade" id="myModaltakeAction" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H5">
                        Upload Documents</h4>
                </div>
                <div class="modal-body">
                    <div class="addTable">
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
                                            <asp:TextBox ID="TextBox11" CssClass="form-control" runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:FileUpload ID="FileUpload5" CssClass="form-control" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <div class="form-group">
                                                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                                    <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-success btn-sm" TabIndex="16"
                                                        Text="Upload" />
                                                    <asp:Button ID="btnReset" runat="server" CssClass="btn btn-danger btn-sm" TabIndex="17"
                                                        Text="Reset" />
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="myModalDocuLibrary" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H1">
                        Document Library</h4>
                </div>
                <div class="modal-body">
                    <div class="addTable">
                        <div class="text-right">
                            <a href="#">All</a> Results 1 - 7 Of 7</div>
                        <div id="Div2">
                            <table class="table table-striped table-bordered table-hover table-responsive">
                                <thead>
                                    <tr>
                                        <th width="3%" class="noPrint">
                                            <span title="Check All">
                                                <input id="CheckBox1" type="checkbox" name="CheckBox1"></span>
                                        </th>
                                        <th>
                                        </th>
                                        <th width="18%">
                                            Upload File
                                        </th>
                                        <th width="18%">
                                            Sequence No.
                                        </th>
                                        <th width="30%">
                                            Attachment Name
                                        </th>
                                        <th width="20%">
                                            File Group
                                        </th>
                                        <th width="20%">
                                            Description
                                        </th>
                                        <th width="80" class="noPrint">
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <th class="noPrint">
                                            <input id="ctl00" type="checkbox">
                                        </th>
                                        <td>
                                            1
                                        </td>
                                        <td>
                                            Pan card
                                        </td>
                                        <td>
                                            1
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="LinkButton1" runat="server">PAN.jpg</asp:LinkButton>
                                        </td>
                                        <td>
                                            Group 1
                                        </td>
                                        <td>
                                            Ok
                                        </td>
                                        <td class="noPrint">
                                            <asp:Button ID="Button1" runat="server" Text="Detach" class="btn btn-xs bigger btn-primary" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <th class="noPrint">
                                            <input id="Checkbox2" type="checkbox">
                                        </th>
                                        <td>
                                            2
                                        </td>
                                        <td>
                                            Voter Id
                                        </td>
                                        <td>
                                            2
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="LinkButton2" runat="server">VoterId.jpg</asp:LinkButton>
                                        </td>
                                        <td>
                                            Group 2
                                        </td>
                                        <td>
                                            Ok
                                        </td>
                                        <td class="noPrint">
                                            <asp:Button ID="Button2" runat="server" Text="Detach" class="btn btn-xs bigger btn-primary" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <input type="submit" name="ctl02" value="Choose" class="btn btn-danger btn-sm">
                        <div class="pull-right">
                            <ul class="pagination">
                                <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
                                </li>
                                <li class="active"><a href="#">1</a> </li>
                                <li><a href="#">2</a> </li>
                                <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
