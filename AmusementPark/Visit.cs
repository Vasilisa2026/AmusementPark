using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AmusementPark
{
    public class Visitor
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
    }

    public class Attraction
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
    public class Visit
    {
        public long Id { get; set; }
        public long VisitorId { get; set; }
        public long AttractionId { get; set; }
        public DateTime VisitDate { get; set; } = DateTime.Today;
    }
}
