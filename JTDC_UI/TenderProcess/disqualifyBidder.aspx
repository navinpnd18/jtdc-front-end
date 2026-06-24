<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="disqualifyBidder, App_Web_disqualifybidder.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Disqualified Bidder";
    printMe = true;
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<div class="text-right">
        <a href="#">All</a> Results 1 - 2 Of 2</div>
        <div class="text-left">
       
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th >
                        SL #</th>
                    <th>
                        Tender No.</th>
                    <th >
                        Work No</th>
                    <th >
                        EMD</th>
                   
                    <th>
                        Cost of BOQ</th>
                    <th >
                        COT</th>
                        <th >
                        Tender Authorized Date</th>
                        <th class="noprint">
                        Status</th>
                   
                </tr>
            </thead>
            <tr>
                <td>


                    1</td>
                <td>
                    JTDC0251111101</td>
                <td>
                   <asp:LinkButton 
                        ID="LinkButton1" runat="server" >1</asp:LinkButton>
                </td>
          <td>
                    50000</td>
               
                <td>
                1000</td>
                <td>
                Civil</td>
                <td>
                28/11/2015</td>
                <td class="noPrint">
                    
                   
                    Disqualified</td>
                
            </tr>
            <tr>
                <td>


                    2</td>
                <td>
                    JTDC0251111102</td>
                <td>
                   <asp:LinkButton ID="LinkButton3" runat="server" >2</asp:LinkButton>
                </td>
          <td>
                    60000</td>
               
                <td>
                7000</td>
                <td>
                Civil</td>
                <td>
               28/11/2015</td>
                <td class="noPrint">
                
                    Disqualified</td>
                
            </tr>
            
        </table>
    </div>
    &nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
</asp:Content>
