
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLib
{
    public class InvalidTimeException : Exception
    {
        public InvalidTimeException()
            : base("Time-Out must be later than Time-In.")
        {
        }

        public InvalidTimeException(string message)
            : base(message)
        {
        }
    }

    public delegate double FeeCalculatorDelegate(int hours, string vehicle);
    public delegate int HoursCalculatorDelegate(DateTime timeIn, DateTime timeOut);
    public delegate void TimeValidatorDelegate(DateTime timeIn, DateTime timeOut);

    public class ParkingCalculator
    {
        public void ValidateTime(DateTime timeIn, DateTime timeOut)
        {
            if (timeOut <= timeIn)
            {
                throw new InvalidTimeException();
            }
        }


        public int CalculateHours(DateTime timeIn, DateTime timeOut)
        {
            TimeSpan duration = timeOut - timeIn;

            int wholeHours = (int)duration.TotalHours;

            // Get the remaining minutes
            int remainingMinutes = duration.Minutes;

            // Only count another hour if more than 30 minutes remain
            if (remainingMinutes > 30)
            {
                wholeHours++;
            }

            return wholeHours;
        }


        public double CalculateFee(int hours, string vehicle)
        {
            double baseFee = 0;
            double extraRate = 0;

            if (vehicle == "Motorcycle")
            {
                baseFee = 20;
                extraRate = 5;
            }
            else if (vehicle == "Car")
            {
                baseFee = 40;
                extraRate = 15;
            }
            else if (vehicle == "Van")
            {
                baseFee = 60;
                extraRate = 20;
            }

            int extraHours = hours - 3;

            if (extraHours < 0)
            {
                extraHours = 0;
            }

            double fee = baseFee + (extraHours * extraRate);

            return fee;
        }
    }
}
