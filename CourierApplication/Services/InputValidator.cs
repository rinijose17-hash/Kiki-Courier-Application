using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierApplication.Services
{
    public static class InputValidator
    {
        public static double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out double value) && value >= 0)
                    return value;

                Console.WriteLine("Invalid number. Try again.");
            }
        }
    }
}
