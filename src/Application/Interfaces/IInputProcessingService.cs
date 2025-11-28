using Microsoft.Azure.Functions.Worker.Http;

namespace OtpDurableFunction.Application.Interfaces
    {
    public interface IInputProcessingService
        {
        //public string NormalizeXmlOrJson(string raw, HttpRequestData req);

        public IEnumerable<Dictionary<string, object?>> Parse(string jsonPayload);

        public void ValidateRecords(IEnumerable<Dictionary<string, object?>> records);
        }
    }
