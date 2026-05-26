namespace VehicleServiceRecordsApp.Services
{
    public sealed class AuditLogger
    {
        private readonly string _auditFilePath;

        public AuditLogger(string auditFilePath)
        {
            _auditFilePath = auditFilePath;
        }

        public void Log(string action, string detail)
        {
            try
            {
                var entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {action}: {detail}";
                File.AppendAllText(_auditFilePath, entry + Environment.NewLine);
            }
            catch
            {
                // Swallow logging failures so the application can continue.
            }
        }
    }
