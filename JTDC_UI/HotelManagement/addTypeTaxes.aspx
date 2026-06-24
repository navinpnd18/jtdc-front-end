<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addTypeTaxes, App_Web_addtypetaxes.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="srvc_hdr_nav pull-right">
        <a href="viewRoomType.aspx" class="btn btn-info btn-sm">Room Type</a> <a href="viewFacilityMaster.aspx"
            class="btn btn-info btn-sm">Facility Master</a> <a href="viewItemCategory.aspx" class="btn btn-info btn-sm">
                Item Category</a> <a href="viewItemSubCategory.aspx" class="btn btn-info btn-sm">Item
                    Sub Category</a> <a href="viewItemMaster.aspx" class="btn btn-info btn-sm">Item Master</a>
        <a href="javascript:void(0);" class="btn btn-info btn-sm active">Type of Taxes</a>
        <a href="veiwCancellationCharge.aspx" class="btn btn-info btn-sm">Cancellation Charge</a>
    </div>
    <div class="clearfix">
    </div>
    <!-- PAGE CONTENT BEGINS -->
    <div class="top_tab_container">
        <a href="#" class="btn btn-info active">Add</a> <a href="viewTypeTaxes.aspx" class="btn btn-info">
            View</a>
    </div>
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-lg-1 col-sm-2">
                        Tax Type</label>
                    <div class="col-md-4 col-sm-6">
                        <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"></asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-1 col-sm-2">
                        Tax Rate (in %)</label>
                    <div class="col-md-4 col-sm-6">
                        <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server"></asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-lg-1 col-sm-2">
                        Description</label>
                    <div class="col-md-4 col-sm-6">
                        <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                            Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                        <span class="requireed">*</span> (Maximum&nbsp;
                        <asp:Label ID="lblchar" runat="server" Text="500" ForeColor="Red"></asp:Label>
                        &nbsp; characters allowed)
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-6 col-md-offset-1 col-sm-offset-2">
                        <asp:Button ID="Submit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                        <asp:Button ID="Reset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
