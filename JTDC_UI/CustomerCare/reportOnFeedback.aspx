<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="reportOnFeedback, App_Web_reportonfeedback.aspx.51d5d067" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "Feedback Details";
     printMe = true;
     backMe = true;   
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
         <div class="table-responsive">
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="50">
                        SL #</th>
                    <th>
                        Token No</th>
                    <th>
                        Feedback Provided By</th>
                    <th>
                        Email Id</th>
                    <th>
                        Feedback Description</th>
                    <th>
                        Date</th>
                </tr>
            </thead>
            <tr>
                <td>
                    1</td>
                <td>
                    20151000001</td>
                <td>
                    Rahul</td>
                <td>
                    rahul@gmail.com</td>
                <td>
                    AC temp should be normal</td>
                <td>
                    10-11-2015</td>
            </tr>
            <tr>
                <td>
                    2</td>
                <td>
                    20151000002</td>
                <td>
                    Subhashree</td>
                <td>
                    subhashree@yahoo.com</td>
                <td>
                    Fan is required</td>
                <td>
                    10-11-2015</td>
            </tr>
            <tr>
                <td>
                    3</td>
                <td>
                    20151000003</td>
                <td>
                    Ramjeeva</td>
                <td>
                    ram.jeevan@hotmail.com</td>
                <td>
                    Wifi should be there</td>
                <td>
                    11-11-2015</td>
            </tr>
            <tr>
                <td>
                    4</td>
                <td>
                    20151000004</td>
                <td>
                    Ajay</td>
                <td>
                    ajay@gmail.com</td>
                <td>
                    Small library
                </td>
                <td>
                    12-11-2015</td>
            </tr>
        </table>
    </div>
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
