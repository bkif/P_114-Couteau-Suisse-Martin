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
        private static string STEGANOGRAPHIE_MENU = "=== Stéganographie ===\n" +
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
                    Console.Clear();
                    string chemin = Path.Combine(path_, "stegano.txt");
                    if (!File.Exists(chemin))
                    {
                        Console.WriteLine("Erreur : le fichier stegano.txt est introuvable.");
                        break;
                    }

                    string contenuFichier;
                    using (StreamReader reader = new StreamReader(chemin, Encoding.UTF8))
                    {
                        contenuFichier = reader.ReadToEnd();
                    }

                    Console.WriteLine($"Message décodé : {Decode(contenuFichier)}");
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
        private const char SEPARATEUR = '\uFEFF'; // Sépare chaque lettre invisible

        public string Encode(string coverText, string secret)
        {
            if (string.IsNullOrEmpty(coverText))
            {
                return "Erreur : le texte porteur ne peut pas être vide.";
            }

            secret = secret.ToUpper();

            // 1. Construire la suite de caractères invisibles
            string marqueurs = "";
            foreach (char c in secret)
            {
                if (c == ' ')
                {
                    marqueurs += "\u2060"; // Séparateur de mot
                }
                else if (c >= 'A' && c <= 'Z')
                {
                    marqueurs += StegoDictionnary[c] + "\u200D"; // Code + séparateur de lettre
                }
                else
                {
                    return $"Erreur : caractère non valide '{c}' (uniquement A-Z et espace).";
                }
            }

            // 2. Vérifier que le texte porteur est assez long
            if (coverText.Length < marqueurs.Length)
            {
                return $"Erreur : texte porteur trop court ({coverText.Length} caractères, il en faut au moins {marqueurs.Length}).";
            }

            // 3. Insérer 1 marqueur invisible après chaque caractère du texte porteur
            string stegoText = "";
            for (int i = 0; i < coverText.Length; i++)
            {
                stegoText += coverText[i];
                if (i < marqueurs.Length)
                {
                    stegoText += marqueurs[i];
                }
            }

            // 4. Sauvegarder dans stegano.txt en UTF-8
            string chemin = Path.Combine(path_, "stegano.txt");
            using (StreamWriter outputFile = new StreamWriter(chemin, false, Encoding.UTF8))
            {
                outputFile.Write(stegoText);
            }

            return $"Le texte avec stéganographie a été sauvegardé dans le fichier {chemin}";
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
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stegoText"></param>
        /// <returns></returns>
        public string Decode(string stegoText)
        {
            string invisibles = "";
            foreach (char c in stegoText)
            {
                if (c == '\u200B' || c == '\u200C' || c == '\u200D' || c == '\u2060')
                {
                    invisibles += c;
                }
            }
            if (invisibles.Length == 0)
            {
                return "Erreur : aucun marqueur invisible détecté dans ce texte.";
            }

            string result = "";
            string codeActuel = "";

            foreach (char c in invisibles)
            {
                if (c == '\u200B' || c == '\u200C')
                {
                    codeActuel += c;
                }
                else if (c == '\u200D') // Fin d'une lettre
                {
                    foreach (KeyValuePair<char, string> entry in StegoDictionnary)
                    {
                        if (entry.Value == codeActuel)
                        {
                            result += entry.Key;
                            break;
                        }
                    }
                    codeActuel = "";
                }
                else if (c == '\u2060') 
                {
                    result += " ";
                }
            }

            return result;
        }
    }
}