using System.Security.Cryptography;
using System.Text;
using VehicleServiceRecordsApp.Models;
using VehicleServiceRecordsApp.Services;

var dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
var dataFilePath = Path.Combine(dataFolder, "vehicle_service_records.json");
var auditFilePath = Path.Combine(dataFolder, "audit.log");

var logger = new AuditLogger(auditFilePath);
var storage = new StorageService(dataFilePath, logger);
var reportGenerator = new ReportGenerator(logger);

try
{
    storage.InitializeStorage(dataFolder);
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to initialize storage: {ex.Message}");
    return;
}

var records = storage.LoadRecords();

logger.Log("Startup", "Application started and storage initialized.");

while (true)
{
    Console.WriteLine("\nVehicle Service Records Manager");
    Console.WriteLine("1. Add record");
    Console.WriteLine("2. View active records");
    Console.WriteLine("3. Search by license plate");
    Console.WriteLine("4. Update record");
    Console.WriteLine("5. Soft delete record");
    Console.WriteLine("6. Hard delete record");
    Console.WriteLine("7. Generate report");
    Console.WriteLine("8. Exit");
    Console.Write("Choose an option: ");

    var option = Console.ReadLine()?.Trim();
    Console.WriteLine();

    try
    {
        switch (option)
        {
            case "1": AddRecord(records, storage, logger); break;
            case "2": ViewActiveRecords(records, logger); break;
            case "3": SearchRecords(records, logger); break;
            case "4": UpdateRecord(records, storage, logger); break;
            case "5": SoftDeleteRecord(records, storage, logger); break;
            case "6": HardDeleteRecord(records, storage, logger); break;
            case "7": reportGenerator.GenerateReport(records); break;
            case "8": logger.Log("Exit", "User exited application."); return;
            default: Console.WriteLine("Invalid option. Please choose a number from 1 to 8."); break;
        }
    }
    catch (Exception ex)
    {
        logger.Log("Error", $"Unhandled exception: {ex.Message}");
        Console.WriteLine($"An unexpected error occurred: {ex.Message}");
    }
}

static void AddRecord(List<VehicleServiceRecord> records, StorageService storage, AuditLogger logger)
{
    var record = new VehicleServiceRecord();

    Console.Write("Owner name: ");
    record.OwnerName = Console.ReadLine()?.Trim() ?? string.Empty;

    Console.Write("Vehicle make: ");
    record.VehicleMake = Console.ReadLine()?.Trim() ?? string.Empty;

    Console.Write("Vehicle model: ");
    record.VehicleModel = Console.ReadLine()?.Trim() ?? string.Empty;

    Console.Write("License plate: ");
    record.LicensePlate = Console.ReadLine()?.Trim() ?? string.Empty;

    Console.Write("Service description: ");
    record.ServiceDescription = Console.ReadLine()?.Trim() ?? string.Empty;

    Console.Write("Service cost: ");
    if (!decimal.TryParse(Console.ReadLine(), out var cost))
    {
        Console.WriteLine("Invalid cost format. Record not added.");
        logger.Log("Error", "Add record failed because service cost was invalid.");
        return;
    }

    record.ServiceCost = cost;

    Console.Write("Service date (yyyy-MM-dd): ");
    if (!DateTime.TryParse(Console.ReadLine(), out var serviceDate))
    {
        Console.WriteLine("Invalid date format. Record not added.");
        logger.Log("Error", "Add record failed because service date was invalid.");
        return;
    }

    record.ServiceDate = serviceDate.Date;

    Console.Write("Technician name: ");
    record.TechnicianName = Console.ReadLine()?.Trim() ?? string.Empty;

    if (!ValidationService.ValidateNewRecord(record, out var errorMessage))
    {
        Console.WriteLine(errorMessage);
        logger.Log("Error", $"Add record failed validation: {errorMessage}");
        return;
    }

    record.RecordId = Guid.NewGuid().ToString("N");
    record.CreatedAt = DateTime.Now;
    record.UpdatedAt = record.CreatedAt;
    record.IsActive = true;
    record.Checksum = ComputeChecksum(record);

    records.Add(record);
    if (storage.SaveRecords(records))
    {
        Console.WriteLine($"Record added successfully. ID: {record.RecordId}");
        logger.Log("Add", $"Added record {record.RecordId} for {record.LicensePlate}.");
    }
    else
    {
        Console.WriteLine("Failed to save the new record.");
        logger.Log("Error", $"Failed to save new record {record.RecordId}.");
    }
}

static void ViewActiveRecords(List<VehicleServiceRecord> records, AuditLogger logger)
{
    var activeRecords = records.Where(r => r.IsActive).ToList();
    if (!activeRecords.Any())
    {
        Console.WriteLine("No active service records found.");
    }
    else
    {
        DisplayRecords(activeRecords);
    }

    logger.Log("Read", $"Viewed {activeRecords.Count} active records.");
}

