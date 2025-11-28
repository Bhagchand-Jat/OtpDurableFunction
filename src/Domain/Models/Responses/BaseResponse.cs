using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Durable_Function.Models.Responses
    {
    public class BaseResponse
        {
        public bool Success { get; set; }
        public object Message { get; set; } = "";
        }
    }
