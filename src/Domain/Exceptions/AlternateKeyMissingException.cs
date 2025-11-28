using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtpDurableFunction.Domain.Exceptions
    {
    public class AlternateKeyMissingException : Exception
        {
        public string EntityName { get; }
        public string? ReturnedKeyName { get; }

        public AlternateKeyMissingException(string entityName, string? returnedKeyName, string message)
            : base(message)
            {
            EntityName = entityName;
            ReturnedKeyName = returnedKeyName;
            }

        public AlternateKeyMissingException(string entityName, string? returnedKeyName, string message, Exception inner)
            : base(message, inner)
            {
            EntityName = entityName;
            ReturnedKeyName = returnedKeyName;
            }
        }
    }
