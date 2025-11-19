using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Bookings : System.Web.UI.Page
{
    // Sample data class
    public class BookingData
    {
        public string BookingID { get; set; }
        public string PatientType { get; set; }
        public string PatientName { get; set; }
        public string Phone { get; set; }
        public string Age { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
        public string Source { get; set; }
        public string Amount { get; set; }
        public string Package { get; set; }
        public string Status { get; set; }
        public string CallStatus { get; set; }
        public DateTime BookedDate { get; set; }
        public string PaidThrough { get; set; }
        public string TransID { get; set; }
        public DateTime? TransDate { get; set; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindBookingsData();
        }
    }

    private List<BookingData> GetBookingsData()
    {
        // In a real application, this would come from a database
        return new List<BookingData>
        {
            new BookingData
            {
                BookingID = "BK-2024-001",
                PatientType = "New",
                PatientName = "Rajesh Kumar",
                Phone = "+91 98765 43210",
                Age = "65",
                Gender = "Male",
                Address = "Guindy, Chennai-Tamilnadu",
                Pincode = "600032",
                Source = "Facebook",
                Amount = "5499",
                Package = "Complete Health Check",
                Status = "Unpaid",
                CallStatus = "Open",
                BookedDate = new DateTime(2024, 11, 5),
                PaidThrough = "Online",
                TransID = "",
                TransDate = null
            },
            new BookingData
            {
                BookingID = "BK-2024-002",
                PatientType = "Review",
                PatientName = "Priya Sharma",
                Phone = "+91 87654 32109",
                Age = "32",
                Gender = "Female",
                Address = "T Nagar, Chennai-Tamilnadu",
                Pincode = "600017",
                Source = "Website",
                Amount = "3999",
                Package = "Lifestyle Assessment",
                Status = "Paid",
                CallStatus = "Closed",
                BookedDate = new DateTime(2024, 11, 5),
                PaidThrough = "Online",
                TransID = "TXN987654321",
                TransDate = new DateTime(2024, 11, 5)
            },
            new BookingData
            {
                BookingID = "BK-2024-003",
                PatientType = "New",
                PatientName = "Amit Patel",
                Phone = "+91 76543 21098",
                Age = "45",
                Gender = "Male",
                Address = "Adyar, Chennai-Tamilnadu",
                Pincode = "600020",
                Source = "Referral",
                Amount = "2499",
                Package = "Diabetes Panel",
                Status = "Unpaid",
                CallStatus = "Open",
                BookedDate = new DateTime(2024, 11, 4),
                PaidThrough = "Cash",
                TransID = "",
                TransDate = null
            },
            new BookingData
            {
                BookingID = "BK-2024-004",
                PatientType = "Review",
                PatientName = "Sneha Reddy",
                Phone = "+91 65432 10887",
                Age = "28",
                Gender = "Female",
                Address = "Anna Nagar, Chennai-Tamilnadu",
                Pincode = "600040",
                Source = "Instagram",
                Amount = "5499",
                Package = "Complete Health Check",
                Status = "Paid",
                CallStatus = "Closed",
                BookedDate = new DateTime(2024, 11, 4),
                PaidThrough = "Online",
                TransID = "TXN123456789",
                TransDate = new DateTime(2024, 11, 4)
            },
            new BookingData
            {
                BookingID = "BK-2024-005",
                PatientType = "New",
                PatientName = "Vikram Singh",
                Phone = "+91 54321 08876",
                Age = "52",
                Gender = "Male",
                Address = "Velachery, Chennai-Tamilnadu",
                Pincode = "600042",
                Source = "Google Ads",
                Amount = "4299",
                Package = "Heart Health Panel",
                Status = "Unpaid",
                CallStatus = "Open",
                BookedDate = new DateTime(2024, 11, 3),
                PaidThrough = "Card",
                TransID = "",
                TransDate = null
            },
            new BookingData
            {
                BookingID = "BK-2024-006",
                PatientType = "Review",
                PatientName = "Anjali Mehta",
                Phone = "+91 98765 12340",
                Age = "38",
                Gender = "Female",
                Address = "Porur, Chennai-Tamilnadu",
                Pincode = "600116",
                Source = "Website",
                Amount = "3299",
                Package = "Basic Health Check",
                Status = "Paid",
                CallStatus = "Closed",
                BookedDate = new DateTime(2024, 11, 3),
                PaidThrough = "Online",
                TransID = "TXN456789123",
                TransDate = new DateTime(2024, 11, 3)
            },
            new BookingData
            {
                BookingID = "BK-2024-007",
                PatientType = "New",
                PatientName = "Karthik Raj",
                Phone = "+91 87654 09876",
                Age = "41",
                Gender = "Male",
                Address = "Chrompet, Chennai-Tamilnadu",
                Pincode = "600044",
                Source = "Facebook",
                Amount = "4999",
                Package = "Executive Health Check",
                Status = "Unpaid",
                CallStatus = "Open",
                BookedDate = new DateTime(2024, 11, 2),
                PaidThrough = "Online",
                TransID = "",
                TransDate = null
            },
            new BookingData
            {
                BookingID = "BK-2024-008",
                PatientType = "Review",
                PatientName = "Meena Krishnan",
                Phone = "+91 76543 98765",
                Age = "29",
                Gender = "Female",
                Address = "Tambaram, Chennai-Tamilnadu",
                Pincode = "600045",
                Source = "Referral",
                Amount = "2799",
                Package = "Women Wellness",
                Status = "Paid",
                CallStatus = "Closed",
                BookedDate = new DateTime(2024, 11, 2),
                PaidThrough = "Cash",
                TransID = "TXN789123456",
                TransDate = new DateTime(2024, 11, 2)
            }
        };
    }

    private void BindBookingsData(string searchTerm = "")
    {
        var bookings = GetBookingsData();

        if (!string.IsNullOrEmpty(searchTerm))
        {
            bookings = bookings.Where(b =>
                b.PatientName.ToLower().Contains(searchTerm.ToLower()) ||
                b.BookingID.ToLower().Contains(searchTerm.ToLower()) ||
                b.Phone.Contains(searchTerm) ||
                b.Package.ToLower().Contains(searchTerm.ToLower()) ||
                b.Source.ToLower().Contains(searchTerm.ToLower())
            ).ToList();
        }

        gvBookings.DataSource = bookings;
        gvBookings.DataBind();
    }

    protected void txtSearch_TextChanged(object sender, EventArgs e)
    {
        BindBookingsData(txtSearch.Text);
    }

    protected void gvBookings_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string bookingId = e.CommandArgument.ToString();

        if (e.CommandName == "LogCall")
        {
            // Handle log call action
            ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                $"alert('Log call for: {bookingId}');", true);
        }
        else if (e.CommandName == "SendLink")
        {
            // Handle send link action
            ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                $"alert('Send payment link for: {bookingId}');", true);
        }
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        // Handle previous page
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        // Handle next page
    }

    protected void btnPage_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        // Handle specific page click
    }
}