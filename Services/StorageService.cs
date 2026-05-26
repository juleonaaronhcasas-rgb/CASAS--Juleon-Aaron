using System.Text.Json;
using VehicleServiceRecordsApp.Models;

namespace VehicleServiceRecordsApp.Services
{
    public sealed class StorageService
    {
        private readonly string _dataFilePath;
        private readonly AuditLogger _logger;

        public StorageService(string dataFilePath, AuditLogger logger)
        {
            _dataFilePath = dataFilePath;
            _logger = logger;
        }

        public List<VehicleServiceRecord> LoadRecords()
        {
            try
            {
                if (!File.Exists(_dataFilePath))
                {
                    return new List<VehicleServiceRecord>();
                }

                var json = File.ReadAllText(_dataFilePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<VehicleServiceRecord>();
                }

                var records = JsonSerializer.Deserialize<List<VehicleServiceRecord>>(json);
                if (records == null)
                {
                    _logger.Log("Error", "Malformed data file detected while loading records.");
                    return new List<VehicleServiceRecord>();
                }

                _logger.Log("Read", $"Loaded {records.Count} records from storage.");
                return records;
            }
            catch (Exception ex)
            {
                _logger.Log("Error", $"Failed to load records: {ex.Message}");
                return new List<VehicleServiceRecord>();
            }
        }

        public bool SaveRecords(IEnumerable<VehicleServiceRecord> records)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(_dataFilePath, JsonSerializer.Serialize(records, options));
                return true;
            }
            catch (Exception ex)
            {
                _logger.Log("Error", $"Failed to save records: {ex.Message}");
                return false;
            }
        }

        public void InitializeStorage(string dataFolder)
        {
            try
            {
                if (!Directory.Exists(dataFolder))
                {
                    Directory.CreateDirectory(dataFolder);
                }

                if (!File.Exists(_dataFilePath))
                {
                    File.WriteAllText(_dataFilePath, "[]");
                }
            }
            catch (Exception ex)
            {
                _logger.Log("Error", $"Storage initialization failed: {ex.Message}");
                throw;
            }
        }
    }
