
namespace OtpDurableFunction.Domain.Models
    {
    public class EntityActivityInput
        {
        public required IReadOnlyDictionary<string, object?> Record { get; set; }
        public required LookupMappings Lookup { get; set; }
        }

    }
