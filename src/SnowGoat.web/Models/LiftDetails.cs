using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SnowGoat.web.Models
{
    public class LiftDetails
    {
        public int? Id { get; set; }
        public int? TotalLifts { get; set; }
        public int? OpenLifts { get; set; }
        public int? ClosedLifts { get; set; }
        public DateTime? ObservedAt { get; set; }
    }
}