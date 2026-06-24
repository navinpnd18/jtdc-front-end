<%@ page language="C#" title="" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="BusInvoiceGenerate" CodeFile="BusInvoiceGenerate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
  <script type="text/javascript">
      MasterTitle = "Generation Invoice";
      printMe = true;
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div id="viewTable">
  <h4 class="margint-35">Booking Details</h4>
  <div class="addTable marginb-25">
    <div class="form-horizontal">
      <div class="form-group">
        <label class="col-lg-2 col-sm-2" for="txtEmailId"> Location From</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-2 col-sm-2 col-sm-offset-1" for="ddlAgentName"> Location To</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblTo" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-2 col-sm-2" for="txtEmailId"> Bus Name</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblBusNm" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-2 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="txtEmailId"> Date Of Journey</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblDateJourny" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-2 col-sm-2" for="txtEmailId"> Departure Time</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="txtDeparture" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-2 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Arrival Time</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="txtArrival" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-2 col-sm-2" for="ddlAgentName"> Seat Nos</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblNoOfPerson" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-2 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Invoice No</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblInvoice" runat="server" Text=" "></asp:Label>
        </div>
      </div>
      <div class="form-group">
        <label class="col-lg-2 col-sm-2" for="ddlAgentName"> Tot.Fare (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblFare" runat="server" Text=" "></asp:Label>
        </div>
        <label class="col-lg-2 col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Ticket No</label>
        <div class="col-lg-3 col-sm-3"> <span class="colon">:</span>
          <asp:Label ID="lblTktNo" runat="server" Text=" "></asp:Label>
        </div>
      </div>
    </div>
  </div>
  <h4>Passenger Details</h4>
  <div class="table-responsive">
    <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive white-bg table-striped"
                    HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" DataKeyNames="BookingId">
      <Columns>
      <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="50px">
        <ItemTemplate> <%#Container.DataItemIndex+1 %> </ItemTemplate>
      </asp:TemplateField>
      <asp:BoundField HeaderText="Title" DataField="Title" HeaderStyle-Width="100px" />
      <asp:BoundField HeaderText="Name" DataField="Name" />
      <asp:BoundField HeaderText="Age" DataField="Age" HeaderStyle-Width="100px" />
      </Columns>
    </asp:GridView>
      <asp:HiddenField ID="hdnMob" runat="server" />
      <asp:HiddenField ID="hdnEmail" runat="server" />
  </div>
  </div>
</asp:Content>
