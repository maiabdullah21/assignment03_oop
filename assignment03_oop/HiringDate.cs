using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment03_oop
{
    internal class HiringDate:IComparable
    {
        private int day;
        private int month;
        private int year;
        public int Day
        {
            get { return day; }
            set
            {
                if (value >= 1 && value <= 31)
                    day = value;
                else
                    Console.WriteLine("Invalid day! Must be between 1 and 31.");
            }
        }

        public int Month
        {
            get { return month; }
            set
            {
                if (value >= 1 && value <= 12)
                    month = value;
                else
                    Console.WriteLine("Invalid month! Must be between 1 and 12.");
            }
        }

        public int Year
        {
            get { return year; }
            set
            {
                year = value;

            }
            
            
        }

        public HiringDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        public int CompareTo(object obj)
        {
            if (obj is not HiringDate other) return 1;

            // Count as unboxing (struct to object back to struct)
            BoxingCounter.Unboxing++;

            DateTime thisDate = new DateTime(Year, Month, Day);
            DateTime otherDate = new DateTime(other.Year, other.Month, other.Day);
            return thisDate.CompareTo(otherDate);
        }

        public override string ToString()
        {
            return $"{Day:D2}/{Month:D2}/{Year}";
        }
    }
}
