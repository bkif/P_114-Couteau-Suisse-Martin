using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_114_Couteau_Suisse_Martin
{
    public class CodificationMorse
    {
        /// <summary>
        /// Traduit un string en code morse, char par char (- ou .) et ensuite reproduit le bruit en question (du - ou .)
        /// </summary>
        public void traduction()
        {
            Console.Clear();
            Console.WriteLine("=== Convertisseur de texte en code Morse ===");
            Console.WriteLine("\n1 => Mode DEBUG (afficher le détail de la conversion lettre par lettre (ex. B -> -...)");
            Console.WriteLine("2 => Décodage inverse : reconvertir du Morse vers du texte");
            Console.Write("Votre choix : ");
            Console.ReadLine();
            Console.WriteLine("\nEntrez un mot ou une phrase (sans accents, lettres A-Z) :");
            Dictionary<char, string> morse = new Dictionary<char, string>()
            {
            {'A', ".-" },   {'N', "-." },   {'0', "----" },
            {'B', "-..." }, {'O', "---" },  {'1', ".---" },
            {'C', "-.-." }, {'P', ".--." }, {'2', "..---" },
            {'D', "-.." },  {'R', ".-." },  {'3', "...--"},
            {'E', "." },    {'S', "..." },  {'4', "....-" },
            {'F', "..-." }, {'T', "-" },    {'5', "...." },
            {'G', "--." },  {'U', "..-" },  {'6', "-...." },
            {'H', "...." }, {'V', "...-" }, {'7', "--..." },
            {'I', ".." },   {'W', ".--" },  {'8', "---.." },
            {'K', "-.-" },  {'X', ".--" },  {'9', "----." },
            {'L', ".-.." }, {'Y', "-.--" }, {' ',"/" },
            {'M', "--" },   {'Z', "--.." },
            };
            Console.WriteLine("Veuillez entrer la phrase que vous voulez traduire en code morse");
            string mot = Console.ReadLine().ToUpper();
            int a = 0;
            for(int i = 0; i != 100; i++)
            {
                a++;
                Thread.Sleep(10);
                Console.SetCursorPosition(0, 10);
                Console.WriteLine($"Traduction   {a}%");
                
            }
            Console.WriteLine("Résultat en Morse:");
            foreach (char c in mot)
            {
                if (morse.ContainsKey(c))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(morse[c] + " ");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
            }
            Console.WriteLine("=> Exporter le résultat dans un fichier texte : 1");
            return;
        }
    }
}

