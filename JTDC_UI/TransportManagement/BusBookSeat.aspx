<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="BusBookSeat" CodeFile="BusBookSeat.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
  <script type="text/javascript" language="javascript">
      MasterTitle = "Book Seat";
      indicate = true;
      backMe = true;
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
<h4> Booking Details</h4>
      <div class="addTable">
        <div class="form-horizontal">
          
          <div class="form-group">
            <label class="col-sm-2" for="txtEmailId"> Location From</label>
            <div class="col-sm-3"> <span class="colon">:</span>
              <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label>
            </div>
            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Location To</label>
            <div class="col-sm-3"> <span class="colon">:</span>
              <asp:Label ID="lblTo" runat="server" Text=" "></asp:Label>
            </div>
          </div>
          <div class="form-group">
            <label class="col-sm-2" for="txtEmailId"> Bus Name</label>
            <div class="col-sm-3"> <span class="colon">:</span>
              <asp:Label ID="lblBusNm" runat="server" Text=" "></asp:Label>
            </div>
            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1" for="txtEmailId"> Date Of Journey</label>
            <div class="col-sm-3"> <span class="colon">:</span>
              <asp:Label ID="lblDateJourny" runat="server" Text=" "></asp:Label>
            </div>
          </div>
          <div class="form-group">
            <label class="col-sm-2" for="txtEmailId"> Departure Time</label>
            <div class="col-sm-3"> <span class="colon">:</span>
              <asp:Label ID="txtDeparture" runat="server" Text=" "></asp:Label>
            </div>
            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Arrival Time</label>
            <div class="col-sm-3"> <span class="colon">:</span>
              <asp:Label ID="txtArrival" runat="server" Text=" "></asp:Label>
            </div>
          </div>
          <div class="form-group">
            <label class="col-sm-2" for="txtEmailId"> Email Id</label>
            <div class="col-sm-3"> <span class="colon">:</span>
               <asp:TextBox ID="txtEmail" runat="server" MaxLength="50"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtEmail"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" @_.">
                            </cc1:FilteredTextBoxExtender>
            </div>
            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Seat Nos</label>
            <div class="col-sm-3"> <span class="colon">:</span>
              <asp:Label ID="lblNoOfPerson" runat="server" Text=" "></asp:Label>
            </div>
          </div>
          <div class="form-group">
            <label class="col-sm-2" for="ddlAgentName"> Mobile</label>
            <div class="col-sm-3"> <span class="colon">:</span>
             <asp:TextBox ID="txtMobile" runat="server" MaxLength="12"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMobile"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </div>
            
            <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1" for="ddlAgentName"> Tot.Fare (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
            <div class="col-lg-4 col-sm-4"> <span class="colon">:</span>
              <table border="0" cellspacing="0" cellpadding="0" class="table table-bordered table-striped">
                <tr>
                  <td> Base Amt.  </td>
                  <td width="5px" align="center"> : </td>
                  <td width="150px" align="right">
                    <asp:Label ID="lblFare" runat="server" Text=" "></asp:Label></td>
                </tr>
                <tr>
                  <td> Discount (<asp:Label ID="lblDiscountPer" runat="server" Text=" "></asp:Label> 
                                        <asp:Label ID="lblDiscountIn" runat="server" Text=" "></asp:Label>
                                        )
                                        </td>
                  <td align="center"> : </td>
                  <td align="right"><asp:Label ID="lblDiscount" runat="server" Text=" "></asp:Label></td>
                </tr>
                <tr>
                  <td> After Discount Amt. </td>
                  <td align="center"> : </td>
                  <td align="right"><asp:Label ID="lblAftrDisAmt" runat="server"></asp:Label></td>
                </tr>
                <tr>
                  <td> Service Tax ( <asp:Label ID="lblTaxValue" runat="server" Text=" "></asp:Label> %) </td>
                  <td align="center"> : </td>
                  <td align="right"><asp:Label ID="lblServiceTax" runat="server"></asp:Label></td>
                </tr>
                <tr>
                  <td> Tot. Payable Amt.  </td>
                  <td align="center"> : </td>
                  <td align="right"><asp:Label ID="lblPaybleAmt" runat="server"></asp:Label></td>
                </tr>
              </table>
            </div>
          </div>
          </div>
          </div>
          <h4> Traveler Details</h4>
          <div class="table-responsive">
            <div class="addTable">
          <table class="table table-bordered table-responsive">
            <thead>
              <tr>
                <th width="165px"> Title </th>
                <th> Name </th>
                <th width="85px"> Age </th>
                <%--<th>
                               Seat No
                            </th>--%>
                <th width="65px"> </th>
              </tr>
            </thead>
            <tbody>
              <tr>
                <td><asp:DropDownList ID="ddlTitle" runat="server" CssClass="form-control" Width="130px">
                    <asp:ListItem Value="0">--Select Title--</asp:ListItem>
                    <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                    <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                    <asp:ListItem Value="Miss">Miss</asp:ListItem>
                  </asp:DropDownList></td>
                <td><asp:TextBox ID="txtName" CssClass="form-control" runat="server" MaxLength="50" Width="300px"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtName"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" @_.">
                                    </cc1:FilteredTextBoxExtender></td>
                <td> <asp:TextBox ID="txtAge" CssClass="form-control" Width="50px" runat="server" MaxLength="3"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtAge"
                                        FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender></td>
                <td colspan="11" align="right"><a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                                    onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus"> </i></a>
                  <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                                    Style="display: none;" OnClick="btnAddmore_Click"/></td>
              </tr>
            </tbody>
          </table>
          <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true"  DataKeyNames="BookingId" OnRowUpdating="grvTarif_RowUpdating">
            <Columns>
            <asp:TemplateField HeaderText="Sl#">
              <ItemTemplate> <%#Container.DataItemIndex+1 %> </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="Title" DataField="Title"/>
            <asp:BoundField HeaderText="Name" DataField="Name"/>
            <asp:BoundField HeaderText="Age" DataField="Age"/>
            <asp:TemplateField HeaderText="Edit">
              <ItemTemplate>
                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </asp:LinkButton>
                <asp:HiddenField ID="hdnAcc" runat="server" Value='<%#Eval("BookingId") %>' />
                <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("Title") %>' />
              </ItemTemplate>
            </asp:TemplateField>
            </Columns>
          </asp:GridView>
          <div class="clearfix"> </div>
          </div>
      
    
  </div>
          <div class="form-group">
            <div class="col-sm-12 text-center" style="padding-top: 10px;">
              <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" 
                                Text="Book" onclick="btnSubmit_Click"
                                 />
              <asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
              <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
              <asp:HiddenField ID="hdnCount" runat="server" Value="0" />
            </div>
          </div>
        <script type="text/javascript" language="javascript">
            $("#mainContent_btnSubmit").click(function (e) {
//                if (!BlankTextBox('mainContent_txtEmail', 'Email-Id')) {
//                    return false;
//                };
//                if (!IsSpecialCharacter1stPalce('mainContent_txtEmail')) {
//                    return false;
//                };
//                var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
//                var res = $("#mainContent_txtEmail").val();
//                if ($.trim(res).length != 0) {
//                    if (!emailReg.test(res)) {
//                        alert('Enter a valid Email-Id');
//                        $('#mainContent_txtEmail').focus();
//                        return false;
//                    }
//                }
//                if (!BlankTextBox('mainContent_txtMobile', 'Mobile')) {
//                    return false;
//                };
//                if (!IsSpecialCharacter1stPalce('mainContent_txtMobile')) {
//                    return false;
//                };
//                if (!MinimumLengthValidation('mainContent_txtMobile', 10)) {
//                    return false;
//                }
//                var chkMbl = /^[789]\d{9}$/;
//                if ($('#mainContent_txtMobile').val().trim() != '') {
//                    if (!chkMbl.test($('#mainContent_txtMobile').val().trim())) {
//                        alert("Please enter valid Mobile Number !");
//                        $("#mainContent_txtMobile").focus();
//                        return false;
//                    }
//                }
            });
            $("#mainContent_btnAddmore").click(function (e) {
//                if (!ValidateDropdown('mainContent_ddlTitle', 'Title')) {
//                    return false;
//                };
//                if (!BlankTextBox('mainContent_txtName', 'Mobile')) {
//                    return false;
//                };
//                if (!IsSpecialCharacter1stPalce('mainContent_txtName')) {
//                    return false;
//                };
//                if (!BlankTextBox('mainContent_txtAge', 'Age')) {
//                    return false;
//                };
//                if (!IsSpecialCharacter1stPalce('mainContent_txtAge')) {
//                    return false;
//                };
            });
    </script>
</asp:Content>
