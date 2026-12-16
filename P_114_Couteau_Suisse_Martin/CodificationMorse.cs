///ETML 
///Auteur : Martin Ivliev
///Date : 16.12.2026
///Description : Methodes qui permet de codifier du texte en code morse
///
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace P_114_Couteau_Suisse_Martin
{
    public class CodificationMorse
    {
        public static Dictionary<char, string> MorseDictionary = new Dictionary<char, string>()
            {
            {'A', ".-"   },  {'N', "-."   },  {'0', "----"  },
            {'B', "-..." },  {'O', "---"  },  {'1', ".---"  },
            {'C', "-.-." },  {'P', ".--." },  {'2', "..---" },
            {'D', "-.."  },  {'R', ".-."  },  {'3', "...--" },
            {'E', "."    },  {'S', "..."  },  {'4', "....-" },
            {'F', "..-." },  {'T', "-"    },  {'5', "...."  },
            {'G', "--."  },  {'U', "..-"  },  {'6', "-...." },
            {'H', "...." },  {'V', "...-" },  {'7', "--..." },
            {'I', ".."   },  {'W', ".--"  },  {'8', "---.." },
            {'K', "-.-"  },  {'X', ".--"  },  {'9', "----." },
            {'L', ".-.." },  {'Y', "-.--" },  {' ', "/"     },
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
                    NormalTranslate();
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
        public string NormalTranslate()
        {
            Console.Clear();

            Console.Write("\nMode : Normal");
            Console.Write("\nEntrez un mot ou une phrase (sans accents, lettres A-Z) :");
            Console.Write("Veuillez entrer la phrase que vous voulez traduire en code morse");

            string word = Console.ReadLine().ToUpper();
            Console.Write("Résultat en Morse:");
            foreach (char WordChar in word)
            {
                CheckChar(WordChar, MorseDictionary);
            }
            Console.Write("\n=> Exporter le résultat dans un fichier texte : 1");
            return word;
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
            Console.Write("Résultat en Morse:");

            foreach (char WordChar in word)
            {
                Console.Write($"{WordChar} => ");
                CheckChar(WordChar, MorseDictionary);
            }
            Console.Write("\n=> Exporter le résultat dans un fichier texte : 1");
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
                Console.WriteLine(Dictionary[WordChar]);
                }
            return;
        }

        public void ErrorHandler()
        {
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
        }
        public void InverseTranslate()
        {

        }
      
    }
}


