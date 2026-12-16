using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
///ETML 
///Auteur : Martin Ivliev
///Date : 16.12.2026
///Description : Methodes qui permet de encoder ou décoder du texte et le sauvegarder dans un fichier txt
///

namespace P_114_Couteau_Suisse_Martin
{
    /// <summary>
    /// La classe contient tout les méthodes
    /// </summary>
    public class Steganographie
    {
        private static string STEGANOGRAPHIE_MENU = "=== Convertisseur de bases ===\n" +
                                                "1. Encoder (Cacher un message)\r\n" +
                                                "2. Décoder (Extraire un message caché)" +
                                                "Veuillez entrer votre choix : \r\n";
        private static string path_ = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        
        public static Dictionary<char, string> StegoDictionnary = new Dictionary<char, string>()
{
  { 'A', "\u200B\u200C"},
  { 'B', "\u200C\u200B\u200B\u200B"},
  { 'C', "\u200C\u200B\u200C\u200B"},
  { 'D', "\u200C\u200B\u200B" },
  { 'E', "\u200B"},
  { 'F', "\u200B\u200B\u200C\u200B"},
  { 'G', "\u200C\u200C\u200B"},
  { 'H', "\u200B\u200B\u200B\u200B"},
  { 'I', "\u200B\u200B"},
  { 'J', "\u200B\u200C\u200C\u200C"},
  { 'K', "\u200C\u200B\u200C" },
  { 'L', "\u200B\u200C\u200B\u200B"},
  { 'M', "\u200C\u200C"},
  { 'N', "\u200C\u200B"},
  { 'O', "\u200C\u200C\u200C"},
  { 'P', "\u200B\u200C\u200C\u200B"},
  { 'Q', "\u200C\u200C\u200B\u200C"},
  { 'R', "\u200B\u200C\u200B" },
  { 'S', "\u200B\u200B\u200B" },
  { 'T', "\u200C"},
  { 'U', "\u200B\u200B\u200C"},
  { 'V', "\u200B\u200B\u200B\u200C"},
  { 'W', "\u200B\u200C\u200C"},
  { 'X', "\u200C\u200B\u200B\u200C"},
  { 'Y', "\u200C\u200B\u200C\u200C"},
  { 'Z', "\u200C\u200C\u200B\u200B"},
  { '0', "\u200C\u200C\u200C\u200C\u200C"},
  { '1', "\u200B\u200C\u200C\u200C\u200C"},
  { '2', "\u200B\u200B\u200C\u200C\u200C"},
  { '3', "\u200B\u200B\u200B\u200C\u200C"},
  { '4', "\u200B\u200B\u200B\u200B\u200C"},
  { '5', "\u200B\u200B\u200B\u200B\u200B"},
  { '6', "\u200C\u200B\u200B\u200B\u200B"},
  { '7', "\u200C\u200C\u200B\u200B\u200B"},
  { '8', "\u200C\u200C\u200C\u200B\u200B"},
  { '9', "\u200C\u200C\u200C\u200C\u200B"},
  { ' ', "\u200D"}
};

        public string input()
        {
            return Console.ReadLine();
        }
        public void Convert()
        {
            Console.Clear();
            Console.WriteLine(STEGANOGRAPHIE_MENU);

            switch (int.Parse(input()))
            {
                case 1:
                    Console.Clear();
                    Console.Write("\nTexte porteur (ce que l'on verra) :");
                    string covertText = Console.ReadLine();
                    Console.Write("Message sercret à cacher (A-Z et espace) :");
                    string secret = Console.ReadLine();
                    Console.WriteLine(Encode(covertText,secret));
                    break;
                case 2:
                    Decode();
                    break;
                case 3:
                    Console.Write("Entrez un nombre binaire : ");
                    Console.WriteLine($"Résultat : {ConvertToMorse(input())}");

                    break;
                case 4:
                    Console.Write("Entrez un nombre octal : ");
                    Console.WriteLine($"Résultat : {ConvertFromMorse(input())}");
                    break;
                default:
                    Console.WriteLine("Option inconnue. Veuillez réesayer (1-6)");
                    break;
            }
        }
        /// <summary>
        /// Permet de saisir un texte porteur et un message secret, puis produit un texte stéganographié visuellement identique mais contenant le message en Morse caché avec des caractères invisibles.
        /// </summary>
        /// <param name="coverText"></param>
        /// <param name="secret"></param>
        /// <returns></returns>
        public string Encode(string coverText, string secret)
        {
            string text = "";
            Console.WriteLine("\nNom du fichier : ");
            string file = Console.ReadLine();
            foreach (char WordChar in secret)
            {
                CheckChar(WordChar, StegoDictionnary);
                file += WordChar;

            }

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(path_, "stegano.txt")))
            {
                outputFile.Write(secret);
            }
            return $"Le fichier {file} a été enregistrée dans {path_}";
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stegoText"></param>
        /// <returns></returns>
        public int Decode(string stegoText)
        {
            return 1;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public int ConvertToMorse(string text)
        {
            return 1;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="morse"></param>
        /// <returns></returns>
        public int ConvertFromMorse(string morse)
        {
            return 1;

        }
        public void CheckChar(char WordChar, Dictionary<char, string> Dictionary)
        {
            if (Dictionary.ContainsKey(WordChar))
            {
                using (StreamWriter outputFile = new StreamWriter(Path.Combine(path_, "stegano.txt")))
                {
                    outputFile.Write(Dictionary[WordChar]);
                }
            }
            return;
        }
        public void Decode()
        {
            Console.Write("\nNom du fichier : ");
            string file = Console.ReadLine();
            string text = "";

            using (StreamReader reader = new StreamReader(Path.Combine(path_, file), Encoding.UTF8))
            {
                text = reader.ReadToEnd();
            }

            Console.WriteLine($"Text : {text}");

            string decodedResult = "";
            foreach (char wordChar in text)
            {
                CheckChar(wordChar, StegoDictionnary);
                decodedResult += wordChar;
            }

            Console.Write(decodedResult);
        }


    }
}