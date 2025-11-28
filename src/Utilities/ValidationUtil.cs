namespace OtpDurableFunction.Utilities
    {
    public class ValidationUtil
        {

        private enum FieldType { RequiredString, OptionalString, OptionalDate }

        private static readonly (string Name, FieldType Type)[] OtpFieldDefinitions =
        {
        ("aircraft_model_icao_code", FieldType.OptionalString),
        ("tail_number", FieldType.OptionalString),
        ("task_name", FieldType.OptionalString),
        ("task_status", FieldType.OptionalString),

        ("arrival_flight", FieldType.OptionalString),
        ("departure_flight", FieldType.OptionalString),
        ("arr_parking_stand", FieldType.OptionalString),
        ("dep_parking_stand", FieldType.OptionalString),
        ("arr_origin_airport_iata_code", FieldType.OptionalString),
        ("dep_destination_airport_iata_code", FieldType.OptionalString),

        ("sta", FieldType.OptionalDate),
        ("ata", FieldType.OptionalDate),
        ("std", FieldType.OptionalDate),
        ("atd", FieldType.OptionalDate),
        ("all_doors_closed", FieldType.OptionalDate),
        ("any_door_opened", FieldType.OptionalDate)
        //("all_doors_closed_target", FieldType.OptionalDate)
    };

        public static (bool valid, string error) ValidateOtpRecord(Dictionary<string, object?> record)
            {
            foreach (var (fieldName, ruleType) in OtpFieldDefinitions)
                {

                if (!record.ContainsKey(fieldName))
                    return (false, $"Missing required field: {fieldName}");

                var optionalText = record[fieldName];

                switch (ruleType)
                    {
                    case FieldType.RequiredString:
                        var requiredText = optionalText?.ToString();
                        if (string.IsNullOrWhiteSpace(requiredText))
                            return (false, $"Required field '{fieldName}' must not be empty.");
                        break;

                    case FieldType.OptionalString:
                        if (optionalText != null && optionalText is not string)
                            return (false, $"Invalid optional string field: {fieldName}");
                        break;

                    case FieldType.OptionalDate:
                        var optionalDateText = optionalText?.ToString();
                        if (!string.IsNullOrWhiteSpace(optionalDateText) &&
                            !DateTime.TryParse(optionalDateText, out _))
                            {
                            return (false, $"Invalid date format in field: {fieldName}");
                            }
                        break;
                    }

                }

            return (true, "");
            }
        }
    }
