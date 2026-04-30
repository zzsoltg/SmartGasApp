namespace SmartGasApp.Blazor.Components.Pages;

public partial class ReadingPage
{
    public class ReadingFormModel
    {
        public Guid MeterId { get; set; }
        public decimal Value { get; set; }
    }
}