static void SearchRecords(List<VehicleServiceRecord> records, AuditLogger logger)
{
    Console.Write("Enter license plate to search: ");
    var query = Console.ReadLine()?.Trim() ?? string.Empty;
    var filtered = records.Where(r => r.IsActive && r.LicensePlate.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

    if (!filtered.Any())
    {
        Console.WriteLine("No matching active records found.");
    }
    else
    {
        DisplayRecords(filtered);
    }

    logger.Log("Read", $"Searched by license plate '{query}' and found {filtered.Count} records.");
}

static void UpdateRecord(List<VehicleServiceRecord> records, StorageService storage, AuditLogger logger)
{
    Console.Write("Enter record ID to update: ");
    var recordId = Console.ReadLine()?.Trim() ?? string.Empty;
    var record = records.FirstOrDefault(r => r.RecordId.Equals(recordId, StringComparison.OrdinalIgnoreCase));

    if (record == null)
    {
        Console.WriteLine("Record not found.");
        logger.Log("Error", $"Update failed: record {recordId} not found.");
        return;
    }

    Console.WriteLine("Leave input blank to keep existing value.");
    Console.Write($"Owner name ({record.OwnerName}): ");
    var ownerName = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(ownerName)) record.OwnerName = ownerName.Trim();

    Console.Write($"Vehicle make ({record.VehicleMake}): ");
    var make = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(make)) record.VehicleMake = make.Trim();

    Console.Write($"Vehicle model ({record.VehicleModel}): ");
    var model = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(model)) record.VehicleModel = model.Trim();

    Console.Write($"License plate ({record.LicensePlate}): ");
    var license = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(license)) record.LicensePlate = license.Trim();

    Console.Write($"Service description ({record.ServiceDescription}): ");
    var description = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(description)) record.ServiceDescription = description.Trim();

    Console.Write($"Service cost ({record.ServiceCost}): ");
    var costInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(costInput) && decimal.TryParse(costInput, out var cost))
    {
        record.ServiceCost = cost;
    }

    Console.Write($"Service date ({record.ServiceDate:yyyy-MM-dd}): ");
    var dateInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(dateInput) && DateTime.TryParse(dateInput, out var serviceDate))
    {
        record.ServiceDate = serviceDate.Date;
    }

    Console.Write($"Technician name ({record.TechnicianName}): ");
    var tech = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(tech)) record.TechnicianName = tech.Trim();

    if (!ValidationService.ValidateNewRecord(record, out var errorMessage))
    {
        Console.WriteLine(errorMessage);
        logger.Log("Error", $"Update record {recordId} failed validation: {errorMessage}");
        return;
    }

    record.UpdatedAt = DateTime.Now;
    record.Checksum = ComputeChecksum(record);

    if (storage.SaveRecords(records))
    {
        Console.WriteLine("Record updated successfully.");
        logger.Log("Update", $"Updated record {record.RecordId}.");
    }
    else
    {
        Console.WriteLine("Failed to save updated record.");
        logger.Log("Error", $"Failed to save updated record {record.RecordId}.");
    }
}

static void SoftDeleteRecord(List<VehicleServiceRecord> records, StorageService storage, AuditLogger logger)
{
    Console.Write("Enter record ID to soft delete: ");
    var recordId = Console.ReadLine()?.Trim() ?? string.Empty;
    var record = records.FirstOrDefault(r => r.RecordId.Equals(recordId, StringComparison.OrdinalIgnoreCase));

    if (record == null)
    {
        Console.WriteLine("Record not found.");
        logger.Log("Error", $"Soft delete failed: record {recordId} not found.");
        return;
    }

    record.IsActive = false;
    record.UpdatedAt = DateTime.Now;
    record.Checksum = ComputeChecksum(record);

    if (storage.SaveRecords(records))
    {
        Console.WriteLine("Record soft deleted.");
        logger.Log("Delete", $"Soft deleted record {record.RecordId}.");
    }
    else
    {
        Console.WriteLine("Failed to save soft delete.");
        logger.Log("Error", $"Failed to save soft delete for record {record.RecordId}.");
    }
}

static void HardDeleteRecord(List<VehicleServiceRecord> records, StorageService storage, AuditLogger logger)
{
    Console.Write("Enter record ID to hard delete: ");
    var recordId = Console.ReadLine()?.Trim() ?? string.Empty;
    var record = records.FirstOrDefault(r => r.RecordId.Equals(recordId, StringComparison.OrdinalIgnoreCase));

    if (record == null)
    {
        Console.WriteLine("Record not found.");
        logger.Log("Error", $"Hard delete failed: record {recordId} not found.");
        return;
    }

    records.Remove(record);

    if (storage.SaveRecords(records))
    {
        Console.WriteLine("Record hard deleted.");
        logger.Log("Delete", $"Hard deleted record {record.RecordId}.");
    }
    else
    {
        Console.WriteLine("Failed to save hard delete.");
        logger.Log("Error", $"Failed to save hard delete for record {record.RecordId}.");
    }
}

static void DisplayRecords(IEnumerable<VehicleServiceRecord> records)
{
    foreach (var record in records)
    {
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"ID: {record.RecordId}");
        Console.WriteLine($"Owner: {record.OwnerName}");
        Console.WriteLine($"Vehicle: {record.VehicleMake} {record.VehicleModel}");
        Console.WriteLine($"License plate: {record.LicensePlate}");
        Console.WriteLine($"Service: {record.ServiceDescription}");
        Console.WriteLine($"Cost: {record.ServiceCost:C}");
        Console.WriteLine($"Date: {record.ServiceDate:yyyy-MM-dd}");
        Console.WriteLine($"Technician: {record.TechnicianName}");
        Console.WriteLine($"Created: {record.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Updated: {record.UpdatedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Active: {record.IsActive}");
        Console.WriteLine($"Checksum: {record.Checksum}");
    }
    Console.WriteLine("--------------------------------------------------");
}

static string ComputeChecksum(VehicleServiceRecord record)
{
    var input = string.Join('|', record.RecordId, record.OwnerName, record.VehicleMake, record.VehicleModel, record.LicensePlate, record.ServiceDescription, record.ServiceCost, record.ServiceDate.ToString("o"), record.TechnicianName, record.CreatedAt.ToString("o"), record.UpdatedAt.ToString("o"), record.IsActive);
    using var sha256 = SHA256.Create();
    var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
    return Convert.ToHexString(bytes);
}
