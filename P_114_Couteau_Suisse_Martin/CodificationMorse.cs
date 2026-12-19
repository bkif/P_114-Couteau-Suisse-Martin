///ETML 
///Auteur : Martin Ivliev
///Date : 16.12.2026
///Description : Methodes qui permet de codifier du texte en code morse
///
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace P_114_Couteau_Suisse_Martin
{
    public class CodificationMorse
    {
        private static string path_ = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        public static Dictionary<char, string> MorseDictionary = new Dictionary<char, string>()
            {
            {'A', ".-"   },  {'N', "-."   },  {'0', "-----" },
            {'B', "-..." },  {'O', "---"  },  {'1', ".----" },
            {'C', "-.-." },  {'P', ".--." },  {'2', "..---" },
            {'D', "-.."  },  {'Q', "--.-" },  {'3', "...--" },
            {'E', "."    },  {'R', ".-."  },  {'4', "....-" },
            {'F', "..-." },  {'S', "..."  },  {'5', "....." },
            {'G', "--."  },  {'T', "-"    },  {'6', "-...." },
            {'H', "...." },  {'U', "..-"  },  {'7', "--..." },
            {'I', ".."   },  {'V', "...-" },  {'8', "---.." },
            {'J', ".---" },  {'W', ".--"  },  {'9', "----." },
            {'K', "-.-"  },  {'X', "-..-" },  {' ', "/"     },
            {'L', ".-.." },  {'Y', "-.--" },
            {'M', "--"   },  {'Z', "--.." },
            };
        /// <summary>
        /// Demande a l'utilisateur le mode
        /// 1 = Mode normal
        /// 2 = Mode Debug
        /// 3 = Mode de décodage inverse
        /// </summary>
        public void AskTranslate()
        {
            
            Console.Clear();
            Console.WriteLine("=== Convertisseur de texte en code Morse ===");
            Console.WriteLine("\n1 => Mode Normal (afficher la conversion (-...)");
            Console.WriteLine("2 => Mode DEBUG (afficher le détail de la conversion lettre par lettre (ex. B -> -...)");
            Console.WriteLine("3 => Décodage inverse : reconvertir du Morse vers du texte (en construction)");
            Console.Write("Votre choix : ");
            string TranslateChoice = Console.ReadLine();
            switch (TranslateChoice)
            {
                case "1":
                    Console.Clear();
                    Console.Write("Mode : Normal");
                    Console.Write("\nEntrez un mot ou une phrase (sans accents, lettres A-Z) :");
                    Console.Write("\nVeuillez entrer la phrase que vous voulez traduire en code morse : ");
                    string input = Console.ReadLine();
                    NormalTranslate(input);
                    break;
                case "2":
                    ModeDebug();
                    break;
                case "3":
                    InverseTranslate();
                    break;
                default:
                    return;
            }
        }
        /// <summary>
        /// Méthode qui traduit le code morse normalement et qui retourne la traduction
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string NormalTranslate(string input)
        {
            string word = input.ToUpper();
            string morseResult = "";

            foreach (char WordChar in word)
            {
                if (MorseDictionary.ContainsKey(WordChar))
                {
                    morseResult += MorseDictionary[WordChar] + " ";
                }
            }

            Console.WriteLine($"\nRésultat en Morse : {morseResult}");
            Console.Write("\n=> Exporter le résultat dans un fichier texte (o/n) : ");
            string choix = Console.ReadLine();
            if (choix is "O" or "o")
            {
                string chemin = Path.Combine(path_, "morse.txt");
                using (StreamWriter outputFile = new StreamWriter(chemin, false, Encoding.UTF8))
                {
                    outputFile.Write(morseResult.Trim());
                }
                Console.WriteLine($"Exporté dans : {chemin}");
            }

            return morseResult.Trim();
        }
        /// <summary>
        /// Méthode qui appel le ModeDebug qui ecrit la lettre et qui met le code morse à coter (ex: A =>.-)
        /// </summary>
        public string ModeDebug()
        {
            Console.Clear();
            Console.Write("\nMode : Debug");
            Console.Write("\nEntrez un mot ou une phrase (sans accents, lettres A-Z) :");
            Console.Write("Veuillez entrer la phrase que vous voulez traduire en code morse");

            string word = Console.ReadLine().ToUpper();
            Console.Write("\nRésultat en Morse : ");

            foreach (char WordChar in word)
            {
                Console.Write($"{WordChar} => ");
                CheckChar(WordChar, MorseDictionary);
            }
            Console.Write("\n=> Exporter le résultat dans un fichier texte : ");
            return word;
        }
        /// <summary>
        /// Methode qui verifie le char
        /// </summary>
        /// <param name="WordChar"></param>
        /// <param name="Dictionary"></param>
        public void CheckChar(char WordChar, Dictionary<char, string> Dictionary)
        {
            if (Dictionary.ContainsKey(WordChar))
                {
                Console.Write($"{Dictionary[WordChar]} ");
            }
            return;
        }
        public void ErrorHandler()
        {
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
        }
        /// <summary>
        /// Methode quiinverse la traduction
        /// </summary>
        public void InverseTranslate()
        {
            Console.Write("Entrez le code Morse : ");
            string morseInput = Console.ReadLine();
            string[] codes = morseInput.Split(' ');
            foreach (string code in codes)
            {
                foreach (var pair in MorseDictionary)
                {
                    if (pair.Value == code)
                    {
                        Console.Write(pair.Key);
                        break;
                    }
                }
            }
            Console.WriteLine();
        }
    }
}
