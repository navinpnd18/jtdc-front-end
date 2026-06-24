<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addVehicleRateConfigMonthlyRent" CodeFile="addVehicleRateConfigMonthlyRent.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript" language="javascript">
    MasterTitle = "Add Monthly Rates";
    indicate = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

            <div class="table-responsive">
              <div class="addTable">
                <table border="0" cellspacing="0" cellpadding="0" >
                <tr>
                   
                    <td >
                    <asp:RadioButton runat="server" ID="RadioButton1" GroupName="deductionType1"
                            AutoPostBack="true" Checked="true"></asp:RadioButton>JTDC Tariff Rate</td>
                            <td></td>
                            <td >
                        <asp:RadioButton runat="server" ID="radioCPS" GroupName="deductionType1"
                            AutoPostBack="true" oncheckedchanged="radioCPS_CheckedChanged"></asp:RadioButton>Transporter Tariff Rate
                       
                    </td>
                </tr>
                <tr id="divCer" runat="server">
                    <td width="150">
                        Transporter Name
                    </td>
                    <td>
                        :
                    </td>
                    <td width="250">
                        <asp:DropDownList ID="DropDownList4" runat="server" CssClass="form-control">
                            <asp:ListItem>--Select--</asp:ListItem>
                            <asp:ListItem>Triranga Transporter</asp:ListItem>
                            <asp:ListItem>Swasti Transporter</asp:ListItem>
                            <asp:ListItem>Netra Transporter</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                  <tr>
                    <td width="150">Category Name</td>
                    <td>:</td>
                    <td width="250">
                       <asp:DropDownList ID="ddlVecle" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Small Segment</asp:ListItem>
                        <asp:ListItem>Mid Segment Category 1</asp:ListItem>
                        <asp:ListItem>Mid Segment Category 2</asp:ListItem>
                        <asp:ListItem>Upper Segment</asp:ListItem>
                        <asp:ListItem>MUVs</asp:ListItem>
                        <asp:ListItem>SUVs</asp:ListItem>
                        <asp:ListItem>Bus</asp:ListItem>
                      </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                 
                  <tr>
                    <td width="150">Vehicle Type</td>
                    <td>:</td>
                   <td width="250">
                        <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>AC</asp:ListItem>
                        <asp:ListItem>Non-AC</asp:ListItem>
                      </asp:DropDownList>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  
                  <tr>
                            <table class="table table-bordered table-responsive">
                        <thead>
                          <tr>
                            <th width="20%">Upto Hrs</th>
                            <th width="20%">Upto KM</th>
                            <th width="15%">Amount(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</th>
                            <th width="15%">Extra Per KM Amt.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</th>
                            <th width="15%">Extra Per Hrs Amt.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</th>
                            <th width="50%">Descrption</th>
                           <th></th>
                          </tr>
                        </thead>
                        <tbody>
                          <tr>
                                <td>
                                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>1000Hr</asp:ListItem>
                        <asp:ListItem>4000Hr</asp:ListItem>
                      </asp:DropDownList>
                                      
                                </td>
                                <td>
                                        <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>1000Hr</asp:ListItem>
                        <asp:ListItem>4000HR</asp:ListItem>
                      </asp:DropDownList>
                                </td>
                                 <td>
                                         <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" ></asp:TextBox>
                                </td>
                                 <td>
                                         <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server" ></asp:TextBox>
                                </td>
                                 <td>
                                         <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server" ></asp:TextBox>
                                </td>
                                <td>
                                         <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" Height="35px"></asp:TextBox>
                                </td>
                                
                          
                                <td colspan="11" align="right">
                                <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server" 
                                                            onclick="document.getElementById('btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                                                            </i></a>        
                                <asp:Button ID="btnAddmore"  cssClass="btn btn-primary btn-sm" runat="server" Text="Add More" Style="display: none;"/></td>
                            </tr>
                          </tbody>
                      </table>
                      <asp:GridView ID="grvNomonation" runat="server" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
                                            AutoGenerateColumns="false" Visible="true">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl#">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex+1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label1" runat="server" Text="ISO Certify"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="File"/>
                                                
                                                <asp:TemplateField HeaderText="Edit">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                                            CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                                        </asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Delete">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                                            OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                                        </asp:LinkButton>
                                                        
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                         </tr>
                  
                 <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" TabIndex="16" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                    </div>
                </div>
                </table>
              </div>
            </div>
       <div>
             <br /> <br /> <br /> <br /> <br /><br /><br /><br /><br />
    </div>
                    NOTE : 
                  
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="5px">SL #</th>
                    <th width="50px">Category</th>
                    <th width="60px">Description</th>
                  </tr>
                </thead>
                <tbody>
                  <tr> 
                    <td><span style="font-size:x-small;font-style:italic">1</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Small Segment</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Indica Vista,Swift,Wagon R,<br/>Toyota Ettios Liva,Maruti Eco,Versa</span></td>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <td><span style="font-size:x-small;font-style:italic">2</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Mid Segment Category 1</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Maruti SX4,Nissan Sunny,Honda City,Tata Manza,<br/>Hyundai Verna,Renault Scala,Skoda Rapid,VolKswagon vento<br/> & vehicle of similar size and cost</span></td>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <td><span style="font-size:x-small;font-style:italic">3</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Mid Segment Category 2</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Indigo CS,Maruti swift Dezire,Honda Amaze,<br/>Toyota Ettios,& vehicle of similar size and cost</span></td>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <td><span style="font-size:x-small;font-style:italic">4</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Upper Segment</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Corlla Altis,Volkswagon Jetta,Chevrolate,<br/>Cruize,Honda Civic,& vehicle of similar size and cost</span></td>
                  </tr>
                </tbody>
                <tbody>
                  <tr>
                    <td><span style="font-size:x-small;font-style:italic">5</span></td>
                    <td><span style="font-size:x-small;font-style:italic">MUVs</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Maruti Ertiga,Mahindra Xylo,Nissan Evalia,<br/>Chevrolet,Enjoy & Tavera,Bolero & Sumo,<br/>& vehicle of similar size and cost</span></td>
                  </tr>
                </tbody>
                <tbody>
                  <tr>
                    <td><span style="font-size:x-small;font-style:italic">6</span></td>
                    <td><span style="font-size:x-small;font-style:italic">SUVs</span></td>
                    <td><span style="font-size:x-small;font-style:italic">Toyota Innova,Tata Safari,Scorpio,& vehicle of similar size and cost</span></td>
                  </tr>
                </tbody>
              </table>
</asp:Content>
