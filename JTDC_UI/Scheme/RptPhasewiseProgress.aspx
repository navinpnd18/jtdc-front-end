<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="Scheme_RptPhasewiseProgress, App_Web_rptphasewiseprogress.aspx.84e9dcea" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = "Phasewise Progress Report";
    printMe = true;
    backMe = true;  
    </script>
    <style type="text/css">
        .page-numbers
        {
            border: 1px solid #d4dfe3;
            color: #2283c5;
            display: block;
            float: left;
            font-size: 9pt;
            margin-right: 3px;
            padding: 4px;
            text-decoration: none;
            background-color: #fafafa;
        }
        
        .page-numbers.current
        {
            background-color: #2283c5;
            border: 1px solid #d4dfe3;
            color: white;
            font-weight: bold;
        }
        
        .page-numbers.next, .page-numbers.prev
        {
            border: 1px solid #d4dfe3;
            font-size: 10pt;
        }
        .tdWidth
        {
            width: 100px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
<div class="searchTable">
        <div class="form-horizontal">
          
            <div class="form-group">
              <div class="col-sm-1">
                  Year</div>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlItemCategory" runat="server" CssClass="form-control" TabIndex="1">
                     
                        <asp:ListItem>-- All --</asp:ListItem>
                        <asp:ListItem>2011</asp:ListItem>
                        <asp:ListItem>2012</asp:ListItem>
                        <asp:ListItem>2013</asp:ListItem>
                        <asp:ListItem>2015</asp:ListItem>
                        <asp:ListItem>2016</asp:ListItem>
                    </asp:DropDownList>
                    
                </div>
                <label class="col-sm-1 control-label no-padding-right" for="ddlSubcategory">
                    Month</label><div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlSubcategory" runat="server" CssClass="form-control" TabIndex="2">
                           
                          <asp:ListItem Value="0">-- All --</asp:ListItem>
                            <asp:ListItem Value="0">Jan</asp:ListItem>
                            <asp:ListItem Value="0">Feb</asp:ListItem>
                            <asp:ListItem Value="0">Mar</asp:ListItem>
                            <asp:ListItem Value="0">Apr</asp:ListItem>
                            <asp:ListItem Value="0">May</asp:ListItem>
                        </asp:DropDownList>
                  
                    </div>
              
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" CssClass="btn btn-info btn-sm" runat="server" Text="Show" />
                </div>
            </div>
        </div>
    </div>
<div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
             
                    <th width="50">SL #</th>
                    <th>District</th>
                    <th>No. of Projects Sanctioned</th>
                    <th>Foundation का कार्य</th>
                    <th>Plinth level तक कार्य</th>
                    <th>डोर लेबल तक कार्य</th>
                    <th>छत की ढ़लाई</th>
                    <th>Ist Floor के डोर लेबल तक कार्य</th>
                    <th>Ist Floor के छत की ढ़लाई</th>
                    <th>कार्य पूर्ण</th>
                    <th>कार्य बाधित</th>
                    <th>भूमि विवाद</th>
                    <th>Work Not Started</th>
                    <th>No. Of Scheme Reports to be updated</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                 
                    <td>1</td>
                    <td>East Singhbhum</td>
                    <td>12</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>12</td>
                  
                  </tr>
                  <tr>
                  
                    <td>2</td>
                    <td>Ranchi</td>
                    <td>6</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>4</td>
                    <td>1</td>
                    <td>0</td>
                    <td>0</td>
                    <td>1</td>
                   
                  </tr>
                  <tr>
                  
                    <td>3</td>
                    <td>West Singhbhum</td>
                    <td>15</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>15</td>
                   
                  </tr>
                  <tr>
                  
                    <td>4</td>
                    <td>Saraikela Kharsawan</td>
                    <td>13</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>0</td>
                    <td>13</td>
                   
                  </tr>
                </tbody>
              </table>
            </div>
		
            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>
</asp:Content>

