namespace HSquare.Web.Models;

// Dropdown values (taken from the workbook's data validations where they existed; the rest are sensible defaults - edit freely).
public static class Lists
{
    public static readonly string[] PaymentModes = new[] { "Cash", "UPI", "Bank Transfer", "Online Payment", "Cheque", "Card", "Other" };
    public static readonly string[] ExpenseCategories = new[] { "Legal", "Registration", "Land Development", "Road Work", "EB/Water", "Marketing", "Commission", "Office", "Travel", "Salary", "Tax", "Other" };
    public static readonly string[] PlotStatuses = new[] { "Available", "Reserved", "Booked", "Sold", "On Hold", "Cancelled" };
    public static readonly string[] LayoutStatuses = new[] { "Planning", "Approval Pending", "Approved", "Development", "For Sale", "Completed", "On Hold", "Closed" };
    public static readonly string[] FundingSources = new[] { "Financier", "Own Investment", "Partner", "Loan", "Other" };
    public static readonly string[] FinanceTxnTypes = new[] { "Received", "Returned" };
    public static readonly string[] OwnerPaymentTypes = new[] { "Advance", "Part Payment", "Final Payment", "Registration", "Other" };
    public static readonly string[] CustomerTxnTypes = new[] { "Booking Advance", "Installment", "Final Payment", "Registration Charges", "Refund", "Other" };
    public static readonly string[] SaleStatuses = new[] { "Booked", "Sold", "Cancelled" };
    public static readonly string[] IdProofTypes = new[] { "Aadhaar", "PAN", "Passport", "Voter ID", "Driving License", "Other" };
    public static readonly string[] Facings = new[] { "East", "West", "North", "South", "North-East", "North-West", "South-East", "South-West" };
    public static readonly string[] PlotTypes = new[] { "Residential", "Commercial", "Corner", "Other" };
}
