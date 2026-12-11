using System;

namespace ParkingLib
{
    public class ParkingRecord
    {
        public string PlateNo { get; set; }
        public string Vehicle { get; set; }

        public DateTime TimeIn { get; set; }
        public DateTime? TimeOut { get; set; }

        public int? Hours { get; set; }
        public double? Fee { get; set; }

        public string Status { get; set; }
    }
}
