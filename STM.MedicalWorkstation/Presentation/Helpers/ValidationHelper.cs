using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace STM.MedicalWorkstation.Presentation.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            var regex = new Regex(@"^[\d\s\-\+\(\)]+$");
            return regex.IsMatch(phoneNumber);
        }

        public static bool IsValidDateRange(DateTime? startDate, DateTime? endDate)
        {
            if (startDate == null || endDate == null)
                return true;

            return startDate <= endDate;
        }

        public static bool IsValidNumber(string value, out int number)
        {
            number = 0;
            return int.TryParse(value, out number);
        }

        public static bool IsValidDecimal(string value, out decimal number)
        {
            number = 0;
            return decimal.TryParse(value, out number);
        }

        public static bool IsRequired(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        public static bool IsInRange(int value, int min, int max)
        {
            return value >= min && value <= max;
        }

        public static bool IsInRange(decimal value, decimal min, decimal max)
        {
            return value >= min && value <= max;
        }

        public static ValidationResult ValidateRequired(string fieldName, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{fieldName} là bắt buộc"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        public static ValidationResult ValidateDateRange(string fieldName, DateTime? startDate, DateTime? endDate)
        {
            if (!IsValidDateRange(startDate, endDate))
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{fieldName}: Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        public static List<ValidationResult> ValidateAll(params ValidationResult[] results)
        {
            return results.Where(r => !r.IsValid).ToList();
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
    }
}

