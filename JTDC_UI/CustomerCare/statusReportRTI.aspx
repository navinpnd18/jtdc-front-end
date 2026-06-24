<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="statusReportFeedbackAndComplain, App_Web_statusreportrti.aspx.51d5d067" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "RTI Status Report";
   
     printMe = true;
     backMe = true;  
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 <div class="table-responsive">
 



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
                    &nbsp;</td>
            </tr>
            <tr>
                <td width="20%">
                Enter 
                    Token No</td>
                <td align="center" width="10">
                    :</td>
                <td width="20%">
                 
                    <asp:TextBox ID="TextBo42" PlaceHolder="Token No" runat="server"  CssClass="form-control"></asp:TextBox>
              
                </td>
                <td width="20%">
                    <input class="btn btn-success btn-sm" type="submit" value="View" /></td>
                <td width="1%">
                    &nbsp;</td>
                <td width="20%">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </div>
    </div>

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
                        Token&nbsp; No</th>
                    <th>
                        Applicant&nbsp; Name</th>
                    <th>
                        Application
                        Date</th>
                    <th>
                        Status</th>
                    <th>
                        Action Taken By</th>
                </tr>
            </thead>
            <tr>
                <td>
                    1</td>
                <td>
                    20151000001</td>
                <td>
                    Bhagya</td>
                <td>
                    10-11-2015</td>
                <td>
                    InProgress</td>
                <td>
                    DGM-JTDC</td>
            </tr>
            <tr>
                <td>
                    2</td>
                <td>
                    20151000002</td>
                <td>
                    Subhashree</td>
                <td>
                    10-11-2015</td>
                <td>
                    InProgress</td>
                <td>
                    DGM-JTDC</td>
            </tr>
            <tr>
                <td>
                    3</td>
                <td>
                    20151000003</td>
                <td>
                    Rahul</td>
                <td>
                    11-11-2015</td>
                <td>
                    Resolved</td>
                <td>
                    DGM-JTDC</td>
            </tr>
            <tr>
                <td>
                    4</td>
                <td>
                    20151000004</td>
                <td>
                    Raghab</td>
                <td>
                    12-11-2015</td>
                <td>
                    Resolved</td>
                <td>
                    DGM-JTDC</td>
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
