
namespace OtpDurableFunction.Domain.Models
    {
    public class LookupMappings
        {

        public static readonly string[] LookupEntities =
        {
            "arp_flight",
            "arp_parkingstand",
            "arp_aircraftmodel",
            "arp_aircrafttailnumber",
            "arp_iatacode",
            "arp_task"
        };

        public static readonly string[] LookupFieldNames =
        {
            "arrival_flight",
            "departure_flight",
            "arr_parking_stand",
            "dep_parking_stand",
            "aircraft_model_icao_code",
            "tail_number",
            "arr_origin_airport_iata_code",
            "dep_destination_airport_iata_code",
            "task_name"
        };

        public static readonly Dictionary<string, string> FieldToEntityMap =
            new(StringComparer.OrdinalIgnoreCase)
                {
                ["arrival_flight"] = "arp_flight",
                ["departure_flight"] = "arp_flight",
                ["arr_parking_stand"] = "arp_parkingstand",
                ["dep_parking_stand"] = "arp_parkingstand",
                ["aircraft_model_icao_code"] = "arp_aircraftmodel",
                ["tail_number"] = "arp_aircrafttailnumber",
                ["arr_origin_airport_iata_code"] = "arp_iatacode",
                ["dep_destination_airport_iata_code"] = "arp_iatacode",
                ["task_name"] = "arp_task"
                };

        public static readonly Dictionary<string, List<string>> EntityToFieldMap =
            FieldToEntityMap
                .GroupBy(kvp => kvp.Value)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.Key).ToList(),
                    StringComparer.OrdinalIgnoreCase
                );

        public Dictionary<string, string> AlternateKeys { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        public Dictionary<string, Dictionary<string, Guid>> Lookups { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);

        }

    }
