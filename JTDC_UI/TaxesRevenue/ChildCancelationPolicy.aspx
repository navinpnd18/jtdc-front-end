<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ChildCancelationPolicy" CodeFile="ChildCancelationPolicy.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Add Child Booking Policy";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Booking Category</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddBookingCategory" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                        <asp:ListItem Value="1">Hotel Booking</asp:ListItem>
                        <asp:ListItem Value="2">Vehicle Booking</asp:ListItem>
                        <asp:ListItem Value="3">Bus Booking</asp:ListItem>
                        <asp:ListItem Value="4">Tour Booking</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>
    </div>
    <div class="table-responsive">
        <div class="addTable">
            <table class="table table-bordered table-responsive">
                <thead>
                    <tr>
                        <th width="30%">
                            Age
                        </th>
                        <th width="20%">
                            Discount(In %)
                        </th>
                        <th width="40%">
                            Description
                        </th>
                        <th width="10%">
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            <asp:DropDownList ID="ddAgeFrom" runat="server" Width="100" TabIndex="1">
                                <asp:ListItem Value="0">--From--</asp:ListItem>
                                <asp:ListItem Value="1">1</asp:ListItem>
                                <asp:ListItem Value="2">2</asp:ListItem>
                                <asp:ListItem Value="3">3</asp:ListItem>
                                <asp:ListItem Value="4">4</asp:ListItem>
                                <asp:ListItem Value="5">5</asp:ListItem>
                                <asp:ListItem Value="6">6</asp:ListItem>
                                <asp:ListItem Value="7">7</asp:ListItem>
                                <asp:ListItem Value="8">8</asp:ListItem>
                                <asp:ListItem Value="9">9</asp:ListItem>
                                <asp:ListItem Value="10">10</asp:ListItem>
                                <asp:ListItem Value="11">11</asp:ListItem>
                                <asp:ListItem Value="12">12</asp:ListItem>
                                <asp:ListItem Value="13">13</asp:ListItem>
                                <asp:ListItem Value="14">14</asp:ListItem>
                                <asp:ListItem Value="15">15</asp:ListItem>
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddAgeTo" runat="server" Width="100" TabIndex="2">
                                <asp:ListItem Value="0">--To--</asp:ListItem>
                                <asp:ListItem Value="1">1</asp:ListItem>
                                <asp:ListItem Value="2">2</asp:ListItem>
                                <asp:ListItem Value="3">3</asp:ListItem>
                                <asp:ListItem Value="4">4</asp:ListItem>
                                <asp:ListItem Value="5">5</asp:ListItem>
                                <asp:ListItem Value="6">6</asp:ListItem>
                                <asp:ListItem Value="7">7</asp:ListItem>
                                <asp:ListItem Value="8">8</asp:ListItem>
                                <asp:ListItem Value="9">9</asp:ListItem>
                                <asp:ListItem Value="10">10</asp:ListItem>
                                <asp:ListItem Value="11">11</asp:ListItem>
                                <asp:ListItem Value="12">12</asp:ListItem>
                                <asp:ListItem Value="13">13</asp:ListItem>
                                <asp:ListItem Value="14">14</asp:ListItem>
                                <asp:ListItem Value="15">15</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDiscountInPer" CssClass="form-control" runat="server" onFocus="if(this.value == '0.00') {this.value = '';}"
                                MaxLength="2" Text="0.00" onkeypress="return onlyDotsAndNumbers(this,event);"
                                TabIndex="3"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="txtDiscountInPerE" runat="server" TargetControlID="txtDiscountInPer"
                                FilterType="Numbers,Custom" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server" TextMode="MultiLine"
                                Rows="3" MaxLength="400" Height="35px" TabIndex="4"></asp:TextBox>
                                 <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                            <cc1:FilteredTextBoxExtender ID="txtDescriptionE" runat="server" TargetControlID="txtDescription"
                                FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars=";,-_\/() ">
                            </cc1:FilteredTextBoxExtender>
                        </td>
                        <td colspan="11" align="right">
                            <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                                onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                                </i></a>
                            <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                                OnClick="btnAddmore_Click" Style="display: none;" />
                        </td>
                    </tr>
                </tbody>
            </table>
            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
            <asp:GridView ID="gvChildBooking" runat="server" class="table table-bordered table-condensed"
                AutoGenerateColumns="False">
                <RowStyle CssClass="gridrow" />
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                            <asp:HiddenField ID="hdnChildBookingPolId" runat="server" Value='<%#Eval("ChildBookingPolId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="AgeFrom" HeaderText="Age From" />
                    <asp:BoundField DataField="AgeTo" HeaderText="Age To" />
                    <asp:BoundField DataField="DiscountPercnt" HeaderText="Discount(%)" />
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
    <div class="form-group">
        <div class="col-sm-12 text-center" style="padding-top: 10px;">
            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                TabIndex="5" OnClick="btnSubmit_Click" />
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                TabIndex="6" OnClick="btnReset_Click" />
                
        </div>
    </div>
    <script type="text/javascript">
        function pageLoad() {
            $("#mainContent_txtDescription").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDescription'), 400, 'Span2');

            $("#mainContent_txtDiscountInPer").blur(function () {
                makeDecimal(this);
                CheckDecimal(this);
                if (this.value == '') { this.value = '0.00'; }
            });
            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddBookingCategory', 'Booking Category')) {
                    return false;
                };
                var rowscount = $(".gridrow").length;
                if (rowscount == "0" && $("#mainContent_hdnId").val() == "0") {
                    alert("Please Add at least one detail !");
                    $("#mainContent_ancAddMore").focus();
                    return false;
                }
                if ($("#mainContent_hdnId").val() == "0") {
                    if (!confirm('Are you sure you want to Save?')) {
                        return false;
                    }
                    else { return true; }
                }
                else {
                    if (!confirm('Are you sure you want to Update?')) {
                        return false;
                    }
                    else { return true; } 
                }
            });
        }
        function MakeDecimal(controlId) {

            var valueA = controlId.value.split('.');
            if (valueA.length < 2 && controlId.value == '') {
                controlId.value = controlId.value + '0.00';
                return true;
            }
            else if (valueA.length < 2 && controlId.value != '') {
                controlId.value = controlId.value + '.00';
                return true;
            }
            return false;
        }
        function onlyDotsAndNumbers(txt, event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode == 46) {
                if (txt.value.indexOf(".") < 0)
                    return true;
                else
                    return false;
            }

            if (txt.value.indexOf(".") > 0) {
                var txtlen = txt.value.length;
                var dotpos = txt.value.indexOf(".");
                if ((txtlen - dotpos) > 2)
                    return false;
            }

            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

    </script>
</asp:Content>
