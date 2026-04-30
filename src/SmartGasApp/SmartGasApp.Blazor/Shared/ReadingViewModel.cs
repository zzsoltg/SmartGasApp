namespace SmartGasApp.Blazor.Components.Pages;

public partial class PendingReadingsCard
{
    public class ReadingViewModel
    {
        public string SerialNumber { get; set; } = "";
        public decimal Value { get; set; }
        public DateTime Date { get; set; }
    }
}
