using System;
using System.Collections.Generic;
using System.Text;

namespace AmusementPark
{
    public class VisitWithDetails
    {
        public long Id { get; set; }
        public long VisitorId { get; set; }
        public long AttractionId { get; set; }
        public DateTime VisitDate { get; set; } = DateTime.Today;

        public string VisitorName { get; set; } = string.Empty;
        public int VisitorAge { get; set; }

        public string AttractionName { get; set; } = string.Empty;
        public decimal AttractionPrice { get; set; }

        public string DateFormatted { get => VisitDate.ToString("dd.MM.yyyy"); }

        public Visit ToVisit()
        {
            return new Visit
            {
                Id = this.Id,
                VisitorId = this.VisitorId,
                AttractionId = this.AttractionId,
                VisitDate = this.VisitDate
            };
        }
    }
}
