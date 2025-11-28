using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtpDurableFunction.Domain.Exceptions
    {
    public class LookupResolutionException : Exception
        {
        public string EntityName { get; }
        public string? AlternateKey { get; }

        public LookupResolutionException(string entityName, string? alternateKey, string message)
            : base(message)
            {
            EntityName = entityName;
            AlternateKey = alternateKey;
            }

        public LookupResolutionException(string entityName, string? alternateKey, string message, Exception inner)
            : base(message, inner)
            {
            EntityName = entityName;
            AlternateKey = alternateKey;
            }
        }
    }
