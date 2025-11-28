
namespace OtpDurableFunction.Domain.Models
    {
    public class OtpProcessingResult
        {
        public int Success { get; set; }
        public int Failed { get; set; }

        public IReadOnlyDictionary<string, object?> Record { get; set; } = new Dictionary<string, object?>();
        }
    }
