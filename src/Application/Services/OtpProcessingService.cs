using Microsoft.Extensions.Logging;
using Microsoft.Xrm.Sdk;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Domain.Models;
using OtpDurableFunction.Utilities;

namespace OtpDurableFunction.Application.Services
    {
    public class OtpProcessingService : IProcessingService
        {
        private readonly IDataverseRepository _dataverse;
        private readonly ILogger<OtpProcessingService> _logger;

        public OtpProcessingService(IDataverseRepository dataverse, ILogger<OtpProcessingService> logger)
            {
            _dataverse = dataverse ?? throw new ArgumentNullException(nameof(dataverse));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            }

        public async Task<OtpProcessingResult> ProcessRecordAsync(IReadOnlyDictionary<string, object?> record, LookupMappings lookupMappings, CancellationToken cancellationToken = default)
            {
            try
                {
                _logger.LogDebug("Started creating OTP record.");
                var entity = MapToOtpEntity(record, lookupMappings.Lookups);
                var id = await _dataverse.CreateEntityAsync(entity, cancellationToken);
                _logger.LogDebug("Created OTP record with id {Id}", id);

                return new OtpProcessingResult
                    {
                    Success = 1,
                    Failed = 0,
                    Record = record
                    };
                }
            catch (Exception ex)
                {
                _logger.LogError(ex, "Failed to create OTP record.");
                return new OtpProcessingResult
                    {
                    Success = 0,
                    Failed = 1,
                    Record = record
                    };
                }
            }

        private static Entity MapToOtpEntity(IReadOnlyDictionary<string, object?> record, Dictionary<string, Dictionary<string, Guid>> lookup)
            {
            var otp = new arp_OTPReport
                {
                arp_STA = DataverseHelpers.GetDateTime(record, "sta"),
                arp_ATA = DataverseHelpers.GetDateTime(record, "ata"),
                arp_STD = DataverseHelpers.GetDateTime(record, "std"),
                arp_ATD = DataverseHelpers.GetDateTime(record, "atd"),
                arp_AllDoorsClosed = DataverseHelpers.GetDateTime(record, "all_doors_closed"),
                arp_AnyDoorOpen = DataverseHelpers.GetDateTime(record, "any_door_opened"),

                arp_ArrivalFlight = DataverseHelpers.ResolveLookup(
                                       lookup["arp_flight"],
                                       DataverseHelpers.GetString(record, "arrival_flight") ?? "",
                                       "arp_flight"),

                arp_DepartureFlight = DataverseHelpers.ResolveLookup(
                                         lookup["arp_flight"],
                                         DataverseHelpers.GetString(record, "departure_flight") ?? "",
                                         "arp_flight"),

                arp_ArrivalParkingStand = DataverseHelpers.ResolveLookup(
                                             lookup["arp_parkingstand"],
                                             DataverseHelpers.GetString(record, "arr_parking_stand") ?? "",
                                             "arp_parkingstand"),

                arp_DepartureParkingStand = DataverseHelpers.ResolveLookup(
                                               lookup["arp_parkingstand"],
                                               DataverseHelpers.GetString(record, "dep_parking_stand") ?? "",
                                               "arp_parkingstand"),

                arp_AircraftModelCode = DataverseHelpers.ResolveLookup(
                                           lookup["arp_aircraftmodel"],
                                           DataverseHelpers.GetString(record, "aircraft_model_icao_code") ?? "",
                                           "arp_aircraftmodel"),

                arp_TailNumber = DataverseHelpers.ResolveLookup(
                                    lookup["arp_aircrafttailnumber"],
                                    DataverseHelpers.GetString(record, "tail_number") ?? "",
                                    "arp_aircrafttailnumber"),

                arp_ArrivalIATACode = DataverseHelpers.ResolveLookup(
                                         lookup["arp_iatacode"],
                                         DataverseHelpers.GetString(record, "arr_origin_airport_iata_code") ?? "",
                                         "arp_iatacode"),

                arp_DepartureIATACode = DataverseHelpers.ResolveLookup(
                                           lookup["arp_iatacode"],
                                           DataverseHelpers.GetString(record, "dep_destination_airport_iata_code") ?? "",
                                           "arp_iatacode"),

                arp_Task = DataverseHelpers.ResolveLookup(
                              lookup["arp_task"],
                              DataverseHelpers.GetString(record, "task_name") ?? "",
                              "arp_task"),

                };

            if (record.TryGetValue("task_status", out var statusObj) && statusObj != null)
                {
                var status = statusObj.ToString()?.ToLowerInvariant();

                otp.arp_Status = status switch
                    {
                        "on time" => arp_taskstatus.OnTime,
                        "late" => arp_taskstatus.Late,
                        "not filled" => arp_taskstatus.Notfilled,
                        _ => otp.arp_Status
                        };
                }

            return otp;
            }
        }
    }
