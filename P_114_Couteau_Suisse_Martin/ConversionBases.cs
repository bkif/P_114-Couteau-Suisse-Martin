///ETML 
///Auteur : Martin Ivliev
///Date : 16.12.2026
///Description : Methodes qui permet de convertire un nombre en une base dans un autre nombre en une base différente
///
using System;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

namespace P_114_Couteau_Suisse_Martin
{
    internal class ConversionBases
    {
        private static string CONVERSION_MENU = "=== Convertisseur de bases ===\n" +
                                                "1 : Décimal > Binaire \n" +
                                                "2 : Binaire > Décimal \n" +
                                                "3 : Binaire > Octal \n" +
                                                "4 : Octal > Binaire \n" +
                                                "5 : Decimal > Ternaire \n" +
                                                "6 : Ternaire > Decimal \n";
        /// <summary>
        /// Retourne le input de la personne en question
        /// </summary>
        /// <returns></returns>
        static string input()
        {
            return Console.ReadLine(); 
        }

        /// <summary>
        /// 
        /// </summary>
        public void Convert()
        {
            Console.Clear();
            Console.WriteLine(CONVERSION_MENU);
            Console.Write("Veuillez entrer votre choix : ");

            switch (int.Parse(input()))
            {
                case 1:
                    Console.Write("Entrez un nombre décimal : ");
                    Console.WriteLine($"Résultat : {ConvertDecimalToBinary(input())}");
                    break;
                case 2:
                    Console.Write("Entrez un nombre binaire : ");
                    Console.WriteLine($"Résultat : {ConvertBinaryToDecimal(input())}");
                    break;
                case 3:
                    Console.Write("Entrez un nombre binaire : ");
                    Console.WriteLine($"Résultat : {ConvertBinaryToOctal(input())}");
                    break;
                case 4:
                    Console.Write("Entrez un nombre octal : ");
                    Console.WriteLine($"Résultat : {ConvertOctalToBinary(input())}");
                    break;
                case 5:
                    Console.Write("Entrez un nombre décimal : ");
                    Console.WriteLine($"Résultat : {ConvertDecimalToTrynary(input())}");
                    break;
                case 6:
                    Console.Write("Entrez un nombre trinaire : ");
                    Console.WriteLine($"Résultat : {ConvertTrynaryToDecimal(input())}");
                    break;
                default:
                    Console.WriteLine("Option inconnue. Veuillez réesayer (1-6)");
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string ConvertDecimalToBinary(string input)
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
                return binaryValue;
            }
            else
            {
                Console.WriteLine("Invalide");
            }
            return "";
        }
        /// <summary>
        /// Méthode qui converti un nombre binaire en un nombre décimal
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public int ConvertBinaryToDecimal(string input)
        {
            int decimalResult = 0;
            int puissanceDeDeux = 1;

            for (int i = input.Length - 1; i >= 0; i--)
            {
                if (input[i] == '1')
                {
                    decimalResult += puissanceDeDeux;
                }
                puissanceDeDeux *= 2;
            }
            return decimalResult;
        }

        /// <summary>
        /// Méthode qui convertir un nombre binaire en un nombre octal
        /// </summary>
        /// <param name="input"> Le paramètre qui prend le chiffre en question a convertir </param>
        /// <returns></returns>
        public string ConvertBinaryToOctal(string input)
        {
            int number = ConvertBinaryToDecimal(input);
            string octal = "";
            while (number != 0)
            {
                int reste = number % 8;
                octal = reste + octal;
                number = number / 8;
            }
            return octal;
        }

        /// <summary>
        /// Méthode qui convertir un nombre octal en un nombre binaire
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string ConvertOctalToBinary(string input)
        {
            string resultat = "";

            foreach (char c in input)
            {
                switch (c)
                {
                    case '0': resultat += "000"; break;
                    case '1': resultat += "001"; break;
                    case '2': resultat += "010"; break;
                    case '3': resultat += "011"; break;
                    case '4': resultat += "100"; break;
                    case '5': resultat += "101"; break;
                    case '6': resultat += "110"; break;
                    case '7': resultat += "111"; break;
                }
            }
            return resultat;
        }

        /// <summary>
        /// Méthode qui convertit un nombre décimal en un nombre trynaire
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string ConvertDecimalToTrynary(string input)
        {
            if (!int.TryParse(input, out int number))
            {
                return "Invalide"; 
            }
            if (number == 0)
            {
                return "0";
            }
            bool isNegative = number < 0;
            number = Math.Abs(number);
            string trinaire = "";
            while (number > 0)
            {
                int reste = number % 3;
                trinaire = reste + trinaire;
                number /= 3;
            }
            return isNegative ? "-" + trinaire : trinaire;
        }

        /// <summary>
        /// Convertit un nombre trinaire en nombre décimal
        /// </summary>
        /// <param name="input"></param>
        /// <returns> Retourne le résultat de la conversion (de trinaire en décimal) </returns>
        public string ConvertTrynaryToDecimal(string input)
        {
            int resultat = 0;
            foreach (char c in input)
            {
                int chiffre = c - '0';
                resultat = (resultat * 3) + chiffre;
            }
            return resultat.ToString();
        }
    }
}
