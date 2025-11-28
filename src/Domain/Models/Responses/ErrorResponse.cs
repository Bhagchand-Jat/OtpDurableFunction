using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Durable_Function.Models.Responses
    {
    public class ErrorResponse : BaseResponse
        {
        public string? Error { get; set; }
        }
    }
