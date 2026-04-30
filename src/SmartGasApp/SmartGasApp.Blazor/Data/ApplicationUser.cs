using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SmartGasApp.Blazor.Data;
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public string? Name { get; set; } = String.Empty;

        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<GasMeter> GasMeters { get; set; } = new List<GasMeter>();
        public ICollection<Reading> SubmittedReadings { get; set; } = new List<Reading>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
