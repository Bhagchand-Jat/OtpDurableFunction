using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtpDurableFunction.Domain.Models
    {
    public class ProcessLogModel
        {

        public Guid LogId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TotalRecords { get; set; }
        public int Success { get; set; }
        public int Failed { get; set; }
        public string Status { get; set; } = "Running";
        public string? CallbackUrl { get; set; }
        public string? NotifyEmail { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? ErrorJson { get; set; }
        public string? SuccessJson { get; set; }
        }
    }
