using Microsoft.Azure.Functions.Worker.Http;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Utilities;

namespace OtpDurableFunction.Application.Services
    {
    public class InputProcessingService : IInputProcessingService
        {
        //public string NormalizeXmlOrJson(string raw, HttpRequestData req)
        //    {
        //    if (JsonConverter.IsXmlRequest(req))
        //        return JsonConverter.ConvertXmlToJsonArray(raw);

        //    return raw;
        //    }

        public IEnumerable<Dictionary<string, object?>> Parse(string jsonPayload)
            {
            return JsonConverter.ParseStreaming(jsonPayload);
            }


        public void ValidateRecords(IEnumerable<Dictionary<string, object?>> records)
            {
            foreach (var record in records)
                {
                var (valid, error) = ValidationUtil.ValidateOtpRecord(record);
                if (!valid)
                    throw new Exception(error);
                }
            }
        }

    }
