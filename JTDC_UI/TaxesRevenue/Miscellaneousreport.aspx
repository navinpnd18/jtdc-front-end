<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="Miscellaneousreport, App_Web_miscellaneousreport.aspx.ca1c2a65" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Miscellaneous Report";
    printMe = true;
    backMe = true;  
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
  <div class="searchTable">
       
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td width="20%">
                    From date</td>
                <td align="center" width="10">
                    :</td>
                <td width="20%">
                  <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
              
                </td>
                <td width="20%">
                    To date</td>
                <td width="1%">
                    :</td>
                <td width="20%">
                    <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="View" /></td>
            </tr>
            </table>
    </div>
    <div class="text-right">
       
        <a href="#">All</a> Results 1 - 7 Of 7</div>
          <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
                <tr>
            <th width="5%">
                Sl #</th>
            <th>
                Revenue</th>
            <th class="style1">
                Amount</th>
            <th>
                Date</th>
                </tr>
                <tr>
            <td width="5%">
                1</td>
            <td>
                Revenue1</td>
            <td class="style1">
                20,000</td>
            <td>
                03/12/2015</td>
  
                </tr>
                <tr>
            <td width="5%">
                2</td>
            <td>
                Revenue2</td>
            <td class="style1">
                50,000</td>
            <td>
                03/11/2015</td>
                </tr>
                <tr>
            <td width="5%">
                3</td>
            <td>
                Revenue3</td>
            <td class="style1">
                10,0000</td>
            <td>
                20/12/2015</td>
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
