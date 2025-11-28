using Microsoft.Xrm.Sdk;
using System.Globalization;

namespace OtpDurableFunction.Utilities
    {
    public static class DataverseHelpers
        {

        private static readonly string[] AllowedDateFormats =
        {
            "MMM dd, yyyy, HH:mm",
            "MMM d, yyyy, HH:mm",
            "MMM dd, yyyy, H:mm",
            "MMM d, yyyy, H:mm",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-dd HH:mm:ss",
            "dd-MM-yyyy HH:mm"
        };

        public static string? GetString(IReadOnlyDictionary<string, object?> record, string propertyName)
            {
            if (!record.TryGetValue(propertyName, out var value))
                return null;

            return value?.ToString()?.Trim();
            }


        public static DateTime? GetDateTime(IReadOnlyDictionary<string, object?> record, string propertyName)
            {
            if (!record.TryGetValue(propertyName, out var value) || value == null)
                return null;

            var text = value.ToString()?.Trim();
            if (string.IsNullOrEmpty(text))
                return null;

            if (DateTime.TryParseExact(text, AllowedDateFormats, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeLocal, out var parsedExact))
                return parsedExact;

            if (DateTime.TryParse(text, out var parsedGeneral))
                return parsedGeneral;

            return null;
            }


        public static EntityReference? ResolveLookup(IReadOnlyDictionary<string, Guid> lookupMap, string? value, string entityName)
            {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            value = value.Trim();

            if (lookupMap.TryGetValue(value, out var id))
                return new EntityReference(entityName, id);

            return null;
            }


        public static bool TryParseDate(string? value, out DateTime result)
            {
            if (string.IsNullOrWhiteSpace(value))
                {
                result = default;
                return true;
                }

            return DateTime.TryParseExact(
                value,
                AllowedDateFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result);
            }
        }
    }
