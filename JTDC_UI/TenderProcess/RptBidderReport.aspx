<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RptBidderReport, App_Web_rptbidderreport.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    printMe = true;
    backMe = true;
    MasterTitle = "Report on Bidders for the Tender"
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
             <div class="form-group">
            <div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Bidder Name</th>       
                     <th>Contact No.</th>    
                      <th>Mobile No.</th>                      
                    <th>Work No</th>
                    <th>EMD</th>
                    <th>Cost of BOQ</th>
                     <th>Place</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>Suraj Sinha</td>
                     <td>234556666</td>
                     <td>8767887766</td>
                    <td>0251111101/1</td>
                    <td>2300</td>
                    <td>3000</td>
                    <td>Netrahat</td>
                  </tr>
                   <tr>
                    <td>2</td>
                     <td>Minit Patra</td>
                     <td>2343434</td>
                     <td>8778888877</td>
                    <td>0251111101/2</td>
                    <td>1700</td>
                    <td>3050</td>
                    <td>Ranchi</td>
                  </tr>
                   <tr>
                    <td>3</td>
                   <td>Ganesh Rajan</td>
                     <td>2343434</td>
                     <td>8778867788</td>
                    <td>0251111101/3</td>
                    <td>2300</td>
                    <td>3500</td>
                    <td>Ratan Vihar</td>
                  </tr>
                   <tr>
                    <td>4</td>
                   <td>Manoj Yadav</td>
                     <td>2343443</td>
                     <td>8778867788</td>
                    <td>0251111101/4</td>
                    <td>2300</td>
                    <td>3500</td>
                    <td>Netrahat</td>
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
            </div>
</asp:Content>
