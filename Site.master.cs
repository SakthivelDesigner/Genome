using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;

public partial class Site : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SetActiveMenuItem();
    }

    private void SetActiveMenuItem()
    {
        // Get current page name
        string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);

        // Remove active class from all menu items
        liDashboard.Attributes["class"] = "nav-item";
        liBookings.Attributes["class"] = "nav-item";
        liPatients.Attributes["class"] = "nav-item";
        liPayments.Attributes["class"] = "nav-item";
        liReports.Attributes["class"] = "nav-item";
        liSettings.Attributes["class"] = "nav-item";

        // Set active class based on current page
        switch (currentPage.ToLower())
        {
            case "dashboard.aspx":
                liDashboard.Attributes["class"] = "nav-item active";
                break;
            case "bookings.aspx":
                liBookings.Attributes["class"] = "nav-item active";
                break;
            case "patients.aspx":
                liPatients.Attributes["class"] = "nav-item active";
                break;
            case "payments.aspx":
                liPayments.Attributes["class"] = "nav-item active";
                break;
            case "reports.aspx":
                liReports.Attributes["class"] = "nav-item active";
                break;
            case "settings.aspx":
                liSettings.Attributes["class"] = "nav-item active";
                break;
            default:
                // Default to Dashboard if page not found
                liDashboard.Attributes["class"] = "nav-item active";
                break;
        }
    }
}