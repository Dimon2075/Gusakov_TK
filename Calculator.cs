using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TkTests
{
    public static class Calculator
    {
        private const double PricePerKm = 8.0;

        public static string Calculate(double distance, int count, string comfort)
        {
            double multiplier = 1.0;

            switch (comfort)
            {
                case "плацкарт":
                    multiplier = 1.0;
                    break;
                case "купе":
                    multiplier = 1.1;
                    break;
                case "полулюкс":
                    multiplier = 1.2;
                    break;
                case "люкс":
                    multiplier = 1.3;
                    break;
                default:
                    multiplier = 1.0;
                    break;
            }

            double total = distance * count * PricePerKm * multiplier;
            return $"{total:F2} руб.";
        }
    }
}
