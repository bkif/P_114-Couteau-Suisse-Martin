///ETML 
///Auteur : Martin Ivliev
///Date : 23.12.2026
///Description : Méthodes qui permettent de convertir un nombre entre les bases décimale, binaire et octale
///

namespace P_114_Couteau_Suisse_Martin
{
    /// <summary>
    /// Gère les conversions entre les bases décimale, binaire et octale
    /// </summary>
    internal class ConversionBases
    {
        private const string CONVERSION_MENU = "=== Convertisseur de bases ===\n" +
                                                "1 : Décimal > Binaire\n" +
                                                "2 : Binaire > Décimal\n" +
                                                "3 : Binaire > Octal\n" +
                                                "4 : Octal > Binaire\n" +
                                                "5 : Décimal > Octal\n" +
                                                "6 : Octal > Décimal\n";
        /// <summary>
        /// Retourne la saisie de l'utilisateur
        /// </summary>
        /// <returns>La chaîne saisie</returns>
        static string GetInput()
        {
            return Console.ReadLine() ?? "";
        }

        /// <summary>
        /// Affiche le menu de conversion et exécute la conversion choisie
        /// </summary>
        public void Convert()
        {
            Console.Clear();
            Console.WriteLine(CONVERSION_MENU);

            string choice;
            do
            {
                Console.Write("Veuillez entrer votre choix (entre 1 et 6) : ");
                choice = GetInput();
                if (choice != "1" && choice != "2" && choice != "3" && choice != "4" && choice != "5" && choice != "6")
                {
                    Console.WriteLine("Option inconnue. Veuillez réessayer (entre 1 et 6).");
                }
            } while (choice != "1" && choice != "2" && choice != "3" && choice != "4" && choice != "5" && choice != "6");

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"Résultat : {ConvertDecimalToBinary(ReadDecimal())}");
                    break;
                case "2":
                    Console.WriteLine($"Résultat : {ConvertBinaryToDecimal(ReadBinary())}");
                    break;
                case "3":
                    Console.WriteLine($"Résultat : {ConvertBinaryToOctal(ReadBinary())}");
                    break;
                case "4":
                    Console.WriteLine($"Résultat : {ConvertOctalToBinary(ReadOctal())}");
                    break;
                case "5":
                    Console.WriteLine($"Résultat : {ConvertDecimalToOctal(ReadDecimal())}");
                    break;
                case "6":
                    Console.WriteLine($"Résultat : {ConvertOctalToDecimal(ReadOctal())}");
                    break;
            }
        }

        /// <summary>
        /// Demande un nombre décimal positif valide et redemande tant que la saisie est invalide
        /// </summary>
        /// <returns>Un entier positif valide</returns>
        private int ReadDecimal()
        {
            int number;
            bool isValid;
            do
            {
                Console.Write("Entrez un nombre décimal positif : ");
                isValid = int.TryParse(GetInput(), out number) && number >= 0;
                if (!isValid)
                {
                    Console.WriteLine("Entrée invalide. Veuillez entrer un entier positif.");
                }
            } while (!isValid);

            return number;
        }

        /// <summary>
        /// Demande un nombre binaire valide donc seulement 0 et 1 et par la suite redemande tant que la saisie est invalide
        /// </summary>
        /// <returns>Une chaine binaire valide</returns>
        private string ReadBinary()
        {
            string input;
            bool isValid;
            do
            {
                Console.Write("Entrez un nombre binaire (entre 0 et 1) : ");
                input = GetInput();
                isValid = input.Length > 0;

                foreach (char c in input)
                {
                    if (c != '0' && c != '1')
                    {
                        isValid = false;
                        break;
                    }
                }

                if (!isValid)
                {
                    Console.WriteLine("Entrée invalide. Un nombre binaire ne contient que des 0 et des 1.");
                }
            } while (!isValid);

            return input;
        }

        /// <summary>
        /// Demande un nombre octal valide (0 à 7 uniquement) et redemande tant que la saisie est invalide
        /// </summary>
        /// <returns>Une chaîne octale valide</returns>
        private string ReadOctal()
        {
            string input;
            bool isValid;
            do
            {
                Console.Write("Entrez un nombre octal (0 à 7 uniquement) : ");
                input = GetInput();
                isValid = input.Length > 0;

                foreach (char c in input)
                {
                    if (c < '0' || c > '7')
                    {
                        isValid = false;
                        break;
                    }
                }

                if (!isValid)
                {
                    Console.WriteLine("Entrée invalide. Un nombre octal ne contient que des chiffres de 0 à 7.");
                }
            } while (!isValid);

            return input;
        }

        /// <summary>
        /// Convertit un nombre décimal en nombre binaire
        /// </summary>
        /// <param name="number">Nombre décimal à convertir</param>
        /// <returns>Retourne le résultat en binaire</returns>
        public string ConvertDecimalToBinary(int number)
        {
            if (number == 0)
            {
                return "0";
            }

            string binaryValue = "";
            while (number > 0)
            {
                int remainder = number % 2;
                binaryValue = remainder + binaryValue;
                number = number / 2;
            }
            return binaryValue;
        }

        /// <summary>
        /// Convertit un nombre binaire en un nombre décimal
        /// </summary>
        /// <param name="input">Nombre binaire à convertir</param>
        /// <returns>Le résultat en décimal</returns>
        public int ConvertBinaryToDecimal(string input)
        {
            int decimalResult = 0;
            int powerOfTwo = 1;

            for (int i = input.Length - 1; i >= 0; i--)
            {
                if (input[i] == '1')
                {
                    decimalResult += powerOfTwo;
                }
                powerOfTwo *= 2;
            }
            return decimalResult;
        }

        /// <summary>
        /// Convertit un nombre binaire en un nombre octal
        /// </summary>
        /// <param name="input">Nombre binaire à convertir</param>
        /// <returns>Le résultat en octal</returns>
        public string ConvertBinaryToOctal(string input)
        {
            int number = ConvertBinaryToDecimal(input);
            return ConvertDecimalToOctal(number);
        }

        /// <summary>
        /// Convertit un nombre octal en un nombre binaire
        /// </summary>
        /// <param name="input">Nombre octal à convertir</param>
        /// <returns>Retourne le resultat en binaire</returns>
        public string ConvertOctalToBinary(string input)
        {
            string result = "";

            foreach (char c in input)
            {
                switch (c)
                {
                    case '0': result += "000"; break;
                    case '1': result += "001"; break;
                    case '2': result += "010"; break;
                    case '3': result += "011"; break;
                    case '4': result += "100"; break;
                    case '5': result += "101"; break;
                    case '6': result += "110"; break;
                    case '7': result += "111"; break;
                }
            }

            result = result.TrimStart('0');
            return result == "" ? "0" : result;
        }

        /// <summary>
        /// Convertit un nombre décimal positif en nombre octal
        /// </summary>
        /// <param name="number">Nombre décimal à convertir</param>
        /// <returns>Retourne le résultat en octal</returns>
        public string ConvertDecimalToOctal(int number)
        {
            if (number == 0)
            {
                return "0";
            }

            string octal = "";
            while (number > 0)
            {
                int remainder = number % 8;
                octal = remainder + octal;
                number = number / 8;
            }
            return octal;
        }

        /// <summary>
        /// Convertit un nombre octal en nombre décimal
        /// </summary>
        /// <param name="input">Nombre octal à convertir</param>
        /// <returns>Retourne le résultat en décimal</returns>
        public int ConvertOctalToDecimal(string input)
        {
            int result = 0;
            int powerOfEight = 1;

            for (int i = input.Length - 1; i >= 0; i--)
            {
                int digit = input[i] - '0';
                result += digit * powerOfEight;
                powerOfEight *= 8;
            }
            return result;
        }
    }
}
