using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtpDurableFunction.Domain.Models
    {
    public class LookupActivityInput
        {
        public required string EntityName { get; set; }
        public required string[] LookupNames { get; set; }
        public required string AlternateKeyName { get; set; }
        public required IReadOnlyList<IReadOnlyDictionary<string, object?>> DataArray { get; set; }
        }
    }
