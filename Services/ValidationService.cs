using System;
using VehicleServiceRecordsApp.Models;

namespace VehicleServiceRecordsApp.Services
{
    public static class ValidationService
    {
        public static bool ValidateNewRecord(VehicleServiceRecord record, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(record.OwnerName))
            {
                errorMessage = "Owner name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(record.VehicleMake))
            {
                errorMessage = "Vehicle make is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(record.VehicleModel))
            {
                errorMessage = "Vehicle model is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(record.LicensePlate))
            {
                errorMessage = "License plate is required.";
                return false;
            }

            if (record.ServiceCost < 0)
            {
                errorMessage = "Service cost must be zero or positive.";
                return false;
            }

            if (record.ServiceDate > DateTime.Today.AddYears(1))
            {
                errorMessage = "Service date cannot be more than one year in the future.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(record.TechnicianName))
            {
                errorMessage = "Technician name is required.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
