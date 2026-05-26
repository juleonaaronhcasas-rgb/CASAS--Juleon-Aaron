using VehicleServiceRecordsApp.Models;

namespace VehicleServiceRecordsApp.Services
{
    public sealed class ReportGenerator
    {
        private readonly AuditLogger _logger;

        public ReportGenerator(AuditLogger logger)
        {
            _logger = logger;
        }

        public void GenerateReport(IEnumerable<VehicleServiceRecord> records)
        {
            var activeRecords = records.Where(r => r.IsActive).ToList();
            var dueSoon = activeRecords.Where(r => r.IsDueSoon).ToList();
            var byTechnician = activeRecords.GroupBy(r => r.TechnicianName)
                .Select(g => new { Technician = g.Key, Count = g.Count(), TotalRevenue = g.Sum(r => r.ServiceCost) })
                .OrderByDescending(x => x.Count)
                .ToList();

            Console.WriteLine("\n=== Vehicle Service Report ===");
            Console.WriteLine($"Active service records: {activeRecords.Count}");
            Console.WriteLine($"Records due within 30 days: {dueSoon.Count}");
            Console.WriteLine("\nTop technicians by completed service records:");

            foreach (var technician in byTechnician)
            {
                Console.WriteLine($"- {technician.Technician}: {technician.Count} records, total revenue {technician.TotalRevenue:C}");
            }

            Console.WriteLine("\nRecords due soon:");
            foreach (var record in dueSoon)
            {
                Console.WriteLine($"{record.RecordId}: {record.LicensePlate} on {record.ServiceDate:yyyy-MM-dd} (Owner: {record.OwnerName})");
            }

            _logger.Log("Report", $"Generated report for {activeRecords.Count} active records.");
        }
    }
