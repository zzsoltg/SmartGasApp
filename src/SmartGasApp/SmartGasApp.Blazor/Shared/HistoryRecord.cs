namespace SmartGasApp.Blazor.Components.Pages;

public partial class HistoryPage
{
    public class HistoryRecord
    {
        public DateTime Date { get; set; }
        public string MeterId { get; set; } = "";
        public decimal Value { get; set; }
        public string Status { get; set; } = "";
    }
}
