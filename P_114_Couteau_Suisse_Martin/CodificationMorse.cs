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
        /// Traduit un string en code morse, char par char (- ou .) et ensuite reproduit le bruit en question (du - ou .)
        /// </summary>
        public void AskTranslate()
        {
            
            Console.Clear();
            Console.WriteLine("=== Convertisseur de texte en code Morse ===");
            Console.WriteLine("\n1 => Mode Normal (afficher la conversion (-...)");
            Console.WriteLine("\n2 => Mode DEBUG (afficher le détail de la conversion lettre par lettre (ex. B -> -...)");
            Console.WriteLine("3 => Décodage inverse : reconvertir du Morse vers du texte");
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
        /// 
        /// </summary>
        public void NormalTranslate()
        {
            Clear();
            Write("\nMode : Normal");
            Write("\nEntrez un mot ou une phrase (sans accents, lettres A-Z) :");
            Write("Veuillez entrer la phrase que vous voulez traduire en code morse");
            string word = Console.ReadLine().ToUpper();
            Write("Résultat en Morse:");
            foreach (char WordChar in word)
            {
                CheckChar(WordChar, MorseDictionary);
            }
            Write("\n=> Exporter le résultat dans un fichier texte : 1");
            ///W.I.P exportation dans un fichier text
            return;
        }
        /// <summary>
        /// 
        /// </summary>
        public void ModeDebug()
        {
            Clear();
            Write("\nMode : Debug");
            Write("\nEntrez un mot ou une phrase (sans accents, lettres A-Z) :");
            Write("Veuillez entrer la phrase que vous voulez traduire en code morse");
            string word = Console.ReadLine().ToUpper();
            Write("Résultat en Morse:");
            foreach (char WordChar in word)
            {
                Console.Write($"{WordChar} => ");
                CheckChar(WordChar, MorseDictionary);
            }
            Write("\n=> Exporter le résultat dans un fichier texte : 1");
            ///W.I.P exportation dans un fichier text
            return;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="WordChar"></param>
        /// <param name="Dictionary"></param>
        public void CheckChar(char WordChar, Dictionary<char, string> Dictionary)
        {
                if (Dictionary.ContainsKey(WordChar))
                {
                Console.Write(Dictionary[WordChar]);
                }
            return;
        }

        public void ErrorHandler()
        {
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
        }
        public void Write(string text)
        {
            Console.WriteLine(text);
        }
        public void Clear()
        {
            Console.Clear();
        }
        public void InverseTranslate()
        {

        }
      
    }
}


