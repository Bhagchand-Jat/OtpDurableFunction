
namespace OtpDurableFunction.Domain.Models
    {
    public class OtpDataResponse
        {
        public int Success { get; set; }
        public int Failed { get; set; }

        public List<IReadOnlyDictionary<string, object?>> SuccessJson { get; set; } = [];
        public List<IReadOnlyDictionary<string, object?>> ErroJson { get; set; } = [];
        }
    }
