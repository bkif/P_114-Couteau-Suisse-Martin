using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace P_114_Couteau_Suisse_Martin
{
    internal class ConversionBases
    {
        private static string CONVERSION_MENU = "=== Convertisseur de bases ===" +
                                                "1. Décimal > Binaire" +
                                                "2. Binaire > Décimal" +
                                                "3. Binaire > Octal" +
                                                "4. Octal > Binaire";
        public void Convert()
        {
            Console.WriteLine(CONVERSION_MENU);
            string ?input = Console.ReadLine();
            int number;
            Int32.TryParse(input, out number);
            switch (number)
            {
                case 1:
                    ConvertDecimalToBinary(123);
                    break;
                case 2:
                    ConvertDecimalToBinary(123);
                    break;
                case 3:
                    ConvertDecimalToBinary(123);
                    break;
                case 4:
                    ConvertDecimalToBinary(123);
                    break;
                default:
                    break;
            }
        }
    
        public void ConvertDecimalToBinary(int uservalue)
        {
            double number = uservalue;
            double number2 = 0;
            int a = 0;
            string binaryvalue ="";
            while (number > 1)
            {
                number2 = (int)number;
                number = Math.Floor(number2 / 2);
                int a2 = (int)number2 % 2;
                binaryvalue += a2;
            }
        }
    }
}
