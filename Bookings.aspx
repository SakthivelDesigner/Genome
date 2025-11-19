<%@ Page Title="Bookings" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Bookings.aspx.cs" Inherits="Bookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="bookings-content">
        <!-- Content Header -->
        <div class="content-header">
            <p>Manage patient bookings and payments</p>
        </div>

        <!-- Search Section -->
        <div class="search-section">
            <div class="search-container">
                <i class="fas fa-search search-icon"></i>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="search-input" 
                    placeholder="Search by name, ID, or phone..." 
                    AutoPostBack="true" OnTextChanged="txtSearch_TextChanged">
                </asp:TextBox>
            </div>
        </div>
        <div class="table-section">
            <div class="table-container">
                <asp:GridView ID="gvBookings" runat="server" CssClass="bookings-table" 
                    AutoGenerateColumns="False" 
                    OnRowCommand="gvBookings_RowCommand"
                    DataKeyNames="BookingID"
                    GridLines="None"
                    ShowHeader="true">
                    <Columns>
                        <asp:BoundField DataField="BookingID" HeaderText="Booking ID" />
                        
                        <asp:TemplateField HeaderText="Patient Type">
                            <ItemTemplate>
                                <span class='<%# "type-badge type-" + Eval("PatientType").ToString().ToLower() %>'>
                                    <%# Eval("PatientType") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" />
                        <asp:BoundField DataField="Phone" HeaderText="Phone" />
                        <asp:BoundField DataField="Age" HeaderText="Age" />
                        <asp:BoundField DataField="Gender" HeaderText="Gender" />
                        <asp:BoundField DataField="Address" HeaderText="Address" />
                        <asp:BoundField DataField="Pincode" HeaderText="Pincode" />
                        
                        <asp:TemplateField HeaderText="Source">
                            <ItemTemplate>
                                <span class="source-badge"><%# Eval("Source") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="₹{0}" />
                        <asp:BoundField DataField="Package" HeaderText="Package" />
                        
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <span class='<%# "status status-" + Eval("Status").ToString().ToLower() %>'>
                                    <%# Eval("Status") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Call Status">
                            <ItemTemplate>
                                <span class='<%# "call-status call-" + Eval("CallStatus").ToString().ToLower() %>'>
                                    <%# Eval("CallStatus") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="BookedDate" HeaderText="Booked Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="PaidThrough" HeaderText="Paid Through" />
                        
                        <asp:TemplateField HeaderText="Trans ID">
                            <ItemTemplate>
                                <%# string.IsNullOrEmpty(Eval("TransID").ToString()) ? "-" : Eval("TransID") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Trans Date">
                            <ItemTemplate>
                                <%# Eval("TransDate") != null && !string.IsNullOrEmpty(Eval("TransDate").ToString()) ? ((DateTime)Eval("TransDate")).ToString("yyyy-MM-dd") : "-" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <div class="actions">
                                    <asp:Button ID="btnLogCall" runat="server" 
                                        CssClass="btn btn-call" 
                                        Text="Log Call" 
                                        CommandName="LogCall" 
                                        CommandArgument='<%# Eval("BookingID") %>' />
                                    
                                    <asp:Button ID="btnSendLink" runat="server" 
                                        CssClass="btn btn-link" 
                                        Text="Send Link" 
                                        CommandName="SendLink" 
                                        CommandArgument='<%# Eval("BookingID") %>'
                                        Visible='<%# Eval("Status").ToString().ToLower() == "unpaid" %>' />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="empty-data-message">
                            <i class="fas fa-inbox"></i>
                            <p>No bookings found.</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>

            <!-- Pagination -->
            <div class="pagination">
                <asp:Button ID="btnPrevious" runat="server" CssClass="page-btn" Text="Previous" OnClick="btnPrevious_Click" />
                <asp:Button ID="btnPage1" runat="server" CssClass="page-btn active" Text="1" OnClick="btnPage_Click" CommandArgument="1" />
                <asp:Button ID="btnPage2" runat="server" CssClass="page-btn" Text="2" OnClick="btnPage_Click" CommandArgument="2" />
                <asp:Button ID="btnPage3" runat="server" CssClass="page-btn" Text="3" OnClick="btnPage_Click" CommandArgument="3" />
                <asp:Button ID="btnNext" runat="server" CssClass="page-btn" Text="Next" OnClick="btnNext_Click" />
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="Server">
    <script type="text/javascript">
        function addIconsToButtons() {
            var logCallBtns = document.querySelectorAll('.btn-call');
            logCallBtns.forEach(function (btn) {
                if (!btn.querySelector('i')) {
                    var icon = document.createElement('i');
                    icon.className = 'fas fa-phone';
                    icon.style.marginRight = '5px';
                    btn.insertBefore(icon, btn.firstChild);
                }
            });

            var sendLinkBtns = document.querySelectorAll('.btn-link');
            sendLinkBtns.forEach(function (btn) {
                if (!btn.querySelector('i')) {
                    var icon = document.createElement('i');
                    icon.className = 'fas fa-link';
                    icon.style.marginRight = '5px';
                    btn.insertBefore(icon, btn.firstChild);
                }
            });
        }

        window.addEventListener('load', addIconsToButtons);

        if (typeof (Sys) !== 'undefined') {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(addIconsToButtons);
        }
    </script>
</asp:Content>