using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

namespace P_114_Couteau_Suisse_Martin
{
    internal class ConversionBases
    {
        private static string CONVERSION_MENU = "=== Convertisseur de bases ===\n" +
                                                "1. Décimal > Binaire\n" +
                                                "2. Binaire > Décimal\n" +
                                                "3. Binaire > Octal\n" +
                                                "4. Octal > Binaire";
        public string ask()
        {
            string choice = Console.ReadLine();
            return choice;
        }
        public void Convert()
        {
            Console.WriteLine(CONVERSION_MENU);

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Entrez un nombre décimal : ");
                    ConvertDecimalToBinary(ask());
                    break;
                case "2":
                    Console.Write("Entrez un nombre binaire : ");
                    ConvertBinaryToDecimal(ask());
                    break;
                case "3":
                    Console.Write("Entrez un nombre binaire : ");
                    ConvertBinaryToOctal(ask());
                    break;
                case "4":
                    Console.Write("Entrez un nombre binaire : ");
                    ConvertBinaryToOctal(ask());
                    break;
                case "5":
                    Console.Write("Entrez un nombre binaire : ");
                    ConvertBinaryToOctal(ask());
                    break;
                case "6":
                    Console.Write("Entrez un nombre binaire : ");
                    ConvertBinaryToOctal(ask());
                    break;
                default:
                    Console.WriteLine("Option inconnue.");
                    break;
            }
        }

        public void ConvertDecimalToBinary(string input)
        {
            int number;
            bool conversionReussie = int.TryParse(input, out number);

            if (conversionReussie == true)
            {
                char[] binaryArray = new char[8];

                for (int position = 7; position >= 0; position--)
                {
                    int reste = number % 2;

                    if (reste == 0)
                    {
                        binaryArray[position] = '0';
                    }
                    else
                    {
                        binaryArray[position] = '1';
                    }
                    number = number / 2;
                }
                string binaryValue = new string(binaryArray);
                Console.WriteLine("Binaire : " + binaryValue);
            }
            else
            {
                Console.WriteLine("Invalide");
            }
        }
        public int ConvertBinaryToDecimal(string input)
        {
            int number = int.Parse(input);

            {
                string binaire = "";

                while (number != 0)
                {
                    int reste = number % 2;
                    binaire = reste + binaire;
                    number = number / 2;
                }

                Console.WriteLine(binaire);
            }
            return number;
           
        }
        /// <summary>
        /// Méthode qui convertir un nombre binaire en un nombre octal
        /// </summary>
        /// <param name="input"> Le paramètre qui prend le chiffre en question a convertir </param>
        /// <returns></returns>
        public int ConvertBinaryToOctal(string input)
        {
            int number = ConvertBinaryToDecimal(input);
            int reste = 0;
            string octal = "";
            while (number != 0)
            {
                reste = number % 8;
                octal +=reste;
                number = number / 8;
            }
            return int.Parse(octal);
        }
      }
    }


