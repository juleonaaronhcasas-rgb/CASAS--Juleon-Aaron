using System.Text.Json.Serialization;

namespace VehicleServiceRecordsApp.Models
{
    public sealed class VehicleServiceRecord
    {
        public string RecordId { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string VehicleMake { get; set; } = string.Empty;
        public string VehicleModel { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public string ServiceDescription { get; set; } = string.Empty;
        public decimal ServiceCost { get; set; }
        public DateTime ServiceDate { get; set; }
        public string TechnicianName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
        public string Checksum { get; set; } = string.Empty;

        [JsonIgnore]
        public bool IsDueSoon => ServiceDate <= DateTime.Today.AddDays(30);
    }
