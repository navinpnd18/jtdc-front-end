<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ViewHotelProfile, App_Web_viewhotelprofile.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Register Profile" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Unit Name</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="Label2" runat="server" Text="Radission Blue Hotel"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Contact Person</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="Label3" runat="server" Text="Sandeep Patra"></asp:Label>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Mobile No</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="Label4" runat="server" Text="73488483883"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                        Landline Number</label>
                    <div class="col-sm-1">
                        <span class="colon">:</span>
                        <asp:Label ID="Label432" runat="server" Text="0211"></asp:Label>
                    </div>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:Label ID="Label5" runat="server" Text="23432342"></asp:Label>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtFaxNo">
                        Fax</label>
                    <div class="col-sm-1">
                        <span class="colon">:</span>
                        <asp:Label ID="Label6" runat="server" Text="0928"></asp:Label>
                    </div>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:Label ID="Label7" runat="server" Text="2345345354"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                        Email Id</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="Label8" runat="server" Text="sandeep@gmail.com"></asp:Label>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Address</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="Label9" runat="server" Text="Ranchi"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        State</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="Label10" runat="server" Text="Jharkhand"></asp:Label>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        City</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="Label11" runat="server" Text="Ranchi"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                        PIN</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="Label12" runat="server" Text="732662"></asp:Label>
                    </div>
                </div>
                <h4 class="sml_hdng">
                    Upload Photos</h4>
                <div class="well well-sm custom_color">
                    <div class="table-responsive">
                        <table class="table table-striped table-bordered table-hover">
                            <thead>
                                <tr>
                                    <th>
                                        Download Photo
                                    </th>
                                    <th>
                                        Description
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="LinkButton1" runat="server">Netrahat.jpg</asp:LinkButton>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label13" runat="server" Text="Netrahat"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="LinkButton2" runat="server">Ranchi.jpg</asp:LinkButton>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label14" runat="server" Text="Ranchi"></asp:Label>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
                <h4 class="sml_hdng">
                    Property Information Details</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <div class="col-sm-12">
                            <asp:Label ID="Label1" runat="server" Text="The majority of Radisson-branded hotels are located in the United States. The company's headquarters, as well as the headquarters of the parent organization, Carlson, are located in a suburb of Minneapolis, Minnesota, the city where the first Radisson Hotel was built. The original Radisson Hotel, founded by heiress Edna Dickerson, was opened on December 15, 1909 at 41 South Seventh Street in Minneapolis.[2]"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
